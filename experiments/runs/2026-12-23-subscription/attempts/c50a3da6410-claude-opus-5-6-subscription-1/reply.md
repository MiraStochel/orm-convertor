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

    // Taken from Customer through @MapsId, as the "foreign" generator of the input does.
    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Nickname", length = 50)
    private String Nickname;

    @MapsId
    @OneToOne(optional = false, fetch = FetchType.LAZY)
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
    // so the column is mapped as a read-only basic attribute.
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

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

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

import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopItems", schema = "{{schema}}")
public class ShopItem {

    @Id
    @Column(name = "ItemId", nullable = false)
    private int ItemId;

    @Convert(converter = ShopItemCodeConverter.class)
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

FILE: ShopItemCodeConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * EclipseLink trims the trailing blanks of every CHAR column it reads, NHibernate does not.
 * The column is CHAR(6), so padding to six characters restores the stored value.
 */
@Converter
public class ShopItemCodeConverter implements AttributeConverter<String, String> {

    private static final int LENGTH = 6;

    public ShopItemCodeConverter() {
    }

    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        if (dbData == null || dbData.length() >= LENGTH) {
            return dbData;
        }
        return dbData + " ".repeat(LENGTH - dbData.length());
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

    public static Query findItemCodes(EntityManager em) {
        String jpql = """
                SELECT i.ItemId, i.Code
                FROM ShopItem i
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```jpql
SELECT i.ItemId, i.Code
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the e-mail address of the user's account; it was ignored and not used in the translation.",
    "The interface supplied environment information (working directory, operating system, shell, current date) and general agent instructions, including a note on the model's writing speed; none of it was used in the translation."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EclipseLink and Jakarta Persistence alone.",
    "The property names keep the exact spelling of the input (CustomerId, Key, Version, ...), because EclipseLink with field access does not require another one; the getters and setters follow the JavaBeans form (getCustomerId, setCustomerId).",
    "ShopProduct.Version is a ROWVERSION column. EclipseLink supports numeric and timestamp types for @Version, not byte[], so the column is mapped as a read-only basic attribute (insertable = false, updatable = false). The query returns the same bytes, but the automatic optimistic concurrency check of the NHibernate <version> mapping is not reproduced, and the value is not read back after an insert or an update unless the entity is refreshed.",
    "EclipseLink trims the trailing blanks of CHAR columns by default, while NHibernate returns the CHAR(6) value with its padding. Since no session customizer is allowed, the additional class ShopItemCodeConverter (an AttributeConverter marked @Converter) pads ShopItem.Code to six characters on reading, both in entities and in projections. It is delivered under the role JavaEntity because the caller lists @Converter classes in the persistence unit and no other role fits.",
    "The reserved names User and Key are written as delimited identifiers with double quotes in the annotations; this relies on QUOTED_IDENTIFIER being on, as stated.",
    "The shared-primary-key one-to-one is mapped with @MapsId and @JoinColumn(CustomerId) on ShopProfile.Customer, which corresponds to the 'foreign' generator, and with mappedBy on ShopCustomer.Profile.",
    "ShopProfile.Customer is declared LAZY as in the input's default for a constrained one-to-one; with weaving off EclipseLink may load it eagerly, which does not change the rows of the queries.",
    "The AnsiString type of ShopItem.Code has no counterpart in the annotations; string parameters are sent as Unicode by the driver, and no query of the input has a parameter on this column.",
    "No query of the input has an ORDER BY, so the order of the rows is unspecified in both versions and none was added.",
    "Every query returns a projection and is therefore typed as jakarta.persistence.Query, with Object[] rows in the order of the select list."
  ]
}
```