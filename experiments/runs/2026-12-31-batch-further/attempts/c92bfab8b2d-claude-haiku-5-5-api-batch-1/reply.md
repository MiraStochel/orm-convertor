FILE: Shop/ShopCustomer.java | JavaEntity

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
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId",
                nullable = false, insertable = false, updatable = false)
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
        final String jpql = "SELECT p.ProductId, p.Version FROM ShopProduct p";
        return em.createQuery(jpql);
    }
}
```

FILE: findProductVersions.jpql | JpqlQuery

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
        final String sql = "SELECT u.[UserId], u.[Login] FROM [{{schema}}].[User] u WHERE u.[Key] = ?1";
        return em.createNativeQuery(sql).setParameter(1, key);
    }
}
```

FILE: findUserByKey.sql | SqlQuery

```sql
SELECT u.[UserId], u.[Login] FROM [{{schema}}].[User] u WHERE u.[Key] = ?1
```

FILE: FindItemCodes.java | JavaQuery

```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        final String jpql = "SELECT i.ItemId, i.Code FROM ShopItem i";
        return em.createQuery(jpql);
    }
}
```

FILE: findItemCodes.jpql | JpqlQuery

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
        final String jpql = "SELECT c.Name, p.Nickname FROM ShopCustomer c JOIN c.Profile p";
        return em.createQuery(jpql);
    }
}
```

FILE: findNicknames.jpql | JpqlQuery

```text
SELECT c.Name, p.Nickname FROM ShopCustomer c JOIN c.Profile p
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Shop.hbm.xml is not translated to a file of its own; its mappings are expressed as jakarta.persistence annotations in the entity classes, so no file of that name is in the answer.",
    "Each class of Shop.cs becomes one entity file, named after the class, in package Shop; property names are kept as in the input (CustomerId, Name, Key, ...), with getters and setters.",
    "ShopCustomer.Profile is the inverse side of a one-to-one (mappedBy = Customer); ShopProfile.Customer is the owning side, joined on CustomerId with insertable and updatable false, because CustomerId is the assigned primary key of ShopProfile.",
    "ShopProduct.Version is a ROWVERSION column; it is mapped as a read-only byte[] (insertable and updatable false) and not as @Version, since the database generates it and EclipseLink version locking is not needed for these projections.",
    "The table 'User' and the column 'Key' are reserved words of T-SQL and are delimited in the annotations with double quotes, which EclipseLink renders with the delimiters of SQL Server.",
    "The HQL property 'Key' is a reserved identifier of JPQL (KEY), so FindUserByKey is translated as native SQL (em.createNativeQuery) with bracketed identifiers and the positional parameter ?1 bound to key; that query therefore has a SqlQuery file (findUserByKey.sql) and no JpqlQuery file.",
    "The other three queries are JPQL. Their projections are returned as Query with em.createQuery(jpql), and each row is an Object[] in the order of the select list.",
    "The JpqlQuery file names follow the method names (findProductVersions.jpql, findItemCodes.jpql, findNicknames.jpql), since 'MethodName.jpql' was read as the method name.",
    "The join in FindNicknames is an inner join, as in the HQL 'join c.Profile p'; no ORDER BY is added, as the HQL has none.",
    "The CHAR(6) column Code is mapped as String with length 6; both NHibernate and EclipseLink return the padded value.",
    "The identifiers are assigned by the application, so no @GeneratedValue is used for any entity.",
    "The schema is written as {{schema}} in the table annotations and in the native SQL text, in brackets, as the rules require.",
    "The translation was not compiled or run; the correctness of the EclipseLink behaviour noted above (delimited identifiers, positional native parameters, read-only join column) rests on my knowledge of EclipseLink 5.0.0 and was not checked."
  ]
}
```