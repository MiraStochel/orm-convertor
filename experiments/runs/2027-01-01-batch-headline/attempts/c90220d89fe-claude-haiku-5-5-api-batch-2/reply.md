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
        obj is ShopOrder other && other.CompanyId == CompanyId && other.OrderId == OrderId;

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
        && other.CompanyId == CompanyId
        && other.OrderId == OrderId
        && other.LineNumber == LineNumber;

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
        && other.CompanyId == CompanyId
        && other.OrderId == OrderId
        && other.LineNumber == LineNumber
        && other.AllocationId == AllocationId;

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="Notes" column="Notes" type="String" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Description" column="Description" type="String" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" not-null="true" />
    <property name="Notes" column="Notes" type="String" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" type="String" not-null="true" />
    <property name="Sku" column="Sku" type="String" not-null="true" />
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" />
    <property name="Name" column="Name" type="String" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" type="Int32" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="Int32" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class FindResultQuery
{
    public const string Sql = """
        SELECT Description AS [Text] FROM {{schema}}.ShopOrderLines WHERE Quantity > 5
        UNION
        SELECT ProductName AS [Text] FROM {{schema}}.ShopProducts WHERE UnitPrice > 100
        EXCEPT
        SELECT ProductName AS [Text] FROM {{schema}}.ShopProducts WHERE UnitPrice < 20
        """;

    public static IQuery FindResult(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("Text", NHibernateUtil.String)
            .SetResultTransformer(Transformers.PassThrough);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT Description AS [Text] FROM {{schema}}.ShopOrderLines WHERE Quantity > 5
UNION
SELECT ProductName AS [Text] FROM {{schema}}.ShopProducts WHERE UnitPrice > 100
EXCEPT
SELECT ProductName AS [Text] FROM {{schema}}.ShopProducts WHERE UnitPrice < 20
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; the exact version is not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindResult uses EF Core Union and Except, which translate to SQL UNION and EXCEPT (distinct set operations). HQL and the NHibernate LINQ provider have no set operators over different tables, so the query is written as native SQL with CreateSQLQuery.",
    "The set operations are evaluated left to right, (A UNION B) EXCEPT C, which is the same as T-SQL precedence for UNION and EXCEPT.",
    "Column names equal the property names (for example Description, ProductName, Quantity, UnitPrice), and the tables are ShopOrderLines and ShopProducts in {{schema}}.",
    "The result column is aliased as [Text] and read with AddScalar(\"Text\", NHibernateUtil.String). Transformers.PassThrough makes each row an object[] with one element, as the FindResult contract describes.",
    "The method and class names: the class is FindResultQuery, because a class cannot share the name of its method; the method is FindResult(ISession session).",
    "Identity generation is assumed for the single-column integer keys of ShopCustomers, ShopProducts, ShopDepartments and ShopProductLinks. Nothing is inserted by the translation, so this does not affect the query results.",
    "decimal properties are mapped as Decimal with precision 18 and scale 2, the EF Core default for SQL Server. The actual column definitions are not known.",
    "The composite keys use mapped composite identifiers (composite-id mapped=\"true\" with no class attribute). The entity classes with composite keys override Equals and GetHashCode over their key properties.",
    "Nullable CLR types are used for nullable columns: string? Notes, string? Notes on ShopOrderLineAllocation, and int? ParentDepartmentId. Non-nullable string properties use = null! to satisfy nullable reference type checks.",
    "The mapping file has no assembly attribute on the root element, as the form requires. Class names are fully qualified with the namespace Shop.",
    "Entity classes have no C# attributes. The mapping is entirely in Shop.hbm.xml.",
    "The SQL text is embedded in FindResultQuery.cs as a constant and also given in FindResult.sql. Both have the same content.",
    "Native SQL statements are not affected by the NHibernate HQL keyword quoting settings, because hbm2ddl.keywords = none and no identifiers are quoted in the SQL. The [Text] alias is bracketed for safety."
  ]
}
```