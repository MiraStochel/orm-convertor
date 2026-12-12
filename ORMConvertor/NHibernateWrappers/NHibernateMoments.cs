using AbstractWrappers;
using Common.Naming;
using Model.QueryInstructions.Conditions;

namespace NHibernateWrappers;

/// <summary>
/// What the HQL and the native SQL of NHibernate do alike with a moment compared with a
/// datetime column (decision 238): NHibernate 5.7.0 binds a DateTime as a datetime2, whatever
/// the type SetParameter names and the conversion HQL writes, and SQL Server compares a
/// datetime column with it only after converting the column, whose three hundredths of a
/// second no decimal fraction equals (measured, Combined/MomentBindingTest). The native SQL
/// converts the parameter into a datetime; what neither form reaches is refused.
/// </summary>
internal static class NHibernateMoments
{
    /// <summary>
    /// The reason a query is refused, or null: a collection of moments against a datetime
    /// column - SetParameterList expands it into placeholders no conversion stands around -,
    /// and a moment against a datetime column and another moment at once, which one binding
    /// cannot answer.
    /// </summary>
    public static string? Refused(IEnumerable<QueryParameter> parameters, Func<QueryParameter, DatetimeComparison> comparison)
    {
        foreach (var parameter in parameters)
        {
            var name = QueryParameterNaming.IdentifierFor(parameter);
            switch (comparison(parameter))
            {
                case DatetimeComparison.Datetime when parameter.IsCollection:
                    return $"NHibernate binds a moment as a datetime2, which SQL Server compares with a datetime only after converting the column, and the collection parameter '{name}' compared with a datetime column has no conversion into a datetime in the place of IN's list; no artifact was generated.";
                case DatetimeComparison.DatetimeAndAnotherMoment:
                    return $"The moment parameter '{name}' is compared with a datetime column, against which NHibernate's datetime2 has to be converted into a datetime, and with another moment, against which it must not be; one binding cannot answer both, so no artifact was generated.";
            }
        }

        return null;
    }
}
