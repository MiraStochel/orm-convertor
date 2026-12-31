FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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

    @OneToOne(mappedBy = "Customer", fetch = FetchType.LAZY)
    private ShopProfile Profile;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        CustomerId = customerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public ShopProfile getProfile() {
        return Profile;
    }

    public void setProfile(ShopProfile profile) {
        Profile = profile;
    }
}
```

FILE: ShopProfile.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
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

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CustomerId", nullable = false)
    @MapsId
    private ShopCustomer Customer;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int customerId) {
        CustomerId = customerId;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String nickname) {
        Nickname = nickname;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer customer) {
        Customer = customer;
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

    @Column(name = "Version", nullable = false, insertable = false, updatable = false, columnDefinition = "rowversion")
    private byte[] Version;

    public int getProductId() {
        return ProductId;
    }

    public void setProductId(int productId) {
        ProductId = productId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String name) {
        Name = name;
    }

    public byte[] getVersion() {
        return Version;
    }

    public void setVersion(byte[] version) {
        Version = version;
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
        UserId = userId;
    }

    public String getKey() {
        return Key;
    }

    public void setKey(String key) {
        Key = key;
    }

    public String getLogin() {
        return Login;
    }

    public void setLogin(String login) {
        Login = login;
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

    public int getItemId() {
        return ItemId;
    }

    public void setItemId(int itemId) {
        ItemId = itemId;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String code) {
        Code = code;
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
        return em.createNativeQuery(
            "SELECT p.[ProductId], p.[Version] FROM [{{schema}}].[ShopProducts] p"
        );
    }
}
```

FILE: FindProductVersions.sql | SqlQuery
```sql
SELECT p.[ProductId], p.[Version] FROM [{{schema}}].[ShopProducts] p
```

FILE: FindUserByKey.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        Query query = em.createNativeQuery(
            "SELECT u.[UserId], u.[Login] FROM [{{schema}}].[User] u WHERE u.[Key] = ?"
        );
        query.setParameter(1, key);
        return query;
    }
}
```

FILE: FindUserByKey.sql | SqlQuery
```sql
SELECT u.[UserId], u.[Login] FROM [{{schema}}].[User] u WHERE u.[Key] = ?
```

FILE: FindItemCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        return em.createNativeQuery(
            "SELECT i.[ItemId], i.[Code] FROM [{{schema}}].[ShopItems] i"
        );
    }
}
```

FILE: FindItemCodes.sql | SqlQuery
```sql
SELECT i.[ItemId], i.[Code] FROM [{{schema}}].[ShopItems] i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        return em.createNativeQuery(
            "SELECT c.[Name], p.[Nickname] FROM [{{schema}}].[ShopCustomers] c INNER JOIN [{{schema}}].[ShopProfiles] p ON c.[CustomerId] = p.[CustomerId]"
        );
    }
}
```

FILE: FindNicknames.sql | SqlQuery
```sql
SELECT c.[Name], p.[Nickname] FROM [{{schema}}].[ShopCustomers] c INNER JOIN [{{schema}}].[ShopProfiles] p ON c.[CustomerId] = p.[CustomerId]
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All four queries are expressed as native T-SQL through EntityManager.createNativeQuery so that SQL Server rowversion, CHAR(6), reserved identifiers, and the shared-primary-key join are returned without JPQL or provider interpretation differences.",
    "The reserved identifiers User and Key are quoted in entity mappings with JPA double-quote syntax and in native SQL with T-SQL brackets.",
    "ShopProfile.Customer is treated as the owning shared-primary-key association using @MapsId and @JoinColumn, with ShopCustomer.Profile as the inverse side.",
    "ShopProduct.Version is mapped as a read-only byte[] basic column with columnDefinition rowversion rather than as an optimistic-lock version property, because the translated code performs queries only and EclipseLink's portable @Version types do not include byte[].",
    "The native query parameter for FindUserByKey is positional and is bound with setParameter(1, key).",
    "A native query with two selected columns is assumed to return Object[] rows through JPA/EclipseLink, matching the HQL projection shape."
  ]
}
```