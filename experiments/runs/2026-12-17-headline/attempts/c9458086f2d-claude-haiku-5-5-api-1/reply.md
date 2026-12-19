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
        obj is ShopOrderLine other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber;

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
        obj is ShopOrderLineAllocation other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber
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
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="100" not-null="true" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt">
      <column name="PlacedAt" sql-type="DATETIME2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice">
      <column name="UnitPrice" sql-type="DECIMAL(18,4)" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" length="100" not-null="true" />
    <property name="Sku">
      <column name="Sku" sql-type="VARCHAR(32)" not-null="true" />
    </property>
    <property name="UnitPrice">
      <column name="UnitPrice" sql-type="DECIMAL(18,4)" not-null="true" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" length="100" not-null="true" />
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

FILE: FindIntermediateResultReadTwice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindIntermediateResultReadTwiceQuery
{
    public static IQuery FindIntermediateResultReadTwice(ISession session)
    {
        return session.CreateSQLQuery("""
            WITH LineCount AS (
                SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
                FROM {{schema}}.ShopOrderLines AS ol
                GROUP BY ol.CompanyId, ol.OrderId)
            SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
            FROM {{schema}}.ShopOrders AS o
            JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
            WHERE lc.Lines >= (SELECT MAX(m.Lines) FROM LineCount AS m)
            """)
            .AddScalar("CompanyId", NHibernateUtil.Int32)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("Lines", NHibernateUtil.Int32);
    }
}
```

FILE: FindIntermediateResultReadTwice.sql | SqlQuery
```sql
WITH LineCount AS (
    SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
    FROM {{schema}}.ShopOrderLines AS ol
    GROUP BY ol.CompanyId, ol.OrderId)
SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
FROM {{schema}}.ShopOrders AS o
JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
WHERE lc.Lines >= (SELECT MAX(m.Lines) FROM LineCount AS m)
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindIntermediateResultReadTwice is written as native SQL (session.CreateSQLQuery) with the original T-SQL, because HQL has no common table expressions, no derived tables in the FROM clause, and no way to express MAX over a per-group COUNT in HAVING; the LINQ provider has the same limitation. Therefore no HQL file is produced.",
    "The result columns are declared with AddScalar as Int32 for CompanyId, OrderId and Lines, so each row comes back as an object[] in the order CompanyId, OrderId, Lines, as the HQL projection would.",
    "The query class is named FindIntermediateResultReadTwiceQuery because a class cannot share its name with its method; the method is FindIntermediateResultReadTwice(ISession session).",
    "The SQL text is embedded in the C# file as a raw string literal, and the same text is kept in the SqlQuery file; both carry {{schema}} unchanged for the later replacement.",
    "All seven entity classes are kept in one file, Shop.cs, in namespace Shop, with public virtual mapped properties and no attributes. string properties that are non-nullable in the input are initialised with null! to avoid nullable warnings; the input declares no initialisers.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are mapped with composite-id mapped=\"true\" on the entity itself, which requires Equals and GetHashCode overrides based on the key properties. This was chosen so that the entity classes keep the input's shape without separate key classes.",
    "Foreign-key columns (ShopOrders.CustomerId, ShopOrderLines.ProductId, ShopDepartments.ParentDepartmentId, ShopProductLinks.FromProductId and ToProductId, and the composite key references) are mapped as plain scalar properties, as the input entities declare them, not as many-to-one or one-to-many associations; this avoids mapping the same column twice.",
    "One mapping document, Shop.hbm.xml, covers all classes. Class names are written fully qualified (Shop.ShopCustomer and so on) and no assembly attribute is written, as required.",
    "Tables are mapped with the schema attribute set to {{schema}} and the table names given in the input without a schema prefix.",
    "ShopCustomers uses the identity generator, matching IDENTITY(1,1). ShopProducts, ShopDepartments and ShopProductLinks use the assigned generator, because their keys are plain INT NOT NULL with no identity.",
    "Column types that cannot be inferred from the C# type alone are fixed with sql-type: DATETIME2(3) for ShopOrders.PlacedAt, DECIMAL(18,4) for the UnitPrice columns, and VARCHAR(32) for ShopProducts.Sku. The other types are inferred from the properties.",
    "No session factory, configuration, connection string, or DDL is produced; the tables already exist and are not touched by the translation."
  ]
}
```