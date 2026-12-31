FILE: Account.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("account", Schema = "{{schema}}")]
[Keyless]
public class Account
{
    public string? username { get; set; }

    public string? password { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? email { get; set; }

    [Required]
    [Column("firstname", TypeName="varchar")]
    [MaxLength(80)]
    public string? firstName { get; set; }

    [Required]
    [Column("lastname", TypeName="varchar")]
    [MaxLength(80)]
    public string? lastName { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(2)]
    public string? status { get; set; }

    [Required]
    [Column("ADDR1", TypeName="varchar")]
    [MaxLength(80)]
    public string? address1 { get; set; }

    [Column("ADDR2", TypeName="varchar")]
    [MaxLength(40)]
    public string? address2 { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? city { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? state { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(20)]
    public string? zip { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(20)]
    public string? country { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? phone { get; set; }

    public string? favouriteCategoryId { get; set; }

    public string? languagePreference { get; set; }

    public required bool listOption { get; set; }

    public required bool bannerOption { get; set; }

    public string? bannerName { get; set; }

}
```

FILE: Category.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("category", Schema = "{{schema}}")]
public class Category
{
    [Key]
    [Column("CATID", TypeName="varchar")]
    [MaxLength(10)]
    public string categoryId { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? name { get; set; }

    [Column("DESCN", TypeName="varchar")]
    [MaxLength(255)]
    public string? description { get; set; }

}
```

FILE: Item.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("item", Schema = "{{schema}}")]
public class Item
{
    [Key]
    [Column("itemid", TypeName="varchar")]
    [MaxLength(10)]
    public string itemId { get; set; }

    [Column("listprice", TypeName="decimal")]
    [Precision(10, 2)]
    public decimal? listPrice { get; set; }

    [Column("unitcost", TypeName="decimal")]
    [Precision(10, 2)]
    public decimal? unitCost { get; set; }

    public required int supplierId { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(2)]
    public string? status { get; set; }

    public string? attribute1 { get; set; }

    public string? attribute2 { get; set; }

    public string? attribute3 { get; set; }

    public string? attribute4 { get; set; }

    public string? attribute5 { get; set; }

    public required int quantity { get; set; }

    [Column("productid")]
    public string? productproductId { get; set; }

    [ForeignKey("productproductId")]
    public Product? product { get; set; }

}
```

FILE: LineItem.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("lineitem", Schema = "{{schema}}")]
[PrimaryKey(nameof(orderId), nameof(lineNumber))]
public class LineItem
{
    [Column("orderid", TypeName="int")]
    public required int orderId { get; set; }

    [Column("LINENUM", TypeName="int")]
    public required int lineNumber { get; set; }

    [Column(TypeName="int")]
    public required int quantity { get; set; }

    [Required]
    [Column("itemid", TypeName="varchar")]
    [MaxLength(10)]
    public string? itemId { get; set; }

    [Required]
    [Column("unitprice", TypeName="decimal")]
    [Precision(10, 2)]
    public decimal? unitPrice { get; set; }

    public Item? item { get; set; }

    [NotMapped]
    public decimal? total { get; private set; }

}
```

FILE: Order.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("orders", Schema = "{{schema}}")]
public class Order
{
    [Key]
    [Column("orderid", TypeName="int")]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public required int orderId { get; set; }

    public string? username { get; set; }

    [Required]
    [Column("orderdate", TypeName="date")]
    public DateTime? orderDate { get; set; }

    public string? shipAddress1 { get; set; }

    public string? shipAddress2 { get; set; }

    [Required]
    [Column("shipcity", TypeName="varchar")]
    [MaxLength(80)]
    public string? shipCity { get; set; }

    [Required]
    [Column("shipstate", TypeName="varchar")]
    [MaxLength(80)]
    public string? shipState { get; set; }

    [Required]
    [Column("shipzip", TypeName="varchar")]
    [MaxLength(20)]
    public string? shipZip { get; set; }

    [Required]
    [Column("shipcountry", TypeName="varchar")]
    [MaxLength(20)]
    public string? shipCountry { get; set; }

    public string? billAddress1 { get; set; }

    public string? billAddress2 { get; set; }

    [Required]
    [Column("billcity", TypeName="varchar")]
    [MaxLength(80)]
    public string? billCity { get; set; }

    [Required]
    [Column("billstate", TypeName="varchar")]
    [MaxLength(80)]
    public string? billState { get; set; }

    [Required]
    [Column("billzip", TypeName="varchar")]
    [MaxLength(20)]
    public string? billZip { get; set; }

    [Required]
    [Column("billcountry", TypeName="varchar")]
    [MaxLength(20)]
    public string? billCountry { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? courier { get; set; }

    [Required]
    [Column("totalprice", TypeName="decimal")]
    [Precision(10, 2)]
    public decimal? totalPrice { get; set; }

    [Required]
    [Column("billtofirstname", TypeName="varchar")]
    [MaxLength(80)]
    public string? billToFirstName { get; set; }

    [Required]
    [Column("billtolastname", TypeName="varchar")]
    [MaxLength(80)]
    public string? billToLastName { get; set; }

    [Required]
    [Column("shiptofirstname", TypeName="varchar")]
    [MaxLength(80)]
    public string? shipToFirstName { get; set; }

    [Required]
    [Column("shiptolastname", TypeName="varchar")]
    [MaxLength(80)]
    public string? shipToLastName { get; set; }

    [Required]
    [Column("creditcard", TypeName="varchar")]
    [MaxLength(80)]
    public string? creditCard { get; set; }

    public string? expiryDate { get; set; }

    [Required]
    [Column("cardtype", TypeName="varchar")]
    [MaxLength(80)]
    public string? cardType { get; set; }

    [Required]
    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? locale { get; set; }

    public string? status { get; set; }

    public List<LineItem>? lineItems { get; set; }

}
```

FILE: Product.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("product", Schema = "{{schema}}")]
public class Product
{
    [Key]
    [Column("productid", TypeName="varchar")]
    [MaxLength(10)]
    public string productId { get; set; }

    [Required]
    [Column("CATEGORY", TypeName="varchar")]
    [MaxLength(10)]
    public string? categoryId { get; set; }

    [Column(TypeName="varchar")]
    [MaxLength(80)]
    public string? name { get; set; }

    [Column("DESCN", TypeName="varchar")]
    [MaxLength(255)]
    public string? description { get; set; }

}
```

FILE: Sequence.cs | CSharpEntity
```csharp
namespace org.mybatis.jpetstore.domain;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("sequence", Schema = "{{schema}}")]
public class Sequence
{
    [Key]
    [Column(TypeName="varchar")]
    [MaxLength(30)]
    public string name { get; set; }

    [Column("nextid", TypeName="int")]
    public required int nextId { get; set; }

}
```

FILE: GetAccountByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameQuery
{
    public static IQueryable<Account> GetAccountByUsername(DbContext ctx, string username)
    {
        return ctx.Set<Account>()
            .FromSqlRaw(
@"SELECT
      SIGNON.USERNAME AS username,
      SIGNON.PASSWORD AS password,
      ACCOUNT.EMAIL AS email,
      ACCOUNT.FIRSTNAME AS firstname,
      ACCOUNT.LASTNAME AS lastname,
      ACCOUNT.STATUS AS status,
      ACCOUNT.ADDR1 AS ADDR1,
      ACCOUNT.ADDR2 AS ADDR2,
      ACCOUNT.CITY AS city,
      ACCOUNT.STATE AS state,
      ACCOUNT.ZIP AS zip,
      ACCOUNT.COUNTRY AS country,
      ACCOUNT.PHONE AS phone,
      PROFILE.LANGPREF AS languagePreference,
      PROFILE.FAVCATEGORY AS favouriteCategoryId,
      CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS listOption,
      CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bannerOption,
      BANNERDATA.BANNERNAME AS bannerName
    FROM {{schema}}.ACCOUNT
    INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    WHERE ACCOUNT.USERID = {0}",
                username);
    }
}
```

FILE: GetAccountByUsername.sql | SqlQuery
```sql
SELECT
      SIGNON.USERNAME AS username,
      SIGNON.PASSWORD AS password,
      ACCOUNT.EMAIL AS email,
      ACCOUNT.FIRSTNAME AS firstname,
      ACCOUNT.LASTNAME AS lastname,
      ACCOUNT.STATUS AS status,
      ACCOUNT.ADDR1 AS ADDR1,
      ACCOUNT.ADDR2 AS ADDR2,
      ACCOUNT.CITY AS city,
      ACCOUNT.STATE AS state,
      ACCOUNT.ZIP AS zip,
      ACCOUNT.COUNTRY AS country,
      ACCOUNT.PHONE AS phone,
      PROFILE.LANGPREF AS languagePreference,
      PROFILE.FAVCATEGORY AS favouriteCategoryId,
      CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS listOption,
      CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bannerOption,
      BANNERDATA.BANNERNAME AS bannerName
    FROM {{schema}}.ACCOUNT
    INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    WHERE ACCOUNT.USERID = {0}
```

FILE: GetAccountByUsernameAndPasswordQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetAccountByUsernameAndPasswordQuery
{
    public static IQueryable<Account> GetAccountByUsernameAndPassword(DbContext ctx, string username, string password)
    {
        return ctx.Set<Account>()
            .FromSqlRaw(
@"SELECT
      SIGNON.USERNAME AS username,
      SIGNON.PASSWORD AS password,
      ACCOUNT.EMAIL AS email,
      ACCOUNT.FIRSTNAME AS firstname,
      ACCOUNT.LASTNAME AS lastname,
      ACCOUNT.STATUS AS status,
      ACCOUNT.ADDR1 AS ADDR1,
      ACCOUNT.ADDR2 AS ADDR2,
      ACCOUNT.CITY AS city,
      ACCOUNT.STATE AS state,
      ACCOUNT.ZIP AS zip,
      ACCOUNT.COUNTRY AS country,
      ACCOUNT.PHONE AS phone,
      PROFILE.LANGPREF AS languagePreference,
      PROFILE.FAVCATEGORY AS favouriteCategoryId,
      CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS listOption,
      CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bannerOption,
      BANNERDATA.BANNERNAME AS bannerName
    FROM {{schema}}.ACCOUNT
    INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    WHERE ACCOUNT.USERID = {0}
      AND SIGNON.PASSWORD = {1}",
                username,
                password);
    }
}
```

FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
      SIGNON.USERNAME AS username,
      SIGNON.PASSWORD AS password,
      ACCOUNT.EMAIL AS email,
      ACCOUNT.FIRSTNAME AS firstname,
      ACCOUNT.LASTNAME AS lastname,
      ACCOUNT.STATUS AS status,
      ACCOUNT.ADDR1 AS ADDR1,
      ACCOUNT.ADDR2 AS ADDR2,
      ACCOUNT.CITY AS city,
      ACCOUNT.STATE AS state,
      ACCOUNT.ZIP AS zip,
      ACCOUNT.COUNTRY AS country,
      ACCOUNT.PHONE AS phone,
      PROFILE.LANGPREF AS languagePreference,
      PROFILE.FAVCATEGORY AS favouriteCategoryId,
      CASE WHEN PROFILE.MYLISTOPT <> 0 THEN 1 ELSE 0 END AS listOption,
      CASE WHEN PROFILE.BANNEROPT <> 0 THEN 1 ELSE 0 END AS bannerOption,
      BANNERDATA.BANNERNAME AS bannerName
    FROM {{schema}}.ACCOUNT
    INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
    INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
    INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
    WHERE ACCOUNT.USERID = {0}
      AND SIGNON.PASSWORD = {1}
```

FILE: GetCategoryQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryQuery
{
public static IQueryable<Category> GetCategory(DbContext ctx, string categoryId)
{
    return ctx.Set<Category>()
        .Where(CATEGORY => CATEGORY.categoryId == categoryId);
}
}
```

FILE: GetCategoryListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetCategoryListQuery
{
public static IQueryable<Category> GetCategoryList(DbContext ctx)
{
    return ctx.Set<Category>();
}
}
```

FILE: GetItemListByProductQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemListByProductQuery
{
    public static IQueryable<Item> GetItemListByProduct(DbContext ctx, string productId)
    {
        return ctx.Set<Item>()
            .FromSqlRaw(
@"SELECT
      I.ITEMID AS itemid,
      I.LISTPRICE AS listprice,
      I.UNITCOST AS unitcost,
      I.SUPPLIER AS supplierId,
      I.STATUS AS status,
      I.ATTR1 AS attribute1,
      I.ATTR2 AS attribute2,
      I.ATTR3 AS attribute3,
      I.ATTR4 AS attribute4,
      I.ATTR5 AS attribute5,
      0 AS quantity,
      I.PRODUCTID AS productproductId
    FROM {{schema}}.ITEM I
    INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
    WHERE I.PRODUCTID = {0}",
                productId);
    }
}
```

FILE: GetItemListByProduct.sql | SqlQuery
```sql
SELECT
      I.ITEMID AS itemid,
      I.LISTPRICE AS listprice,
      I.UNITCOST AS unitcost,
      I.SUPPLIER AS supplierId,
      I.STATUS AS status,
      I.ATTR1 AS attribute1,
      I.ATTR2 AS attribute2,
      I.ATTR3 AS attribute3,
      I.ATTR4 AS attribute4,
      I.ATTR5 AS attribute5,
      0 AS quantity,
      I.PRODUCTID AS productproductId
    FROM {{schema}}.ITEM I
    INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
    WHERE I.PRODUCTID = {0}
```

FILE: GetItemQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetItemQuery
{
    public static IQueryable<Item> GetItem(DbContext ctx, string itemId)
    {
        return ctx.Set<Item>()
            .FromSqlRaw(
@"SELECT
      I.ITEMID AS itemid,
      I.LISTPRICE AS listprice,
      I.UNITCOST AS unitcost,
      I.SUPPLIER AS supplierId,
      I.STATUS AS status,
      I.ATTR1 AS attribute1,
      I.ATTR2 AS attribute2,
      I.ATTR3 AS attribute3,
      I.ATTR4 AS attribute4,
      I.ATTR5 AS attribute5,
      V.QTY AS quantity,
      I.PRODUCTID AS productproductId
    FROM {{schema}}.ITEM I
    INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
    INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
    WHERE I.ITEMID = {0}",
                itemId);
    }
}
```

FILE: GetItem.sql | SqlQuery
```sql
SELECT
      I.ITEMID AS itemid,
      I.LISTPRICE AS listprice,
      I.UNITCOST AS unitcost,
      I.SUPPLIER AS supplierId,
      I.STATUS AS status,
      I.ATTR1 AS attribute1,
      I.ATTR2 AS attribute2,
      I.ATTR3 AS attribute3,
      I.ATTR4 AS attribute4,
      I.ATTR5 AS attribute5,
      V.QTY AS quantity,
      I.PRODUCTID AS productproductId
    FROM {{schema}}.ITEM I
    INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
    INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
    WHERE I.ITEMID = {0}
```

FILE: GetInventoryQuantityQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetInventoryQuantityQuery
{
    public class InventoryQuantity
    {
        public int value { get; set; }
    }

    public static IQueryable<InventoryQuantity> GetInventoryQuantity(DbContext ctx, string itemId)
    {
        return ctx.Database.SqlQueryRaw<InventoryQuantity>(
@"SELECT QTY AS value
    FROM {{schema}}.INVENTORY
    WHERE ITEMID = {0}",
            itemId);
    }
}
```

FILE: GetInventoryQuantity.sql | SqlQuery
```sql
SELECT QTY AS value
    FROM {{schema}}.INVENTORY
    WHERE ITEMID = {0}
```

FILE: GetLineItemsByOrderIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetLineItemsByOrderIdQuery
{
public static IQueryable<LineItem> GetLineItemsByOrderId(DbContext ctx, int orderId)
{
    return ctx.Set<LineItem>()
        .Where(LINEITEM => LINEITEM.orderId == orderId);
}
}
```

FILE: GetOrderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrderQuery
{
    public static IQueryable<Order> GetOrder(DbContext ctx, int orderId)
    {
        return ctx.Set<Order>()
            .FromSqlRaw(
@"select
      BILLADDR1 AS billAddress1,
      BILLADDR2 AS billAddress2,
      BILLCITY AS billcity,
      BILLCOUNTRY AS billcountry,
      BILLSTATE AS billstate,
      BILLTOFIRSTNAME AS billtofirstname,
      BILLTOLASTNAME AS billtolastname,
      BILLZIP AS billzip,
      SHIPADDR1 AS shipAddress1,
      SHIPADDR2 AS shipAddress2,
      SHIPCITY AS shipcity,
      SHIPCOUNTRY AS shipcountry,
      SHIPSTATE AS shipstate,
      SHIPTOFIRSTNAME AS shiptofirstname,
      SHIPTOLASTNAME AS shiptolastname,
      SHIPZIP AS shipzip,
      CARDTYPE AS cardtype,
      COURIER AS courier,
      CREDITCARD AS creditcard,
      EXPRDATE AS expiryDate,
      LOCALE AS locale,
      ORDERDATE AS orderdate,
      ORDERS.ORDERID AS orderid,
      TOTALPRICE AS totalprice,
      USERID AS username,
      STATUS AS status
    FROM {{schema}}.ORDERS
    INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    WHERE ORDERS.ORDERID = {0}",
                orderId);
    }
}
```

FILE: GetOrder.sql | SqlQuery
```sql
select
      BILLADDR1 AS billAddress1,
      BILLADDR2 AS billAddress2,
      BILLCITY AS billcity,
      BILLCOUNTRY AS billcountry,
      BILLSTATE AS billstate,
      BILLTOFIRSTNAME AS billtofirstname,
      BILLTOLASTNAME AS billtolastname,
      BILLZIP AS billzip,
      SHIPADDR1 AS shipAddress1,
      SHIPADDR2 AS shipAddress2,
      SHIPCITY AS shipcity,
      SHIPCOUNTRY AS shipcountry,
      SHIPSTATE AS shipstate,
      SHIPTOFIRSTNAME AS shiptofirstname,
      SHIPTOLASTNAME AS shiptolastname,
      SHIPZIP AS shipzip,
      CARDTYPE AS cardtype,
      COURIER AS courier,
      CREDITCARD AS creditcard,
      EXPRDATE AS expiryDate,
      LOCALE AS locale,
      ORDERDATE AS orderdate,
      ORDERS.ORDERID AS orderid,
      TOTALPRICE AS totalprice,
      USERID AS username,
      STATUS AS status
    FROM {{schema}}.ORDERS
    INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    WHERE ORDERS.ORDERID = {0}
```

FILE: GetOrdersByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetOrdersByUsernameQuery
{
    public static IQueryable<Order> GetOrdersByUsername(DbContext ctx, string username)
    {
        return ctx.Set<Order>()
            .FromSqlRaw(
@"SELECT
      BILLADDR1 AS billAddress1,
      BILLADDR2 AS billAddress2,
      BILLCITY AS billcity,
      BILLCOUNTRY AS billcountry,
      BILLSTATE AS billstate,
      BILLTOFIRSTNAME AS billtofirstname,
      BILLTOLASTNAME AS billtolastname,
      BILLZIP AS billzip,
      SHIPADDR1 AS shipAddress1,
      SHIPADDR2 AS shipAddress2,
      SHIPCITY AS shipcity,
      SHIPCOUNTRY AS shipcountry,
      SHIPSTATE AS shipstate,
      SHIPTOFIRSTNAME AS shiptofirstname,
      SHIPTOLASTNAME AS shiptolastname,
      SHIPZIP AS shipzip,
      CARDTYPE AS cardtype,
      COURIER AS courier,
      CREDITCARD AS creditcard,
      EXPRDATE AS expiryDate,
      LOCALE AS locale,
      ORDERDATE AS orderdate,
      ORDERS.ORDERID AS orderid,
      TOTALPRICE AS totalprice,
      USERID AS username,
      STATUS AS status
    FROM {{schema}}.ORDERS
    INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    WHERE ORDERS.USERID = {0}
    ORDER BY ORDERDATE",
                username);
    }
}
```

FILE: GetOrdersByUsername.sql | SqlQuery
```sql
SELECT
      BILLADDR1 AS billAddress1,
      BILLADDR2 AS billAddress2,
      BILLCITY AS billcity,
      BILLCOUNTRY AS billcountry,
      BILLSTATE AS billstate,
      BILLTOFIRSTNAME AS billtofirstname,
      BILLTOLASTNAME AS billtolastname,
      BILLZIP AS billzip,
      SHIPADDR1 AS shipAddress1,
      SHIPADDR2 AS shipAddress2,
      SHIPCITY AS shipcity,
      SHIPCOUNTRY AS shipcountry,
      SHIPSTATE AS shipstate,
      SHIPTOFIRSTNAME AS shiptofirstname,
      SHIPTOLASTNAME AS shiptolastname,
      SHIPZIP AS shipzip,
      CARDTYPE AS cardtype,
      COURIER AS courier,
      CREDITCARD AS creditcard,
      EXPRDATE AS expiryDate,
      LOCALE AS locale,
      ORDERDATE AS orderdate,
      ORDERS.ORDERID AS orderid,
      TOTALPRICE AS totalprice,
      USERID AS username,
      STATUS AS status
    FROM {{schema}}.ORDERS
    INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
    WHERE ORDERS.USERID = {0}
    ORDER BY ORDERDATE
```

FILE: GetProductQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductQuery
{
public static IQueryable<Product> GetProduct(DbContext ctx, string productId)
{
    return ctx.Set<Product>()
        .Where(PRODUCT => PRODUCT.productId == productId);
}
}
```

FILE: GetProductListByCategoryQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetProductListByCategoryQuery
{
public static IQueryable<Product> GetProductListByCategory(DbContext ctx, string categoryId)
{
    return ctx.Set<Product>()
        .Where(PRODUCT => PRODUCT.categoryId == categoryId);
}
}
```

FILE: SearchProductListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class SearchProductListQuery
{
public static IQueryable<Product> SearchProductList(DbContext ctx, string keywords)
{
    return ctx.Set<Product>()
        .Where(PRODUCT => EF.Functions.Like(PRODUCT.name.ToLower(), keywords));
}
}
```

FILE: GetSequenceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace org.mybatis.jpetstore.domain;

public static class GetSequenceQuery
{
public static IQueryable<Sequence> GetSequence(DbContext ctx, string name)
{
    return ctx.Set<Sequence>()
        .Where(SEQUENCE => SEQUENCE.name == name);
}
}
```

REPORT:
```json
{
  "model": "Claude Opus 4.5 (claude-opus-4-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "GetAccountByUsername, GetAccountByUsernameAndPassword, GetItemListByProduct, GetItem, GetInventoryQuantity, GetOrder, GetOrdersByUsername were not generated by the program; they are written here from the statements of AccountMapper.xml, ItemMapper.xml and OrderMapper.xml, as raw SQL through FromSqlRaw / SqlQueryRaw, because each of them joins tables (signon, profile, bannerdata, inventory, orderstatus) that no class of the input maps, and no LINQ query over the mapped entities can express that join without inventing entity classes for tables the input has no class for. Each carries its statement as one SqlQuery file.",
    "The raw statements alias every result column to the column name the mapped entity expects, because FromSql materializes an entity only from a result that names all of its mapped columns: Account.username, Account.password, Account.favouriteCategoryId, Account.languagePreference, Account.listOption, Account.bannerOption, Account.bannerName have no column of '{{schema}}.account', Item.supplierId, Item.attribute1..attribute5, Item.quantity have none of '{{schema}}.item', and Order.username, Order.shipAddress1, Order.shipAddress2, Order.billAddress1, Order.billAddress2, Order.expiryDate, Order.status have none of '{{schema}}.orders'. The mappings were left as they were; the values come from the joined tables under those names.",
    "GetAccountByUsername, GetAccountByUsernameAndPassword: the input selects no password, but Account.password is a mapped property the raw materialization requires, so SIGNON.PASSWORD is selected as password; the field is not among the fields the caller reads, so the rows are unaffected.",
    "GetAccountByUsername, GetAccountByUsernameAndPassword: the input maps PROFILE.MYLISTOPT and PROFILE.BANNEROPT (int) to the boolean properties listOption and bannerOption; the statements yield them as CASE WHEN ... <> 0 THEN 1 ELSE 0 END, a bit, so that the boolean properties materialize.",
    "GetItemListByProduct: the input statement selects no quantity, and the caller reads no quantity for this query; the statement supplies 0 AS quantity, which is the value the source leaves in Item.quantity. The input does not hold anything else for it.",
    "GetItemListByProduct, GetItem: the input selects the nested product values product.productId, product.name, product.description and product.categoryId; the caller reads none of them for either query and the Item entity holds only the foreign key productproductid, so the statements select the item's own columns plus the foreign key. Nothing of the input is lost that the caller reads.",
    "GetInventoryQuantity: the result is materialized into the public class InventoryQuantity nested in the query file, with the single member value the caller reads; the class stands in a query file and is not an entity type, so no entity class of the input is added.",
    "GetOrder, GetOrdersByUsername: the join to orderstatus is kept exactly as the input states it, so an order with more than one orderstatus row yields one row per such row, as in the source; GetOrdersByUsername keeps ORDER BY ORDERDATE, which is the ordering the caller compares.",
    "GetCategory, GetCategoryList, GetLineItemsByOrderId, GetProduct, GetProductListByCategory, SearchProductList, GetSequence were translated by the program as projections although the caller reads whole entities of the entity class; they are corrected to return the entities themselves. The field names the caller reads are exactly the property names of Category, LineItem, Product and Sequence, so the same values are returned, and the statements of the input select exactly the columns those entities map.",
    "LineItem.total is marked [NotMapped]: the input has no column of that name in '{{schema}}.lineitem' (the property is computed from item and quantity), and the corrected GetLineItemsByOrderId selects the whole entity, which would otherwise select a column the table does not have.",
    "SearchProductList: the input passes #{keywords} straight to LIKE, so the caller is assumed to pass the whole pattern; the translation keeps lower(name) LIKE the parameter, as the program wrote it.",
    "Account is [Keyless], so the raw queries over it are not tracked; every other raw query is tracked with the keys the mappings state.",
    "No tool, no repository and no file was used; the translation was written from this message alone."
  ]
}
```