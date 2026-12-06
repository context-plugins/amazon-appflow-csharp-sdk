using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// The operation to be performed on the provided Dynatrace source fields.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Dynatrace>))]
public sealed class Dynatrace : OpenStringEnum<Dynatrace>
{
    private Dynatrace(string value) : base(value)
    {
    }

    public static readonly Dynatrace Projection = new("PROJECTION");

    public static readonly Dynatrace Between = new("BETWEEN");

    public static readonly Dynatrace EqualTo = new("EQUAL_TO");

    public static readonly Dynatrace Addition = new("ADDITION");

    public static readonly Dynatrace Multiplication = new("MULTIPLICATION");

    public static readonly Dynatrace Division = new("DIVISION");

    public static readonly Dynatrace Subtraction = new("SUBTRACTION");

    public static readonly Dynatrace MaskAll = new("MASK_ALL");

    public static readonly Dynatrace MaskFirstN = new("MASK_FIRST_N");

    public static readonly Dynatrace MaskLastN = new("MASK_LAST_N");

    public static readonly Dynatrace ValidateNonNull = new("VALIDATE_NON_NULL");

    public static readonly Dynatrace ValidateNonZero = new("VALIDATE_NON_ZERO");

    public static readonly Dynatrace ValidateNonNegative = new("VALIDATE_NON_NEGATIVE");

    public static readonly Dynatrace ValidateNumeric = new("VALIDATE_NUMERIC");

    public static readonly Dynatrace NoOp = new("NO_OP");

    public TResult Match<TResult>(Func<TResult> onProjection,
        Func<TResult> onBetween,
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
            _ when this == Between => onBetween(),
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
        Action onBetween,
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
        else if (this == Between) onBetween();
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
