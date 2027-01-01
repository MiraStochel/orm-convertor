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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" sql-type="decimal(18,4)" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" sql-type="decimal(18,4)" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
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

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    private const string Hql = """
        select p.ProductName, p.UnitPrice
        from ShopProduct p
        where p.ProductId in (select ol.ProductId from ShopOrderLine ol where ol.Quantity > 5)
           or p.ProductId in (select l.ToProductId from ShopProductLink l where l.FromProductId = 4)
        """;

    public static IQuery FindResult(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select p.ProductName, p.UnitPrice
from ShopProduct p
where p.ProductId in (select ol.ProductId from ShopOrderLine ol where ol.Quantity > 5)
   or p.ProductId in (select l.ToProductId from ShopProductLink l where l.FromProductId = 4)
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source FindResult.sql is translated to HQL, not native SQL. HQL does not allow UNION inside a subquery, so 'ProductId IN (A UNION B)' is written as 'ProductId IN (A) OR ProductId IN (B)'. This selects the same products: IN tests membership, duplicates in a UNION do not change membership, and ProductId, ProductId of ShopOrderLines and ToProductId are all NOT NULL, so no NULL semantics differ.",
    "The result is a projection of ProductName and UnitPrice; each row comes back as object[] in that order, as the HQL select clause lists them.",
    "Entity names in HQL are the unqualified class names (ShopProduct, ShopOrderLine, ShopProductLink), relying on NHibernate's default auto-import.",
    "Mapping class names are the fully qualified names (Shop.ShopProduct, and so on). The root element has no assembly attribute; the caller's build supplies it.",
    "Only scalar columns are mapped. Foreign keys are not mapped as associations (no many-to-one or collections), because the entity classes have no navigation properties and the query does not need them.",
    "ShopCustomers uses the identity generator, since CustomerId is IDENTITY. The other tables have natural keys and use the assigned generator.",
    "Composite keys use composite-id with key-property for ShopOrders, ShopOrderLines and ShopOrderLineAllocations.",
    "Sku (VARCHAR) is mapped with the AnsiString type. DECIMAL(18,4) columns are mapped with type decimal and column precision 18 and scale 4. PlacedAt (DATETIME2(3)) is mapped with type DateTime and sql-type datetime2(3). These affect only DDL and type handling, not the rows read.",
    "ParentDepartmentId is a nullable int, mapped as int with the property declared int?.",
    "Non-nullable reference-type properties are initialized with null! to avoid nullable warnings; nullable ones are declared with ?. Properties are public virtual with no attributes, as the spec requires.",
    "The HQL text is embedded in FindResult.cs as a raw string literal and also given as FindResult.hql. The static class is named FindResultQuery because a class may not have a member with its own name.",
    "Schema is written as {{schema}} in the schema attribute of every class element. The HQL uses entity names, so it contains no table names and no schema.",
    "The default-lazy attribute is set to true, the NHibernate default."
  ]
}
```