FILE: ShopEntities.cs | CSharpEntity
```csharp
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="true">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" />
    <property name="Description" column="Description" type="string" />
    <property name="Quantity" column="Quantity" type="int" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" type="string" />
    <property name="Sku" column="Sku" type="string" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" />
    <property name="ToProductId" column="ToProductId" type="int" />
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
        return session.CreateSQLQuery(@"SELECT ol.ProductId AS ProductId, AVG(CAST(ol.Quantity AS FLOAT)) AS AverageQuantity
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId")
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("AverageQuantity", NHibernateUtil.Double);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId, AVG(CAST(ol.Quantity AS FLOAT)) AS AverageQuantity
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives only the entity classes and the native SQL of FindResult; the tables of the other entities are assumed to be named by their class names in plural form (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks). Only ShopOrderLines is confirmed by the SQL.",
    "Column names equal the property names in every table.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation have composite keys made of their CompanyId, OrderId, LineNumber (and AllocationId) properties, mapped with composite-id mapped=\"true\", so the entity class is its own identifier; no extra classes are added.",
    "Single-column keys (CustomerId, ProductId, DepartmentId, LinkId) are assumed to be identity columns; the generator only matters for writes, which the translation does not perform.",
    "FindResult is translated as native SQL through session.CreateSQLQuery, using the given SQL text unchanged (with {{schema}}), embedded as a verbatim string in the C# method; the SQL is also given as the SqlQuery file FindResult.sql. AddScalar fixes the result types to int (ProductId) and double (AverageQuantity), so each row is an object array in the order ProductId, AverageQuantity.",
    "The query method returns IQuery, which ISQLQuery from AddScalar satisfies; the class holding the method is named FindResultQuery, the method FindResult, as the query name requires.",
    "Nullable reference types: non-nullable string properties are initialised with null! to avoid warnings; nullable columns (Notes, ParentDepartmentId) are declared nullable in C#. Nullable values are mapped with the plain type names int and string, which NHibernate accepts for nullable properties.",
    "The hbm.xml mappings use the type names int, string, decimal, boolean and DateTime, and a namespace attribute 'Shop' so that class names resolve to Shop.* types; no assembly attribute is written.",
    "Entity classes are kept in one file (ShopEntities.cs) and all mappings in one file (Shop.hbm.xml); no many-to-one relations are mapped because the input shows no foreign keys.",
    "The input has no Dapper code; only the entity classes and FindResult.sql were translated, and no other query is assumed."
  ]
}
```