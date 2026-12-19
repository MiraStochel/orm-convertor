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

    public virtual System.DateTime PlacedAt { get; set; }

    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj) =>
        obj is ShopOrder other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId;

    public override int GetHashCode() =>
        System.HashCode.Combine(CompanyId, OrderId);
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

    public override int GetHashCode() =>
        System.HashCode.Combine(CompanyId, OrderId, LineNumber);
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
        System.HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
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
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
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
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" not-null="true" />
    <property name="Sku" column="Sku" type="string" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" not-null="true" />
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

FILE: FindSetOperationChain.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class FindSetOperationChainQueries
{
    public static IQuery FindSetOperationChain(ISession session)
    {
        const string sql = @"SELECT ol.[Description] AS [Text] FROM [{{schema}}].[ShopOrderLines] ol WHERE ol.[Quantity] > 5
UNION
SELECT p.[ProductName] AS [Text] FROM [{{schema}}].[ShopProducts] p WHERE p.[UnitPrice] > 100
EXCEPT
SELECT p.[ProductName] AS [Text] FROM [{{schema}}].[ShopProducts] p WHERE p.[UnitPrice] < 20;";

        return session.CreateSQLQuery(sql)
            .AddScalar("Text", NHibernateUtil.String)
            .SetResultTransformer(Transformers.AliasToEntityMap);
    }
}
```

FILE: FindSetOperationChain.sql | SqlQuery
```sql
SELECT ol.[Description] AS [Text] FROM [{{schema}}].[ShopOrderLines] ol WHERE ol.[Quantity] > 5
UNION
SELECT p.[ProductName] AS [Text] FROM [{{schema}}].[ShopProducts] p WHERE p.[UnitPrice] > 100
EXCEPT
SELECT p.[ProductName] AS [Text] FROM [{{schema}}].[ShopProducts] p WHERE p.[UnitPrice] < 20;
```

REPORT:

```json
{
  "model": "Claude, large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NHibernate HQL and LINQ do not support UNION/EXCEPT across queries, so FindSetOperationChain is written as native T-SQL via session.CreateSQLQuery, with the SQL also given as a SqlQuery file.",
    "JPQL set operations are left-associative: (A union B) except C. T-SQL UNION and EXCEPT have equal precedence and are evaluated left to right, so the same grouping is kept without parentheses. Both UNION and EXCEPT are distinct set operations, as in JPQL.",
    "The source JPQL alias Text is written as [Text] in T-SQL. The result is read through AddScalar('Text', NHibernateUtil.String) and Transformers.AliasToEntityMap, so each row is a dictionary keyed by 'Text' (the caller reads by field name); this is a choice, since native SQL does not return rows as positional arrays.",
    "The query method is named FindSetOperationChain in a class named FindSetOperationChainQueries, because a C# member cannot share the name of its enclosing class.",
    "The JPA @IdClass nested classes (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) are not translated as separate classes; their composite keys are mapped with composite-id mapped=\"true\" on the entity classes, which override Equals and GetHashCode over the key properties.",
    "Entity classes are non-sealed so NHibernate can create proxies; their properties are public virtual with no attributes.",
    "Java Integer columns that are NOT NULL map to int; nullable Integer maps to int? (ShopDepartment.ParentDepartmentId). Nullable String maps to string?; non-null String is declared with = null!.",
    "Java LocalDateTime maps to System.DateTime (mapping type DateTime for DATETIME2(3)); boolean maps to bool (mapping type boolean); BigDecimal maps to decimal with precision 18 and scale 4.",
    "The input declares no associations; foreign key columns (CustomerId, CompanyId/OrderId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are kept as scalar properties, as in the source.",
    "ShopCustomer.CustomerId uses the identity generator; the other single-column keys use the assigned generator, since the input declares no generation for them.",
    "String lengths are not mapped because the schema already exists and is not generated by NHibernate.",
    "The mapping file is one document named Shop.hbm.xml with full class names (Shop.ShopCustomer and so on) and no assembly attribute; the caller's build supplies the assembly name.",
    "Entity files use fully qualified System types (System.DateTime, System.HashCode) and carry no using directives, since the implicit System usings are not named for the entity shape.",
    "The {{schema}} placeholder is written verbatim in every schema attribute and in the SQL text.",
    "The SQL text is embedded in the query method as a verbatim string and is also given in the FindSetOperationChain.sql file, with the same content.",
    "The query file has no HQL file because the query is not written in HQL."
  ]
}
```