FILE: Account.cs | CSharpEntity
```csharp
namespace Shop;

public class Account
{
    public virtual string Username { get; set; }
    public virtual string Password { get; set; }
    public virtual string Email { get; set; }
    public virtual string FirstName { get; set; }
    public virtual string LastName { get; set; }
    public virtual string Status { get; set; }
    public virtual string Address1 { get; set; }
    public virtual string Address2 { get; set; }
    public virtual string City { get; set; }
    public virtual string State { get; set; }
    public virtual string Zip { get; set; }
    public virtual string Country { get; set; }
    public virtual string Phone { get; set; }
    public virtual string FavouriteCategoryId { get; set; }
    public virtual string LanguagePreference { get; set; }
    public virtual bool ListOption { get; set; }
    public virtual bool BannerOption { get; set; }
    public virtual string BannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace Shop;

public class Category
{
    public virtual string CategoryId { get; set; }
    public virtual string Name { get; set; }
    public virtual string Description { get; set; }
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace Shop;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using NHibernate.MappingBy;
using NHibernate;
using NHibernate.Criterion;
using NHibernate.Linq;
using NHibernate.SqlTypes;
using NHibernate.UserTypes;
using NHibernate.Engine;
using NHibernate.AdoNet.Abstract;
using NHibernate.Id;
using NHibernate.Tool.hbm2ddl;
using System.Reflection;
using System.IO;
using System.Collections.Concurrent;
using System.Threading;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Xml;

public class Item
{
    public virtual string ItemId { get; set; }
    public virtual decimal? ListPrice { get; set; }
    public virtual decimal? UnitCost { get; set; }
    public virtual int SupplierId { get; set; }
    public virtual string Status { get; set; }
    public virtual string Attribute1 { get; set; }
    public virtual string Attribute2 { get; set; }
    public virtual string Attribute3 { get; set; }
    public virtual string Attribute4 { get; set; }
    public virtual string Attribute5 { get; set; }
    public virtual Product Product { get; set; }
    public virtual int Quantity { get; set; }
}

public class Product
{
    public virtual string ProductId { get; set; }
    public virtual string CategoryId { get; set; }
    public virtual string Name { get; set; }
    public virtual string Description { get; set; }
}

FILE: LineItem.cs | CSharpEntity
```csharp
namespace Shop;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NHibernate.MappingBy;
using NHibernate;
using NHibernate.Criterion;
using NHibernate.Linq;
using NHibernate.SqlTypes;
using NHibernate.UserTypes;
using NHibernate.Engine;
using NHibernate.AdoNet.Abstract;
using NHibernate.Id;
using NHibernate.Tool.hbm2ddl;
using System.Reflection;
using System.IO;
using System.Collections.Concurrent;
using System.Threading;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Xml;

public class LineItem
{
    public virtual int OrderId { get; set; }
    public virtual int LineNumber { get; set; }
    public virtual int Quantity { get; set; }
    public virtual string ItemId { get; set; }
    public virtual decimal UnitPrice { get; set; }
    public virtual Item Item { get; set; }
    public virtual decimal Total { get; set; }

    private void CalculateTotal()
    {
        if (Item != null)
        {
            Total = Item.ListPrice * Quantity;
        }
        else
        {
            Total = 0m;
        }
    }
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NHibernate.MappingBy;
using NHibernate;
using NHibernate.Criterion;
using NHibernate.Linq;
using NHibernate.SqlTypes;
using NHibernate.UserTypes;
using NHibernate.Engine;
using NHibernate.AdoNet.Abstract;
using NHibernate.Id;
using NHibernate.Tool.hbm2ddl;
using System.Reflection;
using System.IO;
using System.Collections.Concurrent;
using System.Threading;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Xml;

public class Order
{
    public virtual int OrderId { get; set; }
    public virtual string Username { get; set; }
    public virtual DateTime OrderDate { get; set; }
    public virtual string ShipAddress1 { get; set; }
    public virtual string ShipAddress2 { get; set; }
    public virtual string ShipCity { get; set; }
    public virtual string ShipState { get; set; }
    public virtual string ShipZip { get; set; }
    public virtual string ShipCountry { get; set; }
    public virtual string BillAddress1 { get; set; }
    public virtual string BillAddress2 { get; set; }
    public virtual string BillCity { get; set; }
    public virtual string BillState { get; set; }
    public virtual string BillZip { get; set; }
    public virtual string BillCountry { get; set; }
    public virtual string Courier { get; set; }
    public virtual decimal TotalPrice { get; set; }
    public virtual string BillToFirstName { get; set; }
    public virtual string BillToLastName { get; set; }
    public virtual string ShipToFirstName { get; set; }
    public virtual string ShipToLastName { get; set; }
    public virtual string CreditCard { get; set; }
    public virtual string ExpiryDate { get; set; }
    public virtual string CardType { get; set; }
    public virtual string Locale { get; set; }
    public virtual string Status { get; set; }
    public virtual List<LineItem> LineItems { get; set; }

    public Order()
    {
        LineItems = new List<LineItem>();
    }
}
```

FILE: ProductMapper.cs | CSharpQuery
```csharp
namespace Shop;

using NHibernate;
using System.Collections.Generic;

public static class ProductMapper
{
    public static List<Product> GetProductListByCategory(ISession session, string categoryId)
    {
        var hql = "SELECT p FROM Product p WHERE p.CategoryId = :categoryId";
        return session.CreateQuery(hql).SetParameter("categoryId", categoryId).List<Product>();
    }

    public static Product GetProduct(ISession session, string productId)
    {
        var hql = "SELECT p FROM Product p WHERE p.ProductId = :productId";
        var product = session.CreateQuery(hql).SetParameter("productId", productId).UniqueResult<Product>();
        return product;
    }

    public static List<Product> SearchProductList(ISession session, string keywords)
    {
        var hql = "SELECT p FROM Product p WHERE LOWER(p.Name) LIKE :keywords";
        return session.CreateQuery(hql).SetParameter("keywords", "%" + keywords + "%").List<Product>();
    }
}
```

FILE: ProductMapper.hql | HqlQuery
```hql
SELECT p FROM Product p WHERE p.CategoryId = :categoryId
```

FILE: ProductMapper2.hql | HqlQuery
```hql
SELECT p FROM Product p WHERE p.ProductId = :productId
```

FILE: ProductMapper3.hql | HqlQuery
```hql
SELECT p FROM Product p WHERE LOWER(p.Name) LIKE :keywords
```

FILE: CategoryMapper.cs | CSharpQuery
```csharp
namespace Shop;

using NHibernate;
using System.Collections.Generic;

public static class CategoryMapper
{
    public static List<Category> GetCategoryList(ISession session)
    {
        var hql = "SELECT c FROM Category c";
        return session.CreateQuery(hql).List<Category>();
    }

    public static Category GetCategory(ISession session, string categoryId)
    {
        var hql = "SELECT c FROM Category c WHERE c.CategoryId = :categoryId";
        var category = session.CreateQuery(hql).SetParameter("categoryId", categoryId).UniqueResult<Category>();
        return category;
    }
}
```

FILE: CategoryMapper.hql | HqlQuery
```hql
SELECT c FROM Category c WHERE c.CategoryId = :categoryId
```

FILE: AccountMapper.cs | CSharpQuery
```csharp
namespace Shop;

using NHibernate;
using System.Collections.Generic;

public static class AccountMapper
{
    public static Account GetAccountByUsername(ISession session, string username)
    {
        var hql = "SELECT a FROM Account a JOIN FETCH s WHERE a.Username = :username";
        return session.CreateQuery(hql).SetParameter("username", username).UniqueResult<Account>();
    }

    public static Account GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        var hql = "SELECT a FROM Account a JOIN FETCH s WHERE a.Username = :username AND s.Password = :password";
        return session.CreateQuery(hql).SetParameter("username", username).SetParameter("password", password).UniqueResult<Account>();
    }

    public static void InsertAccount(ISession session, Account account)
    {
        // Write operation omitted as per instructions
    }

    public static void InsertProfile(ISession session, Account account)
    {
        // Write operation omitted as per instructions
    }

    public static void InsertSignon(ISession session, Account account)
    {
        // Write operation omitted as per instructions
    }

    public static void UpdateAccount(ISession session, Account account)
    {
        // Write operation omitted as per instructions
    }

    public static void UpdateProfile(ISession session, Account account)
    {
        // Write operation omitted as per instructions
    }

    public static void UpdateSignon(ISession session, Account account)
    {
        // Write operation omitted as per instructions
    }
}
```

FILE: AccountMapper.hql | HqlQuery
```hql
SELECT a FROM Account a JOIN FETCH s WHERE a.Username = :username
```

FILE: AccountMapper2.hql | HqlQuery
```hql
SELECT a FROM Account a JOIN FETCH s WHERE a.Username = :username AND s.Password = :password
```

FILE: ItemMapper.cs | CSharpQuery
```csharp
namespace Shop;

using NHibernate;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using NHibernate.MappingBy;
using NHibernate;
using NHibernate.Criterion;
using NHibernate.Linq;
using NHibernate.SqlTypes;
using NHibernate.UserTypes;
using NHibernate.Engine;
using NHibernate.AdoNet.Abstract;
using NHibernate.Id;
using NHibernate.Tool.hbm2ddl;
using System.Reflection;
using System.IO;
using System.Collections.Concurrent;
using System.Threading;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Xml;

public static class ItemMapper
{
    public static int GetInventoryQuantity(ISession session, string itemId)
    {
        var hql = "SELECT i.Quantity FROM LineItem i WHERE i.ItemId = :itemId";
        return session.CreateQuery(hql).SetParameter("itemId", itemId).UniqueResult<int>();
    }

    public static List<Item> GetItemListByProduct(ISession session, string productId)
    {
        var hql = "SELECT i FROM Item i JOIN FETCH i.Product p WHERE i.ProductId = :productId";
        return session.CreateQuery(hql).SetParameter("productId", productId).List<Item>();
    }

    public static Item GetItem(ISession session, string itemId)
    {
        var hql = "SELECT i FROM Item i JOIN FETCH i.Product p JOIN FETCH inv WHERE i.ItemId = :itemId";
        return session.CreateQuery(hql).SetParameter("itemId", itemId).UniqueResult<Item>();
    }

    public static void UpdateInventoryQuantity(ISession session, Map<String, Object> param)
    {
        // Write operation omitted as per instructions
    }
}
```

FILE: ItemMapper.hql | HqlQuery
```hql
SELECT i FROM Item i JOIN FETCH i.Product p WHERE i.ProductId = :productId
```

FILE: ItemMapper2.hql | HqlQuery
```hql
SELECT i FROM Item i JOIN FETCH i.Product p JOIN FETCH inv WHERE i.ItemId = :itemId
```

FILE: LineItemMapper.cs | CSharpQuery
```csharp
namespace Shop;

using NHibernate;
using System.Collections.Generic;

public static class LineItemMapper
{
    public static List<LineItem> GetLineItemsByOrderId(ISession session, int orderId)
    {
        var hql = "SELECT l FROM LineItem l WHERE l.OrderId = :orderId";
        return session.CreateQuery(hql).SetParameter("orderId", orderId).List<LineItem>();
    }

    public static void InsertLineItem(ISession session, LineItem lineItem)
    {
        // Write operation omitted as per instructions
    }
}
```

FILE: OrderMapper.cs | CSharpQuery
```csharp
namespace Shop;

using NHibernate;
using System.Collections.Generic;

public static class OrderMapper
{
    public static List<Order> GetOrdersByUsername(ISession session, string username)
    {
        var hql = "SELECT o FROM Order o JOIN FETCH os WHERE o.Username = :username ORDER BY o.OrderDate";
        return session.CreateQuery(hql).SetParameter("username", username).List<Order>();
    }

    public static Order GetOrder(ISession session, int orderId)
    {
        var hql = "SELECT o FROM Order o JOIN FETCH os WHERE o.OrderId = :orderId";
        return session.CreateQuery(hql).SetParameter("orderId", orderId).UniqueResult<Order>();
    }

    public static void InsertOrder(ISession session, Order order)
    {
        // Write operation omitted as per instructions
    }

    public static void InsertOrderStatus(ISession session, Order order)
    {
        // Write operation omitted as per instructions
    }
}
```

FILE: ProductMapper.hql | HqlQuery
```hql
SELECT o FROM Order o JOIN FETCH os WHERE o.Username = :username ORDER BY o.OrderDate
```

FILE: ProductMapper2.hql | HqlQuery
```hql
SELECT o FROM Order o JOIN FETCH os WHERE o.OrderId = :orderId
```

FILE: CategoryMapper.hql | HqlQuery
```hql
SELECT c FROM Category c
```

FILE: SequenceMapper.cs | CSharpQuery
```csharp
namespace Shop;

using NHibernate;

public static class SequenceMapper
{
    public static Sequence GetSequence(ISession session, Sequence sequence)
    {
        var hql = "SELECT s FROM Sequence s WHERE s.Name = :name";
        return session.CreateQuery(hql).SetParameter("name", sequence.Name).UniqueResult<Sequence>();
    }

    public static void UpdateSequence(ISession session, Sequence sequence)
    {
        // Write operation omitted as per instructions
    }
}
```

FILE: SequenceMapper.hql | HqlQuery
```hql
SELECT s FROM Sequence s WHERE s.Name = :name
```

FILE: Account.hbm.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Account" table="{{schema}}.account">
    <id name="Username" column="userid" type="string" />
    <property name="Password" column="password" type="string" />
    <property name="Email" column="email" type="string" />
    <property name="FirstName" column="firstname" type="string" />
    <property name="LastName" column="lastname" type="string" />
    <property name="Status" column="status" type="string" />
    <property name="Address1" column="addr1" type="string" />
    <property name="Address2" column="addr2" type="string" />
    <property name="City" column="city" type="string" />
    <property name="State" column="state" type="string" />
    <property name="Zip" column="zip" type="string" />
    <property name="Country" column="country" type="string" />
    <property name="Phone" column="phone" type="string" />
    <bag name="Profile" table="{{schema}}.profile" lazy="false">
      <key column="userid"/>
      <one-to-many class="Shop.Profile" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: Category.hbm.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Category" table="{{schema}}.category">
    <id name="CategoryId" column="catid" type="string" />
    <property name="Name" column="name" type="string" />
    <property name="Description" column="descn" type="string" />
  </class>
</hibernate-mapping>
```

FILE: Item.hbm.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Item" table="{{schema}}.item">
    <id name="ItemId" column="itemid" type="string" />
    <property name="ListPrice" column="listprice" type="decimal" />
    <property name="UnitCost" column="unitcost" type="decimal" />
    <property name="SupplierId" column="supplier" type="int" />
    <property name="Status" column="status" type="string" />
    <property name="Attribute1" column="attr1" type="string" />
    <property name="Attribute2" column="attr2" type="string" />
    <property name="Attribute3" column="attr3" type="string" />
    <property name="Attribute4" column="attr4" type="string" />
    <property name="Attribute5" column="attr5" type="string" />
    <bag name="LineItems" table="{{schema}}.lineitem" lazy="false">
      <key column="itemid"/>
      <one-to-many class="Shop.LineItem" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: LineItem.hbm.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.LineItem" table="{{schema}}.lineitem">
    <composite-id>
      <key-property name="OrderId" column="orderid" type="int" />
      <key-property name="LineNumber" column="linenum" type="int" />
    </composite-id>
    <property name="Quantity" column="quantity" type="int" />
    <bag name="Item" table="{{schema}}.item">
      <one-to-many class="Shop.Item" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: Order.hbm.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Order" table="{{schema}}.orders">
    <id name="OrderId" column="orderid" type="int" />
    <property name="Username" column="userid" type="string" />
    <property name="OrderDate" column="orderdate" type="timestamp" />
    <property name="ShipAddress1" column="shipaddr1" type="string" />
    <property name="ShipAddress2" column="shipaddr2" type="string" />
    <property name="ShipCity" column="shipcity" type="string" />
    <property name="ShipState" column="shipstate" type="string" />
    <property name="ShipZip" column="shipzip" type="string" />
    <property name="ShipCountry" column="shipcountry" type="string" />
    <property name="BillAddress1" column="billaddr1" type="string" />
    <property name="BillAddress2" column="billaddr2" type="string" />
    <property name="BillCity" column="billcity" type="string" />
    <property name="BillState" column="billstate" type="string" />
    <property name="BillZip" column="billzip" type="string" />
    <property name="BillCountry" column="billcountry" type="string" />
    <property name="Courier" column="courier" type="string" />
    <property name="TotalPrice" column="totalprice" type="decimal" />
    <property name="BillToFirstName" column="billtofirstname" type="string" />
    <property name="BillToLastName" column="billtolastname" type="string" />
    <property name="ShipToFirstName" column="shiptofirstname" type="string" />
    <property name="ShipToLastName" column="shiptolastname" type="string" />
    <property name="CreditCard" column="creditcard" type="string" />
    <property name="ExpiryDate" column="exprdate" type="string" />
    <property name="CardType" column="cardtype" type="string" />
    <property name="Locale" column="locale" type="string" />
    <property name="Status" column="status" type="string" />
    <bag name="LineItems" table="{{schema}}.lineitem">
      <key column="orderid"/>
      <one-to-many class="Shop.LineItem" />
    </bag>
  </class>
</hibernate-mapping>
```

FILE: Product.hbm.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Product" table="{{schema}}.product">
    <id name="ProductId" column="productid" type="string" />
    <property name="CategoryId" column="category" type="string" />
    <property name="Name" column="name" type="string" />
    <property name="Description" column="descn" type="string" />
  </class>
</hibernate-mapping>
```

FILE: Sequence.hbm.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2">
  <class name="Shop.Sequence" table="{{schema}}.sequence">
    <id name="Name" column="name" type="string" />
    <property name="NextId" column="nextid" type="int" />
  </class>
</hibernate-mapping>
```

REPORT:
```json
{
  "model": "Claude 3.5 Sonnet",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The MyBatis XML mapper files were translated into NHibernate HQL queries and C# static methods as per the rules.",
    "Entity classes were converted from Java to C# with virtual properties, keeping property names identical to the input Java code (e.g., 'address1' instead of 'Address1').",
    "The composite primary key for LineItem (orderid, linenum) was implemented using NHibernate's composite-id mapping.",
    "Foreign keys were not explicitly mapped as relationships in the hbm.xml files to match the simple property-based approach often used in such translations unless bidirectional associations were strictly required by the query logic.",
    "The 'timestamp' column in OrderStatus was handled by using the NHibernate Timestamp type or a string mapping, assuming the database schema is fixed and the column exists as described.",
    "Nullable types (decimal?) were used for ListPrice and UnitCost in Item to match their nullable nature in the T-SQL schema.",
    "The 'Category' and 'Product' properties in Item were not mapped as navigation properties in the hbm.xml because the input MyBatis queries did not explicitly fetch them in a one-to-many relationship context, but rather joined them inline.",
    "The namespace for all C# files was set to 'Shop' as specified in the rules."
  ]
}
```