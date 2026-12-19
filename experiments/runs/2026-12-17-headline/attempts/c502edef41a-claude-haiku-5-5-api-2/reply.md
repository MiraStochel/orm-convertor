FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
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
    public virtual string Description { get; set; } = string.Empty;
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
    public virtual string ProductName { get; set; } = string.Empty;
    public virtual string Sku { get; set; } = string.Empty;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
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

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt">
      <column name="PlacedAt" sql-type="DATETIME2(3)" not-null="true" />
    </property>
    <property name="IsCancelled">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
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
      <column name="UnitPrice" sql-type="DECIMAL(18,4)" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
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

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku">
      <column name="Sku" sql-type="VARCHAR(32)" length="32" not-null="true" />
    </property>
    <property name="UnitPrice">
      <column name="UnitPrice" sql-type="DECIMAL(18,4)" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued">
      <column name="IsDiscontinued" not-null="true" />
    </property>
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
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

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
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

FILE: FindWindowAggregate.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindWindowAggregateQuery
{
    private const string Sql = """
        WITH Averaged AS (
            SELECT ol.ProductId AS ProductId, ol.LineNumber AS LineNumber, ol.UnitPrice AS UnitPrice,
                   AVG(ol.UnitPrice) OVER (PARTITION BY ol.ProductId) AS AveragePrice
            FROM [{{schema}}].[ShopOrderLines] AS ol)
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
    FROM [{{schema}}].[ShopOrderLines] AS ol)
SELECT a.ProductId AS ProductId, a.LineNumber AS LineNumber, a.UnitPrice AS UnitPrice, a.AveragePrice AS AveragePrice
FROM Averaged AS a
WHERE a.UnitPrice > a.AveragePrice
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindWindowAggregate uses a window function (AVG ... OVER), which HQL and the NHibernate LINQ provider do not support, so it is translated as native SQL with session.CreateSQLQuery; the SQL is also written to FindWindowAggregate.sql and embedded as a constant in the C# file.",
    "The native query declares its four columns with AddScalar (Int32, Int32, Decimal, Decimal), so each row comes back as an object[] in the order ProductId, LineNumber, UnitPrice, AveragePrice.",
    "The method returns IQuery (the ISQLQuery from AddScalar converts implicitly); the query takes only the session parameter, as the caller requires.",
    "Tables with composite primary keys (ShopOrders, ShopOrderLines, ShopOrderLineAllocations) are mapped with composite-id mapped=\"true\", so the entity class itself is the identifier; Equals and GetHashCode are overridden on those classes over their key properties.",
    "ShopCustomers uses the identity generator; ShopProducts, ShopDepartments and ShopProductLinks use the assigned generator, since their keys are not identity columns.",
    "Foreign keys are mapped as plain scalar properties (e.g. CustomerId, ProductId, ParentDepartmentId), not as NHibernate associations; no association or navigation is needed by the translated queries.",
    "All classes are mapped in one hbm.xml document named Shop.hbm.xml with namespace=\"Shop\" and no assembly attribute; every table is written as schema \"{{schema}}\".",
    "Column sizes and precisions (NVARCHAR lengths, DECIMAL(18,4), DATETIME2(3), VARCHAR(32)) are declared in the mapping to match the database; not-null is set where the table declares NOT NULL.",
    "Non-nullable string properties are initialised to string.Empty to avoid nullable-reference warnings; nullable columns use string? and int?.",
    "The SQL table references in the native query are written as [{{schema}}].[ShopOrderLines], which is equivalent to the source's {{schema}}.ShopOrderLines.",
    "The query class is named FindWindowAggregateQuery, since the static class name is not fixed by the input; the method name FindWindowAggregate is kept.",
    "No session factory, configuration or connection string is provided, as required."
  ]
}
```