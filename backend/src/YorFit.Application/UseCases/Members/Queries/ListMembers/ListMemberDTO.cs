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
    string Nombres,
    string Apellidos,
    DateOnly FechaNacimiento
);

public record ListMemberMembershipDTO(
    DateOnly FechaInicio,
    DateOnly FechaFin,
    string Estado
);
