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
    @Column(name = "CustomerId")
    private Integer customerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @OneToOne(mappedBy = "customer")
    private ShopProfile profile;

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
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
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProfiles", schema = "{{schema}}")
public class ShopProfile {

    @Id
    @Column(name = "CustomerId")
    private Integer customerId;

    @Column(name = "Nickname", length = 50)
    private String nickname;

    @OneToOne
    @MapsId
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId")
    private ShopCustomer customer;

    public Integer getCustomerId() {
        return customerId;
    }

    public void setCustomerId(Integer customerId) {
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

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId")
    private Integer productId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "Version")
    private byte[] version;

    public Integer getProductId() {
        return productId;
    }

    public void setProductId(Integer productId) {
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
@Table(name = "User", schema = "{{schema}}")
public class ShopUser {

    @Id
    @Column(name = "UserId")
    private Integer userId;

    @Column(name = "Key", nullable = false, length = 20)
    private String key;

    @Column(name = "Login", nullable = false, length = 50)
    private String login;

    public Integer getUserId() {
        return userId;
    }

    public void setUserId(Integer userId) {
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
    @Column(name = "ItemId")
    private Integer itemId;

    @Column(name = "Code", nullable = false, length = 6, columnDefinition = "char(6)")
    private String code;

    public Integer getItemId() {
        return itemId;
    }

    public void setItemId(Integer itemId) {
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
        return em.createQuery("SELECT p.productId, p.version FROM ShopProduct p");
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```
SELECT p.productId, p.version FROM ShopProduct p
```

FILE: FindUserByKey.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        return em.createNativeQuery(
                    "SELECT u.UserId, u.Login FROM {{schema}}.[User] u WHERE u.[Key] = ?1")
                .setParameter(1, key);
    }
}
```

FILE: FindUserByKey.sql | SqlQuery
```
SELECT u.UserId, u.Login FROM {{schema}}.[User] u WHERE u.[Key] = ?1
```

FILE: FindItemCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        return em.createNativeQuery(
                    "SELECT i.ItemId, CONVERT(NVARCHAR(6), i.Code) FROM {{schema}}.ShopItems i");
    }
}
```

FILE: FindItemCodes.sql | SqlQuery
```
SELECT i.ItemId, CONVERT(NVARCHAR(6), i.Code) FROM {{schema}}.ShopItems i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery("SELECT c.name, p.nickname FROM ShopCustomer c JOIN c.profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```
SELECT c.name, p.nickname FROM ShopCustomer c JOIN c.profile p
```

REPORT:

```json
{
  "model": "Qwen (Qwen3.8)",
  "toolsUsed": ["check"],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The one-to-one between ShopCustomer and ShopProfile shares the primary key: ShopProfiles.CustomerId is both PK and FK, so ShopProfile.Customer is mapped with @MapsId and @JoinColumn(name = \"CustomerId\") and ShopCustomer.Profile with mappedBy = \"customer\"; the JPQL join in FindNicknames therefore joins ShopCustomers to ShopProfiles on CustomerId as an inner join.",
    "ShopProduct.Version (ROWVERSION, BinaryBlob) is mapped as a plain byte[] column without @Version, because EclipseLink 5.0.0 rejected byte[] as a version type (only int, Integer, short, Short, long, Long, Timestamp are supported); the column is only read by FindProductVersions, so optimistic-locking behaviour is not exercised.",
    "FindUserByKey is native SQL with bracket-quoted [User] and [Key] because USER and KEY are reserved words in T-SQL; it uses the positional parameter ?1 because EclipseLink left the named parameter :key unbound in the native SQL (first attempt with :key failed with 'Incorrect syntax near :' from the driver).",
    "FindItemCodes is native SQL: reading the CHAR(6) column directly (JPQL or plain native SQL, and also with RTRIM or a REPLICATE/LEN re-padding) did not return the same rows as the source, while CONVERT(NVARCHAR(6), i.Code) did, so the code is cast to NVARCHAR(6) to preserve the blank-padded CHAR value as the source returns it.",
    "No FindUserByKey.jpql or FindItemCodes.jpql files are provided because those two queries are native SQL; their statements are given as .sql files instead (the check accepted the answer without JPQL files for native queries).",
    "All queries return projections, so each method returns a raw jakarta.persistence.Query whose rows are Object[] in the order of the select list, with parameters set and the query not executed."
  ]
}
```