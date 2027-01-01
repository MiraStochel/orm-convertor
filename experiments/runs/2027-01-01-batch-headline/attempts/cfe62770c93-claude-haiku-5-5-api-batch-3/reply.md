FILE: Shop.cs | CSharpEntity
```csharp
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
      <column name="PlacedAt" sql-type="datetime2(3)" />
    </property>
    <property name="IsCancelled" type="bool" not-null="true">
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
    <property name="IsDiscontinued" type="bool" not-null="true">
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

FILE: FindResult.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindResultQuery
{
    public static IQueryable<ShopProduct> FindResult(ISession session)
    {
        return session.Query<ShopProduct>()
            .Where(p => p.ProductName.StartsWith("W"));
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input's EF query FindResult is translated with NHibernate's LINQ provider; the method returns IQueryable<ShopProduct> over session.Query<ShopProduct>() and does not execute the query itself.",
    "The C# class holding the query method is named FindResultQuery, because C# forbids a member with the same name as its enclosing class; the method is named FindResult as in the input.",
    "StartsWith(\"W\") is translated by NHibernate to a LIKE 'W%' predicate; with the CI_AS collation this matches the EF translation's case-insensitive result.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation use a composite identifier with mapped=\"true\": the entity itself is the identifier holder and no separate key class is created. Equals and GetHashCode are not overridden; NHibernate compares the identifier by its property values.",
    "Navigation properties are not added, because the input classes have none; the foreign keys of the database (including the self-reference of ShopDepartments and the links of ShopProductLinks and ShopOrderLines) are therefore not mapped as associations.",
    "Sku is VARCHAR(32) and is mapped with the AnsiString type so that parameters are sent as varchar; the other strings are NVARCHAR and use the string type with their declared lengths.",
    "PlacedAt (DATETIME2(3)) is mapped with the DateTime type and sql-type datetime2(3); the DateTime value is read with Kind Unspecified, as in EF.",
    "Decimal columns DECIMAL(18,4) are mapped with type decimal, precision 18 and scale 4.",
    "Classes and properties are named as in the input; non-nullable reference properties are initialised with null! to avoid nullable warnings, which does not change the mapping.",
    "ShopCustomers.CustomerId is an identity column and uses the identity generator; ShopProducts, ShopDepartments and ShopProductLinks use assigned identifiers, because their keys are not identity columns.",
    "The hbm.xml root element has no assembly attribute and class names are written as namespace-qualified names (Shop.ShopCustomer and so on), as the caller's build supplies the assembly.",
    "All mapping documents are placed in a single file Shop.hbm.xml; lazy loading keeps the NHibernate default, which the virtual properties allow.",
    "Column names equal property names; none of them is a reserved T-SQL word, so no quoting is needed with hbm2ddl.keywords = none."
  ]
}
```