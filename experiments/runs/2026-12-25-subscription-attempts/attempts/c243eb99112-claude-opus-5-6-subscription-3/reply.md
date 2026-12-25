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
    <id name="GroupId" column="`GroupId`">
      <generator class="assigned" />
    </id>
    <property name="Name">
      <column name="`Name`" length="50" not-null="true" />
    </property>
  </class>

  <class name="User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="`UserId`">
      <generator class="assigned" />
    </id>
    <property name="Login">
      <column name="`Login`" length="50" not-null="true" />
    </property>
    <property name="GroupId" column="`GroupId`" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="`GroupId`" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="`OrderId`">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="`UserId`" insert="false" update="false" />
    <many-to-one name="User" class="User" column="`UserId`" not-null="true" />
    <property name="UnitPrice">
      <column name="`Unit Price`" precision="10" scale="2" not-null="true" />
    </property>
    <property name="Quantity" column="`Quantity`" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="{{schema}}">
    <id name="Key">
      <column name="`Key`" length="50" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Value">
      <column name="`Value`" length="200" />
    </property>
  </class>

  <class name="Product" table="`Products`" schema="{{schema}}">
    <id name="ProductId" column="`ProductId`">
      <generator class="assigned" />
    </id>
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="`Version`" not-null="false" sql-type="rowversion" />
    </version>
    <property name="Name">
      <column name="`Name`" length="100" not-null="true" />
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
    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        const string hql = """
            select o.OrderId, u.Login
            from Order o
            inner join o.User u
            inner join u.Group g
            where g.Name = :groupName
            """;

        return session.CreateQuery(hql)
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```sql
select o.OrderId, u.Login
from Order o
inner join o.User u
inner join u.Group g
where g.Name = :groupName
```

FILE: FindSettingValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        const string hql = """
            select s.Key, s.Value
            from Setting s
            where s.Key = :key
            """;

        return session.CreateQuery(hql)
            .SetString("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```sql
select s.Key, s.Value
from Setting s
where s.Key = :key
```

FILE: FindLineAmounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        const string hql = """
            select o.OrderId, o.UnitPrice * o.Quantity
            from Order o
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```sql
select o.OrderId, o.UnitPrice * o.Quantity
from Order o
```

FILE: FindProductVersions.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        const string hql = """
            select p.ProductId, p.Version
            from Product p
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```sql
select p.ProductId, p.Version
from Product p
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as account context; it was not used in the translation.",
    "The interface supplied environment information (working directory, platform, shell, operating system version, current date, model name); only the model name was used, for this report.",
    "The interface supplied general system instructions (agent identity, guidance on time estimates, handling of downloaded files); they were not used in the translation."
  ],
  "assumptions": [
    "The code was neither compiled nor run; it was written from knowledge of NHibernate alone.",
    "All table and column names are quoted with backticks in the mapping, because Group, User, Order and Key are reserved words, 'Unit Price' contains a space, and the caller sets hbm2ddl.keywords to none.",
    "The schema placeholder is written unquoted in the schema attribute, assuming that the real schema name is a regular identifier.",
    "The key columns are not IDENTITY columns in the given DDL, so every identifier uses the 'assigned' generator, although EF Core would by convention treat the int keys as generated on add.",
    "The foreign key columns are mapped twice, as in the input: the associations User.Group and Order.User write the column, and the scalar properties User.GroupId and Order.UserId are read-only (insert and update false). Code that writes entities must therefore set the association.",
    "Product.Version is mapped as a database-generated version of type BinaryBlob, which corresponds to [Timestamp]. Its column is declared not-null=\"false\" only so that NHibernate does not demand a value before the insert; the database column stays NOT NULL.",
    "The implicit joins of FindOrdersOfGroup are written as explicit inner joins, which is equivalent because both foreign keys are NOT NULL.",
    "In FindLineAmounts the scale of the SQL result can differ from that of the EF Core query, which casts Quantity to decimal; the numeric values are equal.",
    "No query of the input has an ordering, so none was added and the order of the rows is unspecified.",
    "ShopContext has no counterpart file, because the mapping document and the caller's session factory replace it.",
    "Each static query class is named after its query with the suffix 'Query', because a C# method cannot have the name of its enclosing class."
  ]
}
```