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
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="2" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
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
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="2" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" not-null="true" />
    <property name="ToProductId" column="ToProductId" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session)
    {
        const string sql = @"(SELECT ol.Description AS [Text]
  FROM {{schema}}.ShopOrderLines AS ol
 WHERE ol.Quantity > 5
UNION
SELECT p.ProductName
  FROM {{schema}}.ShopProducts AS p
 WHERE p.UnitPrice > 100)
EXCEPT
SELECT p2.ProductName
  FROM {{schema}}.ShopProducts AS p2
 WHERE p2.UnitPrice < 20";

        return session.CreateSQLQuery(sql)
            .AddScalar("Text", NHibernateUtil.String)
            .SetResultTransformer(Transformers.PassThrough);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
(SELECT ol.Description AS [Text]
  FROM {{schema}}.ShopOrderLines AS ol
 WHERE ol.Quantity > 5
UNION
SELECT p.ProductName
  FROM {{schema}}.ShopProducts AS p
 WHERE p.UnitPrice > 100)
EXCEPT
SELECT p2.ProductName
  FROM {{schema}}.ShopProducts AS p2
 WHERE p2.UnitPrice < 20
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindResult is translated as native T-SQL (session.CreateSQLQuery), because HQL has no UNION/EXCEPT and I assume NHibernate's LINQ provider does not translate Union/Except either.",
    "EF Core's Union and Except become SQL UNION and EXCEPT, which remove duplicates; the native SQL does the same, so the row sets match.",
    "In T-SQL, EXCEPT binds tighter than UNION, so the UNION is parenthesized to keep the left-to-right order of the source query: (A UNION B) EXCEPT C.",
    "The single column is aliased Text and read with AddScalar; SetResultTransformer(Transformers.PassThrough) makes each row an object[] as the caller expects, instead of a bare scalar.",
    "Result column type is read as a string (NHibernateUtil.String); ProductName and Description are assumed to be character columns.",
    "The SQL is stated twice: inline in FindResult.cs as a verbatim string and in FindResult.sql; both are identical.",
    "The query class is named FindResultQuery because a static class cannot share the name of its method FindResult.",
    "Table and column names follow the EF Core default: table names from the Table attributes, column names equal to property names (no Column attributes exist in the input).",
    "Entity and mapping files cover all six input entities; the entity mappings are not exercised by the FindResult query, which returns only scalar columns.",
    "Integer [Key] properties use the identity generator, as EF Core does by default for int keys.",
    "Composite keys use <composite-id> with the default mapped=false, so the entity classes are their own identifiers; no separate key classes and no Equals/GetHashCode overrides were added. This does not affect the scalar query.",
    "Not-null flags follow the nullability of the input's properties: non-nullable reference types and value types are not-null; string? and int? properties are nullable. The actual column nullability is not verified.",
    "Decimal properties carry precision 18 and scale 2, the EF Core default for decimal on SQL Server; these attributes only matter for schema generation, which the caller does not run.",
    "Entity files carry 'using System;' for DateTime; the query files carry only the NHibernate usings they need.",
    "Null-forgiving initializers (= null!) are used on non-nullable reference properties to avoid nullable warnings without changing the mapping."
  ]
}
```