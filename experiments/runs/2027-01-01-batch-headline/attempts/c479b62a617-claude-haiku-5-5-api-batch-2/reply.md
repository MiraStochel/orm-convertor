FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" length="100" not-null="true" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="4" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" not-null="true" />
    <property name="ToProductId" column="ToProductId" not-null="true" />
  </class>
</hibernate-mapping>
```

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

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    private const string Hql = """
        select p.ProductName, ol.Description
        from ShopProduct p
        left join ShopOrderLine ol on ol.ProductId = p.ProductId and ol.Quantity > 5
        """;

    public static IQuery FindResult(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select p.ProductName, ol.Description
from ShopProduct p
left join ShopOrderLine ol on ol.ProductId = p.ProductId and ol.Quantity > 5
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "One mapping document (Shop.hbm.xml) holds all seven classes; the root element has namespace=\"Shop\" and no assembly attribute.",
    "Every table uses schema=\"{{schema}}\" on its class element.",
    "ShopCustomer.CustomerId is an IDENTITY column (generator identity); the other tables have no generated key in the input and use generator assigned.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are mapped with composite-id mapped=\"true\", so the entity class itself is the identifier. The nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes are not translated, because they have no counterpart in the mapping.",
    "The input has no associations, so the foreign-key columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are mapped as plain scalar properties, as in the input. No many-to-one or collection is added.",
    "Java types map as: Integer and int to int (int? for the nullable ParentDepartmentId and string? for nullable text), String to string, LocalDateTime to DateTime (datetime2 is read as DateTime), boolean to bool, BigDecimal to decimal with precision 18 and scale 4.",
    "Sku is VARCHAR(32) in the database, so it is mapped with type AnsiString; the other strings use the default string type.",
    "Property types are left to reflection except where a length, precision, scale or AnsiString type is needed. The HQL type names are not written explicitly.",
    "FindResult is written in HQL, with the entity names ShopProduct and ShopOrderLine resolved by auto-import. The ad-hoc left join uses the on clause with the same condition as the JPQL. I assume NHibernate 5.7 HQL accepts an on clause on an unrelated entity join; if it does not, the join would have to be rewritten.",
    "The FindResult select lists the two fields positionally, so each row is an object array of ProductName and Description; the source's as-aliases are dropped, since the projection is positional.",
    "The HQL text is repeated as a raw string constant in FindResultQuery.cs, so the class compiles on its own with the file FindResult.hql carrying the same text.",
    "The entity classes have no Equals or GetHashCode overrides, and no attributes, as the answer form requires.",
    "No native SQL query and no LINQ query is written, so no SqlQuery or CSharpLinqQuery file is produced."
  ]
}
```