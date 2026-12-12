using AbstractWrappers;
using AbstractWrappers.Descriptors;
using AbstractWrappers.Diagnostics;
using DapperWrappers;
using EFCoreWrappers;
using Model;
using Model.AbstractRepresentation;
using Model.AbstractRepresentation.Enums;
using NHibernateWrappers;

namespace Tests.Combined;

/// <summary>
/// The constants of the value types C# has no literal for, in a LINQ source (decisions 024,
/// 071, 233). The LINQ writer gives each as a <c>Parse("…")</c> of its type - DateTime,
/// DateOnly, TimeOnly, DateTimeOffset, TimeSpan, Guid -, so the reader takes those back, and a
/// user writes the constructors of the moment, the date, the time of day, the duration and the
/// GUID. What the parser cannot evaluate, or what would be another value on another machine or
/// in another target, is refused by a record that names it; the lift <c>(T?)x</c> of every one
/// of the six reads as the value it stands over. Both LINQ readers share the code, so each fact
/// is held over both.
/// </summary>
public class LinqTypedConstantTest
{
    private static EntityMap Customers()
    {
        var id = new Property { Name = "CustomerID", Type = LangType.Scalar(ScalarType.Int) };
        var opened = new Property { Name = "OpenedAt", Type = LangType.Scalar(ScalarType.DateTime) };
        var since = new Property { Name = "Since", Type = LangType.Scalar(ScalarType.Date) };
        var opensAt = new Property { Name = "OpensAt", Type = LangType.Scalar(ScalarType.TimeOfDay) };
        var stamp = new Property { Name = "Stamp", Type = LangType.Scalar(ScalarType.DateTimeOffset) };
        var elapsed = new Property { Name = "Elapsed", Type = LangType.Scalar(ScalarType.Duration) };
        var token = new Property { Name = "Token", Type = LangType.Scalar(ScalarType.Guid) };

        return new EntityMap
        {
            Entity = new Entity { Name = "Customer", Properties = [id, opened, since, opensAt, stamp, elapsed, token] },
            Table = "Customers",
            Schema = "Sales",
            PropertyMaps =
            [
                new PropertyMap { Property = id, ColumnName = "CustomerID" },
                new PropertyMap { Property = opened, ColumnName = "OpenedAt" },
                new PropertyMap { Property = since, ColumnName = "Since" },
                new PropertyMap { Property = opensAt, ColumnName = "OpensAt" },
                new PropertyMap { Property = stamp, ColumnName = "Stamp" },
                new PropertyMap { Property = elapsed, ColumnName = "Elapsed" },
                new PropertyMap { Property = token, ColumnName = "Token" },
            ],
        };
    }

    private static AbstractQueryBuilder Parse(AbstractQueryBuilder builder, string chain, bool nhibernate)
    {
        builder.EntityMaps = [Customers()];
        LinqParsing.LinqQueryParser parser = nhibernate
            ? new NHibernateLinqQueryParser(() => builder)
            : new EFCoreLinqQueryParser(() => builder);
        parser.Parse(
            ConversionContentType.CSharpQuery,
            $$"""
            public void Query()
            {
                var q = {{(nhibernate ? "session.Query<Customer>()" : "ctx.Customers")}}{{chain}}.ToList();
            }
            """,
            [Customers()]);
        return builder;
    }

    private static AbstractQueryBuilder Where(AbstractQueryBuilder builder, string predicate, bool nhibernate)
        => Parse(builder, $".Where(c => {predicate})", nhibernate);

    private static AbstractQueryBuilder Select(AbstractQueryBuilder builder, string value, bool nhibernate)
        => Parse(builder, $".Select(c => new {{ Id = c.CustomerID, Value = {value} }})", nhibernate);

    private static string Artifact(AbstractQueryBuilder builder, ConversionContentType type)
    {
        var outputs = builder.Build();
        Assert.DoesNotContain(builder.Records, r => r.Kind is ConversionRecordKind.Failure or ConversionRecordKind.Loss);
        return outputs.Single(s => s.ContentType == type).Content;
    }

    // ---- What the reader reads --------------------------------------------------------

    /// <summary>
    /// Every form of a constant the reader takes, and the constant it becomes - the spelling
    /// the model carries, which T-SQL writes quoted.
    /// </summary>
    [Theory]
    [InlineData("c.OpenedAt > DateTime.Parse(\"2025-03-31 10:20:30\")", "c.OpenedAt > '2025-03-31 10:20:30'")]
    [InlineData("c.OpenedAt > DateTime.Parse(\"2025-03-31\")", "c.OpenedAt > '2025-03-31 00:00:00'")]
    [InlineData("c.OpenedAt > System.DateTime.Parse(\"2025-03-31T10:20:30.1234567\")", "c.OpenedAt > '2025-03-31 10:20:30.1234567'")]
    [InlineData("c.OpenedAt > new DateTime(2025, 3, 31, 10, 20, 30)", "c.OpenedAt > '2025-03-31 10:20:30'")]
    [InlineData("c.Since >= DateOnly.Parse(\"2025-03-31\")", "c.Since >= '2025-03-31'")]
    [InlineData("c.Since >= new DateOnly(2025, 3, 31)", "c.Since >= '2025-03-31'")]
    [InlineData("c.Since >= new global::System.DateOnly(2025, 3, 31)", "c.Since >= '2025-03-31'")]
    [InlineData("c.OpensAt < TimeOnly.Parse(\"08:30:00\")", "c.OpensAt < '08:30:00'")]
    [InlineData("c.OpensAt < TimeOnly.Parse(\"08:30\")", "c.OpensAt < '08:30:00'")]
    [InlineData("c.OpensAt < new TimeOnly(8, 30)", "c.OpensAt < '08:30:00'")]
    [InlineData("c.OpensAt < new TimeOnly(8, 30, 15)", "c.OpensAt < '08:30:15'")]
    [InlineData("c.OpensAt < new TimeOnly(8, 30, 15, 250)", "c.OpensAt < '08:30:15.250'")]
    [InlineData("c.Stamp > DateTimeOffset.Parse(\"2025-03-31 10:20:30 +01:00\")", "c.Stamp > '2025-03-31 10:20:30 +01:00'")]
    [InlineData("c.Stamp > DateTimeOffset.Parse(\"2025-03-31T10:20:30.5-02:00\")", "c.Stamp > '2025-03-31 10:20:30.5 -02:00'")]
    [InlineData("c.Stamp > DateTimeOffset.Parse(\"2025-03-31T09:20:30Z\")", "c.Stamp > '2025-03-31 09:20:30 +00:00'")]
    [InlineData("c.Token == Guid.Parse(\"6F9619FF-8B86-D011-B42D-00C04FC964FF\")", "c.Token = '6f9619ff-8b86-d011-b42d-00c04fc964ff'")]
    [InlineData("c.Token == new Guid(\"{6f9619ff-8b86-d011-b42d-00c04fc964ff}\")", "c.Token = '6f9619ff-8b86-d011-b42d-00c04fc964ff'")]
    [InlineData("c.Elapsed > TimeSpan.Parse(\"01:30:00\")", "c.Elapsed > '01:30:00'")]
    [InlineData("c.Elapsed > TimeSpan.Parse(\"01:30:00.25\")", "c.Elapsed > '01:30:00.25'")]
    [InlineData("c.Elapsed > new TimeSpan(1, 30, 0)", "c.Elapsed > '01:30:00'")]
    public void AConstantIsRead(string predicate, string written)
    {
        foreach (var nhibernate in new[] { false, true })
        {
            Assert.Contains(
                $"WHERE {written}",
                Artifact(Where(new DapperSqlQueryBuilder(), predicate, nhibernate), ConversionContentType.SqlQuery));
        }
    }

    /// <summary>
    /// The identity direction: what the LINQ writer writes for a constant of the six is what
    /// the reader reads, so EF Core → EF Core comes back as the same text.
    /// </summary>
    [Theory]
    [InlineData("c.OpenedAt > DateTime.Parse(\"2025-03-31 10:20:30\")")]
    [InlineData("c.Since >= DateOnly.Parse(\"2025-03-31\")")]
    [InlineData("c.OpensAt < TimeOnly.Parse(\"08:30:00\")")]
    [InlineData("c.Stamp > DateTimeOffset.Parse(\"2025-03-31 10:20:30 +01:00\")")]
    [InlineData("c.Token == Guid.Parse(\"6f9619ff-8b86-d011-b42d-00c04fc964ff\")")]
    [InlineData("c.Elapsed > TimeSpan.Parse(\"01:30:00\")")]
    public void WhatTheLinqWriterWritesReadsBack(string predicate)
    {
        Assert.Contains(predicate, Artifact(Where(new EFCoreLinqQueryBuilder(), predicate, nhibernate: false), ConversionContentType.CSharpQuery));
    }

    /// <summary>A constant under the name of a member is a projected column (decision 113), and the six are such constants.</summary>
    [Theory]
    [InlineData("DateOnly.Parse(\"2025-03-31\")", "'2025-03-31' AS Value")]
    [InlineData("Guid.Parse(\"6f9619ff-8b86-d011-b42d-00c04fc964ff\")", "'6f9619ff-8b86-d011-b42d-00c04fc964ff' AS Value")]
    public void AConstantIsProjectedUnderItsName(string value, string written)
    {
        Assert.Contains(written, Artifact(Select(new DapperSqlQueryBuilder(), value, nhibernate: false), ConversionContentType.SqlQuery));
    }

    /// <summary>
    /// The lift the LINQ writer puts on a value C# types as holding one where the row may be
    /// absent converts nothing, for each of the six types alike, and reads as the value.
    /// </summary>
    [Theory]
    [InlineData("(DateTime?)c.OpenedAt ?? c.OpenedAt", "COALESCE(c.OpenedAt, c.OpenedAt)")]
    [InlineData("(DateOnly?)c.Since ?? c.Since", "COALESCE(c.Since, c.Since)")]
    [InlineData("(TimeOnly?)c.OpensAt ?? c.OpensAt", "COALESCE(c.OpensAt, c.OpensAt)")]
    [InlineData("(DateTimeOffset?)c.Stamp ?? c.Stamp", "COALESCE(c.Stamp, c.Stamp)")]
    [InlineData("(TimeSpan?)c.Elapsed ?? c.Elapsed", "COALESCE(c.Elapsed, c.Elapsed)")]
    [InlineData("(System.Guid?)c.Token ?? Guid.Parse(\"6f9619ff-8b86-d011-b42d-00c04fc964ff\")", "COALESCE(c.Token, '6f9619ff-8b86-d011-b42d-00c04fc964ff')")]
    public void TheLiftOfEveryValueTypeWithoutALiteralReadsAsTheValue(string value, string written)
    {
        foreach (var nhibernate in new[] { false, true })
        {
            Assert.Contains(written, Artifact(Select(new DapperSqlQueryBuilder(), value, nhibernate), ConversionContentType.SqlQuery));
        }
    }

    // ---- What stays unread, and how the record says so ---------------------------------

    /// <summary>
    /// A filter over a value the reader does not read refuses the artifact (decision 070),
    /// and the record names that value, not just the predicate around it: a string .NET would
    /// read by the culture or the offset of the machine, a duration of a day or more, which
    /// EF Core would write without its days, a value computed, a construction of no real value.
    /// </summary>
    [Theory]
    [InlineData("c.OpenedAt > DateTime.Parse(\"yesterday\")", "does not read as a date or a date with a time of day")]
    [InlineData("c.OpenedAt > DateTime.Parse(\"31.03.2025\")", "does not read as a date or a date with a time of day")]
    [InlineData("c.Since > DateOnly.Parse(\"2025-03-31 10:00\")", "does not read as a date")]
    [InlineData("c.Stamp > DateTimeOffset.Parse(\"2025-03-31 10:20:30\")", "does not read as a date with a time of day and an offset from UTC")]
    [InlineData("c.Elapsed > TimeSpan.Parse(\"1.01:30:00\")", "does not read as a duration under a day")]
    [InlineData("c.Elapsed > TimeSpan.Parse(\"-01:30:00\")", "does not read as a duration under a day")]
    [InlineData("c.Token == Guid.Parse(\"6f9619ff8b86d011b42d00c04fc964ff\")", "does not read as a GUID")]
    [InlineData("c.OpenedAt > DateTime.Parse(text)", "is not a DateTime.Parse of one string literal")]
    [InlineData("c.OpenedAt > DateTime.Parse(\"2025-03-31\", CultureInfo.InvariantCulture)", "is not a DateTime.Parse of one string literal")]
    [InlineData("c.Since > DateOnly.FromDateTime(new DateTime(2025, 3, 31))", "the method FromDateTime()")]
    [InlineData("c.Token == Guid.NewGuid()", "the method NewGuid()")]
    [InlineData("c.Since > new DateOnly(2025, 2, 30)", "the construction 'new DateOnly(2025, 2, 30)'")]
    [InlineData("c.OpensAt > new TimeOnly(25, 0)", "the construction 'new TimeOnly(25, 0)'")]
    [InlineData("c.OpenedAt > new DateTime(2025, month, 1)", "the construction 'new DateTime(2025, month, 1)'")]
    [InlineData("c.Elapsed > new TimeSpan(25, 0, 0)", "the construction 'new TimeSpan(25, 0, 0)'")]
    [InlineData("c.Elapsed > new TimeSpan(1, 0, 0, 0)", "the construction 'new TimeSpan(1, 0, 0, 0)'")]
    [InlineData("c.Stamp > new DateTimeOffset(2025, 3, 31, 10, 20, 30, TimeSpan.Zero)", "the construction 'new DateTimeOffset(")]
    [InlineData("c.Token == new Guid(text)", "the construction 'new Guid(text)'")]
    public void AFilterOverAValueTheReaderDoesNotReadIsRefusedByName(string predicate, string named)
    {
        foreach (var nhibernate in new[] { false, true })
        {
            var builder = Where(new DapperSqlQueryBuilder(), predicate, nhibernate);

            Assert.Empty(builder.Build());
            var failure = Assert.Single(builder.Records, r => r.Kind == ConversionRecordKind.Failure);
            Assert.Contains(named, failure.Reason);
            Assert.DoesNotContain("a construct the condition tree cannot carry", failure.Reason);
        }
    }

    /// <summary>
    /// A projected value the reader does not read is dropped with a record that is one
    /// sentence: the expression, what it uses, and that it was dropped.
    /// </summary>
    [Theory]
    [InlineData("DateTimeOffset.Parse(\"2025-03-31 10:20:30\")", "which does not read as a date with a time of day and an offset from UTC in the ISO 8601 form, and was dropped.")]
    [InlineData("(decimal?)c.CustomerID", "uses the cast '(decimal?)c.CustomerID', which is not one of the conversions the vocabulary of expressions carries, and was dropped.")]
    public void ADroppedProjectionIsRecordedInOneSentence(string value, string ending)
    {
        foreach (var nhibernate in new[] { false, true })
        {
            var builder = Select(new DapperSqlQueryBuilder(), value, nhibernate);
            builder.Build();

            var loss = Assert.Single(builder.Records, r => r.Kind == ConversionRecordKind.Loss);
            Assert.StartsWith($"The projected expression '{value}' uses ", loss.Reason);
            Assert.EndsWith(ending, loss.Reason);
        }
    }
}
