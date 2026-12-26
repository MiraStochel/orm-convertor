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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        var other = obj as ShopOrder;
        if (other is null)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        var other = obj as ShopOrderLine;
        if (other is null)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}

public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        var other = obj as ShopOrderLineAllocation;
        if (other is null)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Description" column="Description" type="String" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" not-null="false" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="Int32" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="Int32" not-null="true" />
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
        const string sql =
            "SELECT ol.[Description] AS [Text] " +
            "FROM [{{schema}}].[ShopOrderLines] AS ol " +
            "WHERE ol.[Quantity] > 5 " +
            "UNION " +
            "SELECT p.[ProductName] AS [Text] " +
            "FROM [{{schema}}].[ShopProducts] AS p " +
            "WHERE p.[UnitPrice] > 100.0";

        return session.CreateSQLQuery(sql)
            .AddScalar("Text", NHibernateUtil.String);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT ol.[Description] AS [Text]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[Quantity] > 5
UNION
SELECT p.[ProductName] AS [Text]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > 100.0
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a context block with the user's e-mail address; it was ignored and not used.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name reported here."
  ],
  "assumptions": [
    "HQL in NHibernate 5.7.0 has no UNION and the NHibernate LINQ provider does not translate Queryable.Union, so FindResult is written as native SQL through session.CreateSQLQuery; ISQLQuery is an IQuery, so the method keeps the signature 'public static IQuery FindResult(ISession session)'. The SQL text is given as FindResult.sql (role SqlQuery) and there is no HQL file.",
    "The SQL mirrors what EF Core generates for the source: a set UNION (duplicates removed, not UNION ALL) of ShopOrderLines.Description where Quantity > 5 and ShopProducts.ProductName where UnitPrice > 100, with the single column aliased Text.",
    "Duplicate removal by UNION happens in the database under the collation SQL_Latin1_General_CP1_CI_AS, exactly as in the EF Core query. Which spelling survives among values that differ only in case is decided by the server in both versions.",
    "The result has one scalar column registered with AddScalar(\"Text\", NHibernateUtil.String). With a single selected field NHibernate returns each row as that value itself rather than as a one-element object[], as it also does for an HQL query with one select item.",
    "The static class is named FindResultQuery because a C# member may not have the name of its enclosing type; the method keeps the name FindResult.",
    "In the SQL text the schema is written as [{{schema}}], bracket-quoted as in the DDL of the task; in the mapping document it is written as schema=\"{{schema}}\" unquoted. The replaced schema name is assumed to be a regular identifier that needs no quoting.",
    "The tokens {{schema}} are replaced before compilation, so the curly braces never reach NHibernate's native-SQL parser.",
    "No column name in the tables is a T-SQL reserved word, so no identifier is quoted in the mapping document.",
    "ShopCustomers.CustomerId is mapped with generator 'identity' because the column is IDENTITY; all other single keys use 'assigned' because their columns are not IDENTITY in the given DDL, even though EF Core's convention would treat an int key as generated on add. The translation only reads data.",
    "Composite keys are mapped with <composite-id> and key-property elements directly on the entity; these entities override Equals and GetHashCode over their key properties, which NHibernate expects for composite identifiers.",
    "No associations are mapped, because the input entities have only scalar foreign-key properties and no navigation properties.",
    "Non-nullable string properties are initialised with null! to compile cleanly with nullable reference types enabled; Sku is mapped as AnsiString because the column is VARCHAR.",
    "All entity classes are kept in one file Shop.cs and all mappings in one document Shop.hbm.xml, which has no assembly attribute on the root element."
  ]
}
```