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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId">
      <generator class="identity" />
    </id>
    <property name="Name" />
    <property name="Notes" />
  </class>

  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
    </composite-id>
    <property name="CustomerId" />
    <property name="PlacedAt" />
    <property name="IsCancelled" />
  </class>

  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
      <key-property name="LineNumber" />
    </composite-id>
    <property name="ProductId" />
    <property name="Description" />
    <property name="Quantity" />
    <property name="UnitPrice" />
  </class>

  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" />
      <key-property name="OrderId" />
      <key-property name="LineNumber" />
      <key-property name="AllocationId" />
    </composite-id>
    <property name="AllocatedQuantity" />
    <property name="Notes" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId">
      <generator class="identity" />
    </id>
    <property name="ProductName" />
    <property name="Sku" />
    <property name="UnitPrice" />
    <property name="IsDiscontinued" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId">
      <generator class="identity" />
    </id>
    <property name="ParentDepartmentId" />
    <property name="Name" />
  </class>

  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId">
      <generator class="identity" />
    </id>
    <property name="FromProductId" />
    <property name="ToProductId" />
  </class>

</hibernate-mapping>
```

FILE: FindScalarSubqueryAgainstABoundValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindScalarSubqueryAgainstABoundValueQuery
{
    public static IQuery FindScalarSubqueryAgainstABoundValue(ISession session, int minLines)
    {
        const string hql = "from ShopOrder o where (select count(*) from ShopOrderLine ol where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId) >= :minLines";
        return session.CreateQuery(hql).SetParameter("minLines", minLines);
    }
}
```

FILE: FindScalarSubqueryAgainstABoundValue.hql | HqlQuery
```hql
from ShopOrder o where (select count(*) from ShopOrderLine ol where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId) >= :minLines
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is translated as HQL (role HqlQuery plus a CSharpQuery file), not as native SQL, so no SqlQuery file is written. The HQL text is also embedded as a constant in the C# method so that session.CreateQuery(hql) can be called.",
    "The HQL count(*) in the correlated subquery yields the same count as the source COUNT(*); the comparison is with the int parameter minLines, bound with SetParameter.",
    "ShopOrder is mapped with the composite identifier (CompanyId, OrderId) and ShopOrderLine with (CompanyId, OrderId, LineNumber); the key columns of the tables are assumed to be these.",
    "Table names of the entities not used by the query are assumed to be the plural of the class name with the Shop prefix: ShopCustomers, ShopProducts, ShopDepartments, ShopProductLinks, ShopOrderLineAllocations. ShopOrders and ShopOrderLines come from the source SQL.",
    "Column names are assumed to equal the property names; types are inferred by NHibernate from the property types (int, string, DateTime, bool, decimal, int? for nullable).",
    "Single-column keys of the entities not used by the query are assumed to be identity columns, mapped with the identity generator; the read-only query does not depend on this choice.",
    "Relationships (many-to-one for CustomerId, ProductId, ParentDepartmentId, and so on) are not mapped; the foreign-key columns are plain properties, as in the input.",
    "The input classes had no virtual members, so all mapped properties are public virtual as the answer format requires; non-nullable string properties are initialized with null! to avoid nullable warnings.",
    "All entity classes of Shop.cs are kept in one entity file Shop.cs, and all mappings are in one document Shop.hbm.xml. The root element has no assembly attribute; the schema {{schema}} is written on each class element.",
    "The composite identifiers are written as non-mapped composite-id elements with key-property children, so the entity classes serve as their own identifier types without further key classes."
  ]
}
```