FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int CustomerId { get; set; }
    public virtual DateTime PlacedAt { get; set; }
    public virtual bool IsCancelled { get; set; }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int ProductId { get; set; }
    public virtual string Description { get; set; } = string.Empty;
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }
}
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; } = string.Empty;
    public virtual string Sku { get; set; } = string.Empty;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
}
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="native" />
    </id>
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes" type="String">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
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
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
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
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" type="Int32">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes" type="String">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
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

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="Int32">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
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

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderingByAnUnprojectedKeyUnderASliceMapper
{
    public static IQuery FindOrderingByAnUnprojectedKeyUnderASlice(ISession session)
    {
        const string hql = "select p.ProductName, count(ol.LineNumber) from ShopOrderLine ol, ShopProduct p where p.ProductId = ol.ProductId group by p.ProductId, p.ProductName order by count(ol.LineNumber) desc, p.ProductId asc";
        return session.CreateQuery(hql).SetMaxResults(3);
    }
}
```

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.hql | HqlQuery
```hql
select p.ProductName, count(ol.LineNumber) from ShopOrderLine ol, ShopProduct p where p.ProductId = ol.ProductId group by p.ProductId, p.ProductName order by count(ol.LineNumber) desc, p.ProductId asc
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The MyBatis query is translated to HQL, not native SQL, so the entity mappings are used. TOP (3) has no HQL equivalent, so the method applies SetMaxResults(3) to the query returned by session.CreateQuery(hql). This is a deliberate deviation from the 'returns session.CreateQuery(hql) with every parameter set' shape, since the query has no parameters and the row limit must be kept.",
    "The HQL text is embedded as a constant in the C# file so the file compiles on its own; the .hql file repeats the same text.",
    "The ORDER BY alias Lines is replaced by the aggregate expression count(ol.LineNumber), because HQL ordering by a select alias is not relied upon.",
    "count(ol.LineNumber) is used instead of count(*). LineNumber is NOT NULL, so the result equals COUNT(*).",
    "The join is an HQL theta join between ShopOrderLine and ShopProduct on ProductId. No navigation (many-to-one) properties were added to the entity classes, so the entity shapes stay as the input has them.",
    "The projected rows are returned as object arrays in the order ProductName, Lines. The MyBatis resultType ShopOrderLine cannot hold ProductName or Lines, so the projection follows the caller's specification.",
    "Foreign keys are not mapped as associations. The FK columns (CustomerId, ParentDepartmentId, ProductId, FromProductId, ToProductId) are plain properties, matching the input classes.",
    "Composite keys are mapped with composite-id on the entity itself (no separate key class). Entities with composite keys do not override Equals/GetHashCode.",
    "The MyBatis resultMaps in ShopMapper.xml are covered by the single hbm.xml document, so no separate query or mapper file is produced for them.",
    "CustomerId in ShopCustomers uses the native generator (IDENTITY on SQL Server). The other tables use the assigned generator, since their keys are not identity columns.",
    "Java Integer values that map to NULL-able columns (ParentDepartmentId, Notes) are int? and string?. NOT NULL columns are int and non-null string, with string properties initialized to string.Empty.",
    "BigDecimal maps to decimal with precision 18 and scale 4. boolean maps to bool, LocalDateTime to DateTime with sql-type datetime2(3). These sql-type attributes are informational only, since the translation creates no tables.",
    "Sku is VARCHAR(32) and is mapped with the AnsiString type so that reads match the non-Unicode column.",
    "The class holding the query method is named FindOrderingByAnUnprojectedKeyUnderASliceMapper, because a C# class cannot have a member with its own name.",
    "The schema placeholder {{schema}} is written on every class element in the hbm.xml document. The hbm root carries no assembly attribute.",
    "The entity names in HQL (ShopOrderLine, ShopProduct) rely on NHibernate's default auto-import of unqualified class names.",
    "The translation was not compiled or executed. Results are unverified against the database."
  ]
}
```