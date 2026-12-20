FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int customerId;

    @Column(name = "Name", length = 100, nullable = false)
    private String name;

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
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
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

    @OneToOne(fetch = FetchType.LAZY, optional = false)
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
        if (customer != null) {
            this.customerId = customer.getCustomerId();
        }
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

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Column(name = "Name", length = 100, nullable = false)
    private String name;

    @Column(name = "Version", insertable = false, updatable = false)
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

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class ShopUser {

    @Id
    @Column(name = "UserId", nullable = false)
    private int userId;

    @Column(name = "\"Key\"", length = 20, nullable = false)
    private String key;

    @Column(name = "Login", length = 50, nullable = false)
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

@Entity
@Table(name = "ShopItems", schema = "{{schema}}")
public class ShopItem {

    @Id
    @Column(name = "ItemId", nullable = false)
    private int itemId;

    @Column(name = "Code", length = 6, nullable = false, columnDefinition = "char(6)")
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

public class FindProductVersions {

    public static Query findProductVersions(EntityManager em) {
        String jpql = "select p.productId, p.version from ShopProduct p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```sql
select p.productId, p.version from ShopProduct p
```

FILE: FindUserByKey.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        String jpql = "select u.userId, u.login from ShopUser u where u.key = :key";
        Query query = em.createQuery(jpql);
        query.setParameter("key", key);
        return query;
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery
```sql
select u.userId, u.login from ShopUser u where u.key = :key
```

FILE: FindItemCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        String jpql = "select i.itemId, i.code from ShopItem i";
        return em.createQuery(jpql);
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```sql
select i.itemId, i.code from ShopItem i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "select c.name, p.nickname from ShopCustomer c join c.profile p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```sql
select c.name, p.nickname from ShopCustomer c join c.profile p
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system reminder with the user's account email address; it was ignored, not used in the translation and is not reproduced here."
  ],
  "assumptions": [
    "C# property names are written in Java bean spelling with a lower-case first letter (CustomerId -> field customerId, getter getCustomerId), and the JPQL uses these attribute names; class, query and parameter names are kept as in the input.",
    "All entities use field access; the implicit no-arg constructor is written out explicitly.",
    "The NHibernate primary-key one-to-one is mapped as a read-only @OneToOne @JoinColumn(name=\"CustomerId\") on ShopProfile.customer (sharing the id column) and @OneToOne(mappedBy=\"customer\") on ShopCustomer.profile, so 'join c.profile p' becomes an inner join ShopProfiles.CustomerId = ShopCustomers.CustomerId, as in NHibernate.",
    "The ROWVERSION column Version is mapped as a read-only basic byte[] (insertable=false, updatable=false) rather than @Version, because JPA/EclipseLink does not support byte[] as an optimistic-lock version type; the query returns the same 8-byte values as NHibernate's BinaryBlob.",
    "The reserved names User (table) and Key (column) are written as delimited identifiers (\"User\", \"Key\"); EclipseLink emits them quoted for SQL Server, matching NHibernate's back-tick quoting.",
    "ShopItem.Code (CHAR(6), AnsiString) is mapped as String; values are returned blank-padded as stored, as NHibernate does, with no trimming. The key parameter is bound as a Java String.",
    "Every query returns a projection, so each method returns jakarta.persistence.Query built with em.createQuery(jpql), whose rows are Object[] in select-list order; no native SQL was needed, so there are no SqlQuery files."
  ]
}
```