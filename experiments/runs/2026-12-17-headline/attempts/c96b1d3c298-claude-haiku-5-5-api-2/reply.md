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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" schema="{{schema}}">
  <class name="Shop.ShopCustomer" table="ShopCustomers">
    <id name="CustomerId" type="int">
      <column name="CustomerId" not-null="true" />
      <generator class="identity" />
    </id>
    <property name="Name" type="string">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders">
    <composite-id>
      <key-property name="CompanyId" type="int" column="CompanyId" />
      <key-property name="OrderId" type="int" column="OrderId" />
    </composite-id>
    <property name="CustomerId" type="int">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt" type="DateTime">
      <column name="PlacedAt" not-null="true" />
    </property>
    <property name="IsCancelled" type="boolean">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines">
    <composite-id>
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

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations">
    <composite-id>
      <key-property name="CompanyId" type="int" column="CompanyId" />
      <key-property name="OrderId" type="int" column="OrderId" />
      <key-property name="LineNumber" type="int" column="LineNumber" />
      <key-property name="AllocationId" type="int" column="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" type="int">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts">
    <id name="ProductId" type="int">
      <column name="ProductId" not-null="true" />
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
    <property name="IsDiscontinued" type="boolean">
      <column name="IsDiscontinued" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments">
    <id name="DepartmentId" type="int">
      <column name="DepartmentId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="int">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name" type="string">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks">
    <id name="LinkId" type="int">
      <column name="LinkId" not-null="true" />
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

FILE: FindOuterJoinWithAFilterInOn.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOuterJoinWithAFilterInOnQuery
{
    private const string Sql = "SELECT p.ProductName AS ProductName, ol.Description AS Description FROM {{schema}}.ShopProducts AS p LEFT JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId AND ol.Quantity > 5";

    public static IQuery FindOuterJoinWithAFilterInOn(ISession session)
    {
        return session.CreateSQLQuery(Sql)
            .AddScalar("ProductName", NHibernateUtil.String)
            .AddScalar("Description", NHibernateUtil.String);
    }
}
```

FILE: FindOuterJoinWithAFilterInOn.sql | SqlQuery
```sql
SELECT p.ProductName AS ProductName, ol.Description AS Description
FROM {{schema}}.ShopProducts AS p
LEFT JOIN {{schema}}.ShopOrderLines AS ol ON ol.ProductId = p.ProductId AND ol.Quantity > 5
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindOuterJoinWithAFilterInOn is written as native SQL (session.CreateSQLQuery), because I could not verify in NHibernate 5.7.0 that HQL ad-hoc 'with' joins or LINQ group joins with a filter inside the join produce the same left-join semantics. The SQL file is the source text unchanged apart from the schema placeholder.",
    "The native query returns object[] rows with two string elements, ProductName and Description, in that order; AddScalar fixes the column names and types, so the caller can read them positionally.",
    "The query class is named FindOuterJoinWithAFilterInOnQuery, because a member cannot have the same name as its enclosing type in C#; the method keeps the name FindOuterJoinWithAFilterInOn.",
    "Entity classes keep the input names. Properties are public virtual. Non-nullable string properties carry the null-forgiving initializer = null! to satisfy the nullable reference type setting without changing behaviour.",
    "No associations are mapped. Foreign key columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId, and the composite CompanyId/OrderId keys) are plain scalar properties, so the mapping reads the same tables and the same columns as the input.",
    "The tables with composite keys (ShopOrders, ShopOrderLines, ShopOrderLineAllocations) use composite-id with the entity class itself as identifier. No Equals/GetHashCode override is written, because the translated code only runs projection queries; loading and identity-map use of these entities would need such overrides.",
    "ShopCustomers uses the identity generator, because its CustomerId is IDENTITY in the table definition. The other tables have no identity column and use the assigned generator.",
    "Decimal columns DECIMAL(18,4) are mapped with type decimal and precision 18, scale 4. NVARCHAR columns map to type string with their length. The VARCHAR(32) column Sku maps to type AnsiString with length 32. DATETIME2(3) maps to type DateTime, which NHibernate's SQL Server dialect stores as datetime2. BIT maps to type boolean.",
    "The hibernate-mapping root carries schema='{{schema}}', so every table is in the placeholder schema. No assembly attribute is written; the class names are fully qualified with the namespace Shop.",
    "The single mapping document Shop.hbm.xml covers all seven entity classes."
  ]
}
```