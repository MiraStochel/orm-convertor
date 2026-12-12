using Tests.Database;

namespace Tests.Combined;

/// <summary>
/// What SQL Server makes of the quoted constant T-SQL and HQL of NHibernate write for a date
/// and time with an offset, a GUID and a duration (decision 233): it converts the string into
/// the type of the value it is compared with or stands beside - which is why those targets
/// write the constant as the source did, and why the spelling of the model takes only forms it
/// reads the same as C# does. A moment without an offset it reads as UTC, where .NET reads it
/// by the offset of the machine; a duration it reads as a time of day, so a day or more fails,
/// and a column that stores a duration as a number refuses the string. An upgrade of the
/// server that converts otherwise fails here.
/// </summary>
[Collection(TestSchemaCollection.Name)]
public class TypedConstantServerTest(TestSchemaFixture fixture)
{
    private const string Declarations =
        """
        DECLARE @offset datetimeoffset(7) = '2025-03-31 10:20:30 +01:00',
                @guid uniqueidentifier = '6F9619FF-8B86-D011-B42D-00C04FC964FF',
                @time time(7) = '01:30:00',
                @ticks bigint = 54000000000,
                @nanos numeric(21) = 5400000000000,
                @noOffset datetimeoffset(7) = NULL, @noGuid uniqueidentifier = NULL, @noTime time(7) = NULL;
        """;

    [Theory]
    [InlineData("@offset = '2025-03-31 09:20:30 +00:00'", 1)]
    [InlineData("@offset = '2025-03-31T10:20:30+01:00'", 1)]
    [InlineData("@offset = '2025-03-31 10:20:30+01:00'", 1)]
    [InlineData("@offset = '2025-03-31T09:20:30Z'", 1)]
    [InlineData("@offset = '2025-03-31 10:20:30'", 0)]
    [InlineData("@guid = '6f9619ff-8b86-d011-b42d-00c04fc964ff'", 1)]
    [InlineData("@guid = '{6f9619ff-8b86-d011-b42d-00c04fc964ff}'", 1)]
    [InlineData("@time = '01:30:00'", 1)]
    [InlineData("@time = '01:30:00.0000000'", 1)]
    public void TheServerConvertsTheStringIntoTheTypeOfTheValue(string comparison, int holds)
    {
        Assert.Equal(holds, Scalar<int>($"{Declarations} SELECT CASE WHEN {comparison} THEN 1 ELSE 0 END"));
    }

    [Theory]
    [InlineData("COALESCE(@noOffset, '2025-03-31 10:20:30 +01:00')", "datetimeoffset")]
    [InlineData("COALESCE(@noGuid, '6f9619ff-8b86-d011-b42d-00c04fc964ff')", "uniqueidentifier")]
    [InlineData("COALESCE(@noTime, '01:30:00')", "time")]
    public void AStringBesideSuchAValueTakesItsType(string value, string type)
    {
        Assert.Equal(type, Scalar<string>($"{Declarations} SELECT CAST(SQL_VARIANT_PROPERTY({value}, 'BaseType') AS varchar(32))"));
    }

    [Theory]
    [InlineData("@time < '1.01:30:00'")]
    [InlineData("@time < '24:00:00'")]
    [InlineData("@ticks = '01:30:00'")]
    [InlineData("@nanos = '01:30:00'")]
    public void ADurationThatIsNoTimeOfDayFails(string comparison)
    {
        Assert.ThrowsAny<Microsoft.Data.SqlClient.SqlException>(
            () => Scalar<int>($"{Declarations} SELECT CASE WHEN {comparison} THEN 1 ELSE 0 END"));
    }

    private T Scalar<T>(string sql)
    {
        fixture.SkipIfUnavailable();

        using var connection = fixture.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return (T)command.ExecuteScalar()!;
    }
}
