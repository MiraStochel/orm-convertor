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

    public override bool Equals(object? obj) =>
        obj is ShopOrder other && CompanyId == other.CompanyId && OrderId == other.OrderId;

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
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber;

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
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber
        && AllocationId == other.AllocationId;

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
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" type="string" not-null="true" />
    <property name="Sku" column="Sku" type="string" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="int" not-null="true" />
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
```hql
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
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The {{schema}} placeholder is written verbatim as the schema of every table, in the hbm.xml schema attributes.",
    "All six entity classes of Shop.cs are translated and mapped in the single document Shop.hbm.xml; no assembly attribute is written on the root element.",
    "Single-column [Key] int properties (CustomerId, ProductId, DepartmentId, LinkId) use the identity generator, the EF default for such keys; the actual database generation is not verified.",
    "Composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are mapped as mapped composite-id (mapped=\"true\"), so the entity classes override Equals and GetHashCode on their key properties to keep identity consistent.",
    "Column names equal property names, as in the EF source, and table names are taken from the [Table] annotations.",
    "Non-nullable reference-type properties are mapped with not-null=\"true\"; nullable ones (Notes, ParentDepartmentId) are not.",
    "The decimal UnitPrice columns are assumed to be decimal(18,2), the EF default, and are mapped with precision 18 and scale 2; the mapping does not alter reads.",
    "DateTime is mapped with NHibernate's DateTime type without an explicit sql-type, assuming the column is datetime2 as EF's default; reading returns the stored value.",
    "bool properties are mapped with NHibernate's boolean type onto SQL Server bit columns.",
    "The source query uses EF's Join followed by Any; it is translated as a correlated EXISTS over ShopOrderLineAllocation and ShopOrder with the same join and filter conditions, which returns the same ShopOrderLine rows.",
    "The query is written in HQL rather than the LINQ provider, and the method FindCorrelatedExistsWithAJoin takes only ISession, as the caller requires; it returns IQuery, and the caller materialises the entities.",
    "The HQL text is embedded as a raw string literal in the C# query file and also given as the separate FindCorrelatedExistsWithAJoin.hql file; both carry identical text.",
    "The query class is named FindCorrelatedExistsWithAJoinQuery, since the class name is free and the method name must be FindCorrelatedExistsWithAJoin.",
    "Entity names in HQL use the short class names, relying on NHibernate's default auto-import=true.",
    "Entity classes are public, non-sealed, have a default constructor and virtual mapped properties, so NHibernate can create proxies if it needs them; lazy loading is the default and no relationships are mapped.",
    "No tables are created, altered or dropped, and no session factory, configuration or connection string is provided."
  ]
}
```