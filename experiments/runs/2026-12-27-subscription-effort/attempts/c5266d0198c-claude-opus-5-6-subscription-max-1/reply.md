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

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @OneToOne(mappedBy = "customer")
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
    private int customerId;

    @Column(name = "Nickname", length = 50)
    private String nickname;

    // Shared primary key: the identifier is taken from the customer.
    @MapsId
    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false)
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

@Entity
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int productId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    // ROWVERSION, written by the server alone; EclipseLink takes no byte[] as @Version.
    @Column(name = "Version", nullable = false, insertable = false, updatable = false)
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

// User and Key are reserved words of T-SQL, hence the delimited names.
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
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopItems", schema = "{{schema}}")
public class ShopItem {

    @Id
    @Column(name = "ItemId", nullable = false)
    private int itemId;

    @Convert(converter = ShopItemCodeConverter.class)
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

FILE: ShopItemCodeConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * ShopItems.Code is CHAR(6). EclipseLink cuts the trailing blanks off a CHAR value when it reads it,
 * NHibernate returns the value as it is stored. This converter puts the blanks back.
 */
@Converter
public class ShopItemCodeConverter implements AttributeConverter<String, String> {

    private static final int COLUMN_LENGTH = 6;

    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        if (dbData == null || dbData.length() >= COLUMN_LENGTH) {
            return dbData;
        }
        return dbData + " ".repeat(COLUMN_LENGTH - dbData.length());
    }
}
```

FILE: FindProductVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindProductVersions {

    public static Query findProductVersions(EntityManager em) {
        String jpql = """
            select p.productId, p.version
            from ShopProduct p""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```jpql
select p.productId, p.version
from ShopProduct p
```

FILE: FindUserByKey.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        String jpql = """
            select u.userId, u.login
            from ShopUser u
            where u.key = :key""";
        return em.createQuery(jpql)
            .setParameter("key", key);
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery
```jpql
select u.userId, u.login
from ShopUser u
where u.key = :key
```

FILE: FindItemCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        String jpql = """
            select i.itemId, i.code
            from ShopItem i""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```jpql
select i.itemId, i.code
from ShopItem i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = """
            select c.name, p.nickname
            from ShopCustomer c
                join c.profile p""";
        return em.createQuery(jpql);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.name, p.nickname
from ShopCustomer c
    join c.profile p
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK): general instructions, environment data (working directory, platform, shell, OS version, date), the name and ID of the model. Ignored for the translation; only the name and ID of the model were used, for this report.",
    "Reminder attached automatically by Claude Code with the user's e-mail address. Ignored."
  ],
  "assumptions": [
    "Nothing was compiled or run. What is said here about EclipseLink 5.0.0 comes from the model's own knowledge.",
    "The C# property names start with a lower-case letter in Java (CustomerId becomes customerId, with getCustomerId and setCustomerId), and the JPQL uses that spelling.",
    "ShopProduct.Version: EclipseLink takes only numeric and date/time types as @Version, not byte[]. The ROWVERSION column is therefore mapped as a byte[] that EclipseLink never writes. The query returns the same eight bytes, but the version check that NHibernate adds to UPDATE and DELETE is not carried over, and after a write the new value is seen only after em.refresh.",
    "ShopItem.Code: EclipseLink cuts trailing blanks off CHAR values when it reads them, NHibernate returns them. ShopItemCodeConverter pads the value back to the six characters of the column, for the query and for the entity alike. It is an extra class, marked @Converter and given the role JavaEntity because no other role fits; the persistence unit has to list it, as the description of the environment says it does. It is assumed that no code ends in a control character, which EclipseLink would cut as well.",
    "ShopProfile.customer: @MapsId stands for the generator 'foreign'. FetchType.LAZY stands for NHibernate's proxy, but with eclipselink.weaving = false EclipseLink loads the customer eagerly. The queries are projections and do not depend on it.",
    "User and Key are reserved words of T-SQL and are mapped as delimited identifiers in double quotes. This needs QUOTED_IDENTIFIER ON, which the environment has."
  ]
}
```