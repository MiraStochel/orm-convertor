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

    public override int GetHashCode() =>
        HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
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
    <id name="CustomerId" type="int">
      <column name="CustomerId" />
      <generator class="identity" />
    </id>
    <property name="Name" type="string" not-null="true">
      <column name="Name" length="100" />
    </property>
    <property name="Notes" type="string">
      <column name="Notes" length="400" />
    </property>
  </class>

  <class name="Shop.ShopOrder" table="ShopOrders" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" />
      </key-property>
    </composite-id>
    <property name="CustomerId" type="int" not-null="true">
      <column name="CustomerId" />
    </property>
    <property name="PlacedAt" type="DateTime" not-null="true">
      <column name="PlacedAt" sql-type="DATETIME2(3)" />
    </property>
    <property name="IsCancelled" type="boolean" not-null="true">
      <column name="IsCancelled" />
    </property>
  </class>

  <class name="Shop.ShopOrderLine" table="ShopOrderLines" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" />
      </key-property>
      <key-property name="LineNumber" type="int">
        <column name="LineNumber" />
      </key-property>
    </composite-id>
    <property name="ProductId" type="int" not-null="true">
      <column name="ProductId" />
    </property>
    <property name="Description" type="string" not-null="true">
      <column name="Description" length="200" />
    </property>
    <property name="Quantity" type="int" not-null="true">
      <column name="Quantity" />
    </property>
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
  </class>

  <class name="Shop.ShopOrderLineAllocation" table="ShopOrderLineAllocations" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="CompanyId" type="int">
        <column name="CompanyId" />
      </key-property>
      <key-property name="OrderId" type="int">
        <column name="OrderId" />
      </key-property>
      <key-property name="LineNumber" type="int">
        <column name="LineNumber" />
      </key-property>
      <key-property name="AllocationId" type="int">
        <column name="AllocationId" />
      </key-property>
    </composite-id>
    <property name="AllocatedQuantity" type="int" not-null="true">
      <column name="AllocatedQuantity" />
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
    <property name="ProductName" type="string" not-null="true">
      <column name="ProductName" length="100" />
    </property>
    <property name="Sku" type="AnsiString" not-null="true">
      <column name="Sku" length="32" />
    </property>
    <property name="UnitPrice" type="Decimal" not-null="true">
      <column name="UnitPrice" precision="18" scale="4" />
    </property>
    <property name="IsDiscontinued" type="boolean" not-null="true">
      <column name="IsDiscontinued" />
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
    <property name="Name" type="string" not-null="true">
      <column name="Name" length="100" />
    </property>
  </class>

  <class name="Shop.ShopProductLink" table="ShopProductLinks" schema="{{schema}}">
    <id name="LinkId" type="int">
      <column name="LinkId" />
      <generator class="assigned" />
    </id>
    <property name="FromProductId" type="int" not-null="true">
      <column name="FromProductId" />
    </property>
    <property name="ToProductId" type="int" not-null="true">
      <column name="ToProductId" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindLikeWithABoundPrefix.cs | CSharpQuery
```csharp
using System.Text;
using NHibernate;

namespace Shop;

public static class ShopProductQueries
{
    private const string Hql = @"from Shop.ShopProduct p where p.ProductName like :prefix escape '\'";

    public static IQuery FindLikeWithABoundPrefix(ISession session, string prefix)
    {
        var pattern = new StringBuilder();
        foreach (char c in prefix)
        {
            if (c is '\\' or '%' or '_' or '[')
            {
                pattern.Append('\\');
            }
            pattern.Append(c);
        }
        pattern.Append('%');

        return session.CreateQuery(Hql)
            .SetParameter("prefix", pattern.ToString());
    }
}
```

FILE: FindLikeWithABoundPrefix.hql | HqlQuery
```text
from Shop.ShopProduct p where p.ProductName like :prefix escape '\'
```

REPORT:
```json
{
  "model": "Claude, Anthropic large language model (exact version not stated by me; not verified)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The query is translated as HQL (CSharpQuery plus HqlQuery role), not as a LINQ query. The result is whole ShopProduct entities.",
    "EF Core's StartsWith(prefix) is assumed to match rows where ProductName begins with the literal prefix. The translation reproduces this by escaping backslash, percent, underscore and left bracket in the prefix with a backslash, appending '%', and using LIKE ... ESCAPE '\\'. This is an assumption about EF Core's escaping behaviour, which I did not verify.",
    "The HQL escape clause is assumed to be supported by NHibernate 5.7.0's HQL parser with a single-backslash escape character.",
    "The query method is in a static class named ShopProductQueries, because a member cannot share the name of its enclosing class. The method name FindLikeWithABoundPrefix and the parameter name prefix are kept.",
    "The HQL text is written both as a C# constant and in the .hql file, with the same content.",
    "Entity classes are mapped as scalar properties only. The foreign keys in the database (for example ShopOrders.CustomerId, ShopOrderLines.ProductId, ShopDepartments.ParentDepartmentId) are not mapped as associations, because the input entities have no navigation properties.",
    "ShopCustomer uses the identity generator, as its CustomerId is IDENTITY in the database. All other entities use the assigned generator, because their keys are not identity columns.",
    "The composite keys of ShopOrder, ShopOrderLine and ShopOrderLineAllocation are mapped with composite-id mapped=\"true\", so the entity class itself is the identifier. Those classes override Equals and GetHashCode over their key properties, which is an addition beyond the input.",
    "Sku (VARCHAR(32)) is mapped with the AnsiString type. PlacedAt (DATETIME2(3)) is mapped with the DateTime type and the sql-type attribute DATETIME2(3). Decimal columns use precision 18 and scale 4. IsDiscontinued and IsCancelled (BIT) use the boolean type.",
    "Non-nullable reference properties are declared with the null-forgiving initializer = null!, so that the entity files compile without nullable warnings.",
    "The mapping file has no assembly attribute, as required. Class names in it are full names in the Shop namespace.",
    "The input entities are translated into one file (Shop.cs) and one mapping file (Shop.hbm.xml), mirroring the single input file.",
    "No native SQL query is written, so no SqlQuery file is included."
  ]
}
```