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
    private Integer CustomerId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @OneToOne(mappedBy = "Customer")
    private ShopProfile Profile;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public ShopProfile getProfile() {
        return Profile;
    }

    public void setProfile(ShopProfile value) {
        Profile = value;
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
    private Integer CustomerId;

    @Column(name = "Nickname", length = 50)
    private String Nickname;

    @OneToOne(optional = false)
    @MapsId
    @JoinColumn(name = "CustomerId", nullable = false)
    private ShopCustomer Customer;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        CustomerId = value;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String value) {
        Nickname = value;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer value) {
        Customer = value;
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
    private Integer ProductId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Version", insertable = false, updatable = false)
    private byte[] Version;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
        ProductId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        Name = value;
    }

    public byte[] getVersion() {
        return Version;
    }

    public void setVersion(byte[] value) {
        Version = value;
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
    private Integer UserId;

    @Column(name = "\"Key\"", nullable = false, length = 20)
    private String Key;

    @Column(name = "Login", nullable = false, length = 50)
    private String Login;

    public Integer getUserId() {
        return UserId;
    }

    public void setUserId(Integer value) {
        UserId = value;
    }

    public String getKey() {
        return Key;
    }

    public void setKey(String value) {
        Key = value;
    }

    public String getLogin() {
        return Login;
    }

    public void setLogin(String value) {
        Login = value;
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
    private Integer ItemId;

    @Column(name = "Code", nullable = false, length = 6)
    private String Code;

    public Integer getItemId() {
        return ItemId;
    }

    public void setItemId(Integer value) {
        ItemId = value;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        Code = value;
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
        return em.createQuery(
                "select p.ProductId, p.Version from ShopProduct p");
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```jpql
select p.ProductId, p.Version from ShopProduct p
```

FILE: FindUserByKey.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        Query query = em.createQuery(
                "select u.UserId, u.Login from ShopUser u where u.Key = :key");
        query.setParameter("key", key);
        return query;
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery
```jpql
select u.UserId, u.Login from ShopUser u where u.Key = :key
```

FILE: FindItemCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        return em.createQuery(
                "select i.ItemId, i.Code from ShopItem i");
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```jpql
select i.ItemId, i.Code from ShopItem i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery(
                "select c.Name, p.Nickname from ShopCustomer c join c.Profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.Name, p.Nickname from ShopCustomer c join c.Profile p
```

REPORT:

```json
{
  "model": "Claude, a large language model made by Anthropic (exact version not stated in this context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Query files and JPQL files are named after the HQL file names (FindProductVersions, FindUserByKey, FindItemCodes, FindNicknames); the target methods are the same names with a lower-case first letter; each method returns Query and sets every named parameter.",
    "Entity class names, property names and query parameter names are kept as in the input; entity names in JPQL are the default class names (ShopCustomer, ShopProfile, ShopProduct, ShopUser, ShopItem).",
    "The namespace Shop becomes package Shop in every file.",
    "The table [User] is mapped as \"User\" with EclipseLink delimiters; the column [Key] is mapped as \"Key\" with delimiters. The environment has QUOTED_IDENTIFIER on, so the delimiter is valid T-SQL. The Java field name Key is kept, and the JPQL path u.Key is assumed to parse, since KEY is only a reserved word of the JPQL map-key function and is not used here as an identification variable. This is the main risk of the translation.",
    "ShopProduct.Version (ROWVERSION, generated by the database) is mapped as a read-only byte[] column (insertable = false, updatable = false) and not as @Version, because the caller creates no schema and the version semantics do not affect the projected rows.",
    "ShopProfile shares its primary key with ShopCustomer: its CustomerId is the @Id and is also the join column of the @MapsId @OneToOne relation Customer; ShopCustomer.Profile is the inverse side (mappedBy = \"Customer\"). This matches the NHibernate foreign generator and constrained one-to-one.",
    "The HQL 'join c.Profile p' is an inner join, so the JPQL 'join c.Profile p' is the same inner join on ShopProfiles.CustomerId = ShopCustomers.CustomerId.",
    "ShopItem.Code is CHAR(6) mapped as a String of length 6 (the NHibernate AnsiString type is a varchar mapping in the SQL emitted by NHibernate, but both sides read the stored value unchanged, and CHAR(6) values are already six characters). No trimming is applied on either side.",
    "The id columns are mapped as Integer and the ROWVERSION as byte[]; projected values compare as Integer, String and byte[] element by element.",
    "The identity and assigned generators of the NHibernate mapping are reflected by @GeneratedValue only where the database generates the key; the input's ShopCustomer, ShopProduct, ShopUser and ShopItem keys are assigned, so they carry no generation strategy.",
    "Length attributes of the NHibernate mapping are carried over as length in @Column; they have no effect on the rows read.",
    "Placeholder {{schema}} is written as the schema of every table annotation; no persistence.xml, configuration or connection string is produced.",
    "The Java entity classes have the implicit public no-argument constructor required by EclipseLink; no equals or hashCode is written, because the input entities have no custom equality."
  ]
}
```