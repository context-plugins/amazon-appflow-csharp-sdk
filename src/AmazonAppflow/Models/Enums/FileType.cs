using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Indicates the file type that Amazon AppFlow places in the Amazon S3 bucket.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileType>))]
public sealed class FileType : OpenStringEnum<FileType>
{
    private FileType(string value) : base(value)
    {
    }

    public static readonly FileType Csv = new("CSV");

    public static readonly FileType Json = new("JSON");

    public static readonly FileType Parquet = new("PARQUET");

    public TResult Match<TResult>(Func<TResult> onCsv,
        Func<TResult> onJson,
        Func<TResult> onParquet,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Csv => onCsv(),
            _ when this == Json => onJson(),
            _ when this == Parquet => onParquet(),
            _ => otherwise(Value)
        };

    public void Match(Action onCsv, Action onJson, Action onParquet, Action<string> otherwise)
    {
        if (this == Csv) onCsv();
        else if (this == Json) onJson();
        else if (this == Parquet) onParquet();
        else otherwise(Value);
    }
}
