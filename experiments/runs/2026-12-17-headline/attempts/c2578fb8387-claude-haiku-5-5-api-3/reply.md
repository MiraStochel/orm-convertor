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
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" />
    <property name="PlacedAt" column="PlacedAt" />
    <property name="IsCancelled" column="IsCancelled" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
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

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" />
    <property name="ToProductId" column="ToProductId" />
  </class>

</hibernate-mapping>
```

FILE: FindInOverASetOperation.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInOverASetOperationQuery
{
    private const string Hql = """
        select p.ProductName, p.UnitPrice
        from ShopProduct p
        where p.ProductId in (select ol.ProductId from ShopOrderLine ol where ol.Quantity > 5)
           or p.ProductId in (select l.ToProductId from ShopProductLink l where l.FromProductId = 4)
        """;

    public static IQuery FindInOverASetOperation(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindInOverASetOperation.hql | HqlQuery
```hql
select p.ProductName, p.UnitPrice
from ShopProduct p
where p.ProductId in (select ol.ProductId from ShopOrderLine ol where ol.Quantity > 5)
   or p.ProductId in (select l.ToProductId from ShopProductLink l where l.FromProductId = 4)
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names of the entities not named in the SQL are the plural of the class names: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments. ShopProducts, ShopOrderLines and ShopProductLinks are taken from the SQL.",
    "Column names equal the property names of the entity classes.",
    "The UNION of the native SQL is not expressible in HQL, so the IN over the union is written as two IN subqueries joined by OR. Because UNION only removes duplicates and ProductId is an int key, the filtered rows are the same.",
    "The query is written as HQL, not as native SQL and not as LINQ, because the projection of two fields must come back as rows of values and the LINQ form returns IQueryable<TEntity>. Therefore no SqlQuery file is included.",
    "The HQL text is embedded as a constant in the C# query file and is identical to the .hql file.",
    "The C# class holding the method is named FindInOverASetOperationQuery, because a class and a member cannot share the name FindInOverASetOperation.",
    "Tables with composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are mapped with composite-id mapped=\"true\", so the entity class is its own identifier. The entities do not override Equals or GetHashCode; this does not affect the rows returned by the query.",
    "All identifiers use the assigned generator, since the translated code only reads.",
    "Mappings omit not-null constraints and explicit column types; NHibernate infers the types from the properties.",
    "The mapping file has no assembly attribute on hibernate-mapping, as the rules require; class names are given with their namespace Shop.",
    "Non-nullable reference-type properties are initialised with null! to avoid nullable warnings; the property types are otherwise unchanged.",
    "The schema placeholder {{schema}} is written in the schema attribute of every class mapping."
  ]
}
```