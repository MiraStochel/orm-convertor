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

    public class CustomerOrderId
    {
        public virtual int? CompanyId { get; set; }

        public virtual int? OrderId { get; set; }

        public CustomerOrderId()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is CustomerOrderId other
                && Equals(CompanyId, other.CompanyId)
                && Equals(OrderId, other.OrderId);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId);
        }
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

    public class OrderLineId
    {
        public virtual int? CompanyId { get; set; }

        public virtual int? OrderId { get; set; }

        public virtual int? LineNumber { get; set; }

        public OrderLineId()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is OrderLineId other
                && Equals(CompanyId, other.CompanyId)
                && Equals(OrderId, other.OrderId)
                && Equals(LineNumber, other.LineNumber);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId, LineNumber);
        }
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

    public class OrderLineAllocationId
    {
        public virtual int? CompanyId { get; set; }

        public virtual int? OrderId { get; set; }

        public virtual int? LineNumber { get; set; }

        public virtual int? AllocationId { get; set; }

        public OrderLineAllocationId()
        {
        }

        public override bool Equals(object? obj)
        {
            return obj is OrderLineAllocationId other
                && Equals(CompanyId, other.CompanyId)
                && Equals(OrderId, other.OrderId)
                && Equals(LineNumber, other.LineNumber)
                && Equals(AllocationId, other.AllocationId);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
        }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrder+CustomerOrderId">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrderLine+OrderLineId">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.ShopOrderLineAllocation+OrderLineAllocationId">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" not-null="true" />
    <property name="Sku" column="Sku" type="string" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="int" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindResultQueries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQueries
{
    public static IQuery FindResult(ISession session)
    {
        const string hql = "select p from ShopProduct p where length(p.ProductName) = 6";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```text
select p from ShopProduct p where length(p.ProductName) = 6
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes keep the Java class names and the Java property names; Java Integer maps to int?, Java int and boolean to int and bool, Java BigDecimal to decimal, Java LocalDateTime to DateTime, and non-nullable String columns to non-nullable string properties initialised with null!.",
    "All mappings are in one document, Shop.hbm.xml, with no assembly attribute on the root, as the rules require; the class names in the document are written as Shop.<Name>, so the caller's build must resolve them in its own assembly.",
    "Every table is written with schema=\"{{schema}}\" on its class element.",
    "ShopCustomer uses the identity generator (the source's GenerationType.IDENTITY); the other entities have no generation strategy in the source and use the assigned generator.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation use the nested identifier classes CustomerOrderId, OrderLineId and OrderLineAllocationId, kept nested as in the source, with composite-id mapped=\"true\" (the NHibernate counterpart of JPA @IdClass). The nested class names are written with '+' in the class attribute.",
    "The identifier classes implement Equals and GetHashCode over their key properties, as the source does.",
    "The query class is named FindResultQueries, because a class cannot carry the same name as its method FindResult; the method itself is FindResult(ISession session) and returns session.CreateQuery(hql).",
    "The HQL text is embedded as a constant in the C# file and also given alone in FindResult.hql; the query has no parameters.",
    "length() is translated by the MsSql dialect to SQL Server LEN, as the Hibernate SQL Server dialect does, so trailing spaces are ignored in both.",
    "No precision or scale is given for BigDecimal in the source, so the NHibernate default decimal mapping is used; only reads are performed, so this does not affect the rows returned.",
    "The datetime2 column read as DateTime yields an unspecified DateTime kind; the source uses LocalDateTime, so no time-zone conversion is applied by either side in the UTC environment.",
    "No column or table name is a reserved word that needs quoting, so no quoting is written and hbm2ddl.keywords is left to the caller.",
    "Lazy loading stays at its default; the entity classes are not sealed and their mapped properties are virtual, so proxies are possible."
  ]
}
```