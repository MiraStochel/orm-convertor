FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = null!;
    public virtual string? Notes { get; set; }
}
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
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
    public virtual string Description { get; set; } = null!;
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
    public virtual string ProductName { get; set; } = null!;
    public virtual string Sku { get; set; } = null!;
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
    public virtual string Name { get; set; } = null!;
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
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId">
      <column name="ProductId" not-null="true" />
    </property>
    <property name="Description">
      <column name="Description" length="200" not-null="true" />
    </property>
    <property name="Quantity">
      <column name="Quantity" not-null="true" />
    </property>
    <property name="UnitPrice">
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
    <property name="AllocatedQuantity">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku" type="AnsiString">
      <column name="Sku" length="32" not-null="true" />
    </property>
    <property name="UnitPrice">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued">
      <column name="IsDiscontinued" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId">
      <column name="FromProductId" not-null="true" />
    </property>
    <property name="ToProductId">
      <column name="ToProductId" not-null="true" />
    </property>
  </class>
</hibernate-mapping>
```

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrderingByAnUnprojectedKeyUnderASliceQuery
{
    public static IQuery FindOrderingByAnUnprojectedKeyUnderASlice(ISession session)
    {
        const string hql = "select p.ProductName, cast(count(*) as int) from ShopOrderLine ol, ShopProduct p where p.ProductId = ol.ProductId group by p.ProductId, p.ProductName order by count(*) desc, p.ProductId asc";
        return session.CreateQuery(hql).SetMaxResults(3);
    }
}
```

FILE: FindOrderingByAnUnprojectedKeyUnderASlice.hql | HqlQuery
```text
select p.ProductName, cast(count(*) as int) from ShopOrderLine ol, ShopProduct p where p.ProductId = ol.ProductId group by p.ProductId, p.ProductName order by count(*) desc, p.ProductId asc
```

REPORT:
```json
{
  "model": "Claude, made by Anthropic (exact model version not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each entity is a plain class with public virtual properties; the Java fields keep their names; no attributes and no many-to-one or collection associations are mapped, so foreign-key columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId, the composite order keys) stay plain properties, as in the input.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation have composite primary keys with no separate key class in the input; they are mapped with <composite-id mapped=\"true\"> so that the entity itself serves as its identifier. The entities define no Equals/GetHashCode, so identity is by the key property values held by the session.",
    "ShopCustomer.CustomerId is an identity column (generator identity); ShopProduct, ShopDepartment and ShopProductLink use assigned keys, because the schema gives them no IDENTITY.",
    "Java Integer maps to int for NOT NULL columns and to int? for the nullable ParentDepartmentId; Java String maps to string, with string? for the nullable Notes columns; BigDecimal maps to decimal(18,4); boolean maps to bool; LocalDateTime maps to DateTime with sql-type datetime2(3).",
    "Sku is VARCHAR(32), so it is mapped with type AnsiString; the other text columns are NVARCHAR and use the default string type with their declared lengths.",
    "The input is one MyBatis select whose resultType is ShopOrderLine, but its columns are ProductName and Lines, which ShopOrderLine does not have. Following the task, the translation returns the projection (ProductName, Lines) per row as an object array, not ShopOrderLine entities.",
    "The MyBatis query is translated to HQL with a theta join (from ShopOrderLine ol, ShopProduct p where ...), which is the same inner join. GROUP BY p.ProductId, p.ProductName and ORDER BY count(*) DESC, p.ProductId ASC are kept, so the row order is the same.",
    "T-SQL TOP (3) becomes SetMaxResults(3) applied to the IQuery returned by session.CreateQuery(hql); HQL has no row-limit clause.",
    "COUNT(*) is an int in SQL Server but a long in NHibernate HQL, so the count is wrapped as cast(count(*) as int) to return the same CLR type as the MyBatis result.",
    "The HQL text is embedded as a constant in the C# query file and is also written unchanged in the .hql file; the two texts are identical.",
    "The C# class holding the query is named FindOrderingByAnUnprojectedKeyUnderASliceQuery, because a member cannot carry the name of its enclosing type; the method keeps the query name.",
    "The mapping is one hbm.xml document for all seven entities, named Shop.hbm.xml, with no assembly attribute; the table schema is {{schema}} on every class.",
    "Nullable reference types: non-nullable string properties are initialised with null! to satisfy the compiler, since NHibernate sets them on load.",
    "The MyBatis resultMaps are translated only into the entity mappings, because they describe the same columns and properties; no separate query for them is needed."
  ]
}
```