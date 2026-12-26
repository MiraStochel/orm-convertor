FILE: ShopCustomer.cs | CSharpEntity
```csharp
using System;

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

    public virtual string Description { get; set; } = string.Empty;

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

    public class OrderLineId
    {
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
using System;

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
using System;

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
using System;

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" schema="{{schema}}">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" />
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
    <property name="Notes" column="Notes" type="String" length="400" />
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

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" />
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
    public static IQuery FindResult(ISession session)
    {
        const string sql =
            "SELECT ol.[Description] AS [Text] " +
            "FROM {{schema}}.[ShopOrderLines] ol " +
            "WHERE ol.[Quantity] > 5 " +
            "UNION " +
            "(SELECT p.[ProductName] AS [Text] " +
            "FROM {{schema}}.[ShopProducts] p " +
            "WHERE p.[UnitPrice] > 100) " +
            "EXCEPT " +
            "(SELECT p.[ProductName] AS [Text] " +
            "FROM {{schema}}.[ShopProducts] p " +
            "WHERE p.[UnitPrice] < 20)";

        return session.CreateSQLQuery(sql)
            .AddScalar("Text", NHibernateUtil.String);
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT ol.[Description] AS [Text]
FROM {{schema}}.[ShopOrderLines] ol
WHERE ol.[Quantity] > 5
UNION
(SELECT p.[ProductName] AS [Text]
FROM {{schema}}.[ShopProducts] p
WHERE p.[UnitPrice] > 100)
EXCEPT
(SELECT p.[ProductName] AS [Text]
FROM {{schema}}.[ShopProducts] p
WHERE p.[UnitPrice] < 20)
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and is not used anywhere in the translation.",
    "The interface's system prompt supplied environment details (working directory, platform, shell, OS version, current date) and the model name and ID; only the model name and ID were used, for the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EclipseLink 5.0.0 and NHibernate 5.7.0 only.",
    "HQL and the NHibernate LINQ provider have no UNION or EXCEPT, so FindResult is written as native SQL through session.CreateSQLQuery, with the statement also given in FindResult.sql; there is therefore no HqlQuery file.",
    "EclipseLink parses the set operators as a flat list on the first select and emits 'SELECT A UNION (SELECT B) EXCEPT (SELECT C)'. T-SQL evaluates UNION and EXCEPT left to right with equal precedence, so the result is (A UNION B) EXCEPT C; the native SQL uses the same shape.",
    "UNION and EXCEPT remove duplicates under the column collation (case-insensitive, trailing spaces ignored). Which of several collation-equal spellings survives is decided by SQL Server in both the source and the translation and cannot be controlled.",
    "The numeric literals 5, 100 and 20 are written inline in the SQL; EclipseLink may bind them as parameters, which does not change the rows.",
    "The native query declares one scalar, 'Text' (NHibernateUtil.String). As with an HQL select of a single item, NHibernate returns each row as that single value rather than as an object[] of length one; the caller is assumed to handle this as it would for a single-column HQL projection.",
    "The query class is named FindResultQuery, because a C# class cannot contain a method with its own name; the method is FindResult(ISession session).",
    "The schema placeholder is written unquoted ({{schema}}.[Table]) in the SQL and as schema=\"{{schema}}\" in the mapping, as the source @Table annotations write it; the real schema name is assumed to be a regular identifier.",
    "The JPA @IdClass entities are mapped with <composite-id> and <key-property> directly on the entity, without a separate identifier class; these entities override Equals and GetHashCode over their key properties, as NHibernate expects.",
    "The Java id classes (CustomerOrderId, OrderLineId, OrderLineAllocationId) are kept as nested plain C# classes to preserve the names, but are not referenced by the mapping.",
    "Java Integer on NOT NULL columns and key columns is translated to int; ParentDepartmentId (nullable column) to int?; BigDecimal to decimal; LocalDateTime to DateTime; boolean to bool; String to string (string? for nullable columns).",
    "ShopCustomer.CustomerId uses the 'identity' generator; all other identifiers are 'assigned'.",
    "Sku (VARCHAR(32)) is mapped as AnsiString; all other strings as String (NVARCHAR).",
    "All entities are mapped in a single document, Shop.hbm.xml, with namespace=\"Shop\" and no assembly attribute.",
    "No column or table name used is a T-SQL reserved word, so the mapping does not quote identifiers."
  ]
}
```