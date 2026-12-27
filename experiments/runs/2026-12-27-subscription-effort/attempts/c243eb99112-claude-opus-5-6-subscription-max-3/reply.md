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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="Group" table="`Group`" schema="`{{schema}}`">
    <id name="GroupId" column="GroupId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Name" column="Name" type="String" length="50" not-null="true" />
  </class>

  <class name="User" table="`User`" schema="`{{schema}}`">
    <id name="UserId" column="UserId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="Login" column="Login" type="String" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="Group" class="Group" column="GroupId" not-null="true" />
  </class>

  <class name="Order" table="`Order`" schema="`{{schema}}`">
    <id name="OrderId" column="OrderId" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="UserId" column="UserId" type="Int32" not-null="true" insert="false" update="false" />
    <many-to-one name="User" class="User" column="UserId" not-null="true" />
    <property name="UnitPrice" type="Decimal">
      <column name="`Unit Price`" sql-type="decimal(10,2)" not-null="true" />
    </property>
    <property name="Quantity" column="Quantity" type="Int32" not-null="true" />
  </class>

  <class name="Setting" table="`Setting`" schema="`{{schema}}`">
    <id name="Key" type="String">
      <column name="`Key`" length="50" />
      <generator class="assigned" />
    </id>
    <property name="Value" column="Value" type="String" length="200" />
  </class>

  <class name="Product" table="`Products`" schema="`{{schema}}`">
    <id name="ProductId" column="ProductId" type="Int32">
      <generator class="assigned" />
    </id>
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="Version" sql-type="rowversion" not-null="true" />
    </version>
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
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
                join o.User u
                join u.Group g
            where g.Name = :groupName
            """;

        return session.CreateQuery(hql)
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
select o.OrderId, u.Login
from Order o
    join o.User u
    join u.Group g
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
```hql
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
            select o.OrderId, o.UnitPrice * o.Quantity as Amount
            from Order o
            """;

        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```hql
select o.OrderId, o.UnitPrice * o.Quantity as Amount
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
```hql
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
    "System prompt of the interface (Claude Agent SDK): agent identity, model name, environment description (working directory, operating system, shell, date) and general handling instructions, including one on time estimates. Ignored for the translation; only the model name was used, for this report.",
    "Reminder attached automatically to the message by the interface, with the e-mail address of the user's account. Ignored; the address is not repeated here."
  ],
  "assumptions": [
    "Nothing was compiled or run, as the rules demand. The translation rests on what I know of NHibernate 5.x; I could not check it against 5.7.0 itself.",
    "ShopContext has no class of its own in the answer, because the answer may hold no session factory and no configuration. Its five DbSets are replaced by the five class mappings in Shop.hbm.xml.",
    "The key columns of the given tables are not IDENTITY columns, so every id uses the generator assigned, although EF Core would by convention treat the int keys as generated by the database.",
    "The columns UserId of Order and GroupId of User are mapped twice, as a scalar property and as an association, as in the input. NHibernate accepts only one writable mapping per column, so the associations write the column and the scalar properties are read-only (insert and update false). Code that sets only the scalar foreign key would have to set the association instead.",
    "Because hbm2ddl.keywords is none, the schema, the table names and the columns Key and Unit Price are quoted with backticks in the mapping.",
    "UnitPrice has the plain NHibernate type Decimal, and decimal(10,2) stands only in the sql-type of its column. As I recall it, NHibernate compares the operand types of an HQL product with its plain Decimal type, so a type with precision and scale could make it read Amount as Int32.",
    "EF Core casts Quantity to decimal(10,2), so its Amount has scale 4, while the HQL product has scale 2. The numbers are equal; I assume that the comparison is numeric and ignores trailing zeros.",
    "Version is mapped as a version element of type BinaryBlob that the database generates, which corresponds to the Timestamp attribute of the input. The query returns it as byte[].",
    "FindOrdersOfGroup joins User and Group explicitly with inner joins. Both foreign keys are NOT NULL, so the rows are the same as those of the navigation path in the source. The explicit joins also keep the HQL keyword group out of the where clause.",
    "The classes that hold the query methods carry the suffix Query, because a C# member cannot have the name of its enclosing class."
  ]
}
```