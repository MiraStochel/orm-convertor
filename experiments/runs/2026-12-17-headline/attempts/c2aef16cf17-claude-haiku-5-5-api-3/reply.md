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
    <id name="CustomerId" type="int">
      <column name="CustomerId" not-null="true" />
      <generator class="native" />
    </id>
    <property name="Name" type="string">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" not-null="false" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" not-null="true" />
      </key-property>
    </composite-id>
    <property name="CustomerId" type="int">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt" type="DateTime">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" type="boolean">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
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
    <property name="ProductId" type="int">
      <column name="ProductId" not-null="true" />
    </property>
    <property name="Description" type="string">
      <column name="Description" length="200" not-null="true" />
    </property>
    <property name="Quantity" type="int">
      <column name="Quantity" not-null="true" />
    </property>
    <property name="UnitPrice" type="decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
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
    <property name="AllocatedQuantity" type="int">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" not-null="false" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="int">
      <column name="ProductId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="string">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku" type="AnsiString">
      <column name="Sku" length="32" not-null="true" />
    </property>
    <property name="UnitPrice" type="decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" type="boolean">
      <column name="IsDiscontinued" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="int">
      <column name="DepartmentId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId">
      <column name="ParentDepartmentId" not-null="false" />
    </property>
    <property name="Name" type="string">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="int">
      <column name="LinkId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="int">
      <column name="FromProductId" not-null="true" />
    </property>
    <property name="ToProductId" type="int">
      <column name="ToProductId" not-null="true" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindAverageInFloatingPointQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindAverageInFloatingPointQuery
{
    public static IQuery FindAverageInFloatingPoint(ISession session)
    {
        const string sql = """
            SELECT ol.ProductId AS ProductId, AVG(CAST(ol.Quantity AS FLOAT)) AS AverageQuantity
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.ProductId
            """;

        return session
            .CreateSQLQuery(sql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("AverageQuantity", NHibernateUtil.Double);
    }
}
```

FILE: FindAverageInFloatingPoint.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId, AVG(CAST(ol.Quantity AS FLOAT)) AS AverageQuantity
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId
```

REPORT:
```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not confirmed by me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input holds only entity classes and one native SQL query, with no Dapper data-access code; the translation covers those files only.",
    "FindAverageInFloatingPoint is written as native SQL (session.CreateSQLQuery) so that it reproduces the source SQL exactly; the SQL is also given as a SqlQuery file. The C# class is named FindAverageInFloatingPointQuery because a class cannot share the name of its method.",
    "AddScalar is used with NHibernateUtil.Int32 and NHibernateUtil.Double so that ProductId and AverageQuantity come back as int and double, matching the SQL types INT and FLOAT.",
    "The foreign-key columns (CustomerId, CompanyId/OrderId, ProductId, FromProductId, ToProductId, ParentDepartmentId) are mapped as plain scalar properties, as the input declares them; no many-to-one or set associations are mapped.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation use composite ids with the default non-mapped composite-id; the entity classes do not override Equals or GetHashCode.",
    "Primary keys of ShopProduct, ShopDepartment and ShopProductLink use the assigned generator; ShopCustomer.CustomerId uses the native generator (SQL Server identity).",
    "Sku (VARCHAR(32)) is mapped with type AnsiString; the NVARCHAR columns are mapped as string with their lengths; UnitPrice columns are decimal(18,4); PlacedAt is mapped as DateTime with sql-type datetime2(3); IsDiscontinued and IsCancelled are mapped as boolean (SQL Server bit).",
    "The hbm.xml root carries no assembly attribute, and class names are written as namespace-qualified names (Shop.ShopCustomer and so on), relying on the caller's build to resolve the assembly.",
    "The entity properties are declared virtual with null-forgiving initializers for non-nullable reference types, to avoid nullable warnings; the mapping uses the schema placeholder {{schema}} for every table and in the SQL text.",
    "The one-file mapping document Shop.hbm.xml is used for all entity classes; the names of the table-mapped classes follow the input unchanged."
  ]
}
```