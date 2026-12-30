FILE: Shop.cs | CSharpEntity
```csharp
namespace Shop;

public class Group
{
    public virtual int GroupId { get; set; }

    public virtual string Name { get; set; } = null!;
}

public class User
{
    public virtual int UserId { get; set; }

    public virtual string Login { get; set; } = null!;

    public virtual int GroupId { get; set; }

    public virtual Group Group { get; set; } = null!;
}

public class Order
{
    public virtual int OrderId { get; set; }

    public virtual int UserId { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual decimal UnitPrice { get; set; }

    public virtual int Quantity { get; set; }
}

public class Setting
{
    public virtual string Key { get; set; } = null!;

    public virtual string? Value { get; set; }
}

public class Product
{
    public virtual int ProductId { get; set; }

    public virtual string Name { get; set; } = null!;

    public virtual byte[] Version { get; set; } = null!;
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Group" table="[Group]" schema="{{schema}}">
    <id name="GroupId" column="[GroupId]" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="[Name]" type="String" length="50" not-null="true" />
  </class>
  <class name="User" table="[User]" schema="{{schema}}">
    <id name="UserId" column="[UserId]" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="[Login]" type="String" length="50" not-null="true" />
    <property name="GroupId" column="[GroupId]" type="Int32" not-null="true" />
  </class>
  <class name="Order" table="[Order]" schema="{{schema}}">
    <id name="OrderId" column="[OrderId]" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="[UserId]" type="Int32" not-null="true" />
    <property name="UnitPrice" column="[Unit Price]" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="[Quantity]" type="Int32" not-null="true" />
  </class>
  <class name="Setting" table="[Setting]" schema="{{schema}}">
    <id name="Key" column="[Key]" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="[Value]" type="String" length="200" />
  </class>
  <class name="Product" table="[Products]" schema="{{schema}}">
    <id name="ProductId" column="[ProductId]" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="[Name]" type="String" length="100" not-null="true" />
    <version name="Version" column="[Version]" type="Binary" length="8" />
  </class>
</hibernate-mapping>
```

FILE: FindOrdersOfGroupQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQuery
{
    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        return session.CreateSQLQuery(
                "select o.[OrderId], u.[Login] "
                + "from [{{schema}}].[Order] as o "
                + "inner join [{{schema}}].[User] as u on u.[UserId] = o.[UserId] "
                + "inner join [{{schema}}].[Group] as g on g.[GroupId] = u.[GroupId] "
                + "where g.[Name] = :groupName")
            .SetParameter("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.sql | SqlQuery
```sql
select o.[OrderId], u.[Login]
from [{{schema}}].[Order] as o
inner join [{{schema}}].[User] as u on u.[UserId] = o.[UserId]
inner join [{{schema}}].[Group] as g on g.[GroupId] = u.[GroupId]
where g.[Name] = :groupName
```

FILE: FindSettingValueQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        return session.CreateSQLQuery(
                "select s.[Key], s.[Value] "
                + "from [{{schema}}].[Setting] as s "
                + "where s.[Key] = :key")
            .SetParameter("key", key);
    }
}
```

FILE: FindSettingValue.sql | SqlQuery
```sql
select s.[Key], s.[Value]
from [{{schema}}].[Setting] as s
where s.[Key] = :key
```

FILE: FindLineAmountsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateSQLQuery(
            "select o.[OrderId], o.[Unit Price] * o.[Quantity] as [Amount] "
            + "from [{{schema}}].[Order] as o");
    }
}
```

FILE: FindLineAmounts.sql | SqlQuery
```sql
select o.[OrderId], o.[Unit Price] * o.[Quantity] as [Amount]
from [{{schema}}].[Order] as o
```

FILE: FindProductVersionsQuery.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateSQLQuery(
            "select p.[ProductId], p.[Version] "
            + "from [{{schema}}].[Products] as p");
    }
}
```

FILE: FindProductVersions.sql | SqlQuery
```sql
select p.[ProductId], p.[Version]
from [{{schema}}].[Products] as p
```

REPORT:

```json
{
  "model": "Qwen (Qwen3 series), Alibaba Group; the exact version string was not supplied by the harness",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All four queries are written as native SQL (ISession.CreateSQLQuery) rather than HQL or NHibernate LINQ: the entity names Group, User and Order are T-SQL reserved words and are also risky HQL keywords, and with hbm2ddl.keywords = none NHibernate quotes nothing by itself. Hand-written T-SQL with explicit bracket quoting is the only form whose generated SQL I can guarantee matches EF Core's.",
    "Every table and column identifier is bracket-quoted, both in the mapping (table=\"[Group]\", column=\"[Unit Price]\") and in the SQL text, because GROUP, USER, ORDER and KEY are reserved in T-SQL and \"Unit Price\" contains a space. The bracketed names are only used for SQL generation; HQL/LINQ property names are unaffected.",
    "The mapping schema attribute and every SQL statement carry {{schema}} literally, as required; it is replaced before compilation.",
    "All identifiers use <generator class=\"assigned\" /> because no column in the DDL is IDENTITY.",
    "The navigation properties User.Group and Order.User are kept on the entity classes but are deliberately left unmapped: mapping them as <many-to-one> would map the same [GroupId] / [UserId] column a second time, which Hibernate-family mapping may reject as a repeated column. The joins are expressed explicitly in the SQL instead. NHibernate ignores CLR properties that the mapping does not mention, so the session factory still builds.",
    "Product.Version (EF [Timestamp] over a ROWVERSION column) is mapped as <version name=\"Version\" type=\"Binary\" length=\"8\" /> rather than with a rowversion/timestamp type name, since the queries never load the entity through the mapping; the column is selected raw in SQL, so the caller receives the byte[] that ADO.NET returns for a rowversion column, exactly as EF Core does.",
    "FindOrdersOfGroup uses INNER JOINs. The source navigates required (non-nullable) relationships and both FK columns are NOT NULL with foreign keys, so an inner join yields exactly the rows EF Core's translation yields.",
    "FindLineAmounts computes [Unit Price] * [Quantity] in the database, as EF Core does; the result type is decimal(20,2), the same expression EF Core sends.",
    "No ORDER BY was added: none of the source queries fixes a row order.",
    "Parameter names are the free variables of the source queries: groupName for FindOrdersOfGroup, key for FindSettingValue; they are bound with IQuery.SetParameter.",
    "ShopContext.cs has no counterpart among the allowed roles: the answer may not contain a session factory, configuration or connection string, and the DbSet properties are replaced by the per-query ISession parameters. Only its five entity sets are reflected, in Shop.cs and Shop.hbm.xml.",
    "Query class names follow the example's convention (<Method>Query.cs holding the static class <Method>Query with the method <Method>), and each native SQL statement is repeated as a .sql file beside its query file.",
    "Setting.Value stays nullable (string?), and the EF non-nullable strings are declared with = null! so the file compiles with nullable reference types enabled.",
    "No tool was used and no source, memory, project or file outside this message was consulted."
  ]
}
```