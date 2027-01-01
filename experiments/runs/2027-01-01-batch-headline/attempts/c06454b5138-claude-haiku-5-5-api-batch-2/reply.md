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

        public override bool Equals(object? obj)
            => obj is CustomerOrderId other
               && CompanyId == other.CompanyId
               && OrderId == other.OrderId;

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId);
    }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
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

    public class OrderLineId
    {
        public virtual int CompanyId { get; set; }
        public virtual int OrderId { get; set; }
        public virtual int LineNumber { get; set; }

        public override bool Equals(object? obj)
            => obj is OrderLineId other
               && CompanyId == other.CompanyId
               && OrderId == other.OrderId
               && LineNumber == other.LineNumber;

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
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

        public override bool Equals(object? obj)
            => obj is OrderLineAllocationId other
               && CompanyId == other.CompanyId
               && OrderId == other.OrderId
               && LineNumber == other.LineNumber
               && AllocationId == other.AllocationId;

        public override int GetHashCode()
            => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrder+CustomerOrderId">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrderLine+OrderLineId">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrderLineAllocation+OrderLineAllocationId">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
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

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session)
    {
        return session.CreateSQLQuery("SELECT ol.ProductId AS ProductId, CAST(AVG(ol.Quantity) AS int) AS AverageQuantity, CAST(AVG(ol.UnitPrice) AS decimal(38, 6)) AS AveragePrice FROM {{schema}}.ShopOrderLines AS ol GROUP BY ol.ProductId")
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("AverageQuantity", NHibernateUtil.Int32)
            .AddScalar("AveragePrice", NHibernateUtil.Decimal);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId, CAST(AVG(ol.Quantity) AS int) AS AverageQuantity, CAST(AVG(ol.UnitPrice) AS decimal(38, 6)) AS AveragePrice FROM {{schema}}.ShopOrderLines AS ol GROUP BY ol.ProductId
```

REPORT:

```json
{
  "model": "Claude (by Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult is written as native T-SQL (session.CreateSQLQuery), not HQL: NHibernate's HQL cast takes Hibernate-style type names and I was not confident it accepts decimal(38,6). The T-SQL uses CAST(AVG(Quantity) AS int) and CAST(AVG(UnitPrice) AS decimal(38,6)), which matches the cast semantics of the JPQL source.",
    "The native query uses AddScalar with Int32, Int32 and Decimal so that the row fields come back with fixed types, in the order ProductId, AverageQuantity, AveragePrice, as object arrays.",
    "The query class is named FindResultQuery because a class named FindResult cannot hold a method named FindResult in C#. The method keeps the name FindResult and takes only ISession session.",
    "The SQL text is written once in the SqlQuery file and once as a string literal in the C# method, since the method cannot read the file.",
    "The composite identifiers mirror the JPA @IdClass with <composite-id mapped=\"true\" class=...>. The entity keeps its key properties directly, and the identifier classes are the nested classes ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId and ShopOrderLineAllocation.OrderLineAllocationId, referenced in the mapping as Shop.ShopOrder+CustomerOrderId and so on. Each identifier class has a parameterless constructor and overrides Equals and GetHashCode.",
    "Java Integer identifiers and non-null Integer/int columns are mapped to int. The nullable Integer ParentDepartmentId is mapped to int?. Notes columns are string?, and non-null string columns are string with = null!.",
    "ShopCustomer uses the identity generator, as the input's GenerationType.IDENTITY says. The other single-key entities use the assigned generator, since the input declares no generator for them.",
    "The mapping documents are in one file, Shop.hbm.xml. They carry no assembly attribute, so the class names are resolved by the caller's build. Column types and lengths are not given in the input, so NHibernate's default type inference is used.",
    "Entity classes have no Equals or GetHashCode overrides, except in the identifier classes, and no attributes. Virtual properties are used so that lazy proxies work.",
    "The input's 'schema' on each table is written as {{schema}} in the class mapping and in the SQL text, as the rules require."
  ]
}
```