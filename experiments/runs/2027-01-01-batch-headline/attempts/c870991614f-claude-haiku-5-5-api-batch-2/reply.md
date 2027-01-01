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

    public override int GetHashCode() =>
        HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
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
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="4" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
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
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="4" not-null="true" />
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

FILE: FindResult.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    private const string Hql = "from Shop.ShopProduct p where p.ProductName like :prefix escape '!'";

    public static IQuery FindResult(ISession session, string? prefix)
    {
        string? pattern = prefix is null ? null : EscapeLike(prefix) + "%";

        return session.CreateQuery(Hql)
            .SetParameter("prefix", pattern, NHibernateUtil.String);
    }

    private static string EscapeLike(string value) =>
        value.Replace("!", "!!")
             .Replace("%", "!%")
             .Replace("_", "!_")
             .Replace("[", "![");
}
```

FILE: FindResult.hql | HqlQuery
```hql
from Shop.ShopProduct p where p.ProductName like :prefix escape '!'
```

REPORT:
```json
{
  "model": "Claude (Anthropic model; the exact version was not stated by my interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input query is translated to HQL. StartsWith(prefix) in EF Core matches the prefix literally, so the C# method escapes the wildcards % and _ and the escape character and the bracket of the LIKE pattern, then appends %. The HQL uses '!' as the LIKE escape character to avoid backslash handling in HQL string literals.",
    "A null prefix yields a null LIKE pattern, so the query returns no rows, as EF Core's translated SQL does. The parameter is typed with NHibernateUtil.String so that the null value binds.",
    "The query method is named FindResult inside the static class FindResultQuery; the file is FindResult.query.cs and the HQL text is kept both as a private constant and in FindResult.hql.",
    "The HQL uses the fully qualified entity name Shop.ShopProduct, because the mapping document has no namespace attribute and names its classes in full.",
    "The mapping document is a single file, Shop.hbm.xml, and has no assembly attribute, as the rules require.",
    "Every table is mapped with schema {{schema}}. The ShopCustomers.CustomerId identity column uses the identity generator. All other primary keys are not identity columns and use the assigned generator.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are mapped with composite-id mapped=\"true\", so the entity classes act as their own identifier classes. Equals and GetHashCode are overridden on these three classes, which is not a mapped property and is required by NHibernate for composite identifiers.",
    "The source has no navigation properties, so the foreign keys of the tables are not mapped as associations; the foreign key columns are mapped as plain scalar properties (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId).",
    "The Sku column is VARCHAR(32) and is mapped with the AnsiString type and length 32; the NVARCHAR columns use the string type with their declared lengths. The DECIMAL(18,4) columns use the decimal type with precision 18 and scale 4; DATETIME2(3) uses the DateTime type; BIT uses boolean.",
    "Non-nullable reference properties are declared with the null-forgiving initializer = null!, so that the nullable reference type analysis does not warn; nullable source properties are declared with ?.",
    "The entity file includes using System; for DateTime and HashCode, since the entity shape supplies no implicit usings beyond those the rules name for query files.",
    "No session factory, configuration, naming strategy or other environment element is supplied, as the rules require."
  ]
}
```