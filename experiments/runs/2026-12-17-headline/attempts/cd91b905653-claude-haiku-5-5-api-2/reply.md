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
        obj is ShopOrderLine other && CompanyId == other.CompanyId
            && OrderId == other.OrderId && LineNumber == other.LineNumber;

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
        obj is ShopOrderLineAllocation other && CompanyId == other.CompanyId
            && OrderId == other.OrderId && LineNumber == other.LineNumber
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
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

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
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

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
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

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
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

FILE: FindAverageInAProjection.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindAverageInAProjectionQuery
{
    public static IQuery FindAverageInAProjection(ISession session)
    {
        return session.CreateSQLQuery("""
            SELECT ol.ProductId AS ProductId, AVG(ol.Quantity) AS AverageQuantity, AVG(ol.UnitPrice) AS AveragePrice
            FROM {{schema}}.ShopOrderLines AS ol
            GROUP BY ol.ProductId
            """);
    }
}
```

FILE: FindAverageInAProjection.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId, AVG(ol.Quantity) AS AverageQuantity, AVG(ol.UnitPrice) AS AveragePrice
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The only query, FindAverageInAProjection, is translated as native SQL (session.CreateSQLQuery) with the same SQL text, not as HQL or LINQ. HQL avg() returns a double, whereas SQL Server AVG over an INT column returns an INT (truncated), so HQL would return different values. The method returns IQuery, which ISQLQuery implements; no parameters, rows come back as object[] in the order ProductId, AverageQuantity, AveragePrice.",
    "Because the query is native SQL, no HQL file is produced; the SQL text is embedded as a raw string literal in the query file and also given as a SqlQuery file.",
    "The query class is named FindAverageInAProjectionQuery because a member cannot carry the name of its enclosing class; the method keeps the name FindAverageInAProjection.",
    "Entity classes map only the scalar properties given in the input; no navigation or many-to-one associations were added, and foreign-key columns are plain properties.",
    "Composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are mapped with composite-id mapped=\"true\" (the entity is its own identifier), so these classes override Equals and GetHashCode on their key properties, as NHibernate requires for this pattern. ShopCustomer, ShopProduct, ShopDepartment and ShopProductLink use assigned or identity single keys.",
    "ShopCustomer.CustomerId uses the identity generator; the other single keys use the assigned generator, since the input schema defines no identity for them.",
    "Non-nullable string properties are initialised with null! to avoid nullable warnings; nullable columns map to string? or int? properties.",
    "Sku (VARCHAR) is mapped with type AnsiString; UnitPrice columns use precision 18 and scale 4; PlacedAt uses sql-type datetime2(3).",
    "The mapping document has no assembly attribute and uses the namespace attribute Shop; each class is named with its short name, resolved through that namespace; schema is {{schema}} on every class.",
    "The mapping is one file, Shop.hbm.xml, for all entity classes; the entity classes are all in one file, Shop.cs, as in the input."
  ]
}
```