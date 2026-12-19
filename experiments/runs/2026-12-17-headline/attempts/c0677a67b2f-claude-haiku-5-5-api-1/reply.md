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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" length="100" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" not-null="true" length="200" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="4" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" length="100" />
    <property name="Sku" column="Sku" not-null="true" length="32" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="4" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" length="100" />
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

FILE: FindJoinBeyondEqualities.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindJoinBeyondEqualitiesQuery
{
    public static IQuery FindJoinBeyondEqualities(ISession session)
    {
        const string hql = """
            select p.ProductName, ol.Description
            from ShopProduct p
            left join ShopOrderLine ol on ol.ProductId = p.ProductId and ol.UnitPrice < p.UnitPrice
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindJoinBeyondEqualities.hql | HqlQuery
```hql
select p.ProductName, ol.Description
from ShopProduct p
left join ShopOrderLine ol on ol.ProductId = p.ProductId and ol.UnitPrice < p.UnitPrice
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the input is Shop, so the entity classes use the file-scoped namespace Shop; the mapping names the classes Shop.ShopCustomer etc., and HQL uses the short names via auto-import.",
    "Each entity class is a plain class with public virtual properties and no attributes; the mapping is one Shop.hbm.xml file for all entities, with the root element carrying no assembly attribute.",
    "The Java IdClass pairs (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are folded into the entities: each composite key is mapped with composite-id mapped=\"true\" over the entity's own key properties, which matches the JPA IdClass semantics where the key fields are on the entity. The nested Java id classes are therefore not translated as separate C# classes.",
    "The three composite-key entities override Equals and GetHashCode over their key properties, as NHibernate needs for an entity used as its own identifier.",
    "Foreign-key columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are mapped as plain scalar properties, as the Java source does, not as associations, so the query results are not changed by lazy loading or extra joins.",
    "Generators: ShopCustomers uses identity, as in the Java source (GenerationType.IDENTITY); the other tables have no generation in the Java source and are mapped with the assigned generator.",
    "Java types map as follows: Integer to int, or int? where the column is nullable; String to string, or string? where nullable; BigDecimal to decimal with precision 18 and scale 4; LocalDateTime to DateTime; boolean to bool; primitive int to int.",
    "Java nullability annotations (nullable = false) are reflected in the mapping as not-null; the C# non-nullable string properties use the null-forgiving initializer = null!.",
    "The HQL uses the NHibernate ad-hoc join syntax 'left join Entity alias on condition' (supported in NHibernate 5.x for entities without a mapped association), so the ON condition is kept as the SQL LEFT OUTER JOIN condition, as in the JPQL source.",
    "The JPQL 'as' aliases in the select clause are dropped, because the projection order is what the caller relies on; the rows come back as object arrays in the order ProductName, Description.",
    "The query class is named FindJoinBeyondEqualitiesQuery, because a C# class cannot share its name with a member of the same name; the method name FindJoinBeyondEqualities is kept as the source query name.",
    "The HQL text is embedded in the C# method as a raw string literal and also written in FindJoinBeyondEqualities.hql; both carry the same text.",
    "The {{schema}} placeholder is written as the schema of every table in the class mappings, and no tables are created, altered or dropped."
  ]
}
```