FILE: Account.cs | CSharpEntity
```csharp
namespace Shop;

public class Account
{
    public virtual string Username { get; set; } = null!;
    public virtual string Password { get; set; } = null!;
    public virtual string Email { get; set; } = null!;
    public virtual string FirstName { get; set; } = null!;
    public virtual string LastName { get; set; } = null!;
    public virtual string? Status { get; set; }
    public virtual string Address1 { get; set; } = null!;
    public virtual string? Address2 { get; set; }
    public virtual string City { get; set; } = null!;
    public virtual string State { get; set; } = null!;
    public virtual string Zip { get; set; } = null!;
    public virtual string Country { get; set; } = null!;
    public virtual string Phone { get; set; } = null!;
    public virtual string? FavouriteCategoryId { get; set; }
    public virtual string LanguagePreference { get; set; } = null!;
    public virtual bool ListOption { get; set; }
    public virtual bool BannerOption { get; set; }
    public virtual string? BannerName { get; set; }
}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace Shop;

public class Category
{
    private string _categoryId = string.Empty;

    public virtual string CategoryId
    {
        get => _categoryId;
        set => _categoryId = value.Trim();
    }

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public override string ToString() => CategoryId;
}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace Shop;

public class Item
{
    private string _itemId = string.Empty;

    public virtual string ItemId
    {
        get => _itemId;
        set => _itemId = value.Trim();
    }

    public virtual Product? Product { get; set; }

    public virtual int SupplierId { get; set; }

    public virtual decimal? ListPrice { get; set; }

    public virtual decimal? UnitCost { get; set; }

    public virtual string? Status { get; set; }

    public virtual string? Attribute1 { get; set; }

    public virtual string? Attribute2 { get; set; }

    public virtual string? Attribute3 { get; set; }

    public virtual string? Attribute4 { get; set; }

    public virtual string? Attribute5 { get; set; }

    public virtual int Quantity { get; set; }

    public override string ToString() => $"({ItemId}-{Product?.ProductId})";
}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace Shop;

public class LineItem
{
    public virtual int OrderId { get; set; }

    public virtual int LineNumber { get; set; }

    public virtual int Quantity { get; set; }

    public virtual string ItemId { get; set; } = null!;

    public virtual decimal UnitPrice { get; set; }

    public virtual Item? Item { get; set; }

    public override bool Equals(object? obj) =>
        obj is LineItem other && OrderId == other.OrderId && LineNumber == other.LineNumber;

    public override int GetHashCode() => HashCode.Combine(OrderId, LineNumber);
}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public virtual int OrderId { get; set; }

    public virtual string Username { get; set; } = null!;

    public virtual DateTime OrderDate { get; set; }

    public virtual string ShipAddress1 { get; set; } = null!;

    public virtual string? ShipAddress2 { get; set; }

    public virtual string ShipCity { get; set; } = null!;

    public virtual string ShipState { get; set; } = null!;

    public virtual string ShipZip { get; set; } = null!;

    public virtual string ShipCountry { get; set; } = null!;

    public virtual string BillAddress1 { get; set; } = null!;

    public virtual string? BillAddress2 { get; set; }

    public virtual string BillCity { get; set; } = null!;

    public virtual string BillState { get; set; } = null!;

    public virtual string BillZip { get; set; } = null!;

    public virtual string BillCountry { get; set; } = null!;

    public virtual string Courier { get; set; } = null!;

    public virtual decimal TotalPrice { get; set; }

    public virtual string BillToFirstName { get; set; } = null!;

    public virtual string BillToLastName { get; set; } = null!;

    public virtual string ShipToFirstName { get; set; } = null!;

    public virtual string ShipToLastName { get; set; } = null!;

    public virtual string CreditCard { get; set; } = null!;

    public virtual string ExpiryDate { get; set; } = null!;

    public virtual string CardType { get; set; } = null!;

    public virtual string Locale { get; set; } = null!;

    public virtual string Status { get; set; } = null!;

    public virtual IList<LineItem> LineItems { get; set; } = new List<LineItem>();
}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    private string _productId = string.Empty;

    public virtual string ProductId
    {
        get => _productId;
        set => _productId = value.Trim();
    }

    public virtual string CategoryId { get; set; } = null!;

    public virtual string? Name { get; set; }

    public virtual string? Description { get; set; }

    public override string ToString() => Name ?? string.Empty;
}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace Shop;

public class Sequence
{
    public Sequence()
    {
    }

    public Sequence(string name, int nextId)
    {
        Name = name;
        NextId = nextId;
    }

    public virtual string Name { get; set; } = null!;

    public virtual int NextId { get; set; }
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">

  <class name="Account" mutable="false">
    <subselect>
      SELECT
        SIGNON.USERNAME AS username,
        SIGNON.PASSWORD AS password,
        ACCOUNT.EMAIL AS email,
        ACCOUNT.FIRSTNAME AS firstName,
        ACCOUNT.LASTNAME AS lastName,
        ACCOUNT.STATUS AS status,
        ACCOUNT.ADDR1 AS address1,
        ACCOUNT.ADDR2 AS address2,
        ACCOUNT.CITY AS city,
        ACCOUNT.STATE AS state,
        ACCOUNT.ZIP AS zip,
        ACCOUNT.COUNTRY AS country,
        ACCOUNT.PHONE AS phone,
        PROFILE.LANGPREF AS languagePreference,
        PROFILE.FAVCATEGORY AS favouriteCategoryId,
        CAST(COALESCE(PROFILE.MYLISTOPT, 0) AS bit) AS listOption,
        CAST(COALESCE(PROFILE.BANNEROPT, 0) AS bit) AS bannerOption,
        BANNERDATA.BANNERNAME AS bannerName
      FROM {{schema}}.ACCOUNT
      INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
      INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
      INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    </subselect>
    <synchronize table="{{schema}}.account" />
    <synchronize table="{{schema}}.signon" />
    <synchronize table="{{schema}}.profile" />
    <synchronize table="{{schema}}.bannerdata" />
    <id name="Username" column="username" type="string">
      <generator class="assigned" />
    </id>
    <property name="Password" column="password" type="string" />
    <property name="Email" column="email" type="string" />
    <property name="FirstName" column="firstName" type="string" />
    <property name="LastName" column="lastName" type="string" />
    <property name="Status" column="status" type="string" />
    <property name="Address1" column="address1" type="string" />
    <property name="Address2" column="address2" type="string" />
    <property name="City" column="city" type="string" />
    <property name="State" column="state" type="string" />
    <property name="Zip" column="zip" type="string" />
    <property name="Country" column="country" type="string" />
    <property name="Phone" column="phone" type="string" />
    <property name="FavouriteCategoryId" column="favouriteCategoryId" type="string" />
    <property name="LanguagePreference" column="languagePreference" type="string" />
    <property name="ListOption" column="listOption" type="boolean" />
    <property name="BannerOption" column="bannerOption" type="boolean" />
    <property name="BannerName" column="bannerName" type="string" />
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="CategoryId" column="catid" type="string">
      <generator class="assigned" />
    </id>
    <property name="Name" column="name" type="string" />
    <property name="Description" column="descn" type="string" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="ProductId" column="productid" type="string">
      <generator class="assigned" />
    </id>
    <property name="CategoryId" column="category" type="string" />
    <property name="Name" column="name" type="string" />
    <property name="Description" column="descn" type="string" />
  </class>

  <class name="Item" mutable="false">
    <subselect>
      SELECT
        I.ITEMID AS itemId,
        I.PRODUCTID AS productId,
        I.LISTPRICE AS listPrice,
        I.UNITCOST AS unitCost,
        COALESCE(I.SUPPLIER, 0) AS supplierId,
        I.STATUS AS status,
        I.ATTR1 AS attribute1,
        I.ATTR2 AS attribute2,
        I.ATTR3 AS attribute3,
        I.ATTR4 AS attribute4,
        I.ATTR5 AS attribute5,
        V.QTY AS quantity
      FROM {{schema}}.ITEM I
      INNER JOIN {{schema}}.INVENTORY V ON V.ITEMID = I.ITEMID
      INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
    </subselect>
    <synchronize table="{{schema}}.item" />
    <synchronize table="{{schema}}.inventory" />
    <synchronize table="{{schema}}.product" />
    <id name="ItemId" column="itemId" type="string">
      <generator class="assigned" />
    </id>
    <many-to-one name="Product" column="productId" class="Product" />
    <property name="SupplierId" column="supplierId" type="int" />
    <property name="ListPrice" column="listPrice" type="decimal" />
    <property name="UnitCost" column="unitCost" type="decimal" />
    <property name="Status" column="status" type="string" />
    <property name="Attribute1" column="attribute1" type="string" />
    <property name="Attribute2" column="attribute2" type="string" />
    <property name="Attribute3" column="attribute3" type="string" />
    <property name="Attribute4" column="attribute4" type="string" />
    <property name="Attribute5" column="attribute5" type="string" />
    <property name="Quantity" column="quantity" type="int" />
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="OrderId" column="orderid" type="int" />
      <key-property name="LineNumber" column="linenum" type="int" />
    </composite-id>
    <property name="ItemId" column="itemid" type="string" insert="false" update="false" />
    <property name="Quantity" column="quantity" type="int" />
    <property name="UnitPrice" column="unitprice" type="decimal" />
    <many-to-one name="Item" column="itemid" class="Item" insert="false" update="false" />
  </class>

  <class name="Order" mutable="false">
    <subselect>
      SELECT
        O.ORDERID AS orderId,
        O.USERID AS username,
        O.ORDERDATE AS orderDate,
        O.SHIPADDR1 AS shipAddress1,
        O.SHIPADDR2 AS shipAddress2,
        O.SHIPCITY AS shipCity,
        O.SHIPSTATE AS shipState,
        O.SHIPZIP AS shipZip,
        O.SHIPCOUNTRY AS shipCountry,
        O.BILLADDR1 AS billAddress1,
        O.BILLADDR2 AS billAddress2,
        O.BILLCITY AS billCity,
        O.BILLSTATE AS billState,
        O.BILLZIP AS billZip,
        O.BILLCOUNTRY AS billCountry,
        O.COURIER AS courier,
        O.TOTALPRICE AS totalPrice,
        O.BILLTOFIRSTNAME AS billToFirstName,
        O.BILLTOLASTNAME AS billToLastName,
        O.SHIPTOFIRSTNAME AS shipToFirstName,
        O.SHIPTOLASTNAME AS shipToLastName,
        O.CREDITCARD AS creditCard,
        O.EXPRDATE AS expiryDate,
        O.CARDTYPE AS cardType,
        O.LOCALE AS locale,
        S.STATUS AS status
      FROM {{schema}}.ORDERS O
      INNER JOIN {{schema}}.ORDERSTATUS S ON O.ORDERID = S.ORDERID
    </subselect>
    <synchronize table="{{schema}}.orders" />
    <synchronize table="{{schema}}.orderstatus" />
    <id name="OrderId" column="orderId" type="int">
      <generator class="assigned" />
    </id>
    <property name="Username" column="username" type="string" />
    <property name="OrderDate" column="orderDate" type="DateTime" />
    <property name="ShipAddress1" column="shipAddress1" type="string" />
    <property name="ShipAddress2" column="shipAddress2" type="string" />
    <property name="ShipCity" column="shipCity" type="string" />
    <property name="ShipState" column="shipState" type="string" />
    <property name="ShipZip" column="shipZip" type="string" />
    <property name="ShipCountry" column="shipCountry" type="string" />
    <property name="BillAddress1" column="billAddress1" type="string" />
    <property name="BillAddress2" column="billAddress2" type="string" />
    <property name="BillCity" column="billCity" type="string" />
    <property name="BillState" column="billState" type="string" />
    <property name="BillZip" column="billZip" type="string" />
    <property name="BillCountry" column="billCountry" type="string" />
    <property name="Courier" column="courier" type="string" />
    <property name="TotalPrice" column="totalPrice" type="decimal" />
    <property name="BillToFirstName" column="billToFirstName" type="string" />
    <property name="BillToLastName" column="billToLastName" type="string" />
    <property name="ShipToFirstName" column="shipToFirstName" type="string" />
    <property name="ShipToLastName" column="shipToLastName" type="string" />
    <property name="CreditCard" column="creditCard" type="string" />
    <property name="ExpiryDate" column="expiryDate" type="string" />
    <property name="CardType" column="cardType" type="string" />
    <property name="Locale" column="locale" type="string" />
    <property name="Status" column="status" type="string" />
    <bag name="LineItems" inverse="true" lazy="true">
      <key column="orderid" />
      <one-to-many class="LineItem" />
    </bag>
  </class>

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="Name" column="name" type="string">
      <generator class="assigned" />
    </id>
    <property name="NextId" column="nextid" type="int" />
  </class>

</hibernate-mapping>
```

FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetAccountByUsernameQuery
{
    private const string hql = """
        select a from Account a
        where a.Username = :username
        """;

    public static IQuery GetAccountByUsername(ISession session, string username) =>
        session.CreateQuery(hql).SetString("username", username);
}
```

FILE: GetAccountByUsername.hql | HqlQuery
```
select a from Account a
where a.Username = :username
```

FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetAccountByUsernameAndPasswordQuery
{
    private const string hql = """
        select a from Account a
        where a.Username = :username
          and a.Password = :password
        """;

    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password) =>
        session.CreateQuery(hql)
            .SetString("username", username)
            .SetString("password", password);
}
```

FILE: GetAccountByUsernameAndPassword.hql | HqlQuery
```
select a from Account a
where a.Username = :username
  and a.Password = :password
```

FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetCategoryQuery
{
    private const string hql = """
        select c from Category c
        where c.CategoryId = :categoryId
        """;

    public static IQuery GetCategory(ISession session, string categoryId) =>
        session.CreateQuery(hql).SetString("categoryId", categoryId);
}
```

FILE: GetCategory.hql | HqlQuery
```
select c from Category c
where c.CategoryId = :categoryId
```

FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetCategoryListQuery
{
    private const string hql = """
        select c from Category c
        """;

    public static IQuery GetCategoryList(ISession session) =>
        session.CreateQuery(hql);
}
```

FILE: GetCategoryList.hql | HqlQuery
```
select c from Category c
```

FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetItemListByProductQuery
{
    private const string sql = """
        SELECT
          I.ITEMID AS itemId,
          I.PRODUCTID AS productId,
          I.LISTPRICE AS listPrice,
          I.UNITCOST AS unitCost,
          COALESCE(I.SUPPLIER, 0) AS supplierId,
          I.STATUS AS status,
          I.ATTR1 AS attribute1,
          I.ATTR2 AS attribute2,
          I.ATTR3 AS attribute3,
          I.ATTR4 AS attribute4,
          I.ATTR5 AS attribute5,
          CAST(0 AS int) AS quantity
        FROM {{schema}}.ITEM I
        INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
        WHERE I.PRODUCTID = :productId
        """;

    public static IQuery GetItemListByProduct(ISession session, string productId) =>
        session.CreateSQLQuery(sql)
            .AddEntity(typeof(Item))
            .SetString("productId", productId);
}
```

FILE: GetItemListByProduct.sql | SqlQuery
```sql
SELECT
  I.ITEMID AS itemId,
  I.PRODUCTID AS productId,
  I.LISTPRICE AS listPrice,
  I.UNITCOST AS unitCost,
  COALESCE(I.SUPPLIER, 0) AS supplierId,
  I.STATUS AS status,
  I.ATTR1 AS attribute1,
  I.ATTR2 AS attribute2,
  I.ATTR3 AS attribute3,
  I.ATTR4 AS attribute4,
  I.ATTR5 AS attribute5,
  CAST(0 AS int) AS quantity
FROM {{schema}}.ITEM I
INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
WHERE I.PRODUCTID = :productId
```

FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetItemQuery
{
    private const string hql = """
        select i from Item i
        where i.ItemId = :itemId
        """;

    public static IQuery GetItem(ISession session, string itemId) =>
        session.CreateQuery(hql).SetString("itemId", itemId);
}
```

FILE: GetItem.hql | HqlQuery
```
select i from Item i
where i.ItemId = :itemId
```

FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetInventoryQuantityQuery
{
    private const string sql = """
        SELECT QTY AS value
        FROM {{schema}}.INVENTORY
        WHERE ITEMID = :itemId
        """;

    public static IQuery GetInventoryQuantity(ISession session, string itemId) =>
        session.CreateSQLQuery(sql)
            .AddScalar("value", NHibernateUtil.Int32)
            .SetString("itemId", itemId);
}
```

FILE: GetInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value
FROM {{schema}}.INVENTORY
WHERE ITEMID = :itemId
```

FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetLineItemsByOrderIdQuery
{
    private const string hql = """
        select l from LineItem l
        where l.OrderId = :orderId
        """;

    public static IQuery GetLineItemsByOrderId(ISession session, int orderId) =>
        session.CreateQuery(hql).SetInt32("orderId", orderId);
}
```

FILE: GetLineItemsByOrderId.hql | HqlQuery
```
select l from LineItem l
where l.OrderId = :orderId
```

FILE: GetOrder.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class GetOrderQuery
{
    public static IQueryable<Order> GetOrder(ISession session, int orderId) =>
        session.Query<Order>().Where(o => o.OrderId == orderId);
}
```

FILE: GetOrdersByUsername.cs | CSharpLinqQuery
```csharp
using NHibernate;
using NHibernate.Linq;

namespace Shop;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable<Order> GetOrdersByUsername(ISession session, string username) =>
        session.Query<Order>()
            .Where(o => o.Username == username)
            .OrderBy(o => o.OrderDate);
}
```

FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetProductQuery
{
    private const string hql = """
        select p from Product p
        where p.ProductId = :productId
        """;

    public static IQuery GetProduct(ISession session, string productId) =>
        session.CreateQuery(hql).SetString("productId", productId);
}
```

FILE: GetProduct.hql | HqlQuery
```
select p from Product p
where p.ProductId = :productId
```

FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetProductListByCategoryQuery
{
    private const string hql = """
        select p from Product p
        where p.CategoryId = :categoryId
        """;

    public static IQuery GetProductListByCategory(ISession session, string categoryId) =>
        session.CreateQuery(hql).SetString("categoryId", categoryId);
}
```

FILE: GetProductListByCategory.hql | HqlQuery
```
select p from Product p
where p.CategoryId = :categoryId
```

FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class SearchProductListQuery
{
    private const string hql = """
        select p from Product p
        where lower(p.Name) like :keywords
        """;

    public static IQuery SearchProductList(ISession session, string keywords) =>
        session.CreateQuery(hql).SetString("keywords", keywords);
}
```

FILE: SearchProductList.hql | HqlQuery
```
select p from Product p
where lower(p.Name) like :keywords
```

FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetSequenceQuery
{
    private const string hql = """
        select s from Sequence s
        where s.Name = :name
        """;

    public static IQuery GetSequence(ISession session, string name) =>
        session.CreateQuery(hql).SetString("name", name);
}
```

FILE: GetSequence.hql | HqlQuery
```
select s from Sequence s
where s.Name = :name
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "C# namespace Shop is used for all files, as the example in the task gives; the Java package has no C# equivalent in the input.",
    "Account, Item and Order are mapped to read-only subselect classes (mutable false) that repeat the MyBatis joins of their result, so the inner-join semantics of the source queries are kept. The subselects name the same tables with the schema placeholder.",
    "Account.Password is filled by the subselect, so GetAccountByUsername also sets it, while MyBatis leaves it null. Password is not among the compared fields.",
    "listOption and bannerOption use CAST(COALESCE(column, 0) AS bit), which reproduces MyBatis: a NULL int gives false, a nonzero int gives true.",
    "Item.supplierId uses COALESCE(SUPPLIER, 0), because an int primitive in MyBatis stays 0 when the column is NULL.",
    "GetItemListByProduct is written as native SQL. It must not require an inventory row, since MyBatis does not join INVENTORY there, and quantity is the constant 0 because MyBatis does not select it.",
    "GetItem uses the Item subselect, which requires an INVENTORY row (inner join), as the MyBatis query does.",
    "GetInventoryQuantity is native SQL with AddScalar. With one selected field NHibernate returns each row as an int scalar, not as a one-element array; the caller compares the values.",
    "Order is a subselect over ORDERS joined to ORDERSTATUS, as in MyBatis. An order with several ORDERSTATUS rows gives the same number of rows, but NHibernate returns the same instance for repeated ids. The translation is exact when each order has one status row.",
    "The Order queries are written with LINQ, to avoid the HQL keyword order in the entity name. GetOrdersByUsername orders by OrderDate only, as MyBatis does; ties are unordered in both.",
    "Order.LineItems is a lazy bag over LINEITEM by orderid, typed IList<LineItem> because NHibernate needs an interface collection type. MyBatis leaves it empty, and it is not compared.",
    "LineItem uses a composite key with mapped true, so Equals and GetHashCode are overridden on the key. ItemId and Item map the same column with insert and update off. Item is not guaranteed to exist, since LINEITEM has no foreign key; it is loaded lazily.",
    "LineItem.total is not mapped and not reproduced. In MyBatis rows the item is null, so total is null. The Java constructors, initOrder, addLineItem, calculateTotal, getFormattedOrderDate and toString methods are not translated: they are not data access, and they depend on Cart and CartItem, which are not in the input.",
    "The Java Serializable interface and serialVersionUID are dropped.",
    "CategoryId, ProductId and ItemId setters trim the value, as the Java setters do. The trimming happens on hydration too, since NHibernate uses the setters.",
    "Types: BigDecimal to decimal (nullable where the column is nullable), LocalDateTime to DateTime (the SQL date column gives midnight), boolean to bool with the boolean type, int to int.",
    "Sequence.getSequence is not in the list of queries, but it is in the input, so it is translated as GetSequence with a name parameter, which is the field the MyBatis statement reads. The insert and update methods of the mapper interfaces have no statement in the input, so they are not translated.",
    "The HQL and SQL texts are written both as C# constants and as separate .hql and .sql files, with identical text.",
    "All mapping is in one file, Shop.hbm.xml, with a namespace attribute and no assembly attribute. The schema placeholder is used in schema attributes, in synchronize tables and in the SQL texts.",
    "The keywords parameter of SearchProductList is used as a LIKE pattern exactly as the MyBatis statement uses it, with lower() kept on the product name."
  ]
}
```