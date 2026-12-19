FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual string? Notes { get; set; }
}

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj) =>
        obj is ShopOrder other && other.CompanyId == CompanyId && other.OrderId == OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
}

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
        && other.CompanyId == CompanyId
        && other.OrderId == OrderId
        && other.LineNumber == LineNumber;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}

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
        && other.CompanyId == CompanyId
        && other.OrderId == OrderId
        && other.LineNumber == LineNumber
        && other.AllocationId == AllocationId;

    public override int GetHashCode() =>
        HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
}

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; } = null!;
    public virtual string Sku { get; set; } = null!;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string Name { get; set; } = null!;
}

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
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="bool" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" type="string" not-null="true" />
    <property name="Sku" column="Sku" type="string" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="bool" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="int" not-null="true" />
  </class>
</hibernate-mapping>
```

FILE: FindSetOperation.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSetOperationQueries
{
    private const string Sql = """
        SELECT ol.[Description] AS [Text]
        FROM {{schema}}.[ShopOrderLines] AS ol
        WHERE ol.[Quantity] > 5
        UNION
        SELECT p.[ProductName] AS [Text]
        FROM {{schema}}.[ShopProducts] AS p
        WHERE p.[UnitPrice] > 100
        """;

    public static IQuery FindSetOperation(ISession session)
    {
        return session.CreateSQLQuery(Sql).AddScalar("Text", NHibernateUtil.String);
    }
}
```

FILE: FindSetOperation.sql | SqlQuery
```sql
SELECT ol.[Description] AS [Text]
FROM {{schema}}.[ShopOrderLines] AS ol
WHERE ol.[Quantity] > 5
UNION
SELECT p.[ProductName] AS [Text]
FROM {{schema}}.[ShopProducts] AS p
WHERE p.[UnitPrice] > 100
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF Core Union becomes a T-SQL UNION (distinct), written as native SQL, because HQL has no set operation between two queries and the NHibernate LINQ provider does not translate Union into a single statement.",
    "The native SQL query returns one scalar column 'Text' per row, declared with AddScalar and NHibernateUtil.String. I assume NHibernate returns a plain value per row for a single scalar column rather than a one-element array; if the caller expects arrays, the row shape must be adapted on the caller side.",
    "The C# class holding the method is named FindSetOperationQueries, because C# does not allow a member with the same name as its enclosing type.",
    "The SQL text is embedded as a raw string constant in the C# file and duplicated in FindSetOperation.sql; both carry the {{schema}} placeholder unchanged.",
    "Single integer keys (CustomerId, ProductId, DepartmentId, LinkId) use the identity generator, the EF Core default for integer keys on SQL Server.",
    "Composite keys are mapped with composite-id mapped=\"true\" on the entity itself. The entities with composite keys override Equals and GetHashCode over their key properties, as NHibernate needs for an entity used as its own identifier.",
    "Entity classes have no navigation properties, since the input has none; ParentDepartmentId stays a plain scalar property and is not mapped as a many-to-one association.",
    "Non-nullable string properties are declared with the null-forgiving initializer '= null!' to avoid nullable warnings; nullable CLR types map to nullable columns (no not-null attribute).",
    "Decimal properties use NHibernate's default decimal mapping without an explicit sql-type; I assume the SQL Server columns are decimal(18,2) as EF Core would create them, and reading values does not depend on it.",
    "The mapping is one document, Shop.hbm.xml, with no assembly attribute on the root element, as the caller's build supplies the assembly name.",
    "The query has no parameters, so the method takes only the session, as specified.",
    "Table and column names are used exactly as in the input, with the schema given by the {{schema}} placeholder on every table."
  ]
}
```