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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="false">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" type="Int32">
      <column name="CustomerId" not-null="true" />
      <generator class="identity" />
    </id>
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes" type="String">
      <column name="Notes" length="400" not-null="false" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="Int32">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="Int32">
        <column name="OrderId" not-null="true" />
      </key-property>
    </composite-id>
    <property name="CustomerId" type="Int32">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt" type="DateTime">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" type="Boolean">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="Int32">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="Int32">
        <column name="OrderId" not-null="true" />
      </key-property>
      <key-property name="LineNumber" type="Int32">
        <column name="LineNumber" not-null="true" />
      </key-property>
    </composite-id>
    <property name="ProductId" type="Int32">
      <column name="ProductId" not-null="true" />
    </property>
    <property name="Description" type="String">
      <column name="Description" length="200" not-null="true" />
    </property>
    <property name="Quantity" type="Int32">
      <column name="Quantity" not-null="true" />
    </property>
    <property name="UnitPrice" type="Decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="Int32">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="Int32">
        <column name="OrderId" not-null="true" />
      </key-property>
      <key-property name="LineNumber" type="Int32">
        <column name="LineNumber" not-null="true" />
      </key-property>
      <key-property name="AllocationId" type="Int32">
        <column name="AllocationId" not-null="true" />
      </key-property>
    </composite-id>
    <property name="AllocatedQuantity" type="Int32">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes" type="String">
      <column name="Notes" length="400" not-null="false" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="Int32">
      <column name="ProductId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="String">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku" type="String">
      <column name="Sku" sql-type="varchar(32)" not-null="true" />
    </property>
    <property name="UnitPrice" type="Decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" type="Boolean">
      <column name="IsDiscontinued" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="Int32">
      <column name="DepartmentId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="Int32">
      <column name="ParentDepartmentId" not-null="false" />
    </property>
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="Int32">
      <column name="LinkId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="Int32">
      <column name="FromProductId" not-null="true" />
    </property>
    <property name="ToProductId" type="Int32">
      <column name="ToProductId" not-null="true" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindCorrelatedExistsWithAJoin.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCorrelatedExistsWithAJoinQuery
{
    public static IQuery FindCorrelatedExistsWithAJoin(ISession session)
    {
        const string hql = """
            select ol
            from ShopOrderLine ol
            where exists (
                select a.AllocationId
                from ShopOrderLineAllocation a, ShopOrder o
                where a.CompanyId = o.CompanyId
                  and a.OrderId = o.OrderId
                  and a.CompanyId = ol.CompanyId
                  and a.OrderId = ol.OrderId
                  and a.LineNumber = ol.LineNumber
                  and o.CustomerId > 1
            )
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindCorrelatedExistsWithAJoin.hql | HqlQuery
```
select ol
from ShopOrderLine ol
where exists (
    select a.AllocationId
    from ShopOrderLineAllocation a, ShopOrder o
    where a.CompanyId = o.CompanyId
      and a.OrderId = o.OrderId
      and a.CompanyId = ol.CompanyId
      and a.OrderId = ol.OrderId
      and a.LineNumber = ol.LineNumber
      and o.CustomerId > 1
)
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entities map only the scalar columns of the input; the input has no navigation properties, so no many-to-one or collection mappings are written.",
    "Composite keys are mapped as embedded composite-id elements without a class attribute, so the entity class is its own identifier. Entities are not given Equals/GetHashCode overrides.",
    "ShopCustomers uses identity generation (CustomerId is IDENTITY). ShopProducts, ShopDepartments and ShopProductLinks use the assigned generator, since their keys are plain INT NOT NULL columns.",
    "Class names in the mapping are the fully qualified names Shop.<Class>; the root element carries no assembly attribute, as instructed. Schema is set with the schema attribute on each class element.",
    "Column types are given explicitly where they matter: DATETIME2(3) for PlacedAt, VARCHAR(32) for Sku, and DECIMAL(18,4) for the price columns. String lengths follow the table definitions.",
    "The query is written as HQL, so no LINQ file or SQL file is produced. The HQL uses the short entity names ShopOrderLine, ShopOrderLineAllocation and ShopOrder, which rely on NHibernate's default auto-import.",
    "The HQL uses a theta-style join in the EXISTS subquery (from ShopOrderLineAllocation a, ShopOrder o with equality conditions). This matches the source's Join on (CompanyId, OrderId) and the correlated predicates on the outer line.",
    "The C# class is named FindCorrelatedExistsWithAJoinQuery, because a method cannot share the name of its enclosing class. The method is FindCorrelatedExistsWithAJoin, as the query name requires.",
    "The HQL text is held in a local raw string literal in the C# method, and the same text is written to the .hql file.",
    "The source's Join followed by Any and the HQL EXISTS return the same rows. The foreign keys guarantee that each allocation and each line has its order, so no row is lost to the inner join.",
    "The entity file declares non-nullable string properties with = null!, to avoid nullable warnings. The translation has not been compiled or run against the database."
  ]
}
```