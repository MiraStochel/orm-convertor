FILE: Shop.cs | CSharpEntity
```csharp
using System;

namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }
    public virtual string Name { get; set; }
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
    public virtual string Description { get; set; }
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
    public virtual string ProductName { get; set; }
    public virtual string Sku { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual bool IsDiscontinued { get; set; }
}

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }
    public virtual int? ParentDepartmentId { get; set; }
    public virtual string Name { get; set; }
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
    <id name="CustomerId" type="int">
      <column name="CustomerId" />
      <generator class="identity" />
    </id>
    <property name="Name" type="string">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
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

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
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
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="int" />
      <key-property name="OrderId" column="OrderId" type="int" />
      <key-property name="LineNumber" column="LineNumber" type="int" />
      <key-property name="AllocationId" column="AllocationId" type="int" />
    </composite-id>
    <property name="AllocatedQuantity" type="int">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="int">
      <column name="ProductId" />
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

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="int">
      <column name="DepartmentId" />
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="int">
      <column name="ParentDepartmentId" />
    </property>
    <property name="Name" type="string">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="int">
      <column name="LinkId" />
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

FILE: FindScalarSubquery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindScalarSubqueryQuery
{
    public static IQuery FindScalarSubquery(ISession session)
    {
        const string hql = "from Shop.ShopOrderLine ol where ol.UnitPrice > (select avg(p.UnitPrice) from Shop.ShopProduct p where p.UnitPrice > 1)";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindScalarSubquery.hql | HqlQuery
```hql
from Shop.ShopOrderLine ol where ol.UnitPrice > (select avg(p.UnitPrice) from Shop.ShopProduct p where p.UnitPrice > 1)
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The source query FindScalarSubquery.sql is a native SQL text, but it returns whole ShopOrderLine rows and has no native-SQL-only feature, so it is translated as HQL (role HqlQuery) instead of CreateSQLQuery. No SqlQuery file is therefore produced. The HQL returns the same rows as the SQL.",
    "The query class is named FindScalarSubqueryQuery because a static class and a method cannot share the name FindScalarSubquery in C# (CS0542). The method keeps the name FindScalarSubquery and the file keeps the name FindScalarSubquery.cs.",
    "The HQL text is embedded as a const string in the method and is also given verbatim in FindScalarSubquery.hql; both are identical.",
    "HQL uses full class names (Shop.ShopOrderLine, Shop.ShopProduct), so entity names are the default full names and no reliance on auto-import is needed.",
    "The mapping is a single file Shop.hbm.xml with one class element per entity. The root element has no assembly attribute, as required. Class names are written as full names (Shop.X), which the caller's assembly supplies.",
    "Every class element carries schema=\"{{schema}}\" and table names match the database tables.",
    "ShopCustomer uses the identity generator (IDENTITY column). The other single-column keys use the assigned generator, since their key values are not generated by the database.",
    "ShopOrder, ShopOrderLine and ShopOrderLineAllocation use composite-id without a separate key class. The entity class is its own identifier; no Equals or GetHashCode overrides were added, because the input has none and the spec forbids extra attributes or members.",
    "Entity classes carry only the scalar properties given in the input. Foreign keys are not mapped as many-to-one associations, so no navigation properties were added. Foreign key columns are plain mapped properties.",
    "Sku is mapped with type AnsiString (length 32) to match the VARCHAR(32) column. Other strings use the default string type (NVARCHAR).",
    "DECIMAL(18,4) columns are mapped with type decimal and column precision 18, scale 4. DATETIME2(3) is mapped with type DateTime without an explicit sql-type. BIT columns are mapped with type boolean.",
    "ParentDepartmentId is nullable: the entity property is int? and the column is not not-null.",
    "The entity file keeps using System; for DateTime. Non-nullable reference properties without initialisers are left as in the input, so they may produce nullable warnings (CS8618) but no errors.",
    "Default lazy loading is kept, so entity classes are non-sealed and have virtual properties, as proxies need.",
    "No session factory, configuration or connection string was written, as the spec requires."
  ]
}
```