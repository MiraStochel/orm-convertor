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

  <class name="ShopCustomer" schema="{{schema}}" table="ShopCustomers">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopOrder" schema="{{schema}}" table="ShopOrders">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" schema="{{schema}}" table="ShopOrderLines">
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

  <class name="ShopOrderLineAllocation" schema="{{schema}}" table="ShopOrderLineAllocations">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopProduct" schema="{{schema}}" table="ShopProducts">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" schema="{{schema}}" table="ShopDepartments">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" not-null="false" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" schema="{{schema}}" table="ShopProductLinks">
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
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session, IEnumerable<int> ids)
    {
        const string hql = """
            select o.CompanyId, o.OrderId, cast(count(*) as integer)
            from ShopOrder o, ShopOrderLine ol
            where ol.CompanyId = o.CompanyId
              and ol.OrderId = o.OrderId
              and ol.ProductId in (:ids)
            group by o.CompanyId, o.OrderId
            """;

        List<int?> values = ids is null
            ? new List<int?>()
            : ids.Select(id => (int?)id).ToList();

        // An empty list would render "in ()", which is invalid T-SQL. Dapper renders an
        // empty list as a predicate that matches nothing; "ProductId in (NULL)" does the same.
        if (values.Count == 0)
        {
            values.Add(null);
        }

        return session.CreateQuery(hql)
            .SetParameterList("ids", values, NHibernateUtil.Int32);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
select o.CompanyId, o.OrderId, cast(count(*) as integer)
from ShopOrder o, ShopOrderLine ol
where ol.CompanyId = o.CompanyId
  and ol.OrderId = o.OrderId
  and ol.ProductId in (:ids)
group by o.CompanyId, o.OrderId
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface automatically attached a context item with the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface's system prompt supplied an environment description (working directory, platform, shell, OS version, current date, model name and ID); only the model name and ID were used, for the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate 5.7.0 only.",
    "HQL has no common table expressions, so the CTE is folded into one grouped query: ShopOrder joined to ShopOrderLine (theta join) on CompanyId and OrderId, filtered by ProductId, grouped by the order key. Because (CompanyId, OrderId) is the primary key of ShopOrders, this returns the same rows as joining the orders to the pre-aggregated CTE.",
    "COUNT(*) is INT in T-SQL and Dapper returns it as Int32, whereas HQL count(*) is Int64; the HQL therefore uses cast(count(*) as integer) so that Lines comes back as Int32.",
    "The parameter ids is declared as IEnumerable<int> so that the caller can pass a List<int>, an int[] or any other sequence of integers.",
    "Dapper expands an empty list into a predicate that matches no row. NHibernate would render 'in ()', which is invalid T-SQL, so for an empty (or null) ids the method binds a single NULL element; 'ProductId in (NULL)' also matches no row.",
    "The tables with composite primary keys (ShopOrders, ShopOrderLines, ShopOrderLineAllocations) are mapped with an embedded <composite-id> of key-property elements and no separate key class, so the property names of the input stay unchanged and can be used directly in HQL. These three classes override Equals and GetHashCode over their key properties, as NHibernate expects for composite identifiers.",
    "No associations are mapped; foreign key columns stay scalar properties, as in the Dapper classes.",
    "ShopCustomers.CustomerId uses the generator 'identity' (IDENTITY column); every other key uses 'assigned'. Sku is mapped as AnsiString (VARCHAR), PlacedAt as DateTime (datetime2 under the MsSql2012 dialect).",
    "Schema, table and column names are written unquoted, as in the source SQL; '{{schema}}' is written in the schema attribute of every class element and is assumed to be replaced by an identifier that is valid without quoting.",
    "Non-nullable string properties are initialised with null! only to avoid nullable-reference warnings; this does not change behaviour.",
    "The query class is named FindResultQuery; the method is FindResult, and the HQL text in FindResult.cs is identical to FindResult.hql.",
    "Rows come back as object[] in the order CompanyId, OrderId, Lines; no ordering is applied because row order is not compared."
  ]
}
```