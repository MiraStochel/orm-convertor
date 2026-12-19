FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System;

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
        public int CompanyId { get; set; }
        public int OrderId { get; set; }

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
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }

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
        public int CompanyId { get; set; }
        public int OrderId { get; set; }
        public int LineNumber { get; set; }
        public int AllocationId { get; set; }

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id class="Shop.ShopOrder+CustomerOrderId" mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id class="Shop.ShopOrderLine+OrderLineId" mapped="true">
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
    <composite-id class="Shop.ShopOrderLineAllocation+OrderLineAllocationId" mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" not-null="true" />
    <property name="ToProductId" column="ToProductId" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindSetOperation.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class FindSetOperationQueries
{
    public static IQuery FindSetOperation(ISession session)
    {
        return session
            .CreateSQLQuery("SELECT ol.Description AS Text FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5 UNION SELECT p.ProductName AS Text FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 100")
            .SetResultTransformer(Transformers.PassThrough);
    }
}
```

FILE: FindSetOperation.sql | SqlQuery
```sql
SELECT ol.Description AS Text FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 5 UNION SELECT p.ProductName AS Text FROM {{schema}}.ShopProducts AS p WHERE p.UnitPrice > 100
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindSetOperation uses UNION, which HQL and the NHibernate LINQ provider do not support; it is translated to native T-SQL with the same UNION (distinct rows, as in the JPQL set operation) and returned through session.CreateSQLQuery.",
    "The SQL is also given as the SqlQuery file FindSetOperation.sql; the C# method repeats the same text inline because the caller compiles the C# file as it is.",
    "The rows are returned as object[] (one element, Text) by applying Transformers.PassThrough, to match the stated array contract; without a result transformer a single-column native query would return the bare scalar.",
    "The C# class holding the query method is named FindSetOperationQueries, because a member may not have the same name as its enclosing type.",
    "Composite identifiers use the mapped composite-id form (composite-id with class and mapped=\"true\"), which is the NHibernate counterpart of JPA @IdClass; the entity keeps its own key properties, and the nested key classes CustomerOrderId, OrderLineId and OrderLineAllocationId are kept inside their entity classes with Equals and GetHashCode.",
    "Nested key classes are referenced in the mapping as Shop.ShopOrder+CustomerOrderId and similar, the CLR nested-type notation.",
    "Class names in the mapping are fully qualified (Shop.<Name>) and no assembly attribute is written, as required.",
    "ShopCustomer.CustomerId uses an identity generator; the other entities use the assigned generator, since their JPA ids have no @GeneratedValue.",
    "Java Integer primary keys and non-nullable columns map to int; nullable columns map to string? or int? in the entity classes (ParentDepartmentId is int?, Notes is string?).",
    "No precision or scale was given for the BigDecimal columns, so NHibernate's default decimal mapping is used.",
    "PlacedAt maps to DateTime, IsCancelled and IsDiscontinued to bool, and Java LocalDateTime is taken as the SQL Server datetime2 column type.",
    "All entities are in one mapping document, Shop.hbm.xml; the entity files carry the using System directive they need.",
    "Non-nullable string properties are initialized to string.Empty to avoid nullable warnings; the mapping does not depend on this value."
  ]
}
```