using AbstractWrappers.Diagnostics;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;

namespace JavaEntityParsing;

/// <summary>
/// The scalar a Java target writes for a scalar of the model over a column of SQL Server
/// (decision 254): the Java type the driver and the framework read the column into, where the
/// language counterpart of decision 071 would read it into something else. Asked by the entity
/// builders for a property and by the query builders for a column and a parameter, so that a
/// property and the parameter compared with it are written alike.
///
/// <list type="bullet">
/// <item>A byte is a short. The model's byte is the tinyint of SQL Server and C#'s byte, both
/// unsigned up to 255; Java's byte is signed, and Hibernate 7.4.5, EclipseLink 5.0.0 and MyBatis
/// 3.5.19 read 200 into it as -56 without a word. A short holds every value of either, and the three
/// frameworks read and bind it over a tinyint (ColumnTypeClaimsTest of the three packages).</item>
/// <item>A duration over a column of the type time is a time of day. .NET reads a time column
/// into a TimeSpan; Java has no duration over it: Hibernate takes a Duration for a number and
/// fails on the time, EclipseLink does not convert it and MyBatis has no type handler for it,
/// while all three read a LocalTime.</item>
/// <item>A GUID is a string where the implementation does not read a UUID: EclipseLink takes a
/// java.util.UUID for a byte array, fails to read the uniqueidentifier and binds one that finds
/// no row; the text the driver hands over reads and binds (decision 254, for MyBatis decision
/// 210).</item>
/// </list>
/// </summary>
public static class JavaColumnScalar
{
    /// <summary>The scalar written for <paramref name="scalar"/> over a column of the family <paramref name="column"/>, null where nobody states it.</summary>
    public static ScalarType Of(ScalarType scalar, DatabaseType? column, bool guidAsText) => scalar switch
    {
        ScalarType.Byte => ScalarType.Short,
        ScalarType.Duration when column == DatabaseType.Time => ScalarType.TimeOfDay,
        ScalarType.Guid when guidAsText => ScalarType.String,
        _ => scalar,
    };

    /// <summary>The language type of a property as written: a scalar through <see cref="Of(ScalarType, DatabaseType?, bool)"/>, anything else as it is.</summary>
    public static LangType Of(LangType type, DatabaseType? column, bool guidAsText)
        => type is { Category: LangTypeCategory.Scalar, ScalarType: { } scalar } && Of(scalar, column, guidAsText) is var written && written != scalar
            ? LangType.Scalar(written, type.IsNullable)
            : type;

    /// <summary>
    /// The record of a duration written as a time of day: the value is the same, the type is the
    /// one Java reads a time column into, so a convention of the target rather than a loss.
    /// </summary>
    public static ConversionRecord TimeOfDayRecord(ORMEnum framework, string entity, string property) => new()
    {
        Kind = ConversionRecordKind.Convention,
        Framework = framework,
        Artifact = ConversionContentType.JavaEntity,
        Entity = entity,
        Property = property,
        Reason = $"The column is a time, which {framework} reads into a time of day and not into a Duration, so the property is a LocalTime holding the same value.",
    };

    /// <summary>The record of a GUID written as the String of its text (decision 210 for MyBatis, 254 for EclipseLink).</summary>
    public static ConversionRecord GuidAsTextRecord(ORMEnum framework, string entity, string property, string why) => new()
    {
        Kind = ConversionRecordKind.Loss,
        Framework = framework,
        Artifact = ConversionContentType.JavaEntity,
        Entity = entity,
        Property = property,
        Reason = $"{why}, so the property is a String holding the text of the value, which is what the driver hands a uniqueidentifier over as; the type UUID was dropped.",
    };
}
