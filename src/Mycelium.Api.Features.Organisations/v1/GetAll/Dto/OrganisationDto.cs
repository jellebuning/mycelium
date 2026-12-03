namespace Mycelium.Api.Features.Organisations.v1.GetAll.Dto;

public sealed class OrganisationDto
{
    public int Id { get; set; }
    public Guid Hash { get; set; }
    public List<OrganisationUserDto> Users { get; set; } = [];
    public List<OrganisationDeviceDto> Devices { get; set; } = [];
}
