FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int? CustomerId { get; set; }

    public virtual string Name { get; set; } = null!;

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

    public virtual DateTime PlacedAt { get; set; }

    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is ShopOrder other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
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

    public virtual string Description { get; set; } = null!;

    public virtual int Quantity { get; set; }

    public virtual decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is ShopOrderLine other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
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

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public virtual int? ProductId { get; set; }

    public virtual string ProductName { get; set; } = null!;

    public virtual string Sku { get; set; } = null!;

    public virtual decimal UnitPrice { get; set; }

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

    public virtual string Name { get; set; } = null!;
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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="Notes" column="Notes" type="String" />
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
    <property name="Description" column="Description" type="String" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" not-null="true" />
    <property name="Notes" column="Notes" type="String" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" not-null="true" />
    <property name="Sku" column="Sku" type="String" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" />
    <property name="Name" column="Name" type="String" not-null="true" />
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

FILE: FindAverageInFloatingPoint.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindAverageInFloatingPointQuery
{
    public static IQuery FindAverageInFloatingPoint(ISession session)
    {
        const string hql = """
            select ol.ProductId, avg(ol.Quantity)
            from ShopOrderLine ol
            group by ol.ProductId
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindAverageInFloatingPoint.hql | HqlQuery
```text
select ol.ProductId, avg(ol.Quantity)
from ShopOrderLine ol
group by ol.ProductId
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entities use the namespace Shop; the mapping document uses namespace=\"Shop\" so class names are short and HQL entity names resolve through the default auto-import.",
    "Java Integer maps to int?, primitive int to int, LocalDateTime to DateTime, BigDecimal to decimal, boolean to bool, String to string (non-nullable strings initialised with null!).",
    "The three composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are mapped with composite-id mapped=\"true\" on the entity's own key properties, instead of the nested IdClass types. Each such entity overrides Equals and GetHashCode over its key properties, as NHibernate requires for mapped composite identifiers.",
    "ShopCustomer uses the identity generator, as the source does. The other entities with a single @Id have no generator in the source, so they use the assigned generator.",
    "nullable=false is mapped as not-null=\"true\"; this only affects writes, and the translation performs none.",
    "Column types are left to the existing table definitions. No DDL is generated, and the mapping does not set precision or scale for decimals; this matters only for writes.",
    "The schema placeholder {{schema}} is written on every class element.",
    "The HQL select clause omits the 'as' aliases, because NHibernate's support for select aliases is uncertain. The row fields keep the order ProductId, AverageQuantity, and the caller reads rows by position.",
    "avg() over an integer column returns a floating-point (double) value in NHibernate, as it does in Hibernate, so the average is compared as a floating-point number.",
    "The query class is named FindAverageInFloatingPointQuery, because a C# class cannot have a member with the same name as itself. The method keeps the name FindAverageInFloatingPoint.",
    "The HQL text is embedded in the C# file as a local raw string literal and is also given as the separate .hql file, with the same text.",
    "The row order is not compared, so the query has no order by clause.",
    "The hbm.xml document has no assembly attribute, as the rules require.",
    "The mapping is one file for all entities, named Shop.hbm.xml."
  ]
}
```