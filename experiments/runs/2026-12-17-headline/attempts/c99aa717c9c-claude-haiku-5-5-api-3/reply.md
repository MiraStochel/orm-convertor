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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="false">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Description" column="Description" type="String" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" type="Decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="Sku" type="String">
      <column name="Sku" sql-type="VARCHAR(32)" not-null="true" />
    </property>
    <property name="UnitPrice" type="Decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="Int32" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="Int32" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindJoinOverTwoColumns.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindJoinOverTwoColumnsQuery
{
    private const string Hql =
        "select ol.Description, o.CustomerId from ShopOrderLine ol, ShopOrder o where o.CompanyId = ol.CompanyId and o.OrderId = ol.OrderId and o.CustomerId > 0";

    public static IQuery FindJoinOverTwoColumns(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindJoinOverTwoColumns.hql | HqlQuery
```hql
select ol.Description, o.CustomerId
from ShopOrderLine ol, ShopOrder o
where o.CompanyId = ol.CompanyId
  and o.OrderId = ol.OrderId
  and o.CustomerId > 0
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query FindJoinOverTwoColumns is translated to HQL; it is not a LINQ query, so no CSharpLinqQuery file is produced.",
    "The entity classes get no navigation properties, because the input has none. ShopOrder.CustomerId and the other foreign-key columns are mapped as plain scalar properties, so no relations are mapped.",
    "The source join is an inner join with a WHERE condition. It is translated as an implicit (theta) join in HQL, 'from ShopOrderLine ol, ShopOrder o', with the two composite-key equalities and the CustomerId > 0 condition in the where clause. This avoids relying on an association or on an ad-hoc ON join.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are mapped with composite-id mapped=\"true\" onto the entity's own properties. The entities therefore override Equals and GetHashCode over their key properties. This is an addition beyond the input's plain classes.",
    "ShopCustomers uses the identity generator, because its key is IDENTITY. The other tables have no identity column and use the assigned generator.",
    "Entity names in HQL are unqualified (ShopOrderLine, ShopOrder). They rely on NHibernate's default auto-import, since the mapping has no assembly attribute and the class names are fully qualified (Shop.ShopOrder) only in the mapping.",
    "The HQL select clause has no 'as Text' and 'as CustomerId' aliases, to avoid depending on alias syntax in the select clause. The caller reads the result positionally: index 0 is Description (Text), index 1 is CustomerId, and each row is an object array.",
    "The C# query class is named FindJoinOverTwoColumnsQuery, because a member cannot carry the same name as its enclosing type. The method is named FindJoinOverTwoColumns as required.",
    "The HQL text is embedded as a string constant in the C# file and also written to FindJoinOverTwoColumns.hql. The two are identical in meaning, but the .hql file uses line breaks and the constant uses one line.",
    "Columns of type DECIMAL(18,4) are mapped with precision and scale on the column element. The VARCHAR(32) column Sku is mapped with an explicit sql-type. DATETIME2(3) is mapped as the default DateTime type, and the fractional-second precision is not enforced by the mapping.",
    "The schema is written as the schema attribute of each class element, with the placeholder {{schema}}. No mapping uses an SQL text.",
    "The mapping is one file, Shop.hbm.xml, with no assembly attribute on the root element, as the rules require.",
    "Entity properties that are not null in the database are declared non-nullable with '= null!' initialisers. Nullable columns are declared with '?'."
  ]
}
```