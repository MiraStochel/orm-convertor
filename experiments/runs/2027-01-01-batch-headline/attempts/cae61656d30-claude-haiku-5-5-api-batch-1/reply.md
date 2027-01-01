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
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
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
        const string sql = """
            SELECT ol.Description AS Text FROM {{schema}}.ShopOrderLines ol WHERE ol.Quantity > 5
            UNION
            SELECT p.ProductName AS Text FROM {{schema}}.ShopProducts p WHERE p.UnitPrice > 100
            EXCEPT
            SELECT p.ProductName AS Text FROM {{schema}}.ShopProducts p WHERE p.UnitPrice < 20
            """;
        return session.CreateSQLQuery(sql).AddScalar("Text", NHibernateUtil.String);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT ol.Description AS Text FROM {{schema}}.ShopOrderLines ol WHERE ol.Quantity > 5
UNION
SELECT p.ProductName AS Text FROM {{schema}}.ShopProducts p WHERE p.UnitPrice > 100
EXCEPT
SELECT p.ProductName AS Text FROM {{schema}}.ShopProducts p WHERE p.UnitPrice < 20
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult is written as native T-SQL via session.CreateSQLQuery, because HQL and NHibernate LINQ have no UNION/EXCEPT set operators. The SQL keeps the source order: (first UNION second) EXCEPT third, which is the left-to-right evaluation T-SQL gives to UNION and EXCEPT of equal precedence.",
    "The source JPQL is taken to mean what it says: the set operations are applied to the rows of the three selects, with duplicates removed as UNION and EXCEPT do in SQL.",
    "The projection is a single column aliased Text; the scalar is declared with AddScalar(\"Text\", NHibernateUtil.String). The exact shape of each row returned by NHibernate for a single native scalar column is left to NHibernate; the caller reads the field Text.",
    "The SQL text is inlined in FindResult.cs and also given as FindResult.sql; the two are identical.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation have composite identifiers taken from their @IdClass fields. They are mapped with composite-id mapped=\"true\", so the entity itself is the identifier, and each overrides Equals and GetHashCode on its key properties. The nested IdClass classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are therefore not translated, since no query uses them.",
    "Integer primary keys and Integer non-null columns become int; the nullable Integer ParentDepartmentId and Notes-style nullable columns become int? and string? respectively.",
    "BigDecimal becomes decimal with NHibernate's default precision and scale, because the source gives no precision or scale. Reads are not affected by this choice.",
    "LocalDateTime becomes DateTime with NHibernate's default DateTime mapping; the SQL Server column type is not given in the source and is not needed for reads.",
    "ShopCustomer uses the identity generator, as the source's GenerationType.IDENTITY. The other single-column keys have no generation strategy in the source and are mapped as assigned. The composite keys have no generator.",
    "Entity names are the simple class names, which HQL resolves through auto-import; the query does not use HQL, so this is only a convenience.",
    "The table and schema names are written exactly as in the source, with {{schema}} in the class table attribute and in the SQL text. The root element of Shop.hbm.xml has no assembly attribute, and all classes are in one document.",
    "Non-null String properties are initialised with null! to satisfy nullable reference types; this does not change the mapping.",
    "Class names, property names and the query name FindResult are kept as in the source. The C# query class is named FindResultQuery because a class may not share its name with a member, and the method is named FindResult."
  ]
}
```