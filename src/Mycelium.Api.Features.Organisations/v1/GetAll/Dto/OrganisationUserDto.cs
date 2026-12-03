namespace Mycelium.Api.Features.Organisations.v1.GetAll.Dto;

public sealed class OrganisationUserDto
{
    public int Id { get; set; }
    public required string Email { get; set; }
}
