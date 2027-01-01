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
    <property name="Name">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId">
      <column name="ProductId" not-null="true" />
    </property>
    <property name="Description">
      <column name="Description" length="200" not-null="true" />
    </property>
    <property name="Quantity">
      <column name="Quantity" not-null="true" />
    </property>
    <property name="UnitPrice">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku" type="AnsiString">
      <column name="Sku" length="32" not-null="true" />
    </property>
    <property name="UnitPrice">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued">
      <column name="IsDiscontinued" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId">
      <column name="FromProductId" not-null="true" />
    </property>
    <property name="ToProductId">
      <column name="ToProductId" not-null="true" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql = @"
SELECT o.[CompanyId] AS CompanyId,
       o.[OrderId] AS OrderId,
       DATEADD(day, 30, o.[PlacedAt]) AS DueAt,
       DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS datetime2(3)), o.[PlacedAt]) AS HoursFromNewYear
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEDIFF(day, o.[PlacedAt], CAST('2025-03-01T00:00:00' AS datetime2(3))) > 0";

    public static IQuery FindResult(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("CompanyId", NHibernateUtil.Int32)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("DueAt", NHibernateUtil.DateTime)
            .AddScalar("HoursFromNewYear", NHibernateUtil.Int32);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT o.[CompanyId] AS CompanyId,
       o.[OrderId] AS OrderId,
       DATEADD(day, 30, o.[PlacedAt]) AS DueAt,
       DATEDIFF(hour, CAST('2025-01-01T00:00:00' AS datetime2(3)), o.[PlacedAt]) AS HoursFromNewYear
FROM [{{schema}}].[ShopOrders] AS o
WHERE DATEDIFF(day, o.[PlacedAt], CAST('2025-03-01T00:00:00' AS datetime2(3))) > 0
```

REPORT:

```json
{
  "model": "Claude, Anthropic model (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query FindResult is written as native SQL (session.CreateSQLQuery) rather than HQL or the LINQ provider, because EF.Functions.DateDiffDay and DateDiffHour have no NHibernate counterpart and the caller registers no custom functions. The SQL reproduces the EF translation: DATEDIFF(day, PlacedAt, '2025-03-01') > 0, DATEADD(day, 30, PlacedAt), and DATEDIFF(hour, '2025-01-01', PlacedAt). The SQL text is repeated as a constant in the C# file and as a .sql file.",
    "Because the query is native SQL with AddScalar, each row comes back as an object[] holding CompanyId, OrderId, DueAt and HoursFromNewYear in that order (Int32, Int32, DateTime, Int32).",
    "The source entities have no navigation properties, so the foreign keys are mapped only as plain columns, with no many-to-one or collection mappings. The self-reference of ShopDepartments and the foreign keys of the other tables are likewise not mapped as associations.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are mapped as composite-id mapped=\"true\", so the entity classes are their own identifiers. To support this, each of these classes overrides Equals and GetHashCode over its key properties. The entity classes have no attributes, as required.",
    "ShopCustomers uses the identity generator (IDENTITY column). ShopProducts, ShopDepartments and ShopProductLinks use the assigned generator, because their primary keys are plain INT columns without IDENTITY.",
    "Sku is a VARCHAR(32) column, so it is mapped with the AnsiString type. The other string columns are NVARCHAR and use the default string type with an explicit length.",
    "Decimal columns DECIMAL(18,4) are mapped with precision 18 and scale 4. The DATETIME2(3) column PlacedAt is mapped with sql-type datetime2(3) so that NHibernate does not use the default datetime type.",
    "Nullable columns (Notes, ParentDepartmentId, and the Notes of ShopOrderLineAllocations) are mapped without not-null. The nullable C# properties are declared as string? and int?. Non-nullable string properties are initialised with null! to satisfy nullable reference types.",
    "The mapping is one file, Shop.hbm.xml, with fully qualified class names (Shop.ShopCustomer and so on). It has no assembly attribute, as required. The schema placeholder {{schema}} is written on every table and in the SQL text.",
    "The table names and column names are taken exactly as they appear in the database DDL. The C# property names match the source entity property names.",
    "The native SQL uses ISO 8601 datetime literals cast to datetime2(3), which are unaffected by the DATEFORMAT and language settings of the session.",
    "The entity files carry their own using System; directive, because the shape of the entity file does not name implicit usings. The query file carries using NHibernate; for NHibernateUtil and ISession.",
    "The input's hbm2ddl and dialect settings are taken as given by the caller (MsSql2012Dialect). No schema generation or validation is assumed."
  ]
}
```