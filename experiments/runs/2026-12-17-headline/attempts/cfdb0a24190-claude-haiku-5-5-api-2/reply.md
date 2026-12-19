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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" type="string" not-null="true">
      <column name="Name" length="100" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="string" not-null="true">
      <column name="ProductName" length="100" />
    </property>
    <property name="Sku" type="AnsiString" not-null="true">
      <column name="Sku" length="32" />
    </property>
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
    <property name="IsDiscontinued" type="bool" not-null="true">
      <column name="IsDiscontinued" />
    </property>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" type="int" not-null="true">
      <column name="CustomerId" />
    </property>
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" sql-type="datetime2(3)" />
    </property>
    <property name="IsCancelled" type="bool" not-null="true">
      <column name="IsCancelled" />
    </property>
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" type="int" not-null="true">
      <column name="ProductId" />
    </property>
    <property name="Description" type="string" not-null="true">
      <column name="Description" length="200" />
    </property>
    <property name="Quantity" type="int" not-null="true">
      <column name="Quantity" />
    </property>
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" type="int" not-null="true">
      <column name="AllocatedQuantity" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="int">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name" type="string" not-null="true">
      <column name="Name" length="100" />
    </property>
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="int" not-null="true">
      <column name="FromProductId" />
    </property>
    <property name="ToProductId" type="int" not-null="true">
      <column name="ToProductId" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindAggregationGroupingAndHavingQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindAggregationGroupingAndHavingQuery
{
    public static IQuery FindAggregationGroupingAndHaving(ISession session)
    {
        const string hql = """
            select ol.ProductId, sum(ol.Quantity), count(*)
            from ShopOrderLine ol
            group by ol.ProductId
            having sum(ol.Quantity) > 10
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindAggregationGroupingAndHaving.hql | HqlQuery
```hql
select ol.ProductId, sum(ol.Quantity), count(*)
from ShopOrderLine ol
group by ol.ProductId
having sum(ol.Quantity) > 10
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not verified)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are all in one file Shop.cs, in namespace Shop, with 'using System;' for DateTime. Mapped properties are public virtual; non-nullable string properties carry '= null!' initializers to satisfy nullable reference types. No attributes are used.",
    "All mappings are in one file Shop.hbm.xml with hibernate-mapping namespace='Shop' and no assembly attribute. Every class and every table reference carries schema='{{schema}}'.",
    "ShopCustomers.CustomerId is an IDENTITY column and uses generator 'identity'. The other single-column keys (ProductId, DepartmentId, LinkId) have no identity in the DDL and use generator 'assigned'.",
    "The four composite keys (ShopOrders, ShopOrderLines, ShopOrderLineAllocations) use composite-id mapped='true', so the entity itself is the identifier. Equals/GetHashCode were not overridden; this is adequate for the query translation but a caller that relies on identity-map or set semantics on these entities should add value-based equality.",
    "Foreign key columns (CustomerId, ParentDepartmentId, FromProductId, ToProductId, CompanyId/OrderId pairs) are mapped as plain scalar properties, not as many-to-one or one-to-many associations, so no column is mapped twice and the rows read are the rows of the same tables.",
    "Sku (VARCHAR(32)) is mapped with type AnsiString so that writes keep the non-Unicode column type; ProductName, Name, Description and Notes are mapped as string (NVARCHAR) with the declared lengths.",
    "PlacedAt (DATETIME2(3)) is mapped as DateTime with sql-type datetime2(3); UnitPrice (DECIMAL(18,4)) as decimal with precision 18 and scale 4; IsDiscontinued and IsCancelled as bool.",
    "ParentDepartmentId is mapped as int with a nullable CLR property type int?, so NULL values are read as null.",
    "The query FindAggregationGroupingAndHaving is written in HQL, with the projection ProductId, sum(Quantity), count(*) grouped by ProductId and filtered by HAVING sum(Quantity) > 10. The HQL uses the auto-imported entity name ShopOrderLine.",
    "The HQL aggregates return NHibernate's usual CLR types: sum of int yields a 64-bit integer and count(*) yields a 64-bit integer, whereas the T-SQL SUM and COUNT return int. The numeric values are identical; the CLR type differs.",
    "The rows are returned as object arrays in the order ProductId, Total, Lines, as required. Row order is not significant.",
    "The schema placeholder {{schema}} appears only in the mapping file, since the HQL names entities, not tables. No SqlQuery file was needed because no native SQL is used.",
    "The query class is named FindAggregationGroupingAndHavingQuery because a static class cannot share its name with the method it contains.",
    "The HQL text is repeated in the C# method as a raw string literal, identical in content to the .hql file apart from indentation.",
    "No session factory, configuration, connection string or schema creation is included, as required."
  ]
}
```