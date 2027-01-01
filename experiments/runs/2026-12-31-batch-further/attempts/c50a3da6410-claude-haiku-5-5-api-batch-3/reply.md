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

    @MapsId
    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false)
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
        String sql = "SELECT ItemId, Code FROM [{{schema}}].[ShopItems]";
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindItemCodes.sql | SqlQuery
```sql
SELECT ItemId, Code FROM [{{schema}}].[ShopItems]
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
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The schema placeholder {{schema}} is written as the schema of every @Table annotation and of the table in the native SQL text.",
    "The table ShopUser maps to [User]; USER is a reserved word in SQL Server, so the name is delimited as \"User\", which is valid because QUOTED_IDENTIFIER is on.",
    "The column Key is delimited as \"Key\" in the mapping, as the NHibernate mapping does with backticks. The JPQL path u.Key is kept unchanged and relies on EclipseLink's JPQL parser accepting Key after the dot, since KEY is a JPQL keyword.",
    "ShopProfile keeps CustomerId as its @Id and maps Customer with @MapsId and @OneToOne, the derived-identity equivalent of NHibernate's foreign generator with constrained=true. The same column is mapped by both the id and the join column.",
    "ShopCustomer.Profile is the inverse side (mappedBy = \"Customer\"), as the NHibernate one-to-one without constrained=true.",
    "ShopProduct.Version is a rowversion generated by the database, so it is mapped read-only (insertable=false, updatable=false) as a byte[] without @Version.",
    "ShopItem.Code is CHAR(6). The check found that the JPQL projection of Code over ShopItem returned other rows than the HQL over the same data. The cause was not confirmed by the check, so FindItemCodes is changed to a native T-SQL query, SELECT ItemId, Code FROM [{{schema}}].[ShopItems], which returns the stored values of the CHAR(6) column through the driver, as the HQL's SQL does. The entity mapping of ShopItem is kept unchanged.",
    "FindItemCodes has no ORDER BY, as its HQL has none; its row order is that of the table scan, as in the HQL. The file FindItemCodes.sql carries the SQL text, and no FindItemCodes.jpql is written because the query is native.",
    "Integer keys are mapped as primitive int, matching the C# int properties.",
    "Property and field names are kept in PascalCase, as the input has them.",
    "Each JPQL query method returns Query (projection), with the JPQL text inline as a local string and the same text in the matching .jpql file; the parameter key is set on the Query before it is returned.",
    "The JPQL files are named after the query files (FindX.jpql), not after the lower-case method name, reading MethodName as the query name in PascalCase.",
    "FindNicknames uses JOIN (inner join), matching the HQL join, so customers without a profile produce no row."
  ]
}
```