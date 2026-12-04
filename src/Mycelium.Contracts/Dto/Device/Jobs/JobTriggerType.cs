namespace Mycelium.Contracts.Dto.Device.Jobs;

[Flags]
public enum JobTriggerType
{
    None = 0,
    OnStartup = 1,
    Scheduled = 2,
    OnCommand = 4
}
