FILE: Harbour.cs | CSharpEntity
```csharp
using System;

namespace Harbour;

public class Shipper
{
    public int ShipperId { get; set; }
    public string FullName { get; set; }
    public string? Remarks { get; set; }
}

public class Voyage
{
    public int PortId { get; set; }
    public int VoyageId { get; set; }
    public int ShipperId { get; set; }
    public DateTime DepartedAt { get; set; }
    public bool IsAborted { get; set; }
}

public class Container
{
    public int PortId { get; set; }
    public int VoyageId { get; set; }
    public int SlotNumber { get; set; }
    public int CargoId { get; set; }
    public string Contents { get; set; }
    public int Pieces { get; set; }
    public decimal Weight { get; set; }
}

public class Cargo
{
    public int CargoId { get; set; }
    public string CargoName { get; set; }
    public string TariffCode { get; set; }
    public decimal Rate { get; set; }
    public bool IsHazardous { get; set; }
}
```

FILE: ListContainerContentsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Harbour;

public static class ListContainerContentsQuery
{
    public static List<dynamic> ListContainerContents(IDbConnection connection)
    {
        const string sql = @"
            SELECT ct.Contents AS Goods, ct.Pieces AS Amount
            FROM {{schema}}.Containers AS ct";

        return connection.Query(sql).ToList();
    }
}
```

FILE: ListHeavyContainersQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Harbour;

public static class ListHeavyContainersQuery
{
    public static List<Container> ListHeavyContainers(IDbConnection connection)
    {
        const string sql = @"
            SELECT *
            FROM {{schema}}.Containers AS ct
            WHERE (ct.Pieces > 4 OR ct.Weight >= 250.5) AND ct.Contents IS NOT NULL AND NOT (ct.CargoId = 2)";

        return connection.Query<Container>(sql).ToList();
    }
}
```

FILE: ListShippedContentsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Harbour;

public static class ListShippedContentsQuery
{
    public static List<dynamic> ListShippedContents(IDbConnection connection)
    {
        const string sql = @"
            SELECT ct.Contents AS Goods, v.ShipperId AS ShipperId
            FROM {{schema}}.Containers AS ct
            INNER JOIN {{schema}}.Voyages AS v ON v.PortId = ct.PortId AND v.VoyageId = ct.VoyageId
            WHERE v.ShipperId > 0";

        return connection.Query(sql).ToList();
    }
}
```

FILE: CountContainersOfCargoesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Harbour;

public static class CountContainersOfCargoesQuery
{
    public static List<dynamic> CountContainersOfCargoes(IDbConnection connection)
    {
        const string sql = @"
            SELECT ct.CargoId AS CargoId, SUM(ct.Pieces) AS PieceCount, COUNT(*) AS ContainerCount
            FROM {{schema}}.Containers AS ct
            GROUP BY ct.CargoId
            HAVING SUM(ct.Pieces) > 12";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "<the name and version of the model you are>",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": []
}
```
