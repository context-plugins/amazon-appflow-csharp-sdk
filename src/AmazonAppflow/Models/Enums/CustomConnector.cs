using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Operators supported by the custom connector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CustomConnector>))]
public sealed class CustomConnector : OpenStringEnum<CustomConnector>
{
    private CustomConnector(string value) : base(value)
    {
    }

    public static readonly CustomConnector Projection = new("PROJECTION");

    public static readonly CustomConnector LessThan = new("LESS_THAN");

    public static readonly CustomConnector GreaterThan = new("GREATER_THAN");

    public static readonly CustomConnector Contains = new("CONTAINS");

    public static readonly CustomConnector Between = new("BETWEEN");

    public static readonly CustomConnector LessThanOrEqualTo = new("LESS_THAN_OR_EQUAL_TO");

    public static readonly CustomConnector GreaterThanOrEqualTo = new("GREATER_THAN_OR_EQUAL_TO");

    public static readonly CustomConnector EqualTo = new("EQUAL_TO");

    public static readonly CustomConnector NotEqualTo = new("NOT_EQUAL_TO");

    public static readonly CustomConnector Addition = new("ADDITION");

    public static readonly CustomConnector Multiplication = new("MULTIPLICATION");

    public static readonly CustomConnector Division = new("DIVISION");

    public static readonly CustomConnector Subtraction = new("SUBTRACTION");

    public static readonly CustomConnector MaskAll = new("MASK_ALL");

    public static readonly CustomConnector MaskFirstN = new("MASK_FIRST_N");

    public static readonly CustomConnector MaskLastN = new("MASK_LAST_N");

    public static readonly CustomConnector ValidateNonNull = new("VALIDATE_NON_NULL");

    public static readonly CustomConnector ValidateNonZero = new("VALIDATE_NON_ZERO");

    public static readonly CustomConnector ValidateNonNegative = new("VALIDATE_NON_NEGATIVE");

    public static readonly CustomConnector ValidateNumeric = new("VALIDATE_NUMERIC");

    public static readonly CustomConnector NoOp = new("NO_OP");

    public TResult Match<TResult>(Func<TResult> onProjection,
        Func<TResult> onLessThan,
        Func<TResult> onGreaterThan,
        Func<TResult> onContains,
        Func<TResult> onBetween,
        Func<TResult> onLessThanOrEqualTo,
        Func<TResult> onGreaterThanOrEqualTo,
        Func<TResult> onEqualTo,
        Func<TResult> onNotEqualTo,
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
            _ when this == Contains => onContains(),
            _ when this == Between => onBetween(),
            _ when this == LessThanOrEqualTo => onLessThanOrEqualTo(),
            _ when this == GreaterThanOrEqualTo => onGreaterThanOrEqualTo(),
            _ when this == EqualTo => onEqualTo(),
            _ when this == NotEqualTo => onNotEqualTo(),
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
        Action onContains,
        Action onBetween,
        Action onLessThanOrEqualTo,
        Action onGreaterThanOrEqualTo,
        Action onEqualTo,
        Action onNotEqualTo,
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
        else if (this == Contains) onContains();
        else if (this == Between) onBetween();
        else if (this == LessThanOrEqualTo) onLessThanOrEqualTo();
        else if (this == GreaterThanOrEqualTo) onGreaterThanOrEqualTo();
        else if (this == EqualTo) onEqualTo();
        else if (this == NotEqualTo) onNotEqualTo();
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
