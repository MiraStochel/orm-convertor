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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="4" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="int" not-null="true" />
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
        const string hql = "select p.ProductName, p.UnitPrice from ShopProduct p where p.ProductId in (select ol.ProductId from ShopOrderLine ol where ol.Quantity > 5) or p.ProductId in (select l.ToProductId from ShopProductLink l where l.FromProductId = 4)";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select p.ProductName, p.UnitPrice from ShopProduct p where p.ProductId in (select ol.ProductId from ShopOrderLine ol where ol.Quantity > 5) or p.ProductId in (select l.ToProductId from ShopProductLink l where l.FromProductId = 4)
```

REPORT:
```json
{
  "model": "Claude, Anthropic large language model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "HQL has no UNION, so the source UNION of two ProductId sets is written as two IN subqueries joined by OR. This is equivalent here because the selected ProductId columns are NOT NULL and the outer select has no DISTINCT, so each product appears once in both versions.",
    "The query is written in HQL, not as native SQL, so no SqlQuery file is included.",
    "The query class is named FindResultQuery because a static class named FindResult cannot hold a method named FindResult; the method is FindResult(ISession session).",
    "The HQL text is held as a const string in FindResult.cs and repeated verbatim in FindResult.hql.",
    "HQL uses unqualified entity names (ShopProduct, ShopOrderLine, ShopProductLink), which relies on the default auto-import = true.",
    "The classes are mapped with full names (Shop.ShopCustomer, …) and no assembly attribute on the root element, as the rules require; resolution relies on the caller's assembly being loaded.",
    "The three composite-key entities (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use composite-id mapped=\"true\", i.e. the entity is its own identifier. To support this they override Equals and GetHashCode on their key properties. This is the only addition beyond the input's properties.",
    "Foreign keys are mapped as plain columns (e.g. ShopOrder.CustomerId, ShopOrderLine.ProductId), not as many-to-one associations, to keep the entity shapes identical to the input classes.",
    "Sku is mapped as AnsiString (VARCHAR(32)) to match the table's non-Unicode column; all other strings are mapped as string (NVARCHAR) with the column lengths of the table.",
    "Decimal columns DECIMAL(18,4) are mapped with precision 18 and scale 4; DateTime uses NHibernate's default mapping under MsSql2012Dialect (no sql-type is set on the property, since sql-type belongs to the column element).",
    "Primary keys of ShopProduct, ShopDepartment and ShopProductLink are assigned generators because the input gives no generation rule; ShopCustomer uses identity, matching IDENTITY(1,1).",
    "Non-nullable string properties are initialized with null! to avoid nullable-reference warnings; nullable properties use string? and int?.",
    "The entity file keeps the input's single file name Shop.cs and the mapping is one file, Shop.hbm.xml.",
    "The query is not translated to LINQ; the caller's HQL query method returns an IQuery whose rows are object arrays in the order ProductName, UnitPrice."
  ]
}
```