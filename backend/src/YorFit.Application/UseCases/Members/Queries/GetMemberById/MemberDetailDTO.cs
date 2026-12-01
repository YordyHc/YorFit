namespace YorFit.Application.UseCases.Members.Queries.GetMemberById;

public record MemberDetailDTO(
    Guid Id,
    Guid IdPersona,
    string CodigoSocio,
    DateTimeOffset FechaIngreso,
    bool Estado
);
