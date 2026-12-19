FILE: Group.cs | CSharpEntity
```csharp
namespace Shop;

public class Group
{
    public virtual int GroupId { get; set; }

    public virtual string Name { get; set; } = null!;
}
```

FILE: User.cs | CSharpEntity
```csharp
namespace Shop;

public class User
{
    public virtual int UserId { get; set; }

    public virtual string Login { get; set; } = null!;

    public virtual int GroupId { get; set; }

    public virtual Group Group { get; set; } = null!;
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public virtual int OrderId { get; set; }

    public virtual int UserId { get; set; }

    public virtual User User { get; set; } = null!;

    public virtual decimal UnitPrice { get; set; }

    public virtual int Quantity { get; set; }
}
```

FILE: Setting.cs | CSharpEntity
```csharp
namespace Shop;

public class Setting
{
    public virtual string Key { get; set; } = null!;

    public virtual string? Value { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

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

  <class name="Shop.Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="GroupId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="50" not-null="true" />
  </class>

  <class name="Shop.User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="Login" type="String" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="Int32" insert="false" update="false" />
    <many-to-one name="Group" class="Shop.Group" column="GroupId" not-null="true" />
  </class>

  <class name="Shop.Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="Int32" insert="false" update="false" />
    <many-to-one name="User" class="Shop.User" column="UserId" not-null="true" />
    <property name="UnitPrice" type="Decimal">
      <column name="`Unit Price`" sql-type="decimal(10,2)" not-null="true" />
    </property>
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>

  <class name="Shop.Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" />
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Version" column="Version" type="BinaryBlob" generated="always" insert="false" update="false" />
  </class>

</hibernate-mapping>
```

FILE: FindOrdersOfGroup.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQuery
{
    private const string Sql = """
        SELECT o.[OrderId], u.[Login]
        FROM [{{schema}}].[Order] o
        INNER JOIN [{{schema}}].[User] u ON u.[UserId] = o.[UserId]
        INNER JOIN [{{schema}}].[Group] g ON g.[GroupId] = u.[GroupId]
        WHERE g.[Name] = :groupName
        """;

    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        return session.CreateSQLQuery(Sql)
            .SetParameter("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.sql | SqlQuery
```sql
SELECT o.[OrderId], u.[Login]
FROM [{{schema}}].[Order] o
INNER JOIN [{{schema}}].[User] u ON u.[UserId] = o.[UserId]
INNER JOIN [{{schema}}].[Group] g ON g.[GroupId] = u.[GroupId]
WHERE g.[Name] = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    private const string Sql = """
        SELECT s.[Key], s.[Value]
        FROM [{{schema}}].[Setting] s
        WHERE s.[Key] = :key
        """;

    public static IQuery FindSettingValue(ISession session, string key)
    {
        return session.CreateSQLQuery(Sql)
            .SetParameter("key", key);
    }
}
```

FILE: FindSettingValue.sql | SqlQuery
```sql
SELECT s.[Key], s.[Value]
FROM [{{schema}}].[Setting] s
WHERE s.[Key] = :key
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    private const string Sql = """
        SELECT o.[OrderId], o.[Unit Price] * o.[Quantity]
        FROM [{{schema}}].[Order] o
        """;

    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateSQLQuery(Sql);
    }
}
```

FILE: FindLineAmounts.sql | SqlQuery
```sql
SELECT o.[OrderId], o.[Unit Price] * o.[Quantity]
FROM [{{schema}}].[Order] o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    private const string Sql = """
        SELECT p.[ProductId], p.[Version]
        FROM [{{schema}}].[Products] p
        """;

    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateSQLQuery(Sql);
    }
}
```

FILE: FindProductVersions.sql | SqlQuery
```sql
SELECT p.[ProductId], p.[Version]
FROM [{{schema}}].[Products] p
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not identified by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All four queries are translated as native SQL (session.CreateSQLQuery) rather than HQL or LINQ, to avoid HQL keyword clashes with the entity names Group and Order and to keep the projections as object arrays. The SQL text is inlined as a constant in each C# file and also written to its own .sql file.",
    "Each query method returns IQuery and takes ISession first, then its free variables (groupName, key). Rows are object arrays in projection order; the caller executes the query (e.g. List()).",
    "The SQL is T-SQL, with the schema placeholder {{schema}} written as the schema of every table and used unquoted, assuming it is a plain identifier.",
    "Identifiers that are reserved words or contain spaces (Group, User, Order, Key, Value, Unit Price) are quoted with NHibernate backticks in the mapping and with square brackets in SQL.",
    "No ORDER BY is added, as the source EF queries have none; row comparison is assumed to be order-insensitive or to rely on the same natural order.",
    "The entity classes keep the names of the input. The class named Product is mapped to the table Products, as in the input.",
    "The mapping root has no assembly attribute; class names are fully qualified with the namespace Shop.",
    "Order.UserId and User.GroupId are mapped as read-only properties (insert=false, update=false) over the same columns as the many-to-one associations, since those columns are already mapped by the associations.",
    "Unit Price is mapped as type Decimal with sql-type decimal(10,2); the input's Precision attribute has no NHibernate equivalent beyond this.",
    "Product.Version (ROWVERSION) is mapped as a read-only BinaryBlob property with generated=\"always\", so NHibernate never writes it and reads the database-generated value; no version mapping is used.",
    "Setting.Key is the assigned identifier of the Setting table, as the input declares it as [Key].",
    "Mapped associations use default laziness; the queries do not depend on it since they return scalar projections.",
    "The LINQ provider was not used, so no CSharpLinqQuery files are present; anonymous projection types could not be returned from a method typed IQueryable<TEntity>."
  ]
}
```