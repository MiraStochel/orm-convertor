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
        obj is ShopOrder other && CompanyId == other.CompanyId && OrderId == other.OrderId;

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="native" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" sql-type="DATETIME2(3)" />
    </property>
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="4" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="int" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindSetOperationChainQuery.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class FindSetOperationChainQuery
{
    public static IQuery FindSetOperationChain(ISession session)
    {
        const string sql = @"(SELECT [ol].[Description] AS [Text]
   FROM [{{schema}}].[ShopOrderLines] AS [ol]
  WHERE [ol].[Quantity] > 5
 UNION
 SELECT [p].[ProductName] AS [Text]
   FROM [{{schema}}].[ShopProducts] AS [p]
  WHERE [p].[UnitPrice] > 100)
EXCEPT
SELECT [p2].[ProductName] AS [Text]
  FROM [{{schema}}].[ShopProducts] AS [p2]
 WHERE [p2].[UnitPrice] < 20";

        return session.CreateSQLQuery(sql)
            .AddScalar("Text", NHibernateUtil.String)
            .SetResultTransformer(Transformers.PassThrough);
    }
}
```

FILE: FindSetOperationChain.sql | SqlQuery
```sql
(SELECT [ol].[Description] AS [Text]
   FROM [{{schema}}].[ShopOrderLines] AS [ol]
  WHERE [ol].[Quantity] > 5
 UNION
 SELECT [p].[ProductName] AS [Text]
   FROM [{{schema}}].[ShopProducts] AS [p]
  WHERE [p].[UnitPrice] > 100)
EXCEPT
SELECT [p2].[ProductName] AS [Text]
  FROM [{{schema}}].[ShopProducts] AS [p2]
 WHERE [p2].[UnitPrice] < 20
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "HQL has no UNION or EXCEPT, so the set chain FindSetOperationChain is written as native T-SQL run through session.CreateSQLQuery; this is why there is a SqlQuery file and no HQL or LINQ file.",
    "The chain (A UNION B) EXCEPT C is kept with explicit parentheses around the UNION; both operators remove duplicates, so the result is the distinct set of Text values, as in the EF query.",
    "The single scalar column is declared with AddScalar and the result transformer Transformers.PassThrough is set, so each row comes back as an object[] (one element), matching the spec's array-per-row wording; without the transformer NHibernate would return a bare scalar for one column.",
    "The SQL text is written both as a verbatim string constant inside the query method and in FindSetOperationChain.sql; both are identical.",
    "The query class is named FindSetOperationChainQuery, because a class and a method with the same name would not compile (CS0542).",
    "The source has no navigation properties, so no associations are mapped; foreign-key columns stay as plain scalar properties, which also avoids duplicate column mappings.",
    "Tables with a composite primary key are mapped with composite-id mapped=\"true\"; their entity classes override Equals and GetHashCode over the key properties, which NHibernate requires for such identities.",
    "ShopCustomers.CustomerId is an identity column and uses the native generator; all other primary keys are not identity columns and use the assigned generator.",
    "ShopProducts.Sku (VARCHAR(32)) is mapped as AnsiString so that it stays non-Unicode; the other string columns are NVARCHAR and are mapped as string with their lengths.",
    "ShopOrders.PlacedAt (DATETIME2(3)) is mapped as DateTime with sql-type DATETIME2(3) on its column.",
    "Non-nullable string properties are initialised with = null! to avoid nullable-reference warnings; nullable columns map to nullable string or int properties.",
    "The mapping document has no assembly attribute; it declares namespace=\"Shop\" so that the class names in the mapping resolve to the entity classes.",
    "The {{schema}} placeholder is written literally in every table reference (mapping schema attributes and the SQL text), as the task requires.",
    "All seven input tables are mapped, including ShopProductLinks and ShopDepartments, which the query does not use."
  ]
}
```