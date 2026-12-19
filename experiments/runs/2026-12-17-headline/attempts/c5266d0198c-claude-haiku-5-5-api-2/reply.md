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

    @Column(name = "Name", nullable = false, length = 100)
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

    @OneToOne(optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId")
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

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Version", insertable = false, updatable = false)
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
@Table(name = "[User]", schema = "{{schema}}")
public class ShopUser {

    @Id
    @Column(name = "UserId", nullable = false)
    private int UserId;

    @Column(name = "[Key]", nullable = false, length = 20)
    private String Key;

    @Column(name = "Login", nullable = false, length = 50)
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
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopItems", schema = "{{schema}}")
public class ShopItem {

    @Id
    @Column(name = "ItemId", nullable = false)
    private int ItemId;

    @Column(name = "Code", nullable = false, length = 6)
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

    private static final String JPQL = "SELECT p.ProductId, p.Version FROM ShopProduct p";

    public static Query findProductVersions(EntityManager em) {
        Query query = em.createQuery(JPQL);
        return query;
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

    private static final String JPQL = "SELECT u.UserId, u.Login FROM ShopUser u WHERE u.Key = :key";

    public static Query findUserByKey(EntityManager em, String key) {
        Query query = em.createQuery(JPQL);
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

    private static final String JPQL = "SELECT i.ItemId, i.Code FROM ShopItem i";

    public static Query findItemCodes(EntityManager em) {
        Query query = em.createQuery(JPQL);
        return query;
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

    private static final String JPQL = "SELECT c.Name, p.Nickname FROM ShopCustomer c JOIN c.Profile p";

    public static Query findNicknames(EntityManager em) {
        Query query = em.createQuery(JPQL);
        return query;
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
  "model": "Claude (Anthropic), exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Target is EclipseLink 5.0.0 with Jakarta Persistence annotations (jakarta.persistence); the code was not compiled or run.",
    "Each NHibernate class maps to a JPA entity with the same name; JPQL entity names equal the class names.",
    "ShopProfile is the owning side of the one-to-one: its CustomerId is both primary key and foreign key to ShopCustomers, mapped with @Id, @MapsId and @JoinColumn. ShopCustomer.Profile is the inverse side (mappedBy), since the NHibernate one-to-one there is not constrained and ShopCustomers has no profile column.",
    "Java field names keep the property names with their capitals (CustomerId, Key, Version, ...), because JPQL attribute names are case-sensitive and the input's property names must be kept.",
    "The table [User] and the column [Key] are written with T-SQL brackets inside the annotation names, so they are passed to SQL Server as delimited identifiers. This assumes EclipseLink does not add its own quoting to these names.",
    "The rowversion column Version is mapped as a read-only byte[] (insertable and updatable false) and not with @Version, because EclipseLink's version support for byte[] is not assumed; the value is returned as byte[] in the projection.",
    "ShopItem.Code is CHAR(6) and is mapped as String with length 6; SQL Server returns the padded value, as NHibernate does with AnsiString.",
    "The implicit HQL join c.Profile p is an inner join, translated to JPQL JOIN, which is also an inner join; customers without a profile are excluded in both.",
    "The HQL has no ORDER BY, so row order is whatever the database returns; the caller should compare row sets or ensure the same order.",
    "The attribute name Key in JPQL (u.Key) is assumed to be accepted by the EclipseLink JPQL parser after a dot; it was not renamed.",
    "Each query method returns the unexecuted javax-free jakarta Query (projection), sets its named parameter with setParameter, and takes EntityManager first, as the caller specifies.",
    "Primary keys are mapped as primitive int, matching the Int32 type of the input; the @OneToOne of ShopProfile.Customer is non-optional, following the non-nullable Customer property.",
    "The placeholder {{schema}} is written literally in every @Table annotation and is replaced before compilation.",
    "No persistence.xml, configuration or connection string was written, as required."
  ]
}
```