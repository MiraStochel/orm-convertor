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
using System;

namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int CustomerId { get; set; }

    public virtual DateTime PlacedAt { get; set; }

    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrder other)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;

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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLine other)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int LineNumber { get; set; }

    public virtual int AllocationId { get; set; }

    public virtual int AllocatedQuantity { get; set; }

    public virtual string? Notes { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLineAllocation other)
        {
            return false;
        }

        return CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Description" column="Description" type="String" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" not-null="false" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="Int32" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="Int32" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    private const string Sql =
        "select ol.ProductId as ProductId, "
        + "cast(avg(cast(ol.Quantity as float)) as int) as AverageQuantity, "
        + "cast(avg(ol.UnitPrice) as decimal(38,6)) as AveragePrice "
        + "from [{{schema}}].[ShopOrderLines] ol "
        + "group by ol.ProductId";

    public static IQuery FindResult(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("ProductId", NHibernateUtil.Int32)
            .AddScalar("AverageQuantity", NHibernateUtil.Int32)
            .AddScalar("AveragePrice", NHibernateUtil.Decimal);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
select ol.ProductId as ProductId,
       cast(avg(cast(ol.Quantity as float)) as int) as AverageQuantity,
       cast(avg(ol.UnitPrice) as decimal(38,6)) as AveragePrice
from [{{schema}}].[ShopOrderLines] ol
group by ol.ProductId
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system-reminder block containing the user's e-mail address; it was ignored and is not used or repeated anywhere in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name and ID); only the model name and ID were used, and only to fill in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of Hibernate ORM 7 and NHibernate 5 only.",
    "Hibernate 7's SQL Server dialect renders avg() over an integer argument as avg(cast(x as float)), cast(... as Integer) as cast(... as int) and cast(... as BigDecimal(38,6)) as cast(... as decimal(38,6)). The native SQL reproduces exactly these expressions.",
    "FindResult is written as native SQL (session.CreateSQLQuery) instead of HQL, so there is no HqlQuery file. Reason: NHibernate's HQL cast() accepts only a bare type name, so decimal(38,6) cannot be expressed; 'cast(... as decimal)' would use NHibernate's default cast precision and scale and could change the scale of the result; and HQL avg() is always typed Double, which would return AveragePrice as a double instead of a decimal.",
    "Each FindResult row is an object[] of ProductId (Int32), AverageQuantity (Int32), AveragePrice (Decimal with scale 6), fixed by AddScalar in this order.",
    "AveragePrice values fit into a .NET System.Decimal (28-29 significant digits); an average of DECIMAL(18,4) values needs at most 20 digits.",
    "The static class holding the query method is named FindResultQuery, because a C# member cannot have the name of its enclosing type; the method keeps the name FindResult.",
    "The JPA @IdClass entities (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are mapped with NHibernate's embedded <composite-id> of key-property elements, so the key properties stay directly on the entity under the same names. The entity is then its own identifier and overrides Equals and GetHashCode over the key properties. The nested Java id classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) have no NHibernate counterpart in this form and are not carried over.",
    "Java Integer is mapped to int for NOT NULL columns and to int? for the nullable ParentDepartmentId; LocalDateTime to DateTime; BigDecimal to decimal; boolean to bool; String to string (string? for the nullable Notes columns).",
    "ShopProduct.Sku (VARCHAR(32)) is mapped with type AnsiString so that parameters are sent as varchar; this does not change the rows that are read.",
    "ShopCustomer.CustomerId uses the generator 'identity'; every other identifier is 'assigned', as the input has no @GeneratedValue on them.",
    "The real schema name that replaces {{schema}} is a regular identifier that is valid unquoted (the Hibernate input uses it unquoted). The mapping document writes it unquoted in the schema attribute of every class; the SQL text writes it in brackets as the DDL does.",
    "The caller's build supplies the assembly name for the mapping document, so class names are written unqualified with namespace=\"Shop\" on the root element and no assembly attribute.",
    "Entity files that use DateTime or HashCode carry 'using System;' themselves, in case implicit usings do not apply to them."
  ]
}
```