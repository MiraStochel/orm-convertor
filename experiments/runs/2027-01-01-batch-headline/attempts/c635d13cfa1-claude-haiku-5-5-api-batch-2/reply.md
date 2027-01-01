FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = default!;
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
    public virtual string Description { get; set; } = default!;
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
    public virtual string ProductName { get; set; } = default!;
    public virtual string Sku { get; set; } = default!;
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
    public virtual string Name { get; set; } = default!;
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
    <property name="PlacedAt" not-null="true">
      <column name="PlacedAt" sql-type="DATETIME2(3)" />
    </property>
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
    <property name="UnitPrice" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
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
    <property name="UnitPrice" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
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

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session)
    {
        const string hql = """
            select p.ProductName, count(*)
            from ShopOrderLine ol, ShopProduct p
            where p.ProductId = ol.ProductId
            group by p.ProductId, p.ProductName
            order by count(*) desc, p.ProductId asc
            """;
        return session.CreateQuery(hql).SetMaxResults(3);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select p.ProductName, count(*)
from ShopOrderLine ol, ShopProduct p
where p.ProductId = ol.ProductId
group by p.ProductId, p.ProductName
order by count(*) desc, p.ProductId asc
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are public classes in namespace Shop with public virtual properties and no attributes, as the task requires; Integer maps to int, nullable Integer to int?, nullable String to string?, non-nullable String to string with default!, boolean to bool, BigDecimal to decimal, LocalDateTime to DateTime.",
    "One mapping document Shop.hbm.xml covers all seven entities; the root element has namespace=\"Shop\" and no assembly attribute; every table carries schema=\"{{schema}}\".",
    "Composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are mapped with composite-id mapped=\"true\", so the entity classes act as their own identifiers; no Equals/GetHashCode overrides were added because the task fixes the entity shape and the queries do not need them.",
    "ShopCustomer uses the identity generator; ShopProduct, ShopDepartment and ShopProductLink use the assigned generator, since their keys are not identity columns.",
    "Foreign keys are not mapped as associations; the Java classes hold only scalar key properties (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId), so they are mapped as scalar properties and no many-to-one or collection mapping was added.",
    "Sku is VARCHAR(32) and is mapped with type AnsiString; PlacedAt is DATETIME2(3) and carries sql-type DATETIME2(3); UnitPrice is DECIMAL(18,4) and carries precision 18 and scale 4.",
    "The MyBatis resultMap elements have no queries of their own and are therefore represented only by the mapping documents; the Java mapper namespaces are not carried over.",
    "The only query, findResult, is translated to HQL. Its MyBatis resultType ShopOrderLine cannot carry ProductName and Lines, so the projection is taken as the task describes it: the select lists ProductName and count(*) in that order.",
    "HQL has no TOP, so TOP (3) is expressed as SetMaxResults(3) on the query returned by session.CreateQuery(hql); this is a call on the returned query, not a change of its text.",
    "The join is written as a theta join (from ShopOrderLine ol, ShopProduct p where p.ProductId = ol.ProductId), because no association is mapped between the two entities.",
    "HQL cannot order by a select alias, so ORDER BY Lines DESC is written as order by count(*) desc; the select clause carries no aliases because the caller reads the fields by position.",
    "COUNT(*) yields a 64-bit integer in NHibernate where SQL Server returns int; the values are the same and the caller compares them as equal values.",
    "The HQL text is embedded in the C# file as a raw string constant and also written to FindResult.hql, identical in content.",
    "The C# class is named FindResultQuery, because C# does not allow a member named FindResult inside a class of the same name; the file is named FindResult.cs as the method name requires.",
    "The method returns IQuery and takes only ISession, since the query has no parameters.",
    "DateTime values are read without time zone conversion, because LocalDateTime has no zone and the process runs in UTC.",
    "Nullable reference types: non-nullable string properties are declared with default! to avoid warnings; no behaviour depends on that."
  ]
}
```