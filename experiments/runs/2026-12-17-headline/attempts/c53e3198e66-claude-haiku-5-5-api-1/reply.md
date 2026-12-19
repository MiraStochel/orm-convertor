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
    <id name="GroupId" column="GroupId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="50" not-null="true" />
  </class>

  <class name="Shop.User" table="`User`" schema="{{schema}}">
    <id name="UserId" column="UserId" type="int">
      <generator class="identity" />
    </id>
    <property name="Login" column="Login" type="string" length="50" not-null="true" />
    <property name="GroupId" column="GroupId" type="int" not-null="true" />
    <many-to-one name="Group" class="Shop.Group" column="GroupId" not-null="true" insert="false" update="false" />
  </class>

  <class name="Shop.Order" table="`Order`" schema="{{schema}}">
    <id name="OrderId" column="OrderId" type="int">
      <generator class="identity" />
    </id>
    <property name="UserId" column="UserId" type="int" not-null="true" />
    <many-to-one name="User" class="Shop.User" column="UserId" not-null="true" insert="false" update="false" />
    <property name="UnitPrice" column="`Unit Price`" type="decimal" precision="10" scale="2" not-null="true" />
    <property name="Quantity" column="Quantity" type="int" not-null="true" />
  </class>

  <class name="Shop.Setting" table="Setting" schema="{{schema}}">
    <id name="Key" column="`Key`" type="string" length="50">
      <generator class="assigned" />
    </id>
    <property name="Value" column="`Value`" type="string" length="200" not-null="false" />
  </class>

  <class name="Shop.Product" table="Products" schema="{{schema}}">
    <id name="ProductId" column="ProductId" type="int">
      <generator class="identity" />
    </id>
    <property name="Name" column="Name" type="string" length="100" not-null="true" />
    <property name="Version" column="Version" type="binary" length="8" generated="always" insert="false" update="false" not-null="true" />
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
        const string hql = "select o.OrderId, u.Login from Shop.Order o join o.User u join u.Group g where g.Name = :groupName";
        return session.CreateQuery(hql)
            .SetParameter("groupName", groupName);
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```text
select o.OrderId, u.Login from Shop.Order o join o.User u join u.Group g where g.Name = :groupName
```

FILE: FindSettingValue.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindSettingValueQuery
{
    public static IQuery FindSettingValue(ISession session, string key)
    {
        const string hql = "select s.Key, s.Value from Shop.Setting s where s.Key = :settingKey";
        return session.CreateQuery(hql)
            .SetParameter("settingKey", key);
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```text
select s.Key, s.Value from Shop.Setting s where s.Key = :settingKey
```

FILE: FindLineAmounts.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindLineAmountsQuery
{
    public static IQuery FindLineAmounts(ISession session)
    {
        const string hql = "select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindLineAmounts.hql | HqlQuery
```text
select o.OrderId, o.UnitPrice * o.Quantity from Shop.Order o
```

FILE: FindProductVersions.query.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class FindProductVersionsQuery
{
    public static IQuery FindProductVersions(ISession session)
    {
        const string hql = "select p.ProductId, p.Version from Shop.Product p";
        return session.CreateQuery(hql);
    }
}
```

FILE: FindProductVersions.hql | HqlQuery
```text
select p.ProductId, p.Version from Shop.Product p
```

REPORT:

```json
{
  "model": "Claude (Anthropic large language model), version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written as the schema attribute of every class mapping; the Setting, Product, Group, User and Order tables all live there.",
    "Table names that are T-SQL reserved words or contain special characters (Group, User, Order) and the column names Unit Price, Key and Value are quoted with NHibernate backtick quoting, which the SQL Server dialect renders as brackets.",
    "Entities keep the scalar foreign-key properties GroupId and UserId, mapped to the same columns as the many-to-one navigations Group and User; the many-to-one mappings are insert=false and update=false so the column is not mapped twice for writing.",
    "Id generators are 'identity' for the int keys and 'assigned' for Setting.Key, matching [Key] without an identity annotation. No write is performed by the translation, so generators only describe the existing schema.",
    "The EF [Precision(10, 2)] attribute is translated as precision=10 scale=2 on the UnitPrice mapping; EF attributes are not carried into the entity classes.",
    "Product.Version is a SQL Server rowversion mapped as a binary property with generated='always' and insert/update disabled, instead of a version or timestamp mapping, so that the byte[] value is read back as stored.",
    "Each HQL query uses explicit inner joins where the EF query navigates through required relationships, which yields the same rows as EF's inner joins.",
    "Entity names in HQL are qualified with the namespace (Shop.Order, Shop.Group, Shop.Setting, Shop.Product, Shop.User) because 'order' and 'group' are HQL keywords; the qualified form avoids keyword parsing problems.",
    "The HQL parameter of FindSettingValue is named settingKey instead of key, because 'key' is a keyword in the HQL grammar; the method parameter keeps the name key as the input has it.",
    "Each query file holds its HQL text as a local constant inside the method, and the .hql file holds the same text alone; the method does not read the .hql file at run time.",
    "Each query file contains a static class named after the query with a 'Query' suffix (for example FindOrdersOfGroupQuery), because a class and a method cannot share a name; the method name equals the query file name without the extension.",
    "The query methods return the IQuery without executing it, and the rows are object arrays in projection order; no DTO or LINQ anonymous projection is used, so the LINQ signature form is not needed.",
    "The mapping document has no assembly attribute and uses full class names, so the caller's assembly supplies the types; the default lazy behaviour is kept, and many-to-one navigations are proxies that the projections never load.",
    "Entity files are one class per file, with file-scoped namespace Shop and no using directives, because the entity classes need none."
  ]
}
```