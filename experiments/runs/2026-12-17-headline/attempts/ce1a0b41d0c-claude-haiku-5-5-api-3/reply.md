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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" not-null="true" />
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

FILE: FindOuterJoinWithAFilterInOn.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOuterJoinWithAFilterInOnQueries
{
    public static IQuery FindOuterJoinWithAFilterInOn(ISession session)
    {
        const string hql = "select p.ProductName, ol.Description from ShopProduct p left join ShopOrderLine ol on ol.ProductId = p.ProductId and ol.Quantity > 5";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindOuterJoinWithAFilterInOn.hql | HqlQuery
```hql
select p.ProductName, ol.Description
from ShopProduct p
left join ShopOrderLine ol on ol.ProductId = p.ProductId and ol.Quantity > 5
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names ShopProducts and ShopOrderLines are taken from the SQL input; the other tables are not named in the input and are assumed to be ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments and ShopProductLinks (class name plus 's'). These names are unverified.",
    "Column names are assumed to equal the property names.",
    "Primary keys: ShopProduct, ShopCustomer, ShopDepartment and ShopProductLink use their single Id property; ShopOrder, ShopOrderLine and ShopOrderLineAllocation use composite keys made of the leading key-like properties (CompanyId, OrderId, LineNumber, AllocationId), inferred from the shape of the input. Their composite ids use mapped=\"true\", so the entity classes override Equals and GetHashCode over the key properties.",
    "Single-column keys use the 'assigned' generator, so no identity values are generated or inserted; the translation only reads.",
    "Property types are left to NHibernate's reflection-based defaults; decimal properties use NHibernate's default decimal mapping, assumed compatible with the actual column precision and scale.",
    "Nullable reference properties (Notes, ParentDepartmentId) map as nullable columns; non-nullable string properties are initialised with null! to avoid nullable warnings.",
    "The namespace attribute of the mapping root is 'Shop', so HQL uses the short entity names ShopProduct and ShopOrderLine (auto-import).",
    "The query is written in HQL as an ad-hoc entity join (left join with an ON clause on unrelated entities), which NHibernate 5.7 supports. The Quantity > 5 filter sits in the ON clause, so products without a matching line still appear with a null Description, as in the SQL.",
    "The query method is in a class named FindOuterJoinWithAFilterInOnQueries because a C# method cannot share the name of its enclosing class.",
    "The query returns object[] rows of (ProductName, Description), as the projection requires.",
    "No native SQL file is produced because the query is written in HQL; the input SQL file is translated to HQL.",
    "The HQL text is embedded in the C# method as a string constant; the HQL file carries the same text.",
    "The translation was not run against the database and no mapping was validated by a build."
  ]
}
```