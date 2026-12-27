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

    @Column(name = "Name", length = 100, nullable = false)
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

    @Column(name = "[Key]", length = 20, nullable = false)
    private String Key;

    @Column(name = "Login", length = 50, nullable = false)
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

    @Column(name = "Code", length = 6, nullable = false, columnDefinition = "char(6)")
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
        String jpql = "SELECT p.ProductId, p.Version FROM ShopProduct p";
        return em.createQuery(jpql);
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
        String jpql = "SELECT u.UserId, u.Login FROM ShopUser u WHERE u.Key = :key";
        Query query = em.createQuery(jpql);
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
        String jpql = "SELECT i.ItemId, CONCAT(i.Code, '') FROM ShopItem i";
        return em.createQuery(jpql);
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```jpql
SELECT i.ItemId, CONCAT(i.Code, '') FROM ShopItem i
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
```jpql
SELECT c.Name, p.Nickname FROM ShopCustomer c JOIN c.Profile p
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the e-mail address of the user account; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, notes on handling downloaded files); it was ignored.",
    "The interface supplied the model name and model ID; they were used only to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of NHibernate 5.7 and EclipseLink 5.0 only.",
    "Entities use field access with the fields spelled exactly like the C# properties (CustomerId, Name, Key, ...), so that the JPQL attribute names equal the HQL property names; getters and setters follow the JavaBean spelling (getCustomerId/setCustomerId).",
    "The reserved T-SQL names User and Key are written as [User] and [Key] in @Table/@Column. EclipseLink passes names that are not wrapped in double quotes through unchanged, so the SQL reads {{schema}}.[User] and [Key]. JPA double-quote delimiting was avoided because EclipseLink would then delimit the schema as well (\"{{schema}}\"), which could break depending on what the placeholder is replaced with.",
    "FindItemCodes: EclipseLink right-trims values of CHAR/NCHAR result columns by default (DatabasePlatform.shouldTrimStrings = true), while NHibernate returns the char(6) value blank-padded to 6 characters. Without a session customizer this cannot be switched off, so the query selects CONCAT(i.Code, '') instead of i.Code. SQLServerPlatform renders this as (Code + ?), whose result column is (n)varchar, so the trailing blanks are kept and the value equals the one NHibernate returns. Code is declared not-null; the '+' operator would in any case keep NULL as NULL.",
    "A ShopItem loaded as an entity (not done by any of the given queries) would still have its Code right-trimmed by EclipseLink; this cannot be changed from the entity mapping alone under the given environment.",
    "ShopProduct.Version (NHibernate <version> of type BinaryBlob, generated=\"always\", presumably a SQL Server rowversion column) is mapped as a read-only basic byte[] attribute (insertable=false, updatable=false) and not as @Version, because Jakarta Persistence/EclipseLink do not support byte[] version attributes. Optimistic locking on this column is therefore not reproduced; the queries only read, and the column comes back as the same byte[].",
    "The one-to-one pair is mapped as a shared primary key association: ShopProfile.Customer is @OneToOne @MapsId on column CustomerId (equivalent of constrained=\"true\" with the foreign generator), ShopCustomer.Profile is @OneToOne(mappedBy = \"Customer\"). The JPQL inner join therefore joins ShopProfiles.CustomerId = ShopCustomers.CustomerId, like the HQL join.",
    "Fetch types are left at the JPA defaults (weaving is off, so lazy to-one would be reverted to eager anyway); the given queries are projections and load no entities.",
    "The String-typed columns other than ShopItems.Code are assumed to be nvarchar columns as the mapping (type String with a length) implies; if any were char/nchar, EclipseLink would right-trim their values.",
    "The :key parameter is a java.lang.String bound through setString; with sendStringParametersAsUnicode=true it is sent as nvarchar, as NHibernate sends its String parameter.",
    "No ORDER BY was added, because the HQL has none; row order is whatever the server returns in both cases.",
    "All queries return jakarta.persistence.Query (projections, rows are Object[] in select-list order); the assigned generators are expressed by plain @Id without @GeneratedValue."
  ]
}
```