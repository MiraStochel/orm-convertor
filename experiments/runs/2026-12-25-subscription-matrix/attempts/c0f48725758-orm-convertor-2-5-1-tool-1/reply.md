FILE: ShopCustomer.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopCustomer
{
    public virtual int CustomerId { get; set; }

    public virtual string Name { get; set; }

    public virtual string? Notes { get; set; }

}
```

FILE: ShopCustomer.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
        <id name="CustomerId" column="CustomerId" type="Int32">
            <generator class="identity" />
        </id>
        <property name="Name" not-null="true" type="String" length="100" />
        <property name="Notes" not-null="false" type="String" length="400" />
    </class>
</hibernate-mapping>
```

FILE: ShopOrder.cs | CSharpEntity
```csharp
using System;

namespace Shop;

[Serializable]
public class ShopOrder
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int CustomerId { get; set; }

    public virtual DateTime PlacedAt { get; set; }

    public virtual bool IsCancelled { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrder other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }

}
```

FILE: ShopOrder.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
        <composite-id>
            <key-property name="CompanyId" column="CompanyId" type="Int32" />
            <key-property name="OrderId" column="OrderId" type="Int32" />
        </composite-id>
        <property name="CustomerId" not-null="true" type="Int32" />
        <property name="PlacedAt" not-null="true" type="DateTime" precision="3" />
        <property name="IsCancelled" not-null="true" type="Boolean" />
    </class>
</hibernate-mapping>
```

FILE: ShopOrderLine.cs | CSharpEntity
```csharp
using System;

namespace Shop;

[Serializable]
public class ShopOrderLine
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int LineNumber { get; set; }

    public virtual int ProductId { get; set; }

    public virtual string Description { get; set; }

    public virtual int Quantity { get; set; }

    public virtual decimal UnitPrice { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLine other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }

}
```

FILE: ShopOrderLine.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
        <composite-id>
            <key-property name="CompanyId" column="CompanyId" type="Int32" />
            <key-property name="OrderId" column="OrderId" type="Int32" />
            <key-property name="LineNumber" column="LineNumber" type="Int32" />
        </composite-id>
        <property name="ProductId" not-null="true" type="Int32" />
        <property name="Description" not-null="true" type="String" length="200" />
        <property name="Quantity" not-null="true" type="Int32" />
        <property name="UnitPrice" not-null="true" type="Decimal" precision="18" scale="4" />
    </class>
</hibernate-mapping>
```

FILE: ShopOrderLineAllocation.cs | CSharpEntity
```csharp
using System;

namespace Shop;

[Serializable]
public class ShopOrderLineAllocation
{
    public virtual int CompanyId { get; set; }

    public virtual int OrderId { get; set; }

    public virtual int LineNumber { get; set; }

    public virtual int AllocationId { get; set; }

    public virtual int AllocatedQuantity { get; set; }

    public virtual string? Notes { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ShopOrderLineAllocation other)
        {
            return false;
        }

        return Equals(CompanyId, other.CompanyId)
            && Equals(OrderId, other.OrderId)
            && Equals(LineNumber, other.LineNumber)
            && Equals(AllocationId, other.AllocationId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }

}
```

FILE: ShopOrderLineAllocation.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
        <composite-id>
            <key-property name="CompanyId" column="CompanyId" type="Int32" />
            <key-property name="OrderId" column="OrderId" type="Int32" />
            <key-property name="LineNumber" column="LineNumber" type="Int32" />
            <key-property name="AllocationId" column="AllocationId" type="Int32" />
        </composite-id>
        <property name="AllocatedQuantity" not-null="true" type="Int32" />
        <property name="Notes" not-null="false" type="String" length="400" />
    </class>
</hibernate-mapping>
```

FILE: ShopProduct.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProduct
{
    public virtual int ProductId { get; set; }

    public virtual string ProductName { get; set; }

    public virtual string Sku { get; set; }

    public virtual decimal UnitPrice { get; set; }

    public virtual bool IsDiscontinued { get; set; }

}
```

FILE: ShopProduct.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
        <id name="ProductId" column="ProductId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="ProductName" not-null="true" type="String" length="100" />
        <property name="Sku" not-null="true" type="AnsiString" length="32" />
        <property name="UnitPrice" not-null="true" type="Decimal" precision="18" scale="4" />
        <property name="IsDiscontinued" not-null="true" type="Boolean" />
    </class>
</hibernate-mapping>
```

FILE: ShopDepartment.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopDepartment
{
    public virtual int DepartmentId { get; set; }

    public virtual int? ParentDepartmentId { get; set; }

    public virtual string Name { get; set; }

}
```

FILE: ShopDepartment.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
        <id name="DepartmentId" column="DepartmentId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="ParentDepartmentId" not-null="false" type="Int32" />
        <property name="Name" not-null="true" type="String" length="100" />
    </class>
</hibernate-mapping>
```

FILE: ShopProductLink.cs | CSharpEntity
```csharp
namespace Shop;

public class ShopProductLink
{
    public virtual int LinkId { get; set; }

    public virtual int FromProductId { get; set; }

    public virtual int ToProductId { get; set; }

}
```

FILE: ShopProductLink.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
    <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
        <id name="LinkId" column="LinkId" type="Int32">
            <generator class="assigned" />
        </id>
        <property name="FromProductId" not-null="true" type="Int32" />
        <property name="ToProductId" not-null="true" type="Int32" />
    </class>
</hibernate-mapping>
```

FILE: FindResultQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindResultQuery
{
public static IQuery FindResult(ISession session)
{
    return session.CreateSQLQuery(
        """
        WITH DepartmentTree AS (
            SELECT d.DepartmentId AS DepartmentId, d.Name AS Name, 0 AS Depth
            FROM {{schema}}.ShopDepartments AS d
            WHERE d.ParentDepartmentId IS NULL
        
            UNION ALL
        
            SELECT c.DepartmentId AS DepartmentId, c.Name AS Name, t.Depth + 1 AS Depth
            FROM {{schema}}.ShopDepartments AS c
            INNER JOIN DepartmentTree t ON c.ParentDepartmentId = t.DepartmentId
        )
        SELECT t.DepartmentId AS DepartmentId, t.Name AS Name, t.Depth AS Depth
        FROM DepartmentTree AS t
        WHERE t.Depth >= 2
        """)
        .AddScalar("DepartmentId", NHibernateUtil.Int32)
        .AddScalar("Name", NHibernateUtil.String)
        .AddScalar("Depth", NHibernateUtil.Int32);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
WITH DepartmentTree AS (
    SELECT d.DepartmentId AS DepartmentId, d.Name AS Name, 0 AS Depth
    FROM {{schema}}.ShopDepartments AS d
    WHERE d.ParentDepartmentId IS NULL

    UNION ALL

    SELECT c.DepartmentId AS DepartmentId, c.Name AS Name, t.Depth + 1 AS Depth
    FROM {{schema}}.ShopDepartments AS c
    INNER JOIN DepartmentTree t ON c.ParentDepartmentId = t.DepartmentId
)
SELECT t.DepartmentId AS DepartmentId, t.Name AS Name, t.Depth AS Depth
FROM DepartmentTree AS t
WHERE t.Depth >= 2
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Supplied (ShopCustomer): Table name 'ShopCustomers' supplied by the database catalog.",
    "Supplied (ShopCustomer): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopCustomer.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Length 100 supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Database type VarChar supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Length 400 supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer.Notes): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopCustomer): Primary key (CustomerId) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopOrder): Table name 'ShopOrders' supplied by the database catalog.",
    "Supplied (ShopOrder): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopOrder.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.CustomerId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.PlacedAt): Database type Timestamp supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.PlacedAt): Precision and scale (3, ) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.PlacedAt): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.IsCancelled): Database type Boolean supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder.IsCancelled): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrder): Primary key (CompanyId, OrderId) supplied by the database catalog from '{{schema}}.ShopOrders'.",
    "Supplied (ShopOrderLine): Table name 'ShopOrderLines' supplied by the database catalog.",
    "Supplied (ShopOrderLine): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopOrderLine.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.LineNumber): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.LineNumber): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Database type VarChar supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Length 200 supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Description): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Quantity): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.Quantity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Precision and scale (18, 4) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLine): Primary key (CompanyId, OrderId, LineNumber) supplied by the database catalog from '{{schema}}.ShopOrderLines'.",
    "Supplied (ShopOrderLineAllocation): Table name 'ShopOrderLineAllocations' supplied by the database catalog.",
    "Supplied (ShopOrderLineAllocation): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopOrderLineAllocation.CompanyId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.CompanyId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.OrderId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.OrderId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.LineNumber): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.LineNumber): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocationId): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocationId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocatedQuantity): Database type Integer supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.AllocatedQuantity): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Database type VarChar supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Length 400 supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation.Notes): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopOrderLineAllocation): Primary key (CompanyId, OrderId, LineNumber, AllocationId) supplied by the database catalog from '{{schema}}.ShopOrderLineAllocations'.",
    "Supplied (ShopProduct): Table name 'ShopProducts' supplied by the database catalog.",
    "Supplied (ShopProduct): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopProduct.ProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Length 100 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.ProductName): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Database type VarChar supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Length 32 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Sku): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Database type Decimal supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Precision and scale (18, 4) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.UnitPrice): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.IsDiscontinued): Database type Boolean supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.IsDiscontinued): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct): Primary key (ProductId) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopDepartment): Table name 'ShopDepartments' supplied by the database catalog.",
    "Supplied (ShopDepartment): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopDepartment.DepartmentId): Database type Integer supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.DepartmentId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.ParentDepartmentId): Database type Integer supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.ParentDepartmentId): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.Name): Database type VarChar supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.Name): Length 100 supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment.Name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopDepartment): Primary key (DepartmentId) supplied by the database catalog from '{{schema}}.ShopDepartments'.",
    "Supplied (ShopProductLink): Table name 'ShopProductLinks' supplied by the database catalog.",
    "Supplied (ShopProductLink): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ShopProductLink.LinkId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.LinkId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.FromProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.FromProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.ToProductId): Database type Integer supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink.ToProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Supplied (ShopProductLink): Primary key (LinkId) supplied by the database catalog from '{{schema}}.ShopProductLinks'.",
    "Incompleteness (ShopOrder): The catalog states the foreign key FK_ShopOrders_ShopCustomers towards 'ShopCustomer', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLine): The catalog states the foreign key FK_ShopOrderLines_ShopOrders towards 'ShopOrder', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLine): The catalog states the foreign key FK_ShopOrderLines_ShopProducts towards 'ShopProduct', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopOrderLineAllocation): The catalog states the foreign key FK_ShopOrderLineAllocations_ShopOrderLines towards 'ShopOrderLine', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopDepartment): The catalog states the foreign key FK_ShopDepartments_ShopDepartments towards 'ShopDepartment', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopProductLink): The catalog states the foreign key FK_ShopProductLinks_From towards 'ShopProduct', but the entity has no navigation property of that type; the relation is not generated.",
    "Incompleteness (ShopProductLink): The catalog states the foreign key FK_ShopProductLinks_To towards 'ShopProduct', but the entity has no navigation property of that type; the relation is not generated.",
    "Fallback (query FindResult, unit FindResult.sql, artifact CSharpQuery): The query reads the intermediate result 'DepartmentTree' as a source of rows - a common table expression or a derived table - which the query language of NHibernate cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query FindResult, unit FindResult.sql, artifact CSharpQuery): The query reads the recursive definition 'DepartmentTree', which the query language of NHibernate cannot express, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect."
  ]
}
```
