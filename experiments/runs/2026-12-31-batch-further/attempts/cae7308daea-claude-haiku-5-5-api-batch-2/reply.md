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
    @JoinColumn(name = "CustomerId", nullable = false)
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

    @Column(name = "Name", nullable = false, length = 100)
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
    @Column(name = "ItemId", nullable = false)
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
        return em.createQuery("SELECT p.ProductId, p.Version FROM ShopProduct p");
    }
}
```
FILE: FindProductVersions.jpql | JpqlQuery
```jpql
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
```jpql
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
```jpql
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
```jpql
SELECT c.Name, p.Nickname FROM ShopCustomer c JOIN c.Profile p
```
REPORT:
```json
{
  "model": "Claude (Anthropic), version not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity names are the default unqualified class names, so JPQL uses ShopCustomer, ShopProfile, ShopProduct, ShopUser and ShopItem.",
    "Java field names keep the PascalCase names of the C# properties; accessors follow the JavaBeans pattern.",
    "ShopCustomer.Profile is the inverse side of a one-to-one (mappedBy Customer); ShopProfile owns the foreign key, which is also its primary key, through @Id with @MapsId on Customer.",
    "ShopProduct.Version is mapped as a plain byte[] column with insertable and updatable false, not as @Version, because the documentation describes only numeric or Timestamp version types; the ROWVERSION value is generated by the database.",
    "The table User and the column Key are T-SQL reserved words and are written as delimited identifiers (\"User\", \"Key\") so that EclipseLink quotes them.",
    "The NHibernate join c.Profile p is an inner join, mapped to JPQL JOIN, which is also an inner join.",
    "Every query method returns a Query with its parameters set and does not run it, so each row is an Object[] in select-list order.",
    "The JPQL file of each query has the name of its .hql file, and the Java method embeds the same JPQL text.",
    "CHAR(6) Code is mapped as String with length 6, so SQL Server returns the padded value as NHibernate's AnsiString mapping does.",
    "UNRESOLVED: the last check reported FindItemCodes as differing from the source rows, while FindProductVersions, FindUserByKey and FindNicknames agreed; the entity mapping compiled and was accepted. Three variants of FindItemCodes were checked and all differed: the plain projection, a projection with TRIM(TRAILING FROM i.Code), and a projection with ORDER BY i.ItemId. The plain projection is kept here as the most faithful translation. The cause was not identified; the likeliest candidates are how EclipseLink or the driver returns the CHAR(6) value, or a difference in row order.",
    "No web search, file access or other tool was used; the documentation search was used only to look up mapping and version annotations."
  ]
}
```