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
    public virtual string Description { get; set; }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true" default-lazy="true">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" length="100" not-null="true" />
    <property name="Notes" length="400" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" column="IsCancelled" type="bool" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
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
    <property name="Notes" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" length="100" not-null="true" />
    <property name="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="bool" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" length="100" not-null="true" />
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

FILE: FindScalarSubqueryAgainstABoundValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindScalarSubqueryAgainstABoundValueQuery
{
    private const string Hql = """
        select o
        from ShopOrder o
        where (select count(ol.LineNumber)
               from ShopOrderLine ol
               where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId) >= :minLines
        """;

    public static IQuery FindScalarSubqueryAgainstABoundValue(ISession session, int minLines)
    {
        return session.CreateQuery(Hql).SetParameter("minLines", minLines);
    }
}
```

FILE: FindScalarSubqueryAgainstABoundValue.hql | HqlQuery
```hql
select o
from ShopOrder o
where (select count(ol.LineNumber)
       from ShopOrderLine ol
       where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId) >= :minLines
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes are all in one file Shop.cs in namespace Shop; the mapping is one file Shop.hbm.xml with a class element per entity, each carrying schema=\"{{schema}}\" and no assembly attribute.",
    "ShopCustomer uses an identity generator on CustomerId; ShopProduct, ShopDepartment and ShopProductLink use the assigned generator, since the tables define no identity.",
    "The three composite-key entities (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use composite-id mapped=\"true\", so the entity is its own identifier. Each overrides Equals and GetHashCode over its key properties, as this mapping style requires.",
    "Foreign-key columns (CustomerId, ProductId, FromProductId, ToProductId, ParentDepartmentId) stay plain properties, not many-to-one associations, so the entity properties match the input exactly and no association cycles arise.",
    "Column types are declared where the default NHibernate type would differ from the database: AnsiString length 32 for Sku, datetime2(3) for PlacedAt, decimal(18,4) for UnitPrice. Other columns use inferred types with length where it matters.",
    "All entity properties are public virtual with no attributes, as the brief requires. Non-nullable string properties keep their input declaration, so the compiler may emit nullable-reference warnings but no errors.",
    "The input query is a SQL statement but is translated to HQL, so no SqlQuery file is produced. The HQL counts ShopOrderLine.LineNumber, which is NOT NULL, so the count equals COUNT(*) of the correlated rows.",
    "The query method is FindScalarSubqueryAgainstABoundValue(ISession session, int minLines) and returns IQuery with the parameter set. It is a plain HQL query, so the caller lists the ShopOrder entities from the IQuery and reads their properties.",
    "The static class is named FindScalarSubqueryAgainstABoundValueQuery, because a C# member cannot share its enclosing class's name. The HQL text is embedded as a constant in the .cs file and also written in the .hql file; the two are identical.",
    "HQL refers to entities by their simple names (ShopOrder, ShopOrderLine), which works because auto-import is true. The class names in the mapping carry no assembly name; the caller's build supplies it.",
    "The mapping's default-lazy setting is left at true. The brief specifies no fetching behaviour, so no fetch or cascade settings are added."
  ]
}
```