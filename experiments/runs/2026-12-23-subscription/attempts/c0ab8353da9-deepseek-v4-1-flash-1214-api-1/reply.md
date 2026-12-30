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
    @Column(name = "CustomerId", nullable = false)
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
    @Column(name = "ProductId", nullable = false)
    private Integer ProductId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Version", nullable = false, insertable = false, updatable = false, columnDefinition = "rowversion")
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
    @Column(name = "UserId", nullable = false)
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
    @Column(name = "ItemId", nullable = false)
    private Integer ItemId;

    @Column(name = "Code", nullable = false, length = 6, columnDefinition = "char(6)")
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
                "select p.ProductId, p.Version "
                + "from ShopProduct p");
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```jpql
select p.ProductId, p.Version
from ShopProduct p
```

FILE: FindUserByKeyQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindUserByKeyQuery {

    public static Query findUserByKey(EntityManager em, String key) {
        return em.createQuery(
                "select u.UserId, u.Login "
                + "from ShopUser u "
                + "where u.Key = :key")
                .setParameter("key", key);
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery
```jpql
select u.UserId, u.Login
from ShopUser u
where u.Key = :key
```

FILE: FindItemCodesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindItemCodesQuery {

    public static Query findItemCodes(EntityManager em) {
        return em.createQuery(
                "select i.ItemId, i.Code "
                + "from ShopItem i");
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```jpql
select i.ItemId, i.Code
from ShopItem i
```

FILE: FindNicknamesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindNicknamesQuery {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery(
                "select c.Name, p.Nickname "
                + "from ShopCustomer c "
                + "join c.Profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.Name, p.Nickname
from ShopCustomer c
join c.Profile p
```

REPORT:

```json
{
  "model": "OpenAI API assistant (exact model version not provided by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Query wrapper files are named with the suffix Query and their classes match those file names; the JPQL files and method names use the HQL query names without that suffix.",
    "The shared primary key between ShopCustomer and ShopProfile is mapped with @MapsId on ShopProfile.Customer and mappedBy = \"Customer\" on ShopCustomer.Profile.",
    "ShopProduct.Version is mapped as a read-only byte[] basic attribute generated by the database, rather than as a JPA @Version property, because only reads are performed and byte[] is not a portable JPA version type.",
    "The reserved SQL Server identifiers User and Key are delimited in the mapping annotations using JPA double-quoted identifier syntax.",
    "ShopItem.Code uses columnDefinition = \"char(6)\" to preserve the fixed-length CHAR mapping."
  ]
}
```