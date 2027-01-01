FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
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
    public virtual string Description { get; set; }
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
    public virtual string ProductName { get; set; }
    public virtual string Sku { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string Name { get; set; }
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
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" />
    <property name="PlacedAt" column="PlacedAt" />
    <property name="IsCancelled" column="IsCancelled" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" />
    <property name="Description" column="Description" />
    <property name="Quantity" column="Quantity" />
    <property name="UnitPrice" column="UnitPrice" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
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
    public static IQuery FindResult(ISession session)
    {
        const string hql = """
            select p.ProductName, p.UnitPrice
            from ShopProduct p
            where p.ProductId in (select ol.ProductId from ShopOrderLine ol where ol.Quantity > 5)
               or p.ProductId in (select l.ToProductId from ShopProductLink l where l.FromProductId = 4)
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```
select p.ProductName, p.UnitPrice
from ShopProduct p
where p.ProductId in (select ol.ProductId from ShopOrderLine ol where ol.Quantity > 5)
   or p.ProductId in (select l.ToProductId from ShopProductLink l where l.FromProductId = 4)
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not determined)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the class names in the plural by appending 's' (ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks), consistent with the table names used in FindResult.sql.",
    "Column names equal the property names; no column types beyond the default mapping were given.",
    "Key columns are the identifiers of each entity: CustomerId, ProductId, DepartmentId, LinkId as single keys; (CompanyId, OrderId) for ShopOrder; (CompanyId, OrderId, LineNumber) for ShopOrderLine; (CompanyId, OrderId, LineNumber, AllocationId) for ShopOrderLineAllocation.",
    "Composite keys are mapped with composite-id mapped=\"true\" so the entity class itself is the identifier; the entity classes receive no Equals/GetHashCode overrides, since the queries only project scalar values and never load entities by identifier.",
    "Foreign-key-like integers (CustomerId, ProductId, ParentDepartmentId, etc.) are kept as plain properties; no many-to-one or other associations are mapped, because the input entities have no such members.",
    "Identifiers use the 'assigned' generator, since the caller performs no inserts and the input gives no generation strategy.",
    "The schema is set per class with the schema attribute to {{schema}}; the hibernate-mapping root carries a namespace attribute 'Shop' and no assembly attribute.",
    "The HQL uses the unqualified entity names (auto-import default true) and the namespace 'Shop' on the mapping document.",
    "FindResult.sql is translated to HQL: the UNION of the two subqueries is expressed as two IN subqueries combined with OR. This is equivalent for the WHERE filter, since IN membership does not depend on duplicates and, because ProductId, ToProductId and Quantity are assumed non-null, NULL handling yields the same rows.",
    "The outer query returns one row per matching product, as the source does, because IN is a semi-join and produces no duplicates.",
    "The projection is ProductName, UnitPrice, returned by HQL as object arrays in that order.",
    "No SqlQuery file is written, since no native SQL is used.",
    "The query class is named FindResultQuery; the method is FindResult(ISession session), as required.",
    "Nullable annotations are kept from the input; non-nullable reference properties such as Name produce only nullable-reference compiler warnings, not errors.",
    "Boolean and decimal properties use NHibernate's default type mapping for bit and decimal columns."
  ]
}
```