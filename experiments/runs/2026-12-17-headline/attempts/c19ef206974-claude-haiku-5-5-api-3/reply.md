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
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopProfiles", schema = "{{schema}}")
public class ShopProfile {

    @Id
    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "Nickname", length = 50)
    private String Nickname;

    @OneToOne(optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId")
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
    @Column(name = "ProductId")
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
    @Column(name = "UserId")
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
    @Column(name = "ItemId")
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
        String jpql = "SELECT p.ProductId, p.Version FROM ShopProduct p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```text
SELECT p.ProductId, p.Version FROM ShopProduct p
```

FILE: FindUserByKey.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        String jpql = "SELECT u.UserId, u.Login FROM ShopUser u WHERE u.Key = :key";
        Query q = em.createQuery(jpql);
        q.setParameter("key", key);
        return q;
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery
```text
SELECT u.UserId, u.Login FROM ShopUser u WHERE u.Key = :key
```

FILE: FindItemCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        String jpql = "SELECT i.ItemId, i.Code FROM ShopItem i";
        return em.createQuery(jpql);
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```text
SELECT i.ItemId, i.Code FROM ShopItem i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "SELECT c.Name, p.Nickname FROM ShopCustomer c JOIN c.Profile p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```text
SELECT c.Name, p.Nickname FROM ShopCustomer c JOIN c.Profile p
```

REPORT:
```json
{
  "model": "Claude (Anthropic large language model; exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entities use field access with field names equal to the C# property names (PascalCase), so the JPQL attribute paths equal the HQL paths (u.Key, c.Profile, p.Version); getters and setters follow the JavaBeans names (getKey, getProfile, ...).",
    "Entity names default to the simple class names (ShopCustomer, ShopProfile, ShopProduct, ShopUser, ShopItem), which the HQL uses unchanged.",
    "The table ShopUser maps to the table User and the column Key is quoted with double quotes, the delimiter that SQL Server accepts when QUOTED_IDENTIFIER is ON (the default for the JDBC driver). This is the counterpart of the backtick quoting in the HBM file.",
    "ShopProduct.Version (NHibernate version of type BinaryBlob, generated always, rowversion-like) is mapped as a plain byte[] column with insertable and updatable false instead of @Version, because EclipseLink version locking is not designed for byte[] versions. The database generates the value; the entity gets no optimistic locking, which the queries do not need.",
    "ShopProfile uses a shared primary key: its CustomerId is both the identifier and the foreign key to ShopCustomers, mapped with @OneToOne(optional = false), @MapsId and @JoinColumn, which corresponds to the constrained one-to-one with the foreign generator.",
    "ShopCustomer.Profile is the inverse side of the one-to-one (mappedBy = Customer), as the non-constrained one-to-one in the HBM file.",
    "The char(6) column Code is mapped as a String with length 6; the values are read as the database returns them, padded as SQL Server pads char values, which NHibernate also reads without trimming.",
    "The nullable and length attributes only describe the schema; nothing is created or altered, and they do not change the rows read.",
    "Each query method returns javax-free jakarta.persistence.Query, since every query is a projection; the parameter key of FindUserByKey is bound with setParameter(\"key\", key).",
    "The JPQL text is embedded as a string literal in each Java query file and is identical to the matching .jpql file.",
    "The inner join of FindNicknames (JOIN c.Profile p) gives the same rows as the HQL join c.Profile p.",
    "The HQL has no order by, so row order is not defined by either side; rows are assumed to be compared as multisets, or in the order the database returns them.",
    "The JPQL keyword KEY is used as a path segment in u.Key; it is assumed that EclipseLink's JPQL parser accepts it after a dot.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "The schema placeholder {{schema}} is written as the schema of every table annotation.",
    "No persistence.xml, configuration or connection string is produced, as required."
  ]
}
```