FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

/**
 * Translation of the NHibernate mapping
 * &lt;class name="ShopCustomer" table="ShopCustomers" schema="{{schema}}"&gt;.
 */
@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {

    /**
     * Assigned identifier: {{schema}}.ShopCustomers.CustomerId.
     */
    @Id
    @Column(name = "CustomerId")
    private int CustomerId;

    /**
     * {{schema}}.ShopCustomers.Name, NVARCHAR(100) NOT NULL.
     */
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    /**
     * One to one to {{schema}}.ShopProfiles, whose primary key
     * (CustomerId) is also the foreign key to this entity.
     */
    @OneToOne
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", insertable = false, updatable = false)
    private ShopProfile Profile;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public ShopProfile getProfile() {
        return Profile;
    }

    public void setProfile(ShopProfile profile) {
        this.Profile = profile;
    }
}
```

FILE: ShopProfile.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.Table;

/**
 * Translation of the NHibernate mapping
 * &lt;class name="ShopProfile" table="ShopProfiles" schema="{{schema}}"&gt;:
 * the identifier is assigned from the Customer property (foreign generator)
 * and the association is constrained.
 */
@Entity
@Table(name = "ShopProfiles", schema = "{{schema}}")
public class ShopProfile {

    /**
     * Assigned identifier, foreign key to {{schema}}.ShopCustomers.CustomerId:
     * {{schema}}.ShopProfiles.CustomerId.
     */
    @Id
    @Column(name = "CustomerId")
    private int CustomerId;

    /**
     * {{schema}}.ShopProfiles.Nickname, NVARCHAR(50) NULL.
     */
    @Column(name = "Nickname", length = 50)
    private String Nickname;

    /**
     * Constrained one to one: the primary key of this entity is the
     * foreign key to {{schema}}.ShopCustomers.CustomerId.
     */
    @OneToOne
    @PrimaryKeyJoinColumn(name = "CustomerId", referencedColumnName = "CustomerId")
    private ShopCustomer Customer;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        this.CustomerId = customerId;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String nickname) {
        this.Nickname = nickname;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer customer) {
        this.Customer = customer;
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
 * Translation of the NHibernate mapping
 * &lt;class name="ShopProduct" table="ShopProducts" schema="{{schema}}"&gt;.
 */
@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    /**
     * Assigned identifier: {{schema}}.ShopProducts.ProductId.
     */
    @Id
    @Column(name = "ProductId")
    private int ProductId;

    /**
     * {{schema}}.ShopProducts.Name, NVARCHAR(100) NOT NULL.
     */
    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    /**
     * {{schema}}.ShopProducts.Version, ROWVERSION, generated always,
     * read only (mapped as a plain binary property; see the report).
     */
    @Basic
    @Column(name = "Version", insertable = false, updatable = false)
    private byte[] Version;

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int productId) {
        this.ProductId = productId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        this.Name = name;
    }

    public byte[] getVersion() {
        return Version;
    }

    public void setVersion(byte[] version) {
        this.Version = version;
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
 * Translation of the NHibernate mapping
 * &lt;class name="ShopUser" table="`User`" schema="{{schema}}"&gt;.
 * Both the table name and the Key column are T-SQL reserved words,
 * so they are escaped as quoted identifiers.
 */
@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class ShopUser {

    /**
     * Assigned identifier: {{schema}}.[User].UserId.
     */
    @Id
    @Column(name = "UserId")
    private int UserId;

    /**
     * {{schema}}.[User].[Key], NVARCHAR(20) NOT NULL.
     */
    @Column(name = "\"Key\"", nullable = false, length = 20)
    private String Key;

    /**
     * {{schema}}.[User].Login, NVARCHAR(50) NOT NULL.
     */
    @Column(name = "Login", nullable = false, length = 50)
    private String Login;

    public int getUserId() {
        return UserId;
    }

    public void setUserId(int userId) {
        this.UserId = userId;
    }

    public String getKey() {
        return Key;
    }

    public void setKey(String key) {
        this.Key = key;
    }

    public String getLogin() {
        return Login;
    }

    public void setLogin(String login) {
        this.Login = login;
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
 * Translation of the NHibernate mapping
 * &lt;class name="ShopItem" table="ShopItems" schema="{{schema}}"&gt;,
 * where Code is an AnsiString with sql-type char(6).
 */
@Entity
@Table(name = "ShopItems", schema = "{{schema}}")
public class ShopItem {

    /**
     * Assigned identifier: {{schema}}.ShopItems.ItemId.
     */
    @Id
    @Column(name = "ItemId")
    private int ItemId;

    /**
     * {{schema}}.ShopItems.Code, CHAR(6) NOT NULL (non Unicode, fixed length).
     */
    @Column(name = "Code", nullable = false, length = 6, columnDefinition = "char(6)")
    private String Code;

    public int getItemId() {
        return ItemId;
    }

    public void setItemId(int itemId) {
        this.ItemId = itemId;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String code) {
        this.Code = code;
    }
}
```

FILE: FindProductVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * Translation of FindProductVersions.hql:
 * select p.ProductId, p.Version from ShopProduct p
 */
public class FindProductVersions {

    public static Query findProductVersions(EntityManager em) {
        return em.createQuery("select p.ProductId, p.Version from ShopProduct p");
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```
select p.ProductId, p.Version
from ShopProduct p
```

FILE: FindUserByKey.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * Translation of FindUserByKey.hql:
 * select u.UserId, u.Login from ShopUser u where u.Key = :key
 */
public class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        Query query = em.createQuery("select u.UserId, u.Login from ShopUser u where u.Key = :key");
        query.setParameter("key", key);
        return query;
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery
```
select u.UserId, u.Login
from ShopUser u
where u.Key = :key
```

FILE: FindItemCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * Translation of FindItemCodes.hql:
 * select i.ItemId, i.Code from ShopItem i
 */
public class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        return em.createQuery("select i.ItemId, i.Code from ShopItem i");
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```
select i.ItemId, i.Code
from ShopItem i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/**
 * Translation of FindNicknames.hql:
 * select c.Name, p.Nickname from ShopCustomer c join c.Profile p
 */
public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery("select c.Name, p.Nickname from ShopCustomer c join c.Profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```
select c.Name, p.Nickname
from ShopCustomer c
join c.Profile p
```

REPORT:

```json
{
  "model": "Anthropic Claude (the interface does not disclose the exact model version to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No tool, web access, repository, file or memory was used; only this message and the documentation excerpts it contains were used. Nothing was supplied by the interface beyond the message.",
    "Persistent attribute names were kept exactly as the C# property names (PascalCase: CustomerId, Name, Profile, Nickname, Customer, ProductId, Version, UserId, Key, Login, ItemId, Code), so that the JPQL text is character-for-character the HQL text. @Id is placed on the fields, so Jakarta Persistence uses FIELD access and the JPQL attribute names are the field names. Java getters/setters use the usual camelCase spelling (getCustomerId/setCustomerId, getKey/setKey, ...); they do not influence the mapping because access is by field.",
    "Every @Table carries schema = \"{{schema}}\" (ShopCustomers, ShopProfiles, ShopProducts, ShopItems and the User table), as required even though the caller substitutes the real schema before compiling.",
    "Table User and column Key are T-SQL reserved keywords, so they are escaped with the JPA quoted-identifier form: @Table(name = \"\\\"User\\\"\") and @Column(name = \"\\\"Key\\\"\"). Assumption: EclipseLink either passes the quoted name through to SQL or strips and re-quotes it with its own delimiter; either result (\"User\" / [User]) is valid T-SQL here because QUOTED_IDENTIFIER is on. The other names (Name, Nickname, CustomerId, ProductId, Version, Login, ItemId, Code) are not reserved and are left unquoted; eclipselink.jpa.uppercase-column-names is not set, so they keep the exact spelling of the database.",
    "The NHibernate <version> element on ShopProduct.Version (BinaryBlob, generated always, unsaved-value null) is mapped as a read-only basic byte[] property (@Basic, insertable = false, updatable = false) and not as @Version: Jakarta Persistence restricts the version attribute to numeric, char and temporal types, byte[] is not among them and a strict provider would refuse to build the descriptor. The column is still read into a byte[] from the same table and column, which is what FindProductVersions returns.",
    "The two one-to-one mappings are kept as two independent associations, as in the input (they are not linked with mappedBy): ShopProfile.Customer uses @PrimaryKeyJoinColumn (its own primary key CustomerId is the constrained foreign key to ShopCustomers, matching the foreign generator), and ShopCustomer.Profile uses @JoinColumn(name/referencedColumnName CustomerId) on the target table. Since both tables share the column name CustomerId, the generated inner equi-join is ShopCustomers.CustomerId = ShopProfiles.CustomerId, exactly as NHibernate produces it.",
    "The unidirectional join column and the rowversion column are marked insertable = false / updatable = false; nothing is written by these queries, this only documents that the foreign key and the ROWVERSION are database-generated.",
    "One-to-one associations keep the default EAGER fetch: eclipselink.weaving is false, and none of the four queries loads an entity (they are all scalar projections), so no lazy proxy is ever needed.",
    "No @GeneratedValue / generator annotations are used: every identifier is assigned in the input (NHibernate assigned / foreign generators).",
    "ShopItem.Code keeps length 6 and columnDefinition \"char(6)\" to mirror the AnsiString / sql-type=\"char(6)\" of the input; columnDefinition only matters for DDL, which is never generated here. The value read back is the padded CHAR(6) string, as it is for NHibernate.",
    "Query method names are the file names with a lower-case first letter (findProductVersions, findUserByKey, findItemCodes, findNicknames); the parameter of findUserByKey is String key, matching the single named parameter :key of the HQL, bound with setParameter(\"key\", key).",
    "All four queries return projections, so the methods return jakarta.persistence.Query (not TypedQuery) built with em.createQuery(jpql) and are returned unexecuted; the .jpql files hold the same text that is in the Java sources.",
    "The one-to-one join in FindNicknames is an inner join (JPQL join), like the HQL join, so customers without a profile row are excluded, exactly as the NHibernate query does."
  ]
}
```