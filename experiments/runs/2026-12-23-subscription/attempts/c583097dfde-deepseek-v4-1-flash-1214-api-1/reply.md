FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual string Name { get; set; } = null!;

    public virtual ShopCard? Card { get; set; }

    public virtual ShopProfile? Profile { get; set; }
}
```

FILE: ShopCard.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCard
{
    public virtual int CardId { get; set; }

    public virtual string CardNumber { get; set; } = null!;

    public virtual ShopCustomer Customer { get; set; } = null!;
}
```

FILE: ShopProfile.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProfile
{
    public virtual int CustomerId { get; set; }

    public virtual string? Nickname { get; set; }

    public virtual ShopCustomer Customer { get; set; } = null!;
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual string PlacedBy { get; set; } = null!;

    public virtual ShopOrderNote? Note { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is ShopOrder other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }

    public class Key
    {
        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is Key other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId);
        }
    }
}
```

FILE: ShopOrderNote.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderNote
{
    public virtual int OrderId { get; set; }

    public virtual int CompanyId { get; set; }

    public virtual string Text { get; set; } = null!;

    public virtual ShopOrder Order { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        return obj is ShopOrderNote other
            && OrderId == other.OrderId
            && CompanyId == other.CompanyId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(OrderId, CompanyId);
    }

    public class Key
    {
        public int OrderId { get; set; }

        public int CompanyId { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is Key other
                && OrderId == other.OrderId
                && CompanyId == other.CompanyId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(OrderId, CompanyId);
        }
    }
}
```

FILE: ShopShipment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopShipment
{
    public virtual int ShipmentId { get; set; }

    public virtual string Carrier { get; set; } = null!;

    public virtual ShopOrder Order { get; set; } = null!;
}
```

FILE: ShopMappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopCustomer" table="{{schema}}.ShopCustomers">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
    <one-to-one name="Card" class="ShopCard" property-ref="Customer" />
    <one-to-one name="Profile" class="ShopProfile" />
  </class>

  <class name="ShopCard" table="{{schema}}.ShopCards">
    <id name="CardId" column="CardId">
      <generator class="assigned" />
    </id>
    <property name="CardNumber" column="CardNumber" />
    <many-to-one name="Customer" class="ShopCustomer" column="CustomerId" />
  </class>

  <class name="ShopProfile" table="{{schema}}.ShopProfiles">
    <id name="CustomerId" column="CustomerId">
      <generator class="foreign">
        <param name="property">Customer</param>
      </generator>
    </id>
    <property name="Nickname" column="Nickname" />
    <one-to-one name="Customer" class="ShopCustomer" constrained="true" />
  </class>

  <class name="ShopOrder" table="{{schema}}.ShopOrders">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="PlacedBy" column="PlacedBy" />
    <one-to-one name="Note" class="ShopOrderNote" />
  </class>

  <class name="ShopOrderNote" table="{{schema}}.ShopOrderNotes">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="Text" column="`Text`" />
    <one-to-one name="Order" class="ShopOrder" constrained="true" />
  </class>

  <class name="ShopShipment" table="{{schema}}.ShopShipments">
    <id name="ShipmentId" column="ShipmentId">
      <generator class="assigned" />
    </id>
    <property name="Carrier" column="Carrier" />
    <many-to-one name="Order" class="ShopOrder">
      <column name="CompanyRef" />
      <column name="OrderRef" />
    </many-to-one>
  </class>
</hibernate-mapping>
```

FILE: FindCardNumbers.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCardNumbersQuery
{
    public static IQuery FindCardNumbers(ISession session)
    {
        return session.CreateSQLQuery(
                "SELECT c.[Name] AS [Name], k.[CardNumber] AS [CardNumber] FROM [{{schema}}].[ShopCustomers] c INNER JOIN [{{schema}}].[ShopCards] k ON k.[CustomerId] = c.[CustomerId]")
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("CardNumber", NHibernateUtil.String);
    }
}
```

FILE: FindCardNumbers.sql | SqlQuery
```sql
SELECT c.[Name] AS [Name], k.[CardNumber] AS [CardNumber]
FROM [{{schema}}].[ShopCustomers] c
INNER JOIN [{{schema}}].[ShopCards] k
    ON k.[CustomerId] = c.[CustomerId]
```

FILE: FindNicknames.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindNicknamesQuery
{
    public static IQuery FindNicknames(ISession session)
    {
        return session.CreateSQLQuery(
                "SELECT c.[Name] AS [Name], p.[Nickname] AS [Nickname] FROM [{{schema}}].[ShopCustomers] c INNER JOIN [{{schema}}].[ShopProfiles] p ON p.[CustomerId] = c.[CustomerId]")
            .AddScalar("Name", NHibernateUtil.String)
            .AddScalar("Nickname", NHibernateUtil.String);
    }
}
```

FILE: FindNicknames.sql | SqlQuery
```sql
SELECT c.[Name] AS [Name], p.[Nickname] AS [Nickname]
FROM [{{schema}}].[ShopCustomers] c
INNER JOIN [{{schema}}].[ShopProfiles] p
    ON p.[CustomerId] = c.[CustomerId]
```

FILE: FindOrderNotes.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderNotesQuery
{
    public static IQuery FindOrderNotes(ISession session)
    {
        return session.CreateSQLQuery(
                "SELECT o.[CompanyId] AS [CompanyId], o.[OrderId] AS [OrderId], n.[Text] AS [Text] FROM [{{schema}}].[ShopOrders] o INNER JOIN [{{schema}}].[ShopOrderNotes] n ON n.[CompanyId] = o.[CompanyId] AND n.[OrderId] = o.[OrderId]")
            .AddScalar("CompanyId", NHibernateUtil.Int32)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("Text", NHibernateUtil.String);
    }
}
```

FILE: FindOrderNotes.sql | SqlQuery
```sql
SELECT o.[CompanyId] AS [CompanyId], o.[OrderId] AS [OrderId], n.[Text] AS [Text]
FROM [{{schema}}].[ShopOrders] o
INNER JOIN [{{schema}}].[ShopOrderNotes] n
    ON n.[CompanyId] = o.[CompanyId]
   AND n.[OrderId] = o.[OrderId]
```

FILE: FindShipmentOrders.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindShipmentOrdersQuery
{
    public static IQuery FindShipmentOrders(ISession session)
    {
        return session.CreateSQLQuery(
                "SELECT s.[ShipmentId] AS [ShipmentId], o.[CompanyId] AS [CompanyId], o.[OrderId] AS [OrderId], o.[PlacedBy] AS [PlacedBy] FROM [{{schema}}].[ShopShipments] s INNER JOIN [{{schema}}].[ShopOrders] o ON s.[CompanyRef] = o.[CompanyId] AND s.[OrderRef] = o.[OrderId]")
            .AddScalar("ShipmentId", NHibernateUtil.Int32)
            .AddScalar("CompanyId", NHibernateUtil.Int32)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("PlacedBy", NHibernateUtil.String);
    }
}
```

FILE: FindShipmentOrders.sql | SqlQuery
```sql
SELECT s.[ShipmentId] AS [ShipmentId], o.[CompanyId] AS [CompanyId], o.[OrderId] AS [OrderId], o.[PlacedBy] AS [PlacedBy]
FROM [{{schema}}].[ShopShipments] s
INNER JOIN [{{schema}}].[ShopOrders] o
    ON s.[CompanyRef] = o.[CompanyId]
   AND s.[OrderRef] = o.[OrderId]
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Java boxed Integer values are mapped to C# int because every corresponding primary and foreign key column is NOT NULL; nullable Nickname and optional inverse one-to-one associations are mapped as nullable reference types.",
    "The composite identifiers are mapped directly on the CompanyId and OrderId properties, with CompanyId first in both mappings so composite-key joins pair the correct columns; the nested Key classes are retained but are not part of the NHibernate mapping.",
    "The classes mapped with composite-id, ShopOrder and ShopOrderNote, override Equals and GetHashCode over their identifier properties as required by NHibernate.",
    "The four JPQL queries are implemented as native T-SQL queries with explicit NHibernate scalar types to preserve result-column order, .NET value types, and null handling. No ORDER BY is added because the input queries specify none.",
    "The column Text is explicitly quoted in the NHibernate mapping and in SQL because keyword auto-quoting is disabled."
  ]
}
```