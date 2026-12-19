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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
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

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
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

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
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

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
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

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="Int32">
      <column name="ProductId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="String">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku" type="AnsiString">
      <column name="Sku" length="32" not-null="true" />
    </property>
    <property name="UnitPrice" type="Decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" type="Boolean">
      <column name="IsDiscontinued" not-null="true" />
    </property>
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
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

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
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

FILE: FindCoalesceInAFilter.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindCoalesceInAFilterQueries
{
    public static IQuery FindCoalesceInAFilter(ISession session)
    {
        const string hql = "from Shop.ShopCustomer c where (case when c.Notes is null then 'none' else c.Notes end) = 'none'";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindCoalesceInAFilter.hql | HqlQuery
```hql
from Shop.ShopCustomer c where (case when c.Notes is null then 'none' else c.Notes end) = 'none'
```

REPORT:
```json
{
  "model": "Claude, an Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is written in HQL, not with the LINQ provider. The C# ?? is translated to a searched CASE expression, which yields the same result as COALESCE(Notes, 'none') = 'none'.",
    "The query method returns IQuery and the HQL text is also kept in its own .hql file; the method holds the same text as a constant.",
    "The query class is named FindCoalesceInAFilterQueries because a static class cannot share its name with its method.",
    "The entity name is the full class name Shop.ShopCustomer, so the HQL uses that qualified name.",
    "All seven entities are mapped in one Shop.hbm.xml with namespace=\"Shop\" and no assembly attribute; every table carries schema {{schema}}.",
    "ShopCustomers uses the identity generator; the other single-key tables use the assigned generator, since their keys are not identity columns.",
    "The composite keys are mapped with composite-id and key-property, using the entity's own properties (no separate key class).",
    "Foreign-key columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId and the composite order keys) are mapped as plain properties, because the input classes have no navigation properties.",
    "Sku is VARCHAR(32) and is mapped with type AnsiString; the other strings are NVARCHAR and use the String type.",
    "PlacedAt is DATETIME2(3) and is mapped with type DateTime and sql-type datetime2(3); decimals are mapped as decimal(18,4).",
    "Non-nullable reference properties are initialised with null! to avoid nullable warnings; the entity classes carry no Equals or GetHashCode overrides.",
    "The entity file has a using System; directive for DateTime, since the entity shape names no implicit usings."
  ]
}
```