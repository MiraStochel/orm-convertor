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

    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId",
                nullable = false, insertable = false, updatable = false)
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

    @Column(name = "Code", nullable = false, length = 6)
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
        String jpql = "SELECT p.productId, p.version FROM ShopProduct p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```jpql
SELECT p.productId, p.version FROM ShopProduct p
```

FILE: FindUserByKey.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        String jpql = "SELECT u.userId, u.login FROM ShopUser u WHERE u.key = :key";
        Query query = em.createQuery(jpql);
        query.setParameter("key", key);
        return query;
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery
```jpql
SELECT u.userId, u.login FROM ShopUser u WHERE u.key = :key
```

FILE: FindItemCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        String jpql = "SELECT i.itemId, i.code FROM ShopItem i";
        return em.createQuery(jpql);
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```jpql
SELECT i.itemId, i.code FROM ShopItem i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "SELECT c.name, p.nickname FROM ShopCustomer c JOIN c.profile p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
SELECT c.name, p.nickname FROM ShopCustomer c JOIN c.profile p
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The JPQL file of each query is named after the HQL file and the Java class (FindProductVersions.jpql), not after the method name, because the Java class and its file must share a name.",
    "Each JPQL string is written inline in its Java query file, with the same text as the .jpql file.",
    "Entity names equal the class names (default @Entity name); no entity name is changed.",
    "ShopCustomer.profile is the inverse side of the one-to-one (mappedBy = 'customer'), as in NHibernate where the ShopProfile side holds the foreign key; the HQL inner join c.Profile p becomes an inner JOIN on the same key.",
    "ShopProfile keeps CustomerId as the @Id and maps the customer association as a read-only @JoinColumn (insertable = false, updatable = false) instead of @MapsId, so the identifier property is kept under its own name.",
    "ShopProduct.Version (ROWVERSION) is mapped as a plain byte[] column, read-only, not as @Version, because the JPA @Version attribute does not accept byte[]; the database generates the value.",
    "The table [User] is written as \"User\" and the column [Key] as \"Key\" using double-quoted delimited identifiers, which SQL Server accepts because QUOTED_IDENTIFIER is on; both names are reserved words in T-SQL.",
    "The Java field and JPQL attribute 'key' of ShopUser is kept as in the input; the JPQL uses u.key, assuming the EclipseLink JPQL parser accepts this reserved word after a dot. If it does not, the attribute would have to be renamed.",
    "CHAR(6) column ShopItems.Code is mapped as String with length 6; SQL Server returns the padded value, as NHibernate's AnsiString mapping does.",
    "The Version column is read as byte[] and compared by content; the ROWVERSION value is the same row data in both systems.",
    "Each query method returns a jakarta.persistence.Query (projection) whose rows are Object[] in select-list order; each parameter is set inside the method before it is returned, and the query is not executed.",
    "The schema placeholder {{schema}} is written unchanged in every @Table annotation.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "No @Version, cascade, fetch or other behavior beyond the mappings needed for the queries was added.",
    "No tool, web source, memory, or other context was used; the answer is based only on the given message."
  ]
}
```