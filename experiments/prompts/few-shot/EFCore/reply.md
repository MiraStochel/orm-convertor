FILE: Harbour.cs | CSharpEntity
```csharp
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Harbour;

[Table("Shippers", Schema = "{{schema}}")]
public class Shipper
{
    [Key]
    public int ShipperId { get; set; }
    public string FullName { get; set; }
    public string? Remarks { get; set; }
}

[Table("Voyages", Schema = "{{schema}}")]
[PrimaryKey(nameof(PortId), nameof(VoyageId))]
public class Voyage
{
    public int PortId { get; set; }
    public int VoyageId { get; set; }
    public int ShipperId { get; set; }
    public DateTime DepartedAt { get; set; }
    public bool IsAborted { get; set; }
}

[Table("Containers", Schema = "{{schema}}")]
[PrimaryKey(nameof(PortId), nameof(VoyageId), nameof(SlotNumber))]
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

[Table("Cargoes", Schema = "{{schema}}")]
public class Cargo
{
    [Key]
    public int CargoId { get; set; }
    public string CargoName { get; set; }
    public string TariffCode { get; set; }
    public decimal Rate { get; set; }
    public bool IsHazardous { get; set; }
}
```

FILE: ListContainerContentsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Harbour;

public static class ListContainerContentsQuery
{
    public static IQueryable ListContainerContents(DbContext ctx)
    {
        return ctx.Set<Container>()
            .Select(ct => new { Goods = ct.Contents, Amount = ct.Pieces });
    }
}
```

FILE: ListHeavyContainersQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Harbour;

public static class ListHeavyContainersQuery
{
    public static IQueryable<Container> ListHeavyContainers(DbContext ctx)
    {
        return ctx.Set<Container>()
            .Where(ct => (ct.Pieces > 4 || ct.Weight >= 250.5m) && ct.Contents != null && !(ct.CargoId == 2));
    }
}
```

FILE: ListShippedContentsQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Harbour;

public static class ListShippedContentsQuery
{
    public static IQueryable ListShippedContents(DbContext ctx)
    {
        return ctx.Set<Container>()
            .Join(ctx.Set<Voyage>(),
                ct => new { ct.PortId, ct.VoyageId },
                v => new { v.PortId, v.VoyageId },
                (ct, v) => new { ct, v })
            .Where(x => x.v.ShipperId > 0)
            .Select(x => new { Goods = x.ct.Contents, ShipperId = x.v.ShipperId });
    }
}
```

FILE: CountContainersOfCargoesQuery.cs | CSharpQuery
```csharp
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Harbour;

public static class CountContainersOfCargoesQuery
{
    public static IQueryable CountContainersOfCargoes(DbContext ctx)
    {
        return ctx.Set<Container>()
            .GroupBy(ct => ct.CargoId)
            .Where(g => g.Sum(x => x.Pieces) > 12)
            .Select(g => new { CargoId = g.Key, PieceCount = g.Sum(x => x.Pieces), ContainerCount = g.Count() });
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
