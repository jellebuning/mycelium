namespace Mycelium.Api.Persistence.Entities;

[Flags]
public enum JobTriggers
{
    None = 0,
    OnStartup = 1,
    Scheduled = 2,
    OnCommand = 4
}
