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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" type="int">
      <column name="CustomerId" />
      <generator class="identity" />
    </id>
    <property name="Name" type="string" not-null="true">
      <column name="Name" length="100" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" />
      </key-property>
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

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" />
      </key-property>
      <key-property name="LineNumber" type="int">
        <column name="LineNumber" />
      </key-property>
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

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" />
      </key-property>
      <key-property name="LineNumber" type="int">
        <column name="LineNumber" />
      </key-property>
      <key-property name="AllocationId" type="int">
        <column name="AllocationId" />
      </key-property>
    </composite-id>
    <property name="AllocatedQuantity" type="int" not-null="true">
      <column name="AllocatedQuantity" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="int">
      <column name="ProductId" />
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

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="int">
      <column name="DepartmentId" />
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="int">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name" type="string" not-null="true">
      <column name="Name" length="100" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="int">
      <column name="LinkId" />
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

FILE: FindJoinOverTwoColumns.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindJoinOverTwoColumnsQuery
{
    public static IQuery FindJoinOverTwoColumns(ISession session)
    {
        const string hql = """
            select ol.Description as Text, o.CustomerId as CustomerId
            from ShopOrderLine ol, ShopOrder o
            where o.CompanyId = ol.CompanyId and o.OrderId = ol.OrderId and o.CustomerId > 0
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindJoinOverTwoColumns.hql | HqlQuery
```hql
select ol.Description as Text, o.CustomerId as CustomerId
from ShopOrderLine ol, ShopOrder o
where o.CompanyId = ol.CompanyId and o.OrderId = ol.OrderId and o.CustomerId > 0
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query FindJoinOverTwoColumns.sql is translated to HQL with theta-style joins (from ShopOrderLine ol, ShopOrder o where ...), which is an inner join on the two composite-key columns, with the same filter o.CustomerId > 0. The query returns scalar projections, so each row is an object[] in the order Text, CustomerId.",
    "The C# query class is named FindJoinOverTwoColumnsQuery because a C# member cannot share the name of its enclosing type; the public static method keeps the name FindJoinOverTwoColumns.",
    "The HQL text is held in the C# method as a raw string literal and is also written to FindJoinOverTwoColumns.hql with identical content.",
    "Entities are mapped with plain scalar properties for foreign-key columns (ShopOrder.CustomerId, ShopDepartment.ParentDepartmentId, ShopProductLink.FromProductId/ToProductId, ShopOrderLine.ProductId); no many-to-one associations are mapped, so the existing FK constraints are not reflected in the object model.",
    "Composite keys are mapped with composite-id mapped=\"true\" on the entity itself; therefore the three composite-keyed entity classes implement Equals and GetHashCode over their key properties, as NHibernate requires for such mappings.",
    "ShopCustomers.CustomerId and ShopOrders use identity/assigned generators as follows: ShopCustomers uses identity; ShopProducts, ShopDepartments and ShopProductLinks use assigned, since their keys are not IDENTITY in the DDL.",
    "DATETIME2(3) is mapped by a column sql-type of datetime2(3) on a DateTime property; VARCHAR(32) Sku is mapped with type AnsiString so that it is stored as varchar; DECIMAL(18,4) is mapped with precision 18 and scale 4.",
    "Nullable reference-type non-nullable string properties are initialized with null! to avoid nullable warnings; no behaviour changes result from this.",
    "The mapping root carries no assembly attribute, and class names are fully qualified with the Shop namespace; the table schema is written as {{schema}} in every table mapping.",
    "No native SQL query file (SqlQuery role) is produced because the query is written in HQL.",
    "No Dapper-specific behaviour is reproduced beyond the query result shape; the order of rows is not compared, as the caller specifies."
  ]
}
```