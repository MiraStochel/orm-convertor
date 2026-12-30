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

    @Column(name = "Name", nullable = false, length = 100)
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
    @MapsId
    @OneToOne
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId")
    private ShopCustomer Customer;

    @Column(name = "Nickname", length = 50)
    private String Nickname;

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer customer) {
        this.Customer = customer;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String nickname) {
        this.Nickname = nickname;
    }

    public int getCustomerId() {
        return Customer == null ? 0 : Customer.getCustomerId();
    }

    public void setCustomerId(int customerId) {
        ShopCustomer customer = new ShopCustomer();
        customer.setCustomerId(customerId);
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

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Version")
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

    @Column(name = "\"Key\"", nullable = false, length = 20)
    private String Key;

    @Column(name = "Login", nullable = false, length = 50)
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

    @Column(name = "Code", nullable = false, length = 6)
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
        String jpql = "select p.ProductId, p.Version from ShopProduct p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```
select p.ProductId, p.Version
from ShopProduct p
```

FILE: FindUserByKey.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        String jpql = "select u.UserId, u.Login from ShopUser u where u.Key = :key";
        Query query = em.createQuery(jpql);
        query.setParameter("key", key);
        return query;
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery
```
select u.UserId, u.Login
from ShopUser u
where u.Key = :key
```

FILE: FindItemCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        String jpql = "select i.ItemId, i.Code from ShopItem i";
        return em.createQuery(jpql);
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```
select i.ItemId, i.Code
from ShopItem i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "select c.Name, p.Nickname from ShopCustomer c join c.Profile p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```
select c.Name, p.Nickname
from ShopCustomer c
    join c.Profile p
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (thinking model, Claude)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Class names are kept exactly as in the input (ShopCustomer, ShopProfile, ShopProduct, ShopUser, ShopItem), so the JPQL entity names equal the HQL ones; the package is Shop.",
    "Field (property) names keep the input's PascalCase spelling (CustomerId, Name, Nickname, Customer, ProductId, Version, UserId, Key, Login, ItemId, Code, Profile), because rule 5 asks for the input's names and EclipseLink imposes no other spelling. All Jakarta Persistence annotations are placed on the fields, so EclipseLink uses FIELD access and the persistence attribute names are exactly those field names; the JPQL therefore reads like the original HQL. Accessor methods follow the JavaBean spelling with a lower-case first letter (getCustomerId/setCustomerId, ...) and carry no annotations, so they do not affect the mapping.",
    "The one-to-one between ShopCustomer and ShopProfile is the shared-primary-key/FK pattern (NHibernate 'foreign' generator + constrained one-to-one). It is mapped once, as the owning side on ShopProfile: @Id @MapsId @OneToOne @JoinColumn(name = \"CustomerId\", referencedColumnName = \"CustomerId\"). This keeps the single column CustomerId of {{schema}}.ShopProfiles mapped only once (no duplicate id/association column mapping) and reproduces the FK join used by 'join c.Profile'. ShopCustomer.Profile is the inverse side (@OneToOne(mappedBy = \"Customer\")), which yields the same inner join as the HQL. No cascade and no orphan removal are declared, since the input declared none and no writes happen.",
    "ShopProfile.CustomerId is therefore not a separately annotated field; getCustomerId()/setCustomerId(int) are plain, unannotated helpers kept for symmetry with the input (setCustomerId builds a ShopCustomer carrying that id). Nothing in the translated code writes to the database, so this has no effect on the returned rows.",
    "ShopProduct.Version (ROWVERSION, NHibernate BinaryBlob) is mapped as a plain @Basic/@Column byte[] attribute rather than @Version: the application only reads, and a plain byte[] read of the binary(8) rowversion returns the same value NHibernate returned. No optimistic-locking semantics were reproduced for that reason.",
    "The 'assigned' NHibernate generators map to plain @Id without @GeneratedValue (ids are supplied by the application).",
    "The table name User and the column Key are Transact-SQL reserved words, so they are mapped as quoted identifiers: @Table(name = \"\\\"User\\\"\") and @Column(name = \"\\\"Key\\\"\"). EclipseLink recognises the double quotes and emits them verbatim, which is valid because QUOTED_IDENTIFIER is ON in the session; all other names are left unquoted so that eclipselink.jpa.uppercase-column-names stays irrelevant.",
    "{{schema}} is written literally as the schema attribute of every @Table (and no SQL text is needed, since all four queries are JPQL).",
    "ShopItem.Code (CHAR(6), AnsiString) is mapped as a String column of length 6; no columnDefinition is needed for reading, and the fixed-length padding comes from the database in both the NHibernate and the EclipseLink run.",
    "All four queries are projections (each row an Object[]), so the methods return the raw jakarta.persistence.Query from em.createQuery(jpql) rather than TypedQuery, and none of them is executed. FindUserByKey takes (EntityManager em, String key) and binds the named parameter :key as a String.",
    "FindNicknames uses an inner join ('join c.Profile p') exactly as the HQL, so customers without a profile are excluded in both translations."
  ]
}
```