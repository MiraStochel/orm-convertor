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
    public virtual ShopDepartment? Parent { get; set; }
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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}">
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" not-null="true" />
    <property name="Notes" column="Notes" type="String" />
  </class>
  <class name="ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
    </composite-id>
    <property name="CustomerId" column="CustomerId" type="Int32" not-null="true" />
    <property name="PlacedAt" column="PlacedAt" type="DateTime" not-null="true" />
    <property name="IsCancelled" column="IsCancelled" type="Boolean" not-null="true" />
  </class>
  <class name="ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
    </composite-id>
    <property name="ProductId" column="ProductId" type="Int32" not-null="true" />
    <property name="Description" column="Description" type="String" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
  </class>
  <class name="ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id>
      <key-property name="CompanyId" column="CompanyId" type="Int32" />
      <key-property name="OrderId" column="OrderId" type="Int32" />
      <key-property name="LineNumber" column="LineNumber" type="Int32" />
      <key-property name="AllocationId" column="AllocationId" type="Int32" />
    </composite-id>
    <property name="AllocatedQuantity" column="AllocatedQuantity" type="Int32" not-null="true" />
    <property name="Notes" column="Notes" type="String" />
  </class>
  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>
  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" insert="false" update="false" />
    <many-to-one name="Parent" class="ShopDepartment" column="ParentDepartmentId" />
    <property name="Name" column="Name" type="String" not-null="true" />
  </class>
  <class name="ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" column="LinkId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="FromProductId" column="FromProductId" type="Int32" not-null="true" />
    <property name="ToProductId" column="ToProductId" type="Int32" not-null="true" />
  </class>
</hibernate-mapping>

```

FILE: FindDepartmentParents.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Linq;
namespace Shop;
public static class FindDepartmentParentsQuery
{
    public static IQuery FindDepartmentParents(ISession session)
    {
        return session.CreateQuery(@"select d.DepartmentId as DepartmentId, d.Parent.Name as ParentName
from ShopDepartment d");
    }
}
```

FILE: FindAverageByProduct.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Linq;
namespace Shop;
public static class FindAverageByProductQuery
{
    public static IQuery FindAverageByProduct(ISession session)
    {
        return session.CreateQuery(@"select ol.ProductId as ProductId, avg(ol.Quantity) as AverageQuantity
from ShopOrderLine ol
group by ol.ProductId");
    }
}
```

FILE: FindBulkQuantities.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Linq;
namespace Shop;
public static class FindBulkQuantitiesQuery
{
    public static IQuery FindBulkQuantities(ISession session)
    {
        return session.CreateQuery(@"select p.ProductId as ProductId,
       (select sum(ol.Quantity) from ShopOrderLine ol where ol.ProductId = p.ProductId and ol.Quantity > 10) as BulkQuantity
from ShopProduct p");
    }
}
```

FILE: FindBusyProducts.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Linq;
namespace Shop;
public static class FindBusyProductsQuery
{
    public static IQuery FindBusyProducts(ISession session)
    {
        return session.CreateQuery(@"select ol.ProductId as ProductId
from ShopOrderLine ol
group by ol.ProductId
having avg(ol.Quantity) > 5");
    }
}
```

FILE: FindCustomerLabels.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Linq;
namespace Shop;
public static class FindCustomerLabelsQuery
{
    public static IQuery FindCustomerLabels(ISession session)
    {
        return session.CreateQuery(@"select c.CustomerId as CustomerId, concat(c.Name, ' (', c.Notes, ')') as Label
from ShopCustomer c");
    }
}
```

FILE: FindDepartmentsNotUnderTools.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Linq;
namespace Shop;
public static class FindDepartmentsNotUnderToolsQuery
{
    public static IQuery FindDepartmentsNotUnderTools(ISession session)
    {
        return session.CreateQuery(@"select d.DepartmentId as DepartmentId, d.Name as Name
from ShopDepartment d
where d.Parent.Name <> 'Tools'");
    }
}
```

FILE: FindLinesAtOrAboveAverage.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Linq;
namespace Shop;
public static class FindLinesAtOrAboveAverageQuery
{
    public static IQuery FindLinesAtOrAboveAverage(ISession session)
    {
        return session.CreateQuery(@"select ol.LineNumber as LineNumber, ol.Quantity as Quantity
from ShopOrderLine ol
where ol.Quantity >= (select avg(x.Quantity) from ShopOrderLine x)");
    }
}
```

FILE: FindParentSumByName.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Linq;
namespace Shop;
public static class FindParentSumByNameQuery
{
    public static IQuery FindParentSumByName(ISession session)
    {
        return session.CreateQuery(@"select d.Name as Name, sum(d.ParentDepartmentId) as ParentSum
from ShopDepartment d
group by d.Name");
    }
}
```

