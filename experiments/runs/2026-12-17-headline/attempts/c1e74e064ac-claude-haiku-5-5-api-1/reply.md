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

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" length="100" />
    <property name="Notes" column="Notes" length="400" />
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
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" length="100" />
    <property name="Sku" column="Sku" not-null="true" length="32" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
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

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderingByAnUnprojectedKeyUnderASliceQueries
{
    private const string Hql = """
        select p.ProductName, cast(count(ol.LineNumber) as int)
        from ShopOrderLine ol, ShopProduct p
        where p.ProductId = ol.ProductId
        group by p.ProductId, p.ProductName
        order by count(ol.LineNumber) desc, p.ProductId asc
        """;

    public static IQuery FindOrderingByAnUnprojectedKeyUnderASlice(ISession session)
    {
        return session.CreateQuery(Hql).SetMaxResults(3);
    }
}
```

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.hql | HqlQuery
```text
select p.ProductName, cast(count(ol.LineNumber) as int)
from ShopOrderLine ol, ShopProduct p
where p.ProductId = ol.ProductId
group by p.ProductId, p.ProductName
order by count(ol.LineNumber) desc, p.ProductId asc
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source SQL is translated to HQL (not native SQL), so no SqlQuery file is produced. The HQL is a theta join (from ShopOrderLine ol, ShopProduct p where p.ProductId = ol.ProductId) because no association is mapped and the join needs no navigation property.",
    "TOP (3) is translated as SetMaxResults(3) inside the query method, since HQL has no limit clause and the query has no parameters.",
    "The count is wrapped in cast(... as int) so that the value is an Int32 like SQL Server's COUNT(*), not an Int64 as NHibernate returns by default. count(ol.LineNumber) equals COUNT(*) because LineNumber is NOT NULL and the join is inner.",
    "The query method's class is named FindOrderingByAnUnprojectedKeyUnderASliceQueries because C# does not allow a member with the same name as its enclosing type. The method name is kept as the source query name. The HQL is held as a raw string literal in the .cs file, identical to the .hql file.",
    "Composite primary keys are mapped with <composite-id mapped=\"true\"> on the entity itself, so the entity's own key properties (CompanyId, OrderId, LineNumber, AllocationId) are the identifier. No separate key classes are added. Equals/GetHashCode are not overridden, since the spec asks for no extra members; identity-based use of these entities (for example session.Get) is therefore not guaranteed to be correct, but no query in this translation needs it.",
    "Foreign keys are not mapped as associations (many-to-one or one-to-many); the FK columns are mapped as plain properties (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId), which avoids duplicate column mappings with composite keys.",
    "Entity names are the unqualified class names, relying on NHibernate's default auto-import, and class attributes use the fully qualified names Shop.<ClassName>. The root element has no assembly attribute, as required.",
    "Generators: ShopCustomers uses identity (IDENTITY(1,1) column); the other single-column keys (ShopProducts, ShopDepartments, ShopProductLinks) use assigned because their primary keys are not identity columns.",
    "Types are left to NHibernate's reflection-based inference (string, decimal, DateTime, bool, int?). Lengths are given for string columns only; decimal precision and scale are not mapped because they affect only schema generation, which the translation does not perform.",
    "Non-nullable string properties are initialised with null! to avoid nullable-reference warnings. The nullable columns Notes and ParentDepartmentId are mapped without not-null.",
    "The query reads the first three rows of the ordering with ProductName first and Lines second, both as positional values in each object[] row."
  ]
}
```