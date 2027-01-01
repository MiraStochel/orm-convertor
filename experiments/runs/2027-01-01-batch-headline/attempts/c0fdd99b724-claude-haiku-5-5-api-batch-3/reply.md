FILE: Shop.Entities.cs | CSharpEntity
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
        obj is ShopOrder other && CompanyId == other.CompanyId && OrderId == other.OrderId;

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
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber;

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
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber
        && AllocationId == other.AllocationId;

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="Notes" column="Notes" type="String" not-null="false" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Description" column="Description" type="String" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" not-null="true" />
    <property name="Notes" column="Notes" type="String" not-null="false" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" type="String" not-null="true" />
    <property name="Sku" column="Sku" type="String" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" not-null="false" />
    <property name="Name" column="Name" type="String" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" type="Int32" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="Int32" not-null="true" />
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
        const string hql = "select ol from Shop.ShopOrderLine ol where exists (select a.AllocationId from Shop.ShopOrderLineAllocation a, Shop.ShopOrder o where a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId and a.LineNumber = ol.LineNumber and o.CompanyId = a.CompanyId and o.OrderId = a.OrderId and o.CustomerId > 1)";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```text
select ol from Shop.ShopOrderLine ol where exists (select a.AllocationId from Shop.ShopOrderLineAllocation a, Shop.ShopOrder o where a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId and a.LineNumber = ol.LineNumber and o.CompanyId = a.CompanyId and o.OrderId = a.OrderId and o.CustomerId > 1)
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Column names equal the property names, as EF Core's default convention would give; no column renaming exists in the input.",
    "Every table is mapped in the schema {{schema}} through the schema attribute of each class element.",
    "The four tables with a composite key (ShopOrders, ShopOrderLines, ShopOrderLineAllocations) use composite-id with mapped=\"true\", so the entity class is its own identifier; the three composite-key entity classes therefore override Equals and GetHashCode over their key properties.",
    "The single-column keys (CustomerId, ProductId, DepartmentId, LinkId) use the identity generator, matching EF Core's default for integer keys; the queries do not insert, so the generator is not exercised.",
    "Non-nullable C# string properties are mapped with not-null=\"true\" and nullable ones with not-null=\"false\"; this follows EF Core's required/optional convention and does not affect reads.",
    "Property types: int -> Int32, bool -> Boolean, string -> String, decimal -> Decimal, DateTime -> DateTime, int? -> Int32 with not-null=\"false\". The SQL column types are left to the existing tables; no precision or scale is declared.",
    "The input declares no navigation properties and no foreign keys in the EF model, so no associations are mapped.",
    "Non-nullable reference-type properties carry the null-forgiving initializer = null! to avoid nullable warnings; this does not change the mapping.",
    "The FindResult query was translated to HQL, not to LINQ. The input's Join plus Any is an inner join under EXISTS; since ShopOrders is keyed by (CompanyId, OrderId), the join matches at most one order per allocation, so the EXISTS form returns the same order lines as the source without duplicates.",
    "The HQL uses fully qualified entity names (Shop.ShopOrderLine and so on) so that it does not depend on auto-import.",
    "The C# class cannot be named FindResult because it would then contain a member of the same name, so the static class is named FindResultQueries; the method is named FindResult as the query requires.",
    "The HQL text is embedded in the C# file as a constant and also supplied as the separate FindResult.hql file with identical content.",
    "The entity file carries using System; because the caller's implicit usings are named only for query files; the entity file uses DateTime and HashCode.",
    "The root element has no assembly attribute, as the rules require; the caller's build supplies the assembly name.",
    "The mapping is a single file for all classes, Shop.hbm.xml, and no session factory or configuration is included, as the rules require."
  ]
}
```