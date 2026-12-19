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
        obj is ShopOrderLine other && CompanyId == other.CompanyId
            && OrderId == other.OrderId && LineNumber == other.LineNumber;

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
        obj is ShopOrderLineAllocation other && CompanyId == other.CompanyId
            && OrderId == other.OrderId && LineNumber == other.LineNumber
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
    <id name="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" />
    <property name="Notes" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
    </composite-id>
    <property name="CustomerId" />
    <property name="PlacedAt" />
    <property name="IsCancelled" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
      <key-property name="LineNumber" />
    </composite-id>
    <property name="ProductId" />
    <property name="Description" />
    <property name="Quantity" />
    <property name="UnitPrice" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
      <key-property name="LineNumber" />
      <key-property name="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" />
    <property name="Notes" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId">
      <generator class="identity" />
    </id>
    <property name="ProductName" />
    <property name="Sku" />
    <property name="UnitPrice" />
    <property name="IsDiscontinued" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" />
    <property name="Name" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId">
      <generator class="identity" />
    </id>
    <property name="FromProductId" />
    <property name="ToProductId" />
  </class>

</hibernate-mapping>
```

FILE: FindScalarSubquery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindScalarSubqueryQueries
{
    private const string Hql = "select ol from ShopOrderLine ol where ol.UnitPrice > (select avg(p.UnitPrice) from ShopProduct p where p.UnitPrice > 1)";

    public static IQuery FindScalarSubquery(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindScalarSubquery.hql | HqlQuery
```hql
select ol from ShopOrderLine ol where ol.UnitPrice > (select avg(p.UnitPrice) from ShopProduct p where p.UnitPrice > 1)
```

REPORT:
```json
{
  "model": "Claude, a model made by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains no Dapper calls other than the SQL in FindScalarSubquery.sql, so only that query was translated; the entity classes were translated and mapped in full.",
    "The SQL query was translated to HQL (FindScalarSubquery.hql), which NHibernate translates back to the same SQL shape: a select of ShopOrderLines filtered by a scalar subquery of AVG(UnitPrice) over ShopProducts with UnitPrice > 1. The method returns IQuery, and the result is ShopOrderLine entities.",
    "The query class is named FindScalarSubqueryQueries because C# does not allow a member with the same name as its enclosing class.",
    "Table names are assumed to be the class names in plural: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks. ShopOrderLines and ShopProducts are taken from the SQL.",
    "Column names are assumed to equal the property names.",
    "Composite keys are assumed: ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). They are mapped with composite-id mapped=\"true\", so the entity class is its own identifier class; Equals and GetHashCode are overridden on these three entities over their key properties.",
    "Single-column keys (ShopCustomer, ShopProduct, ShopDepartment, ShopProductLink) are assumed to be identity columns.",
    "Column types are left to NHibernate's defaults inferred from the property types. The decimal precision of UnitPrice is assumed to be NHibernate's default; the actual SQL Server column type is not known.",
    "No associations (many-to-one, one-to-many) are mapped; the entities hold only the scalar columns, and ShopOrderLineAllocation is linked to ShopOrderLine only through the shared key columns.",
    "The mapping uses the namespace attribute Shop, so the unqualified entity names are used in HQL through NHibernate's default auto-import. No assembly attribute is written.",
    "Non-nullable reference properties are initialised with null! to avoid nullable-reference warnings; this is not an attribute and does not change the mapping.",
    "Every table is written with the placeholder {{schema}} in the schema attribute of each class element. HQL has no schema text."
  ]
}
```