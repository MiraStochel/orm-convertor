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

    public override bool Equals(object? obj) =>
        obj is CustomerOrderId other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId;

    public override int GetHashCode() =>
        HashCode.Combine(CompanyId, OrderId);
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

    public override bool Equals(object? obj) =>
        obj is OrderLineId other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber;

    public override int GetHashCode() =>
        HashCode.Combine(CompanyId, OrderId, LineNumber);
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

    public override bool Equals(object? obj) =>
        obj is OrderLineAllocationId other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber
        && AllocationId == other.AllocationId;

    public override int GetHashCode() =>
        HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.CustomerOrderId">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.OrderLineId">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="4" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true" class="Shop.OrderLineAllocationId">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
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
    private const string Sql = """
        SELECT ol.[Description] AS [Text]
        FROM [{{schema}}].[ShopOrderLines] AS ol
        WHERE ol.[Quantity] > 5
        UNION
        SELECT p.[ProductName] AS [Text]
        FROM [{{schema}}].[ShopProducts] AS p
        WHERE p.[UnitPrice] > 100
        """;

    public static IQuery FindResult(ISession session) =>
        session.CreateSQLQuery(Sql).AddScalar("Text", NHibernateUtil.String);
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT ol.[Description] AS [Text]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[Quantity] > 5
UNION
SELECT p.[ProductName] AS [Text]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > 100
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult is written as native SQL (session.CreateSQLQuery), because HQL in NHibernate has no UNION operator. The SQL text is embedded in FindResult.cs, since the runtime cannot read the .sql file, and is also given as its own SqlQuery file.",
    "The FindResult query returns a single scalar column. With AddScalar(\"Text\", NHibernateUtil.String), NHibernate returns each row as the string value of Text, not as a one-element array. The caller reads the value by the field name Text.",
    "The UNION keeps the JPQL semantics: it removes duplicate rows, as the SQL UNION does. The JPQL comparisons ol.Quantity > 5 and p.UnitPrice > 100 are kept unchanged.",
    "The three composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use composite-id with mapped=\"true\" and top-level identifier classes CustomerOrderId, OrderLineId and OrderLineAllocationId. These classes replace the nested Java classes, because the nested form would need the '+' notation in class names. The entities keep their CompanyId, OrderId, LineNumber and AllocationId properties, as in the input.",
    "The identifier classes override Equals and GetHashCode, which NHibernate needs for composite identifiers.",
    "The input has no associations, so the foreign-key columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are mapped as plain properties, as in the input. No many-to-one or collection mappings are added.",
    "Java Integer is mapped to int, and the nullable columns map to int? or string?. Java String properties that are NOT NULL are non-nullable reference types initialised with null!. Java BigDecimal is mapped to decimal with precision 18 and scale 4. Java LocalDateTime is mapped to DateTime (DATETIME2(3) in the database). Java boolean is mapped to bool.",
    "CustomerId of ShopCustomer uses the identity generator. ProductId, DepartmentId and LinkId use the assigned generator, since the input declares no generation strategy for them. The composite keys use the assigned behaviour of the mapped composite identifier.",
    "Sku is mapped with type AnsiString, because the column is VARCHAR(32).",
    "The mapping file has no assembly attribute on the root element. The caller's build supplies it.",
    "The mapping file is a single file (Shop.hbm.xml) for all entity classes and identifier classes.",
    "The query class is named FindResultQuery, and its method is FindResult(ISession session), with no parameters. The spelling of the class name is a choice made here, as the input does not give one.",
    "No lazy-loading or cascade settings are given beyond the NHibernate defaults, since the task sets none."
  ]
}
```