# Worker architecture

The worker is one process built as a modular monolith: a tiny kernel plus feature modules. There are no `Common` or `Core` projects; shared code lives in a module or in `Mycelium.Worker.Abstractions`.

## Concepts

| Concept | Meaning |
|---|---|
| **Collector** | Reads data from the device and sends it to the API through a typed endpoint. Has no run history, only a module status (supported, last success, last error). |
| **Job** | Does something on the device and reports a typed result. Every run is stored by the API with status, start/completion time and error. |
| **Definition** | What the API stores per organisation (default) and per device (override) for each key: kind, triggers, cron, timeout, enabled. The worker fetches its effective definitions at startup. |
| **Trigger** | `OnStartup`, `Scheduled` (a cron expression) and `OnCommand`. A definition may combine them; startup and scheduled runs are configured exactly like any other, there is no special startup mechanism. |

Cron is the standard five-field format, evaluated in the device's local time zone (granularity: one minute).

## Flow

1. `DeviceRegistrationService` loads or creates the device credentials (`credentials.json`) and registers with the API. It is registered first, so everything after it has credentials.
2. `WorkerScheduler` fetches the effective definitions (`GET devices/{id}/jobs`), reports modules that are unsupported on this OS (`PUT devices/{id}/modules/{key}/status`) and starts one loop per module: an `OnStartup` run, then runs on the cron schedule.
3. The API can start a job on demand: `POST devices/{id}/jobs/{key}/run` creates a `Pending` run and sends one generic SignalR message, `RunJobMessage(runId, key)`. If the device is offline or not connected the call fails fast with a conflict and the run is marked `Failed`.
4. `ModuleRunner` executes a module with a timeout and without overlapping runs of the same key. A job returns `JobResult<T>` (a union of the result or an `Error`). On success the base class posts `JobRunReportDto<T>` to the job's typed endpoint; on failure or timeout the runner posts a failure envelope (`POST devices/{id}/jobs/{key}/failure`) with status `Failed` or `TimedOut`.
5. A run that never reports back (the worker was restarted or killed) is failed by the API: `InterruptedRunSweep` marks runs that are still `Pending`/`Running` past their timeout plus a grace period as `Failed`.

## Projects

```
Mycelium.Worker                       host: composition root, picks implementations per OS
Mycelium.Worker.Abstractions          kernel contracts: IJob, Job<T>, ICollector, JobContext, IDeviceApiClient, IProcessRunner, IWmiQueryService, IRegistryService
Mycelium.Worker.Runtime               scheduler, module runner, cron, process runner
Mycelium.Worker.Connectivity          authentication, API client, SignalR command channel, heartbeat
Mycelium.Worker.Platform.Windows      Windows platform services (WMI, registry)
Mycelium.Worker.Modules.<Module>.Abstractions   the strategy interface of a module
Mycelium.Worker.Modules.<Module>                 the collector/job and its registration
Mycelium.Worker.Modules.<Module>.Windows|Linux   one project per platform strategy
```

Modules: `Disk`, `DiskCleanup`, `DeviceInfo`, `Software`, `SecurityInfo`, `Restart`, `TimeSync`, `SecurityScan`, `RemoteAccess` (`.AnyDesk`).

| Module | Kind | Windows | Linux |
|---|---|---|---|
| disk | collector | yes | yes |
| device-info, security-info, software | collector | yes | unsupported |
| disk-cleanup | job (command) | yes | yes |
| restart | job (command) | yes | yes |
| remote-access | job (command) | yes (AnyDesk) | unsupported |
| security-scan | job (command) | yes (Defender) | unsupported |
| time-sync | job (startup) | yes | unsupported |

macOS has no platform implementations yet, so every module is reported as unsupported there.

## Rules (enforced by `Mycelium.Architecture.Tests`)

- A module project (and each of its platform projects) references only its own `.Abstractions`, `Mycelium.Worker.Abstractions` and `Mycelium.Contracts`. No module-to-module references.
- Abstractions projects reference no implementations.
- Only the host references implementation projects (modules, platform projects, runtime, connectivity).
- No project is called `Common` or `Core`.
- The worker never references `Mycelium.Api.*` and the API never references the worker; the two only share `Mycelium.Contracts`.

## Unsupported platforms

A module whose strategy is not registered for the current OS is still registered, with `IsSupported == false` (the strategy is an optional constructor dependency). It never runs and is reported to the API, so the UI can show it. There are no stubs that throw `NotImplementedException`. The host starts on Linux without DI errors (`WorkerModulesTests` builds the composition with `ValidateOnBuild`).

## Disk cleanup safety (#142)

Unchanged by the rewrite: a minimum file age, never following symlinks or junctions, staying inside the cleanup targets, skipping locked files, and the protected entries on Linux. Because the generic command carries only the run id and key, the parameters (minimum age 24 hours, journal retention 7 days) are constants on `DiskCleanupJob.Options`.

## Known risks and deferred work

- **Device security is ported unchanged.** Device credentials are stored in plaintext in `credentials.json` and the SignalR connection accepts any TLS certificate. Both are known risks; hardening them is a separate issue.
- The worker cannot start offline: without a reachable API it runs nothing.
- Definition changes are picked up when the worker (re)starts.
- Arbitrary scripts and cancelling a run from the UI are out of scope.
- Remote access does not stop AnyDesk again after the session (the old worker did not either); the connection id is stored on the run but there is no endpoint to read run history for it yet.
- The security scan keeps the old Defender semantics (exit code 2 counts as completed and the process wait is limited to 2.5 seconds); revisit when the job gets a real result.
- Restart now actually schedules a restart (`shutdown /r /t 10` on Windows, `shutdown -r +1` on Linux); the old module was a no-op.
