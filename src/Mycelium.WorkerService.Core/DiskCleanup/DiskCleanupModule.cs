using Microsoft.Extensions.Logging;
using Mycelium.Contracts.DeviceMessages;
using Mycelium.Contracts.Dto.Device.DiskCleanup;
using Mycelium.WorkerService.Common.Api;
using Mycelium.WorkerService.Common.Consumer;
using Mycelium.WorkerService.Common.Consumer.Interfaces;
using Mycelium.WorkerService.Core.DeviceInformation.Interfaces;
using Mycelium.WorkerService.Core.DiskCleanup.Models;

namespace Mycelium.WorkerService.Core.DiskCleanup;

public class DiskCleanupModule(
    IConsumerConfig<DiskCleanupMessage> config,
    ILogger<DiskCleanupMessage> consumerLogger,
    ILogger<DiskCleanupModule> logger,
    IDiskCleaner cleaner,
    IDiskInformationRetriever diskInformationRetriever,
    MyceliumApiService myceliumApiService)
    : ConsumerBase<DiskCleanupMessage, DiskCleanupResultDto?>(config, consumerLogger)
{
    private readonly SemaphoreSlim _running = new(1, 1);

    protected override async Task<DiskCleanupResultDto?> OnMessageReceived(DiskCleanupMessage context)
    {
        if (!await _running.WaitAsync(0))
        {
            logger.LogWarning("Disk cleanup already running, request ignored");
            return null;
        }

        try
        {
            var startedAt = DateTime.UtcNow;
            DiskCleanupReport report;
            try
            {
                report = await cleaner.Clean(context, CancellationToken.None);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Disk cleanup failed");
                report = new DiskCleanupReport([new DiskCleanupTargetDto("cleanup", 0, 0, 0, [ex.Message])]);
            }

            var result = new DiskCleanupResultDto(startedAt, DateTime.UtcNow, report.Targets);

            await ReportAsync(result);
            await RefreshDisksAsync();

            return result;
        }
        finally
        {
            _running.Release();
        }
    }

    private async Task ReportAsync(DiskCleanupResultDto result)
    {
        try
        {
            await myceliumApiService.ReportDiskCleanupResultAsync(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Reporting disk cleanup result failed");
        }
    }

    private async Task RefreshDisksAsync()
    {
        try
        {
            await myceliumApiService.UpdateDiskInformationAsync(diskInformationRetriever.Retrieve());
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Refreshing disk information after cleanup failed");
        }
    }
}
