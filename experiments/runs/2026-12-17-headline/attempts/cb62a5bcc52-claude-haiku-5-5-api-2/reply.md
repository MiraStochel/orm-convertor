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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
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

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" />
    <property name="Sku" column="Sku" type="string" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" />
    <property name="ToProductId" column="ToProductId" type="int" />
  </class>
</hibernate-mapping>
```

FILE: FindScalarSubqueryAgainstABoundValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindScalarSubqueryAgainstABoundValueQuery
{
    private const string Hql = @"select o from ShopOrder o where (select count(*) from ShopOrderLine ol where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId) >= :minLines";

    public static IQuery FindScalarSubqueryAgainstABoundValue(ISession session, int minLines)
    {
        return session.CreateQuery(Hql).SetParameter("minLines", minLines);
    }
}
```

FILE: FindScalarSubqueryAgainstABoundValue.hql | HqlQuery
```
select o from ShopOrder o where (select count(*) from ShopOrderLine ol where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId) >= :minLines
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names of the entities other than ShopOrders and ShopOrderLines are not given in the input; they are assumed to be the class names in plural: ShopCustomers, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks.",
    "Column names are assumed to equal the property names of the entity classes.",
    "Primary keys are assumed: ShopCustomer(CustomerId); ShopOrder(CompanyId, OrderId); ShopOrderLine(CompanyId, OrderId, LineNumber); ShopOrderLineAllocation(CompanyId, OrderId, LineNumber, AllocationId); ShopProduct(ProductId); ShopDepartment(DepartmentId); ShopProductLink(LinkId).",
    "Composite keys are mapped with composite-id mapped=\"true\", so the entity class is its own identifier; the three composite-key entity classes therefore override Equals and GetHashCode over their key properties. This is an addition beyond the input's plain property classes.",
    "Foreign-key-like columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are mapped as plain scalar properties, not as associations, so the mapped rows and columns stay as in the input.",
    "Key generation is 'assigned' because the translated code only reads data.",
    "Column types: int, string, decimal (default precision and scale), boolean (bit) and DateTime; the database's own datetime or datetime2 type is read as DateTime.",
    "Non-nullable reference-type properties are initialised with null! to avoid nullable warnings; nullable ones are declared with '?'.",
    "The native SQL query is translated to HQL: the correlated COUNT(*) subquery becomes a count(*) subquery in HQL, and the comparison with the bound minLines parameter is kept. The entity alias returns ShopOrder entities, as the source returns whole rows of ShopOrders.",
    "Because the query is HQL, no SqlQuery file is written; the HQL text is held once in the .hql file and once as a constant in the C# query file.",
    "The entity classes are placed in one file (Shop.cs) and all mappings in one file (Shop.hbm.xml); the mapping root has no assembly attribute and class names are fully qualified (Shop.ShopOrder and so on).",
    "The static class holding the query method is named FindScalarSubqueryAgainstABoundValueQuery; the method name follows the source query name.",
    "Lazy loading is left at the NHibernate default; all entity properties are public virtual to allow proxies."
  ]
}
```