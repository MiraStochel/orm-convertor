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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" schema="{{schema}}">

  <class name="Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="GroupId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" type="String">
      <column name="Name" length="50" not-null="true" />
    </property>
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" type="String">
      <column name="`Login`" length="50" not-null="true" />
    </property>
    <property name="GroupId" column="GroupId" type="Int32" insert="false" update="false" not-null="true" />
    <many-to-one name="Group" class="Group" column="GroupId" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="Int32" insert="false" update="false" not-null="true" />
    <many-to-one name="User" class="User" column="UserId" not-null="true" />
    <property name="UnitPrice" type="Decimal">
      <column name="`Unit Price`" precision="10" scale="2" not-null="true" />
    </property>
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" type="String">
      <column name="`Key`" length="50" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Value" type="String">
      <column name="`Value`" length="200" not-null="false" />
    </property>
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" generated="always" unsaved-value="null" type="BinaryBlob">
      <column name="`Version`" not-null="false" sql-type="timestamp" />
    </version>
    <property name="Name" type="String">
      <column name="Name" length="100" not-null="true" />
    </property>
  </class>

</hibernate-mapping>
```

FILE: FindOrdersOfGroup.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQuery
{
    private const string Hql =
        "select o.OrderId, u.Login " +
        "from Shop.Order o " +
        "inner join o.User u " +
        "inner join u.Group g " +
        "where g.Name = :groupName";

    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        return session.CreateQuery(Hql)
            .SetParameter("groupName", groupName, NHibernateUtil.String);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```sql
select o.OrderId, u.Login from Shop.Order o inner join o.User u inner join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    private const string Hql =
        "select s.Key, s.Value " +
        "from Shop.Setting s " +
        "where s.Key = :key";

    public static IQuery FindSettingValue(ISession session, string key)
    {
        return session.CreateQuery(Hql)
            .SetParameter("key", key, NHibernateUtil.String);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```sql
select s.Key, s.Value from Shop.Setting s where s.Key = :key
```

FILE: FindLineAmounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    private const string Hql =
        "select o.OrderId, o.UnitPrice * o.Quantity " +
        "from Shop.Order o";

    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```sql
select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o
```

FILE: FindProductVersions.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    private const string Hql =
        "select p.ProductId, p.Version " +
        "from Shop.Product p";

    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```sql
select p.ProductId, p.Version from Shop.Product p
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's email address as system context; it was ignored, not used in the translation and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, date); it was ignored."
  ],
  "assumptions": [
    "The query classes are named <MethodName>Query (e.g. FindOrdersOfGroupQuery), because C# does not allow a member to have the same name as its enclosing class; each method keeps the exact query name.",
    "The query source files are named <MethodName>.cs, because the role CSharpQuery requires the .cs extension.",
    "The mapping uses namespace=\"Shop\" on the root element and no assembly attribute; the caller supplies the assembly name.",
    "Reserved or potentially conflicting identifiers (Group, User, Order, Setting, Products, Key, Value, Login, Version, 'Unit Price') are quoted with backticks, which NHibernate renders as [..] for SQL Server; the schema {{schema}} is written unquoted on every class.",
    "The User.GroupId and Order.UserId foreign-key scalars are mapped as read-only properties (insert=false, update=false) on the same column as the many-to-one association, mirroring EF Core's FK property plus navigation.",
    "All primary keys use the 'assigned' generator because the tables have no IDENTITY columns.",
    "Product.Version (ROWVERSION) is mapped as a database-generated version (type BinaryBlob, generated=always), corresponding to EF Core's [Timestamp] concurrency token; the query returns it as byte[].",
    "Required navigations translate to inner joins, as EF Core uses for required relationships, so FindOrdersOfGroup uses explicit inner joins.",
    "Entity names in HQL are fully qualified (Shop.Order, Shop.Setting, Shop.Product) to avoid clashes with the HQL keyword 'order'.",
    "FindLineAmounts returns UnitPrice * Quantity as a decimal; the value equals the EF Core result even though SQL Server may widen the precision of the product.",
    "Parameters are bound with NHibernateUtil.String so that the SQL comparison matches EF Core's nvarchar parameter."
  ]
}
```