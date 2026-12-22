FILE: Group.cs | CSharpEntity
```csharp
namespace Shop;

public class Group
{
    public int GroupId { get; set; }

    public string Name { get; set; } = null!;
}
```

FILE: User.cs | CSharpEntity
```csharp
namespace Shop;

public class User
{
    public int UserId { get; set; }

    public string Login { get; set; } = null!;

    public int GroupId { get; set; }

    public virtual Group Group { get; set; } = null!;
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public virtual User User { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }
}
```

FILE: Setting.cs | CSharpEntity
```csharp
namespace Shop;

public class Setting
{
    public string Key { get; set; } = null!;

    public string? Value { get; set; }
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public int ProductId { get; set; }

    public string Name { get; set; } = null!;

    public byte[] Version { get; set; } = null!;
}
```

FILE: User.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="User" table="{{schema}}.User">
    <id name="UserId" column="UserId">
      <generator class="native"/>
    </id>
    <property name="Login" column="Login" not-null="true" length="50"/>
    <property name="GroupId" column="GroupId"/>
    <many-to-not-fetch name="Group" class="Group" foreign-key="GroupId"/>
  </class>
</hibernate-mapping>
```

FILE: Group.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Group" table="{{schema}}.Group">
    <id name="GroupId" column="GroupId">
      <generator class="native"/>
    </id>
    <property name="Name" column="Name" not-null="true" length="50"/>
  </class>
</hibernate-mapping>
```

FILE: Order.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Order" table="{{schema}}.Order">
    <id name="OrderId" column="OrderId">
      <generator class="native"/>
    </id>
    <property name="UserId" column="UserId"/>
    <property name="UnitPrice" column="Unit Price" precision="10" scale="2"/>
    <property name="Quantity" column="Quantity"/>
    <many-to-not-fetch name="User" class="User" foreign-key="UserId"/>
  </class>
</hibernate-mapping>
```

FILE: Setting.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Setting" table="{{schema}}.Setting">
    <id name="Key" column="Key" length="50" not-null="true"/>
    <property name="Value" column="Value" length="200"/>
  </class>
</hibernate-mapping>
```

FILE: Product.hbm.xml | XML
```xml
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Product" table="{{schema}}.Products">
    <id name="ProductId" column="ProductId">
      <generator class="native"/>
    </id>
    <property name="Name" column="Name" not-null="true" length="100"/>
    <version property="Version" column="Version" />
  </class>
</hibernate-mapping>
```

FILE: FindOrdersOfGroup.cs | CSharpQuery
```csharp
using NHibernate;
using Shop;

namespace Shop;

public static class FindOrdersOfGroup
{
    public static object[] MethodName(ISession session, string groupName)
    {
        return session.CreateQuery(
            "SELECT o.OrderId, u.Login FROM {{schema}}.Order o JOIN {{schema}}.User u ON o.UserId = u.UserId JOIN {{schema}}.Group g ON u.GroupId = g.GroupId WHERE g.Name = :groupName"
        ).SetParameter("groupName", groupName).List<object[]>();
    }
}
```

FILE: FindOrdersOfGroup.hql | HqlQuery
```hql
SELECT o.OrderId, u.Login FROM Shop.Order o JOIN Shop.User u ON o.UserId = u.UserId JOIN Shop.Group g ON u.GroupId = g.GroupId WHERE g.Name = :groupName
```

FILE: FindSettingValue.cs | CSharpQuery
```csharp
using NHibernate;
using Shop;

namespace Shop;

public static class FindSettingValue
{
    public static object[] MethodName(ISession session, string key)
    {
        return session.CreateQuery(
            "SELECT s.Key, s.Value FROM {{schema}}.Setting s WHERE s.Key = :key"
        ).SetParameter("key", key).List<object[]>();
    }
}
```

FILE: FindSettingValue.hql | HqlQuery
```hql
SELECT s.Key, s.Value FROM Shop.Setting s WHERE s.Key = :key
```

FILE: FindLineAmounts.cs | CSharpLinqQuery
```csharp
using NHibernate.Linq;
using Shop;

namespace Shop;

public static class FindLineAmounts
{
    public static IQueryable<Shop.Order> MethodName(ISession session)
    {
        return session.Query<Shop.Order>().Select(o => new Shop.Order { OrderId = o.OrderId, Amount = o.UnitPrice * o.Quantity });
    }
}
```

FILE: FindProductVersions.cs | CSharpLinqQuery
```csharp
using NHibernate.Linq;
using Shop;

namespace Shop;

public static class FindProductVersions
{
    public static IQueryable<Shop.Product> MethodName(ISession session)
    {
        return session.Query<Shop.Product>().Select(p => new Shop.Product { ProductId = p.ProductId, Version = p.Version });
    }
}
```

REPORT:
```json
{
  "model": "GPT-4o",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The mapping for 'User' includes a many-to-one relationship to 'Group' based on the foreign key constraint.",
    "The mapping for 'Order' includes a many-to-one relationship to 'User' based on the foreign key constraint.",
    "The property name 'Unit Price' in the database maps directly to the C# property 'UnitPrice' using the [Column] attribute from EF Core, which is preserved in NHibernate mapping by column name.",
    "The 'Version' column in 'Products' is a ROWVERSION type, which maps to a byte[] in .NET and requires an optimistic locking version property in NHibernate.",
    "Queries that use projections (Select) in EF Core are translated to return objects with anonymous types. In NHibernate, for consistency with the caller's requirement to compare rows value by value, HQL queries return object arrays where values stand in order of projection members. For LINQ queries, NHibernate returns objects whose members carry the names of those members.",
    "The schema placeholder {{schema}} is replaced with the real schema name at compile time or runtime as per the rules."
  ]
}
```