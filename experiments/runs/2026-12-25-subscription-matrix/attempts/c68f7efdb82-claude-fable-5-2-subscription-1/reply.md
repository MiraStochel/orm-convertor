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

        return obj is ShopOrder other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }

    public class CustomerOrderId
    {
        public CustomerOrderId()
        {
        }

        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is CustomerOrderId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId);
        }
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

        return obj is ShopOrderLine other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }

    public class OrderLineId
    {
        public OrderLineId()
        {
        }

        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is OrderLineId other
                && CompanyId == other.CompanyId
                && OrderId == other.OrderId
                && LineNumber == other.LineNumber;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(CompanyId, OrderId, LineNumber);
        }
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

    public class OrderLineAllocationId
    {
        public OrderLineAllocationId()
        {
        }

        public int CompanyId { get; set; }

        public int OrderId { get; set; }

        public int LineNumber { get; set; }

        public int AllocationId { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is OrderLineAllocationId other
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

  <class name="ShopCustomer" table="`ShopCustomers`" schema="{{schema}}">
    <id name="CustomerId" column="`CustomerId`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
    <property name="Notes" column="`Notes`" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopOrder" table="`ShopOrders`" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="`CompanyId`" type="Int32" />
      <key-property name="OrderId" column="`OrderId`" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="`CustomerId`" type="Int32" not-null="true" />
    <property name="PlacedAt" column="`PlacedAt`" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="`IsCancelled`" type="Boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="`ShopOrderLines`" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="`CompanyId`" type="Int32" />
      <key-property name="OrderId" column="`OrderId`" type="Int32" />
      <key-property name="LineNumber" column="`LineNumber`" type="Int32" />
    </composite-id>
    <property name="ProductId" column="`ProductId`" type="Int32" not-null="true" />
    <property name="Description" column="`Description`" type="String" length="200" not-null="true" />
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
    <property name="UnitPrice" column="`UnitPrice`" type="Decimal" precision="18" scale="4" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="`ShopOrderLineAllocations`" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="`CompanyId`" type="Int32" />
      <key-property name="OrderId" column="`OrderId`" type="Int32" />
      <key-property name="LineNumber" column="`LineNumber`" type="Int32" />
      <key-property name="AllocationId" column="`AllocationId`" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="`AllocatedQuantity`" type="Int32" not-null="true" />
    <property name="Notes" column="`Notes`" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopProduct" table="`ShopProducts`" schema="{{schema}}">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="`ProductName`" type="String" length="100" not-null="true" />
    <property name="Sku" column="`Sku`" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="`UnitPrice`" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="`IsDiscontinued`" type="Boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="`ShopDepartments`" schema="{{schema}}">
    <id name="DepartmentId" column="`DepartmentId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="`ParentDepartmentId`" type="Int32" not-null="false" />
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" table="`ShopProductLinks`" schema="{{schema}}">
    <id name="LinkId" column="`LinkId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="`FromProductId`" type="Int32" not-null="true" />
    <property name="ToProductId" column="`ToProductId`" type="Int32" not-null="true" />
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
        const string hql = "select c from ShopCustomer c where coalesce(c.Notes, 'none') = 'none'";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select c from ShopCustomer c where coalesce(c.Notes, 'none') = 'none'
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that carries the user's e-mail address; it was ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name and ID, knowledge cutoff); only the model name and ID were used, to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run, as the rules require; the translation is written from knowledge of NHibernate 5.7.0 and is untested.",
    "The static class holding the query method is named FindResultQuery, because C# does not allow a member to have the name of its enclosing type; the method keeps the name FindResult.",
    "The JPA @IdClass composite keys are mapped as NHibernate <composite-id> with <key-property> elements directly on the entity; the entities ShopOrder, ShopOrderLine and ShopOrderLineAllocation override Equals and GetHashCode over their key properties.",
    "The nested id classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are kept as plain nested classes with public properties to preserve their names; the mapping does not reference them.",
    "No [Serializable] attribute is put on the entities or id classes because entity classes must carry no attributes; NHibernate at most logs a warning about this.",
    "Java Integer fields that back NOT NULL columns or primary keys are translated to int; ShopDepartment.ParentDepartmentId (nullable column) is int?. BigDecimal becomes decimal, LocalDateTime becomes DateTime (sent as DATETIME2 by the MsSql2012 dialect), boolean becomes bool.",
    "Non-nullable string properties are initialised with null! to satisfy nullable reference types; nullable columns map to string?.",
    "ShopProduct.Sku is mapped as AnsiString(32) because the column is VARCHAR(32); all other strings are mapped as String (NVARCHAR).",
    "The schema is written unquoted as schema=\"{{schema}}\" on every class element, as the input writes it in @Table; the real schema name is assumed to be a regular identifier that needs no quoting. Table and column names are quoted with backticks, which the dialect renders as [..].",
    "ShopCustomer.CustomerId uses the identity generator; all other keys use the assigned generator, matching the absence of @GeneratedValue in the input.",
    "NHibernate inlines the HQL literal 'none' as a VARCHAR literal, while EclipseLink may bind it as an NVARCHAR parameter; under SQL_Latin1_General_CP1_CI_AS the comparison with COALESCE(Notes, 'none') (NVARCHAR) is assumed to return the same rows in both cases (case-insensitive, trailing spaces ignored, NULL Notes matched).",
    "The entity classes stay lazy (the NHibernate default); all mapped properties are public virtual and no associations are mapped, since the input maps foreign keys as plain scalar columns."
  ]
}
```