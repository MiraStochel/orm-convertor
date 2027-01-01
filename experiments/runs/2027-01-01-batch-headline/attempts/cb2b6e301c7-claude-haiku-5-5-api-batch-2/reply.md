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
}

public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int AllocationId { get; set; }
    public virtual int AllocatedQuantity { get; set; }
    public virtual string? Notes { get; set; }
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
    <id name="CustomerId" type="int" column="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" type="string" not-null="true">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" not-null="false" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" column="CompanyId" />
      <key-property name="OrderId" type="int" column="OrderId" />
    </composite-id>
    <property name="CustomerId" type="int">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt" type="DateTime">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" type="bool">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" column="CompanyId" />
      <key-property name="OrderId" type="int" column="OrderId" />
      <key-property name="LineNumber" type="int" column="LineNumber" />
    </composite-id>
    <property name="ProductId" type="int">
      <column name="ProductId" not-null="true" />
    </property>
    <property name="Description" type="string">
      <column name="Description" length="200" not-null="true" />
    </property>
    <property name="Quantity" type="int">
      <column name="Quantity" not-null="true" />
    </property>
    <property name="UnitPrice" type="decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int" column="CompanyId" />
      <key-property name="OrderId" type="int" column="OrderId" />
      <key-property name="LineNumber" type="int" column="LineNumber" />
      <key-property name="AllocationId" type="int" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" type="int">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" not-null="false" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="int" column="ProductId">
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="string">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku" type="AnsiString">
      <column name="Sku" length="32" not-null="true" />
    </property>
    <property name="UnitPrice" type="decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" type="bool">
      <column name="IsDiscontinued" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="int" column="DepartmentId">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="int">
      <column name="ParentDepartmentId" not-null="false" />
    </property>
    <property name="Name" type="string">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="int" column="LinkId">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="int">
      <column name="FromProductId" not-null="true" />
    </property>
    <property name="ToProductId" type="int">
      <column name="ToProductId" not-null="true" />
    </property>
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
        return session
            .CreateSQLQuery("SELECT {p.*} FROM {{schema}}.ShopProducts AS p WHERE LEN(p.ProductName) = 6")
            .AddEntity("p", typeof(ShopProduct));
    }
}
```

FILE: FindResult.sql | SqlQuery
```sql
SELECT {p.*} FROM {{schema}}.ShopProducts AS p WHERE LEN(p.ProductName) = 6
```

REPORT:

```json
{
  "model": "Claude (Anthropic), version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "FindResult is translated as native SQL (CreateSQLQuery with AddEntity) rather than HQL or LINQ, so that LEN(ProductName) = 6 runs as the same T-SQL as the source and does not depend on how the dialect maps length().",
    "The SQL is written with NHibernate's {p.*} entity placeholder in place of SELECT *; it returns the same five columns, read into ShopProduct by property name.",
    "The SQL text is embedded in the C# method as a literal and also given in FindResult.sql; the C# file does not read the .sql file.",
    "The query class is named FindResultQuery because a class named FindResult would clash with the method FindResult.",
    "Composite keys (ShopOrder, ShopOrderLine, ShopOrderLineAllocation) use composite-id with mapped=\"true\", so the entity is its own identifier; no Equals or GetHashCode overrides are added.",
    "Foreign keys are mapped as plain scalar properties (CustomerId, ProductId, FromProductId, ToProductId, ParentDepartmentId) because the entity shapes in the input carry ids, not navigation properties; no many-to-one or one-to-many associations are mapped.",
    "Sku is mapped with type AnsiString (length 32) to match the VARCHAR column; all other strings map as NVARCHAR with their lengths.",
    "PlacedAt is mapped with sql-type datetime2(3) so that the column type is stated explicitly instead of the default datetime.",
    "Decimal columns are mapped with precision 18 and scale 4; bit columns map to bool.",
    "ShopCustomer uses identity generation; ShopProduct, ShopDepartment and ShopProductLink use assigned ids because their keys are not identity columns in the schema.",
    "Nullable reference properties are declared with string?; non-nullable string properties are initialised with null! to satisfy nullable reference types.",
    "The mapping document omits the assembly attribute on hibernate-mapping, as required; class names are fully qualified with the namespace Shop.",
    "Table and column names equal the property names, so no column overrides are needed apart from the sql-type and precision settings.",
    "The tables are not created, altered or dropped; {{schema}} is used in every table reference."
  ]
}
```