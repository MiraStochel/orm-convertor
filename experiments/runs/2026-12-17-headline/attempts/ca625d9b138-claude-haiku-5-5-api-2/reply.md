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

    public override bool Equals(object? obj) =>
        obj is ShopOrder other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId;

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

    public override bool Equals(object? obj) =>
        obj is ShopOrderLine other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber;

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

    public override bool Equals(object? obj) =>
        obj is ShopOrderLineAllocation other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber
        && AllocationId == other.AllocationId;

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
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

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderingByAnUnprojectedKeyUnderASliceMapper
{
    public static IQuery FindOrderingByAnUnprojectedKeyUnderASlice(ISession session)
    {
        const string hql = """
            select p.ProductName, count(*)
            from ShopOrderLine ol, ShopProduct p
            where ol.ProductId = p.ProductId
            group by p.ProductId, p.ProductName
            order by count(*) desc, p.ProductId asc
            """;
        return session.CreateQuery(hql).SetMaxResults(3);
    }
}
```

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.hql | HqlQuery
```hql
select p.ProductName, count(*)
from ShopOrderLine ol, ShopProduct p
where ol.ProductId = p.ProductId
group by p.ProductId, p.ProductName
order by count(*) desc, p.ProductId asc
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names ShopOrderLines and ShopProducts are taken from the SQL of the query; ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments and ShopProductLinks are guessed from the class names, since the input names no table for them.",
    "Column names equal the property names, as the MyBatis result maps indicate.",
    "Integer maps to int?, int to int, BigDecimal to decimal?, boolean to bool, LocalDateTime to DateTime?, String to string?. Mapping attributes omit type, so NHibernate infers it from the property type. No precision or scale is declared for decimals.",
    "Single-column ids use the 'assigned' generator because the translated code only reads; no inserts are made.",
    "Composite ids are mapped with composite-id mapped=\"true\" on the entity itself. The entities with composite keys override Equals and GetHashCode over their key properties.",
    "Entity names are the short class names, relying on NHibernate's default auto-import.",
    "The query is written in HQL, not LINQ, because its projection of ProductName and Lines has no named type that a LINQ method signature could return.",
    "The query class is named FindOrderingByAnUnprojectedKeyUnderASliceMapper after the source mapper; the method keeps the query id.",
    "The HQL joins ShopOrderLine and ShopProduct with a comma-separated from clause and an equality in where, which is the ad-hoc join form that needs no ON support.",
    "The ordering key ProductId is not projected; it is used only in group by and order by, as in the source.",
    "COUNT(*) corresponds to count(*). NHibernate returns it as a 64-bit integer, whereas SQL Server returns int, so each row's Lines value is an Int64 in the result array.",
    "TOP (3) is emulated with SetMaxResults(3), which the caller's dialect must render for SQL Server 2022, for example MsSql2012Dialect or later.",
    "The result rows are object arrays of (string ProductName, long Lines), in the order given by the HQL order by clause.",
    "No native SQL query is used, so no SqlQuery file is written."
  ]
}
```