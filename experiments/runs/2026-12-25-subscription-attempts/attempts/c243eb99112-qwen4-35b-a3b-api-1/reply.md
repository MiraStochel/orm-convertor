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
  <class name="Shop.Group" table="Group" schema="{{schema}}">
    <id name="GroupId" column="GroupId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" type="String" length="50" not-null="true"/>
  </class>

  <class name="Shop.User" table="User" schema="{{schema}}">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Login" column="Login" type="String" length="50" not-null="true"/>
    <many-to-one name="Group" column="GroupId" class="Shop.Group" not-null="true"/>
  </class>

  <class name="Shop.Order" table="Order" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="UnitPrice" column="Unit Price" type="Decimal" precision="10" scale="2" not-null="true"/>
    <property name="Quantity" column="Quantity" type="Int32" not-null="true"/>
    <many-to-one name="User" column="UserId" class="Shop.User" not-null="true"/>
  </class>

  <class name="Shop.Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="Key" type="String" length="50">
      <generator class="assigned"/>
    </id>
    <property name="Value" column="Value" type="String" length="200"/>
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true"/>
    <property name="Version" column="Version" type="Binary" not-null="true"/>
  </class>
</hibernate-mapping>
```
FILE: FindOrdersOfGroup.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroup
{
    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        var query = session.CreateSQLQuery(
            "SELECT o.[OrderId], u.[Login] " +
            "FROM [{{schema}}].[Order] AS o " +
            "INNER JOIN [{{schema}}].[User] AS u ON o.[UserId] = u.[UserId] " +
            "INNER JOIN [{{schema}}].[Group] AS g ON u.[GroupId] = g.[GroupId] " +
            "WHERE g.[Name] = @groupName");
        query.SetString("groupName", groupName);
        return query;
    }
}
```
FILE: FindOrdersOfGroup.sql | SqlQuery
```sql
SELECT o.[OrderId], u.[Login]
FROM [{{schema}}].[Order] AS o
INNER JOIN [{{schema}}].[User] AS u ON o.[UserId] = u.[UserId]
INNER JOIN [{{schema}}].[Group] AS g ON u.[GroupId] = g.[GroupId]
WHERE g.[Name] = @groupName
```
FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValue
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        var query = session.CreateSQLQuery(
            "SELECT s.[Key], s.[Value] " +
            "FROM [{{schema}}].[Setting] AS s " +
            "WHERE s.[Key] = @key");
        query.SetString("key", key);
        return query;
    }
}
```
FILE: FindSettingValue.sql | SqlQuery
```sql
SELECT s.[Key], s.[Value]
FROM [{{schema}}].[Setting] AS s
WHERE s.[Key] = @key
```
FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmounts
{
    public static IQuery FindLineAmounts(ISession session)
    {
        var query = session.CreateSQLQuery(
            "SELECT o.[OrderId], (o.[Unit Price] * o.[Quantity]) AS [Amount] " +
            "FROM [{{schema}}].[Order] AS o");
        return query;
    }
}
```
FILE: FindLineAmounts.sql | SqlQuery
```sql
SELECT o.[OrderId], (o.[Unit Price] * o.[Quantity]) AS [Amount]
FROM [{{schema}}].[Order] AS o
```
FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersions
{
    public static IQuery FindProductVersions(ISession session)
    {
        var query = session.CreateSQLQuery(
            "SELECT p.[ProductId], p.[Version] " +
            "FROM [{{schema}}].[Products] AS p");
        return query;
    }
}
```
FILE: FindProductVersions.sql | SqlQuery
```sql
SELECT p.[ProductId], p.[Version]
FROM [{{schema}}].[Products] AS p
```
REPORT:

```json
{
  "model": "Qwen",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext.cs has no counterpart in the required output roles (the caller supplies ISession and builds the session factory); its DbSet<T> members correspond exactly to the entity classes emitted in Shop.cs, so no separate file was produced for it.",
    "The queries are written as native SQL (ISession.CreateSQLQuery, role CSharpQuery plus a SqlQuery file, no HqlQuery) because the table names Group, User and Order are T-SQL reserved words and, with hbm2ddl.keywords = none, NHibernate does not quote reserved words. Native SQL lets every schema/table/column identifier be bracketed explicitly so the generated T-SQL is valid and returns the same rows.",
    "Each <class> in Shop.hbm.xml carries schema=\"{{schema}}\"; type references are namespace-qualified but carry no assembly (Shop.Group, Shop.User, ...) because the caller's build supplies the assembly name.",
    "The scalar foreign-key properties User.GroupId and Order.UserId are intentionally left unmapped; the same columns are mapped through the many-to-one navigations User.Group and Order.User. This avoids mapping one column twice while still covering every column of every table.",
    "Primary keys (integer and string) use the <generator class=\"assigned\"/> because the supplied DDL declares no IDENTITY columns; this does not affect the SELECT-only translated queries.",
    "Product.Version (a ROWVERSION / [Timestamp] concurrency token) is mapped as an ordinary Binary property rather than a <version> element, because the translated queries only read the column and the mapping is never used to generate SQL for these queries.",
    "SQL parameters appear as @name in the statement text and are set with the bare name via IQuery.SetString(\"name\", ...), relying on the MicrosoftDataSqlClientDriver's '@' parameter name prefix.",
    "No ORDER BY was added: none of the source queries orders its rows, so row ordering is left to the database in both translations.",
    "The .sql/.hql companion files mirror the statement embedded in the corresponding .cs method; the compiled method uses the inline statement so it is self-contained."
  ]
}
```