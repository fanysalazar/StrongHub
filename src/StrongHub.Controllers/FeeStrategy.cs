using StrongHub.Models;

namespace StrongHub.Controllers;

/// <summary>
/// Strategy pattern: each class is a different way to calculate the monthly fee.
/// PaymentController chooses one and uses it without knowing which one it is.
/// </summary>
public interface IFeeStrategy
{
    /// <summary>Name of the fee, shown in the invoice description.</summary>
    string GetName();

    /// <summary>Monthly amount that the member has to pay.</summary>
    decimal GetMonthlyFee(BasicUser member);
}

/// <summary>Fee of a member without personal trainer.</summary>
public class StandardFee : IFeeStrategy
{
    /// <summary>Name of the fee.</summary>
    public string GetName()
    {
        return "Standard fee";
    }

    /// <summary>Fixed amount of 25000.</summary>
    public decimal GetMonthlyFee(BasicUser member)
    {
        return 25000m;
    }
}

/// <summary>Fee of a member that has a personal trainer (more expensive).</summary>
public class PersonalTrainerFee : IFeeStrategy
{
    /// <summary>Name of the fee.</summary>
    public string GetName()
    {
        return "Personal trainer fee";
    }

    /// <summary>Fixed amount of 35000.</summary>
    public decimal GetMonthlyFee(BasicUser member)
    {
        return 35000m;
    }
}
