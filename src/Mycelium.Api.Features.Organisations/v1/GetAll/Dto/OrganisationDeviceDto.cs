namespace Mycelium.Api.Features.Organisations.v1.GetAll.Dto;

public sealed class OrganisationDeviceDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public DateTime LastActive { get; set; }
}
