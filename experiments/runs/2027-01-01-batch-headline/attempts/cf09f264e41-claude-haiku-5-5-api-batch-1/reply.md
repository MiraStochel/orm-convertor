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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" type="Int32">
      <column name="CustomerId" not-null="true" />
      <generator class="identity" />
    </id>
    <property name="Name" type="String" not-null="true">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes" type="String">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="Int32">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="Int32">
        <column name="OrderId" not-null="true" />
      </key-property>
    </composite-id>
    <property name="CustomerId" type="Int32" not-null="true">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" not-null="true" />
    </property>
    <property name="IsCancelled" type="Boolean" not-null="true">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="Int32">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="Int32">
        <column name="OrderId" not-null="true" />
      </key-property>
      <key-property name="LineNumber" type="Int32">
        <column name="LineNumber" not-null="true" />
      </key-property>
    </composite-id>
    <property name="ProductId" type="Int32" not-null="true">
      <column name="ProductId" not-null="true" />
    </property>
    <property name="Description" type="String" not-null="true">
      <column name="Description" length="200" not-null="true" />
    </property>
    <property name="Quantity" type="Int32" not-null="true">
      <column name="Quantity" not-null="true" />
    </property>
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="Int32">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="Int32">
        <column name="OrderId" not-null="true" />
      </key-property>
      <key-property name="LineNumber" type="Int32">
        <column name="LineNumber" not-null="true" />
      </key-property>
      <key-property name="AllocationId" type="Int32">
        <column name="AllocationId" not-null="true" />
      </key-property>
    </composite-id>
    <property name="AllocatedQuantity" type="Int32" not-null="true">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes" type="String">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="Int32">
      <column name="ProductId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="String" not-null="true">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku" type="AnsiString" not-null="true">
      <column name="Sku" length="32" not-null="true" />
    </property>
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" type="Boolean" not-null="true">
      <column name="IsDiscontinued" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="Int32">
      <column name="DepartmentId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="Int32">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name" type="String" not-null="true">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="Int32">
      <column name="LinkId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="Int32" not-null="true">
      <column name="FromProductId" not-null="true" />
    </property>
    <property name="ToProductId" type="Int32" not-null="true">
      <column name="ToProductId" not-null="true" />
    </property>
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
        return session.CreateSQLQuery(sql).AddScalar("Text", NHibernateUtil.String);
    }
}
```

FILE: FindResult.sql | SqlQuery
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
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF Core Union/Except chain is (A UNION B) EXCEPT C, with both operators removing duplicates; the T-SQL set operators UNION and EXCEPT are evaluated left to right with equal precedence, so the same chain is written without parentheses.",
    "The set operations are written as native SQL (CreateSQLQuery), because HQL has no UNION/EXCEPT and the NHibernate LINQ provider is not relied on for set operations.",
    "The SQL result has one column, Text, read with AddScalar; with a single scalar column NHibernate returns the bare string per row rather than a one-element array, so the caller must read the value accordingly.",
    "The SQL text is identical in the .sql file and in the inline constant of the C# file; both carry the {{schema}} placeholder in every table reference.",
    "The static class is named FindResultQuery because a C# member cannot carry the same name as its enclosing type; the method is named FindResult as in the source.",
    "The entity classes have no navigation properties in the input, so no many-to-one, one-to-many or FK associations are mapped; foreign-key columns are mapped as plain properties.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation use a composite-id without a class attribute and with key-property children; the entity class itself acts as the identifier component, and no Equals/GetHashCode overrides are added.",
    "ShopCustomer.CustomerId uses the identity generator, matching IDENTITY(1,1); all other keys use the assigned generator, since the input declares no generation for them.",
    "Nullable reference types are represented by string?, and non-nullable string properties are initialised with null! to avoid compiler warnings; nullable int is mapped with type Int32 and a nullable CLR type.",
    "The decimal columns DECIMAL(18,4) are mapped with type Decimal and precision 18, scale 4 on the column element; the VARCHAR(32) Sku column is mapped with type AnsiString.",
    "The entity file carries using System; because no implicit using for the entity shape is named in the rules, and DateTime requires it.",
    "The mapping document is a single file Shop.hbm.xml with no assembly attribute on the root, and class names are written fully qualified as Shop.ShopX.",
    "Column names equal property names as in the input, so no column renaming is needed; no reserved-word quoting is applied, since hbm2ddl.keywords is none and the names used are not reserved T-SQL keywords.",
    "The entity, mapping and query files contain no connection, session factory or configuration code, as required."
  ]
}
```