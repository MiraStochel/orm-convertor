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
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="bool" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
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
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="bool" not-null="true" />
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
    public static IQuery FindResult(ISession session)
    {
        var hql = "select ol.Description as Text, ol.Quantity as Qty from ShopOrderLine ol";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select ol.Description as Text, ol.Quantity as Qty from ShopOrderLine ol
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are mapped with an embedded <composite-id> (no id class), so the Java nested id classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated; they are not entities and the embedded form maps the same key columns.",
    "The Java nested id classes are therefore dropped; no class of the entity set is renamed.",
    "The Java plain columns holding foreign keys (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are mapped as plain properties, as in the input; no many-to-one or one-to-many associations are mapped, because the input declares none.",
    "Entity class names in the mapping are the fully qualified names Shop.<Class>; the root element carries no assembly attribute, as the rules require. The short names used in HQL (for example ShopOrderLine) resolve through the default auto-import of NHibernate.",
    "ShopCustomer.CustomerId uses the identity generator (Java GenerationType.IDENTITY); all other entities use the assigned generator, because the input gives them no generation strategy.",
    "Java Integer and int map to C# int, and the nullable ParentDepartmentId and Notes columns map to int? and string?. Java BigDecimal maps to C# decimal with precision 18 and scale 4 to match DECIMAL(18,4). Java LocalDateTime maps to C# DateTime with NHibernate type DateTime, which MsSql2012Dialect writes as datetime2; the DATETIME2(3) column keeps millisecond precision on write, so sub-millisecond ticks are truncated on write.",
    "Sku is mapped with the NHibernate type AnsiString so that its parameters and writes use varchar(32) as the column does.",
    "The query class is named FindResultQuery, because a static class cannot share the name of its method FindResult (CS0542). The method is public static IQuery FindResult(ISession session) and returns session.CreateQuery(hql) with the HQL text declared as a local variable; the same text is stored in FindResult.hql.",
    "The Java query file FindResult.jpql is translated as HQL, unchanged in its text: the alias names Text and Qty are not reserved words in HQL, and the projection returns object[] rows with Text and Qty in that order.",
    "The mapping file is a single document named Shop.hbm.xml, which ends in .hbm.xml and therefore also in .xml, the extension the rules require for role XML.",
    "No native SQL query is written, so no SqlQuery file is supplied, and no LINQ query is written, so no CSharpLinqQuery file is supplied.",
    "Nullable reference types are satisfied by initialising non-nullable string properties with null! and by marking nullable columns with string?; no attributes are added to the entity classes.",
    "Lazy loading is left at its default; no proxies beyond the default ones are required by the queries."
  ]
}
```