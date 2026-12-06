using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// The operation to be performed on the provided Singular source fields.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Singular>))]
public sealed class Singular : OpenStringEnum<Singular>
{
    private Singular(string value) : base(value)
    {
    }

    public static readonly Singular Projection = new("PROJECTION");

    public static readonly Singular EqualTo = new("EQUAL_TO");

    public static readonly Singular Addition = new("ADDITION");

    public static readonly Singular Multiplication = new("MULTIPLICATION");

    public static readonly Singular Division = new("DIVISION");

    public static readonly Singular Subtraction = new("SUBTRACTION");

    public static readonly Singular MaskAll = new("MASK_ALL");

    public static readonly Singular MaskFirstN = new("MASK_FIRST_N");

    public static readonly Singular MaskLastN = new("MASK_LAST_N");

    public static readonly Singular ValidateNonNull = new("VALIDATE_NON_NULL");

    public static readonly Singular ValidateNonZero = new("VALIDATE_NON_ZERO");

    public static readonly Singular ValidateNonNegative = new("VALIDATE_NON_NEGATIVE");

    public static readonly Singular ValidateNumeric = new("VALIDATE_NUMERIC");

    public static readonly Singular NoOp = new("NO_OP");

    public TResult Match<TResult>(Func<TResult> onProjection,
        Func<TResult> onEqualTo,
        Func<TResult> onAddition,
        Func<TResult> onMultiplication,
        Func<TResult> onDivision,
        Func<TResult> onSubtraction,
        Func<TResult> onMaskAll,
        Func<TResult> onMaskFirstN,
        Func<TResult> onMaskLastN,
        Func<TResult> onValidateNonNull,
        Func<TResult> onValidateNonZero,
        Func<TResult> onValidateNonNegative,
        Func<TResult> onValidateNumeric,
        Func<TResult> onNoOp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Projection => onProjection(),
            _ when this == EqualTo => onEqualTo(),
            _ when this == Addition => onAddition(),
            _ when this == Multiplication => onMultiplication(),
            _ when this == Division => onDivision(),
            _ when this == Subtraction => onSubtraction(),
            _ when this == MaskAll => onMaskAll(),
            _ when this == MaskFirstN => onMaskFirstN(),
            _ when this == MaskLastN => onMaskLastN(),
            _ when this == ValidateNonNull => onValidateNonNull(),
            _ when this == ValidateNonZero => onValidateNonZero(),
            _ when this == ValidateNonNegative => onValidateNonNegative(),
            _ when this == ValidateNumeric => onValidateNumeric(),
            _ when this == NoOp => onNoOp(),
            _ => otherwise(Value)
        };

    public void Match(Action onProjection,
        Action onEqualTo,
        Action onAddition,
        Action onMultiplication,
        Action onDivision,
        Action onSubtraction,
        Action onMaskAll,
        Action onMaskFirstN,
        Action onMaskLastN,
        Action onValidateNonNull,
        Action onValidateNonZero,
        Action onValidateNonNegative,
        Action onValidateNumeric,
        Action onNoOp,
        Action<string> otherwise)
    {
        if (this == Projection) onProjection();
        else if (this == EqualTo) onEqualTo();
        else if (this == Addition) onAddition();
        else if (this == Multiplication) onMultiplication();
        else if (this == Division) onDivision();
        else if (this == Subtraction) onSubtraction();
        else if (this == MaskAll) onMaskAll();
        else if (this == MaskFirstN) onMaskFirstN();
        else if (this == MaskLastN) onMaskLastN();
        else if (this == ValidateNonNull) onValidateNonNull();
        else if (this == ValidateNonZero) onValidateNonZero();
        else if (this == ValidateNonNegative) onValidateNonNegative();
        else if (this == ValidateNumeric) onValidateNumeric();
        else if (this == NoOp) onNoOp();
        else otherwise(Value);
    }
}
