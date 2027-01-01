FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int? CustomerId { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual int? CompanyId { get; set; }
    public virtual int? OrderId { get; set; }
    public virtual int? CustomerId { get; set; }
    public virtual DateTime? PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is ShopOrder other && CompanyId == other.CompanyId && OrderId == other.OrderId;
    }

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public virtual int? CompanyId { get; set; }
    public virtual int? OrderId { get; set; }
    public virtual int? LineNumber { get; set; }
    public virtual int? ProductId { get; set; }
    public virtual string? Description { get; set; }
    public virtual int Quantity { get; set; }
    public virtual decimal? UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is ShopOrderLine other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public virtual int? CompanyId { get; set; }
    public virtual int? OrderId { get; set; }
    public virtual int? LineNumber { get; set; }
    public virtual int? AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is ShopOrderLineAllocation other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;
    }

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public virtual int? ProductId { get; set; }
    public virtual string? ProductName { get; set; }
    public virtual string? Sku { get; set; }
    public virtual decimal? UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public virtual int? DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string? Name { get; set; }
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public virtual int? LinkId { get; set; }
    public virtual int? FromProductId { get; set; }
    public virtual int? ToProductId { get; set; }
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
    <property name="IsCancelled" column="IsCancelled" type="bool" />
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
    <property name="IsDiscontinued" column="IsDiscontinued" type="bool" />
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

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session)
    {
        const string hql = "select p.ProductName, count(*) from ShopOrderLine ol, ShopProduct p where p.ProductId = ol.ProductId group by p.ProductId, p.ProductName order by count(*) desc, p.ProductId asc";
        return session.CreateQuery(hql).SetMaxResults(3);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select p.ProductName, count(*) from ShopOrderLine ol, ShopProduct p where p.ProductId = ol.ProductId group by p.ProductId, p.ProductName order by count(*) desc, p.ProductId asc
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names for entities without an explicit table in the input are the entity name in plural: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments, ShopProductLinks. ShopOrderLines and ShopProducts are taken from the native SQL of findResult.",
    "Column names equal the property names of the Java classes and of the MyBatis result maps.",
    "Java Integer maps to int?, int to int, boolean to bool, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?. Key columns are assumed NOT NULL in the database.",
    "Composite keys use <composite-id mapped=\"true\"> with the entity itself as identifier class, so no extra key class is needed. Equals and GetHashCode are overridden in ShopOrder, ShopOrderLine and ShopOrderLineAllocation over their key properties, as the mapped composite identifier requires. These are methods, not mapped properties or attributes.",
    "Single-column keys use assigned generators, since the input defines no generation.",
    "ShopDepartment.ParentDepartmentId is mapped as a plain column, not as a many-to-one association, to keep the mapping identical to the input's column-level model.",
    "The result maps customer, customerOrder, orderLine, orderLineAllocation, product, department and productLink have no queries that use them; they are translated only as entity mappings.",
    "findResult: MyBatis with resultType ShopOrderLine would not carry ProductName and Lines, so the translation follows the required projection of ProductName and Lines in this order.",
    "findResult is rewritten in HQL as a comma join of ShopOrderLine and ShopProduct with the same join condition as the INNER JOIN. COUNT(*) is used for the row count, and ORDER BY count(*) DESC, p.ProductId ASC replaces ORDER BY Lines DESC, because HQL cannot order by a select alias.",
    "TOP (3) is translated as SetMaxResults(3) on the query, which MsSql2012Dialect renders with OFFSET/FETCH; the ORDER BY clause makes this valid.",
    "The query class is named FindResultQuery, because a C# member cannot have the same name as its enclosing class and the method must be named FindResult.",
    "No SqlQuery file is written, since the only query is written in HQL.",
    "The mapping document has no assembly attribute and uses the class names with the namespace Shop, as the instructions require.",
    "Nullable reference types are used for string properties, and the mapping types are given explicitly (int, string, bool, decimal, DateTime)."
  ]
}
```