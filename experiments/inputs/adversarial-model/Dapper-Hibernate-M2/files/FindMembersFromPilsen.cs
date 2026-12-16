using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class FindMembersFromPilsenQuery
{
    public static List<dynamic> FindMembersFromPilsen(IDbConnection connection)
    {
        return connection.Query(
            """
            SELECT m.MemberId, m.FullName
            FROM {{schema}}.Members AS m
            WHERE m.City = N'Plzeň'
            """).ToList();
    }
}
