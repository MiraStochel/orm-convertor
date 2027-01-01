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

    public override bool Equals(object? obj) =>
        obj is ShopOrder other && CompanyId == other.CompanyId && OrderId == other.OrderId;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId);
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

    public override bool Equals(object? obj) =>
        obj is ShopOrderLine other
        && CompanyId == other.CompanyId
        && OrderId == other.OrderId
        && LineNumber == other.LineNumber;

    public override int GetHashCode() => HashCode.Combine(CompanyId, OrderId, LineNumber);
}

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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <class name="Shop.ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" not-null="true" length="100" />
    <property name="Notes" column="Notes" length="400" />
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
    <property name="Description" column="Description" not-null="true" length="200" />
    <property name="Quantity" column="Quantity" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="4" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" />
      <key-property name="OrderId" column="OrderId" />
      <key-property name="LineNumber" column="LineNumber" />
      <key-property name="AllocationId" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" not-null="true" />
    <property name="Notes" column="Notes" length="400" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" not-null="true" length="100" />
    <property name="Sku" column="Sku" not-null="true" length="32" />
    <property name="UnitPrice" column="UnitPrice" not-null="true" precision="18" scale="4" />
    <property name="IsDiscontinued" column="IsDiscontinued" not-null="true" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" />
    <property name="Name" column="Name" not-null="true" length="100" />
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

FILE: FindResult.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session)
    {
        const string hql = "from ShopOrderLine as ol order by ol.ProductId asc, ol.Quantity desc";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
from ShopOrderLine as ol order by ol.ProductId asc, ol.Quantity desc
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input holds six entity classes and one SQL query (FindResult.sql). The entity classes are translated to one file Shop.cs and all six are mapped in one Shop.hbm.xml; every mapping carries schema=\"{{schema}}\".",
    "Entity properties are kept as scalar properties exactly as the input declares them, including the foreign-key columns (CustomerId, ParentDepartmentId, FromProductId, ToProductId). No many-to-one or one-to-many associations are mapped, since the input has none.",
    "Composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use composite-id with mapped=\"true\", so the entity class is its own identifier. Each of these classes therefore overrides Equals and GetHashCode over its key properties. This is an addition to the input that the mapping requires.",
    "Non-nullable reference properties are initialised to null! to avoid nullable warnings; nullable ones (Notes, and the nullable reference types) are declared string?. The int? ParentDepartmentId keeps its nullable type, and NHibernate infers the mapping type from the property type.",
    "Identity generation: ShopCustomer.CustomerId uses the identity generator. ShopProduct, ShopDepartment and ShopProductLink use assigned, because their keys are not IDENTITY in the database. Composite keys are assigned.",
    "decimal properties carry precision=18 and scale=4 to match DECIMAL(18,4). Column lengths are taken from the NVARCHAR/VARCHAR sizes. These attributes affect only DDL and do not change reads.",
    "The source method is named FindResult and the source query is a raw SQL text; it is translated to HQL, since the result is whole ShopOrderLine entities and HQL reads them directly. Because a C# member may not have the same name as its enclosing type (CS0542), the static class is named FindResultQuery and the method is FindResult(ISession session). The method has no parameters beyond the session, as the task requires.",
    "The HQL uses the unqualified entity name ShopOrderLine, which relies on NHibernate's default auto-import of the mapped class (Shop.ShopOrderLine). The HQL has the same ordering as the source: ProductId ascending, then Quantity descending.",
    "The source ORDER BY has no tie-breaker. Rows with equal ProductId and Quantity have no guaranteed order in SQL Server, and neither the source nor the translation adds one, so the comparison of row order can differ for such ties. I chose not to add a tie-breaker, because that would change the order the source returns.",
    "No SQL file of role SqlQuery is produced, because the query is written in HQL and no native SQL is used.",
    "The mapping document omits the assembly attribute, as the task requires. The caller's build is assumed to supply the assembly name, and the class names are written as the fully qualified names Shop.<ClassName>.",
    "No reserved-word quoting is applied, since hbm2ddl.keywords is none and none of the table, column or property names used here is a SQL Server reserved word."
  ]
}
```