FILE: ShopCustomer.java | JavaEntity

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
@Table(name = "ShopCustomers", schema = "{{schema}}")
public class ShopCustomer {

    @Id
    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "Name", length = 100, nullable = false)
    private String name;

    @OneToOne(fetch = FetchType.EAGER)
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
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProfiles", schema = "{{schema}}")
public class ShopProfile {

    @Id
    @Column(name = "CustomerId")
    private int customerId;

    @Column(name = "Nickname", length = 50)
    private String nickname;

    @OneToOne(fetch = FetchType.EAGER, mappedBy = "profile", optional = false)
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
    @Column(name = "ProductId")
    private int productId;

    @Column(name = "Name", length = 100, nullable = false)
    private String name;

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
@Table(name = "[User]", schema = "{{schema}}")
public class ShopUser {

    @Id
    @Column(name = "UserId")
    private int userId;

    @Column(name = "[Key]", length = 20, nullable = false)
    private String key;

    @Column(name = "Login", length = 50, nullable = false)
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
    @Column(name = "ItemId")
    private int itemId;

    @Column(name = "Code", length = 6, nullable = false)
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
        Query query = em.createQuery("SELECT u.userId, u.login FROM ShopUser u WHERE u.key = :key");
        query.setParameter("key", key);
        return query;
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery

```
SELECT u.userId, u.login FROM ShopUser u WHERE u.key = :key
```

FILE: FindItemCodes.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        return em.createQuery("SELECT i.itemId, i.code FROM ShopItem i");
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery

```
SELECT i.itemId, i.code FROM ShopItem i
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
  "model": "Claude Opus 4 (claude-opus-4-1)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every @Table carries schema = \"{{schema}}\", including for the tables whose input mapping wrote the schema explicitly; the placeholder is replaced with the real schema before compilation.",
    "The reserved T-SQL words USER (table) and KEY (column) are delimited with square brackets in @Table(name = \"[User]\") and @Column(name = \"[Key]\"). Brackets are T-SQL's own delimiter, they are not SQL reserved words in EclipseLink's keyword list, so EclipseLink prints them verbatim instead of re-quoting them; this avoids relying on eclipselink.quote-sql-names or on the platform's reserved-word list.",
    "The ROWVERSION column Version is mapped as a plain read-only basic attribute (byte[], insertable = false, updatable = false) instead of @Version. The application only reads it, no insert or update is performed by these queries, and EclipseLink's version-attribute support for byte[] is not needed here; the selected value is the same byte[] the NHibernate BinaryBlob version property returned.",
    "The ROWVERSION value is expected to be returned by the JDBC driver as byte[], matching the byte[] element the HQL projection produced.",
    "The one-to-one between ShopCustomer and ShopProfile (shared primary key / foreign key on ShopProfiles.CustomerId) is mapped with ShopCustomer.profile as the owning side, @JoinColumn(name = \"CustomerId\", referencedColumnName = \"CustomerId\") - i.e. the join column is ShopProfiles.CustomerId referencing the ShopCustomers primary key - and ShopProfile.customer as the inverse (mappedBy = \"profile\"). Both are read-only in this application, so no @MapsId / duplicate-column mapping was needed. The JPQL 'join c.profile' therefore produces an inner join ShopProfiles.CustomerId = ShopCustomers.CustomerId, the same rows as the HQL inner join.",
    "The association is fetched eagerly (@OneToOne default, written explicitly) because each query runs in its own entity manager without a transaction, so lazy loading could not work; the four queries select scalars only, so no entity is loaded anyway.",
    "Identifiers are primitive int and String/byte[] reference types as in the C# model; the projections return boxed values (Integer, byte[], String) in the order of the select list, as Object[].",
    "The HQL property 'Key' becomes the Java property 'key' (field key, getKey/setKey), so the JPQL uses u.key; the parameter name stays 'key'.",
    "The CHAR(6) column Code is mapped as a plain String of length 6 and is not trimmed: both the .NET and the JDBC drivers return the space-padded fixed-length value, so the rows compare equal.",
    "The table 'User' and its column 'Key' keep their exact spelling from the database; no other identifier casing is changed because eclipselink.jpa.uppercase-column-names is not set.",
    "Package name is written as 'package Shop;' exactly as the input namespace, even though upper-case package names are unconventional.",
    "No native SQL was necessary, so no SqlQuery file is produced; each query file returns jakarta.persistence.Query and is not executed by the method.",
    "No tools were used, no repository, link or file was opened, and nothing beyond this message was supplied as context."
  ]
}
```