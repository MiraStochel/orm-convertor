FILE: ShopEntities.cs | CSharpEntity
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

  <class name="Shop.Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="GroupId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
  </class>

  <class name="Shop.User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Login" column="Login" type="string" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="int" insert="false" update="false" />
    <many-to-one name="Group" class="Shop.Group" column="GroupId" not-null="true" />
  </class>

  <class name="Shop.Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="int" insert="false" update="false" />
    <many-to-one name="User" class="Shop.User" column="UserId" not-null="true" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="`Unit Price`" precision="10" scale="2" />
    </property>
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
  </class>

  <class name="Shop.Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" type="string" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="string" length="200" />
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <version name="Version" column="Version" type="BinaryBlob" generated="always" unsaved-value="undefined" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindOrdersOfGroup.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQueries
{
    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        const string hql = "select o.OrderId, u.Login from Shop.Order o inner join o.User u inner join u.Group g where g.Name = :groupName";
        return session.CreateQuery(hql)
            .SetParameter("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```
select o.OrderId, u.Login from Shop.Order o inner join o.User u inner join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQueries
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        const string hql = "select s.Key, s.Value from Shop.Setting s where s.Key = :key";
        return session.CreateQuery(hql)
            .SetParameter("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```
select s.Key, s.Value from Shop.Setting s where s.Key = :key
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQueries
{
    public static IQuery FindLineAmounts(ISession session)
    {
        const string hql = "select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```
select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQueries
{
    public static IQuery FindProductVersions(ISession session)
    {
        const string hql = "select p.ProductId, p.Version from Shop.Product p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```
select p.ProductId, p.Version from Shop.Product p
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "ShopContext is not translated to a file: NHibernate has no context class, and the caller supplies no session factory, so its DbSets have no counterpart; the queries take ISession instead.",
    "Each query method takes ISession first and then its free variables (groupName, key); the HQL text is written as a local const in the C# query file and also kept in the .hql file, so the C# file compiles on its own. Both copies are identical.",
    "The query order is not specified by the source and no ORDER BY is added; rows are compared as the database returns them, so a row-by-row comparison assumes the caller compares order-insensitively or that both sides return the same order.",
    "Entity names are the full class names (Shop.Group, Shop.User, Shop.Order, Shop.Setting, Shop.Product). The full names are used in HQL because Order and Group are HQL keywords in the from clause; after a dot they are read as property names.",
    "Table names that are SQL keywords or contain spaces (Group, User, Order, Key, Value, Unit Price) are quoted with backticks, which NHibernate turns into bracket quoting on SQL Server. Non-keyword names are left unquoted.",
    "User.GroupId and Order.UserId are kept as read-only scalar properties (insert and update false) next to the many-to-one associations that map the same foreign-key columns, so NHibernate does not see the column mapped twice for writing.",
    "Product.Version (ROWVERSION) is mapped with a version element of type BinaryBlob, generated always, with unsaved-value undefined; the property is typed byte[]. I did not verify that NHibernate 5.7 accepts BinaryBlob as a version type for this column.",
    "Order.UnitPrice is mapped as decimal with precision 10 and scale 2 on the column 'Unit Price', taken from the Precision attribute of the input.",
    "The line amount in FindLineAmounts is computed by SQL Server from decimal(10,2) times int, the same expression EF generates, so the values should match the EF output.",
    "The root element carries no assembly attribute, as the rules require; class names are given as full names (Shop.X) so the caller's assembly resolves them.",
    "Every query is HQL, so no native SQL file is written; the input contains no CreateSQLQuery-style code to translate.",
    "The schema placeholder {{schema}} is written in the table and schema attributes of the mapping document, as required, and was not replaced by me.",
    "The entity file is named ShopEntities.cs and the mapping file Shop.hbm.xml; the input file names are not reused for the entity file to avoid confusion with the input Shop.cs."
  ]
}
```