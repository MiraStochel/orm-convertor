FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual string Name { get; set; } = null!;

    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int CustomerId { get; set; }

    public virtual DateTime PlacedAt { get; set; }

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
using System;

namespace Shop;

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
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System;

namespace Shop;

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
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public virtual int ProductId { get; set; }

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
    public virtual int DepartmentId { get; set; }

    public virtual int? ParentDepartmentId { get; set; }

    public virtual string Name { get; set; } = null!;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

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
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="int" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindAverageInAProjection.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindAverageInAProjectionQueries
{
    private const string Hql = """
        select ol.ProductId, cast(avg(ol.Quantity) as Int32), cast(avg(ol.UnitPrice) as Decimal)
        from ShopOrderLine ol
        group by ol.ProductId
        """;

    public static IQuery FindAverageInAProjection(ISession session) => session.CreateQuery(Hql);
}
```

FILE: FindAverageInAProjection.hql | HqlQuery
```hql
select ol.ProductId, cast(avg(ol.Quantity) as Int32), cast(avg(ol.UnitPrice) as Decimal)
from ShopOrderLine ol
group by ol.ProductId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are in namespace Shop, as the Java package is Shop; the Java classes ShopCustomer, ShopOrder, ShopOrderLine, ShopOrderLineAllocation, ShopProduct, ShopDepartment and ShopProductLink keep their names.",
    "The Java fields become public virtual properties with the same names. Non-nullable reference properties use null! initialisation; Notes and similar nullable columns are string?; ParentDepartmentId is int? because its column is nullable.",
    "Java Integer and int map to C# int; BigDecimal maps to decimal; LocalDateTime maps to DateTime (DATETIME2(3)); boolean maps to bool.",
    "The Java IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated as separate classes. The composite keys are mapped with composite-id mapped=\"true\", so the entity classes carry the key properties themselves and override Equals and GetHashCode over them.",
    "ShopCustomers uses the identity generator, as the Java IDENTITY strategy does. ShopProducts, ShopDepartments and ShopProductLinks use the assigned generator, since their Java ids have no generation strategy.",
    "The Java classes have no associations, so the mapping maps only scalar columns and no many-to-one or foreign-key relationships.",
    "The mapping is one file, Shop.hbm.xml, with namespace=\"Shop\" and no assembly attribute. Every table carries schema=\"{{schema}}\".",
    "Sku is VARCHAR(32) and is mapped with the AnsiString type; all other text columns are mapped as string with their declared lengths.",
    "The UnitPrice decimal columns are mapped as decimal with precision 18 and scale 4, matching DECIMAL(18,4).",
    "The HQL cast type names Int32 and Decimal are assumed to be accepted by NHibernate's HQL cast. The Java cast to BigDecimal(38,6) cannot carry precision and scale in NHibernate's cast, so the NHibernate cast uses the dialect's default decimal type. The values are the same, because SQL Server's AVG over DECIMAL(18,4) already has scale 4.",
    "The Java cast of avg(Quantity) to Integer is kept as cast to Int32. In SQL Server, AVG over INT already truncates to int, so the values match.",
    "The query class is named FindAverageInAProjectionQueries, because a class named FindAverageInAProjection would clash with the method of the same name. The file is still named FindAverageInAProjection.cs.",
    "The HQL text is written both in the .hql file and as a constant in the C# file, so the method passes the same text to session.CreateQuery.",
    "The select clause of the projection carries no aliases; the rows come back as object arrays in the order ProductId, AverageQuantity, AveragePrice.",
    "No session factory, configuration or connection string is written, as the task requires."
  ]
}
```