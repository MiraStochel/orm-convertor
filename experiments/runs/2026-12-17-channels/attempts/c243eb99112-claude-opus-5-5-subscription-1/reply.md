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

  <class name="Group" table="`Group`" schema="`{{schema}}`">
    <id name="GroupId" column="`GroupId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="`Name`" type="String" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="`{{schema}}`">
    <id name="UserId" column="`UserId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="`Login`" type="String" length="50" not-null="true" />
    <property name="GroupId" column="`GroupId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="`GroupId`" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="`{{schema}}`">
    <id name="OrderId" column="`OrderId`" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="User" class="User" column="`UserId`" not-null="true" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="`Quantity`" type="Int32" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="`{{schema}}`">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" not-null="false" />
  </class>

  <class name="Product" table="`Products`" schema="`{{schema}}`">
    <id name="ProductId" column="`ProductId`" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="`Version`" not-null="false" sql-type="timestamp" />
    </version>
    <property name="Name" column="`Name`" type="String" length="100" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindOrdersOfGroup.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQuery
{
    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        const string hql =
            "select o.OrderId, u.Login " +
            "from Shop.Order o " +
            "join o.User u " +
            "join u.Group g " +
            "where g.Name = :groupName";

        return session.CreateQuery(hql)
            .SetParameter("groupName", groupName, NHibernateUtil.String);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```sql
select o.OrderId, u.Login from Shop.Order o join o.User u join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        const string hql =
            "select s.Key, s.Value " +
            "from Shop.Setting s " +
            "where s.Key = :key";

        return session.CreateQuery(hql)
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
    public static IQuery FindLineAmounts(ISession session)
    {
        const string hql =
            "select o.OrderId, o.UnitPrice * o.Quantity " +
            "from Shop.Order o";

        return session.CreateQuery(hql);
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
    public static IQuery FindProductVersions(ISession session)
    {
        const string hql =
            "select p.ProductId, p.Version " +
            "from Shop.Product p";

        return session.CreateQuery(hql);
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
    "The interface supplied the user's email address as automatic context; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, OS version, shell, date, model name); it was ignored except for the model name used in this report."
  ],
  "assumptions": [
    "All primary keys are assigned by the application (generator 'assigned'), because the tables declare no IDENTITY columns.",
    "Table names Group, User and Order and column names such as Key and 'Unit Price' are quoted with backticks so that NHibernate emits them in square brackets; the schema is also backtick-quoted (schema=\"`{{schema}}`\") so that any real schema name is bracketed.",
    "HQL references entities by their fully qualified names (Shop.Order, Shop.Setting, Shop.Product) so that the HQL keywords 'order' and 'group' do not clash with the entity names; the mapping root sets namespace=\"Shop\" and the caller supplies the assembly.",
    "In User and Order the scalar foreign-key properties (GroupId, UserId) are mapped read-only (insert/update false) and the many-to-one associations own the column, since one column cannot be written twice; reads are unaffected.",
    "The ROWVERSION column Product.Version is mapped as a database-generated <version> of type BinaryBlob, the NHibernate equivalent of EF Core's [Timestamp] concurrency token; it is returned as byte[].",
    "The navigation path o.User.Group.Name is translated to explicit inner joins, which return the same rows as EF Core's joins because both foreign keys are NOT NULL.",
    "The amount o.UnitPrice * o.Quantity is computed in SQL as in EF Core and returned as decimal; the values are equal although the SQL scale/precision of the product may differ.",
    "The query classes are named <MethodName>Query (e.g. FindOrdersOfGroupQuery) and the C# query files are named <MethodName>.cs, because a static class cannot contain a method with its own name."
  ]
}
```