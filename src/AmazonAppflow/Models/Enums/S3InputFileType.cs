using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// The file type that Amazon AppFlow gets from your Amazon S3 bucket.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<S3InputFileType>))]
public sealed class S3InputFileType : OpenStringEnum<S3InputFileType>
{
    private S3InputFileType(string value) : base(value)
    {
    }

    public static readonly S3InputFileType Csv = new("CSV");

    public static readonly S3InputFileType Json = new("JSON");

    public TResult Match<TResult>(Func<TResult> onCsv, Func<TResult> onJson, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Csv => onCsv(),
            _ when this == Json => onJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onCsv, Action onJson, Action<string> otherwise)
    {
        if (this == Csv) onCsv();
        else if (this == Json) onJson();
        else otherwise(Value);
    }
}
