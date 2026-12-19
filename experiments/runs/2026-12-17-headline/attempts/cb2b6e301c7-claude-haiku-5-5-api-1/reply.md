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
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" type="string" not-null="true">
      <column name="Name" length="100" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" type="int" not-null="true">
      <column name="CustomerId" />
    </property>
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" sql-type="DATETIME2(3)" />
    </property>
    <property name="IsCancelled" type="boolean" not-null="true">
      <column name="IsCancelled" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" type="int" not-null="true">
      <column name="ProductId" />
    </property>
    <property name="Description" type="string" not-null="true">
      <column name="Description" length="200" />
    </property>
    <property name="Quantity" type="int" not-null="true">
      <column name="Quantity" />
    </property>
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" type="int" not-null="true">
      <column name="AllocatedQuantity" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="string" not-null="true">
      <column name="ProductName" length="100" />
    </property>
    <property name="Sku" type="AnsiString" not-null="true">
      <column name="Sku" length="32" />
    </property>
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
    <property name="IsDiscontinued" type="boolean" not-null="true">
      <column name="IsDiscontinued" />
    </property>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="int">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name" type="string" not-null="true">
      <column name="Name" length="100" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="int">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="int" not-null="true">
      <column name="FromProductId" />
    </property>
    <property name="ToProductId" type="int" not-null="true">
      <column name="ToProductId" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindFunctionInAFilter.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindFunctionInAFilterQueries
{
    public static IQuery FindFunctionInAFilter(ISession session)
    {
        const string hql = "select p from ShopProduct p where length(p.ProductName) = 6";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindFunctionInAFilter.hql | HqlQuery
```hql
select p from ShopProduct p where length(p.ProductName) = 6
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source SQL query was translated to HQL, not to native SQL. HQL 'length(...)' is mapped by the NHibernate SQL Server dialect to LEN, so the filter LEN(ProductName) = 6 is preserved. The select of entities reproduces SELECT * over ShopProducts.",
    "The query class is named FindFunctionInAFilterQueries because a member cannot have the same name as its enclosing type; the method is FindFunctionInAFilter(ISession session), as the caller expects.",
    "The HQL text is written inline as a constant in the C# file so that the file compiles on its own; the same text is in FindFunctionInAFilter.hql.",
    "Entity names in HQL are the short class names (ShopProduct), relying on NHibernate's default auto-import.",
    "Composite primary keys (ShopOrders, ShopOrderLines, ShopOrderLineAllocations) are mapped with composite-id mapped=\"true\" directly on the entity. Those entities override Equals and GetHashCode over their key properties, as mapped composite identifiers require.",
    "Foreign keys are not mapped as associations; the entities carry only the columns of their own tables, as in the input. No navigation properties were added.",
    "ShopCustomers.CustomerId uses the identity generator; the other tables use the assigned generator, since their keys are not identity columns.",
    "Sku (VARCHAR(32)) is mapped with the AnsiString type so that it stays non-Unicode; PlacedAt is mapped with sql-type DATETIME2(3) so the SQL Server type is kept.",
    "Non-nullable string properties are declared with the null-forgiving initializer '= null!' to avoid nullable warnings; nullable properties are declared as string? or int?.",
    "The hbm.xml root carries no assembly attribute, as required; class names are fully qualified (Shop.ShopProduct, and so on). The schema is written on each class element as {{schema}}.",
    "The entity files and the mapping file use the names of the input classes and properties exactly."
  ]
}
```