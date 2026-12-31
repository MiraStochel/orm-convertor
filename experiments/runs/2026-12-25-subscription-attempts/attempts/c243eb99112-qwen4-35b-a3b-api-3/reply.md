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
  <class name="Shop.Group" table="[Group]" schema="{{schema}}">
    <id name="GroupId" column="[GroupId]">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="[Name]" not-null="true" length="50"/>
  </class>
  <class name="Shop.User" table="[User]" schema="{{schema}}">
    <id name="UserId" column="[UserId]">
      <generator class="assigned"/>
    </id>
    <property name="Login" column="[Login]" not-null="true" length="50"/>
    <property name="GroupId" column="[GroupId]" not-null="true"/>
    <many-to-one name="Group" column="[GroupId]" class="Shop.Group" not-null="true" insert="false" update="false"/>
  </class>
  <class name="Shop.Order" table="[Order]" schema="{{schema}}">
    <id name="OrderId" column="[OrderId]">
      <generator class="assigned"/>
    </id>
    <property name="UserId" column="[UserId]" not-null="true"/>
    <many-to-one name="User" column="[UserId]" class="Shop.User" not-null="true" insert="false" update="false"/>
    <property name="UnitPrice" column="[Unit Price]" not-null="true" precision="10" scale="2"/>
    <property name="Quantity" column="[Quantity]" not-null="true"/>
  </class>
  <class name="Shop.Setting" table="[Setting]" schema="{{schema}}">
    <id name="Key" column="[Key]" length="50">
      <generator class="assigned"/>
    </id>
    <property name="Value" column="[Value]" length="200"/>
  </class>
  <class name="Shop.Product" table="[Products]" schema="{{schema}}">
    <id name="ProductId" column="[ProductId]">
      <generator class="assigned"/>
    </id>
    <property name="Name" column="[Name]" not-null="true" length="100"/>
    <property name="Version" column="[Version]" not-null="true"/>
  </class>
</hibernate-mapping>
```
FILE: FindOrdersOfGroup.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQuery
{
    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        const string sql = @"
SELECT o.[OrderId], u.[Login]
FROM [{{schema}}].[Order] AS o
INNER JOIN [{{schema}}].[User] AS u ON o.[UserId] = u.[UserId]
INNER JOIN [{{schema}}].[Group] AS g ON u.[GroupId] = g.[GroupId]
WHERE g.[Name] = :groupName";
        return session.CreateSQLQuery(sql).SetString("groupName", groupName);
    }
}
```
FILE: FindOrdersOfGroup.sql | SqlQuery
```sql
SELECT o.[OrderId], u.[Login]
FROM [{{schema}}].[Order] AS o
INNER JOIN [{{schema}}].[User] AS u ON o.[UserId] = u.[UserId]
INNER JOIN [{{schema}}].[Group] AS g ON u.[GroupId] = g.[GroupId]
WHERE g.[Name] = :groupName
```
FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        const string sql = @"
SELECT s.[Key], s.[Value]
FROM [{{schema}}].[Setting] AS s
WHERE s.[Key] = :key";
        return session.CreateSQLQuery(sql).SetString("key", key);
    }
}
```
FILE: FindSettingValue.sql | SqlQuery
```sql
SELECT s.[Key], s.[Value]
FROM [{{schema}}].[Setting] AS s
WHERE s.[Key] = :key
```
FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        const string sql = @"
SELECT o.[OrderId], o.[Unit Price] * o.[Quantity] AS [Amount]
FROM [{{schema}}].[Order] AS o";
        return session.CreateSQLQuery(sql);
    }
}
```
FILE: FindLineAmounts.sql | SqlQuery
```sql
SELECT o.[OrderId], o.[Unit Price] * o.[Quantity] AS [Amount]
FROM [{{schema}}].[Order] AS o
```
FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        const string sql = @"
SELECT p.[ProductId], p.[Version]
FROM [{{schema}}].[Products] AS p";
        return session.CreateSQLQuery(sql);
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
    "ShopContext.cs has no NHibernate counterpart in the requested roles (the caller builds the session factory and passes an ISession), so it is not translated.",
    "All four queries are written as native SQL through ISession.CreateSQLQuery so that the {{schema}} qualifier and bracket-quoted T-SQL identifiers are controlled directly; named parameters use NHibernate's :name form.",
    "The five entity classes are kept together in one file (Shop.cs) in the file-scoped namespace Shop.",
    "Every mapped class carries schema=\"{{schema}}\" and uses bracket-quoted table and column names; {{schema}} is replaced with the real schema before compilation.",
    "The ROWVERSION property Version is mapped as an ordinary property and its NHibernate type is inferred from the byte[] CLR type.",
    "Scalar foreign-key properties (GroupId, UserId) are mapped alongside their many-to-one associations; each association is marked insert=\"false\" update=\"false\" so the scalar property remains the writable mapping."
  ]
}
```