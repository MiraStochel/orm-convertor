FILE: Harbour.cs | CSharpEntity
```csharp
using System;

namespace Harbour;

public class Shipper
{
    public virtual int ShipperId { get; set; }
    public virtual string FullName { get; set; }
    public virtual string? Remarks { get; set; }
}

[Serializable]
public class Voyage
{
    public virtual int PortId { get; set; }
    public virtual int VoyageId { get; set; }
    public virtual int ShipperId { get; set; }
    public virtual DateTime DepartedAt { get; set; }
    public virtual bool IsAborted { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not Voyage other)
        {
            return false;
        }

        return Equals(PortId, other.PortId)
            && Equals(VoyageId, other.VoyageId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PortId, VoyageId);
    }
}

[Serializable]
public class Container
{
    public virtual int PortId { get; set; }
    public virtual int VoyageId { get; set; }
    public virtual int SlotNumber { get; set; }
    public virtual int CargoId { get; set; }
    public virtual string Contents { get; set; }
    public virtual int Pieces { get; set; }
    public virtual decimal Weight { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not Container other)
        {
            return false;
        }

        return Equals(PortId, other.PortId)
            && Equals(VoyageId, other.VoyageId)
            && Equals(SlotNumber, other.SlotNumber);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(PortId, VoyageId, SlotNumber);
    }
}

public class Cargo
{
    public virtual int CargoId { get; set; }
    public virtual string CargoName { get; set; }
    public virtual string TariffCode { get; set; }
    public virtual decimal Rate { get; set; }
    public virtual bool IsHazardous { get; set; }
}
```

FILE: Harbour.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Harbour">
  <class name="Shipper" table="Shippers" schema="{{schema}}">
    <id name="ShipperId" column="ShipperId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="FullName" column="FullName" type="String" not-null="true" />
    <property name="Remarks" column="Remarks" type="String" />
  </class>
  <class name="Voyage" table="Voyages" schema="{{schema}}">
    <composite-id>
      <key-property name="PortId" column="PortId" type="Int32" />
      <key-property name="VoyageId" column="VoyageId" type="Int32" />
    </composite-id>
    <property name="ShipperId" column="ShipperId" type="Int32" not-null="true" />
    <property name="DepartedAt" column="DepartedAt" type="DateTime" not-null="true" />
    <property name="IsAborted" column="IsAborted" type="Boolean" not-null="true" />
  </class>
  <class name="Container" table="Containers" schema="{{schema}}">
    <composite-id>
      <key-property name="PortId" column="PortId" type="Int32" />
      <key-property name="VoyageId" column="VoyageId" type="Int32" />
      <key-property name="SlotNumber" column="SlotNumber" type="Int32" />
    </composite-id>
    <property name="CargoId" column="CargoId" type="Int32" not-null="true" />
    <property name="Contents" column="Contents" type="String" not-null="true" />
    <property name="Pieces" column="Pieces" type="Int32" not-null="true" />
    <property name="Weight" column="Weight" type="Decimal" not-null="true" />
  </class>
  <class name="Cargo" table="Cargoes" schema="{{schema}}">
    <id name="CargoId" column="CargoId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="CargoName" column="CargoName" type="String" not-null="true" />
    <property name="TariffCode" column="TariffCode" type="AnsiString" not-null="true" />
    <property name="Rate" column="Rate" type="Decimal" not-null="true" />
    <property name="IsHazardous" column="IsHazardous" type="Boolean" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: ListContainerContentsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Harbour;

public static class ListContainerContentsQuery
{
    public static IQuery ListContainerContents(ISession session)
    {
        return session.CreateQuery(
            "select ct.Contents as Goods, ct.Pieces as Amount from Container ct");
    }
}
```

FILE: ListContainerContents.hql | HqlQuery
```hql
select ct.Contents as Goods, ct.Pieces as Amount from Container ct
```

FILE: ListHeavyContainersQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Harbour;

public static class ListHeavyContainersQuery
{
    public static IQuery ListHeavyContainers(ISession session)
    {
        return session.CreateQuery(
            "from Container ct where (ct.Pieces > 4 or ct.Weight >= 250.5) and ct.Contents is not null and not (ct.CargoId = 2)");
    }
}
```

FILE: ListHeavyContainers.hql | HqlQuery
```hql
from Container ct where (ct.Pieces > 4 or ct.Weight >= 250.5) and ct.Contents is not null and not (ct.CargoId = 2)
```

FILE: ListShippedContentsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Harbour;

public static class ListShippedContentsQuery
{
    public static IQuery ListShippedContents(ISession session)
    {
        return session.CreateQuery(
            "select ct.Contents as Goods, v.ShipperId as ShipperId "
            + "from Container ct "
            + "inner join Voyage v with v.PortId = ct.PortId and v.VoyageId = ct.VoyageId "
            + "where v.ShipperId > 0");
    }
}
```

FILE: ListShippedContents.hql | HqlQuery
```hql
select ct.Contents as Goods, v.ShipperId as ShipperId
from Container ct
inner join Voyage v with v.PortId = ct.PortId and v.VoyageId = ct.VoyageId
where v.ShipperId > 0
```

FILE: CountContainersOfCargoesQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Harbour;

public static class CountContainersOfCargoesQuery
{
    public static IQuery CountContainersOfCargoes(ISession session)
    {
        return session.CreateQuery(
            "select ct.CargoId as CargoId, sum(ct.Pieces) as PieceCount, count(*) as ContainerCount "
            + "from Container ct "
            + "group by ct.CargoId "
            + "having sum(ct.Pieces) > 12");
    }
}
```

FILE: CountContainersOfCargoes.hql | HqlQuery
```hql
select ct.CargoId as CargoId, sum(ct.Pieces) as PieceCount, count(*) as ContainerCount
from Container ct
group by ct.CargoId
having sum(ct.Pieces) > 12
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
