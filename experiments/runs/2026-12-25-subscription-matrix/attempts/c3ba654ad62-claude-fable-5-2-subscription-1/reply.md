FILE: Shop.cs | CSharpEntity
```csharp
using System;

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
    public virtual string Description { get; set; } = string.Empty;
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="`CustomerId`" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
    <property name="Notes" column="`Notes`" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="`CompanyId`" type="Int32" />
      <key-property name="OrderId" column="`OrderId`" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="`CustomerId`" type="Int32" not-null="true" />
    <property name="PlacedAt" column="`PlacedAt`" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="`IsCancelled`" type="Boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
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

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="`CompanyId`" type="Int32" />
      <key-property name="OrderId" column="`OrderId`" type="Int32" />
      <key-property name="LineNumber" column="`LineNumber`" type="Int32" />
      <key-property name="AllocationId" column="`AllocationId`" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="`AllocatedQuantity`" type="Int32" not-null="true" />
    <property name="Notes" column="`Notes`" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="`ProductName`" type="String" length="100" not-null="true" />
    <property name="Sku" column="`Sku`" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="`UnitPrice`" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="`IsDiscontinued`" type="Boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="`DepartmentId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="`ParentDepartmentId`" type="Int32" not-null="false" />
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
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
        const string hql = "select distinct ol.ProductId from ShopOrderLine ol";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select distinct ol.ProductId from ShopOrderLine ol
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and not used in the translation.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "The static class holding the query method is named FindResultQuery, because C# forbids a member with the same name as its enclosing type; the method itself is named FindResult.",
    "The HQL select clause has a single item, so NHibernate returns each row as the scalar ProductId value (Int32) rather than as an object[] of length one; the caller is assumed to handle a one-column projection.",
    "The foreign-key columns are mapped as plain scalar properties, as in the Dapper classes, with no many-to-one associations or collections, so the property names of the input are kept.",
    "Tables with a composite primary key are mapped with <composite-id> and <key-property> elements on the entity itself, with no separate identifier class; those entities override Equals and GetHashCode over their key properties, as NHibernate expects.",
    "ShopCustomers.CustomerId uses the identity generator because the column is IDENTITY; all other single-column keys use the assigned generator.",
    "All column names are quoted with backticks (rendered as [..] by the dialect) because keyword auto-quoting is off; the table names and the schema placeholder {{schema}} are unquoted, as in the source SQL.",
    "Non-nullable string properties are initialised to string.Empty only to satisfy nullable reference types; this does not affect the mapping or the query results.",
    "All seven entity classes are kept in the single file Shop.cs, mirroring the input, and are mapped in the single document Shop.hbm.xml."
  ]
}
```