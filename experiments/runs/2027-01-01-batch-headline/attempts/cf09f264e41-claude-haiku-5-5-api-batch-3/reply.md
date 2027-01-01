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

    public override bool Equals(object? obj) =>
        obj is ShopOrder other && CompanyId == other.CompanyId && OrderId == other.OrderId;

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
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber;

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
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber
        && AllocationId == other.AllocationId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="true">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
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
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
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
    <property name="Sku" column="Sku" type="string" length="32" not-null="true" />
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

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session)
    {
        const string sql = """
            SELECT [u].[Text] AS [Text]
            FROM (
                SELECT [ol].[Description] AS [Text]
                FROM [{{schema}}].[ShopOrderLines] AS [ol]
                WHERE [ol].[Quantity] > 5
                UNION
                SELECT [p].[ProductName] AS [Text]
                FROM [{{schema}}].[ShopProducts] AS [p]
                WHERE [p].[UnitPrice] > 100
            ) AS [u]
            EXCEPT
            SELECT [q].[ProductName] AS [Text]
            FROM [{{schema}}].[ShopProducts] AS [q]
            WHERE [q].[UnitPrice] < 20
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("Text", NHibernateUtil.String)
            .SetResultTransformer(Transformers.PassThrough);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT [u].[Text] AS [Text]
FROM (
    SELECT [ol].[Description] AS [Text]
    FROM [{{schema}}].[ShopOrderLines] AS [ol]
    WHERE [ol].[Quantity] > 5
    UNION
    SELECT [p].[ProductName] AS [Text]
    FROM [{{schema}}].[ShopProducts] AS [p]
    WHERE [p].[UnitPrice] > 100
) AS [u]
EXCEPT
SELECT [q].[ProductName] AS [Text]
FROM [{{schema}}].[ShopProducts] AS [q]
WHERE [q].[UnitPrice] < 20
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input has no navigation properties and no foreign-key associations; the translation maps only the scalar properties of each class, as the input declares them.",
    "FindResult is written as native SQL (CreateSQLQuery), because HQL has no UNION/EXCEPT and the NHibernate LINQ provider does not translate Union/Except. The SQL computes (ShopOrderLines.Description where Quantity > 5) UNION (ShopProducts.ProductName where UnitPrice > 100), then EXCEPT (ShopProducts.ProductName where UnitPrice < 20), with distinct set semantics as in EF Core.",
    "The SQL text is given inline in FindResult.cs and, identically, in FindResult.sql.",
    "The single projected field Text is returned per row as object[] through Transformers.PassThrough, because NHibernate otherwise unwraps a single scalar column. The caller reads each row as an array of one element.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation have composite keys, mapped with composite-id mapped=\"true\", so the entity's own key properties form the identifier. Equals and GetHashCode are overridden on these three classes over their key properties so that NHibernate's identifier comparison works.",
    "ShopCustomer.CustomerId uses the identity generator (IDENTITY column). ShopProduct, ShopDepartment and ShopProductLink use the assigned generator, since their keys are not identity columns.",
    "DATETIME2(3) PlacedAt is mapped with NHibernate type DateTime, which is read as the same value; the mapping is used only for reading in this translation. Kind is Unspecified, as with EF Core.",
    "Non-nullable string properties are declared with the null-forgiving initializer '= null!' to satisfy nullable reference types; nullable ones (Notes) are declared string?. Nullable ParentDepartmentId is mapped as an int property with no not-null attribute, which NHibernate reads as null-capable through the int? property.",
    "The mapping root carries namespace=\"Shop\" so class names resolve to the entity classes, and no assembly attribute, as the task requires.",
    "Sku (VARCHAR(32)) is mapped as NHibernate type string; no parameter is bound to it, so the mapped type does not affect any result row.",
    "The SQL text uses the {{schema}} placeholder in every table reference, as the task requires, and the derived-table alias and column name Text are chosen to match the projected field name.",
    "The query method is named FindResult, in static class FindResultQuery; the class name is the translator's choice."
  ]
}
```