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

public static class FindResultQuery
{
    private const string FindResultSql = """
        SELECT ol.ProductId AS ProductId, AVG(ol.Quantity) AS AverageQuantity, AVG(ol.UnitPrice) AS AveragePrice
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.ProductId
        """;

    public static IQuery FindResult(ISession session)
    {
        return session.CreateSQLQuery(FindResultSql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("AverageQuantity", NHibernateUtil.Int32)
            .AddScalar("AveragePrice", NHibernateUtil.Decimal);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId, AVG(ol.Quantity) AS AverageQuantity, AVG(ol.UnitPrice) AS AveragePrice
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input names only the table ShopOrderLines. The other tables are assumed to be the entity class names in plural form: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks.",
    "Column names equal property names, as the FindResult SQL suggests for ShopOrderLines (ProductId, Quantity, UnitPrice).",
    "Primary keys are inferred from the entity shapes: ShopCustomer.CustomerId, ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId), ShopProduct.ProductId, ShopDepartment.DepartmentId, ShopProductLink.LinkId. All generators are 'assigned', because the translation inserts nothing.",
    "Composite keys use composite-id with mapped=\"true\", so the entity class is the identifier. No Equals/GetHashCode overrides were added; the translation does not load these entities in the FindResult check.",
    "Nullability follows the input: Notes (ShopCustomer, ShopOrderLineAllocation) and ParentDepartmentId are nullable; the other reference properties are treated as non-null. Null initializers (= null!) were added only to silence nullable warnings.",
    "FindResult is written as native SQL, not HQL or LINQ. In HQL, avg() is typed as double in NHibernate, which would change the type of AveragePrice from decimal and AverageQuantity from int. The native SQL keeps the source SQL's semantics: SQL Server AVG on int returns a truncated int, and AVG on decimal returns decimal.",
    "The scalar types in AddScalar are assumed to be Int32 for ProductId and AverageQuantity, and Decimal for AveragePrice. This assumes the Quantity column is int and the UnitPrice column is decimal, as the entity types state.",
    "The C# class holding FindResult is named FindResultQuery, because a method cannot share the name of its enclosing class (CS0542). The method name FindResult is kept.",
    "The SQL text appears both as a C# raw string constant and as FindResult.sql; the {{schema}} placeholder is written in both, as the rules require.",
    "The mapping file is one document for all entities, using the namespace attribute and no assembly attribute. It uses the schema attribute on each class for {{schema}}.",
    "No HQL file and no LINQ file were produced, because only the SQL query is used."
  ]
}
```