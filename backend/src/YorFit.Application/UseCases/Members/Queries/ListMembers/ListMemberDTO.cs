using YorFit.Domain.ValuableObjects;

namespace YorFit.Application.UseCases.Members.Queries.ListMembers;

public record ListMemberDTO(
    Guid Id,
    string CodigoSocio,
    DateTimeOffset FechaIngreso,
    bool Estado,
    ListMemberPersonDTO Persona,
    ListMemberMembershipDTO Membresia
);

public record ListMemberPersonDTO(
    Guid Id,
    string Nombres,
    string Apellidos,
    IdentityDocumentType TipoDocumento,
    string NumeroDocumento,
    string CodigoPais,
    string NumeroNacional,
    string LineaDireccion1,
    string? LineaDireccion2,
    string Distrito,
    string Provincia,
    string? Referencia,
    string Pais,
    DateOnly FechaNacimiento,
    bool Activo
);

public record ListMemberMembershipDTO(
    Guid Id,
    Guid IdPlan,
    Guid? IdMembresiaAnterior,
    DateOnly FechaCompra,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    decimal PrecioBase,
    decimal DescuentoTotal,
    decimal PrecioFinal,
    string Moneda,
    string Estado
);
