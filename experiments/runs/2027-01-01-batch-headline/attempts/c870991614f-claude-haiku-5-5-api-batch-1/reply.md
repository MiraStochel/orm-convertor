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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" not-null="false" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="int" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="boolean" not-null="true" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="int" not-null="true" />
    <property name="Description" column="Description" type="string" length="200" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="4" not-null="true" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="int" not-null="true" />
    <property name="Notes" column="Notes" type="string" length="400" not-null="false" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="string" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="int">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="int" not-null="false" />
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

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session, string prefix)
    {
        var hql = "from ShopProduct p where p.ProductName like :pattern escape '!'";
        var pattern = prefix
            .Replace("!", "!!")
            .Replace("%", "!%")
            .Replace("_", "!_")
            .Replace("[", "![")
            + "%";
        return session.CreateQuery(hql)
            .SetParameter("pattern", pattern);
    }
}
```
FILE: FindResult.hql | HqlQuery
```hql
from ShopProduct p where p.ProductName like :pattern escape '!'
```
REPORT:
```json
{
  "model": "Claude, large language model by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The EF StartsWith(prefix) is reproduced as a LIKE pattern: the prefix is escaped with '!' (the escape character, itself doubled, then % _ and [ escaped) and '%' is appended; the pattern is bound as a parameter. The case-insensitive CI_AS collation gives the same case behaviour as EF's translation.",
    "The prefix is assumed to be non-null; the null-argument behaviour of the source is not reproduced.",
    "The query is written as HQL with a local copy of the same text as the .hql file; the rows returned are whole ShopProduct entities, and row order is not compared.",
    "The HQL short entity name ShopProduct resolves through NHibernate's default auto-import of unqualified class names.",
    "All seven entity classes of Shop.cs are translated into one file; none has a navigation property in the input, so no relationships are mapped and foreign key columns are plain properties.",
    "ShopCustomers.CustomerId uses the identity generator, matching IDENTITY(1,1). The other single-column keys (ShopProducts, ShopDepartments, ShopProductLinks) have no identity in the DDL and use the assigned generator.",
    "The tables with composite primary keys (ShopOrders, ShopOrderLines, ShopOrderLineAllocations) are mapped with composite-id and key-property, using the entity class itself as the identifier (mapped=false, no Equals/GetHashCode overrides).",
    "Sku VARCHAR(32) is mapped with the AnsiString type so that it is read as VARCHAR; ProductName and the other NVARCHAR columns use the string type with their lengths.",
    "DECIMAL(18,4) columns are mapped as decimal with precision 18 and scale 4; BIT columns as boolean; PlacedAt DATETIME2(3) as DateTime (the dialect maps it to datetime2, and the millisecond precision is not enforced by the mapping).",
    "Nullable columns (Notes, ParentDepartmentId) are mapped with not-null=false and, in C#, as nullable reference or value types; non-nullable reference properties carry a null! initializer to avoid nullable warnings.",
    "Class names are kept; the mapping uses namespace=\"Shop\" so class names are resolved in that namespace, and the root element carries no assembly attribute.",
    "The schema placeholder {{schema}} is written on every table in the mapping and in no SQL text, since the translation has no native SQL query."
  ]
}
```