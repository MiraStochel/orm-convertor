FILE: ShopCustomer.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

/**
 * Translation of the NHibernate class ShopCustomer (Shop.cs / Shop.hbm.xml).
 *
 * Table {{schema}}.ShopCustomers:
 *   CustomerId (int, assigned identifier), Name (varchar(100), not null),
 *   one-to-one to ShopProfile whose key is also its foreign key.
 */
@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {

    @Id
    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    /**
     * Inverse side of ShopProfile.customer: the foreign key lives in
     * {{schema}}.ShopProfiles.CustomerId, which is also the primary key of that table.
     */
    @OneToOne(mappedBy = "customer")
    private ShopProfile profile;

    public ShopCustomer() {
    }

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public ShopProfile getProfile() {
        return profile;
    }

    public void setProfile(ShopProfile profile) {
        this.profile = profile;
    }
}
```

FILE: ShopProfile.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

/**
 * Translation of the NHibernate class ShopProfile (Shop.cs / Shop.hbm.xml).
 *
 * Table {{schema}}.ShopProfiles:
 *   CustomerId (int, assigned identifier, at the same time the foreign key to
 *   {{schema}}.ShopCustomers.CustomerId - the NHibernate "foreign"/"constrained" one-to-one),
 *   Nickname (varchar(50), nullable).
 */
@Entity
@Table(name = "ShopProfiles", schema = "{{schema}}")
public class ShopProfile {

    @Id
    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "Nickname", length = 50)
    private String nickname;

    /**
     * Owning side of the one-to-one: CustomerId of this table is both primary key and
     * foreign key, so the association is mapped read-only onto the identifier column.
     */
    @OneToOne
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", insertable = false, updatable = false)
    private ShopCustomer customer;

    public ShopProfile() {
    }

    public int getCustomerId() {
        return customerId;
    }

    public void setCustomerId(int customerId) {
        this.customerId = customerId;
    }

    public String getNickname() {
        return nickname;
    }

    public void setNickname(String nickname) {
        this.nickname = nickname;
    }

    public ShopCustomer getCustomer() {
        return customer;
    }

    public void setCustomer(ShopCustomer customer) {
        this.customer = customer;
    }
}
```

FILE: ShopProduct.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Basic;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * Translation of the NHibernate class ShopProduct (Shop.cs / Shop.hbm.xml).
 *
 * Table {{schema}}.ShopProducts:
 *   ProductId (int, assigned identifier), Name (varchar(100), not null),
 *   Version (BinaryBlob, generated always by the database - mapped read-only).
 */
@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId")
    private int productId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    /**
     * Database generated version stamp; read as a binary value exactly as NHibernate's
     * BinaryBlob version reads it (no @Version, the column is never written by the application).
     */
    @Basic
    @Column(name = "Version")
    private byte[] version;

    public ShopProduct() {
    }

    public int getProductId() {
        return productId;
    }

    public void setProductId(int productId) {
        this.productId = productId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public byte[] getVersion() {
        return version;
    }

    public void setVersion(byte[] version) {
        this.version = version;
    }
}
```

FILE: ShopUser.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * Translation of the NHibernate class ShopUser (Shop.cs / Shop.hbm.xml).
 *
 * Table {{schema}}.[User] (the name "User" is a T-SQL reserved word and is therefore
 * quoted in the mapping), columns UserId (int, assigned identifier),
 * [Key] (varchar(20), not null) and Login (varchar(50), not null).
 */
@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class ShopUser {

    @Id
    @Column(name = "UserId")
    private int userId;

    @Column(name = "\"Key\"", nullable = false, length = 20)
    private String key;

    @Column(name = "Login", nullable = false, length = 50)
    private String login;

    public ShopUser() {
    }

    public int getUserId() {
        return userId;
    }

    public void setUserId(int userId) {
        this.userId = userId;
    }

    public String getKey() {
        return key;
    }

    public void setKey(String key) {
        this.key = key;
    }

    public String getLogin() {
        return login;
    }

    public void setLogin(String login) {
        this.login = login;
    }
}
```

FILE: ShopItem.java | JavaEntity

```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

/**
 * Translation of the NHibernate class ShopItem (Shop.cs / Shop.hbm.xml).
 *
 * Table {{schema}}.ShopItems:
 *   ItemId (int, assigned identifier), Code (AnsiString char(6), not null).
 *   The fixed length char(6) column is returned padded by the database, exactly as
 *   NHibernate's AnsiString returns it; nothing is trimmed here.
 */
@Entity
@Table(name = "ShopItems", schema = "{{schema}}")
public class ShopItem {

    @Id
    @Column(name = "ItemId")
    private int itemId;

    @Column(name = "Code", nullable = false, length = 6)
    private String code;

    public ShopItem() {
    }

    public int getItemId() {
        return itemId;
    }

    public void setItemId(int itemId) {
        this.itemId = itemId;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }
}
```

FILE: FindProductVersions.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * Translation of FindProductVersions.hql.
 * Every row is an Object[] of {productId (Integer), version (byte[])}.
 */
public class FindProductVersions {

    public static Query findProductVersions(EntityManager em) {
        return em.createQuery("select p.productId, p.version from ShopProduct p");
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery

```
select p.productId, p.version from ShopProduct p
```

FILE: FindItemCodes.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * Translation of FindItemCodes.hql.
 * Every row is an Object[] of {itemId (Integer), code (String, char(6) padded)}.
 */
public class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        return em.createQuery("select i.itemId, i.code from ShopItem i");
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery

```
select i.itemId, i.code from ShopItem i
```

FILE: FindNicknames.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * Translation of FindNicknames.hql: the inner join over the one-to-one ShopCustomer.profile
 * joins {{schema}}.ShopProfiles on its CustomerId, exactly as the NHibernate join does.
 * Every row is an Object[] of {name (String), nickname (String)}.
 */
public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery("select c.name, p.nickname from ShopCustomer c join c.profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery

```
select c.name, p.nickname from ShopCustomer c join c.profile p
```

FILE: FindUserByKey.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * Translation of FindUserByKey.hql.
 *
 * Written as native T-SQL because the table {{schema}}.[User] and the column [Key] are
 * T-SQL reserved words: the identifiers are delimited here explicitly, so the statement
 * does not depend on how a JPQL generated statement would quote them.
 *
 * Every row is an Object[] of {userId (Integer), login (String)}.
 */
public class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        return em.createNativeQuery("select u.UserId, u.Login from {{schema}}.[User] u where u.[Key] = :key")
                 .setParameter("key", key);
    }
}
```

FILE: FindUserByKey.sql | SqlQuery

```sql
select u.UserId, u.Login from {{schema}}.[User] u where u.[Key] = :key
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version was not stated in my context, so I cannot report it reliably",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package Shop comes from the input namespace; every class keeps its input name, and the C# PascalCase properties become Java camelCase fields with JavaBean getters/setters (CustomerId -> customerId). The JPQL therefore spells the Java attribute names (p.productId, i.code, c.profile ...), while the mapped column names stay exactly as the input has them.",
    "Schema {{schema}} is written in every @Table and in the native SQL, even where the input only spells it in the mapping file.",
    "The one-to-one pair is mapped with ShopProfile.customer as the owning side (@JoinColumn name=CustomerId, referencedColumnName=CustomerId, insertable=false, updatable=false, so that the column stays mapped once as the identifier) and ShopCustomer.profile as the inverse side (mappedBy=\"customer\"). This reproduces the NHibernate foreign/constrained key, whose foreign key is the primary key of ShopProfiles.",
    "ShopProduct.Version is mapped as a plain read-only @Basic byte[] instead of @Version: the column is database generated and the application never writes it, and EclipseLink's handling of a binary @Version differs from NHibernate's BinaryBlob. The value read is the raw column content, as in the input.",
    "User (table) and Key (column) are T-SQL reserved words, so the entity maps them with the JPA double-quote escaping (\\\"User\\\", \\\"Key\\\"), and FindUserByKey is written as native T-SQL with bracket delimited identifiers so that its SQL does not depend on how EclipseLink would quote identifiers generated from JPQL.",
    "Assumed that a jakarta.persistence native query with a multi-column select list returns one Object[] per row (the shape the caller expects); no result class is set.",
    "Assumed that named parameters (:key) are accepted in a native query and bound with setParameter(String, Object).",
    "No ORDER BY was added: the input HQL has none, so the row order is whatever the database returns for a plain table scan/join.",
    "@Column length and nullable are kept for fidelity only; no DDL is generated or validated, so the actual column types (char(6) padding for ShopItem.Code, varbinary for ShopProduct.Version) come from the existing database and are returned unchanged - no trimming, no conversion.",
    "All four queries are projections, so every query method returns jakarta.persistence.Query (not TypedQuery) and no query is executed by the method.",
    "Query method names are the file names with a lower-case first letter (findProductVersions, findUserByKey, findItemCodes, findNicknames); the query parameter keeps the HQL name key.",
    "Entity names are the simple class names (ShopCustomer, ...), the JPA default, which is what the JPQL refers to.",
    "The input C# null-annotations (null!) were not translated: the mapped fields are plain int/String/byte[] with no @NotNull validation, since the caller only runs queries."
  ]
}
```