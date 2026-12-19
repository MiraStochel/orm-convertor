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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" type="Int32">
      <column name="CustomerId" not-null="true" />
      <generator class="identity" />
    </id>
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
    <property name="Notes" type="String">
      <column name="Notes" length="400" not-null="false" />
    </property>
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="Int32">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="Int32">
        <column name="OrderId" not-null="true" />
      </key-property>
    </composite-id>
    <property name="CustomerId" type="Int32">
      <column name="CustomerId" not-null="true" />
    </property>
    <property name="PlacedAt" type="DateTime">
      <column name="PlacedAt" not-null="true" />
    </property>
    <property name="IsCancelled" type="Boolean">
      <column name="IsCancelled" not-null="true" />
    </property>
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="Int32">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="Int32">
        <column name="OrderId" not-null="true" />
      </key-property>
      <key-property name="LineNumber" type="Int32">
        <column name="LineNumber" not-null="true" />
      </key-property>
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

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="Int32">
        <column name="CompanyId" not-null="true" />
      </key-property>
      <key-property name="OrderId" type="Int32">
        <column name="OrderId" not-null="true" />
      </key-property>
      <key-property name="LineNumber" type="Int32">
        <column name="LineNumber" not-null="true" />
      </key-property>
      <key-property name="AllocationId" type="Int32">
        <column name="AllocationId" not-null="true" />
      </key-property>
    </composite-id>
    <property name="AllocatedQuantity" type="Int32">
      <column name="AllocatedQuantity" not-null="true" />
    </property>
    <property name="Notes" type="String">
      <column name="Notes" length="400" not-null="false" />
    </property>
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" type="Int32">
      <column name="ProductId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ProductName" type="String">
      <column name="ProductName" length="100" not-null="true" />
    </property>
    <property name="Sku" type="AnsiString">
      <column name="Sku" length="32" not-null="true" />
    </property>
    <property name="UnitPrice" type="Decimal">
      <column name="UnitPrice" precision="18" scale="4" not-null="true" />
    </property>
    <property name="IsDiscontinued" type="Boolean">
      <column name="IsDiscontinued" not-null="true" />
    </property>
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" type="Int32">
      <column name="DepartmentId" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" type="Int32">
      <column name="ParentDepartmentId" not-null="false" />
    </property>
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="Int32">
      <column name="LinkId" not-null="true" />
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

FILE: FindScalarSubquery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindScalarSubqueryQuery
{
    public static IQuery FindScalarSubquery(ISession session)
    {
        var hql = "from ShopOrderLine ol where ol.UnitPrice > (select avg(p.UnitPrice) from ShopProduct p where p.UnitPrice > 1)";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindScalarSubquery.hql | HqlQuery
```hql
from ShopOrderLine ol where ol.UnitPrice > (select avg(p.UnitPrice) from ShopProduct p where p.UnitPrice > 1)
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is translated to HQL, not to native SQL, so no SqlQuery file is written. Its result is whole ShopOrderLine entities, so the HQL selects the entity alias.",
    "The HQL uses the entity names ShopOrderLine and ShopProduct; the mapping's namespace attribute and NHibernate's default auto-import make the short names resolve.",
    "Composite keys are mapped with composite-id mapped=\"true\" on the entity itself. The three entities with composite keys therefore override Equals and GetHashCode over their key properties, as NHibernate expects for this mapping style.",
    "Foreign-key columns (ShopOrder.CustomerId, ShopOrderLine.ProductId, ShopDepartment.ParentDepartmentId, ShopProductLink.FromProductId and ToProductId, and the rest) are plain properties, not many-to-one or collection associations, so the entities carry no navigation properties and no lazy-loading behaviour.",
    "Customer and identity-generated keys: ShopCustomer.CustomerId uses the identity generator (SQL Server IDENTITY); ShopProduct, ShopDepartment and ShopProductLink use the assigned generator, since their keys are not IDENTITY columns.",
    "Column types: DECIMAL(18,4) maps to Decimal with precision 18 and scale 4; DATETIME2(3) maps to DateTime; BIT maps to Boolean; VARCHAR(32) Sku maps to AnsiString with length 32; NVARCHAR columns map to String with their lengths.",
    "Nullable columns (Notes, ParentDepartmentId) map to string? and int? and are mapped with not-null=\"false\".",
    "Each entity string property that is non-nullable in the input is initialised with null! to satisfy nullable reference types without changing its declared type.",
    "The schema attribute of each class element carries the {{schema}} placeholder, as the rules require; the hibernate-mapping root has no assembly attribute.",
    "The query method is in the class FindScalarSubqueryQuery, because a class cannot share the name of its method; the method itself is FindScalarSubquery as required.",
    "The HQL text is written both in the .hql file and inline in the C# method, matching the form requested for the query file.",
    "The FindScalarSubquery result is read by the properties of ShopOrderLine; the decimal comparison in the subquery is performed by SQL Server with the source's own AVG and literal 1, so the same rows are returned."
  ]
}
```