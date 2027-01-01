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
    private int CustomerId;

    @Column(name = "Name", length = 100, nullable = false)
    private String Name;

    @OneToOne(mappedBy = "Customer")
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
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProfiles", schema = "{{schema}}")
public class ShopProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Nickname", length = 50)
    private String Nickname;

    // The primary key is taken from the customer (NHibernate generator "foreign").
    @MapsId
    @OneToOne(optional = false, fetch = FetchType.LAZY)
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false)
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "Name", length = 100, nullable = false)
    private String Name;

    // ROWVERSION, written by the server only. EclipseLink accepts no byte[] as @Version,
    // so the column is a read-only basic attribute.
    @Column(name = "Version", nullable = false, insertable = false, updatable = false)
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

// User and Key are reserved words of T-SQL and are written as delimited identifiers.
@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class ShopUser {

    @Id
    @Column(name = "UserId", nullable = false)
    private int UserId;

    @Column(name = "\"Key\"", length = 20, nullable = false)
    private String Key;

    @Column(name = "Login", length = 50, nullable = false)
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

@Entity
@Table(name = "ShopItems", schema = "{{schema}}")
public class ShopItem {

    @Id
    @Column(name = "ItemId", nullable = false)
    private int ItemId;

    @Column(name = "Code", length = 6, nullable = false, columnDefinition = "char(6)")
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

public class FindProductVersions {

    public static Query findProductVersions(EntityManager em) {
        String jpql = "SELECT p.ProductId, p.Version "
                + "FROM ShopProduct p";
        return em.createQuery(jpql);
    }
}
```

FILE: findProductVersions.jpql | JpqlQuery
```jpql
SELECT p.ProductId, p.Version
FROM ShopProduct p
```

FILE: FindUserByKey.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        String jpql = "SELECT u.UserId, u.Login "
                + "FROM ShopUser u "
                + "WHERE u.Key = :key";
        return em.createQuery(jpql)
                .setParameter("key", key);
    }
}
```

FILE: findUserByKey.jpql | JpqlQuery
```jpql
SELECT u.UserId, u.Login
FROM ShopUser u
WHERE u.Key = :key
```

FILE: FindItemCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindItemCodes {

    // EclipseLink right-trims the values of CHAR columns when it reads them, NHibernate does not.
    // The cast to VARCHAR keeps the trailing blanks of the CHAR(6) value.
    public static Query findItemCodes(EntityManager em) {
        String jpql = "SELECT i.ItemId, CAST(i.Code AS VARCHAR(6)) "
                + "FROM ShopItem i";
        return em.createQuery(jpql);
    }
}
```

FILE: findItemCodes.jpql | JpqlQuery
```jpql
SELECT i.ItemId, CAST(i.Code AS VARCHAR(6))
FROM ShopItem i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "SELECT c.Name, p.Nickname "
                + "FROM ShopCustomer c "
                + "JOIN c.Profile p";
        return em.createQuery(jpql);
    }
}
```

FILE: findNicknames.jpql | JpqlQuery
```jpql
SELECT c.Name, p.Nickname
FROM ShopCustomer c
JOIN c.Profile p
```

REPORT:
```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EclipseLink's behaviour.",
    "The property names keep the spelling of the input (CustomerId, Name, Key, ...) as names of the persistent fields, because EclipseLink with field access does not require another spelling; the accessors are getCustomerId/setCustomerId and so on, and the JPQL uses the same attribute names.",
    "ShopItem.Code is CHAR(6): EclipseLink right-trims CHAR values by default and the caller allows no session customizer, while NHibernate returns the blank-padded value. findItemCodes therefore selects CAST(i.Code AS VARCHAR(6)) (an EclipseLink JPQL function with a database type), which keeps the trailing blanks. A ShopItem loaded as an entity still has a trimmed Code.",
    "ShopProduct.Version is a ROWVERSION mapped by NHibernate as a generated version. EclipseLink does not support byte[] as a @Version attribute, so it is a read-only basic column (insertable = false, updatable = false). The queries return the same bytes, but the optimistic lock check on update and the re-read of the value after a write are not reproduced.",
    "The reserved words User and Key are written as quoted identifiers with double quotes, which works because QUOTED_IDENTIFIER is on.",
    "The real schema name that replaces {{schema}} is assumed to be a regular identifier that needs no delimiters.",
    "The shared-primary-key one-to-one is mapped with @MapsId and @JoinColumn on ShopProfile.Customer and with mappedBy on ShopCustomer.Profile; this corresponds to the NHibernate generator 'foreign' with constrained='true'. Because weaving is off, EclipseLink treats the LAZY fetch of Customer as eager; the projections are not affected.",
    "Each .jpql file is named after its query method, with a lower-case first letter; each .java query file is named after the HQL file."
  ]
}
```