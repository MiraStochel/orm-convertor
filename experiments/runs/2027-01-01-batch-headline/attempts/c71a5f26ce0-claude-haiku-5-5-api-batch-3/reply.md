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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true" default-lazy="true">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" type="Int32" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" type="String" not-null="true">
      <column name="Name" length="100" />
    </property>
    <property name="Notes" type="String">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="Int32" column="CompanyId" />
      <key-property name="OrderId" type="Int32" column="OrderId" />
    </composite-id>
    <property name="CustomerId" type="Int32" not-null="true">
      <column name="CustomerId" />
    </property>
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" />
    </property>
    <property name="IsCancelled" type="Boolean" not-null="true">
      <column name="IsCancelled" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="Int32" column="CompanyId" />
      <key-property name="OrderId" type="Int32" column="OrderId" />
      <key-property name="LineNumber" type="Int32" column="LineNumber" />
    </composite-id>
    <property name="ProductId" type="Int32" not-null="true">
      <column name="ProductId" />
    </property>
    <property name="Description" type="String" not-null="true">
      <column name="Description" length="200" />
    </property>
    <property name="Quantity" type="Int32" not-null="true">
      <column name="Quantity" />
    </property>
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" type="Int32" column="CompanyId" />
      <key-property name="OrderId" type="Int32" column="OrderId" />
      <key-property name="LineNumber" type="Int32" column="LineNumber" />
      <key-property name="AllocationId" type="Int32" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" type="Int32" not-null="true">
      <column name="AllocatedQuantity" />
    </property>
    <property name="Notes" type="String">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="Int32" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="String" not-null="true">
      <column name="ProductName" length="100" />
    </property>
    <property name="Sku" type="AnsiString" not-null="true">
      <column name="Sku" length="32" />
    </property>
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
    <property name="IsDiscontinued" type="Boolean" not-null="true">
      <column name="IsDiscontinued" />
    </property>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="Int32" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="Int32">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name" type="String" not-null="true">
      <column name="Name" length="100" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="Int32" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="Int32" not-null="true">
      <column name="FromProductId" />
    </property>
    <property name="ToProductId" type="Int32" not-null="true">
      <column name="ToProductId" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindResult.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopOrderLine> FindResult(ISession session)
    {
        return session.Query<ShopOrderLine>()
            .Where(ol => session.Query<ShopOrderLineAllocation>()
                .Any(a => a.CompanyId == ol.CompanyId
                    && a.OrderId == ol.OrderId
                    && a.LineNumber == ol.LineNumber
                    && session.Query<ShopOrder>()
                        .Any(o => o.CompanyId == a.CompanyId
                            && o.OrderId == a.OrderId
                            && o.CustomerId > 1)));
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not determinable from within this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input has no associations, so all entity classes carry scalar properties only; the foreign keys of the tables are not mapped as associations and no navigation properties were added.",
    "Composite primary keys are mapped with composite-id and key-property directly on the entity class (no separate identifier class). The entities do not override Equals or GetHashCode.",
    "ShopCustomers.CustomerId uses the identity generator; all other primary keys use the assigned generator, because the input states no generation for them and the tables have no identity columns.",
    "The entity classes have no attributes, as the rules require; the table and schema mapping is given only in the hbm.xml document, with schema {{schema}} on every class.",
    "Non-nullable reference properties are initialized with null! so that the build produces no nullable warnings; this does not change the mapping.",
    "Column types: NVARCHAR maps to String with the column length; VARCHAR(32) Sku maps to AnsiString with length 32 so that parameters and comparisons use varchar; DECIMAL(18,4) maps to Decimal with precision 18 and scale 4; BIT maps to Boolean; DATETIME2(3) maps to the default DateTime type, which under MsSql2012Dialect is expected to read and write datetime2 values, with millisecond precision.",
    "Nullable columns (Notes, ParentDepartmentId) map to nullable CLR properties (string? and int?) with no not-null attribute.",
    "FindResult is written with the NHibernate LINQ provider, so it needs no HQL file. The method name FindResult cannot also be the class name in C#, so the enclosing static class is named FindResultQuery.",
    "The source query is an EXISTS check: a line qualifies when an allocation with the same CompanyId, OrderId and LineNumber exists whose order (same CompanyId and OrderId) has CustomerId greater than 1. The inner join of allocations to orders is equivalent to the nested Any; the translation keeps that semantics.",
    "The nested Any subqueries rely on NHibernate's LINQ provider correlating the outer line and allocation aliases in two levels of subqueries. The HQL equivalent would be a correlated exists over the theta-joined ShopOrderLineAllocation and ShopOrder entities; it was not used because the method signature rule does not say how the HQL text would be loaded.",
    "The root hibernate-mapping element has no assembly attribute, as required; class names are written as Shop.<ClassName>. auto-import is true, which is also the default.",
    "Entity classes all go into one file, Shop.cs, and all mappings into one file, Shop.hbm.xml; the rules allow either layout.",
    "No cascade, lazy-loading overrides, naming strategy or associations were added; default-lazy is true, which is the default.",
    "The output columns of FindResult are read by the caller from the returned ShopOrderLine entities; the entity properties carry the same names as the source, so the field order is determined by the caller."
  ]
}
```