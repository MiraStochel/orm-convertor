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
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" sql-type="DATETIME2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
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
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" sql-type="DECIMAL(18,4)" not-null="true" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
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

FILE: FindCollectionParameterOverAnIntermediateResultQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCollectionParameterOverAnIntermediateResultQuery
{
    private const string Sql = """
        WITH LineCount AS (
            SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE ol.ProductId IN (:ids)
            GROUP BY ol.CompanyId, ol.OrderId)
        SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
        FROM {{schema}}.ShopOrders AS o
        JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
        """;

    public static IQuery FindCollectionParameterOverAnIntermediateResult(ISession session, IList<int> ids)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("CompanyId", NHibernateUtil.Int32)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("Lines", NHibernateUtil.Int32)
            .SetParameterList("ids", ids);
    }
}
```

FILE: FindCollectionParameterOverAnIntermediateResult.sql | SqlQuery
```sql
WITH LineCount AS (
    SELECT ol.CompanyId AS CompanyId, ol.OrderId AS OrderId, COUNT(*) AS Lines
    FROM {{schema}}.ShopOrderLines AS ol
    WHERE ol.ProductId IN (:ids)
    GROUP BY ol.CompanyId, ol.OrderId)
SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, lc.Lines AS Lines
FROM {{schema}}.ShopOrders AS o
JOIN LineCount AS lc ON lc.CompanyId = o.CompanyId AND lc.OrderId = o.OrderId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not certain from within this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is translated as native SQL (session.CreateSQLQuery) because its CTE with COUNT(*) and the join to ShopOrders are not expressed directly in HQL. The SQL text is the source text with the Dapper list parameter @ids changed to NHibernate's :ids; the SQL is embedded as a constant in the C# file and also given as the .sql file, so the two copies must be kept in sync.",
    "The list parameter is bound with SetParameterList(\"ids\", ids); the method signature takes IList<int> ids after ISession session, as the calling convention requires.",
    "Each result column is declared with AddScalar as NHibernateUtil.Int32, matching SQL Server INT for CompanyId, OrderId and COUNT(*) (Lines), so each row comes back as an object[] of int values, as Dapper would return them.",
    "An empty ids list: Dapper expands it to a list that matches no row. The behaviour of NHibernate's SetParameterList with an empty list was not verified; the caller should pass a non-empty list or expect a possible SQL error.",
    "The input has no HQL or LINQ queries; only one query exists, so only one query class is produced. The query class is named FindCollectionParameterOverAnIntermediateResultQuery because a static class cannot share the name of its method.",
    "All six entity classes are kept in one file, Shop.cs, with the same names and scalar properties. Foreign keys are kept as scalar properties, not mapped as associations, because the input entities hold them as scalars.",
    "Non-nullable reference properties are initialised with null! to avoid nullable-reference warnings; the input has no initialisers, so this is the only change to the entity shape.",
    "ShopCustomers uses the identity generator because CustomerId is an IDENTITY column; the other tables have no identity in the DDL and use the assigned generator.",
    "Composite keys are mapped with composite-id mapped=\"true\", so the entity classes hold the identifier properties themselves. Equals and GetHashCode were not added; the session identity of these entities may need them if they are later used through the session.",
    "Decimal columns use the sql-type DECIMAL(18,4), datetime2 uses DATETIME2(3), Sku uses AnsiString for VARCHAR(32); string lengths follow the DDL.",
    "The mapping root element carries no assembly attribute, as the rules require; class names are fully qualified with the Shop namespace so the caller's assembly name can be supplied.",
    "The NHibernate API names used (CreateSQLQuery, AddScalar, NHibernateUtil.Int32, SetParameterList<T>) and the mapping attributes were written from knowledge of NHibernate 5.7 and were not checked against the package."
  ]
}
```