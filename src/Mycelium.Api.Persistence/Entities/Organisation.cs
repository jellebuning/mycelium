namespace Mycelium.Api.Persistence.Entities;

public sealed class Organisation
{
    public int Id { get; set; }
    public Guid Hash { get; set; }
    public ICollection<User> Users { get; set; } = new List<User>();
    public ICollection<Device> Devices { get; set; } = new List<Device>();

    public static Organisation CreateFor(User firstUser) => new()
    {
        Hash = Guid.NewGuid(),
        Users = new List<User> { firstUser }
    };

    public void AddDevice(Device device) => Devices.Add(device);
}
