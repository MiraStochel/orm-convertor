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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" not-null="true">
      <column name="PlacedAt" sql-type="datetime2(3)" />
    </property>
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" type="AnsiString" not-null="true">
      <column name="Sku" length="32" />
    </property>
    <property name="UnitPrice" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" not-null="true" />
    <property name="ToProductId" column="ToProductId" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindCollectionParameterOverAnIntermediateResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCollectionParameterOverAnIntermediateResultQueries
{
    public static IQuery FindCollectionParameterOverAnIntermediateResult(ISession session, IList<int> ids)
    {
        const string hql = """
            select o.CompanyId, o.OrderId, count(ol.LineNumber)
            from ShopOrder o, ShopOrderLine ol
            where ol.CompanyId = o.CompanyId
              and ol.OrderId = o.OrderId
              and ol.ProductId in (:ids)
            group by o.CompanyId, o.OrderId
            """;

        return session.CreateQuery(hql).SetParameterList("ids", ids);
    }
}
```

FILE: FindCollectionParameterOverAnIntermediateResult.hql | HqlQuery
```hql
select o.CompanyId, o.OrderId, count(ol.LineNumber)
from ShopOrder o, ShopOrderLine ol
where ol.CompanyId = o.CompanyId
  and ol.OrderId = o.OrderId
  and ol.ProductId in (:ids)
group by o.CompanyId, o.OrderId
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query was written in SQL with a CTE and a derived table; HQL does not allow subqueries in the FROM clause, so it was rewritten as a grouped join of ShopOrder and ShopOrderLine on the composite key, with the filter ProductId in :ids applied before grouping. Because ShopOrderLines has a composite foreign key to ShopOrders, the join matches the original result set row for row.",
    "The count is returned by HQL count() as a 64-bit integer (Int64), while the Dapper source returns Lines as a 32-bit integer. Values are equal; the CLR type differs. No cast was added because the HQL cast type-name resolution was not verified.",
    "The ids parameter is typed IList<int> and bound with SetParameterList, which expands the IN list.",
    "The query method is named FindCollectionParameterOverAnIntermediateResult and lives in a static class named FindCollectionParameterOverAnIntermediateResultQueries, because a member cannot carry the name of its enclosing class.",
    "The HQL text appears both as a raw string literal in the C# file and as the separate .hql file, with identical content.",
    "Tables with composite primary keys (ShopOrders, ShopOrderLines, ShopOrderLineAllocations) are mapped with composite-id mapped=\"true\", so the entity class itself acts as the identifier and its key properties are the key columns. No Equals or GetHashCode overrides were added, to keep the entity classes as specified.",
    "Foreign-key columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId) are mapped as plain properties rather than many-to-one associations, to avoid mapping one column twice and to keep the entity shapes of the input.",
    "The identity column ShopCustomers.CustomerId uses the identity generator; ShopProducts, ShopDepartments and ShopProductLinks use the assigned generator because their keys are not identity columns.",
    "Column types are set explicitly where the default mapping would differ from SQL Server: Sku as AnsiString with length 32 (VARCHAR), PlacedAt as datetime2(3), and the DECIMAL(18,4) columns with precision 18 and scale 4.",
    "The root element has no assembly attribute, and the mapping file uses namespace=\"Shop\" so that class names are short; the caller's build supplies the assembly.",
    "The schema placeholder {{schema}} is written as the schema attribute of each class element.",
    "The entity file keeps the input's non-nullable reference properties without initializers, so the compiler may emit nullable-warning CS8618; this was accepted rather than altering the property shapes.",
    "The translation was not executed or checked against a database; the correctness claims rest on reading the HQL and the mapping."
  ]
}
```