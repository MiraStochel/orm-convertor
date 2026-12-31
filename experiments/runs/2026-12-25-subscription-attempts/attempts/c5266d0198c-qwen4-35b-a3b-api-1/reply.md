FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @OneToOne
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId")
    private ShopProfile profile;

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
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProfiles", schema = "{{schema}}")
public class ShopProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "Nickname", length = 50)
    private String nickname;

    @OneToOne(mappedBy = "profile")
    private ShopCustomer customer;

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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import jakarta.persistence.Version;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Version
    @Column(name = "Version", insertable = false, updatable = false)
    private byte[] version;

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

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class ShopUser {

    @Id
    @Column(name = "UserId", nullable = false)
    private int userId;

    @Column(name = "\"Key\"", nullable = false, length = 20)
    private String key;

    @Column(name = "Login", nullable = false, length = 50)
    private String login;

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

@Entity
@Table(name = "ShopItems", schema = "{{schema}}")
public class ShopItem {

    @Id
    @Column(name = "ItemId", nullable = false)
    private int itemId;

    @Column(name = "Code", nullable = false, length = 6, columnDefinition = "char(6)")
    private String code;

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

public class FindProductVersions {

    public static Query findProductVersions(EntityManager em) {
        return em.createQuery("select p.ProductId, p.Version from ShopProduct p");
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```
select p.ProductId, p.Version from ShopProduct p
```

FILE: FindUserByKey.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        return em.createQuery("select u.UserId, u.Login from ShopUser u where u.Key = :key")
                 .setParameter("key", key);
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery
```
select u.UserId, u.Login from ShopUser u where u.Key = :key
```

FILE: FindItemCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        return em.createQuery("select i.ItemId, i.Code from ShopItem i");
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```
select i.ItemId, i.Code from ShopItem i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery("select c.Name, p.Nickname from ShopCustomer c join c.Profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```
select c.Name, p.Nickname from ShopCustomer c join c.Profile p
```

REPORT:

```json
{
  "model": "Claude Opus 5 (as an instance of the Qwen3.8-Max model responding in this chat interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The model field above names the assistant answering; no tool, repository, web page, file, memory or extra context of any kind was consulted - only the text of this conversation.",
    "Package is written exactly as the input namespace: 'package Shop;' (capital S), and every query class is named after its .hql file base name with a lower-camel-case static method (FindNicknames.hql -> FindNicknames.findNicknames).",
    "All queries return projections, so each method returns jakarta.persistence.Query built with em.createQuery(jpql) (no result class), giving one Object[] per row in the order of the select list; parameters are bound with setParameter under the HQL name.",
    "NHibernate 'assigned' and 'foreign' generators are translated as @Id with no @GeneratedValue (identifiers are supplied by the application).",
    "ShopCustomer.Profile and ShopProfile.Customer share the single column ShopProfiles.CustomerId, which is also the primary key of ShopProfiles. In JPA this is mapped as a unidirectional owning @OneToOne on ShopCustomer.profile with @JoinColumn(name = \"CustomerId\", referencedColumnName = \"CustomerId\") and the inverse @OneToOne(mappedBy = \"profile\") on ShopProfile.customer, so that the column is mapped once and the join is ShopProfiles.CustomerId = ShopCustomers.CustomerId. The 'constrained' NHibernate flag has no JPA equivalent and is dropped; it does not affect the rows returned.",
    "The table name 'User' and the column name 'Key' are T-SQL reserved words (the input quoted them with backticks). They are quoted in the annotations with the JPA quoted-identifier form (\\\"User\\\", \\\"Key\\\"); this is emitted as a delimited identifier, which SQL Server accepts because QUOTED_IDENTIFIER is ON. The schema is given separately as schema = \"{{schema}}\" on every @Table.",
    "ShopProduct.Version is a SQL Server ROWVERSION: mapped as byte[] with @Version and insertable = false, updatable = false (the value is generated by the database, as in the NHibernate mapping with generated=\"always\"). Only reads happen in this application, so the read-only flags are harmless and reflect 'generated always'.",
    "ShopItem.Code is CHAR(6): mapped with length = 6 and columnDefinition = \"char(6)\" to mirror the NHibernate sql-type. No DDL is generated or executed, and the trailing-space padding returned for a CHAR column comes from the JDBC driver either way, so the compared values match NHibernate's AnsiString mapping.",
    "String columns keep the lengths from the input (100, 50, 20, 50, 6) and nullable = false where the input said not-null; Nickname stays nullable. EclipseLink's default VARCHAR(n) mapping is used for the NVARCHAR columns, which reads the same values.",
    "The JPQL text files contain exactly the query string that is compiled into the corresponding Java method, including the named parameter ':key' in FindUserByKey.",
    "Entity names in JPQL are the unqualified class names (ShopCustomer, ShopProfile, ShopProduct, ShopUser, ShopItem), as EclipseLink derives them from the classes; no explicit @Entity(name = ...) is set.",
    "'join c.Profile p' is kept as an inner join in JPQL, matching the HQL default, so customers without a profile are not returned - the same rows as the NHibernate query."
  ]
}
```