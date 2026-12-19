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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" generator="assigned" />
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
    <id name="ProductId" column="ProductId" generator="assigned" />
    <property name="ProductName" />
    <property name="Sku" />
    <property name="UnitPrice" />
    <property name="IsDiscontinued" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" generator="assigned" />
    <property name="ParentDepartmentId" />
    <property name="Name" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" generator="assigned" />
    <property name="FromProductId" />
    <property name="ToProductId" />
  </class>

</hibernate-mapping>
```

FILE: FindAverageInFloatingPoint.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindAverageInFloatingPointQuery
{
    private const string Hql = "select ol.ProductId, avg(cast(ol.Quantity as double)) from ShopOrderLine ol group by ol.ProductId";

    public static IQuery FindAverageInFloatingPoint(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindAverageInFloatingPoint.hql | HqlQuery
```hql
select ol.ProductId, avg(cast(ol.Quantity as double)) from ShopOrderLine ol group by ol.ProductId
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query was translated to HQL rather than native SQL or LINQ; the result is a projection returned as object arrays in the order ProductId, AverageQuantity.",
    "The HQL cast 'as double' maps to SQL Server FLOAT, matching the source CAST(... AS FLOAT); the average is therefore a double.",
    "Table names other than ShopOrderLines are not given in the input; each was assumed to be the class name with a plural 's' (ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks).",
    "Column names are assumed to equal the property names.",
    "Classes without a single key (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are mapped with composite-id mapped=\"true\", so the entity itself serves as identifier; this suffices for querying but not for identity-based loading.",
    "Identifiers of single-key classes use generator 'assigned', since no identity or sequence information was given.",
    "The HQL text is embedded as a constant in the C# method and is also written to the .hql file; the method does not read the file at runtime.",
    "The C# class is named FindAverageInFloatingPointQuery because a method may not share the name of its enclosing class.",
    "Non-nullable string properties carry a null! initializer to avoid nullable warnings; this does not change the mapping.",
    "The mapping uses namespace=\"Shop\", so the entity names used in HQL are the unqualified class names via auto-import.",
    "Decimal columns use NHibernate's default precision and scale; no length was specified in the input.",
    "The {{schema}} placeholder is written as the schema of every table in the mapping and in the input SQL, which was translated to HQL."
  ]
}
```