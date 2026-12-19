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
    <property name="PlacedAt" type="DateTime">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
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
    <property name="UnitPrice" type="decimal">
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
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" type="decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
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

FILE: FindLikeWithABoundPrefix.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLikeWithABoundPrefixQuery
{
    public static IQuery FindLikeWithABoundPrefix(ISession session, string prefix)
    {
        const string hql = "from ShopProduct p where p.ProductName like :pattern escape '!'";
        string pattern = prefix
            .Replace("!", "!!")
            .Replace("%", "!%")
            .Replace("_", "!_")
            .Replace("[", "![") + "%";
        return session.CreateQuery(hql).SetParameter("pattern", pattern);
    }
}
```

FILE: FindLikeWithABoundPrefix.hql | HqlQuery
```hql
from ShopProduct p where p.ProductName like :pattern escape '!'
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query is a prefix match on ShopProduct.ProductName; EF Core's StartsWith with a parameter is a literal prefix match (wildcards in the prefix are not special). The translation reproduces this with HQL LIKE and an explicit escape character '!', escaping '!' first, then '%', '_' and '['. The pattern is the escaped prefix followed by '%'.",
    "The query is written in HQL, not as LINQ, so that the escaping is explicit and the LIKE semantics do not depend on NHibernate's own StartsWith translation. The collation of the column decides case sensitivity in both versions.",
    "The HQL 'like ... escape' clause is assumed to be supported by the NHibernate 5.7.0 HQL grammar.",
    "The query class is named FindLikeWithABoundPrefixQuery, because a class cannot share its name with a member of the same name. The method keeps the name FindLikeWithABoundPrefix.",
    "The prefix is assumed to be non-null, as the EF source would also reject a null argument.",
    "The HQL text is held as a constant in the C# method and also stored in FindLikeWithABoundPrefix.hql with the same content.",
    "All seven input entities are mapped, in one mapping document, Shop.hbm.xml, with namespace 'Shop' and the schema {{schema}} on each class element. The root element has no assembly attribute.",
    "The input has no navigation properties, so the foreign-key columns are mapped as plain properties and no associations are mapped.",
    "ShopCustomers uses the identity generator, as its key is an IDENTITY column. The other single-column keys are assigned, as the tables have no identity.",
    "The composite keys of ShopOrders, ShopOrderLines and ShopOrderLineAllocations are mapped with composite-id mapped=\"true\", so the entity classes themselves hold the key properties. The entities do not override Equals or GetHashCode; this does not affect the query, which returns ShopProduct entities only.",
    "Column types: string maps to NVARCHAR with the stated length, AnsiString to VARCHAR(32) for Sku, decimal to DECIMAL(18,4) via precision and scale, boolean to BIT, and DateTime to DATETIME2(3) via sql-type on the column.",
    "Non-nullable string properties are initialized with null! to avoid nullable warnings; nullable columns map to string? and int?.",
    "The entity file includes 'using System;' for DateTime, although the caller may also supply the implicit usings."
  ]
}
```