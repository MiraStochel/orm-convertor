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
}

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

  <class name="ShopCustomer" schema="`{{schema}}`" table="`ShopCustomers`">
    <id name="CustomerId" column="`CustomerId`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
    <property name="Notes" column="`Notes`" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopOrder" schema="`{{schema}}`" table="`ShopOrders`">
    <composite-id>
      <key-property name="CompanyId" column="`CompanyId`" type="Int32" />
      <key-property name="OrderId" column="`OrderId`" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="`CustomerId`" type="Int32" not-null="true" />
    <property name="PlacedAt" column="`PlacedAt`" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="`IsCancelled`" type="Boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" schema="`{{schema}}`" table="`ShopOrderLines`">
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

  <class name="ShopOrderLineAllocation" schema="`{{schema}}`" table="`ShopOrderLineAllocations`">
    <composite-id>
      <key-property name="CompanyId" column="`CompanyId`" type="Int32" />
      <key-property name="OrderId" column="`OrderId`" type="Int32" />
      <key-property name="LineNumber" column="`LineNumber`" type="Int32" />
      <key-property name="AllocationId" column="`AllocationId`" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="`AllocatedQuantity`" type="Int32" not-null="true" />
    <property name="Notes" column="`Notes`" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopProduct" schema="`{{schema}}`" table="`ShopProducts`">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="`ProductName`" type="String" length="100" not-null="true" />
    <property name="Sku" column="`Sku`" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="`UnitPrice`" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="`IsDiscontinued`" type="Boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" schema="`{{schema}}`" table="`ShopDepartments`">
    <id name="DepartmentId" column="`DepartmentId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="`ParentDepartmentId`" type="Int32" not-null="false" />
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" schema="`{{schema}}`" table="`ShopProductLinks`">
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
    "The interface attached a system reminder with the user's account e-mail address; it was ignored and is not used in the answer.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date); it was ignored and is not used in the answer."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 alone.",
    "The schema, table and column names are written with NHibernate backtick quoting (schema=\"`{{schema}}`\"), so that the MsSql dialect renders them in square brackets as EF Core does; this assumes {{schema}} is replaced with the bare, unbracketed schema name.",
    "The static class holding the query method is named FindResultQuery, because a C# member cannot have the name of its enclosing type; the method keeps the name FindResult.",
    "The source predicate (c.Notes ?? \"none\") == \"none\" is translated by EF Core to COALESCE([Notes], N'none') = N'none'; the HQL coalesce(c.Notes, 'none') = 'none' is evaluated by the server in the same way (the varchar literal is implicitly converted to nvarchar, and the column collation SQL_Latin1_General_CP1_CI_AS applies), so it returns the same rows: those where Notes is NULL or equals 'none' case-insensitively, ignoring trailing spaces.",
    "ShopCustomer.CustomerId is mapped with the generator 'identity' because the column is IDENTITY; the other single-column keys are not IDENTITY in the given DDL and are mapped with the generator 'assigned', although EF Core's convention would mark them as value-generated on add. This is irrelevant for the read-only query.",
    "Entities with a composite key are mapped with <composite-id> and key-property elements directly on the entity class, without a separate id class, and override Equals/GetHashCode over the key properties, as NHibernate expects for embedded composite ids.",
    "The input has no navigation properties, so no associations are mapped; foreign key columns are mapped as plain scalar properties.",
    "Non-nullable string properties are initialised with null! only to avoid nullable-reference warnings; the property types are those of the input.",
    "ShopProduct.Sku is mapped as AnsiString because the column is VARCHAR(32); the decimal columns are mapped with precision 18 and scale 4; PlacedAt uses the NHibernate DateTime type, which is datetime2 under the MsSql2012 dialect.",
    "All entity classes are kept in one file Shop.cs, as in the input, and all mappings are in one document Shop.hbm.xml without an assembly attribute."
  ]
}
```