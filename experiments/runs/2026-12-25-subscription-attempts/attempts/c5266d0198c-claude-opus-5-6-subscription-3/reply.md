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

    // The primary key is taken from the customer (generator "foreign" of the input).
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

import jakarta.persistence.Basic;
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

    // ROWVERSION, written by the server only. EclipseLink accepts no byte[] as @Version,
    // so the column is mapped as a read-only basic attribute.
    @Basic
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

    @Column(name = "\"Key\"", length = 20, nullable = false)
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
    @Column(name = "ItemId", nullable = false)
    private int itemId;

    @Column(name = "Code", length = 6, nullable = false, columnDefinition = "char(6)")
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
        String jpql = "select p.productId, p.version "
                + "from ShopProduct p";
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

public class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        String jpql = "select u.userId, u.login "
                + "from ShopUser u "
                + "where u.key = :key";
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

public class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        // EclipseLink trims trailing blanks of CHAR columns when it reads them, NHibernate does not.
        // The cast to VARCHAR keeps the blanks and is not trimmed.
        String jpql = "select i.itemId, cast(i.code as varchar(6)) "
                + "from ShopItem i";
        return em.createQuery(jpql);
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```jpql
select i.itemId, cast(i.code as varchar(6))
from ShopItem i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "select c.name, p.nickname "
                + "from ShopCustomer c "
                + "join c.profile p";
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
    "The interface (Claude Code / Claude Agent SDK) supplied the user's e-mail address; it was ignored.",
    "The interface supplied environment details (working directory, operating system, shell, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EclipseLink and NHibernate alone.",
    "The C# properties become Java bean properties: the persistent attributes start with a lower-case letter (CustomerId becomes customerId with getCustomerId/setCustomerId), and the JPQL uses these names. Class, query and parameter names are unchanged.",
    "ShopProduct.Version is a ROWVERSION. EclipseLink supports only numeric and timestamp types for @Version, not byte[], so the column is mapped as a basic byte[] attribute with insertable = false and updatable = false. The query returns the same bytes, but the automatic optimistic concurrency check of the NHibernate mapping is lost, and the attribute is not refreshed after an insert or update unless the entity is refreshed.",
    "ShopItems.Code is CHAR(6). NHibernate returns it padded with blanks, while EclipseLink by default trims trailing blanks of CHAR columns, and the environment allows no session customizer to change this. FindItemCodes therefore selects cast(i.code as varchar(6)), an EclipseLink JPQL expression, which keeps the blanks. A ShopItem loaded as an entity still has a trimmed code.",
    "The table User and the column Key are reserved words in T-SQL and are mapped with quoted names; this relies on QUOTED_IDENTIFIER being on, as the environment states.",
    "The one-to-one association on a shared primary key is mapped with @MapsId and @JoinColumn on ShopProfile.customer and with mappedBy on ShopCustomer.profile; the foreign generator of the input corresponds to @MapsId.",
    "ShopProfile.customer is declared LAZY like the NHibernate default, but with weaving off EclipseLink loads it eagerly. The projections are not affected.",
    "The AnsiString type of Code has no counterpart in the mapping; the driver would send its values as Unicode strings on writes. No query of the input has a parameter on this column.",
    "No query of the input has an order by, so none was added; the order of the rows is undefined on both sides.",
    "Every query method returns jakarta.persistence.Query, because every query is a projection; each row is an Object[] in the order of the select list."
  ]
}
```