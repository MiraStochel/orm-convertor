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

  <class name="Shop.Group" table="[{{schema}}].[Group]">
    <id name="GroupId" column="[GroupId]" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="[Name]" type="String" length="50" not-null="true" />
  </class>

  <class name="Shop.User" table="[{{schema}}].[User]">
    <id name="UserId" column="[UserId]" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="[Login]" type="String" length="50" not-null="true" />
    <property name="GroupId" column="[GroupId]" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="Group" column="[GroupId]" class="Shop.Group" not-null="true" />
  </class>

  <class name="Shop.Order" table="[{{schema}}].[Order]">
    <id name="OrderId" column="[OrderId]" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="[UserId]" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="User" column="[UserId]" class="Shop.User" not-null="true" />
    <property name="UnitPrice" column="[Unit Price]" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="[Quantity]" type="Int32" not-null="true" />
  </class>

  <class name="Shop.Setting" table="[{{schema}}].[Setting]">
    <id name="Key" column="[Key]" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="[Value]" type="String" length="200" />
  </class>

  <class name="Shop.Product" table="[{{schema}}].[Products]">
    <id name="ProductId" column="[ProductId]" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="[Name]" type="String" length="100" not-null="true" />
    <property name="Version" column="[Version]" not-null="true" />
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
        string sql =
            "SELECT o.[OrderId], u.[Login] " +
            "FROM [{{schema}}].[Order] AS o " +
            "INNER JOIN [{{schema}}].[User] AS u ON u.[UserId] = o.[UserId] " +
            "INNER JOIN [{{schema}}].[Group] AS g ON g.[GroupId] = u.[GroupId] " +
            "WHERE g.[Name] = @groupName";

        IQuery query = session.CreateSQLQuery(sql);
        query.SetParameter("groupName", groupName);
        return query;
    }
}
```

FILE: FindOrdersOfGroup.sql | SqlQuery
```sql
SELECT o.[OrderId], u.[Login]
FROM [{{schema}}].[Order] AS o
INNER JOIN [{{schema}}].[User] AS u ON u.[UserId] = o.[UserId]
INNER JOIN [{{schema}}].[Group] AS g ON g.[GroupId] = u.[GroupId]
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
        string sql =
            "SELECT s.[Key], s.[Value] " +
            "FROM [{{schema}}].[Setting] AS s " +
            "WHERE s.[Key] = @key";

        IQuery query = session.CreateSQLQuery(sql);
        query.SetParameter("key", key);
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
        string sql =
            "SELECT o.[OrderId], (o.[Unit Price] * o.[Quantity]) AS [Amount] " +
            "FROM [{{schema}}].[Order] AS o";

        IQuery query = session.CreateSQLQuery(sql);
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
        string sql =
            "SELECT p.[ProductId], p.[Version] " +
            "FROM [{{schema}}].[Products] AS p";

        IQuery query = session.CreateSQLQuery(sql);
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
  "model": "Qwen (Alibaba's Qwen large language model); the exact version string was not disclosed to me, so I cannot state it reliably.",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext has no counterpart in the requested answer shape (there is no role for a context/DbContext class); the open ISession passed to each query method replaces it. All DbSet members are represented by the mapped entity classes instead.",
    "Because hbm2ddl.keywords is 'none' and Group, User, Order, Key, Value and 'Unit Price' are T-SQL keywords or contain a space, every table and column name is written already delimited with [ ] in both the mapping documents and the SQL text, so NHibernate emits valid T-SQL without adding quotes of its own.",
    "The schema is written inside the table attribute (table=\"[{{schema}}].[Group]\") rather than through a separate schema attribute, so the qualified, delimited name is used verbatim whatever NHibernate does with a separate schema setting; no default_schema is set by the caller, so no prefix is added.",
    "The four queries are translated as native SQL (ISession.CreateSQLQuery) instead of HQL: the entity names Group, User, Order and the column names Key and 'Unit Price' cannot be relied upon to survive HQL tokenising or NHibernate's SQL generation unquoted, whereas native SQL keeps them valid. Each native query returns its rows as object arrays whose values follow the source projection order (OrderId, Login; Key, Value; OrderId, Amount; ProductId, Version).",
    "Native SQL parameters are written as @name (T-SQL style) and bound with IQuery.SetParameter using the same name without the @, matching the source free variables groupName and key.",
    "ISession.CreateSQLQuery(string) returning IQuery is assumed to exist in NHibernate 5.7.0; the methods return the IQuery with parameters already set, as required.",
    "Ids use <generator class=\"assigned\"/> because no column of the input tables is an IDENTITY column; nothing is ever inserted or updated by the translated code.",
    "The scalar foreign-key properties User.GroupId and Order.UserId are mapped in addition to the many-to-one associations, marked insert=\"false\" update=\"false\" so the association owns the column for writes; this keeps the EF model (scalar FK plus navigation) fully represented.",
    "Product.Version (ROWVERSION) is mapped as an ordinary byte[] property with no explicit type attribute, so NHibernate derives the binary type from the CLR property type; I avoided naming a type I could not verify. It is deliberately not declared as <version>, since no entity is written by the translated code.",
    "No ORDER BY was added: the source queries have no ordering, and the SQL keeps the same shape (single-table scan, or the same join order driven by Order) so the returned rows match the EF-generated statements.",
    "Property access is left at NHibernate's default, which works with the public virtual get/set properties of the entity classes; class-level lazy is left at its default since all queries are read-only projections.",
    "Each query file declares one public static class whose name equals the query file base name and the method name (e.g. FindOrdersOfGroup.FindOrdersOfGroup), the spelling the caller's naming rule implies.",
    "The hibernate-mapping root carries no assembly attribute; the classes are named with their namespace (Shop.Group, Shop.User, Shop.Order, Shop.Setting, Shop.Product) on the assumption that the caller supplies/replaces the assembly name for type resolution."
  ]
}
```