FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int? CustomerId { get; set; }
    public virtual string? Name { get; set; }
    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrder
{
    public virtual int? CompanyId { get; set; }
    public virtual int? OrderId { get; set; }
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
    public virtual int? CompanyId { get; set; }
    public virtual int? OrderId { get; set; }
    public virtual int? LineNumber { get; set; }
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
    public virtual int? CompanyId { get; set; }
    public virtual int? OrderId { get; set; }
    public virtual int? LineNumber { get; set; }
    public virtual int? AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public virtual int? ProductId { get; set; }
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
    public virtual int? DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string? Name { get; set; }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" />
    <property name="Notes" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
    </composite-id>
    <property name="CustomerId" />
    <property name="PlacedAt" />
    <property name="IsCancelled" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
      <key-property name="LineNumber" />
    </composite-id>
    <property name="ProductId" />
    <property name="Description" />
    <property name="Quantity" />
    <property name="UnitPrice" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
      <key-property name="LineNumber" />
      <key-property name="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" />
    <property name="Notes" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" />
    <property name="Sku" />
    <property name="UnitPrice" />
    <property name="IsDiscontinued" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" />
    <property name="Name" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" />
    <property name="ToProductId" />
  </class>
</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultMapper
{
    public static IQuery FindResult(ISession session)
    {
        const string sql = """
            SELECT TOP (3) p.ProductName AS ProductName, COUNT(*) AS Lines
            FROM {{schema}}.ShopOrderLines AS ol
            INNER JOIN {{schema}}.ShopProducts AS p ON p.ProductId = ol.ProductId
            GROUP BY p.ProductId, p.ProductName
            ORDER BY Lines DESC, p.ProductId ASC
            """;
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindResult.sql | SqlQuery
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
  "model": "Claude, made by Anthropic (exact version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are not given in the input except ShopOrderLines and ShopProducts, which follow the pattern class name plus 's'; the other tables are assumed to be ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopDepartments and ShopProductLinks.",
    "Column names equal the property names, since the MyBatis result maps give no different column names.",
    "Composite keys use <composite-id mapped=\"true\"> with the entity class itself as the identifier class; no Equals/GetHashCode overrides were added, because NHibernate compares component identifiers property by property.",
    "Every Java reference type (Integer, String, BigDecimal, LocalDateTime) is translated to a nullable C# type (int?, string?, decimal?, DateTime?), since the nullability of the columns is unknown; primitive int and boolean become int and bool.",
    "ShopDepartment.ParentDepartmentId and ShopProductLink's ids are mapped as plain properties, not as associations, to keep the behaviour of the input.",
    "FindResult is written as native SQL (session.CreateSQLQuery) so that TOP (3), the ORDER BY alias and the COUNT(*) result type (int) stay exactly as in the source; its rows come back as object[] in the order ProductName, Lines.",
    "The source's resultType ShopOrderLine does not contain ProductName or Lines; the projection is taken from the task statement, not from that resultType.",
    "The SQL text is embedded as a raw string constant in FindResult.cs and also given in FindResult.sql; both carry the {{schema}} placeholder and are identical.",
    "The mapping root uses namespace=\"Shop\" so that class names can be short; no assembly attribute is written.",
    "The mapper namespaces Shop.ShopMapper and Shop.FindResultMapper are not reproduced as files; the query class is named FindResultMapper after the source mapper.",
    "Entity files carry 'using System;' only where DateTime is used; no other usings are needed."
  ]
}
```