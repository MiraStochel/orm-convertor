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
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="datetime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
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

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" type="string" not-null="true" />
    <property name="Sku" column="Sku" type="string" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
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

public static class FindSetOperationChainQuery
{
    public static IQuery FindSetOperationChain(ISession session)
    {
        const string sql = """
            (SELECT ol.Description AS [Text] FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5
             UNION
             SELECT p.ProductName FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 100)
            EXCEPT
            SELECT p.ProductName FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice < 20
            """;
        return session.CreateSQLQuery(sql)
            .AddScalar("Text", NHibernateUtil.String);
    }
}
```

FILE: FindSetOperationChain.sql | SqlQuery
```sql
(SELECT ol.Description AS [Text] FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5
 UNION
 SELECT p.ProductName FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 100)
EXCEPT
SELECT p.ProductName FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice < 20
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindSetOperationChain uses UNION and then EXCEPT over projections, which NHibernate HQL and LINQ do not express, so it is written as native T-SQL with CreateSQLQuery. The SQL keeps the source semantics: UNION and EXCEPT both return distinct rows, as EF Core's Union and Except do.",
    "The parentheses around the UNION make the evaluation order explicit; they do not change the result.",
    "The SQL text is embedded as a raw string literal in the C# method and also provided as FindSetOperationChain.sql. Both carry the {{schema}} placeholder.",
    "The C# class is named FindSetOperationChainQuery because a static class cannot share its name with the method FindSetOperationChain.",
    "Scalar result: the single column is declared with AddScalar(\"Text\", NHibernateUtil.String), so each row comes back as a string rather than as an object array. The caller must compare the Text values accordingly.",
    "Column names equal property names, as EF Core's default conventions give, because the input has no Column attributes.",
    "Single-column integer keys are mapped with the identity generator, matching EF Core's default for [Key] integers. The generator only matters for inserts, which the translation does not perform.",
    "Composite keys are mapped with composite-id mapped=\"true\", so the entity classes themselves carry the key properties and no separate key class is needed. Equals and GetHashCode are not overridden, since the translated code only queries.",
    "Non-nullable reference properties are declared with = null! to avoid nullable warnings. Nullable reference properties keep the ? of the input.",
    "The hbm.xml document carries no assembly attribute and uses fully qualified class names (Shop.ShopCustomer, etc.) with the namespace Shop from the input.",
    "Decimal precision and scale are not declared, since the input has no such information and reads do not need them. DateTime maps to NHibernate's datetime type.",
    "The Shop namespace from the input is kept for the entity classes and the query class. The entity file contains a using System; directive because DateTime is used."
  ]
}
```