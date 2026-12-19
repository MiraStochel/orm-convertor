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

    public class CustomerOrderId
    {
        public virtual int CompanyId { get; set; }
        public virtual int OrderId { get; set; }

        public CustomerOrderId()
        {
        }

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

    public class OrderLineId
    {
        public virtual int CompanyId { get; set; }
        public virtual int OrderId { get; set; }
        public virtual int LineNumber { get; set; }

        public OrderLineId()
        {
        }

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

    public class OrderLineAllocationId
    {
        public virtual int CompanyId { get; set; }
        public virtual int OrderId { get; set; }
        public virtual int LineNumber { get; set; }
        public virtual int AllocationId { get; set; }

        public OrderLineAllocationId()
        {
        }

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id class="Shop.ShopOrder+CustomerOrderId" mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id class="Shop.ShopOrderLine+OrderLineId" mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
    </composite-id>
    <property name="ProductId" column="ProductId" not-null="true" />
    <property name="Description" column="Description" not-null="true" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id class="Shop.ShopOrderLineAllocation+OrderLineAllocationId" mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" not-null="true" />
    <property name="ToProductId" column="ToProductId" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindAverageInAProjection.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindAverageInAProjectionQuery
{
    private const string Sql = """
        SELECT ol.ProductId AS ProductId,
               CAST(AVG(ol.Quantity) AS int) AS AverageQuantity,
               CAST(AVG(ol.UnitPrice) AS numeric(38, 6)) AS AveragePrice
        FROM {{schema}}.ShopOrderLines AS ol
        GROUP BY ol.ProductId
        """;

    public static IQuery FindAverageInAProjection(ISession session)
    {
        return session.CreateSQLQuery(Sql);
    }
}
```

FILE: FindAverageInAProjection.sql | SqlQuery
```sql
SELECT ol.ProductId AS ProductId,
       CAST(AVG(ol.Quantity) AS int) AS AverageQuantity,
       CAST(AVG(ol.UnitPrice) AS numeric(38, 6)) AS AveragePrice
FROM {{schema}}.ShopOrderLines AS ol
GROUP BY ol.ProductId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindAverageInAProjection is written as native T-SQL (session.CreateSQLQuery) and not as HQL or LINQ. NHibernate's HQL/LINQ cast has no precision, so cast to BigDecimal(38,6) would become decimal(19,5) and change AveragePrice. The SQL reproduces the cast to numeric(38,6); the average of the int column Quantity is cast to int, as in the source.",
    "Rows of FindAverageInAProjection are returned as object[] in the column order ProductId, AverageQuantity, AveragePrice, with no AddScalar, so the caller reads them by position.",
    "The C# class holding FindAverageInAProjection is named FindAverageInAProjectionQuery, because C# does not allow a member with the same name as its enclosing type. The method name is kept.",
    "The SQL text is embedded in the C# file as a raw string and also given as FindAverageInAProjection.sql; the C# code does not read the file at run time.",
    "No HQL file is produced, since the only query is native SQL.",
    "Composite keys use the JPA IdClass pattern: a nested identifier class (ShopOrder.CustomerOrderId, ShopOrderLine.OrderLineId, ShopOrderLineAllocation.OrderLineAllocationId) is referenced by composite-id with mapped=\"true\", and the entity carries the key properties too. The class attribute uses the nested-type form Shop.ShopOrder+CustomerOrderId, etc.",
    "Entity classes carry Equals and GetHashCode on the nested identifier classes, matching the Java equals and hashCode.",
    "The mapping file has no assembly attribute, as the rules require. Class names are unqualified and resolved by the caller's build; I assumed NHibernate finds the types in the calling assembly without it.",
    "Column nullability follows the Java annotations: nullable=false gives non-nullable C# types and not-null=\"true\"; columns without it, Notes and ParentDepartmentId, are nullable (string?, int?). Id properties are int.",
    "ShopCustomer.CustomerId uses the identity generator, as the Java IDENTITY strategy does. The other entities use the assigned generator, since the Java code has no generation strategy for them.",
    "Java LocalDateTime maps to the C# DateTime and to NHibernate's default DateTime type, which reads from SQL Server datetime or datetime2 values in the same way.",
    "Decimal properties have no explicit precision or scale in the mapping; they affect only writes and schema generation, not the reads compared here.",
    "All entity properties are public virtual, as required. Strings that are non-nullable in Java are initialised with null! to satisfy nullable reference types.",
    "The schema placeholder {{schema}} is written as the schema attribute on each class element and in the SQL text."
  ]
}
```