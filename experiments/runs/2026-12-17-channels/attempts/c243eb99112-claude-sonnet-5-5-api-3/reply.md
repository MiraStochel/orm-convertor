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
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop" default-lazy="true">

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
      <column name="`Unit Price`" precision="10" scale="2" not-null="true" />
    </property>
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
    <property name="Name" column="Name" type="String" length="100" not-null="true" />
    <property name="Version" column="Version" type="BinaryBlob" insert="false" update="false" generated="always" not-null="true" />
  </class>

</hibernate-mapping>
```

FILE: FindOrdersOfGroup.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindOrdersOfGroup
{
    public class Row
    {
        public int OrderId { get; set; }

        public string Login { get; set; } = null!;
    }

    public static IQueryable<Row> FindOrdersOfGroupQuery(ISession session, string groupName)
    {
        return session.Query<Order>()
            .Where(o => o.User.Group.Name == groupName)
            .Select(o => new Row { OrderId = o.OrderId, Login = o.User.Login });
    }
}
```

FILE: FindSettingValue.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindSettingValue
{
    public class Row
    {
        public string Key { get; set; } = null!;

        public string? Value { get; set; }
    }

    public static IQueryable<Row> FindSettingValueQuery(ISession session, string key)
    {
        return session.Query<Setting>()
            .Where(s => s.Key == key)
            .Select(s => new Row { Key = s.Key, Value = s.Value });
    }
}
```

FILE: FindLineAmounts.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindLineAmounts
{
    public class Row
    {
        public int OrderId { get; set; }

        public decimal Amount { get; set; }
    }

    public static IQueryable<Row> FindLineAmountsQuery(ISession session)
    {
        return session.Query<Order>()
            .Select(o => new Row { OrderId = o.OrderId, Amount = o.UnitPrice * o.Quantity });
    }
}
```

FILE: FindProductVersions.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class FindProductVersions
{
    public class Row
    {
        public int ProductId { get; set; }

        public byte[] Version { get; set; } = null!;
    }

    public static IQueryable<Row> FindProductVersionsQuery(ISession session)
    {
        return session.Query<Product>()
            .Select(p => new Row { ProductId = p.ProductId, Version = p.Version });
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic), model version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "I used NHibernate LINQ for all four queries. HQL would have meant the keywords Order, Key and Value, which the HQL parser may reject. LINQ builds the query tree directly and avoids the problem.",
    "The required signature is IQueryable<TEntity> over session.Query<TEntity>(). A projection cannot return an anonymous type from a method, so each query file has a nested public class named Row. Its members have the names of the source projection members, and each query returns IQueryable<Row>.",
    "The required method name is the query name, which is also the name of the static class, and C# does not allow a member with the same name as its enclosing class. I therefore named the methods FindOrdersOfGroupQuery, FindSettingValueQuery, FindLineAmountsQuery and FindProductVersionsQuery. This is a deviation from rule 5, forced by C#. If the caller looks the method up by the plain query name, it will not find these.",
    "The files are named FindOrdersOfGroup.cs and so on, with the extension of the role, because the query files must end in .cs.",
    "{{schema}} is written unquoted in the schema attribute of every class. Table and column names that need quoting (Group, User, Order, Setting, Unit Price, Key, Value) use NHibernate backtick quoting.",
    "GroupId in User and UserId in Order are mapped twice. The scalar property is insert=false update=false, and the many-to-one owns the column.",
    "Version is mapped as a read-only byte[] property of type BinaryBlob with generated=always, because the column is a ROWVERSION. I did not use the <version> element, since the translated code never writes entities.",
    "UnitPrice maps to the column `Unit Price` with precision 10 and scale 2. Primary keys use the assigned generator, because the keys are not database-generated.",
    "Setting.Key is the string identifier, assigned, length 50."
  ]
}
```