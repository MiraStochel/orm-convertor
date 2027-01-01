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

FILE: ShopOrderKey.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderKey
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }

    public override bool Equals(object? obj) =>
        obj is ShopOrderKey other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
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
}
```

FILE: ShopOrderLineKey.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineKey
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }

    public override bool Equals(object? obj) =>
        obj is ShopOrderLineKey other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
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
}
```

FILE: ShopOrderLineAllocationKey.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopOrderLineAllocationKey
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int AllocationId { get; set; }

    public override bool Equals(object? obj) =>
        obj is ShopOrderLineAllocationKey other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber
        && AllocationId == other.AllocationId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id class="ShopOrderKey" mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id class="ShopOrderLineKey" mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="4" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id class="ShopOrderLineAllocationKey" mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="int" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="int" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQueries
{
    private const string hql = "select p.ProductName, ol.Description from ShopProduct p left join ShopOrderLine ol with ol.ProductId = p.ProductId and ol.UnitPrice < p.UnitPrice";

    public static IQuery FindResult(ISession session)
    {
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```text
select p.ProductName, ol.Description from ShopProduct p left join ShopOrderLine ol with ol.ProductId = p.ProductId and ol.UnitPrice < p.UnitPrice
```

REPORT:

```json
{
  "model": "Claude, large language model by Anthropic (exact model name and version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each input entity is mapped to a C# entity class with the same name and the same property names; the Java field names are used as C# property names, as the task asks to keep names.",
    "EclipseLink @IdClass composite keys are translated to separate key classes (ShopOrderKey, ShopOrderLineKey, ShopOrderLineAllocationKey) that override Equals and GetHashCode; the entities carry the key properties themselves and the mapping uses composite-id with class and mapped=\"true\". Key classes are emitted with role CSharpEntity.",
    "The input has no associations (no foreign-key relationships are mapped as references), so the translation maps scalar properties only; the foreign-key columns stay plain int properties, as in the input.",
    "ShopCustomer.CustomerId is an IDENTITY column and uses generator class identity; the other primary keys are assigned by the application and use generator class assigned.",
    "Java Integer maps to C# int, and for the nullable columns ParentDepartmentId and Notes the C# types are int? and string? respectively; the Java model marked Name, Description, Sku and ProductName as non-null, so those C# string properties are non-nullable with null! initialisers.",
    "Java BigDecimal maps to C# decimal with precision 18 and scale 4 as in the database; Java LocalDateTime maps to C# DateTime with the default NHibernate DateTime type; the DATETIME2(3) column is read by the default type and the translation assumes that reading it yields the same values.",
    "Sku is a VARCHAR column, so it is mapped with type AnsiString to match the database column type; the other strings are NVARCHAR and use the default string type.",
    "The JPQL query FindResult is translated to HQL. The ad hoc join with ON is written with the HQL WITH keyword, because the WITH form of ad hoc entity joins is the one I am confident NHibernate's HQL grammar accepts; the join condition is kept exactly as in the input.",
    "The query projects two fields without aliases, so each row is an object array of ProductName and Description; the left join yields a null Description when no order line matches, and that null is returned as in the source.",
    "The HQL text is embedded as a private constant in the C# query file and is also written to FindResult.hql, so both carry the same text.",
    "The C# static class holding the method FindResult is named FindResultQueries, because a member may not carry the same name as its enclosing type.",
    "The mapping is one document, Shop.hbm.xml, with namespace Shop and without an assembly attribute; class names resolve through that namespace, and the schema {{schema}} is written on every class element.",
    "The input's nested key classes (ShopOrder.CustomerOrderId and the others) are not copied as nested classes; their role is taken by the separate key classes described above.",
    "The input's classes ShopProduct, ShopDepartment, ShopProductLink and the other tables are all mapped, because the task asks for every table of the input to be mapped, although only the FindResult query uses ShopProduct and ShopOrderLine.",
    "No session factory, configuration or connection string is written, as required; the caller's hbm2ddl and dialect settings are not reflected in the files."
  ]
}
```