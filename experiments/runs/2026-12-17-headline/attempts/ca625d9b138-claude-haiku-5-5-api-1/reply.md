FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string? Name { get; set; }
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
    public virtual int? CustomerId { get; set; }
    public virtual DateTime? PlacedAt { get; set; }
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
    public virtual int? ProductId { get; set; }
    public virtual string? Description { get; set; }
    public virtual int Quantity { get; set; }
    public virtual decimal? UnitPrice { get; set; }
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
    public virtual string? ProductName { get; set; }
    public virtual string? Sku { get; set; }
    public virtual decimal? UnitPrice { get; set; }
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
    public virtual string? Name { get; set; }
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public virtual int LinkId { get; set; }
    public virtual int? FromProductId { get; set; }
    public virtual int? ToProductId { get; set; }
}
```

FILE: ShopMappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" />
    <property name="Description" column="Description" type="string" />
    <property name="Quantity" column="Quantity" type="int" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" />
    <property name="Sku" column="Sku" type="string" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" />
    <property name="ToProductId" column="ToProductId" type="int" />
  </class>
</hibernate-mapping>
```

FILE: FindOrderingByAnUnprojectedKeyUnderASliceQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderingByAnUnprojectedKeyUnderASliceQuery
{
    private const string Sql = """
        SELECT TOP (3) p.ProductName AS ProductName, COUNT(*) AS Lines
        FROM {{schema}}.ShopOrderLines AS ol
        INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
        GROUP BY p.ProductId, p.ProductName
        ORDER BY Lines DESC, p.ProductId ASC
        """;

    public static IQuery FindOrderingByAnUnprojectedKeyUnderASlice(ISession session)
    {
        return session.CreateSQLQuery(Sql);
    }
}
```

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.sql | SqlQuery
```sql
SELECT TOP (3) p.ProductName AS ProductName, COUNT(*) AS Lines
FROM {{schema}}.ShopOrderLines AS ol
INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
GROUP BY p.ProductId, p.ProductName
ORDER BY Lines DESC, p.ProductId ASC
```

REPORT:
```json
{
  "model": "Claude (Anthropic), version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives no table names for ShopCustomer, ShopOrder, ShopOrderLineAllocation, ShopDepartment and ShopProductLink. I used ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments and ShopProductLinks, following the pattern of the given ShopOrderLines and ShopProducts.",
    "Column names equal property names, as the resultMaps of ShopMapper.xml show. Java types map as: Integer to int (keys) or int? (other fields), int to int, boolean to bool, String to string?, BigDecimal to decimal?, LocalDateTime to DateTime?.",
    "The ShopMapper.xml resultMaps are carried by the mapping document ShopMappings.hbm.xml, which holds all seven classes. Each class element carries schema=\"{{schema}}\".",
    "Composite keys use composite-id with mapped=\"true\" on the entity itself, with key-property names equal to the entity properties. I did not add Equals and GetHashCode overrides, which NHibernate recommends for composite identifiers. The query does not load these entities, so this does not affect it.",
    "Keys use the generator 'assigned', because the translation inserts nothing.",
    "The query FindOrderingByAnUnprojectedKeyUnderASlice is translated as native SQL, not HQL, so that TOP (3), the ORDER BY alias and the integer type of COUNT(*) stay exactly as in the source. The SQL text is embedded as a constant in the C# file and repeated in the .sql file; both carry {{schema}}.",
    "The query method returns session.CreateSQLQuery(sql), whose result type ISQLQuery is an IQuery. Each row comes back as object[] with ProductName and then Lines.",
    "The C# class is named FindOrderingByAnUnprojectedKeyUnderASliceQuery, because a member may not have the same name as its enclosing type.",
    "The source resultType ShopOrderLine does not match the projected columns ProductName and Lines. The specification of the call was followed: the rows are the two projected fields in that order.",
    "The mapping document has no assembly attribute, and class names are fully qualified with the namespace Shop."
  ]
}
```