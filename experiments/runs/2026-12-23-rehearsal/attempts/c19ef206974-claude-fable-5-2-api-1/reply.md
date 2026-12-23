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

    @MapsId
    @OneToOne(optional = false)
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

    // Database-generated row version (binary); read-only for the application.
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

    @Column(name = "Code", nullable = false, length = 6, columnDefinition = "char(6)")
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

    public static Query findProductVersions(EntityManager em) {
        Query query = em.createQuery("SELECT p.ProductId, p.Version FROM ShopProduct p");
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
        Query query = em.createQuery("SELECT i.ItemId, CAST(i.Code AS varchar(6)) FROM ShopItem i");
        return query;
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```
SELECT i.ItemId, CAST(i.Code AS varchar(6)) FROM ShopItem i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        Query query = em.createQuery("SELECT c.Name, p.Nickname FROM ShopCustomer c JOIN c.Profile p");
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
  "model": "Claude (Anthropic); exact version not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of NHibernate 5.7.0 and EclipseLink 5.0.0.",
    "Entity fields keep the PascalCase property names of the input (CustomerId, Name, Key, ...) and are mapped with field access, so the JPQL uses the same attribute names as the HQL. Getters and setters follow the Java bean convention.",
    "The reserved names User and Key are written as [User] and [Key] in @Table and @Column, the same T-SQL bracket quoting NHibernate emits. I assume EclipseLink passes these names through unchanged, giving {{schema}}.[User] and [Key]; JPA double-quote delimiting was not used because EclipseLink would then quote the schema as well.",
    "FindItemCodes: EclipseLink right-trims values of CHAR columns by default (shouldTrimStrings = true), and no customizer may be used to switch that off. NHibernate returns the char(6) value padded with trailing blanks. The JPQL therefore selects CAST(i.Code AS varchar(6)), which keeps the trailing blanks and is reported by the driver as VARCHAR, so it is not trimmed. I assume the EclipseLink CAST extension with a database type is accepted by EclipseLink 5.0.0.",
    "ShopProduct.Version is mapped as a plain read-only byte[] column (insertable = false, updatable = false), not with @Version, because JPA and EclipseLink do not accept byte[] as a version attribute. The queries only read it, as byte[] like NHibernate; optimistic locking on it is not reproduced.",
    "The shared-primary-key one-to-one is mapped with @MapsId and @JoinColumn(name = \"CustomerId\") on ShopProfile.Customer (NHibernate foreign generator, constrained = true) and @OneToOne(mappedBy = \"Customer\") on ShopCustomer.Profile. JOIN c.Profile p is an inner join on ShopProfiles.CustomerId = ShopCustomers.CustomerId, as in the HQL.",
    "u.Key, p.Version and the parameter :key are assumed to parse in EclipseLink's JPQL parser although KEY and VERSION are JPQL identifiers, because they appear only inside a path expression or as a named parameter.",
    "The string columns other than ShopItems.Code are assumed to be variable-length (varchar or nvarchar), as the mapping suggests. If any of them were CHAR or NCHAR, EclipseLink would trim trailing blanks there too.",
    "The key parameter is passed as a Java String; the driver sends it as nvarchar, as NHibernate does for its String type.",
    "No ORDER BY was added, because the HQL has none; the row order is as undefined as in the original.",
    "No native SQL query was needed, so there is no SqlQuery file."
  ]
}
```