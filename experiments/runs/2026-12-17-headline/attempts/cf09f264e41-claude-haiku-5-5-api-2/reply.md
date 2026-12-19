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
using System;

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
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
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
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

FILE: FindSetOperationChainQueries.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSetOperationChainQueries
{
    private const string Sql = """
        SELECT [ol].[Description] AS [Text]
        FROM [{{schema}}].[ShopOrderLines] AS [ol]
        WHERE [ol].[Quantity] > 5
        UNION
        SELECT [p].[ProductName] AS [Text]
        FROM [{{schema}}].[ShopProducts] AS [p]
        WHERE [p].[UnitPrice] > 100
        EXCEPT
        SELECT [q].[ProductName] AS [Text]
        FROM [{{schema}}].[ShopProducts] AS [q]
        WHERE [q].[UnitPrice] < 20
        """;

    public static IQuery FindSetOperationChain(ISession session)
    {
        return session.CreateSQLQuery(Sql).AddScalar("Text", NHibernateUtil.String);
    }
}
```

FILE: FindSetOperationChain.sql | SqlQuery
```sql
SELECT [ol].[Description] AS [Text]
FROM [{{schema}}].[ShopOrderLines] AS [ol]
WHERE [ol].[Quantity] > 5
UNION
SELECT [p].[ProductName] AS [Text]
FROM [{{schema}}].[ShopProducts] AS [p]
WHERE [p].[UnitPrice] > 100
EXCEPT
SELECT [q].[ProductName] AS [Text]
FROM [{{schema}}].[ShopProducts] AS [q]
WHERE [q].[UnitPrice] < 20
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindSetOperationChain chains Union and Except over projections; NHibernate HQL and its LINQ provider do not express these set operations, so the query is a native T-SQL statement run through CreateSQLQuery. Its UNION and EXCEPT are left-associative in T-SQL, so the statement evaluates as (A UNION B) EXCEPT C, the same grouping as the chain. Both operators remove duplicates, as the LINQ Union and Except do.",
    "The native query is returned as IQuery from the method and it has one scalar column, so each row comes back as a string from AddScalar, not as an object array as the HQL projection convention describes. The caller compares the Text values.",
    "The SQL text is embedded as a constant in the C# file; the identical text is supplied as FindSetOperationChain.sql.",
    "The query class is named FindSetOperationChainQueries because a class cannot share the name of its member method.",
    "The input entities have no navigation properties, so foreign keys (CustomerId, CompanyId/OrderId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are mapped as plain scalar properties, as the input declares them.",
    "Tables with a composite primary key (ShopOrders, ShopOrderLines, ShopOrderLineAllocations) are mapped with composite-id without mapped=\"true\", so the entity class itself acts as the identifier and its Equals/GetHashCode are not overridden. Reads are unaffected; identity-map comparison relies on NHibernate's component comparison.",
    "ShopCustomers uses the identity generator because its CustomerId is an IDENTITY column; the other tables have no identity and use the assigned generator.",
    "Column types: Sku VARCHAR(32) maps to AnsiString; PlacedAt DATETIME2(3) maps to DateTime; BIT columns map to boolean; DECIMAL(18,4) maps to decimal with precision 18 and scale 4.",
    "Non-nullable reference-type string properties are initialised with null! to satisfy nullable reference types without changing the mapping; nullable columns (Notes, ParentDepartmentId) map to string? and int?.",
    "The hbm.xml root has no assembly attribute, as the rules require; the namespace attribute is Shop so that class names resolve within the entity namespace.",
    "The schema placeholder {{schema}} is written in every table reference, in the schema attribute of each class and in the SQL text."
  ]
}
```