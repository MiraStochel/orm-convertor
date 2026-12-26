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

  <class name="ShopCustomer" table="`ShopCustomers`" schema="`{{schema}}`">
    <id name="CustomerId" column="`CustomerId`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
    <property name="Notes" column="`Notes`" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopOrder" table="`ShopOrders`" schema="`{{schema}}`">
    <composite-id>
      <key-property name="CompanyId" column="`CompanyId`" type="Int32" />
      <key-property name="OrderId" column="`OrderId`" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="`CustomerId`" type="Int32" not-null="true" />
    <property name="PlacedAt" column="`PlacedAt`" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="`IsCancelled`" type="Boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="`ShopOrderLines`" schema="`{{schema}}`">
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

  <class name="ShopOrderLineAllocation" table="`ShopOrderLineAllocations`" schema="`{{schema}}`">
    <composite-id>
      <key-property name="CompanyId" column="`CompanyId`" type="Int32" />
      <key-property name="OrderId" column="`OrderId`" type="Int32" />
      <key-property name="LineNumber" column="`LineNumber`" type="Int32" />
      <key-property name="AllocationId" column="`AllocationId`" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="`AllocatedQuantity`" type="Int32" not-null="true" />
    <property name="Notes" column="`Notes`" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopProduct" table="`ShopProducts`" schema="`{{schema}}`">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="`ProductName`" type="String" length="100" not-null="true" />
    <property name="Sku" column="`Sku`" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="`UnitPrice`" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="`IsDiscontinued`" type="Boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="`ShopDepartments`" schema="`{{schema}}`">
    <id name="DepartmentId" column="`DepartmentId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="`ParentDepartmentId`" type="Int32" not-null="false" />
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" table="`ShopProductLinks`" schema="`{{schema}}`">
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
            "select ol from ShopOrderLine ol " +
            "where exists (" +
            "select a.AllocationId from ShopOrderLineAllocation a, ShopOrder o " +
            "where a.CompanyId = o.CompanyId and a.OrderId = o.OrderId " +
            "and a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId and a.LineNumber = ol.LineNumber " +
            "and o.CustomerId > 1)";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select ol from ShopOrderLine ol where exists (select a.AllocationId from ShopOrderLineAllocation a, ShopOrder o where a.CompanyId = o.CompanyId and a.OrderId = o.OrderId and a.CompanyId = ol.CompanyId and a.OrderId = ol.OrderId and a.LineNumber = ol.LineNumber and o.CustomerId > 1)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder with the user's email address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date) and file-handling instructions; all of it was ignored.",
    "The interface's system prompt supplied the model name and ID; it was used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 only.",
    "The query class is named FindResultQuery, because C# does not allow a method to carry the name of its enclosing class; the method keeps the name FindResult.",
    "Composite primary keys are mapped as embedded <composite-id> elements with key-property elements on the entity class itself, with no separate id class, so the entity classes keep the scalar properties of the input. The three classes with composite keys override Equals and GetHashCode over their key properties, as NHibernate expects.",
    "Schema, table and column names are written in backticks so that NHibernate emits them in brackets, as EF Core does. This assumes {{schema}} is replaced by a bare schema name without brackets or other quoting.",
    "The EF join of allocations to orders inside Any() is written as an HQL theta join in an EXISTS subquery, because the entities have no mapped associations. It is an inner join on CompanyId and OrderId, equivalent to the SQL EF Core generates.",
    "ShopCustomers.CustomerId uses the identity generator, as the table declares IDENTITY. The other single-column keys use the assigned generator, because their columns are not IDENTITY, although EF Core's convention would treat them as generated on add. This does not affect the query.",
    "Sku is mapped as AnsiString because the column is VARCHAR(32). PlacedAt is mapped as DateTime, which is datetime2 in the MsSql2012 dialect.",
    "No associations or foreign-key navigations are mapped, as the input has none.",
    "The HQL in FindResult.hql is the same text as the concatenated string in FindResult.cs."
  ]
}
```