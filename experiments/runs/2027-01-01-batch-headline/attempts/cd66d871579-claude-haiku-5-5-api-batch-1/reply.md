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

    public override bool Equals(object? obj) =>
        obj is ShopOrder other && CompanyId == other.CompanyId && OrderId == other.OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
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

    public override bool Equals(object? obj) =>
        obj is ShopOrderLine other && CompanyId == other.CompanyId
        && OrderId == other.OrderId && LineNumber == other.LineNumber;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}

public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }

    public override bool Equals(object? obj) =>
        obj is ShopOrderLineAllocation other && CompanyId == other.CompanyId
        && OrderId == other.OrderId && LineNumber == other.LineNumber
        && AllocationId == other.AllocationId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" />
    <property name="PlacedAt" column="PlacedAt" />
    <property name="IsCancelled" column="IsCancelled" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" />
    <property name="Description" column="Description" />
    <property name="Quantity" column="Quantity" />
    <property name="UnitPrice" column="UnitPrice" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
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

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session)
    {
        const string sql = """
            WITH Averaged AS (
                SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
                       AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS AveragePrice
                FROM {{schema}}.ShopOrderLines AS ol)
            SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
            FROM Averaged AS a
            WHERE a.UnitPrice > a.AveragePrice
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("LineNumber", NHibernateUtil.Int32)
            .AddScalar("UnitPrice", NHibernateUtil.Decimal)
            .AddScalar("AveragePrice", NHibernateUtil.Decimal);
    }
}
```

FILE: FindResult.sql | SqlQuery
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
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives no table names for the entity classes except ShopOrderLines (in FindResult.sql). The other tables are assumed to be the plural of the class name: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks.",
    "Column names equal the property names; all tables live in {{schema}}.",
    "Primary keys are assumed: ShopCustomer (CustomerId), ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId), ShopProduct (ProductId), ShopDepartment (DepartmentId), ShopProductLink (LinkId). Single-column keys use the 'assigned' generator, since the translated code only reads.",
    "Composite keys use composite-id with mapped=\"true\", so each composite-key entity class overrides Equals and GetHashCode on its key properties. No relationships (many-to-one, collections) are mapped; foreign-key-like columns stay scalar.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; this does not change the mapping.",
    "FindResult is translated as native SQL (CreateSQLQuery), because HQL has no window functions and no CTE. The SQL text is embedded as a raw string literal in FindResultQuery.cs and also kept in FindResult.sql, with {{schema}} left in place in both.",
    "Columns are read with AddScalar: ProductId and LineNumber as Int32, UnitPrice and AveragePrice as Decimal. Each row comes back as object[] in the order ProductId, LineNumber, UnitPrice, AveragePrice.",
    "All entity classes are in one file (Shop.cs), and all mappings are in one file (Shop.hbm.xml), whose class names are written without an assembly attribute.",
    "The query method is in a static class named FindResultQuery, since the class name is not given in the input and the method must be named FindResult."
  ]
}
```