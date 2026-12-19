FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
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
    public virtual string Description { get; set; } = string.Empty;
    public virtual int Quantity { get; set; }
    public virtual decimal UnitPrice { get; set; }

    public override bool Equals(object? obj) =>
        obj is ShopOrderLine other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber;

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
        obj is ShopOrderLineAllocation other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber
        && AllocationId == other.AllocationId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
}

public class ShopProduct
{
    public virtual int ProductId { get; set; }
    public virtual string ProductName { get; set; } = string.Empty;
    public virtual string Sku { get; set; } = string.Empty;
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string Name { get; set; } = string.Empty;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="identity" />
    </id>
    <property name="ProductName" column="ProductName" type="string" not-null="true" />
    <property name="Sku" column="Sku" type="string" not-null="true" />
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="2" />
    </property>
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="identity" />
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

public static class ShopProductQueries
{
    public static IQuery FindLikeWithABoundPrefix(ISession session, string prefix)
    {
        const string hql = "from ShopProduct p where p.ProductName like :pattern escape '!'";

        string pattern = prefix
            .Replace("!", "!!")
            .Replace("%", "!%")
            .Replace("_", "!_")
            .Replace("[", "![")
            + "%";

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
  "model": "Claude (Anthropic), exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All six entity classes are kept in one file Shop.cs and mapped in one document Shop.hbm.xml; every table carries schema=\"{{schema}}\".",
    "Table names come from the Table attributes; column names equal the property names, as EF Core's default conventions give.",
    "Single-column keys use the identity generator, matching EF Core's default for int keys; the composite keys use mapped composite ids (mapped=\"true\") with no generator, so the entity classes are their own identifiers.",
    "The three entity classes with composite keys override Equals and GetHashCode over their key properties, which NHibernate needs for mapped composite ids; this is the only addition beyond the properties.",
    "Non-nullable reference properties are initialised to string.Empty and mapped not-null; nullable reference and value properties are mapped without not-null.",
    "The decimal properties are mapped with precision 18 and scale 2, EF Core's default for SQL Server; reads are unaffected by this choice.",
    "The root element has no assembly attribute; class names are fully qualified (Shop.ShopProduct etc.) so the caller's build can supply the assembly.",
    "The query is written in HQL, not with the LINQ provider, because the LINQ StartsWith translation of NHibernate does not escape LIKE wildcards in the prefix, while EF Core does escape them for a non-constant argument on SQL Server.",
    "The prefix is escaped with '!' as escape character (! , %, _ and [ are each preceded by !), and a trailing % is appended; the HQL uses like :pattern escape '!'. This assumes EF Core's translation matches the prefix literally, so both queries return the same rows.",
    "The HQL text is duplicated as a constant in the C# query file, so the .hql file and the code contain the same text.",
    "The entity name ShopProduct in HQL relies on NHibernate's default auto-import of unqualified class names.",
    "The query returns whole ShopProduct entities; the caller reads the five fields by property as specified.",
    "Both databases use the same default case-insensitive collation for LIKE comparisons; no collation is specified in the translation.",
    "The ProductName column is assumed to be NOT NULL, as the non-nullable C# property suggests; the query would skip NULL names in both versions anyway.",
    "The ISession parameter is the only session argument; no session factory, configuration or connection string is included, as the specification requires.",
    "No native SQL query was needed, so no SqlQuery file is included."
  ]
}
```