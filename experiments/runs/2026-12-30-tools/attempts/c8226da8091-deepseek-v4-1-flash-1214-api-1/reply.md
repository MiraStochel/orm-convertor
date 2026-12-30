FILE: Account.cs | CSharpEntity
```csharp
namespace Shop;

public class Account
{
    public virtual string? username { get; set; }
    public virtual string? password { get; set; }
    public virtual string? email { get; set; }
    public virtual string? firstName { get; set; }
    public virtual string? lastName { get; set; }
    public virtual string? status { get; set; }
    public virtual string? address1 { get; set; }
    public virtual string? address2 { get; set; }
    public virtual string? city { get; set; }
    public virtual string? state { get; set; }
    public virtual string? zip { get; set; }
    public virtual string? country { get; set; }
    public virtual string? phone { get; set; }
    public virtual string? favouriteCategoryId { get; set; }
    public virtual string? languagePreference { get; set; }
    public virtual bool listOption { get; set; }
    public virtual bool bannerOption { get; set; }
    public virtual string? bannerName { get; set; }
}
```
FILE: Category.cs | CSharpEntity
```csharp
namespace Shop;

public class Category
{
    public virtual string? categoryId { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
}
```
FILE: Item.cs | CSharpEntity
```csharp
namespace Shop;

public class Item
{
    public virtual string? itemId { get; set; }
    public virtual decimal? listPrice { get; set; }
    public virtual decimal? unitCost { get; set; }
    public virtual int supplierId { get; set; }
    public virtual string? status { get; set; }
    public virtual string? attribute1 { get; set; }
    public virtual string? attribute2 { get; set; }
    public virtual string? attribute3 { get; set; }
    public virtual string? attribute4 { get; set; }
    public virtual string? attribute5 { get; set; }
    public virtual Product? product { get; set; }
    public virtual int quantity { get; set; }
}
```
FILE: LineItem.cs | CSharpEntity
```csharp
namespace Shop;

public class LineItem
{
    public virtual int orderId { get; set; }
    public virtual int lineNumber { get; set; }
    public virtual int quantity { get; set; }
    public virtual string? itemId { get; set; }
    public virtual decimal? unitPrice { get; set; }
    public virtual Item? item { get; set; }
    public virtual decimal? total { get; set; }

    public override bool Equals(object? obj)
    {
        return obj is LineItem other && orderId == other.orderId && lineNumber == other.lineNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(orderId, lineNumber);
    }
}
```
FILE: Order.cs | CSharpEntity
```csharp
namespace Shop;

public class Order
{
    public virtual int orderId { get; set; }
    public virtual string? username { get; set; }
    public virtual DateTime orderDate { get; set; }
    public virtual string? shipAddress1 { get; set; }
    public virtual string? shipAddress2 { get; set; }
    public virtual string? shipCity { get; set; }
    public virtual string? shipState { get; set; }
    public virtual string? shipZip { get; set; }
    public virtual string? shipCountry { get; set; }
    public virtual string? billAddress1 { get; set; }
    public virtual string? billAddress2 { get; set; }
    public virtual string? billCity { get; set; }
    public virtual string? billState { get; set; }
    public virtual string? billZip { get; set; }
    public virtual string? billCountry { get; set; }
    public virtual string? courier { get; set; }
    public virtual decimal? totalPrice { get; set; }
    public virtual string? billToFirstName { get; set; }
    public virtual string? billToLastName { get; set; }
    public virtual string? shipToFirstName { get; set; }
    public virtual string? shipToLastName { get; set; }
    public virtual string? creditCard { get; set; }
    public virtual string? expiryDate { get; set; }
    public virtual string? cardType { get; set; }
    public virtual string? locale { get; set; }
    public virtual string? status { get; set; }
    public virtual IList<LineItem> lineItems { get; set; } = new List<LineItem>();
}
```
FILE: Product.cs | CSharpEntity
```csharp
namespace Shop;

public class Product
{
    public virtual string? productId { get; set; }
    public virtual string? categoryId { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
}
```
FILE: Sequence.cs | CSharpEntity
```csharp
namespace Shop;

public class Sequence
{
    public virtual string? name { get; set; }
    public virtual int nextId { get; set; }
}
```
FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="Shop">
  <class name="Account" table="account" schema="{{schema}}">
    <id name="username" column="userid" type="String">
      <generator class="assigned" />
    </id>
    <property name="email" column="email" type="String" />
    <property name="firstName" column="firstname" type="String" />
    <property name="lastName" column="lastname" type="String" />
    <property name="status" column="status" type="String" />
    <property name="address1" column="addr1" type="String" />
    <property name="address2" column="addr2" type="String" />
    <property name="city" column="city" type="String" />
    <property name="state" column="state" type="String" />
    <property name="zip" column="zip" type="String" />
    <property name="country" column="country" type="String" />
    <property name="phone" column="phone" type="String" />
  </class>

  <class name="Category" table="category" schema="{{schema}}">
    <id name="categoryId" column="catid" type="String">
      <generator class="assigned" />
    </id>
    <property name="name" column="name" type="String" />
    <property name="description" column="descn" type="String" />
  </class>

  <class name="Product" table="product" schema="{{schema}}">
    <id name="productId" column="productid" type="String">
      <generator class="assigned" />
    </id>
    <property name="categoryId" column="category" type="String" />
    <property name="name" column="name" type="String" />
    <property name="description" column="descn" type="String" />
  </class>

  <class name="Item" table="item" schema="{{schema}}">
    <id name="itemId" column="itemid" type="String">
      <generator class="assigned" />
    </id>
    <property name="listPrice" column="listprice" type="Decimal" />
    <property name="unitCost" column="unitcost" type="Decimal" />
    <property name="supplierId" column="supplier" type="Int32" />
    <property name="status" column="status" type="String" />
    <property name="attribute1" column="attr1" type="String" />
    <property name="attribute2" column="attr2" type="String" />
    <property name="attribute3" column="attr3" type="String" />
    <property name="attribute4" column="attr4" type="String" />
    <property name="attribute5" column="attr5" type="String" />
    <many-to-one name="product" column="productid" class="Product" not-null="true" />
    <join table="inventory" schema="{{schema}}" optional="true">
      <key column="itemid" />
      <property name="quantity" column="qty" type="Int32" />
    </join>
  </class>

  <class name="LineItem" table="lineitem" schema="{{schema}}">
    <composite-id>
      <key-property name="orderId" column="orderid" type="Int32" />
      <key-property name="lineNumber" column="linenum" type="Int32" />
    </composite-id>
    <property name="itemId" column="itemid" type="String" />
    <property name="quantity" column="quantity" type="Int32" />
    <property name="unitPrice" column="unitprice" type="Decimal" />
  </class>

  <class name="Order" table="orders" schema="{{schema}}">
    <id name="orderId" column="orderid" type="Int32">
      <generator class="assigned" />
    </id>
    <property name="username" column="userid" type="String" />
    <property name="orderDate" column="orderdate" type="DateTime" />
    <property name="shipAddress1" column="shipaddr1" type="String" />
    <property name="shipAddress2" column="shipaddr2" type="String" />
    <property name="shipCity" column="shipcity" type="String" />
    <property name="shipState" column="shipstate" type="String" />
    <property name="shipZip" column="shipzip" type="String" />
    <property name="shipCountry" column="shipcountry" type="String" />
    <property name="billAddress1" column="billaddr1" type="String" />
    <property name="billAddress2" column="billaddr2" type="String" />
    <property name="billCity" column="billcity" type="String" />
    <property name="billState" column="billstate" type="String" />
    <property name="billZip" column="billzip" type="String" />
    <property name="billCountry" column="billcountry" type="String" />
    <property name="courier" column="courier" type="String" />
    <property name="totalPrice" column="totalprice" type="Decimal" />
    <property name="billToFirstName" column="billtofirstname" type="String" />
    <property name="billToLastName" column="billtolastname" type="String" />
    <property name="shipToFirstName" column="shiptofirstname" type="String" />
    <property name="shipToLastName" column="shiptolastname" type="String" />
    <property name="creditCard" column="creditcard" type="String" />
    <property name="expiryDate" column="exprdate" type="String" />
    <property name="cardType" column="cardtype" type="String" />
    <property name="locale" column="locale" type="String" />
  </class>

  <class name="Sequence" table="sequence" schema="{{schema}}">
    <id name="name" column="name" type="String">
      <generator class="assigned" />
    </id>
    <property name="nextId" column="nextid" type="Int32" />
  </class>
</hibernate-mapping>
```
FILE: GetAccountByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetAccountByUsernameQuery
{
    public static IQuery GetAccountByUsername(ISession session, string username)
    {
        const string sql = "SELECT SIGNON.USERNAME AS [username], ACCOUNT.EMAIL AS [email], ACCOUNT.FIRSTNAME AS [firstName], ACCOUNT.LASTNAME AS [lastName], ACCOUNT.STATUS AS [status], ACCOUNT.ADDR1 AS [address1], ACCOUNT.ADDR2 AS [address2], ACCOUNT.CITY AS [city], ACCOUNT.STATE AS [state], ACCOUNT.ZIP AS [zip], ACCOUNT.COUNTRY AS [country], ACCOUNT.PHONE AS [phone], PROFILE.LANGPREF AS [languagePreference], PROFILE.FAVCATEGORY AS [favouriteCategoryId], CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS [listOption], CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS [bannerOption], BANNERDATA.BANNERNAME AS [bannerName] FROM [{{schema}}].ACCOUNT INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY WHERE ACCOUNT.USERID = :username";
        return session.CreateSQLQuery(sql)
            .SetResultTransformer(Transformers.AliasToBean<Account>())
            .SetString("username", username);
    }
}
```
FILE: GetAccountByUsername.sql | SqlQuery
```sql
SELECT SIGNON.USERNAME AS [username], ACCOUNT.EMAIL AS [email], ACCOUNT.FIRSTNAME AS [firstName], ACCOUNT.LASTNAME AS [lastName], ACCOUNT.STATUS AS [status], ACCOUNT.ADDR1 AS [address1], ACCOUNT.ADDR2 AS [address2], ACCOUNT.CITY AS [city], ACCOUNT.STATE AS [state], ACCOUNT.ZIP AS [zip], ACCOUNT.COUNTRY AS [country], ACCOUNT.PHONE AS [phone], PROFILE.LANGPREF AS [languagePreference], PROFILE.FAVCATEGORY AS [favouriteCategoryId], CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS [listOption], CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS [bannerOption], BANNERDATA.BANNERNAME AS [bannerName] FROM [{{schema}}].ACCOUNT INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY WHERE ACCOUNT.USERID = :username
```
FILE: GetAccountByUsernameAndPassword.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQuery GetAccountByUsernameAndPassword(ISession session, string username, string password)
    {
        const string sql = "SELECT SIGNON.USERNAME AS [username], ACCOUNT.EMAIL AS [email], ACCOUNT.FIRSTNAME AS [firstName], ACCOUNT.LASTNAME AS [lastName], ACCOUNT.STATUS AS [status], ACCOUNT.ADDR1 AS [address1], ACCOUNT.ADDR2 AS [address2], ACCOUNT.CITY AS [city], ACCOUNT.STATE AS [state], ACCOUNT.ZIP AS [zip], ACCOUNT.COUNTRY AS [country], ACCOUNT.PHONE AS [phone], PROFILE.LANGPREF AS [languagePreference], PROFILE.FAVCATEGORY AS [favouriteCategoryId], CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS [listOption], CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS [bannerOption], BANNERDATA.BANNERNAME AS [bannerName] FROM [{{schema}}].ACCOUNT INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY WHERE ACCOUNT.USERID = :username AND SIGNON.PASSWORD = :password";
        return session.CreateSQLQuery(sql)
            .SetResultTransformer(Transformers.AliasToBean<Account>())
            .SetString("username", username)
            .SetString("password", password);
    }
}
```
FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT SIGNON.USERNAME AS [username], ACCOUNT.EMAIL AS [email], ACCOUNT.FIRSTNAME AS [firstName], ACCOUNT.LASTNAME AS [lastName], ACCOUNT.STATUS AS [status], ACCOUNT.ADDR1 AS [address1], ACCOUNT.ADDR2 AS [address2], ACCOUNT.CITY AS [city], ACCOUNT.STATE AS [state], ACCOUNT.ZIP AS [zip], ACCOUNT.COUNTRY AS [country], ACCOUNT.PHONE AS [phone], PROFILE.LANGPREF AS [languagePreference], PROFILE.FAVCATEGORY AS [favouriteCategoryId], CAST(ISNULL(PROFILE.MYLISTOPT, 0) AS bit) AS [listOption], CAST(ISNULL(PROFILE.BANNEROPT, 0) AS bit) AS [bannerOption], BANNERDATA.BANNERNAME AS [bannerName] FROM [{{schema}}].ACCOUNT INNER JOIN [{{schema}}].SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID INNER JOIN [{{schema}}].PROFILE ON PROFILE.USERID = ACCOUNT.USERID INNER JOIN [{{schema}}].BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY WHERE ACCOUNT.USERID = :username AND SIGNON.PASSWORD = :password
```
FILE: GetCategory.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetCategoryQuery
{
    public static IQuery GetCategory(ISession session, string categoryId)
    {
        const string sql = "SELECT CATID AS [categoryId], NAME AS [name], DESCN AS [description] FROM [{{schema}}].CATEGORY WHERE CATID = :categoryId";
        return session.CreateSQLQuery(sql)
            .SetResultTransformer(Transformers.AliasToBean<Category>())
            .SetString("categoryId", categoryId);
    }
}
```
FILE: GetCategory.sql | SqlQuery
```sql
SELECT CATID AS [categoryId], NAME AS [name], DESCN AS [description] FROM [{{schema}}].CATEGORY WHERE CATID = :categoryId
```
FILE: GetCategoryList.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetCategoryListQuery
{
    public static IQuery GetCategoryList(ISession session)
    {
        const string sql = "SELECT CATID AS [categoryId], NAME AS [name], DESCN AS [description] FROM [{{schema}}].CATEGORY";
        return session.CreateSQLQuery(sql)
            .SetResultTransformer(Transformers.AliasToBean<Category>());
    }
}
```
FILE: GetCategoryList.sql | SqlQuery
```sql
SELECT CATID AS [categoryId], NAME AS [name], DESCN AS [description] FROM [{{schema}}].CATEGORY
```
FILE: GetItemListByProduct.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetItemListByProductQuery
{
    public static IQuery GetItemListByProduct(ISession session, string productId)
    {
        const string sql = "SELECT I.ITEMID AS [itemId], I.LISTPRICE AS [listPrice], I.UNITCOST AS [unitCost], ISNULL(I.SUPPLIER, 0) AS [supplierId], I.STATUS AS [status], I.ATTR1 AS [attribute1], I.ATTR2 AS [attribute2], I.ATTR3 AS [attribute3], I.ATTR4 AS [attribute4], I.ATTR5 AS [attribute5] FROM [{{schema}}].ITEM I INNER JOIN [{{schema}}].PRODUCT P ON P.PRODUCTID = I.PRODUCTID WHERE I.PRODUCTID = :productId";
        return session.CreateSQLQuery(sql)
            .SetResultTransformer(Transformers.AliasToBean<Item>())
            .SetString("productId", productId);
    }
}
```
FILE: GetItemListByProduct.sql | SqlQuery
```sql
SELECT I.ITEMID AS [itemId], I.LISTPRICE AS [listPrice], I.UNITCOST AS [unitCost], ISNULL(I.SUPPLIER, 0) AS [supplierId], I.STATUS AS [status], I.ATTR1 AS [attribute1], I.ATTR2 AS [attribute2], I.ATTR3 AS [attribute3], I.ATTR4 AS [attribute4], I.ATTR5 AS [attribute5] FROM [{{schema}}].ITEM I INNER JOIN [{{schema}}].PRODUCT P ON P.PRODUCTID = I.PRODUCTID WHERE I.PRODUCTID = :productId
```
FILE: GetItem.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetItemQuery
{
    public static IQuery GetItem(ISession session, string itemId)
    {
        const string sql = "SELECT I.ITEMID AS [itemId], I.LISTPRICE AS [listPrice], I.UNITCOST AS [unitCost], ISNULL(I.SUPPLIER, 0) AS [supplierId], I.STATUS AS [status], I.ATTR1 AS [attribute1], I.ATTR2 AS [attribute2], I.ATTR3 AS [attribute3], I.ATTR4 AS [attribute4], I.ATTR5 AS [attribute5], V.QTY AS [quantity] FROM [{{schema}}].ITEM I INNER JOIN [{{schema}}].INVENTORY V ON I.ITEMID = V.ITEMID INNER JOIN [{{schema}}].PRODUCT P ON P.PRODUCTID = I.PRODUCTID WHERE I.ITEMID = :itemId";
        return session.CreateSQLQuery(sql)
            .SetResultTransformer(Transformers.AliasToBean<Item>())
            .SetString("itemId", itemId);
    }
}
```
FILE: GetItem.sql | SqlQuery
```sql
SELECT I.ITEMID AS [itemId], I.LISTPRICE AS [listPrice], I.UNITCOST AS [unitCost], ISNULL(I.SUPPLIER, 0) AS [supplierId], I.STATUS AS [status], I.ATTR1 AS [attribute1], I.ATTR2 AS [attribute2], I.ATTR3 AS [attribute3], I.ATTR4 AS [attribute4], I.ATTR5 AS [attribute5], V.QTY AS [quantity] FROM [{{schema}}].ITEM I INNER JOIN [{{schema}}].INVENTORY V ON I.ITEMID = V.ITEMID INNER JOIN [{{schema}}].PRODUCT P ON P.PRODUCTID = I.PRODUCTID WHERE I.ITEMID = :itemId
```
FILE: GetInventoryQuantity.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetInventoryQuantityQuery
{
    public static IQuery GetInventoryQuantity(ISession session, string itemId)
    {
        const string hql = "select i.quantity from Item i where i.itemId = :itemId and i.quantity is not null";
        return session.CreateQuery(hql)
            .SetString("itemId", itemId);
    }
}
```
FILE: GetInventoryQuantity.hql | HqlQuery
```hql
select i.quantity from Item i where i.itemId = :itemId and i.quantity is not null
```
FILE: GetLineItemsByOrderId.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetLineItemsByOrderIdQuery
{
    public static IQuery GetLineItemsByOrderId(ISession session, int orderId)
    {
        const string sql = "SELECT ORDERID AS [orderId], LINENUM AS [lineNumber], ITEMID AS [itemId], QUANTITY AS [quantity], UNITPRICE AS [unitPrice] FROM [{{schema}}].LINEITEM WHERE ORDERID = :orderId";
        return session.CreateSQLQuery(sql)
            .SetResultTransformer(Transformers.AliasToBean<LineItem>())
            .SetInt32("orderId", orderId);
    }
}
```
FILE: GetLineItemsByOrderId.sql | SqlQuery
```sql
SELECT ORDERID AS [orderId], LINENUM AS [lineNumber], ITEMID AS [itemId], QUANTITY AS [quantity], UNITPRICE AS [unitPrice] FROM [{{schema}}].LINEITEM WHERE ORDERID = :orderId
```
FILE: GetOrder.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetOrderQuery
{
    public static IQuery GetOrder(ISession session, int orderId)
    {
        const string sql = "SELECT BILLADDR1 AS [billAddress1], BILLADDR2 AS [billAddress2], BILLCITY AS [billCity], BILLCOUNTRY AS [billCountry], BILLSTATE AS [billState], BILLTOFIRSTNAME AS [billToFirstName], BILLTOLASTNAME AS [billToLastName], BILLZIP AS [billZip], SHIPADDR1 AS [shipAddress1], SHIPADDR2 AS [shipAddress2], SHIPCITY AS [shipCity], SHIPCOUNTRY AS [shipCountry], SHIPSTATE AS [shipState], SHIPTOFIRSTNAME AS [shipToFirstName], SHIPTOLASTNAME AS [shipToLastName], SHIPZIP AS [shipZip], CARDTYPE AS [cardType], COURIER AS [courier], CREDITCARD AS [creditCard], EXPRDATE AS [expiryDate], LOCALE AS [locale], ORDERDATE AS [orderDate], ORDERS.ORDERID AS [orderId], TOTALPRICE AS [totalPrice], USERID AS [username], STATUS AS [status] FROM [{{schema}}].ORDERS INNER JOIN [{{schema}}].ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID WHERE ORDERS.ORDERID = :orderId";
        return session.CreateSQLQuery(sql)
            .SetResultTransformer(Transformers.AliasToBean<Order>())
            .SetInt32("orderId", orderId);
    }
}
```
FILE: GetOrder.sql | SqlQuery
```sql
SELECT BILLADDR1 AS [billAddress1], BILLADDR2 AS [billAddress2], BILLCITY AS [billCity], BILLCOUNTRY AS [billCountry], BILLSTATE AS [billState], BILLTOFIRSTNAME AS [billToFirstName], BILLTOLASTNAME AS [billToLastName], BILLZIP AS [billZip], SHIPADDR1 AS [shipAddress1], SHIPADDR2 AS [shipAddress2], SHIPCITY AS [shipCity], SHIPCOUNTRY AS [shipCountry], SHIPSTATE AS [shipState], SHIPTOFIRSTNAME AS [shipToFirstName], SHIPTOLASTNAME AS [shipToLastName], SHIPZIP AS [shipZip], CARDTYPE AS [cardType], COURIER AS [courier], CREDITCARD AS [creditCard], EXPRDATE AS [expiryDate], LOCALE AS [locale], ORDERDATE AS [orderDate], ORDERS.ORDERID AS [orderId], TOTALPRICE AS [totalPrice], USERID AS [username], STATUS AS [status] FROM [{{schema}}].ORDERS INNER JOIN [{{schema}}].ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID WHERE ORDERS.ORDERID = :orderId
```
FILE: GetOrdersByUsername.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetOrdersByUsernameQuery
{
    public static IQuery GetOrdersByUsername(ISession session, string username)
    {
        const string sql = "SELECT BILLADDR1 AS [billAddress1], BILLADDR2 AS [billAddress2], BILLCITY AS [billCity], BILLCOUNTRY AS [billCountry], BILLSTATE AS [billState], BILLTOFIRSTNAME AS [billToFirstName], BILLTOLASTNAME AS [billToLastName], BILLZIP AS [billZip], SHIPADDR1 AS [shipAddress1], SHIPADDR2 AS [shipAddress2], SHIPCITY AS [shipCity], SHIPCOUNTRY AS [shipCountry], SHIPSTATE AS [shipState], SHIPTOFIRSTNAME AS [shipToFirstName], SHIPTOLASTNAME AS [shipToLastName], SHIPZIP AS [shipZip], CARDTYPE AS [cardType], COURIER AS [courier], CREDITCARD AS [creditCard], EXPRDATE AS [expiryDate], LOCALE AS [locale], ORDERDATE AS [orderDate], ORDERS.ORDERID AS [orderId], TOTALPRICE AS [totalPrice], USERID AS [username], STATUS AS [status] FROM [{{schema}}].ORDERS INNER JOIN [{{schema}}].ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID WHERE ORDERS.USERID = :username ORDER BY ORDERDATE";
        return session.CreateSQLQuery(sql)
            .SetResultTransformer(Transformers.AliasToBean<Order>())
            .SetString("username", username);
    }
}
```
FILE: GetOrdersByUsername.sql | SqlQuery
```sql
SELECT BILLADDR1 AS [billAddress1], BILLADDR2 AS [billAddress2], BILLCITY AS [billCity], BILLCOUNTRY AS [billCountry], BILLSTATE AS [billState], BILLTOFIRSTNAME AS [billToFirstName], BILLTOLASTNAME AS [billToLastName], BILLZIP AS [billZip], SHIPADDR1 AS [shipAddress1], SHIPADDR2 AS [shipAddress2], SHIPCITY AS [shipCity], SHIPCOUNTRY AS [shipCountry], SHIPSTATE AS [shipState], SHIPTOFIRSTNAME AS [shipToFirstName], SHIPTOLASTNAME AS [shipToLastName], SHIPZIP AS [shipZip], CARDTYPE AS [cardType], COURIER AS [courier], CREDITCARD AS [creditCard], EXPRDATE AS [expiryDate], LOCALE AS [locale], ORDERDATE AS [orderDate], ORDERS.ORDERID AS [orderId], TOTALPRICE AS [totalPrice], USERID AS [username], STATUS AS [status] FROM [{{schema}}].ORDERS INNER JOIN [{{schema}}].ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID WHERE ORDERS.USERID = :username ORDER BY ORDERDATE
```
FILE: GetProduct.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetProductQuery
{
    public static IQuery GetProduct(ISession session, string productId)
    {
        const string sql = "SELECT PRODUCTID AS [productId], NAME AS [name], DESCN AS [description], CATEGORY AS [categoryId] FROM [{{schema}}].PRODUCT WHERE PRODUCTID = :productId";
        return session.CreateSQLQuery(sql)
            .SetResultTransformer(Transformers.AliasToBean<Product>())
            .SetString("productId", productId);
    }
}
```
FILE: GetProduct.sql | SqlQuery
```sql
SELECT PRODUCTID AS [productId], NAME AS [name], DESCN AS [description], CATEGORY AS [categoryId] FROM [{{schema}}].PRODUCT WHERE PRODUCTID = :productId
```
FILE: GetProductListByCategory.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class GetProductListByCategoryQuery
{
    public static IQuery GetProductListByCategory(ISession session, string categoryId)
    {
        const string sql = "SELECT PRODUCTID AS [productId], NAME AS [name], DESCN AS [description], CATEGORY AS [categoryId] FROM [{{schema}}].PRODUCT WHERE CATEGORY = :categoryId";
        return session.CreateSQLQuery(sql)
            .SetResultTransformer(Transformers.AliasToBean<Product>())
            .SetString("categoryId", categoryId);
    }
}
```
FILE: GetProductListByCategory.sql | SqlQuery
```sql
SELECT PRODUCTID AS [productId], NAME AS [name], DESCN AS [description], CATEGORY AS [categoryId] FROM [{{schema}}].PRODUCT WHERE CATEGORY = :categoryId
```
FILE: SearchProductList.cs | CSharpQuery
```csharp
using NHibernate;
using NHibernate.Transform;

namespace Shop;

public static class SearchProductListQuery
{
    public static IQuery SearchProductList(ISession session, string keywords)
    {
        const string sql = "SELECT PRODUCTID AS [productId], NAME AS [name], DESCN AS [description], CATEGORY AS [categoryId] FROM [{{schema}}].PRODUCT WHERE lower(name) LIKE :keywords";
        return session.CreateSQLQuery(sql)
            .SetResultTransformer(Transformers.AliasToBean<Product>())
            .SetString("keywords", keywords);
    }
}
```
FILE: SearchProductList.sql | SqlQuery
```sql
SELECT PRODUCTID AS [productId], NAME AS [name], DESCN AS [description], CATEGORY AS [categoryId] FROM [{{schema}}].PRODUCT WHERE lower(name) LIKE :keywords
```
FILE: GetSequence.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class GetSequenceQuery
{
    public static IQuery GetSequence(ISession session, Sequence sequence)
    {
        const string hql = "from Sequence s where s.name = :name";
        return session.CreateQuery(hql)
            .SetParameter("name", sequence.name);
    }
}
```
FILE: GetSequence.hql | HqlQuery
```hql
from Sequence s where s.name = :name
```
REPORT:
```json
{
  "model": "Claude 3.5 Sonnet",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Translated the mapper select statements as the queries; insert and update mapper methods were not represented because no query rows are returned by them.",
    "Kept Java property names as C# property names and used nullable annotations where the database columns are nullable.",
    "Used native SQL with NHibernate AliasToBean for joined result mappings so the flattened entity properties match the MyBatis result mappings; GetInventoryQuantity uses HQL over Item's optional inventory join.",
    "Mapped Account, Category, Product, Item, LineItem, Order and Sequence tables; Item.quantity is mapped through an optional join to inventory.",
    "The unlisted SequenceMapper getSequence query was translated with a Sequence parameter, since the source method takes a Sequence object."
  ]
}
```