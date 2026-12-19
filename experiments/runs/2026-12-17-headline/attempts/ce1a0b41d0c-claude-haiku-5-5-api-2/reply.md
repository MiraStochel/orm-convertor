FILE: Shop.cs | CSharpEntity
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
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
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" />
    <property name="ToProductId" column="ToProductId" />
  </class>

</hibernate-mapping>
```

FILE: FindOuterJoinWithAFilterInOn.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOuterJoinWithAFilterInOnQuery
{
    private const string Sql = """
        SELECT p.ProductName AS ProductName, ol.Description AS Description
        FROM {{schema}}.ShopProducts AS p
        LEFT JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId AND ol.Quantity > 5
        """;

    public static IQuery FindOuterJoinWithAFilterInOn(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("ProductName", NHibernateUtil.String)
            .AddScalar("Description", NHibernateUtil.String);
    }
}
```

FILE: FindOuterJoinWithAFilterInOn.sql | SqlQuery
```sql
SELECT p.ProductName AS ProductName, ol.Description AS Description
FROM {{schema}}.ShopProducts AS p
LEFT JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId AND ol.Quantity > 5
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not stated by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is written as native SQL (session.CreateSQLQuery) rather than HQL or LINQ, because ShopOrderLine has no mapped association to ShopProduct and I am not certain NHibernate 5.7 HQL accepts an ad-hoc 'left join ... on' between unrelated entities. The SQL is the same T-SQL as the source; the two scalars are declared with AddScalar, so each row is an object[] of ProductName and Description in that order.",
    "The SQL text is embedded as a constant in the C# query file and also given as FindOuterJoinWithAFilterInOn.sql; both carry the {{schema}} placeholder.",
    "The query class is named FindOuterJoinWithAFilterInOnQuery because a class cannot share the name of its own method; the method is FindOuterJoinWithAFilterInOn(ISession session).",
    "Table names other than ShopProducts and ShopOrderLines are not given in the input; I assumed the class name with a plural 's': ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks.",
    "Column names equal the property names, and the primary keys are: ShopCustomer.CustomerId; ShopOrder (CompanyId, OrderId); ShopOrderLine (CompanyId, OrderId, LineNumber); ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId); ShopProduct.ProductId; ShopDepartment.DepartmentId; ShopProductLink.LinkId.",
    "Composite keys use <composite-id mapped=\"true\"> with the key properties on the entity itself, so no separate key class is added. Such entities should implement Equals/GetHashCode on their key if they are used with Get, Load or the session cache; the query files do not need this.",
    "Generators are 'assigned' for all single-column keys, since the translated code inserts nothing.",
    "No associations are mapped, because the input declares none; foreign-key-like properties (CustomerId, ProductId, ParentDepartmentId, and so on) are plain columns.",
    "Property types are inferred by NHibernate from the CLR types (int?, decimal, DateTime, bool, string); no explicit SQL types or lengths are given, so column precision and string length are taken from the database.",
    "Nullable reference types: non-nullable string properties are initialized with null! to avoid compiler warnings; nullable ones are declared string?.",
    "The mapping document has no assembly attribute and uses namespace=\"Shop\" so that class names resolve to the Shop namespace.",
    "All entity classes are in one file, Shop.cs, which mirrors the input file layout; the single mapping document Shop.hbm.xml covers all of them."
  ]
}
```