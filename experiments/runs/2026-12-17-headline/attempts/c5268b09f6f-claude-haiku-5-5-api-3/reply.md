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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes" type="String">
      <column name="Notes" length="400" not-null="false" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" type="Int32">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt" type="DateTime">
      <column name="PlacedAt" sql-type="datetime2(3)" not-null="true" />
    </property>
    <property name="IsCancelled" type="Boolean">
      <column name="IsCancelled" sql-type="bit" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" type="Int32">
      <column name="ProductId" not-null="true" />
    </property>
    <property name="Description" type="String">
      <column name="Description" length="200" not-null="true" />
    </property>
    <property name="Quantity" type="Int32">
      <column name="Quantity" not-null="true" />
    </property>
    <property name="UnitPrice" type="Decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" type="Int32">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes" type="String">
      <column name="Notes" length="400" not-null="false" />
    </property>
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="String">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku" type="AnsiString">
      <column name="Sku" length="32" sql-type="varchar(32)" not-null="true" />
    </property>
    <property name="UnitPrice" type="Decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" type="Boolean">
      <column name="IsDiscontinued" sql-type="bit" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="Int32">
      <column name="ParentDepartmentId" not-null="false" />
    </property>
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="Int32">
      <column name="FromProductId" not-null="true" />
    </property>
    <property name="ToProductId" type="Int32">
      <column name="ToProductId" not-null="true" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindInOverAListOfValues.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindInOverAListOfValuesQuery
{
    public static IQuery FindInOverAListOfValues(ISession session)
    {
        var hql = "from Shop.ShopOrderLine ol where ol.ProductId in (1, 2, 3)";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindInOverAListOfValues.hql | HqlQuery
```hql
from Shop.ShopOrderLine ol where ol.ProductId in (1, 2, 3)
```

REPORT:
```json
{
  "model": "Claude, Anthropic large language model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query FindInOverAListOfValues is written as HQL: 'from Shop.ShopOrderLine ol where ol.ProductId in (1, 2, 3)'. The caller runs it with .List<ShopOrderLine>() and reads the entities by their properties. The method takes only ISession, as the call contract requires.",
    "The HQL text is written inline in the C# method and also as the separate .hql file; both hold the same text.",
    "The query class is named FindInOverAListOfValuesQuery because C# does not allow a member with the same name as its enclosing type.",
    "Entity names in HQL are the full class names (Shop.ShopOrderLine), so no reliance on auto-import is needed.",
    "The hibernate-mapping root has no assembly attribute; the caller's build supplies the assembly of the entity classes.",
    "Tables ShopOrders, ShopOrderLines, ShopOrderLineAllocations use composite identifiers mapped with composite-id mapped=\"true\". Their entity classes therefore override Equals and GetHashCode over the key properties, as NHibernate requires for mapped composite identifiers.",
    "ShopCustomers uses the identity generator (the column is IDENTITY). ShopProducts, ShopDepartments and ShopProductLinks have no identity in the schema and use the assigned generator.",
    "Foreign keys are mapped as plain scalar properties (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId, and the composite order and line keys), because the input defines no navigation properties. No many-to-one or one-to-many associations are mapped.",
    "Nullable columns (Notes, ParentDepartmentId) map to nullable properties (string?, int?). Non-nullable string properties carry the null! initializer to avoid nullable-reference warnings; no constructor was added.",
    "VARCHAR(32) for Sku maps to NHibernate type AnsiString; NVARCHAR columns map to String with length; DECIMAL(18,4) maps to Decimal with precision 18 and scale 4; BIT maps to Boolean; DATETIME2(3) maps to DateTime with sql-type datetime2(3). The sql-type attributes are documentary and do not change the SQL Server types.",
    "The schema placeholder {{schema}} is written as the schema attribute of each class element; no schema is written elsewhere.",
    "The translated code was not compiled or run, and the mapping was not checked against the database."
  ]
}
```