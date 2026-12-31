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
            """
            SELECT
                SIGNON.USERNAME AS username,
                CAST(NULL AS varchar(25)) AS password,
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
                PROFILE.FAVCATEGORY AS favouriteCategoryId,
                PROFILE.LANGPREF AS languagePreference,
                ISNULL(CONVERT(bit, PROFILE.MYLISTOPT), 0) AS listOption,
                ISNULL(CONVERT(bit, PROFILE.BANNEROPT), 0) AS bannerOption,
                BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = {0}
            """,
            username);
}
}
```

FILE: GetAccountByUsername.sql | SqlQuery
```sql
SELECT
    SIGNON.USERNAME AS username,
    CAST(NULL AS varchar(25)) AS password,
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
    PROFILE.FAVCATEGORY AS favouriteCategoryId,
    PROFILE.LANGPREF AS languagePreference,
    ISNULL(CONVERT(bit, PROFILE.MYLISTOPT), 0) AS listOption,
    ISNULL(CONVERT(bit, PROFILE.BANNEROPT), 0) AS bannerOption,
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
            """
            SELECT
                SIGNON.USERNAME AS username,
                CAST(NULL AS varchar(25)) AS password,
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
                PROFILE.FAVCATEGORY AS favouriteCategoryId,
                PROFILE.LANGPREF AS languagePreference,
                ISNULL(CONVERT(bit, PROFILE.MYLISTOPT), 0) AS listOption,
                ISNULL(CONVERT(bit, PROFILE.BANNEROPT), 0) AS bannerOption,
                BANNERDATA.BANNERNAME AS bannerName
            FROM {{schema}}.ACCOUNT
            INNER JOIN {{schema}}.SIGNON ON SIGNON.USERNAME = ACCOUNT.USERID
            INNER JOIN {{schema}}.PROFILE ON PROFILE.USERID = ACCOUNT.USERID
            INNER JOIN {{schema}}.BANNERDATA ON PROFILE.FAVCATEGORY = BANNERDATA.FAVCATEGORY
            WHERE ACCOUNT.USERID = {0}
              AND SIGNON.PASSWORD = {1}
            """,
            username,
            password);
}
}
```

FILE: GetAccountByUsernameAndPassword.sql | SqlQuery
```sql
SELECT
    SIGNON.USERNAME AS username,
    CAST(NULL AS varchar(25)) AS password,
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
    PROFILE.FAVCATEGORY AS favouriteCategoryId,
    PROFILE.LANGPREF AS languagePreference,
    ISNULL(CONVERT(bit, PROFILE.MYLISTOPT), 0) AS listOption,
    ISNULL(CONVERT(bit, PROFILE.BANNEROPT), 0) AS bannerOption,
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
public static IQueryable GetCategory(DbContext ctx, string categoryId)
{
    return ctx.Set<Category>()
        .Where(CATEGORY => CATEGORY.categoryId == categoryId)
        .Select(CATEGORY => new { categoryId = CATEGORY.categoryId, name = CATEGORY.name, description = CATEGORY.description });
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
public static IQueryable GetCategoryList(DbContext ctx)
{
    return ctx.Set<Category>()
        .Select(CATEGORY => new { categoryId = CATEGORY.categoryId, name = CATEGORY.name, description = CATEGORY.description });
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
            """
            SELECT
                I.ITEMID AS itemid,
                I.LISTPRICE AS listprice,
                I.UNITCOST AS unitcost,
                ISNULL(I.SUPPLIER, 0) AS supplierId,
                I.STATUS AS status,
                I.ATTR1 AS attribute1,
                I.ATTR2 AS attribute2,
                I.ATTR3 AS attribute3,
                I.ATTR4 AS attribute4,
                I.ATTR5 AS attribute5,
                CAST(0 AS int) AS quantity,
                I.PRODUCTID AS productid
            FROM {{schema}}.ITEM I
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.PRODUCTID = {0}
            """,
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
    ISNULL(I.SUPPLIER, 0) AS supplierId,
    I.STATUS AS status,
    I.ATTR1 AS attribute1,
    I.ATTR2 AS attribute2,
    I.ATTR3 AS attribute3,
    I.ATTR4 AS attribute4,
    I.ATTR5 AS attribute5,
    CAST(0 AS int) AS quantity,
    I.PRODUCTID AS productid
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
            """
            SELECT
                I.ITEMID AS itemid,
                I.LISTPRICE AS listprice,
                I.UNITCOST AS unitcost,
                ISNULL(I.SUPPLIER, 0) AS supplierId,
                I.STATUS AS status,
                I.ATTR1 AS attribute1,
                I.ATTR2 AS attribute2,
                I.ATTR3 AS attribute3,
                I.ATTR4 AS attribute4,
                I.ATTR5 AS attribute5,
                V.QTY AS quantity,
                I.PRODUCTID AS productid
            FROM {{schema}}.ITEM I
            INNER JOIN {{schema}}.INVENTORY V ON I.ITEMID = V.ITEMID
            INNER JOIN {{schema}}.PRODUCT P ON P.PRODUCTID = I.PRODUCTID
            WHERE I.ITEMID = {0}
            """,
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
    ISNULL(I.SUPPLIER, 0) AS supplierId,
    I.STATUS AS status,
    I.ATTR1 AS attribute1,
    I.ATTR2 AS attribute2,
    I.ATTR3 AS attribute3,
    I.ATTR4 AS attribute4,
    I.ATTR5 AS attribute5,
    V.QTY AS quantity,
    I.PRODUCTID AS productid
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
public static IQueryable GetInventoryQuantity(DbContext ctx, string itemId)
{
    return ctx.Database.SqlQueryRaw<int>(
            """
            SELECT QTY AS value
            FROM {{schema}}.INVENTORY
            WHERE ITEMID = {0}
            """,
            itemId)
        .Select(v => new { value = v });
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
public static IQueryable GetLineItemsByOrderId(DbContext ctx, int orderId)
{
    return ctx.Set<LineItem>()
        .Where(LINEITEM => LINEITEM.orderId == orderId)
        .Select(LINEITEM => new { orderId = LINEITEM.orderId, lineNumber = LINEITEM.lineNumber, itemId = LINEITEM.itemId, quantity = LINEITEM.quantity, unitPrice = LINEITEM.unitPrice });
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
            """
            SELECT
                ORDERS.BILLADDR1 AS billAddress1,
                ORDERS.BILLADDR2 AS billAddress2,
                ORDERS.BILLCITY AS billcity,
                ORDERS.BILLCOUNTRY AS billcountry,
                ORDERS.BILLSTATE AS billstate,
                ORDERS.BILLTOFIRSTNAME AS billtofirstname,
                ORDERS.BILLTOLASTNAME AS billtolastname,
                ORDERS.BILLZIP AS billzip,
                ORDERS.SHIPADDR1 AS shipAddress1,
                ORDERS.SHIPADDR2 AS shipAddress2,
                ORDERS.SHIPCITY AS shipcity,
                ORDERS.SHIPCOUNTRY AS shipcountry,
                ORDERS.SHIPSTATE AS shipstate,
                ORDERS.SHIPTOFIRSTNAME AS shiptofirstname,
                ORDERS.SHIPTOLASTNAME AS shiptolastname,
                ORDERS.SHIPZIP AS shipzip,
                ORDERS.CARDTYPE AS cardtype,
                ORDERS.COURIER AS courier,
                ORDERS.CREDITCARD AS creditcard,
                ORDERS.EXPRDATE AS expiryDate,
                ORDERS.LOCALE AS locale,
                ORDERS.ORDERDATE AS orderdate,
                ORDERS.ORDERID AS orderid,
                ORDERS.TOTALPRICE AS totalprice,
                ORDERS.USERID AS username,
                ORDERSTATUS.STATUS AS status
            FROM {{schema}}.ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.ORDERID = {0}
            """,
            orderId)
        .AsNoTracking();
}
}
```

FILE: GetOrder.sql | SqlQuery
```sql
SELECT
    ORDERS.BILLADDR1 AS billAddress1,
    ORDERS.BILLADDR2 AS billAddress2,
    ORDERS.BILLCITY AS billcity,
    ORDERS.BILLCOUNTRY AS billcountry,
    ORDERS.BILLSTATE AS billstate,
    ORDERS.BILLTOFIRSTNAME AS billtofirstname,
    ORDERS.BILLTOLASTNAME AS billtolastname,
    ORDERS.BILLZIP AS billzip,
    ORDERS.SHIPADDR1 AS shipAddress1,
    ORDERS.SHIPADDR2 AS shipAddress2,
    ORDERS.SHIPCITY AS shipcity,
    ORDERS.SHIPCOUNTRY AS shipcountry,
    ORDERS.SHIPSTATE AS shipstate,
    ORDERS.SHIPTOFIRSTNAME AS shiptofirstname,
    ORDERS.SHIPTOLASTNAME AS shiptolastname,
    ORDERS.SHIPZIP AS shipzip,
    ORDERS.CARDTYPE AS cardtype,
    ORDERS.COURIER AS courier,
    ORDERS.CREDITCARD AS creditcard,
    ORDERS.EXPRDATE AS expiryDate,
    ORDERS.LOCALE AS locale,
    ORDERS.ORDERDATE AS orderdate,
    ORDERS.ORDERID AS orderid,
    ORDERS.TOTALPRICE AS totalprice,
    ORDERS.USERID AS username,
    ORDERSTATUS.STATUS AS status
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
            """
            SELECT
                ORDERS.BILLADDR1 AS billAddress1,
                ORDERS.BILLADDR2 AS billAddress2,
                ORDERS.BILLCITY AS billcity,
                ORDERS.BILLCOUNTRY AS billcountry,
                ORDERS.BILLSTATE AS billstate,
                ORDERS.BILLTOFIRSTNAME AS billtofirstname,
                ORDERS.BILLTOLASTNAME AS billtolastname,
                ORDERS.BILLZIP AS billzip,
                ORDERS.SHIPADDR1 AS shipAddress1,
                ORDERS.SHIPADDR2 AS shipAddress2,
                ORDERS.SHIPCITY AS shipcity,
                ORDERS.SHIPCOUNTRY AS shipcountry,
                ORDERS.SHIPSTATE AS shipstate,
                ORDERS.SHIPTOFIRSTNAME AS shiptofirstname,
                ORDERS.SHIPTOLASTNAME AS shiptolastname,
                ORDERS.SHIPZIP AS shipzip,
                ORDERS.CARDTYPE AS cardtype,
                ORDERS.COURIER AS courier,
                ORDERS.CREDITCARD AS creditcard,
                ORDERS.EXPRDATE AS expiryDate,
                ORDERS.LOCALE AS locale,
                ORDERS.ORDERDATE AS orderdate,
                ORDERS.ORDERID AS orderid,
                ORDERS.TOTALPRICE AS totalprice,
                ORDERS.USERID AS username,
                ORDERSTATUS.STATUS AS status
            FROM {{schema}}.ORDERS
            INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
            WHERE ORDERS.USERID = {0}
            ORDER BY ORDERS.ORDERDATE
            """,
            username)
        .AsNoTracking();
}
}
```

FILE: GetOrdersByUsername.sql | SqlQuery
```sql
SELECT
    ORDERS.BILLADDR1 AS billAddress1,
    ORDERS.BILLADDR2 AS billAddress2,
    ORDERS.BILLCITY AS billcity,
    ORDERS.BILLCOUNTRY AS billcountry,
    ORDERS.BILLSTATE AS billstate,
    ORDERS.BILLTOFIRSTNAME AS billtofirstname,
    ORDERS.BILLTOLASTNAME AS billtolastname,
    ORDERS.BILLZIP AS billzip,
    ORDERS.SHIPADDR1 AS shipAddress1,
    ORDERS.SHIPADDR2 AS shipAddress2,
    ORDERS.SHIPCITY AS shipcity,
    ORDERS.SHIPCOUNTRY AS shipcountry,
    ORDERS.SHIPSTATE AS shipstate,
    ORDERS.SHIPTOFIRSTNAME AS shiptofirstname,
    ORDERS.SHIPTOLASTNAME AS shiptolastname,
    ORDERS.SHIPZIP AS shipzip,
    ORDERS.CARDTYPE AS cardtype,
    ORDERS.COURIER AS courier,
    ORDERS.CREDITCARD AS creditcard,
    ORDERS.EXPRDATE AS expiryDate,
    ORDERS.LOCALE AS locale,
    ORDERS.ORDERDATE AS orderdate,
    ORDERS.ORDERID AS orderid,
    ORDERS.TOTALPRICE AS totalprice,
    ORDERS.USERID AS username,
    ORDERSTATUS.STATUS AS status
FROM {{schema}}.ORDERS
INNER JOIN {{schema}}.ORDERSTATUS ON ORDERS.ORDERID = ORDERSTATUS.ORDERID
WHERE ORDERS.USERID = {0}
ORDER BY ORDERS.ORDERDATE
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
public static IQueryable GetProduct(DbContext ctx, string productId)
{
    return ctx.Set<Product>()
        .Where(PRODUCT => PRODUCT.productId == productId)
        .Select(PRODUCT => new { productId = PRODUCT.productId, name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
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
public static IQueryable GetProductListByCategory(DbContext ctx, string categoryId)
{
    return ctx.Set<Product>()
        .Where(PRODUCT => PRODUCT.categoryId == categoryId)
        .Select(PRODUCT => new { productId = PRODUCT.productId, name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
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
public static IQueryable SearchProductList(DbContext ctx, string keywords)
{
    return ctx.Set<Product>()
        .Where(PRODUCT => EF.Functions.Like(PRODUCT.name.ToLower(), keywords))
        .Select(PRODUCT => new { productId = PRODUCT.productId, name = PRODUCT.name, description = PRODUCT.description, categoryId = PRODUCT.categoryId });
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
public static IQueryable GetSequence(DbContext ctx, string name)
{
    return ctx.Set<Sequence>()
        .Where(SEQUENCE => SEQUENCE.name == name)
        .Select(SEQUENCE => new { name = SEQUENCE.name, nextId = SEQUENCE.nextId });
}
}
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (model version not exposed by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The missing queries were implemented with SQL through FromSqlRaw or SqlQueryRaw, with a matching SqlQuery file, because several mapped entity properties do not correspond to physical column names in the single table named by the entity and the source queries read across joined tables.",
    "Raw entity queries return columns aliased to the names Entity Framework Core expects from the existing entity mappings; this leaves the entity files unchanged.",
    "MyBatis maps SQL NULL into a Java primitive int or boolean as zero or false, so the raw SQL uses ISNULL(..., 0) for supplierId and CONVERT(bit, ...) plus ISNULL for listOption and bannerOption.",
    "For GetItemListByProduct, quantity is supplied as 0 because the source statement does not select an inventory quantity and the Java field keeps its primitive default.",
    "GetOrder and GetOrdersByUsername use AsNoTracking so that each row produced by the join with orderstatus is preserved independently and no key-based identity resolution can merge rows.",
    "The account queries select a typed NULL for the password column because the source statements do not select a password, while Entity Framework Core still requires a result column for every mapped scalar property."
  ]
}
```