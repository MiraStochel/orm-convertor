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

    public override int GetHashCode() =>
        HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" sql-type="datetime2(3)" />
    </property>
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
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
                from ShopOrderLineAllocation a, ShopOrder o
                where o.CompanyId = a.CompanyId
                  and o.OrderId = a.OrderId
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
```text
from ShopOrderLine ol
where exists (
    from ShopOrderLineAllocation a, ShopOrder o
    where o.CompanyId = a.CompanyId
      and o.OrderId = a.OrderId
      and a.CompanyId = ol.CompanyId
      and a.OrderId = ol.OrderId
      and a.LineNumber = ol.LineNumber
      and o.CustomerId > 1
)
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are written in one file, Shop.cs, with the namespace Shop; no using directives are needed there.",
    "All mappings are in one file, Shop.hbm.xml. Class names are written as full names (Shop.ShopCustomer and so on), and the root element has no assembly attribute.",
    "ShopCustomers.CustomerId is an IDENTITY column and uses the identity generator. The other primary keys are not IDENTITY in the database and use the assigned generator.",
    "The composite keys of ShopOrders, ShopOrderLines and ShopOrderLineAllocations are mapped as mapped identifiers on the entity itself. Those classes override Equals and GetHashCode over their key properties, as NHibernate requires for this form.",
    "The input has no navigation properties and no foreign-key associations, so the foreign keys are mapped only as plain columns.",
    "Sku is mapped as AnsiString to match VARCHAR(32). PlacedAt is mapped as DateTime with sql-type datetime2(3), and UnitPrice as decimal with precision 18 and scale 4.",
    "Nullable columns map to nullable C# types (string?, int?). Non-nullable reference properties use = null! to avoid nullable warnings.",
    "The EF query is rewritten as an HQL query with a correlated exists subquery over ShopOrderLineAllocation and ShopOrder. The inner join on (CompanyId, OrderId) and the correlation to the outer order line are kept as explicit conditions. Because ShopOrders has the key (CompanyId, OrderId), the result equals the EF result.",
    "The query class is named FindCorrelatedExistsWithAJoinQuery, because a class cannot share the name of its method. The method FindCorrelatedExistsWithAJoin(ISession session) takes no other argument.",
    "The HQL text is embedded as a raw string literal in the C# method, and the same text is given in FindCorrelatedExistsWithAJoin.hql.",
    "The result is compared as a set of rows, so the order of the rows does not matter."
  ]
}
```