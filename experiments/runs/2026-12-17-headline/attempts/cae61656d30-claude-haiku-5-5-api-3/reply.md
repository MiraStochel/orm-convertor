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

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" not-null="true" />
    <property name="ToProductId" column="ToProductId" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindSetOperationChain.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSetOperationChainQuery
{
    private const string Sql = """
        (
            SELECT ol.[Description] AS [Text]
            FROM {{schema}}.[ShopOrderLines] AS ol
            WHERE ol.[Quantity] > 5
            UNION
            SELECT p.[ProductName] AS [Text]
            FROM {{schema}}.[ShopProducts] AS p
            WHERE p.[UnitPrice] > 100
        )
        EXCEPT
        SELECT p.[ProductName] AS [Text]
        FROM {{schema}}.[ShopProducts] AS p
        WHERE p.[UnitPrice] < 20
        """;

    public static IQuery FindSetOperationChain(ISession session)
    {
        return session.CreateSQLQuery(Sql);
    }
}
```

FILE: FindSetOperationChain.sql | SqlQuery
```sql
(
    SELECT ol.[Description] AS [Text]
    FROM {{schema}}.[ShopOrderLines] AS ol
    WHERE ol.[Quantity] > 5
    UNION
    SELECT p.[ProductName] AS [Text]
    FROM {{schema}}.[ShopProducts] AS p
    WHERE p.[UnitPrice] > 100
)
EXCEPT
SELECT p.[ProductName] AS [Text]
FROM {{schema}}.[ShopProducts] AS p
WHERE p.[UnitPrice] < 20
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact name and version not determinable from within this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL set operations are evaluated left to right, as (A UNION B) EXCEPT C; the translation makes this explicit with parentheses, because in T-SQL EXCEPT binds tighter than UNION and the unparenthesised form would mean A UNION (B EXCEPT C).",
    "NHibernate HQL does not support UNION or EXCEPT, so FindSetOperationChain is written as native SQL via session.CreateSQLQuery, with the SQL duplicated as a const in the C# file and as the FindSetOperationChain.sql file.",
    "The native SQL query has no AddScalar call; each row is returned as an object[] whose single element is Text, with the type given by the database (nvarchar, read as string).",
    "The C# query class is named FindSetOperationChainQuery because a class cannot share its name with a method it contains; the method is FindSetOperationChain.",
    "Column names are the Java column names, written as bracketed T-SQL identifiers; the schema is the {{schema}} placeholder on every table reference and table annotation.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are mapped with a mapped=\"true\" composite-id on the entity itself; the nested IdClass classes are dropped, and their equality logic is carried by Equals and GetHashCode overrides on the entities.",
    "ShopCustomer uses the identity generator; ShopProduct, ShopDepartment and ShopProductLink have no generation strategy in the source, so they use the assigned generator.",
    "Java Integer maps to int for primary keys and non-nullable columns and to int? for nullable columns; int maps to int; boolean to bool; BigDecimal to decimal (default NHibernate precision and scale); LocalDateTime to DateTime.",
    "Nullable string columns are string?; non-nullable string properties are initialised with null! to satisfy nullable reference types.",
    "The mapping document is a single file, Shop.hbm.xml, with namespace=\"Shop\" on the root and no assembly attribute; class names are resolved through that namespace.",
    "No relationships exist in the source, so none are mapped.",
    "The generated entity code does not include the JPA @Column nullable flags beyond not-null=\"true\" on the mapping side; no DDL is produced."
  ]
}
```