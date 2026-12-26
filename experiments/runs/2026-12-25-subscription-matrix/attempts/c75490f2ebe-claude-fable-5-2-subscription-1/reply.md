FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual string Name { get; set; } = string.Empty;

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

        var other = obj as ShopOrder;
        if (other is null)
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

    public virtual string Description { get; set; } = string.Empty;

    public virtual int Quantity { get; set; }

    public virtual decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        var other = obj as ShopOrderLine;
        if (other is null)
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

        var other = obj as ShopOrderLineAllocation;
        if (other is null)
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

    public virtual string ProductName { get; set; } = string.Empty;

    public virtual string Sku { get; set; } = string.Empty;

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

    public virtual string Name { get; set; } = string.Empty;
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

  <class name="ShopProduct" table="`ShopProducts`" schema="{{schema}}">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="`ProductName`" type="String" length="100" not-null="true" />
    <property name="Sku" column="`Sku`" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="`UnitPrice`" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="`IsDiscontinued`" type="Boolean" not-null="true" />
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
        const string hql =
            "select ol.LineNumber as LineNumber, " +
            "case when exists (" +
            "select a.AllocationId from ShopOrderLineAllocation a " +
            "where a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId and a.LineNumber = ol.LineNumber" +
            ") then 1 else 0 end as IsAllocated " +
            "from ShopOrderLine ol " +
            "where ol.Quantity > 1";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select ol.LineNumber as LineNumber, case when exists (select a.AllocationId from ShopOrderLineAllocation a where a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId and a.LineNumber = ol.LineNumber) then 1 else 0 end as IsAllocated from ShopOrderLine ol where ol.Quantity > 1
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface that carries the user's e-mail address: ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date): ignored and not used in the translation.",
    "The system prompt's statement of the model name and ID: used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 and is untested.",
    "The JPA @IdClass composite keys are mapped as NHibernate embedded composite ids (<composite-id> with <key-property> elements and no separate id class). The key properties stay on the entity under their original names, so the HQL paths ol.CompanyId, ol.OrderId and ol.LineNumber are unchanged. The nested Java id classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are therefore not translated into separate C# classes; their equals/hashCode logic is carried by Equals/GetHashCode overrides on the entities themselves.",
    "Java Integer id and non-null columns are mapped to C# int; the nullable column ParentDepartmentId is mapped to int?; nullable NVARCHAR columns are mapped to string?; BigDecimal to decimal; LocalDateTime to DateTime (NHibernate type DateTime, sent as datetime2 by the MsSql2012 dialect).",
    "ShopCustomers.CustomerId uses the generator 'identity' (GenerationType.IDENTITY); every other key uses 'assigned'.",
    "ShopProducts.Sku (VARCHAR) is mapped with the type AnsiString so that parameters are sent as varchar; this does not affect the given query.",
    "Table and column names are quoted with backticks (emitted as [..] by the dialect) because hbm2ddl.keywords is 'none'. The schema is written unquoted as {{schema}}, as in the input, on the assumption that the real schema name is a regular identifier.",
    "The query FindResult is kept as HQL with the same structure as the JPQL. The CASE expression returns the integer literals 1 and 0, so IsAllocated comes back as Int32 and each row is an object[] { LineNumber (int), IsAllocated (int) }. The select aliases LineNumber and IsAllocated are kept from the source.",
    "The static class that holds the method FindResult is named FindResultQuery, because a C# class cannot contain a member with its own name.",
    "All mappings are in a single document, Shop.hbm.xml, with namespace=\"Shop\" and no assembly attribute; the classes keep NHibernate's default lazy proxies, so every public member is virtual."
  ]
}
```