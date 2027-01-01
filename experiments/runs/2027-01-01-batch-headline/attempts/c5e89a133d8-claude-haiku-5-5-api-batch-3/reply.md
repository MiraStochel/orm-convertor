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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="true">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" type="int">
      <column name="CustomerId" not-null="true" />
      <generator class="identity" />
    </id>
    <property name="Name" type="string">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" not-null="true" />
      </key-property>
    </composite-id>
    <property name="CustomerId" type="int">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt" type="DateTime">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" type="boolean">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" not-null="true" />
      </key-property>
      <key-property name="LineNumber" type="int">
        <column name="LineNumber" not-null="true" />
      </key-property>
    </composite-id>
    <property name="ProductId" type="int">
      <column name="ProductId" not-null="true" />
    </property>
    <property name="Description" type="string">
      <column name="Description" length="200" not-null="true" />
    </property>
    <property name="Quantity" type="int">
      <column name="Quantity" not-null="true" />
    </property>
    <property name="UnitPrice" type="decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" not-null="true" />
      </key-property>
      <key-property name="LineNumber" type="int">
        <column name="LineNumber" not-null="true" />
      </key-property>
      <key-property name="AllocationId" type="int">
        <column name="AllocationId" not-null="true" />
      </key-property>
    </composite-id>
    <property name="AllocatedQuantity" type="int">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="int">
      <column name="ProductId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="string">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku" type="AnsiString">
      <column name="Sku" length="32" not-null="true" />
    </property>
    <property name="UnitPrice" type="decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" type="boolean">
      <column name="IsDiscontinued" not-null="true" />
    </property>
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="int">
      <column name="DepartmentId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="int">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name" type="string">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="int">
      <column name="LinkId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="int">
      <column name="FromProductId" not-null="true" />
    </property>
    <property name="ToProductId" type="int">
      <column name="ToProductId" not-null="true" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    private const string Hql = "from ShopOrder o where (select count(ol.LineNumber) from ShopOrderLine ol where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId) >= :minLines";

    public static IQuery FindResult(ISession session, int minLines)
    {
        return session.CreateQuery(Hql).SetParameter("minLines", minLines);
    }
}
```

FILE: FindResult.hql | HqlQuery
```
from ShopOrder o where (select count(ol.LineNumber) from ShopOrderLine ol where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId) >= :minLines
```

REPORT:

```json
{
  "model": "Claude (Anthropic model; exact version not stated)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "One mapping document (Shop.hbm.xml) holds all seven classes; the root element has namespace=\"Shop\" and no assembly attribute, so class names are short and auto-import resolves them in HQL.",
    "The FindResult query is written in HQL, not as native SQL, so no SqlQuery file is needed. Its subquery counts ShopOrderLine rows with count(ol.LineNumber), which equals count(*) because LineNumber is NOT NULL.",
    "The C# class holding the query method is named FindResultQuery, because a member cannot carry the name of its enclosing type (CS0542). The method name FindResult is kept.",
    "The query method embeds the HQL text as a private constant and also ships it as FindResult.hql; both hold the same text.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation use composite identifiers declared directly on the entity (composite-id with key-property, no separate key class). The key properties are not repeated as ordinary properties.",
    "ShopCustomer uses identity generation; the other entities use assigned identifiers, because the input has no generation rule for them.",
    "Foreign keys are mapped as plain scalar properties, as in the input classes, with no many-to-one or collection associations, so the result rows match the input classes exactly.",
    "Sku is mapped as AnsiString (varchar(32)), PlacedAt as DateTime with sql-type datetime2(3), UnitPrice columns as decimal(18,4), and IsDiscontinued and IsCancelled as boolean (bit).",
    "Non-nullable reference properties carry '= null!' to avoid nullable warnings; nullable columns map to string? or int? properties.",
    "Entity classes have no attributes and no Equals/GetHashCode overrides; NHibernate's component identifier comparison is relied upon.",
    "Lazy loading is left at its default (true), so entity properties are virtual and the classes are not sealed."
  ]
}
```