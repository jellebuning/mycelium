# Worker architecture

The worker is one process built as a modular monolith: a tiny kernel plus feature modules. There are no `Common` or `Core` projects; shared code lives in a module or in `Mycelium.Worker.Abstractions`.

## Concepts

| Concept | Meaning |
|---|---|
| **Collector** | Reads data from the device and sends it to the API through a typed endpoint. Has no run history, only a module status (last success, last error). |
| **Job** | Does something on the device and returns a typed result, which the runtime reports. Every run is stored by the API with status, start/completion time and error. |
| **Definition** | What the API stores per organisation (default) and per device (override) for each key: kind, triggers, cron, timeout, enabled. The worker fetches its effective definitions at startup, and again for every command. |
| **Trigger** | `OnStartup`, `Scheduled` (a cron expression) and `OnCommand`. A definition may combine them; startup and scheduled runs are configured exactly like any other, there is no special startup mechanism. |

Cron is the standard five-field format, evaluated in the device's local time zone (granularity: one minute).

## Flow

1. `DeviceRegistrationService` loads or creates the device credentials (`credentials.json`) and registers with the API. Stored credentials are checked with one ping first: when the API no longer knows the device (for example after a database reset) the worker forgets them and registers again; when the API is unreachable it keeps them and retries. It is registered first, so everything after it has credentials.
2. `WorkerScheduler` fetches the effective definitions (`GET devices/{id}/jobs`, retried with a doubling delay until the API answers), starts one loop per registered module: an `OnStartup` run, then runs on the cron schedule.
3. The API can start a job on demand: `POST devices/{id}/jobs/{key}/run` creates a `Pending` run and sends one generic SignalR message, `RunJobMessage(runId, key)`. If the device is offline or not connected the call fails fast with a conflict and the run is marked `Failed`. `CommandChannel` hands the message to the `CommandDispatcher`, which first claims the run (`POST devices/{id}/jobs/{key}/runs/{runId}/claim`: `Pending` becomes `Running`, a run that is no longer `Pending` answers 409 and is not started), then looks up the module and the current definition and runs it through the `ModuleRunner`; a missing module or definition is reported as a failed run. A message is lost when the connection drops as it is sent, but its run stays `Pending`: after connecting and after every reconnect the channel asks for the recent runs nobody claimed (`GET devices/{id}/jobs/pending`, runs younger than five minutes) and starts them the same way. Claiming is what keeps a job that stops the worker itself (a restart) from running again every time the worker returns. Claims are made one at a time, so the command and the pending list cannot both claim the same run.
4. `ModuleRunner` executes a module with a timeout; runs of the same key never overlap (a second one waits for the first). A module only does its work: a collector pushes its data through its own typed endpoint (and the runner reports its module status), a job (`Job<TResult>`) returns its typed result and the runner posts it with the run id and timing to `POST devices/{id}/{key}/result`. A failure is an exception; on failure or timeout the runner posts a failure envelope (`POST devices/{id}/jobs/{key}/failure`) with status `Failed` or `TimedOut`.
5. A run that never reports back (the worker was restarted or killed) is failed by the API: `InterruptedRunSweep` marks runs that are still `Pending`/`Running` past their timeout plus a grace period as `Failed`. A `Running` run that was interrupted is not started again; the user starts it again if still wanted.

## Projects

```
Mycelium.Worker                       host: composition root, picks implementations per OS
Mycelium.Worker.Abstractions          kernel contracts: IJob, Job<T>, ICollector, IDeviceIdentity, IProcessRunner, IWmiQueryService, IRegistryService
Mycelium.Worker.Runtime               scheduler (including cron), command dispatcher, module runner, process runner
Mycelium.Worker.Connectivity          authentication, the shared HttpClient setup (including the connection retry), SignalR command channel, heartbeat
Mycelium.Worker.Platform.Windows      Windows platform services (WMI, registry)
Mycelium.Worker.Modules.<Category>.Abstractions   the strategy interfaces of a category
Mycelium.Worker.Modules.<Category>                the collectors/jobs of a category
Mycelium.Worker.Modules.<Category>.Windows|Linux  one project per platform: the strategies, and the registration of the category's collectors/jobs
```

Every call to the device API goes through a small typed client owned by whoever uses it: each category has its own (`IDisksApi`, `ISecurityApi`, ...), the runtime has `IJobDefinitionsApi`, `IJobRunsApi` and `IModuleStatusApi`. They are registered with a plain `AddHttpClient<TClient, TImplementation>()`; Connectivity configures every factory client once (base address `api/v1/devices/`, bearer token only for the API host, and a retry with exponential backoff when the connection is refused or the name does not resolve) and the clients read the device id from `IDeviceIdentity` at call time. Expired tokens are refreshed once for all concurrent calls. The clients send and read JSON through `HttpClientExtensions` in `Mycelium.Worker.Abstractions` (camelCase, enums as strings, the API's format).

Modules are grouped by category. Where the API has a matching folder in `Mycelium.Api.Features.Devices/v1` the category uses its name (`Disks`, `Security`, `Software`), so a feature is easy to find on both sides. In the API, `Features.Devices` holds the data a device pushes about itself (`Information`, `Disks`, `Security`, `Software`), how a device joins and stays alive (`Connection`: register and ping) and the device list for users (`Devices`), and `Features.Jobs` holds everything that has a run: definitions, overrides and every job result endpoint (disk cleanup, restart, time sync, security scan, remote access). `Machine` (device information is in `Information`) and `Access` have no folder of that name in `Features.Devices`. A category holds every collector and job of that area; a platform project registers only those it has an implementation for.

| Category | Collectors | Jobs | Windows | Linux |
|---|---|---|---|---|
| Disks | disk | disk-cleanup (command) | yes | yes |
| Security | security-info | security-scan (command, Defender) | yes | no |
| Software | software | | yes | no |
| Machine | device-info | restart (command), time-sync (startup) | yes | restart only |
| Access | | remote-access (command, `.AnyDesk`) | yes | no |

macOS has no platform implementations yet, so no module is registered there and the worker does nothing.

## Rules (enforced by `Mycelium.Architecture.Tests`)

- A category project references only its own `.Abstractions`, `Mycelium.Worker.Abstractions` and `Mycelium.Contracts`. A platform project may additionally reference its own category project (it registers it). No category-to-category references.
- Abstractions projects reference no implementations.
- Only the host references implementation projects (modules, platform projects, runtime, connectivity).
- No project is called `Common` or `Core`.
- The worker never references `Mycelium.Api.*` and the API never references the worker; the two only share `Mycelium.Contracts`.

## Platforms without an implementation

A module is only registered on an OS that has an implementation for it: the platform project's `Add<Platform><Category>()` registers the platform implementations and the collector/job classes (`IWorkerModule`), and the host (`WorkerModules`) calls it only for the OS in question. A collector or job that is not registered does not exist for the worker: it never runs and is not reported, there are no placeholders or stubs. A command for a job the device does not have fails the run with "not available on this device". The host starts on Linux without DI errors (`WorkerModulesTests` builds the composition with `ValidateOnBuild`).

## Disk cleanup safety (#142)

Unchanged by the rewrite: a minimum file age, never following symlinks or junctions, staying inside the cleanup targets, skipping locked files, and the protected entries on Linux. Because the generic command carries only the run id and key, the parameters (minimum age 24 hours, journal retention 7 days) are constants on `DiskCleanupJob.Options`.

## Known risks and deferred work

- **Device security is ported unchanged.** Device credentials are stored in plaintext in `credentials.json` and the SignalR connection accepts any TLS certificate. Both are known risks; hardening them is a separate issue.
- The worker cannot start offline: without a reachable API it runs nothing.
- Definition changes for startup and scheduled runs are picked up when the worker (re)starts; a command always uses the current definition.
- Arbitrary scripts and cancelling a run from the UI are out of scope.
- Remote access does not stop AnyDesk again after the session (the old worker did not either); the connection id is stored on the run but there is no endpoint to read run history for it yet.
- The security scan keeps the old Defender semantics (exit code 2 counts as completed and the process wait is limited to 2.5 seconds); revisit when the job gets a real result.
- Restart now actually schedules a restart (`shutdown /r /t 10` on Windows, `shutdown -r +1` on Linux, one `ProcessDeviceRestarter` with the command per OS); the old module was a no-op. A non-zero exit code of `shutdown` fails the run.
- A disk cleanup that crashes fails the run; only per-target problems are reported inside a successful result.

## Debugging

Two ways, because the worker is a per-OS program:

- **Docker (Linux modules, same image as production).** In Visual Studio start the `Docker Compose` profile of `docker/docker-compose.dcproj`: it starts the database, the API and the worker, and attaches the debugger to the API and the worker. Without Visual Studio: `docker compose -f docker/docker-compose.debug.yml up -d --build`. A one-shot `seed` service runs `src/Mycelium.Api.DevSeeder` before the API: it migrates the database and creates the development organisation, and the worker registers with it, so nothing needs to be set up. It is a separate program, so the API and production contain no seed code and no fixed hash. The organisation hash is set once at the top of `docker/docker-compose.debug.yml`. The database is not persisted, and the worker keeps its credentials in a `tmpfs` inside the container (`Worker__CredentialsPath`; Visual Studio mounts the project folder as `/app`, so a file there would outlive the database), so each start of the stack registers the worker again. The container is Linux, so only the Linux modules (disks, restart) run. The image is the plain .NET runtime image, which has no `shutdown` binary (and no init system), so a restart command fails the run in the container with a clear error; restart can only be tried on a real Linux host.
- **Host (Windows modules).** Run the `Mycelium.Worker` launch profile and put your organisation hash in its `commandLineArgs`. The API address comes from `appsettings.json` (`ConnectionStrings:Api`).

