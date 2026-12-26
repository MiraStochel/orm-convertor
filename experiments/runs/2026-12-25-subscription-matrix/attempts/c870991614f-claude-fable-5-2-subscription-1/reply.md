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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is ShopOrder other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId);
    }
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

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is ShopOrderLine other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber);
    }
}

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

        return obj is ShopOrderLineAllocation other
            && CompanyId == other.CompanyId
            && OrderId == other.OrderId
            && LineNumber == other.LineNumber
            && AllocationId == other.AllocationId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CompanyId, OrderId, LineNumber, AllocationId);
    }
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
    <id name="CustomerId" column="CustomerId" type="Int32">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Notes" column="Notes" type="String" length="400" not-null="false" />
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
    <property name="Description" column="Description" type="String" length="200" not-null="true" />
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
    <property name="Notes" column="Notes" type="String" length="400" not-null="false" />
  </class>

  <class name="ShopProduct" table="ShopProducts" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ProductName" column="ProductName" type="String" length="100" not-null="true" />
    <property name="Sku" column="Sku" type="AnsiString" length="32" not-null="true" />
    <property name="UnitPrice" column="UnitPrice" type="Decimal" precision="18" scale="4" not-null="true" />
    <property name="IsDiscontinued" column="IsDiscontinued" type="Boolean" not-null="true" />
  </class>

  <class name="ShopDepartment" table="ShopDepartments" schema="{{schema}}">
    <id name="DepartmentId" column="DepartmentId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="ParentDepartmentId" column="ParentDepartmentId" type="Int32" not-null="false" />
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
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

FILE: FindResult.query.cs | CSharpQuery
```csharp
using System.Text;
using NHibernate;

namespace Shop;

public static class FindResultQuery
{
    public static IQuery FindResult(ISession session, string prefix)
    {
        const string hql = "from ShopProduct p where p.ProductName like :prefix escape '\\'";

        string? pattern;
        if (prefix is null)
        {
            pattern = null;
        }
        else if (prefix.Length == 0)
        {
            pattern = "%";
        }
        else
        {
            var builder = new StringBuilder(prefix.Length + 8);
            foreach (var c in prefix)
            {
                if (c == '%' || c == '_' || c == '[' || c == '\\')
                {
                    builder.Append('\\');
                }

                builder.Append(c);
            }

            builder.Append('%');
            pattern = builder.ToString();
        }

        return session.CreateQuery(hql).SetString("prefix", pattern);
    }
}
```

FILE: FindResult.hql | HqlQuery
```hql
from ShopProduct p where p.ProductName like :prefix escape '\'
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder containing the user's e-mail address; it was ignored and is not used anywhere in the answer.",
    "The interface supplied environment information (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name reported above."
  ],
  "assumptions": [
    "EF Core 10 on SQL Server translates StartsWith with a parameter to [ProductName] LIKE @prefix_startswith ESCAPE N'\\', where the parameter value is built client-side: null stays null, the empty string becomes '%', and otherwise the characters %, _, [ and \\ are prefixed with \\ and '%' is appended. The query method reproduces this pattern construction and the HQL uses LIKE ... ESCAPE '\\', so wildcard characters in prefix are matched literally, as in the source.",
    "NHibernate's own LINQ StartsWith was not used because it does not escape LIKE wildcards in the argument and would return different rows for prefixes containing %, _ or [.",
    "A null prefix yields no rows (LIKE NULL), as in the source; the parameter is declared as non-nullable string as the caller passes a string, but null is handled.",
    "The parameter is bound as a Unicode string (nvarchar(4000)), the same parameter type EF Core sends for the nvarchar column ProductName; comparison uses the collation of the column.",
    "The query class is named FindResultQuery because a C# class cannot contain a method with the same name as the class; the method keeps the name FindResult. The query file keeps the input file name FindResult.query.cs.",
    "All entity classes stay in one file Shop.cs and are mapped in one document Shop.hbm.xml; all seven tables are mapped although only ShopProducts is queried.",
    "The schema is written unquoted as schema=\"{{schema}}\" as the task prescribes; it is assumed that the real schema name is a regular T-SQL identifier that needs no quoting. No table or column name of the input is a T-SQL reserved word, so none is quoted.",
    "Identifier generators follow the existing tables: identity for ShopCustomers.CustomerId (IDENTITY column), assigned for all other keys (no IDENTITY in the DDL), although EF Core's convention would mark single int keys as generated on add; this does not affect reads.",
    "Composite primary keys are mapped as composite-id with key-property elements on the entity itself, and those entities override Equals and GetHashCode over their key properties, as NHibernate expects.",
    "Sku is mapped as AnsiString(32) to match the VARCHAR(32) column; EF Core would treat it as nvarchar by default, which makes no difference to the rows read.",
    "No associations are mapped because the input model declares no navigation properties; foreign key columns are mapped as plain scalar properties.",
    "Non-nullable string properties are initialised with null! only to avoid nullable-reference warnings; this changes no behaviour.",
    "HQL treats the backslash inside a quoted string literally (only '' is an escape), so escape '\\' in the C# string reaches SQL Server as ESCAPE '\\' with a single backslash character."
  ]
}
```