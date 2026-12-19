FILE: Shop.cs | CSharpEntity
```csharp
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

FILE: ShopMappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-package="Shop" auto-import="true">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Description" column="Description" type="String" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="Int32" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="Int32" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderingByAnUnprojectedKeyUnderASliceQuery
{
    private const string Hql = "select p.ProductName, cast(count(ol.LineNumber) as int) from ShopOrderLine as ol, ShopProduct as p where p.ProductId = ol.ProductId group by p.ProductId, p.ProductName order by count(ol.LineNumber) desc, p.ProductId asc";

    public static IQuery FindOrderingByAnUnprojectedKeyUnderASlice(ISession session)
    {
        return session.CreateQuery(Hql).SetMaxResults(3);
    }
}
```

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.hql | HqlQuery
```hql
select p.ProductName, cast(count(ol.LineNumber) as int) from ShopOrderLine as ol, ShopProduct as p where p.ProductId = ol.ProductId group by p.ProductId, p.ProductName order by count(ol.LineNumber) desc, p.ProductId asc
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes keep only their scalar properties; no many-to-one or one-to-many navigations were added, so all relationships of the schema are mapped as plain columns and no foreign key is mapped.",
    "Composite keys are mapped with composite-id mapped=\"true\" on the entity itself. Entities do not override Equals or GetHashCode; this is a risk if the caller later uses them as identity-map keys beyond the queries given.",
    "All entity mappings are in one document ShopMappings.hbm.xml with default-package=\"Shop\" and auto-import, so HQL uses the short class names. The root element has no assembly attribute.",
    "Every table mapping carries schema=\"{{schema}}\" on its class element.",
    "Sku is VARCHAR(32) and is mapped with the AnsiString type; all other strings are NVARCHAR and map to String.",
    "ShopDepartment.ParentDepartmentId and ShopOrderLine/Allocation nullable values are typed from the nullable CLR property types.",
    "The query is written in HQL: the theta join replaces the INNER JOIN, the GROUP BY and the ORDER BY count are kept, and the unprojected ProductId is used in ORDER BY as the source does.",
    "The ORDER BY alias Lines is not valid HQL, so the count expression is repeated in ORDER BY.",
    "count is cast to int so that the rows carry Int32 values as SQL Server's COUNT(*) does.",
    "TOP (3) is translated as SetMaxResults(3) applied in the query method; NHibernate's SQL Server dialect renders it with OFFSET/FETCH after the ORDER BY.",
    "The C# class name is FindOrderingByAnUnprojectedKeyUnderASliceQuery because a class cannot have a member of the same name; the public static method keeps the query name.",
    "The HQL text is duplicated as a private constant in the C# file and as the separate .hql file, with identical content.",
    "No native SQL file was produced because the query is expressible in HQL over the mapped entities.",
    "Only the CSharpQuery file carries using directives beyond the implicit ones: using NHibernate; is present; System is not repeated because the caller supplies it.",
    "The input contained no Dapper code or other queries; the translation covers the entity classes, the mapping of all six tables and the single query file given."
  ]
}
```