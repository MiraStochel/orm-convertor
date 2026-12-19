FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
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
    public virtual string Description { get; set; }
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
    public virtual string ProductName { get; set; }
    public virtual string Sku { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string Name { get; set; }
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
      <generator class="assigned" />
    </id>
    <property name="Name" type="string" />
    <property name="Notes" type="string" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" type="int" />
    <property name="PlacedAt" type="DateTime" />
    <property name="IsCancelled" type="bool" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
      <key-property name="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" type="int" />
    <property name="Description" type="string" />
    <property name="Quantity" type="int" />
    <property name="UnitPrice" type="decimal" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
      <key-property name="LineNumber" type="int" />
      <key-property name="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" type="int" />
    <property name="Notes" type="string" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="string" />
    <property name="Sku" type="string" />
    <property name="UnitPrice" type="decimal" />
    <property name="IsDiscontinued" type="bool" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="int" />
    <property name="Name" type="string" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="int" />
    <property name="ToProductId" type="int" />
  </class>

</hibernate-mapping>
```

FILE: FindAggregationGroupingAndHaving.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindAggregationGroupingAndHavingQueries
{
    public static IQuery FindAggregationGroupingAndHaving(ISession session)
    {
        const string hql = "select ol.ProductId, cast(sum(ol.Quantity) as int), count(*) from Shop.ShopOrderLine ol group by ol.ProductId having sum(ol.Quantity) > 10";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindAggregationGroupingAndHaving.hql | HqlQuery
```hql
select ol.ProductId, cast(sum(ol.Quantity) as int), count(*) from Shop.ShopOrderLine ol group by ol.ProductId having sum(ol.Quantity) > 10
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input gives no table names except ShopOrderLines (from the SQL). The other tables are assumed to be the plural of their class names: ShopCustomers, ShopOrders, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks, all in {{schema}}.",
    "Primary keys are inferred: ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber) and ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId) are composite keys; the other classes use their single *Id property. Single keys use the 'assigned' generator because the input performs no inserts.",
    "Composite keys use composite-id with mapped=\"true\", so the entity itself is the identifier. No Equals/GetHashCode overrides were added, since the query only reads a projection.",
    "No many-to-one associations were mapped; CustomerId, ParentDepartmentId and the other foreign-key-like columns are plain properties, as in the input.",
    "The query is written in HQL, not LINQ. The HQL text is written inline in the C# file as a constant and again, identically, in the .hql file.",
    "The HQL select clause omits the SQL aliases (ProductId, Total, Lines), because the caller reads rows by position. The projection order is ProductId, Total, Lines.",
    "SQL SUM over an int column returns int, while NHibernate's sum returns Int64. The HQL therefore casts the sum to int so that Total has the same CLR type as the source. COUNT(*) returns Int32 in NHibernate, matching SQL.",
    "The query groups over all companies, as the source SQL does, with no CompanyId filter.",
    "Entity names in HQL are the full class names (Shop.ShopOrderLine), so the query does not depend on auto-import.",
    "The entity file keeps 'using System;' for DateTime. The query file has only 'using NHibernate;', since System and the other implicit usings are supplied by the caller.",
    "Non-nullable reference properties without initializers are kept as in the input; this may produce nullable-warning CS8618 but no error.",
    "The mapping document has no assembly attribute on the root element, as required, and no session factory or configuration is included."
  ]
}
```