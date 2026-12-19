FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual string Name { get; set; } = string.Empty;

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

    public class CustomerOrderId
    {
        public virtual int CompanyId { get; set; }

        public virtual int OrderId { get; set; }

        public CustomerOrderId()
        {
        }

        public override bool Equals(object? obj) =>
            obj is CustomerOrderId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
    }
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

    public virtual string Description { get; set; } = string.Empty;

    public virtual int Quantity { get; set; }

    public virtual decimal UnitPrice { get; set; }

    public class OrderLineId
    {
        public virtual int CompanyId { get; set; }

        public virtual int OrderId { get; set; }

        public virtual int LineNumber { get; set; }

        public OrderLineId()
        {
        }

        public override bool Equals(object? obj) =>
            obj is OrderLineId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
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

    public class OrderLineAllocationId
    {
        public virtual int CompanyId { get; set; }

        public virtual int OrderId { get; set; }

        public virtual int LineNumber { get; set; }

        public virtual int AllocationId { get; set; }

        public OrderLineAllocationId()
        {
        }

        public override bool Equals(object? obj) =>
            obj is OrderLineAllocationId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;

        public override int GetHashCode() =>
            HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public virtual int ProductId { get; set; }

    public virtual string ProductName { get; set; } = string.Empty;

    public virtual string Sku { get; set; } = string.Empty;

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

    public virtual string Name { get; set; } = string.Empty;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrder+CustomerOrderId">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrderLine+OrderLineId">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrderLineAllocation+OrderLineAllocationId">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" />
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

FILE: FindCoalesceInAFilter.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCoalesceInAFilterQuery
{
    public static IQuery FindCoalesceInAFilter(ISession session)
    {
        const string hql = "select c from ShopCustomer c where coalesce(c.Notes, 'none') = 'none'";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCoalesceInAFilter.hql | HqlQuery
```hql
select c from ShopCustomer c where coalesce(c.Notes, 'none') = 'none'
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not reported by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindCoalesceInAFilter is written in HQL, so it has an HqlQuery file and a C# query file whose method returns session.CreateQuery(hql); the HQL text is duplicated as a const string in the C# file.",
    "The query class is named FindCoalesceInAFilterQuery because a class and a method cannot share the name FindCoalesceInAFilter in C# (CS0542); the method name is kept as given.",
    "The HQL uses the unqualified entity name ShopCustomer, which resolves through the default auto-import of the mapping.",
    "Class names in the mapping are the full names (Shop.ShopX) without an assembly attribute on the root element, as the instructions require; the caller's build is expected to supply the assembly name for type resolution.",
    "Nested key classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are mapped as composite identifiers with mapped=\"true\", which mirrors the EclipseLink @IdClass pattern: the identifier properties live on the entity and the key class is instantiated with the same property names. The key classes override Equals and GetHashCode as the Java originals do.",
    "ShopCustomer uses an identity generator, as the Java @GeneratedValue(IDENTITY) states; the other entities use the assigned generator because they declare no generation strategy.",
    "Java Integer fields that are not nullable map to int; the nullable ParentDepartmentId maps to int?; Notes and Notes of ShopOrderLineAllocation map to string?; boolean maps to bool; BigDecimal maps to decimal; LocalDateTime maps to DateTime.",
    "No explicit column lengths or decimal precision and scale are given in the source, so NHibernate's defaults apply to the decimal properties (19,5); this affects only writes and schema generation, not reads.",
    "Java nullable=false is mirrored with not-null=\"true\" on the properties; NHibernate does not enforce it on reads, so the query results are unaffected.",
    "All entities are placed in one mapping document, Shop.hbm.xml, and all table names are qualified with the schema placeholder {{schema}}.",
    "The coalesce(c.Notes, 'none') = 'none' condition is translated by NHibernate to SQL COALESCE on SQL Server, so the rows returned are those with a NULL Notes or the text 'none', exactly as the source query selects.",
    "The translation has not been compiled or run; the correctness of the mapping and of the query rests on the stated NHibernate behaviour."
  ]
}
```