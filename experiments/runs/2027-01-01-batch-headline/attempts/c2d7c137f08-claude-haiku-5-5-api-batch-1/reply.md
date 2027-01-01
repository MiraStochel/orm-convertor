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
    public virtual CustomerOrderId Id { get; set; } = null!;
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }

    public class CustomerOrderId
    {
        public virtual int CompanyId { get; set; }
        public virtual int OrderId { get; set; }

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
namespace Shop;

public class ShopOrderLine
{
    public virtual OrderLineId Id { get; set; } = null!;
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
namespace Shop;

public class ShopOrderLineAllocation
{
    public virtual OrderLineAllocationId Id { get; set; } = null!;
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

        public override bool Equals(object? obj) =>
            obj is OrderLineAllocationId other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;

        public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id name="Id" class="Shop.ShopOrder+CustomerOrderId">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CompanyId" column="CompanyId" type="int" insert="false" update="false" />
    <property name="OrderId" column="OrderId" type="int" insert="false" update="false" />
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id name="Id" class="Shop.ShopOrderLine+OrderLineId">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="CompanyId" column="CompanyId" type="int" insert="false" update="false" />
    <property name="OrderId" column="OrderId" type="int" insert="false" update="false" />
    <property name="LineNumber" column="LineNumber" type="int" insert="false" update="false" />
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id name="Id" class="Shop.ShopOrderLineAllocation+OrderLineAllocationId">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="CompanyId" column="CompanyId" type="int" insert="false" update="false" />
    <property name="OrderId" column="OrderId" type="int" insert="false" update="false" />
    <property name="LineNumber" column="LineNumber" type="int" insert="false" update="false" />
    <property name="AllocationId" column="AllocationId" type="int" insert="false" update="false" />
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

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session)
    {
        const string hql = "select p.ProductName, ol.Description from ShopProduct p left join ShopOrderLine ol with ol.ProductId = p.ProductId and ol.Quantity > 5";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select p.ProductName, ol.Description from ShopProduct p left join ShopOrderLine ol with ol.ProductId = p.ProductId and ol.Quantity > 5
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every entity is a public non-sealed class in file-scoped namespace Shop; the input's package Shop is the namespace.",
    "The three IdClass key classes are kept as public nested classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) inside their entity files, with the same names as the input, and with Equals and GetHashCode overridden.",
    "Each composite key is mapped as a composite-id named Id whose class is the nested key class. The entity therefore gains an Id property, and the key columns remain available as the entity's own CompanyId, OrderId and LineNumber properties, mapped with insert=false and update=false so that the key columns are not mapped twice for writing. Nothing in this translation writes data.",
    "Integer identifiers and primitive int fields map to int; nullable Integer fields (ParentDepartmentId) map to int?; nullable String fields (Notes) map to string?; non-null String fields are declared non-nullable and initialised with null! to satisfy nullable reference types.",
    "BigDecimal maps to decimal with NHibernate's default precision and scale, since the input gives no precision or scale. The columns are only read by the query, so this does not affect the rows returned.",
    "LocalDateTime maps to DateTime and boolean maps to boolean (assumed to be a bit column in SQL Server).",
    "ShopCustomer.CustomerId uses the identity generator, as GenerationType.IDENTITY requires. The other entities have no generation strategy in the input and therefore use the assigned generator.",
    "The entity classes are mapped in one document, Shop.hbm.xml, with full class names (Shop.ShopCustomer and so on). The root element has no assembly attribute, as the rules require. No namespace attribute is used.",
    "The HQL uses the unqualified entity names ShopProduct and ShopOrderLine. NHibernate's default auto-import makes them resolve to the fully qualified entity names.",
    "The input's JPQL join with an ON condition but no association is translated as an HQL ad-hoc join using the 'with' clause, which is assumed to be supported by NHibernate 5.7 for a left join between unrelated entities.",
    "The projection lists the two fields without aliases, so each row comes back as an object array in the order ProductName, Description, as required.",
    "The HQL text is also embedded as a constant in the C# query file, so that the file compiles on its own and matches the separate FindResult.hql file.",
    "The query uses HQL rather than the LINQ provider, and no native SQL query is needed, so no SqlQuery file is produced.",
    "Duplicate column mappings (the key columns mapped both in the composite-id and as read-only properties) are assumed to be accepted by NHibernate's column-duplication check, because the read-only properties are neither insertable nor updatable."
  ]
}
```