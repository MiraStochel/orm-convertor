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
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.PrimaryKeyJoinColumn;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProfiles", schema = "{{schema}}")
public class ShopProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Nickname", length = 50)
    private String Nickname;

    @OneToOne(optional = false)
    @PrimaryKeyJoinColumn(name = "CustomerId", referencedColumnName = "CustomerId")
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

    @Column(name = "Version", insertable = false, updatable = false)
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

    @Column(name = "Code", length = 6, nullable = false)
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
        return em.createQuery("SELECT p.ProductId, p.Version FROM ShopProduct p");
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```
SELECT p.ProductId, p.Version FROM ShopProduct p
```

FILE: FindUserByKey.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        Query query = em.createQuery("SELECT u.UserId, u.Login FROM ShopUser u WHERE u.Key = :key");
        query.setParameter("key", key);
        return query;
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery
```
SELECT u.UserId, u.Login FROM ShopUser u WHERE u.Key = :key
```

FILE: FindItemCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        return em.createQuery("SELECT i.ItemId, i.Code FROM ShopItem i");
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```
SELECT i.ItemId, i.Code FROM ShopItem i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery("SELECT c.Name, p.Nickname FROM ShopCustomer c JOIN c.Profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```
SELECT c.Name, p.Nickname FROM ShopCustomer c JOIN c.Profile p
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact version not reliably known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity names are the unqualified class names (ShopCustomer, ShopProfile, ShopProduct, ShopUser, ShopItem); the JPQL uses them as entity names.",
    "The identifiers keep the input spelling, including capitalized Java field names (CustomerId, Name, Profile, Customer, Key, Login, UserId, ItemId, Code, ProductId, Version, Nickname); getters and setters follow the Java bean names.",
    "Table ShopCustomers, ShopProfiles, ShopProducts, ShopItems carry schema {{schema}} in @Table; the table of ShopUser is named \"User\" with double quotes, a delimited identifier, because USER is a reserved word in SQL Server.",
    "The column \"Key\" is written with double quotes as a delimited identifier, because KEY is a reserved word in SQL Server; the JPQL keeps the attribute spelling u.Key, which EclipseLink's parser is assumed to accept after a dot.",
    "ShopCustomer.Profile is the inverse side of a one-to-one (mappedBy = \"Customer\"), since the input's one-to-one on the customer side is not constrained and ShopProfile holds the foreign key through its shared primary key.",
    "ShopProfile.CustomerId is a plain @Id, and ShopProfile.Customer is a @OneToOne (non-optional) with @PrimaryKeyJoinColumn on CustomerId, the EclipseLink shared-primary-key pattern; the foreign generator of the input is therefore not reproduced as a generator.",
    "ShopProduct.Version is mapped as a read-only basic byte[] column (insertable = false, updatable = false) and not as @Version, because a byte[] version is not a standard JPA version type; the database column is assumed to be generated (rowversion), as the input states generated = always.",
    "ShopItem.Code is a String of length 6 with no columnDefinition; the char(6) type is taken from the database, and the padded value is returned unchanged in both implementations.",
    "Identifiers are primitive int; the projection rows carry Integer and String values from SQL Server.",
    "Each projection query returns jakarta.persistence.Query, uses em.createQuery(String) without a type, and sets only the parameter key of FindUserByKey.",
    "The JPQL text is inlined as a string literal in each query method and is also written to the matching .jpql file with the same text; the file is named after the query (FindXxx.jpql), since the spec's MethodName is read as the query name.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "FindNicknames uses an inner join (JOIN c.Profile p), as the NHibernate HQL join does, so customers without a profile are excluded.",
    "Nothing was run, compiled, searched or read; no tool, source or context beyond this message was used."
  ]
}
```