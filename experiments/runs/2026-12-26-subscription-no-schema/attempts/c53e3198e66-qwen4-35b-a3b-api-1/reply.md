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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">

  <!--
    {{schema}} is replaced by the caller with the real schema of the database.
    Table and column names are bracket-quoted here because GROUP, USER, ORDER, KEY and VALUE
    are reserved words in T-SQL and, with hbm2ddl.keywords = none, NHibernate adds no quoting.
  -->

  <class name="Shop.Group" table="{{schema}}.[Group]">
    <id name="GroupId" column="GroupId" type="Int32">
      <generator class="native"/>
    </id>
    <property name="Name" column="Name" type="String" length="50"/>
  </class>

  <class name="Shop.User" table="{{schema}}.[User]">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="native"/>
    </id>
    <property name="Login" column="Login" type="String" length="50"/>
    <!--
      The scalar foreign-key property of the source model is mapped read-only next to the
      association, so that every column is written by exactly one mapping.
    -->
    <property name="GroupId" column="GroupId" type="Int32" insert="false" update="false"/>
    <many-to-one name="Group" class="Shop.Group" column="GroupId" not-null="true"/>
  </class>

  <class name="Shop.Order" table="{{schema}}.[Order]">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="native"/>
    </id>
    <property name="UnitPrice" column="[Unit Price]" type="Decimal" precision="10" scale="2"/>
    <property name="Quantity" column="Quantity" type="Int32"/>
    <property name="UserId" column="UserId" type="Int32" insert="false" update="false"/>
    <many-to-one name="User" class="Shop.User" column="UserId" not-null="true"/>
  </class>

  <class name="Shop.Setting" table="{{schema}}.[Setting]">
    <id name="Key" column="[Key]" type="String" length="50">
      <generator class="assigned"/>
    </id>
    <property name="Value" column="Value" type="String" length="200"/>
  </class>

  <class name="Shop.Product" table="{{schema}}.[Products]">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="native"/>
    </id>
    <!-- The source model marks this byte[] as a [Timestamp]; it is a rowversion column. -->
    <property name="Version" column="Version" type="Binary"/>
    <property name="Name" column="Name" type="String" length="100"/>
  </class>

</hibernate-mapping>
```

FILE: FindOrdersOfGroup.query.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroup
{
    public static IQuery FindOrdersOfGroup(ISession session, string groupName) =>
        session.CreateSQLQuery(
                "SELECT [o].[OrderId], [u].[Login] " +
                "FROM {{schema}}.[Order] AS [o] " +
                "INNER JOIN {{schema}}.[User] AS [u] ON [o].[UserId] = [u].[UserId] " +
                "INNER JOIN {{schema}}.[Group] AS [g] ON [u].[GroupId] = [g].[GroupId] " +
                "WHERE [g].[Name] = :groupName")
            .SetString("groupName", groupName);
}
```

FILE: FindOrdersOfGroup.sql | SqlQuery

```sql
SELECT [o].[OrderId], [u].[Login]
FROM {{schema}}.[Order] AS [o]
INNER JOIN {{schema}}.[User] AS [u] ON [o].[UserId] = [u].[UserId]
INNER JOIN {{schema}}.[Group] AS [g] ON [u].[GroupId] = [g].[GroupId]
WHERE [g].[Name] = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValue
{
    public static IQuery FindSettingValue(ISession session, string key) =>
        session.CreateSQLQuery(
                "SELECT [s].[Key], [s].[Value] " +
                "FROM {{schema}}.[Setting] AS [s] " +
                "WHERE [s].[Key] = :key")
            .SetString("key", key);
}
```

FILE: FindSettingValue.sql | SqlQuery

```sql
SELECT [s].[Key], [s].[Value]
FROM {{schema}}.[Setting] AS [s]
WHERE [s].[Key] = :key
```

FILE: FindLineAmounts.query.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmounts
{
    public static IQuery FindLineAmounts(ISession session) =>
        session.CreateSQLQuery(
            "SELECT [o].[OrderId], [o].[Unit Price] * [o].[Quantity] " +
            "FROM {{schema}}.[Order] AS [o]");
}
```

FILE: FindLineAmounts.sql | SqlQuery

```sql
SELECT [o].[OrderId], [o].[Unit Price] * [o].[Quantity]
FROM {{schema}}.[Order] AS [o]
```

FILE: FindProductVersions.query.cs | CSharpQuery

```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersions
{
    public static IQuery FindProductVersions(ISession session) =>
        session.CreateSQLQuery(
            "SELECT [p].[ProductId], [p].[Version] " +
            "FROM {{schema}}.[Products] AS [p]");
}
```

FILE: FindProductVersions.sql | SqlQuery

```sql
SELECT [p].[ProductId], [p].[Version]
FROM {{schema}}.[Products] AS [p]
```

REPORT:

```json
{
  "model": "Anthropic Claude model; the exact version string is not visible to me from this message, so I cannot state it reliably.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no NHibernate counterpart: NHibernate has no DbContext, so the DbSet-to-table mapping lives in Shop.hbm.xml and each query method receives the open ISession instead of the context. No file was emitted for it, so that no class outside the allowed roles appears in the build.",
    "Shop.cs keeps the five entity classes of the input (Group, User, Order, Setting, Product) with the same property names and types, all mapped properties public virtual and no attributes; the DataAnnotations and EF attributes are replaced by the mapping document.",
    "The queries are written as native SQL with session.CreateSQLQuery rather than HQL or NHibernate LINQ, because the entity names (Order, Group, User, Setting) coincide with reserved words of the HQL tokenizer and of T-SQL, which makes an HQL text ambiguous; native SQL reproduces exactly the statements Entity Framework emits for these projections.",
    "Every query method returns IQuery as the required shape states; for the two queries with a free variable the parameter is set before returning (IQuery.SetString) and is not listed in the caller's comparison.",
    "Native SQL rows come back as object[] whose values are in the order of the members of the source projection: OrderId, Login; Key, Value; OrderId, Amount; ProductId, Version.",
    "Table and column names are bracket-quoted in the mapping and in the SQL because GROUP, USER, ORDER, KEY, VALUE and 'Unit Price' need quoting in T-SQL and hbm2ddl.keywords = none means NHibernate quotes nothing itself. The schema is written as {{schema}} in every table reference, in the hbm table attributes and in the SQL text.",
    "FindOrdersOfGroup uses INNER JOINs for Order->User and User->Group, matching the INNER JOIN Entity Framework generates for the required (non-nullable foreign key) navigations of the source model; the associations are declared not-null in the mapping for the same reason.",
    "The scalar foreign-key properties User.GroupId and Order.UserId are mapped read-only (insert=false update=false) next to the many-to-one that owns the same column, so that every property of the source model stays mapped while no column is written by two mappings.",
    "Product.Version is mapped as an ordinary Binary property (the column is a rowversion) and not as an NHibernate <version> element, because the queries only read it and a <version> element would turn it into a concurrency column of the entity.",
    "No not-null is declared on plain scalar properties: with conforming data the columns are NOT NULL anyway, and this avoids NHibernate wrapping those column types in a null-checking type on read.",
    "The id generators (native for the identity columns, assigned for the Setting key) are declared only to make the mapping valid; nothing in the translated code writes to the database.",
    "Class names in the mapping are the full names (Shop.Group, Shop.User, ...) because the mapping document carries no assembly attribute and the caller's build supplies its own assembly.",
    "Query file names are kept exactly as in the input (FindOrdersOfGroup.query.cs, FindSettingValue.query.cs, FindLineAmounts.query.cs, FindProductVersions.query.cs) so that the method names match the file names, and each native statement is added beside it as FindXxx.sql.",
    "No session factory, configuration, connection string, schema generation or DDL is produced, and nothing in the answer creates, alters or drops any table."
  ]
}
```