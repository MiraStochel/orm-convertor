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
        return obj is ShopOrder other
            && CompanyId == other.CompanyId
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
        return obj is ShopOrderLine other
            && CompanyId == other.CompanyId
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
        return obj is ShopOrderLineAllocation other
            && CompanyId == other.CompanyId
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" default-lazy="true">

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
    <property name="IsCancelled" column="IsCancelled" type="bool" not-null="true" />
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
    <property name="UnitPrice" column="UnitPrice" type="decimal" not-null="true" />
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
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" not-null="true" />
    <property name="Sku" column="Sku" type="string" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="bool" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" not-null="true" />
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

FILE: FindFunctionInAFilter.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindFunctionInAFilterQuery
{
    private const string Hql = "select p from ShopProduct p where length(p.ProductName) = 6";

    public static IQuery FindFunctionInAFilter(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindFunctionInAFilter.hql | HqlQuery
```hql
select p from ShopProduct p where length(p.ProductName) = 6
```

REPORT:
```json
{
  "model": "Claude, Anthropic model (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes use int for Java Integer columns that are primary keys or NOT NULL, and int? for the nullable ParentDepartmentId; string? for nullable strings; LocalDateTime maps to DateTime, BigDecimal to decimal, boolean to bool.",
    "Entity files carry 'using System;' only where DateTime or HashCode is used.",
    "The three entities with composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) are mapped with composite-id mapped=\"true\", the NHibernate equivalent of the Java @IdClass; each overrides Equals and GetHashCode over its key properties, as NHibernate requires for this mapping.",
    "Entities with a Java @Id and no @GeneratedValue are mapped with the 'assigned' generator; ShopCustomer uses the 'identity' generator.",
    "All mappings are in one file, Shop.hbm.xml, with fully qualified class names and no assembly attribute on the root element; each class carries schema=\"{{schema}}\".",
    "Property types are given explicitly (int, string, decimal, bool, DateTime) and no lengths or precisions are set, because the tables already exist.",
    "The query class is named FindFunctionInAFilterQuery, because a C# class cannot share its name with a member; the method is FindFunctionInAFilter(ISession session) and returns session.CreateQuery with the HQL text.",
    "The HQL keeps the source form: the unqualified entity name ShopProduct relies on NHibernate's default auto-import, and length(...) relies on the SQL Server dialect mapping it to LEN, which I expect but did not verify.",
    "The query returns whole ShopProduct entities, so the caller reads the properties ProductId, ProductName, Sku, UnitPrice and IsDiscontinued.",
    "The HQL is embedded as a constant in the C# file, and the .hql file holds the same text."
  ]
}
```