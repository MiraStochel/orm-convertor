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
        public CustomerOrderId()
        {
        }

        public virtual int CompanyId { get; set; }

        public virtual int OrderId { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is CustomerOrderId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId;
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
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int LineNumber { get; set; }

    public virtual int ProductId { get; set; }

    public virtual string Description { get; set; } = null!;

    public virtual int Quantity { get; set; }

    public virtual decimal UnitPrice { get; set; }

    public class OrderLineId
    {
        public OrderLineId()
        {
        }

        public virtual int CompanyId { get; set; }

        public virtual int OrderId { get; set; }

        public virtual int LineNumber { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is OrderLineId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber;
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
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int LineNumber { get; set; }

    public virtual int AllocationId { get; set; }

    public virtual int AllocatedQuantity { get; set; }

    public virtual string? Notes { get; set; }

    public class OrderLineAllocationId
    {
        public OrderLineAllocationId()
        {
        }

        public virtual int CompanyId { get; set; }

        public virtual int OrderId { get; set; }

        public virtual int LineNumber { get; set; }

        public virtual int AllocationId { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is OrderLineAllocationId other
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

FILE: ShopMappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer, Shop" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopOrder, Shop" table="ShopOrders" schema="{{schema}}">
    <composite-id class="Shop.ShopOrder+CustomerOrderId, Shop" mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="bool" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine, Shop" table="ShopOrderLines" schema="{{schema}}">
    <composite-id class="Shop.ShopOrderLine+OrderLineId, Shop" mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation, Shop" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id class="Shop.ShopOrderLineAllocation+OrderLineAllocationId, Shop" mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopProduct, Shop" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" not-null="true" />
    <property name="Sku" column="Sku" type="string" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="bool" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment, Shop" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink, Shop" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="int" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session)
    {
        const string hql = "select p from ShopProduct p where length(p.ProductName) = 6";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select p from ShopProduct p where length(p.ProductName) = 6
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The ShopOrder, ShopOrderLine and ShopOrderLineAllocation entities use a composite id with mapped=\"true\" and a nested identifier class (CustomerOrderId, OrderLineId, OrderLineAllocationId), the NHibernate counterpart of the Java @IdClass. Their key properties are also entity properties, and the identifier classes implement Equals and GetHashCode.",
    "Nested class names are written in the hbm class attribute with '+' (Shop.ShopOrder+CustomerOrderId). The class attributes carry the assembly name 'Shop'; the caller's build is expected to replace it with its own assembly name, and the root element carries no assembly attribute.",
    "Foreign-key columns (ShopOrders.CustomerId, ShopOrderLines.ProductId, ShopDepartments.ParentDepartmentId, ShopProductLinks.FromProductId/ToProductId) are mapped as plain scalar properties, as in the Java source, and no associations are mapped.",
    "ShopCustomer uses the identity generator; the other entities use the assigned generator, since the Java source declares no generation for them.",
    "The HQL 'length' function is translated by the MsSql dialect to SQL Server LEN, which ignores trailing spaces. The source runs against the same database, so the same rows are expected; if the source's dialect gave LEN_BIG or DATALENGTH-like semantics, the result would differ, but this is not assumed.",
    "The HQL entity name 'ShopProduct' relies on NHibernate's default auto-import of unqualified class names.",
    "Nullable reference types: non-nullable string properties are declared with '= null!' and nullable columns use 'string?' and 'int?'. Primitive Java types int and boolean map to C# int and bool; BigDecimal maps to decimal; LocalDateTime maps to DateTime.",
    "The query holder class is named FindResultQuery, because the method FindResult cannot share its name with the class. The HQL text is repeated as a constant in the C# file, so the .hql file is not read at run time.",
    "Column precision and scale (18, 4) are written on the decimal columns only for completeness; they affect no query in this translation.",
    "The entity classes have no attributes and no mapping annotations, as the rules require; the mapping lives only in the hbm.xml document."
  ]
}
```