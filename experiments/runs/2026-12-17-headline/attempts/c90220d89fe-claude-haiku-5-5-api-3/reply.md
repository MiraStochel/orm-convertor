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
        obj is ShopOrder other && other.CompanyId == CompanyId && other.OrderId == OrderId;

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
        && other.CompanyId == CompanyId
        && other.OrderId == OrderId
        && other.LineNumber == LineNumber;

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
        && other.CompanyId == CompanyId
        && other.OrderId == OrderId
        && other.LineNumber == LineNumber
        && other.AllocationId == AllocationId;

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" type="string" not-null="true" />
    <property name="Sku" column="Sku" type="string" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="int" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindSetOperationChain.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSetOperationChainQueries
{
    private const string Sql = """
        SELECT ol.Description AS [Text]
        FROM {{schema}}.ShopOrderLines AS ol
        WHERE ol.Quantity > 5
        UNION
        SELECT p.ProductName
        FROM {{schema}}.ShopProducts AS p
        WHERE p.UnitPrice > 100
        EXCEPT
        SELECT p2.ProductName
        FROM {{schema}}.ShopProducts AS p2
        WHERE p2.UnitPrice < 20
        """;

    public static IQuery FindSetOperationChain(ISession session)
    {
        return session.CreateSQLQuery(Sql).AddScalar("Text", NHibernateUtil.String);
    }
}
```

FILE: FindSetOperationChain.sql | SqlQuery
```sql
SELECT ol.Description AS [Text]
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.Quantity > 5
UNION
SELECT p.ProductName
FROM {{schema}}.ShopProducts AS p
WHERE p.UnitPrice > 100
EXCEPT
SELECT p2.ProductName
FROM {{schema}}.ShopProducts AS p2
WHERE p2.UnitPrice < 20
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query combines two set operations (Union, then Except). NHibernate HQL and its LINQ provider do not express this form reliably, so FindSetOperationChain is written as native T-SQL via session.CreateSQLQuery. T-SQL evaluates UNION and EXCEPT left to right with equal precedence, matching the source's ((A Union B) Except C) order. Both operators return distinct rows, as EF Core's Union and Except do.",
    "The projected field is named Text and is returned as a scalar string per row through AddScalar(\"Text\", NHibernateUtil.String), not as an array or object. The caller reads it as a single field.",
    "The SQL text is embedded as a raw string constant in the C# query file so the method is self-contained; the same statement is also provided as FindSetOperationChain.sql.",
    "The query class is named FindSetOperationChainQueries because a class cannot share its name with the method FindSetOperationChain inside it.",
    "Entities with composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are mapped with composite-id mapped=\"true\", so the entity class itself carries the identifier properties. Those classes override Equals and GetHashCode on their key properties so NHibernate's identity map works. These are methods, not attributes, and no attributes are used.",
    "Single-key tables (ShopCustomers, ShopProducts, ShopDepartments, ShopProductLinks) are assumed to have identity primary keys, hence generator class=\"identity\". Composite keys use assigned identifiers.",
    "Non-nullable reference properties (string) are mapped with not-null=\"true\" and initialized with null! in the entity classes. Nullable C# properties (string?, int?) are mapped without not-null.",
    "No precision or scale is given for decimal properties; NHibernate's default decimal mapping is used. This affects schema generation only, not reads.",
    "DateTime is mapped with type DateTime; the table's column type is assumed to be datetime or datetime2 and compatible with reading.",
    "The {{schema}} placeholder is used as the schema in every table mapping (schema attribute on class) and in the SQL text.",
    "The root element of the mapping document has no assembly attribute, and the entity classes are in namespace Shop, referenced by namespace=\"Shop\" in the mapping.",
    "The input contains no DbContext or session setup, so none is translated; only entities and the single query are produced."
  ]
}
```