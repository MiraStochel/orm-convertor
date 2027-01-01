FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Name", length = 100, nullable = false)
    private String Name;

    @OneToOne(mappedBy = "Customer")
    private ShopProfile Profile;

    public ShopCustomer() {
    }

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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
@Table(name = "ShopProfiles", schema = "{{schema}}")
public class ShopProfile {

    // Taken from Customer (the "foreign" generator of the NHibernate mapping).
    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Nickname", length = 50)
    private String Nickname;

    @MapsId
    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false)
    private ShopCustomer Customer;

    public ShopProfile() {
    }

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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Basic;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "Name", length = 100, nullable = false)
    private String Name;

    // ROWVERSION: written by the server only. EclipseLink accepts no byte[] as @Version,
    // so the column is a read-only basic attribute.
    @Basic
    @Column(name = "Version", nullable = false, insertable = false, updatable = false)
    private byte[] Version;

    public ShopProduct() {
    }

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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

// User and Key are reserved words of T-SQL, hence the delimited names.
@Entity
@Access(AccessType.FIELD)
@Table(name = "\"User\"", schema = "{{schema}}")
public class ShopUser {

    @Id
    @Column(name = "UserId", nullable = false)
    private int UserId;

    @Column(name = "\"Key\"", length = 20, nullable = false)
    private String Key;

    @Column(name = "Login", length = 50, nullable = false)
    private String Login;

    public ShopUser() {
    }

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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
@Table(name = "ShopItems", schema = "{{schema}}")
public class ShopItem {

    @Id
    @Column(name = "ItemId", nullable = false)
    private int ItemId;

    @Column(name = "Code", length = 6, nullable = false, columnDefinition = "char(6)")
    private String Code;

    public ShopItem() {
    }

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
        String jpql = """
                SELECT p.ProductId, p.Version
                FROM ShopProduct p
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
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
        String jpql = """
                SELECT u.UserId, u.Login
                FROM ShopUser u
                WHERE u.Key = :key
                """;
        return em.createQuery(jpql)
                .setParameter("key", key);
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery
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

    // EclipseLink trims the trailing blanks of a CHAR column when it reads it; NHibernate keeps them.
    // As VARCHAR(6) the value arrives with its padding.
    public static Query findItemCodes(EntityManager em) {
        String jpql = """
                SELECT i.ItemId, CAST(i.Code AS VARCHAR(6))
                FROM ShopItem i
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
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
        String jpql = """
                SELECT c.Name, p.Nickname
                FROM ShopCustomer c
                    JOIN c.Profile p
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
SELECT c.Name, p.Nickname
FROM ShopCustomer c
    JOIN c.Profile p
```

REPORT:
```json
{
  "model": "Claude, by Anthropic (the exact version is not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system instruction of the interface about how to state time estimates; it had no bearing on the translation and was not used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EclipseLink, NHibernate and SQL Server only.",
    "The persistent attributes keep the exact spelling of the input properties (CustomerId, Name, Key, ...) as field names with field access, because rule 5 asks for it and EclipseLink does not require another spelling; the accessors are getCustomerId, setCustomerId and so on.",
    "ShopItems.Code is CHAR(6). NHibernate returns it padded with blanks, while EclipseLink by default trims trailing blanks of columns the driver reports as CHAR. FindItemCodes therefore selects CAST(i.Code AS VARCHAR(6)), an EclipseLink JPQL function, which keeps the padding. A ShopItem loaded as an entity still has its Code trimmed, as the session setting that controls this belongs to the caller.",
    "ShopProducts.Version is a ROWVERSION. EclipseLink does not support byte[] as a @Version attribute, so it is mapped as a read-only basic attribute (insertable = false, updatable = false). The queries return the same bytes, but the optimistic lock check of the NHibernate <version> mapping is not reproduced, and the value is not read back after an insert or update; an entity must be refreshed for that.",
    "The foreign generator and the constrained one-to-one of ShopProfile are translated to @MapsId with a @OneToOne on the join column CustomerId; ShopCustomer.Profile is the inverse side (mappedBy = \"Customer\").",
    "ShopProfile.Customer is declared LAZY like the constrained one-to-one of NHibernate; because the caller turns weaving off, EclipseLink loads it eagerly when the entity itself is loaded. The projections are not affected.",
    "The reserved names User and Key are written as delimited identifiers with double quotes, which SQL Server accepts because QUOTED_IDENTIFIER is on.",
    "The queries have no ORDER BY in the input and none was added; the row order is unspecified on both sides.",
    "The .jpql files carry the name of the query class (FindItemCodes.jpql), reading MethodName.jpql as a pattern in that spelling."
  ]
}
```