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
            <generator class="native" />
        </id>
        <property name="Name" not-null="true" />
        <property name="Notes" not-null="false" />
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
        <property name="CustomerId" not-null="true" />
        <property name="PlacedAt" not-null="true" />
        <property name="IsCancelled" not-null="true" />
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
        <property name="ProductId" not-null="true" />
        <property name="Description" not-null="true" />
        <property name="Quantity" not-null="true" />
        <property name="UnitPrice" not-null="true" />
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
        <property name="AllocatedQuantity" not-null="true" />
        <property name="Notes" not-null="false" />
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
            <generator class="native" />
        </id>
        <property name="ProductName" not-null="true" />
        <property name="Sku" not-null="true" />
        <property name="UnitPrice" not-null="true" />
        <property name="IsDiscontinued" not-null="true" />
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
            <generator class="native" />
        </id>
        <property name="ParentDepartmentId" not-null="false" />
        <property name="Name" not-null="true" />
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
            <generator class="native" />
        </id>
        <property name="FromProductId" not-null="true" />
        <property name="ToProductId" not-null="true" />
    </class>
</hibernate-mapping>
```

FILE: QueryQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class QueryQuery
{
public static IQuery Query(ISession session)
{
    return session.CreateSQLQuery(
        """
        SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, DATEADD(day, 30, o.PlacedAt) AS DueAt, DATEDIFF(hour, '2025-01-01T00:00:00', o.PlacedAt) AS HoursFromNewYear
        FROM {{schema}}.ShopOrders AS o
        WHERE DATEDIFF(day, o.PlacedAt, '2025-03-01T00:00:00') > 0
        """)
        .AddScalar("CompanyId", NHibernateUtil.Int32)
        .AddScalar("OrderId", NHibernateUtil.Int32)
        .AddScalar("DueAt", NHibernateUtil.DateTime)
        .AddScalar("HoursFromNewYear", NHibernateUtil.Int32);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT o.CompanyId AS CompanyId, o.OrderId AS OrderId, DATEADD(day, 30, o.PlacedAt) AS DueAt, DATEDIFF(hour, '2025-01-01T00:00:00', o.PlacedAt) AS HoursFromNewYear
FROM {{schema}}.ShopOrders AS o
WHERE DATEDIFF(day, o.PlacedAt, '2025-03-01T00:00:00') > 0
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Incompleteness: No database connection is configured, so the catalog cannot supply the facts the target could express; missing facts fall back to conventions (decision 015).",
    "Fallback (query Query, unit FindResult.query.cs, artifact CSharpQuery): The function DateDiff is not one the query language of NHibernate speaks, and the tool does not invent a spelling for it, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect.",
    "Fallback (query Query, unit FindResult.query.cs, artifact CSharpQuery): The function DateAdd is not one the query language of NHibernate speaks, and the tool does not invent a spelling for it, so the whole query was written in the native SQL of SqlServer2022 and handed to ISession.CreateSQLQuery; the artifact is bound to that dialect."
  ]
}
```
