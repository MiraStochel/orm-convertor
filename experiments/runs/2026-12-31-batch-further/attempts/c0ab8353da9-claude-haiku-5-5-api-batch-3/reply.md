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

    @MapsId
    @OneToOne(optional = false)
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

    @Column(name = "Version", nullable = false, insertable = false, updatable = false)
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
  "model": "Claude (Anthropic); the exact version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity names are the class names (ShopCustomer, ShopProfile, ShopProduct, ShopUser, ShopItem), so the JPQL uses them directly, as the NHibernate HQL does.",
    "Each HQL file becomes one query file named after the file (FindProductVersions, FindUserByKey, FindItemCodes, FindNicknames), with a .jpql file beside it; the method is the file name with a lower-case first letter.",
    "ShopUser maps the table `User` as the delimited name \"User\" and the column `Key` as the delimited name \"Key\", because USER and KEY are reserved words in T-SQL. This assumes EclipseLink's SQL Server platform wraps delimited names in its own delimiters when the name carries double quotes.",
    "The JPQL attribute u.Key is kept as in the input. If the EclipseLink JPQL parser rejected Key after the dot, the attribute name would have to change; no alternative spelling was applied.",
    "ShopCustomer.Profile is the inverse side of the one-to-one (no column in ShopCustomers) and is mapped with @OneToOne(mappedBy = \"Customer\").",
    "ShopProfile's primary key is derived from its Customer relation (NHibernate generator 'foreign'), mapped with @Id on CustomerId plus @MapsId and @OneToOne on Customer with @JoinColumn CustomerId.",
    "ShopProduct.Version is a ROWVERSION column; it is mapped as a read-only byte[] column (insertable = false, updatable = false) and not as @Version, since EclipseLink's version locking does not take byte[] values. Values read back are the stored bytes, as in NHibernate.",
    "ShopItem.Code is CHAR(6) and is mapped as String with length 6; both sides return the stored padded value, so no trimming is applied.",
    "The join in FindNicknames is an inner join in both HQL (join c.Profile p) and JPQL, so customers without a profile are excluded in both.",
    "Projections are returned as Query whose rows are Object[] in select-list order; the parameter key is bound with setParameter before the query is returned, not run.",
    "Nullability and lengths of the mapped columns follow the NOT NULL constraints and the lengths of the input tables and mapping; int columns map to Integer.",
    "Entities use field access (annotations on fields) with getters and setters named after the fields, following the style of the worked example.",
    "The Java files are in package Shop because the input namespace is Shop; each file imports exactly the jakarta.persistence types it uses."
  ]
}
```