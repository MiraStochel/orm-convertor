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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="Group" table="`Group`" schema="{{schema}}">
    <id name="GroupId" column="GroupId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Login" column="Login" type="string" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="int" not-null="true" />
    <many-to-one name="Group" class="Shop.Group" column="GroupId" not-null="true" insert="false" update="false" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="int" not-null="true" />
    <many-to-one name="User" class="Shop.User" column="UserId" not-null="true" insert="false" update="false" />
    <property name="UnitPrice" type="decimal" not-null="true">
      <column name="`Unit Price`" precision="10" scale="2" not-null="true" />
    </property>
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
  </class>

  <class name="Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" type="string" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="string" length="200" />
  </class>

  <class name="Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="assigned" />
    </id>
    <version name="Version" column="Version" type="BinaryBlob" generated="always" unsaved-value="null" />
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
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
        const string hql =
            "select o.OrderId, u.Login " +
            "from Shop.Order o " +
            "inner join o.User u " +
            "inner join u.Group g " +
            "where g.Name = :groupName";

        return session.CreateQuery(hql).SetParameter("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```text
select o.OrderId, u.Login
from Shop.Order o
inner join o.User u
inner join u.Group g
where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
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

        return session.CreateQuery(hql).SetParameter("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```text
select s.Key, s.Value
from Shop.Setting s
where s.Key = :key
```

FILE: FindLineAmounts.query.cs | CSharpQuery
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
```text
select o.OrderId, o.UnitPrice * o.Quantity
from Shop.Order o
```

FILE: FindProductVersions.query.cs | CSharpQuery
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
```text
select p.ProductId, p.Version
from Shop.Product p
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not stated to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every query is written in HQL (CSharpQuery plus HqlQuery), not with the LINQ provider: each query projects scalar members, and a LINQ method must return IQueryable<TEntity> over an entity type, which these projections do not fit.",
    "The HQL text is embedded as a constant in each C# query file and also written to its .hql file; the two are equal apart from line breaks.",
    "Each query class is named <MethodName>Query, because a C# member cannot have the name of its enclosing type.",
    "The source queries have no ORDER BY, so the translations add none; rows are compared as multisets.",
    "The schema placeholder {{schema}} is written unquoted in the schema attribute of each class mapping; it is not a reserved word and is replaced before compilation.",
    "Reserved or special identifiers are quoted in the mapping with backticks, since hbm2ddl.keywords is none: the tables Group, User and Order, the column Key, and the column 'Unit Price' with a space. The column Value is quoted too, although it is not reserved.",
    "The tables have no identity columns, so every id uses the assigned generator.",
    "User.GroupId and Order.UserId are mapped as read-write scalar properties, and the navigations Group and User are many-to-one mappings on the same columns with insert and update set to false, which avoids a repeated-column error. The navigations are therefore read-only in NHibernate.",
    "No inverse collections were mapped, because the input declares none.",
    "Entity names are the full class names (Shop.Order and so on), which is why the HQL uses the Shop. prefix; the namespace attribute of the mapping document is set to Shop.",
    "Order.UnitPrice is mapped as decimal with precision 10 and scale 2 on the column 'Unit Price'.",
    "The rowversion column Products.Version is mapped as a version property of type BinaryBlob with generated='always' and unsaved-value='null'. I am not fully certain that BinaryBlob is the right type name for a version of byte[] values in NHibernate 5.7.0.",
    "Setting.Value is nullable (string?), and Setting.Key is the primary key and is not nullable.",
    "The product of UnitPrice and Quantity is computed by SQL Server as decimal; values equal in numeric value compare equal, whatever the scale the two sides return.",
    "The output of a query is the HQL select list in the order of the source projection, and the method name of each query file is the name the caller expects.",
    "No native SQL query is written, so no SqlQuery file is included."
  ]
}
```