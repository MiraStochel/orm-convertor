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
      <generator class="identity" />
    </id>
    <property name="Name" type="string" length="100" not-null="true" />
    <property name="Notes" type="string" length="400" not-null="false" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" type="bool" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
      <key-property name="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" type="int" not-null="true" />
    <property name="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" sql-type="decimal(18,4)" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" />
      <key-property name="OrderId" type="int" />
      <key-property name="LineNumber" type="int" />
      <key-property name="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" type="string" length="400" not-null="false" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" sql-type="decimal(18,4)" not-null="true" />
    </property>
    <property name="IsDiscontinued" type="bool" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="int" not-null="false" />
    <property name="Name" type="string" length="100" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" type="int" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    private const string Hql = """
        select o.CompanyId, o.OrderId,
               (select cast(count(ol.LineNumber) as int)
                from ShopOrderLine ol
                where ol.CompanyId = o.CompanyId
                  and ol.OrderId = o.OrderId
                  and ol.ProductId in (:ids))
        from ShopOrder o
        where exists (select ol2.LineNumber
                      from ShopOrderLine ol2
                      where ol2.CompanyId = o.CompanyId
                        and ol2.OrderId = o.OrderId
                        and ol2.ProductId in (:ids))
        """;

    public static IQuery FindResult(ISession session, IList<int> ids)
    {
        return session.CreateQuery(Hql)
            .SetParameterList("ids", ids);
    }
}
```

FILE: FindResult.hql | HqlQuery
```
select o.CompanyId, o.OrderId,
       (select cast(count(ol.LineNumber) as int)
        from ShopOrderLine ol
        where ol.CompanyId = o.CompanyId
          and ol.OrderId = o.OrderId
          and ol.ProductId in (:ids))
from ShopOrder o
where exists (select ol2.LineNumber
              from ShopOrderLine ol2
              where ol2.CompanyId = o.CompanyId
                and ol2.OrderId = o.OrderId
                and ol2.ProductId in (:ids))
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The CTE in FindResult.sql is rewritten as HQL without a from-clause subquery: the join to the grouped counts becomes a correlated scalar count subquery in the select clause, and the inner join's existence requirement becomes an exists subquery in the where clause. Grouping by (CompanyId, OrderId) is equivalent because the correlation uses both keys.",
    "The count is cast to int so that Lines comes back as a 32-bit integer, matching SQL Server COUNT(*) which returns int. This assumes HQL accepts scalar subqueries in the select clause and the 'as int' cast under NHibernate 5.7.0.",
    "The ids parameter is a list of integers passed with SetParameterList as IList<int>. Behaviour of an empty list in NHibernate 5.7.0 (expansion to an invalid IN list versus no rows) was not verified; the original Dapper code yields no rows for an empty list.",
    "The HQL text is embedded as a constant in FindResult.cs and also written to FindResult.hql with the same content.",
    "The static class is named FindResultQuery because a member cannot carry the name of its enclosing type; the method is named FindResult as the query requires.",
    "The query is written in HQL, not in the LINQ provider and not as native SQL, so no SqlQuery file is produced.",
    "The mapping has no assembly attribute on hibernate-mapping; class names are given with their namespace (Shop.ShopCustomer and so on), and the caller's build resolves the assembly.",
    "Associations (foreign keys) are mapped as plain scalar properties holding the key columns, not as many-to-one or one-to-many relations, so that the entity properties keep the names and types of the input and no association mapping is invented.",
    "Each entity with a composite primary key uses composite-id with mapped=\"true\", so the entity class itself carries the key properties.",
    "Identity columns (ShopCustomers.CustomerId) use the identity generator; the other primary keys are assigned by the application, as no generator is named in the input.",
    "Sku (VARCHAR(32)) is mapped as AnsiString with length 32; DATETIME2(3) and DECIMAL(18,4) columns carry explicit sql-type or precision/scale so that their declared types match the tables.",
    "Nullable columns (Notes, ParentDepartmentId, Notes of allocations) are mapped with not-null=false and nullable C# types.",
    "The entity classes have no explicit constructors; NHibernate uses the implicit public parameterless constructor.",
    "Row order is not relied on; the query has no ORDER BY, as in the source."
  ]
}
```