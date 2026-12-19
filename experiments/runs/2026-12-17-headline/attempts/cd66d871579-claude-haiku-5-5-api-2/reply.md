FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual string? Notes { get; set; }
}

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }
}

public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int ProductId { get; set; }
    public virtual string Description { get; set; } = null!;
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }
}

public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }
}

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; } = null!;
    public virtual string Sku { get; set; } = null!;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string Name { get; set; } = null!;
}

public class ShopProductLink
{
    public virtual int LinkId { get; set; }
    public virtual int FromProductId { get; set; }
    public virtual int ToProductId { get; set; }
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" not-null="true" />
    <property name="ToProductId" column="ToProductId" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindWindowAggregate.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWindowAggregateQueries
{
    private const string Sql = """
    WITH Averaged AS (
        SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
               AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS AveragePrice
        FROM {{schema}}.ShopOrderLines AS ol)
    SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
    FROM Averaged AS a
    WHERE a.UnitPrice > a.AveragePrice
    """;

    public static IQuery FindWindowAggregate(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("LineNumber", NHibernateUtil.Int32)
            .AddScalar("UnitPrice", NHibernateUtil.Decimal)
            .AddScalar("AveragePrice", NHibernateUtil.Decimal);
    }
}
```

FILE: FindWindowAggregate.sql | SqlQuery
```sql
WITH Averaged AS (
    SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
           AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS AveragePrice
    FROM {{schema}}.ShopOrderLines AS ol)
SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
FROM Averaged AS a
WHERE a.UnitPrice > a.AveragePrice
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindWindowAggregate is written as native SQL (ISession.CreateSQLQuery) because HQL has no OVER/PARTITION BY window-function support; the SQL text is inlined as a C# raw string and also given as a SqlQuery file. Columns are bound with AddScalar in the order ProductId, LineNumber, UnitPrice, AveragePrice, so each row is an object[] in that order.",
    "The {{schema}} placeholder is used both in the inlined SQL and in the schema attribute of every class element of the mapping.",
    "Only the table ShopOrderLines is named by the input. The other table names were assumed as the plural of the class names (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks).",
    "Column names are assumed to equal the property names.",
    "Primary keys were assumed from the class shapes: CustomerId, ProductId, DepartmentId, LinkId are single keys; ShopOrder uses (CompanyId, OrderId); ShopOrderLine uses (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation uses (CompanyId, OrderId, LineNumber, AllocationId).",
    "Composite keys are mapped as mapped composite identifiers (composite-id mapped=\"true\") on the entity itself, so the entity classes need no extra key class. NHibernate recommends overriding Equals and GetHashCode for this style; these were not added, since the required query returns only scalars.",
    "Single keys use the 'assigned' generator, so no database-generated identity is assumed for writes.",
    "Property types are left for NHibernate to infer from the CLR types; no lengths, precisions or scales are set, because the input does not give them.",
    "Non-nullable reference-type properties are initialised with null! to avoid nullable warnings; nullable properties keep their declared types. not-null is set on non-nullable properties.",
    "The mapping file has no assembly attribute on the hibernate-mapping root, as required; class names are written as Shop.<ClassName>.",
    "The translated query returns the same rows as the source SQL because the SQL text is unchanged apart from the schema placeholder."
  ]
}
```