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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" auto-import="true" default-lazy="true">

  <class name="Group" schema="`{{schema}}`" table="`Group`">
    <id name="GroupId" type="Int32">
      <column name="`GroupId`" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Name" type="String">
      <column name="`Name`" length="50" not-null="true" />
    </property>
  </class>

  <class name="User" schema="`{{schema}}`" table="`User`">
    <id name="UserId" type="Int32">
      <column name="`UserId`" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Login" type="String">
      <column name="`Login`" length="50" not-null="true" />
    </property>
    <property name="GroupId" type="Int32" insert="false" update="false">
      <column name="`GroupId`" not-null="true" />
    </property>
    <many-to-one name="Group" class="Group" foreign-key="FK_User_Group_GroupId">
      <column name="`GroupId`" not-null="true" />
    </many-to-one>
  </class>

  <class name="Order" schema="`{{schema}}`" table="`Order`">
    <id name="OrderId" type="Int32">
      <column name="`OrderId`" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="UserId" type="Int32" insert="false" update="false">
      <column name="`UserId`" not-null="true" />
    </property>
    <many-to-one name="User" class="User" foreign-key="FK_Order_User_UserId">
      <column name="`UserId`" not-null="true" />
    </many-to-one>
    <property name="UnitPrice" type="Decimal">
      <column name="`Unit Price`" sql-type="decimal(10,2)" not-null="true" />
    </property>
    <property name="Quantity" type="Int32">
      <column name="`Quantity`" not-null="true" />
    </property>
  </class>

  <class name="Setting" schema="`{{schema}}`" table="`Setting`">
    <id name="Key" type="String">
      <column name="`Key`" length="50" not-null="true" />
      <generator class="assigned" />
    </id>
    <property name="Value" type="String">
      <column name="`Value`" length="200" not-null="false" />
    </property>
  </class>

  <class name="Product" schema="`{{schema}}`" table="`Products`">
    <id name="ProductId" type="Int32">
      <column name="`ProductId`" not-null="true" />
      <generator class="assigned" />
    </id>
    <version name="Version" type="BinaryBlob" generated="always" unsaved-value="null">
      <column name="`Version`" sql-type="rowversion" not-null="true" />
    </version>
    <property name="Name" type="String">
      <column name="`Name`" length="100" not-null="true" />
    </property>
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
            "select o.OrderId, u.Login from Order o join o.User u join u.Group g where g.Name = :groupName";

        return session.CreateQuery(hql)
            .SetString("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
select o.OrderId, u.Login from Order o join o.User u join u.Group g where g.Name = :groupName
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
            "select s.Key, s.Value from Setting s where s.Key = :key";

        return session.CreateQuery(hql)
            .SetString("key", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
select s.Key, s.Value from Setting s where s.Key = :key
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        const string sql =
            "SELECT o.[OrderId] AS [OrderId], o.[Unit Price] * CAST(o.[Quantity] AS decimal(10,2)) AS [Amount] FROM [{{schema}}].[Order] AS o";

        return session.CreateSQLQuery(sql)
            .AddScalar("OrderId", NHibernateUtil.Int32)
            .AddScalar("Amount", NHibernateUtil.Decimal);
    }
}
```

FILE: FindLineAmounts.sql | SqlQuery
```sql
SELECT o.[OrderId] AS [OrderId], o.[Unit Price] * CAST(o.[Quantity] AS decimal(10,2)) AS [Amount] FROM [{{schema}}].[Order] AS o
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
            "select p.ProductId, p.Version from Product p";

        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```hql
select p.ProductId, p.Version from Product p
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system prompt from the interface with environment information (working directory, platform, shell, OS version, current date, model name and knowledge cutoff). It was ignored for the translation; only the model name was used to fill in this report.",
    "An automatically attached system reminder containing the user's e-mail address. It was ignored and is not reproduced here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of EF Core and NHibernate only.",
    "The schema is written as a backtick-quoted `{{schema}}` in the mapping document, so NHibernate emits it as [schema], and as [{{schema}}] in the native SQL text. This assumes the placeholder is replaced textually in .xml, .cs and .sql files alike.",
    "Because hbm2ddl.keywords = none, every table and column name is backtick-quoted in the mapping, which covers the reserved words Group, User, Order and Key and the column [Unit Price].",
    "All identifiers use the generator 'assigned', because the given tables have no IDENTITY columns, although EF Core's convention would treat the int keys as store-generated on insert.",
    "User.GroupId and Order.UserId share their column with the many-to-one associations Group and User. The associations are the writable side; the scalar properties are mapped insert=\"false\" update=\"false\". Reads are unaffected.",
    "Product.Version ([Timestamp], ROWVERSION) is mapped as <version type=\"BinaryBlob\" generated=\"always\" unsaved-value=\"null\">, which keeps its role as a database-generated concurrency token and returns the same 8-byte array.",
    "Order.UnitPrice uses the plain NHibernate type Decimal with sql-type=\"decimal(10,2)\" on the column, rather than precision and scale attributes, so that the property keeps the default Decimal type instance for HQL arithmetic typing.",
    "FindLineAmounts is written as native SQL. As far as I recall, EF Core translates o.UnitPrice * o.Quantity to [Unit Price] * CAST([Quantity] AS decimal(10,2)), giving decimal(21,4), for example 37.0200. HQL cannot express a cast to decimal(10,2), and plain HQL multiplication would give decimal(21,2), which is numerically equal but of a different scale. The native statement reproduces the EF SQL so that the values match even under a scale-sensitive comparison.",
    "FindOrdersOfGroup uses explicit inner joins (join o.User u join u.Group g) instead of the implicit path o.User.Group.Name. Both foreign keys are NOT NULL, so this is equivalent to the inner joins EF Core generates, and it keeps the HQL keywords Order and Group in positions where the NHibernate parser accepts them as identifiers.",
    "No ORDER BY was added, because the source queries have none; row order is assumed not to be compared, or to follow the same plan.",
    "A null groupName or key returns no rows in both the source and the translation, because the compared columns are NOT NULL; the parameters are therefore declared as non-nullable string.",
    "Each query method sits in a static class named <MethodName>Query, because C# does not allow a method to carry the name of its enclosing class. The query files keep the input names (<MethodName>.query.cs), with <MethodName>.hql or <MethodName>.sql beside them.",
    "ShopContext.cs has no separate counterpart: its DbSet declarations are represented by the single mapping document Shop.hbm.xml, since no session factory or configuration is to be delivered.",
    "The root element of the mapping document carries namespace=\"Shop\" and no assembly attribute, as required; the caller's build is assumed to supply the assembly name."
  ]
}
```