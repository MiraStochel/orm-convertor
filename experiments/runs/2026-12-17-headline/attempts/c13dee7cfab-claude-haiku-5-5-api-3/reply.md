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
}
```

FILE: CustomerOrderId.cs | CSharpEntity
```csharp
namespace Shop;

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
}
```

FILE: OrderLineId.cs | CSharpEntity
```csharp
namespace Shop;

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
}
```

FILE: OrderLineAllocationId.cs | CSharpEntity
```csharp
namespace Shop;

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
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id class="Shop.CustomerOrderId" mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id class="Shop.OrderLineId" mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId">
      <column name="ProductId" not-null="true" />
    </property>
    <property name="Description">
      <column name="Description" length="200" not-null="true" />
    </property>
    <property name="Quantity">
      <column name="Quantity" not-null="true" />
    </property>
    <property name="UnitPrice">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id class="Shop.OrderLineAllocationId" mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku" type="AnsiString">
      <column name="Sku" length="32" not-null="true" />
    </property>
    <property name="UnitPrice">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued">
      <column name="IsDiscontinued" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId">
      <column name="FromProductId" not-null="true" />
    </property>
    <property name="ToProductId">
      <column name="ToProductId" not-null="true" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindOrdering.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderingQuery
{
    public static IQuery FindOrdering(ISession session)
    {
        string hql = "select ol from ShopOrderLine ol order by ol.ProductId asc, ol.Quantity desc";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindOrdering.hql | HqlQuery
```
select ol from ShopOrderLine ol order by ol.ProductId asc, ol.Quantity desc
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The composite keys follow the Java IdClass pattern: each entity is mapped with composite-id mapped=\"true\" and a separate key class (CustomerOrderId, OrderLineId, OrderLineAllocationId) with the same key property names, Equals and GetHashCode. The Java nested key classes are written as top-level classes in namespace Shop, because the mapping refers to them by full name.",
    "The key classes carry public virtual properties and an Equals/GetHashCode override; the entity classes carry no Equals/GetHashCode and no attributes.",
    "The Java foreign-key columns (ShopOrders.CustomerId, ShopOrderLines.ProductId, ShopDepartments.ParentDepartmentId, ShopProductLinks.FromProductId/ToProductId, and the composite FKs) are mapped as plain scalar properties, as the Java input does, not as many-to-one or set associations.",
    "The query class is named FindOrderingQuery because a C# class and a method cannot share the name FindOrdering inside the same class scope; the method is named FindOrdering as required.",
    "The HQL text is written both in FindOrdering.hql and as a string literal in FindOrdering.cs; the method passes the literal to session.CreateQuery. The query has no parameters.",
    "The HQL uses the unqualified entity name ShopOrderLine, which NHibernate resolves through the default auto-import setting for the mapped class Shop.ShopOrderLine.",
    "The order by clause is kept exactly as in the source, without a tie-breaker. Rows that tie on ProductId and Quantity have no defined order in the source, so their order is taken as the database returns it.",
    "ShopCustomers.CustomerId uses the identity generator; all other tables use the assigned generator because the Java input declares no generation strategy for them.",
    "The Sku column is VARCHAR(32) and is mapped with the AnsiString type, so no implicit nvarchar conversion occurs. The PlacedAt column is DATETIME2(3) and is mapped with sql-type datetime2(3).",
    "Decimal properties are mapped with precision 18 and scale 4 to match DECIMAL(18,4); the Java BigDecimal and LocalDateTime types are translated to C# decimal and DateTime.",
    "Non-nullable string properties are initialised with null! to satisfy nullable reference types without warnings; nullable columns (Notes, ParentDepartmentId) are declared as string? and int?.",
    "Lazy loading is left at the NHibernate default, so the entity properties are virtual for proxying.",
    "A single mapping document Shop.hbm.xml covers all entity classes, and its root element carries no assembly attribute.",
    "The {{schema}} placeholder is written as the schema attribute of every class element, as required."
  ]
}
```