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
  <class name="Shop.ShopCustomer" schema="{{schema}}" table="ShopCustomers">
    <id name="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" length="100" not-null="true" />
    <property name="Notes" length="400" />
  </class>

  <class name="Shop.ShopOrder" schema="{{schema}}" table="ShopOrders">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" not-null="true" />
    <property name="PlacedAt" not-null="true">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" schema="{{schema}}" table="ShopOrderLines">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
      <key-property name="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" not-null="true" />
    <property name="Description" length="200" not-null="true" />
    <property name="Quantity" not-null="true" />
    <property name="UnitPrice" precision="18" scale="4" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" schema="{{schema}}" table="ShopOrderLineAllocations">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
      <key-property name="LineNumber" type="int" />
      <key-property name="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" not-null="true" />
    <property name="Notes" length="400" />
  </class>

  <class name="Shop.ShopProduct" schema="{{schema}}" table="ShopProducts">
    <id name="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" length="100" not-null="true" />
    <property name="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" schema="{{schema}}" table="ShopDepartments">
    <id name="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="int" />
    <property name="Name" length="100" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" schema="{{schema}}" table="ShopProductLinks">
    <id name="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" not-null="true" />
    <property name="ToProductId" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQueries
{
    public static IQuery FindResult(ISession session)
    {
        const string hql = "select ol.Description, o.CustomerId from ShopOrderLine ol, ShopOrder o where o.CompanyId = ol.CompanyId and o.OrderId = ol.OrderId and o.CustomerId > 0";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select ol.Description, o.CustomerId
from ShopOrderLine ol, ShopOrder o
where o.CompanyId = ol.CompanyId
  and o.OrderId = ol.OrderId
  and o.CustomerId > 0
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindResult is translated to HQL (not LINQ). The source's inner join on two composite-key columns is written as an implicit join (theta join) in the where clause, which yields the same rows as the inner join.",
    "The HQL select lists ol.Description and o.CustomerId without 'as' aliases; the caller reads the rows positionally as object[] (Text, CustomerId).",
    "The query method is FindResult, but its enclosing class is named FindResultQueries, because a C# member cannot have the name of its enclosing type (CS0542).",
    "The HQL text is embedded as a string constant in the C# file and also given in FindResult.hql; both texts are identical in meaning.",
    "Class names in mapping are written as Shop.<ClassName> without an assembly qualifier and the root element has no assembly attribute, as the rules require; the caller's build is assumed to resolve the classes in its own assembly.",
    "Each table is mapped with the schema attribute set to {{schema}} and the table name as given in the input database.",
    "Only scalar properties are mapped. The foreign keys (ShopOrders.CustomerId, ShopOrderLines to ShopOrders and ShopProducts, ShopDepartments self reference, ShopProductLinks, allocations to lines) are kept as plain int properties and no many-to-one or one-to-many associations are mapped, because the source classes have no navigation properties and the query does not need them.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are mapped with composite-id mapped=\"true\", so the entity class is its own identifier class; no Equals or GetHashCode overrides were added to the entity classes.",
    "ShopCustomer uses the identity generator; ShopProduct, ShopDepartment and ShopProductLink use the assigned generator, since their keys are not identity columns in the database.",
    "DateTime PlacedAt is mapped with column sql-type datetime2(3); Sku (VARCHAR(32)) is mapped with type AnsiString and length 32; decimal UnitPrice columns are mapped with precision 18 and scale 4.",
    "Non-nullable reference properties are initialized with null! to avoid nullable-reference warnings; nullable properties (Notes, ParentDepartmentId) keep their nullable types.",
    "ParentDepartmentId is mapped with type int and no not-null attribute, so it is nullable as in the table.",
    "Default NHibernate lazy loading (proxies) is kept; all mapped properties are public virtual as the rules require.",
    "The mapping is a single file Shop.hbm.xml covering all entity classes."
  ]
}
```