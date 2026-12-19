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
    <id name="CustomerId" column="CustomerId">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" />
    <property name="PlacedAt" column="PlacedAt" />
    <property name="IsCancelled" column="IsCancelled" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" />
    <property name="Description" column="Description" />
    <property name="Quantity" column="Quantity" />
    <property name="UnitPrice" column="UnitPrice" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice" column="UnitPrice" />
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" />
    <property name="ToProductId" column="ToProductId" />
  </class>
</hibernate-mapping>
```

FILE: FindListAggregation.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindListAggregationQuery
{
    public static IQuery FindListAggregation(ISession session)
    {
        const string sql = """
            SELECT ol.ProductId, STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber) AS Descriptions
            FROM {{schema}}.ShopOrderLines AS ol
            WHERE ol.Quantity > 1
            GROUP BY ol.ProductId
            """;
        return session.CreateSQLQuery(sql);
    }
}
```

FILE: FindListAggregation.sql | SqlQuery
```sql
SELECT ol.ProductId, STRING_AGG(ol.Description, '; ') WITHIN GROUP (ORDER BY ol.LineNumber) AS Descriptions
FROM {{schema}}.ShopOrderLines AS ol
WHERE ol.Quantity > 1
GROUP BY ol.ProductId;
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Column names equal the property names; table names and the schema placeholder come from the Table attributes.",
    "The input has no navigation properties or foreign keys, so no associations are mapped.",
    "Single-key entities use the assigned generator and the composite-key entities use a non-mapped composite-id with the entity's own properties as identifier; the mapping is for reading only, so no DB-generated values are relied on.",
    "No Equals/GetHashCode overrides were added to the composite-key entities, since the rule forbids extra members beyond the mapped properties.",
    "Decimal and DateTime use NHibernate's default type mappings; reading the rows returns the same values, although write precision (decimal(19,5) default) is not declared.",
    "HQL has no ordered string aggregation, so FindListAggregation is written as native T-SQL with STRING_AGG ... WITHIN GROUP (ORDER BY LineNumber), which needs SQL Server 2017 or later and database compatibility level 140 or higher.",
    "The SQL query returns object[] rows in the order ProductId, Descriptions, which the caller reads by position.",
    "Within one product, descriptions with equal LineNumber from different orders have no defined order, in both the source and the translation.",
    "NULL descriptions are skipped by STRING_AGG; the source's string.Join translation is assumed to behave the same.",
    "The query class is named FindListAggregationQuery because a member may not share the name of its enclosing type (CS0542); the method keeps the query name FindListAggregation.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; this does not change mapping.",
    "The mapping root has no assembly attribute, as required; all classes are mapped in one Shop.hbm.xml file.",
    "No not-null constraints are declared in the mapping, since only reads are performed."
  ]
}
```