using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// The type of metadata catalog that Amazon AppFlow used for the associated flow run. This parameter returns the following value: GLUE The metadata catalog is provided by the Glue Data Catalog. Glue includes the Glue Data Catalog as a component.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CatalogType>))]
public sealed class CatalogType : OpenStringEnum<CatalogType>
{
    private CatalogType(string value) : base(value)
    {
    }

    public static readonly CatalogType Glue = new("GLUE");

    public TResult Match<TResult>(Func<TResult> onGlue, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Glue => onGlue(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlue, Action<string> otherwise)
    {
        if (this == Glue) onGlue();
        else otherwise(Value);
    }
}
