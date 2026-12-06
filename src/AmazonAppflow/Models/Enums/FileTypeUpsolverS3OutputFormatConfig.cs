using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Indicates the file type that Amazon AppFlow places in the Upsolver Amazon S3 bucket.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FileTypeUpsolverS3OutputFormatConfig>))]
public sealed class FileTypeUpsolverS3OutputFormatConfig : OpenStringEnum<FileTypeUpsolverS3OutputFormatConfig>
{
    private FileTypeUpsolverS3OutputFormatConfig(string value) : base(value)
    {
    }

    public static readonly FileTypeUpsolverS3OutputFormatConfig Csv = new("CSV");

    public static readonly FileTypeUpsolverS3OutputFormatConfig Json = new("JSON");

    public static readonly FileTypeUpsolverS3OutputFormatConfig Parquet = new("PARQUET");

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
