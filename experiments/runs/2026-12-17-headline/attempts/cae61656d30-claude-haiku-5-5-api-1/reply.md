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
namespace Shop;

public class ShopOrder
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int CustomerId { get; set; }

    public virtual DateTime PlacedAt { get; set; }

    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj) =>
        obj is ShopOrder other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
}
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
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

    public override bool Equals(object? obj) =>
        obj is ShopOrderLine other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int LineNumber { get; set; }

    public virtual int AllocationId { get; set; }

    public virtual int AllocatedQuantity { get; set; }

    public virtual string? Notes { get; set; }

    public override bool Equals(object? obj) =>
        obj is ShopOrderLineAllocation other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber
        && AllocationId == other.AllocationId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" not-null="true" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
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
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" />
    <property name="Sku" column="Sku" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" not-null="true" />
    <property name="ToProductId" column="ToProductId" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindSetOperationChain.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Type;

namespace Shop;

public static class FindSetOperationChainQuery
{
    private const string Sql = """
        SELECT ol.Description AS [Text] FROM {{schema}}.ShopOrderLines ol WHERE ol.Quantity > 5
        UNION
        SELECT p.ProductName AS [Text] FROM {{schema}}.ShopProducts p WHERE p.UnitPrice > 100
        EXCEPT
        SELECT p.ProductName AS [Text] FROM {{schema}}.ShopProducts p WHERE p.UnitPrice < 20
        """;

    public static IQuery FindSetOperationChain(ISession session)
    {
        return session.CreateSQLQuery(Sql).AddScalar("Text", NHibernateUtil.String);
    }
}
```

FILE: FindSetOperationChain.sql | SqlQuery
```sql
SELECT ol.Description AS [Text] FROM {{schema}}.ShopOrderLines ol WHERE ol.Quantity > 5
UNION
SELECT p.ProductName AS [Text] FROM {{schema}}.ShopProducts p WHERE p.UnitPrice > 100
EXCEPT
SELECT p.ProductName AS [Text] FROM {{schema}}.ShopProducts p WHERE p.UnitPrice < 20
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "NHibernate HQL does not support UNION/EXCEPT, so FindSetOperationChain is written as native T-SQL (session.CreateSQLQuery) with the same set operations, evaluated left to right as in the JPQL.",
    "The C# method for FindSetOperationChain is in class FindSetOperationChainQuery, because a member cannot have the same name as its enclosing type; the method name is FindSetOperationChain as required.",
    "The single selected column is returned by NHibernate as one scalar per row, not wrapped in an object array as the projection rule describes for HQL; the caller is assumed to read the scalar value.",
    "Description and ProductName are assumed to be nvarchar-type columns, since text/ntext cannot be used with UNION or EXCEPT in SQL Server.",
    "The SQL is kept both as a constant in the C# file (the one executed) and as a separate .sql file; the alias Text is bracketed as [Text].",
    "The IdClass composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are translated as mapped composite identifiers (composite-id mapped=\"true\") on the entity itself, with the key properties mapped as key-property; the nested CustomerOrderId, OrderLineId and OrderLineAllocationId classes are therefore not carried over.",
    "Because the composite identifiers are mapped on the entity, the three entities with composite keys override Equals and GetHashCode over their key properties.",
    "ShopCustomer uses the identity generator; ShopProduct, ShopDepartment and ShopProductLink use the assigned generator, as the input has no GeneratedValue for them. The composite-key entities use the assigned key properties.",
    "Java Integer keys and not-null Integer columns are mapped as int; the nullable ParentDepartmentId is int?, and nullable Notes columns are string?.",
    "Java LocalDateTime maps to DateTime, BigDecimal to decimal and boolean to bool, all with NHibernate's default column types; the actual column types of the existing tables are not known to me.",
    "Non-nullable string properties are initialised with null! to satisfy nullable reference types without changing the mapping.",
    "The mapping is one file, Shop.hbm.xml, with no assembly attribute on the root element; entity class names are qualified with the namespace Shop.",
    "The schema placeholder {{schema}} is written in every table annotation (schema attribute) and in the SQL text, as required."
  ]
}
```