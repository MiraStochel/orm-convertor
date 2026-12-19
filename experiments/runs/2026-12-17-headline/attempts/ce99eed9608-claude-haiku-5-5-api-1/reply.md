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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true" auto-import="true">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" />
    <property name="PlacedAt" column="PlacedAt" />
    <property name="IsCancelled" column="IsCancelled" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" />
    <property name="Description" column="Description" />
    <property name="Quantity" column="Quantity" />
    <property name="UnitPrice">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" />
    <property name="Sku" column="Sku" />
    <property name="UnitPrice">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="identity" />
    </id>
    <property name="FromProductId" column="FromProductId" />
    <property name="ToProductId" column="ToProductId" />
  </class>

</hibernate-mapping>
```

FILE: FindLikeWithABoundPrefix.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLikeWithABoundPrefixQueries
{
    private const string hql =
        "select p from ShopProduct p where p.ProductName like :prefixPattern escape '!'";

    public static IQuery FindLikeWithABoundPrefix(ISession session, string prefix)
    {
        string pattern = prefix
            .Replace("!", "!!")
            .Replace("%", "!%")
            .Replace("_", "!_")
            .Replace("[", "![")
            + "%";

        return session.CreateQuery(hql)
            .SetParameter("prefixPattern", pattern);
    }
}
```

FILE: FindLikeWithABoundPrefix.hql | HqlQuery
```hql
select p from ShopProduct p where p.ProductName like :prefixPattern escape '!'
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated in this context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF Core StartsWith on SQL Server with a non-constant argument escapes LIKE wildcards in the parameter value, so the prefix is matched literally. The translation reproduces this by escaping '!', '%', '_' and '[' with '!' as the LIKE escape character and appending '%'.",
    "Case sensitivity follows the database collation in both versions, since both compare in SQL Server.",
    "The prefix argument is assumed to be non-null. A null prefix throws in the translation, whereas EF would match no rows.",
    "The query is written in HQL, not the LINQ provider, because NHibernate's LINQ StartsWith does not escape wildcards. The escape clause is therefore needed.",
    "The HQL text is held as a constant in the C# helper and is also written to the .hql file, with identical content.",
    "The helper class is named FindLikeWithABoundPrefixQueries because a member cannot share the name of its enclosing class (CS0542). The method keeps the query name FindLikeWithABoundPrefix.",
    "Entity names rely on auto-import of the unqualified class name ShopProduct.",
    "Each composite-key entity uses composite-id with mapped=\"true\", so the entity class is its own identifier. I did not override Equals or GetHashCode, and NHibernate compares the identifier by its property values.",
    "Single-column keys use the identity generator, as EF does by default for integer keys. The composite keys are assigned by the application.",
    "Column names equal property names, and the schema is the placeholder {{schema}} everywhere. The mapping does not generate DDL.",
    "The decimal columns are assumed to be decimal(18,2), which is the EF Core default for SQL Server. The actual column types are not known.",
    "Non-nullable reference-type properties are initialised with null! to satisfy the nullable context. This is the only initialiser and it does not change loaded values.",
    "Default lazy loading is kept, so the entity properties are virtual to allow proxies.",
    "All entities go into one mapping document, Shop.hbm.xml, without an assembly attribute as required.",
    "No native SQL is used, so no SqlQuery file is produced."
  ]
}
```