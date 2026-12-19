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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" />
    <property name="Notes" column="Notes" type="String" />
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" />
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" />
    <property name="Description" column="Description" type="String" />
    <property name="Quantity" column="Quantity" type="Int32" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" />
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" />
    <property name="Notes" column="Notes" type="String" />
  </class>

  <class name="Shop.ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" />
    <property name="Sku" column="Sku" type="String" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" />
  </class>

  <class name="Shop.ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" />
    <property name="Name" column="Name" type="String" />
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="Int32" />
    <property name="ToProductId" column="ToProductId" type="Int32" />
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
        const string hql = """
            from ShopOrder o
            where (select count(*) from ShopOrderLine ol
                   where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId) >= :minLines
            """;

        return session.CreateQuery(hql).SetParameter("minLines", minLines);
    }
}
```

FILE: FindScalarSubqueryAgainstABoundValue.hql | HqlQuery
```hql
from ShopOrder o
where (select count(*) from ShopOrderLine ol
       where ol.CompanyId = o.CompanyId and ol.OrderId = o.OrderId) >= :minLines
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not certain)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Table names are the class names pluralized: ShopCustomers, ShopOrders, ShopOrderLines, ShopOrderLineAllocations, ShopProducts, ShopDepartments, ShopProductLinks. The input's SQL confirms ShopOrders and ShopOrderLines.",
    "Column names equal the property names.",
    "Composite keys are inferred from the shared key-like names: ShopOrder (CompanyId, OrderId), ShopOrderLine (CompanyId, OrderId, LineNumber), ShopOrderLineAllocation (CompanyId, OrderId, LineNumber, AllocationId). Single keys are CustomerId, ProductId, DepartmentId and LinkId.",
    "Composite keys use mapped=\"true\", so the entity class is its own identifier. Equals and GetHashCode are not overridden, since the spec allows no extra members.",
    "Single-key entities use the 'assigned' generator; the query only reads rows, so no generation takes place.",
    "Foreign-key columns (CustomerId, ProductId, ParentDepartmentId, FromProductId, ToProductId, etc.) are mapped as plain scalar properties, not as many-to-one or one-to-many associations, to keep the mapping equal to the input's flat entity classes.",
    "Type mapping: int to Int32, string to String, DateTime to DateTime, bool to Boolean, decimal to Decimal with NHibernate's default precision and scale. Nullable properties (Notes, ParentDepartmentId) are mapped with the same types and read NULL as null.",
    "Non-nullable string properties carry the initializer '= null!' to avoid nullable-reference warnings; the spec's rules forbid attributes but allow initializers.",
    "The schema is written as schema=\"{{schema}}\" on each class element.",
    "The root hibernate-mapping has no assembly attribute; class names are fully qualified (Shop.ShopOrder, ...).",
    "The query is written in HQL, not native SQL, so no SqlQuery file is produced. The input's .sql file is translated into the HQL file FindScalarSubqueryAgainstABoundValue.hql, and the C# method inlines the same text.",
    "count(*) is used in the correlated subquery: it is equivalent to COUNT(*) in the SQL and avoids the multi-column COUNT that count(alias) produces for composite keys.",
    "The bound parameter minLines is an int; the comparison with the bigint count works in SQL Server, and SetParameter infers the Int32 type from the value.",
    "The query method returns IQuery. The caller applies .List<ShopOrder>() to obtain the entities."
  ]
}
```