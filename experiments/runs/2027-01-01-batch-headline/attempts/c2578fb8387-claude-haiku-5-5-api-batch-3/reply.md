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
```
FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="false">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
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
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" />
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
```
FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session)
    {
        const string hql = "select p.ProductName, p.UnitPrice from ShopProduct p where p.ProductId in (select ol.ProductId from ShopOrderLine ol where ol.Quantity > 5) or p.ProductId in (select l.ToProductId from ShopProductLink l where l.FromProductId = 4)";
        return session.CreateQuery(hql);
    }
}
```
```
FILE: FindResult.hql | HqlQuery
```hql
select p.ProductName, p.UnitPrice from ShopProduct p where p.ProductId in (select ol.ProductId from ShopOrderLine ol where ol.Quantity > 5) or p.ProductId in (select l.ToProductId from ShopProductLink l where l.FromProductId = 4)
```
REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names of the entity classes not named in the SQL (ShopCustomer, ShopOrder, ShopOrderLineAllocation, ShopDepartment) are the class names in plural form: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments. The names ShopProducts, ShopOrderLines and ShopProductLinks are taken from FindResult.sql.",
    "Column names equal property names, as the input gives no other column names.",
    "Composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are mapped with composite-id mapped=\"true\", so the entity itself is the identifier and carries the key properties; no separate identifier class was added and no Equals/GetHashCode were added. The query reads no composite-keyed entity instances.",
    "Identifiers use the assigned generator, since the translation only reads data and must not generate keys.",
    "FindResult.sql uses UNION, which HQL does not support. The translation replaces the UNION of two IN-subqueries by an OR of the two IN-predicates on ProductId. Both forms select the same products, because IN ignores duplicates and ProductId is not nullable.",
    "The query is written in HQL, so no native SQL file is produced and the SQL text of FindResult.sql is not copied into the answer.",
    "Entity names in HQL are the unqualified class names (auto-import is at its default true). The class mapping names are fully qualified as Shop.ShopProduct and so on.",
    "The query class is named FindResultQuery because a class may not have a member with the same name as itself; the public static method keeps the name FindResult, as the query name requires.",
    "Nullable reference types: the nullable string properties Notes (ShopCustomer and ShopOrderLineAllocation) are declared string?; the other string properties are non-nullable and initialised with null! to avoid compiler warnings. Nullability is not changed by the mapping.",
    "ParentDepartmentId is int? in the entity and is mapped as a nullable column without a type attribute; NHibernate infers the type from the .NET property type.",
    "The decimal UnitPrice properties are mapped with NHibernate's default decimal type, and no precision or scale is set; the query only reads them.",
    "The schema is written as {{schema}} in every table attribute, as the rules require."
  ]
}
```