FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int? CustomerId { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual int? CompanyId { get; set; }
    public virtual int? OrderId { get; set; }
    public virtual int? CustomerId { get; set; }
    public virtual DateTime? PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public virtual int? CompanyId { get; set; }
    public virtual int? OrderId { get; set; }
    public virtual int? LineNumber { get; set; }
    public virtual int? ProductId { get; set; }
    public virtual string? Description { get; set; }
    public virtual int Quantity { get; set; }
    public virtual decimal? UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public virtual int? CompanyId { get; set; }
    public virtual int? OrderId { get; set; }
    public virtual int? LineNumber { get; set; }
    public virtual int? AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public virtual int? ProductId { get; set; }
    public virtual string? ProductName { get; set; }
    public virtual string? Sku { get; set; }
    public virtual decimal? UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public virtual int? DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string? Name { get; set; }
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public virtual int? LinkId { get; set; }
    public virtual int? FromProductId { get; set; }
    public virtual int? ToProductId { get; set; }
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" />
    <property name="PlacedAt" column="PlacedAt" />
    <property name="IsCancelled" column="IsCancelled" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" />
    <property name="Description" column="Description" />
    <property name="Quantity" column="Quantity" />
    <property name="UnitPrice" column="UnitPrice" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" />
    <property name="ToProductId" column="ToProductId" />
  </class>
</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQueries
{
    private const string Sql = @"SELECT TOP (3) p.ProductName AS ProductName, COUNT(*) AS Lines
FROM {{schema}}.ShopOrderLines AS ol
INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
GROUP BY p.ProductId, p.ProductName
ORDER BY Lines DESC, p.ProductId ASC";

    public static IQuery FindResult(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("ProductName", NHibernateUtil.String)
            .AddScalar("Lines", NHibernateUtil.Int32);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT TOP (3) p.ProductName AS ProductName, COUNT(*) AS Lines
FROM {{schema}}.ShopOrderLines AS ol
INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
GROUP BY p.ProductId, p.ProductName
ORDER BY Lines DESC, p.ProductId ASC
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names of the entities other than ShopOrderLines and ShopProducts (which the FindResult SQL names) are the entity name plus 's': ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks. The input gives no table names for them.",
    "Column names equal the property names in the input, as the result maps and the SQL indicate.",
    "Java Integer maps to nullable int (int?), String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?, primitive int to int and boolean to bool. These are .NET types chosen by me; the column SQL types are not given.",
    "Entity classes with composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use composite-id with mapped=\"true\" and key-property elements on the entity itself. I did not add Equals/GetHashCode overrides, since the entity rules forbid attributes and the queries do not load these entities.",
    "Single-column keys (ShopCustomer, ShopProduct, ShopDepartment, ShopProductLink) use the assigned generator; no inserts are translated.",
    "All mappings are in one file, Shop.hbm.xml, with namespace=\"Shop\" and no assembly attribute. The schema is set with schema=\"{{schema}}\" on every class.",
    "The ShopMapper.xml result maps are covered by the class mappings and the entity properties; no separate query is translated from them, since the input defines no query other than findResult.",
    "FindResult is a projection, not a ShopOrderLine, so the MyBatis resultType=\"ShopOrderLine\" does not carry over. Following the given contract, the query returns rows of (ProductName, Lines).",
    "The query is written as native SQL via session.CreateSQLQuery, with AddScalar for ProductName (string) and Lines (Int32, matching COUNT(*) as int). Each row therefore comes back as object[] in the order ProductName, Lines. The SQL text is kept identical in the C# constant and in FindResult.sql; no HQL file is produced.",
    "The static holder class is named FindResultQueries because a class named FindResult would clash with the method FindResult.",
    "The SQL keeps TOP (3) with the same ORDER BY, so the row order is deterministic: ProductId breaks ties in Lines because the grouping is by ProductId."
  ]
}
```