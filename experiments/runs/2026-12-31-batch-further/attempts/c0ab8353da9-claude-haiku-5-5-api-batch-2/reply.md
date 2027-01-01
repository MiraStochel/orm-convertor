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
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId")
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
    private String UserKey;

    @Column(name = "Login", nullable = false, length = 50)
    private String Login;

    public Integer getUserId() {
        return UserId;
    }

    public void setUserId(Integer value) {
        UserId = value;
    }

    public String getUserKey() {
        return UserKey;
    }

    public void setUserKey(String value) {
        UserKey = value;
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

FILE: FindProductVersionsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindProductVersionsQuery {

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

FILE: FindUserByKeyQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindUserByKeyQuery {

    public static Query findUserByKey(EntityManager em, String key) {
        Query query = em.createQuery(
                "select u.UserId, u.Login from ShopUser u where u.UserKey = :key");
        query.setParameter("key", key);
        return query;
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery
```jpql
select u.UserId, u.Login from ShopUser u where u.UserKey = :key
```

FILE: FindItemCodesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindItemCodesQuery {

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

FILE: FindNicknamesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindNicknamesQuery {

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
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Each .hql file maps to one query class named <Name>Query (file <Name>Query.java), a method named after the file with a lower-case first letter, and a JPQL file named after the method (<Name>.jpql), following the worked example.",
    "The HQL property Key of ShopUser is renamed to UserKey in the Java entity and in the JPQL, because Key is a reserved word of JPQL and EclipseLink may reject it as a path segment. The column stays Key, quoted as \"Key\" so that SQL Server receives [Key].",
    "The table User is a reserved word of T-SQL; it is written as the delimited name \"User\" (rendered by EclipseLink with the SQL Server delimiters, [User]) in the schema {{schema}}.",
    "ShopProduct.Version (ROWVERSION) is mapped as a plain byte[] column with insertable=false and updatable=false, not as @Version, since the database generates it and no query or write depends on optimistic locking. Its values are read as byte[] and compared as bytes.",
    "ShopProfile shares its primary key with ShopCustomer: CustomerId is the @Id and Customer is a non-null @OneToOne with @MapsId and @JoinColumn on the same column, the derived-identity form of the NHibernate foreign generator.",
    "ShopCustomer.Profile is the inverse side of the one-to-one (mappedBy = \"Customer\"), as the NHibernate mapping has it without constrained=\"true\".",
    "The HQL 'join c.Profile p' is an inner join; the JPQL 'join c.Profile p' is also an inner join, so rows without a profile are excluded in both.",
    "ShopItem.Code is CHAR(6) and is read as a String; SQL Server pads it to six characters in both NHibernate and EclipseLink, so the values compare equal.",
    "The integer keys and columns are mapped to java.lang.Integer, as in the worked example; the query methods return the raw Query, so each row is Object[] in select-list order.",
    "Entity classes carry only the annotations and accessors needed for the mapping; no equals/hashCode is added because no composite key exists in this input.",
    "Length attributes are given on the @Column annotations as documentation only; no DDL is generated by the caller."
  ]
}
```