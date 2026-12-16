using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace BoxOffice;

public static class FindMayEventsQuery
{
    public static List<dynamic> FindMayEvents(IDbConnection connection)
    {
        return connection.Query(
            """
            SELECT e.EventId, e.Title
            FROM {{schema}}.Events AS e
            WHERE e.StartsAt >= '2025-05-01' AND e.StartsAt < '2025-06-01'
            """).ToList();
    }
}
