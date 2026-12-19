FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int? CustomerId { get; set; }

    public virtual string Name { get; set; } = null!;

    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrder
{
    public virtual int? CompanyId { get; set; }

    public virtual int? OrderId { get; set; }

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
    public virtual int? CompanyId { get; set; }

    public virtual int? OrderId { get; set; }

    public virtual int? LineNumber { get; set; }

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
    public virtual int? CompanyId { get; set; }

    public virtual int? OrderId { get; set; }

    public virtual int? LineNumber { get; set; }

    public virtual int? AllocationId { get; set; }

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
    public virtual int? ProductId { get; set; }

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
    public virtual int? DepartmentId { get; set; }

    public virtual int? ParentDepartmentId { get; set; }

    public virtual string Name { get; set; } = null!;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public virtual int? LinkId { get; set; }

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
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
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
    <property name="Description" column="Description" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" />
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

FILE: FindCaseOverExistsInAProjection.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCaseOverExistsInAProjectionQuery
{
    private const string Sql = "SELECT ol.LineNumber AS LineNumber, CASE WHEN EXISTS (SELECT a.AllocationId FROM {{schema}}.ShopOrderLineAllocations AS a WHERE a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber) THEN 1 ELSE 0 END AS IsAllocated FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 1";

    public static IQuery FindCaseOverExistsInAProjection(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("LineNumber", NHibernateUtil.Int32)
            .AddScalar("IsAllocated", NHibernateUtil.Int32);
    }
}
```

FILE: FindCaseOverExistsInAProjection.sql | SqlQuery
```sql
SELECT ol.LineNumber AS LineNumber, CASE WHEN EXISTS (SELECT a.AllocationId FROM {{schema}}.ShopOrderLineAllocations AS a WHERE a.CompanyId = ol.CompanyId AND a.OrderId = ol.OrderId AND a.LineNumber = ol.LineNumber) THEN 1 ELSE 0 END AS IsAllocated FROM {{schema}}.ShopOrderLines AS ol WHERE ol.Quantity > 1
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The one query is written as native T-SQL (session.CreateSQLQuery) rather than HQL, because the form 'case when exists (subquery)' in a select clause is not certain to be accepted by NHibernate's HQL grammar; the SQL is the direct equivalent of the JPQL and returns the same rows.",
    "The SQL text is held as a constant in the C# query file and also given as the SqlQuery file; both contain the same statement with {{schema}} placeholders.",
    "The query class is named FindCaseOverExistsInAProjectionQuery because C# does not allow a member to have the name of its enclosing type; the public static method is named FindCaseOverExistsInAProjection as required.",
    "Projection scalars are declared with AddScalar as Int32, so each row is an object[] of (LineNumber, IsAllocated) in that order.",
    "The JPA IdClass nested classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are not translated as separate types. The composite keys are mapped with composite-id mapped=\"true\", so the entity itself carries the key properties; its Equals/GetHashCode overrides reproduce the equality of the former IdClass.",
    "Entity classes use properties (public virtual, auto-implemented) in place of the private fields; Java Integer maps to int? for keys and nullable columns and to int for NOT NULL non-key columns; boolean maps to bool; BigDecimal maps to decimal; LocalDateTime maps to DateTime.",
    "Reference-type properties that are NOT NULL in the database are initialised with null! so that the nullable-reference-types build does not fail while NHibernate sets them.",
    "CustomerId of ShopCustomers uses the identity generator, as in the source; all other identifiers are assigned, since the source has no generation strategy for them.",
    "All mappings are in one document, Shop.hbm.xml, with class names written as Shop.<ClassName> and no assembly attribute on the root element, so the caller's assembly is used.",
    "Column types and lengths are not declared; NHibernate infers them from the property types (decimal with NHibernate's default precision, DateTime as datetime). These only matter for writes or schema generation, and this translation performs only reads.",
    "The Java source declares no associations between the entities, so none are mapped.",
    "The table and column names are taken exactly from the annotations, and every table reference carries the {{schema}} placeholder, including inside the SQL text."
  ]
}
```