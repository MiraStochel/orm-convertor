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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" length="100" />
    <property name="Notes" column="Notes" not-null="false" length="400" />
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
    <property name="Description" column="Description" not-null="true" length="200" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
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
    <property name="Notes" column="Notes" not-null="false" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" length="100" />
    <property name="Sku" column="Sku" type="AnsiString" not-null="true" length="32" />
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" not-null="false" />
    <property name="Name" column="Name" not-null="true" length="100" />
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

FILE: FindJoinOverTwoColumns.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindJoinOverTwoColumnsQueries
{
    private const string Hql = "select ol.Description, o.CustomerId from ShopOrderLine ol, ShopOrder o where o.CompanyId = ol.CompanyId and o.OrderId = ol.OrderId and o.CustomerId > 0";

    public static IQuery FindJoinOverTwoColumns(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindJoinOverTwoColumns.hql | HqlQuery
```hql
select ol.Description, o.CustomerId from ShopOrderLine ol, ShopOrder o where o.CompanyId = ol.CompanyId and o.OrderId = ol.OrderId and o.CustomerId > 0
```

REPORT:

```json
{
  "model": "Claude (Anthropic), version not certain",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entities are mapped flat: foreign-key columns (CustomerId, CompanyId/OrderId, ProductId, ParentDepartmentId, FromProductId, ToProductId) stay plain properties; no many-to-one or one-to-many associations are mapped, so the queries and the tables are untouched.",
    "Composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation use composite-id with mapped=\"true\", so the entity class is its own identifier class. No Equals/GetHashCode overrides were added; this affects only identity-map behaviour, not the rows read.",
    "ShopCustomer uses the identity generator (IDENTITY column). ShopProduct, ShopDepartment and ShopProductLink use the assigned generator because their keys are not identity columns.",
    "Sku (VARCHAR(32)) is mapped with type AnsiString so that it is read and compared as varchar; UnitPrice columns are DECIMAL(18,4) via explicit precision and scale; PlacedAt (DATETIME2(3)) is mapped as DateTime with the dialect's default datetime2 mapping.",
    "All mapping names use the schema {{schema}} on each class element; the hibernate-mapping root has no assembly attribute, and entity names are the full names Shop.<Class>.",
    "The source query joins ShopOrderLines to ShopOrders on two columns with an ON clause. Because no association is mapped, the HQL uses the theta-style form (from ShopOrderLine ol, ShopOrder o with the join conditions in where), which returns the same rows.",
    "The HQL select clause lists Description and CustomerId in that order without aliases; each row comes back as object[] with Text at index 0 and CustomerId at index 1, as the caller reads them by position.",
    "The C# class holding the query is named FindJoinOverTwoColumnsQueries, because a C# member cannot have the same name as its enclosing class; the public static method is named FindJoinOverTwoColumns as required.",
    "The HQL text is held as a constant in the C# file and is also written to FindJoinOverTwoColumns.hql, so the C# file compiles without depending on the .hql file being read at run time.",
    "Entity properties are public virtual; non-nullable reference-type properties carry the initializer = null! to compile cleanly under nullable reference types; nullable columns (Notes, ParentDepartmentId) are declared nullable.",
    "The entity file carries using System; for DateTime, because entity files are not named as receiving implicit usings."
  ]
}
```