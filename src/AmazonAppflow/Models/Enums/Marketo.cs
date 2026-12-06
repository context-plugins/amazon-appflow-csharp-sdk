using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// The operation to be performed on the provided Marketo source fields.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Marketo>))]
public sealed class Marketo : OpenStringEnum<Marketo>
{
    private Marketo(string value) : base(value)
    {
    }

    public static readonly Marketo Projection = new("PROJECTION");

    public static readonly Marketo LessThan = new("LESS_THAN");

    public static readonly Marketo GreaterThan = new("GREATER_THAN");

    public static readonly Marketo Between = new("BETWEEN");

    public static readonly Marketo Addition = new("ADDITION");

    public static readonly Marketo Multiplication = new("MULTIPLICATION");

    public static readonly Marketo Division = new("DIVISION");

    public static readonly Marketo Subtraction = new("SUBTRACTION");

    public static readonly Marketo MaskAll = new("MASK_ALL");

    public static readonly Marketo MaskFirstN = new("MASK_FIRST_N");

    public static readonly Marketo MaskLastN = new("MASK_LAST_N");

    public static readonly Marketo ValidateNonNull = new("VALIDATE_NON_NULL");

    public static readonly Marketo ValidateNonZero = new("VALIDATE_NON_ZERO");

    public static readonly Marketo ValidateNonNegative = new("VALIDATE_NON_NEGATIVE");

    public static readonly Marketo ValidateNumeric = new("VALIDATE_NUMERIC");

    public static readonly Marketo NoOp = new("NO_OP");

    public TResult Match<TResult>(Func<TResult> onProjection,
        Func<TResult> onLessThan,
        Func<TResult> onGreaterThan,
        Func<TResult> onBetween,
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
            _ when this == LessThan => onLessThan(),
            _ when this == GreaterThan => onGreaterThan(),
            _ when this == Between => onBetween(),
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
        Action onLessThan,
        Action onGreaterThan,
        Action onBetween,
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
        else if (this == LessThan) onLessThan();
        else if (this == GreaterThan) onGreaterThan();
        else if (this == Between) onBetween();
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
