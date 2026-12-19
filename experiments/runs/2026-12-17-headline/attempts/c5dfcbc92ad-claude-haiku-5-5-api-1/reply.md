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
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="4" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="string" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="int" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindInOverASetOperation.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInOverASetOperationQuery
{
    public static IQuery FindInOverASetOperation(ISession session)
    {
        const string hql = """
            select p.ProductName, p.UnitPrice
            from ShopProduct p
            where p.ProductId in (select ol.ProductId from ShopOrderLine ol where ol.Quantity > 5)
               or p.ProductId in (select l.ToProductId from ShopProductLink l where l.FromProductId = 4)
            """;
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInOverASetOperation.hql | HqlQuery
```
select p.ProductName, p.UnitPrice
from ShopProduct p
where p.ProductId in (select ol.ProductId from ShopOrderLine ol where ol.Quantity > 5)
   or p.ProductId in (select l.ToProductId from ShopProductLink l where l.FromProductId = 4)
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains no Dapper code; the only query is FindInOverASetOperation.sql, and the entities are the only other input.",
    "The UNION inside the IN subquery is not supported by HQL, so it is rewritten as two IN subqueries joined by OR. This is equivalent because IN tests membership, UNION's duplicate removal does not change membership, and ProductId, ToProductId and ProductId of ShopOrderLines are NOT NULL, so no NULL semantics differ. The literals 5 and 4 are kept as in the source, since the method takes only the session.",
    "Because the query is written in HQL, no SqlQuery file is produced; the {{schema}} placeholder appears only in the mapping's schema attributes.",
    "The query method is named FindInOverASetOperation as required; its enclosing class is FindInOverASetOperationQuery because C# forbids a member having the same name as its enclosing type.",
    "The projection returns each row as object[] with ProductName then UnitPrice, as the HQL select clause lists them.",
    "Composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are mapped with composite-id mapped=\"true\" and the entity itself as identifier, with no separate key class, to keep to the entity-class rule. Equals and GetHashCode are not overridden; this does not affect the projection query, which loads no entity instances, but identity in a session for these entities would need such overrides if they were loaded.",
    "Foreign keys are mapped as plain scalar properties and no navigation properties are added; the database constraints remain in force.",
    "Types for DateTime, decimal and bool-free properties are inferred from the .NET types where no explicit type is given; decimal columns use precision 18 and scale 4; bool maps to boolean (bit).",
    "Nullable reference types are handled by declaring non-nullable strings with a null-forgiving initializer, so the entity file compiles without nullability warnings.",
    "The mapping file is named Shop.hbm.xml, contains all seven classes, and carries no assembly attribute on hibernate-mapping. The namespace attribute is set to Shop so the class names resolve and HQL can use short entity names via auto-import.",
    "The HQL text is embedded in the C# method as a raw string literal and is also given as the separate .hql file, with identical text."
  ]
}
```