using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Determines the format of the prefix, and whether it applies to the file name, file path, or both.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrefixType>))]
public sealed class PrefixType : OpenStringEnum<PrefixType>
{
    private PrefixType(string value) : base(value)
    {
    }

    public static readonly PrefixType Filename = new("FILENAME");

    public static readonly PrefixType Path = new("PATH");

    public static readonly PrefixType PathAndFilename = new("PATH_AND_FILENAME");

    public TResult Match<TResult>(Func<TResult> onFilename,
        Func<TResult> onPath,
        Func<TResult> onPathAndFilename,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Filename => onFilename(),
            _ when this == Path => onPath(),
            _ when this == PathAndFilename => onPathAndFilename(),
            _ => otherwise(Value)
        };

    public void Match(Action onFilename, Action onPath, Action onPathAndFilename, Action<string> otherwise)
    {
        if (this == Filename) onFilename();
        else if (this == Path) onPath();
        else if (this == PathAndFilename) onPathAndFilename();
        else otherwise(Value);
    }
}
