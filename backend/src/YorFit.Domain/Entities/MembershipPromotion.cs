using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Domain.Entities;

public class MembershipPromotion
{
    public Guid IdMembresia { get; private set; }
    public Guid IdPromocion { get; private set; }
    public Money DescuentoAplicado { get; private set; } = default!;

    public static MembershipPromotion Crear(
        Membership membresia,
        Guid idPromocion,
        Money descuentoAplicado)
    {
        if (membresia is null)
            throw new BusinessRuleException("La membresía es requerida.");

        if (idPromocion == Guid.Empty)
            throw new BusinessRuleException("La promoción es requerida.");

        if (descuentoAplicado is null)
            throw new BusinessRuleException("El descuento aplicado es requerido.");

        if (descuentoAplicado.Amount <= 0 || descuentoAplicado.Amount > 9_999_999_999.99m ||
            decimal.Round(descuentoAplicado.Amount, 2) != descuentoAplicado.Amount)
            throw new BusinessRuleException("El descuento aplicado debe ser positivo y tener como máximo dos decimales.");

        if (!string.Equals(descuentoAplicado.Currency, membresia.PrecioBase.Currency, StringComparison.Ordinal))
            throw new BusinessRuleException("La moneda del descuento debe coincidir con la moneda de la membresía.");

        if (descuentoAplicado.Amount > membresia.PrecioBase.Amount - membresia.DescuentoTotal.Amount)
            throw new BusinessRuleException("El descuento aplicado no puede exceder el saldo de la membresía.");

        return new MembershipPromotion
        {
            IdMembresia = membresia.Id,
            IdPromocion = idPromocion,
            DescuentoAplicado = descuentoAplicado
        };
    }
}
