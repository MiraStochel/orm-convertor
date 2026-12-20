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

  <class name="Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="GroupId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="Login" type="String" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="Int32" not-null="true" />
    <many-to-one name="Group" class="Group" column="GroupId" not-null="true" insert="false" update="false" fetch="select" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="Int32" not-null="true" />
    <many-to-one name="User" class="User" column="UserId" not-null="true" insert="false" update="false" fetch="select" />
    <property name="UnitPrice" column="`Unit Price`" type="Decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key" column="`Key`" type="String" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="String" length="200" not-null="false" />
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="`Version`" not-null="false" sql-type="rowversion" />
    </version>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindOrdersOfGroup.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindOrdersOfGroupQuery
{
    private const string Hql =
        "select o.OrderId, u.Login from Shop.Order o join o.User u join u.Group g where g.Name = :groupName";

    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        var query = session.CreateQuery(Hql);
        query.SetParameter("groupName", groupName, NHibernateUtil.String);
        return query;
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```sql
select o.OrderId, u.Login from Shop.Order o join o.User u join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    private const string Hql =
        "select s.Key, s.Value from Shop.Setting s where s.Key = :key";

    public static IQuery FindSettingValue(ISession session, string key)
    {
        var query = session.CreateQuery(Hql);
        query.SetParameter("key", key, NHibernateUtil.String);
        return query;
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```sql
select s.Key, s.Value from Shop.Setting s where s.Key = :key
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    private const string Hql =
        "select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o";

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

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    private const string Hql =
        "select p.ProductId, p.Version from Shop.Product p";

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
    "The interface supplied a system-reminder context entry 'userEmail' (the user's email address); it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, platform, OS version, shell, date); it was ignored."
  ],
  "assumptions": [
    "All entity classes go into one file Shop.cs in the namespace Shop, and all mappings go into one document Shop.hbm.xml with namespace=\"Shop\" and no assembly attribute.",
    "Reserved or special identifiers (tables Group, User, Order, Setting, Products; columns Key, Value, Version, 'Unit Price') are quoted with NHibernate backticks, so the MsSql dialect renders them in square brackets.",
    "The schema is written unquoted as schema=\"{{schema}}\".",
    "The primary keys are not identity columns, so every id uses the 'assigned' generator.",
    "User.GroupId and Order.UserId are mapped as properties, and the navigations Group and User are mapped as many-to-one on the same columns with insert=\"false\" update=\"false\", just as EF Core maps an FK property and a navigation side by side.",
    "Product.Version (ROWVERSION, [Timestamp] in EF) is mapped as a database-generated <version> of type BinaryBlob (generated=\"always\"). This mirrors EF's concurrency token and reads the same byte[] value.",
    "HQL refers to the entities by their fully qualified names (Shop.Order, Shop.Setting, Shop.Product), so that the HQL keywords 'order' and 'group' do not clash with the entity names.",
    "FindOrdersOfGroup uses explicit inner joins, as EF does for required navigations. A null groupName returns no rows in both implementations.",
    "FindLineAmounts computes UnitPrice * Quantity in SQL as EF does. EF casts Quantity to decimal(18,2), so its result carries scale 4, while NHibernate's carries scale 2. The values are numerically equal, and the comparison is assumed to be by decimal equality.",
    "Every query is written in HQL rather than LINQ, because the projections are anonymous types and cannot be expressed as IQueryable<TEntity>. Rows come back as object[] in the order of the source projection members.",
    "Each query class is named <MethodName>Query so that it does not clash with an entity class name. Query files are named <MethodName>.query.cs and HQL files <MethodName>.hql.",
    "The string parameters are bound with NHibernateUtil.String (nvarchar), which matches the NVARCHAR columns."
  ]
}
```