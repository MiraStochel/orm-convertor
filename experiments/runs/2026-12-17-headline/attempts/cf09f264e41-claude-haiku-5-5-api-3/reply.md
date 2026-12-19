FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
}

public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" type="int">
      <column name="CustomerId" not-null="true" />
      <generator class="identity" />
    </id>
    <property name="Name" type="string" not-null="true">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" not-null="true" />
      </key-property>
    </composite-id>
    <property name="CustomerId" type="int" not-null="true">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" sql-type="DATETIME2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" type="bool" not-null="true">
      <column name="IsCancelled" sql-type="BIT" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" not-null="true" />
      </key-property>
      <key-property name="LineNumber" type="int">
        <column name="LineNumber" not-null="true" />
      </key-property>
    </composite-id>
    <property name="ProductId" type="int" not-null="true">
      <column name="ProductId" not-null="true" />
    </property>
    <property name="Description" type="string" not-null="true">
      <column name="Description" length="200" not-null="true" />
    </property>
    <property name="Quantity" type="int" not-null="true">
      <column name="Quantity" not-null="true" />
    </property>
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" not-null="true" />
      </key-property>
      <key-property name="LineNumber" type="int">
        <column name="LineNumber" not-null="true" />
      </key-property>
      <key-property name="AllocationId" type="int">
        <column name="AllocationId" not-null="true" />
      </key-property>
    </composite-id>
    <property name="AllocatedQuantity" type="int" not-null="true">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="int">
      <column name="ProductId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="string" not-null="true">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku" type="string" not-null="true">
      <column name="Sku" sql-type="VARCHAR(32)" not-null="true" />
    </property>
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" type="bool" not-null="true">
      <column name="IsDiscontinued" sql-type="BIT" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="int">
      <column name="DepartmentId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="int">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name" type="string" not-null="true">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="int">
      <column name="LinkId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="int" not-null="true">
      <column name="FromProductId" not-null="true" />
    </property>
    <property name="ToProductId" type="int" not-null="true">
      <column name="ToProductId" not-null="true" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindSetOperationChain.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSetOperationChainQueries
{
    public static IQuery FindSetOperationChain(ISession session)
    {
        return session.CreateSQLQuery("""
            (SELECT [ol].[Description] AS [Text]
             FROM [{{schema}}].[ShopOrderLines] AS [ol]
             WHERE [ol].[Quantity] > 5)
            UNION
            (SELECT [p].[ProductName] AS [Text]
             FROM [{{schema}}].[ShopProducts] AS [p]
             WHERE [p].[UnitPrice] > 100)
            EXCEPT
            (SELECT [p2].[ProductName] AS [Text]
             FROM [{{schema}}].[ShopProducts] AS [p2]
             WHERE [p2].[UnitPrice] < 20)
            """)
            .AddScalar("Text", NHibernateUtil.String);
    }
}
```

FILE: FindSetOperationChain.sql | SqlQuery
```sql
(SELECT [ol].[Description] AS [Text]
 FROM [{{schema}}].[ShopOrderLines] AS [ol]
 WHERE [ol].[Quantity] > 5)
UNION
(SELECT [p].[ProductName] AS [Text]
 FROM [{{schema}}].[ShopProducts] AS [p]
 WHERE [p].[UnitPrice] > 100)
EXCEPT
(SELECT [p2].[ProductName] AS [Text]
 FROM [{{schema}}].[ShopProducts] AS [p2]
 WHERE [p2].[UnitPrice] < 20)
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NHibernate 5.7 HQL and the LINQ provider do not express UNION/EXCEPT over two projections, so FindSetOperationChain is written as native SQL (CreateSQLQuery) with the same SQL Server set semantics as EF Core's Union/Except (both distinct); the branches are parenthesized so that the evaluation order is (A UNION B) EXCEPT C, as in the source.",
    "The native SQL is written in the query method as a raw string literal and also given as the separate FindSetOperationChain.sql file; both carry the same text with {{schema}} in the table references.",
    "The single scalar column Text is typed with AddScalar(\"Text\", NHibernateUtil.String). With one scalar column, NHibernate is assumed to return each row as the scalar value rather than as an object array; the caller should read Text from each row accordingly.",
    "All seven entities are mapped in one hbm.xml document with fully qualified class names (Shop.X) and no assembly attribute on the root, as the rules require.",
    "ShopCustomer uses the identity generator on CustomerId; ShopProduct, ShopDepartment and ShopProductLink use the assigned generator, since the input gives no generation for them.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation use composite identifiers with mapped=\"true\", so the entity class itself carries the key properties; identity is taken from the property values and no Equals/GetHashCode overrides are added.",
    "The input has no navigation properties, so foreign keys are not mapped as associations; ParentDepartmentId and the other foreign-key columns are mapped as plain scalar properties.",
    "Non-nullable string properties are initialized with null! to satisfy nullable reference types; nullable columns (Customer.Notes, OrderLineAllocation.Notes) are string?, and ParentDepartmentId is int?.",
    "Column types follow the database: Sku is mapped with sql-type VARCHAR(32), PlacedAt with DATETIME2(3), IsCancelled and IsDiscontinued with BIT, and the decimal columns with precision 18 and scale 4.",
    "The query class is named FindSetOperationChainQueries in namespace Shop; the method FindSetOperationChain(ISession session) takes no other parameters, since the source query has none.",
    "The input Shop.cs had no namespace other than Shop, so the namespace Shop is kept for the entities and the query file."
  ]
}
```