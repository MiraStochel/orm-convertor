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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" type="String" not-null="true">
      <column name="Name" length="100" />
    </property>
    <property name="Notes" type="String">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="Int32">
        <column name="CompanyId" />
      </key-property>
      <key-property name="OrderId" type="Int32">
        <column name="OrderId" />
      </key-property>
    </composite-id>
    <property name="CustomerId" type="Int32" not-null="true">
      <column name="CustomerId" />
    </property>
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" sql-type="datetime2(3)" />
    </property>
    <property name="IsCancelled" type="Boolean" not-null="true">
      <column name="IsCancelled" />
    </property>
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="Int32">
        <column name="CompanyId" />
      </key-property>
      <key-property name="OrderId" type="Int32">
        <column name="OrderId" />
      </key-property>
      <key-property name="LineNumber" type="Int32">
        <column name="LineNumber" />
      </key-property>
    </composite-id>
    <property name="ProductId" type="Int32" not-null="true">
      <column name="ProductId" />
    </property>
    <property name="Description" type="String" not-null="true">
      <column name="Description" length="200" />
    </property>
    <property name="Quantity" type="Int32" not-null="true">
      <column name="Quantity" />
    </property>
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="Int32">
        <column name="CompanyId" />
      </key-property>
      <key-property name="OrderId" type="Int32">
        <column name="OrderId" />
      </key-property>
      <key-property name="LineNumber" type="Int32">
        <column name="LineNumber" />
      </key-property>
      <key-property name="AllocationId" type="Int32">
        <column name="AllocationId" />
      </key-property>
    </composite-id>
    <property name="AllocatedQuantity" type="Int32" not-null="true">
      <column name="AllocatedQuantity" />
    </property>
    <property name="Notes" type="String">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="String" not-null="true">
      <column name="ProductName" length="100" />
    </property>
    <property name="Sku" type="String" not-null="true">
      <column name="Sku" sql-type="varchar(32)" />
    </property>
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
    <property name="IsDiscontinued" type="Boolean" not-null="true">
      <column name="IsDiscontinued" />
    </property>
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="Int32">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name" type="String" not-null="true">
      <column name="Name" length="100" />
    </property>
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="Int32" not-null="true">
      <column name="FromProductId" />
    </property>
    <property name="ToProductId" type="Int32" not-null="true">
      <column name="ToProductId" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindSetOperationChain.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSetOperationChainQuery
{
    public const string Sql = """
        (SELECT ol.[Description] AS [Text] FROM [{{schema}}].[ShopOrderLines] AS ol WHERE ol.[Quantity] > 5)
        UNION
        (SELECT p.[ProductName] AS [Text] FROM [{{schema}}].[ShopProducts] AS p WHERE p.[UnitPrice] > 100)
        EXCEPT
        (SELECT p.[ProductName] AS [Text] FROM [{{schema}}].[ShopProducts] AS p WHERE p.[UnitPrice] < 20)
        """;

    public static IQuery FindSetOperationChain(ISession session)
    {
        return session.CreateSQLQuery(Sql).AddScalar("Text", NHibernateUtil.String);
    }
}
```

FILE: FindSetOperationChain.sql | SqlQuery
```sql
(SELECT ol.[Description] AS [Text] FROM [{{schema}}].[ShopOrderLines] AS ol WHERE ol.[Quantity] > 5)
UNION
(SELECT p.[ProductName] AS [Text] FROM [{{schema}}].[ShopProducts] AS p WHERE p.[UnitPrice] > 100)
EXCEPT
(SELECT p.[ProductName] AS [Text] FROM [{{schema}}].[ShopProducts] AS p WHERE p.[UnitPrice] < 20)
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL query uses UNION and EXCEPT, which NHibernate HQL and the NHibernate LINQ provider do not support. It is therefore translated as native T-SQL via session.CreateSQLQuery, with the same SQL in the .sql file and as a constant in the C# file.",
    "Each branch is parenthesized so that the evaluation order is explicit: (A) UNION (B) EXCEPT (C), which is the left-to-right order of the JPQL chain. UNION and EXCEPT both remove duplicates, as in the source.",
    "The column is aliased Text and declared with AddScalar(\"Text\", NHibernateUtil.String). With a single column, a native SQL query may return plain scalar values rather than arrays; the caller should read each row as the Text value. This is the one deviation from the HQL array-shaped projection described in the brief.",
    "The C# class is named FindSetOperationChainQuery because a class and a method cannot share the name FindSetOperationChain in C#. The method keeps the required name FindSetOperationChain(ISession session).",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation use the entity itself as the identifier (composite-id mapped=\"true\"). This replaces the JPA @IdClass. The nested key classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are therefore not translated, and the entities override Equals and GetHashCode over their key properties.",
    "The foreign-key columns (ShopOrder.CustomerId, ShopOrderLine.ProductId, ShopDepartment.ParentDepartmentId, ShopProductLink.FromProductId and ToProductId, and so on) are mapped as plain scalar properties, as the input does. No many-to-one or one-to-many associations are mapped.",
    "ShopCustomer.CustomerId uses the identity generator, which is the SQL Server identity strategy. ShopProduct, ShopDepartment and ShopProductLink use the assigned generator, since their keys are not generated by the database.",
    "Java Integer and boolean fields are mapped as non-nullable int and bool where the column is NOT NULL. Nullable columns use string? and int? in C#. Non-nullable reference properties are initialized with null! to avoid nullable warnings.",
    "DECIMAL(18,4) columns are mapped with precision 18 and scale 4. DATETIME2(3) and VARCHAR(32) are given sql-type attributes to match the schema.",
    "The hbm.xml root element has namespace=\"Shop\" and no assembly attribute. All classes are in one mapping file, Shop.hbm.xml.",
    "The schema placeholder {{schema}} is used in every table reference: the schema attribute of each class mapping and the SQL text in both the .cs and .sql files.",
    "The C# files target C# 14 with nullable reference types enabled. They use only the NHibernate using directive and the implicit System types (DateTime, HashCode).",
    "The SQL Server result shape and the EXCEPT/UNION row semantics are assumed to match the EclipseLink result over the same data. Row order is not compared, as the brief states."
  ]
}
```