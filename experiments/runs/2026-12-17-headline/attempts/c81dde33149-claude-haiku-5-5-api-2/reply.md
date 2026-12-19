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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes">
      <column name="Notes" length="400" not-null="false" />
    </property>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt">
      <column name="PlacedAt" sql-type="DATETIME2(3)" not-null="true" />
    </property>
    <property name="IsCancelled">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId">
      <column name="ProductId" not-null="true" />
    </property>
    <property name="Description">
      <column name="Description" length="200" not-null="true" />
    </property>
    <property name="Quantity">
      <column name="Quantity" not-null="true" />
    </property>
    <property name="UnitPrice">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes">
      <column name="Notes" length="400" not-null="false" />
    </property>
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku">
      <column name="Sku" sql-type="VARCHAR(32)" not-null="true" />
    </property>
    <property name="UnitPrice">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued">
      <column name="IsDiscontinued" not-null="true" />
    </property>
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId">
      <column name="ParentDepartmentId" not-null="false" />
    </property>
    <property name="Name">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId">
      <column name="FromProductId" not-null="true" />
    </property>
    <property name="ToProductId">
      <column name="ToProductId" not-null="true" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindSetOperation.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class FindSetOperationQuery
{
    public static IQuery FindSetOperation(ISession session)
    {
        return session.CreateSQLQuery(
                "SELECT [ol].[Description] AS [Text] FROM [{{schema}}].[ShopOrderLines] AS [ol] WHERE [ol].[Quantity] > 5 " +
                "UNION " +
                "SELECT [p].[ProductName] AS [Text] FROM [{{schema}}].[ShopProducts] AS [p] WHERE [p].[UnitPrice] > 100")
            .SetResultTransformer(Transformers.AliasToEntityMap);
    }
}
```

FILE: FindSetOperation.sql | SqlQuery
```sql
SELECT [ol].[Description] AS [Text] FROM [{{schema}}].[ShopOrderLines] AS [ol] WHERE [ol].[Quantity] > 5
UNION
SELECT [p].[ProductName] AS [Text] FROM [{{schema}}].[ShopProducts] AS [p] WHERE [p].[UnitPrice] > 100
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model name and version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindSetOperation is translated as native SQL (session.CreateSQLQuery) because HQL has no UNION operator; the SQL is a UNION of the two filtered selects, which matches EF Core's distinct Union.",
    "The SQL text is written inline in FindSetOperation.cs and also given as FindSetOperation.sql; both are identical.",
    "Rows are returned with Transformers.AliasToEntityMap, so each row is a dictionary keyed by the alias 'Text' and the caller can read the field by name.",
    "The query class is named FindSetOperationQuery because a nested member may not share the name of its enclosing class; the method is named FindSetOperation after the source query.",
    "The source entities have no navigation properties, so the foreign-key columns (CustomerId, CompanyId/OrderId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are mapped as plain scalar properties and no associations are created, as in the input.",
    "Composite keys use composite-id mapped=\"true\" on the entity itself; no Equals/GetHashCode overrides are added, since the query does not load these entities.",
    "ShopCustomers.CustomerId uses the identity generator; ShopProducts, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopDepartments and ShopProductLinks use the assigned generator because their keys are not identity columns in the database.",
    "Column lengths, precision/scale and the SQL types VARCHAR(32) and DATETIME2(3) are declared on the column elements to match the database; they do not affect the rows returned.",
    "Non-nullable reference-type string properties are initialized with null! to avoid nullable warnings; nullable columns map to nullable C# types.",
    "All entity classes are placed in one file, Shop.cs, and all mappings in one file, Shop.hbm.xml; the mapping root uses namespace=\"Shop\" and no assembly attribute.",
    "The {{schema}} placeholder is used in every table annotation, mapping schema attribute and SQL text, as required."
  ]
}
```