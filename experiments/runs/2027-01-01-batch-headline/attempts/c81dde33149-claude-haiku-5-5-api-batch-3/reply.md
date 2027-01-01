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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="true">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" not-null="false" />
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
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" not-null="false" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" not-null="false" />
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

public static class FindResultQueries
{
    public static IQuery FindResult(ISession session)
    {
        const string sql = """
            SELECT ol.[Description] AS [Text]
            FROM [{{schema}}].[ShopOrderLines] AS ol
            WHERE ol.[Quantity] > 5
            UNION
            SELECT p.[ProductName]
            FROM [{{schema}}].[ShopProducts] AS p
            WHERE p.[UnitPrice] > 100
            """;

        return session.CreateSQLQuery(sql)
            .AddScalar("Text", NHibernateUtil.String)
            .SetResultTransformer(Transformers.ToList);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT ol.[Description] AS [Text]
FROM [{{schema}}].[ShopOrderLines] AS ol
WHERE ol.[Quantity] > 5
UNION
SELECT p.[ProductName]
FROM [{{schema}}].[ShopProducts] AS p
WHERE p.[UnitPrice] > 100
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult is a UNION of two projections; HQL has no UNION, so it is written as native SQL via CreateSQLQuery, keeping UNION (distinct) semantics as EF Core's Union does.",
    "The method is named FindResult, so the enclosing static class is FindResultQueries to avoid a member name clash with the type name.",
    "The single projected column is read with AddScalar and Transformers.ToList, so each row comes back as a list holding the field Text (one element), in the order of the projection.",
    "The SQL text is embedded both as a string literal in FindResult.cs and as FindResult.sql; both use the {{schema}} placeholder.",
    "Entities are all in one file Shop.cs; the input has no navigation properties, so foreign-key columns are mapped as plain scalar properties with no many-to-one or collection mappings.",
    "Composite keys use composite-id mapped=\"true\" with the entity classes themselves as identifiers; no Equals/GetHashCode overrides are added.",
    "ShopCustomer uses identity generation; the other entities use assigned generation, since their key columns have no IDENTITY.",
    "DATETIME2(3) PlacedAt is mapped with NHibernate type DateTime (datetime); reads are unaffected, but writes through this mapping would have datetime precision. FindResult does not use this column.",
    "DECIMAL(18,4) columns are mapped as Decimal with precision 18 and scale 4; the VARCHAR(32) Sku column is mapped as AnsiString to match the non-Unicode type.",
    "Nullable columns (Notes, ParentDepartmentId) map to nullable C# types and not-null=\"false\".",
    "Non-nullable reference properties are initialized with null! to avoid compiler warnings without changing mapping.",
    "The mapping file is one document Shop.hbm.xml with namespace=\"Shop\" and no assembly attribute, as required.",
    "The caller's EF-style Query method is not translated as a method; only FindResult is required by the answer contract."
  ]
}
```