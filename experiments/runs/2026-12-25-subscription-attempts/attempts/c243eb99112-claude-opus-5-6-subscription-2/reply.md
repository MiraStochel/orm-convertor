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
      <column name="Login" length="50" not-null="true" />
    </property>
    <property name="GroupId" column="GroupId" type="Int32" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="GroupId" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="Int32" insert="false" update="false" />
    <many-to-one name="User" class="User" column="UserId" not-null="true" />
    <property name="UnitPrice" type="Decimal">
      <column name="`Unit Price`" sql-type="DECIMAL(10,2)" not-null="true" />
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
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="`Version`" sql-type="ROWVERSION" not-null="true" />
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
        "select o.OrderId, u.Login from Order o join o.User u join u.Group g where g.Name = :groupName";

    public static IQuery FindOrdersOfGroup(ISession session, string groupName)
    {
        return session.CreateQuery(Hql)
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```sql
select o.OrderId, u.Login from Order o join o.User u join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    private const string Hql =
        "select s.Key, s.Value from Setting s where s.Key = :key";

    public static IQuery FindSettingValue(ISession session, string key)
    {
        return session.CreateQuery(Hql)
            .SetString("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```sql
select s.Key, s.Value from Setting s where s.Key = :key
```

FILE: FindLineAmounts.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    private const string Hql =
        "select o.OrderId, o.UnitPrice * o.Quantity as Amount from Order o";

    public static IQuery FindLineAmounts(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```sql
select o.OrderId, o.UnitPrice * o.Quantity as Amount from Order o
```

FILE: FindProductVersions.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    private const string Hql =
        "select p.ProductId, p.Version from Product p";

    public static IQuery FindProductVersions(ISession session)
    {
        return session.CreateQuery(Hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```sql
select p.ProductId, p.Version from Product p
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): general instructions and environment details (working directory, platform, shell, OS version, current date, model name); not used for the translation",
    "Automatically attached reminder with the user's account e-mail address; ignored"
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate and EF Core alone.",
    "ShopContext has no counterpart file: its DbSets are covered by the class mappings in Shop.hbm.xml, and the session factory is supplied by the caller.",
    "Table and column names that are reserved words or contain a space (Group, User, Order, Key, Unit Price) are quoted with backticks in the mapping, because hbm2ddl.keywords = none switches automatic quoting off; Setting, Products, Value and Version are quoted as well, which is harmless.",
    "The schema is written unquoted as {{schema}}, assuming that the real schema name is a regular identifier.",
    "The integer keys use the generator 'assigned', because the existing tables declare no IDENTITY, although EF Core would by convention treat them as store-generated. This does not affect the queries.",
    "GroupId of User and UserId of Order share their column with the many-to-one association. The scalar properties are mapped with insert=false and update=false, so on writes the association supplies the foreign key.",
    "The ROWVERSION column is mapped as a <version> of type BinaryBlob with generated=always, the counterpart of [Timestamp]; its value is returned as byte[].",
    "The precision and scale of Unit Price are stated only as the sql-type of the column, which is schema information; the property has the plain NHibernate type Decimal, so that the product with the integer Quantity is typed as Decimal.",
    "Amount is computed by the server as DECIMAL(10,2) * INT. EF Core casts Quantity to a decimal first, so the scale (number of trailing zeros) of the result can differ, but the numeric value is the same.",
    "The navigation o.User.Group.Name is written as explicit inner joins in HQL; both foreign keys are NOT NULL, so the rows are the same.",
    "The source queries have no ORDER BY, so the order of the rows is unspecified in the source and in the translation.",
    "The parameters groupName and key are non-null strings.",
    "Each query class carries the suffix 'Query', because a C# class cannot contain a method with its own name.",
    "The code blocks of the HQL files are tagged 'sql' for highlighting only; their content is HQL."
  ]
}
```