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

        return CompanyId == other.CompanyId && OrderId == other.OrderId;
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
      <generator class="identity"/>
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true"/>
    <property name="Notes" column="Notes" type="String" length="400" not-null="false"/>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true"/>
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true"/>
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true"/>
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
      <key-property name="LineNumber" column="LineNumber" type="Int32"/>
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true"/>
    <property name="Description" column="Description" type="String" length="200" not-null="true"/>
    <property name="Quantity" column="Quantity" type="Int32" not-null="true"/>
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true"/>
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32"/>
      <key-property name="OrderId" column="OrderId" type="Int32"/>
      <key-property name="LineNumber" column="LineNumber" type="Int32"/>
      <key-property name="AllocationId" column="AllocationId" type="Int32"/>
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" not-null="true"/>
    <property name="Notes" column="Notes" type="String" length="400" not-null="false"/>
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true"/>
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true"/>
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true"/>
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true"/>
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" not-null="false"/>
    <property name="Name" column="Name" type="String" length="100" not-null="true"/>
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="FromProductId" column="FromProductId" type="Int32" not-null="true"/>
    <property name="ToProductId" column="ToProductId" type="Int32" not-null="true"/>
  </class>

</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session)
    {
        const string hql =
            "select p.ProductName, cast(count(*) as int) as Lines " +
            "from ShopOrderLine ol, ShopProduct p " +
            "where p.ProductId = ol.ProductId " +
            "group by p.ProductId, p.ProductName " +
            "order by Lines desc, p.ProductId asc " +
            "take 3";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select p.ProductName, cast(count(*) as int) as Lines
from ShopOrderLine ol, ShopProduct p
where p.ProductId = ol.ProductId
group by p.ProductId, p.ProductName
order by Lines desc, p.ProductId asc
take 3
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that carries the user's e-mail address; ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); ignored, except that the model name is used to fill the 'model' field of this report."
  ],
  "assumptions": [
    "The input entities carry only scalar properties and no associations, so the mapping documents map only scalar columns; no many-to-one or collection is added.",
    "The INNER JOIN of the source is written as an HQL theta join (two entities in the from clause with the join condition in the where clause); for an inner join this returns the same rows.",
    "TOP (3) is expressed with the HQL clause 'take 3' inside the HQL text, so the .hql file and the C# method are the same query; no SetMaxResults call is made.",
    "The ordering uses the select alias 'Lines' (as the source does) and not 'count(*)', so that the generated ORDER BY clause holds no parenthesis; MsSql2012Dialect is assumed to append a second 'ORDER BY 1' when a ')' follows the last ORDER BY, which would make the paged SQL invalid.",
    "COUNT(*) is wrapped in cast(... as int), so that 'Lines' comes back as Int32 like the INT of T-SQL COUNT(*), and not as the Int64 that HQL count(*) returns.",
    "Each row of FindResult is an object[] { ProductName (string), Lines (int) }.",
    "The static class holding the query method is named FindResultQuery, because a C# class cannot contain a member with its own name; the method is named FindResult as required.",
    "Java Integer fields that map to NOT NULL columns are translated to int; ShopDepartment.ParentDepartmentId (nullable column) is int?; LocalDateTime is DateTime, BigDecimal is decimal.",
    "Entities with a composite primary key (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use <composite-id> with key-property elements and override Equals and GetHashCode over the key properties, as NHibernate expects.",
    "ShopCustomers.CustomerId is an IDENTITY column and uses the generator 'identity'; all other keys use 'assigned'.",
    "ShopProducts.Sku (VARCHAR) is mapped as AnsiString.",
    "The schema placeholder {{schema}} is written unquoted in the schema attribute of every class, as the source SQL writes it; column names are not quoted because none of them is a T-SQL reserved word.",
    "The hibernate-mapping root carries namespace=\"Shop\" and no assembly attribute; the caller's build supplies the assembly name."
  ]
}
```