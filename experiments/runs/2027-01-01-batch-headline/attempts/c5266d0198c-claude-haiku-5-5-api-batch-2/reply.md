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

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int customerId) { this.CustomerId = customerId; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }

    public ShopProfile getProfile() { return Profile; }
    public void setProfile(ShopProfile profile) { this.Profile = profile; }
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

    public int getCustomerId() { return CustomerId; }
    public void setCustomerId(int customerId) { this.CustomerId = customerId; }

    public String getNickname() { return Nickname; }
    public void setNickname(String nickname) { this.Nickname = nickname; }

    public ShopCustomer getCustomer() { return Customer; }
    public void setCustomer(ShopCustomer customer) { this.Customer = customer; }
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

    public int getProductId() { return ProductId; }
    public void setProductId(int productId) { this.ProductId = productId; }

    public String getName() { return Name; }
    public void setName(String name) { this.Name = name; }

    public byte[] getVersion() { return Version; }
    public void setVersion(byte[] version) { this.Version = version; }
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

    public int getUserId() { return UserId; }
    public void setUserId(int userId) { this.UserId = userId; }

    public String getKey() { return Key; }
    public void setKey(String key) { this.Key = key; }

    public String getLogin() { return Login; }
    public void setLogin(String login) { this.Login = login; }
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

    public int getItemId() { return ItemId; }
    public void setItemId(int itemId) { this.ItemId = itemId; }

    public String getCode() { return Code; }
    public void setCode(String code) { this.Code = code; }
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
        return em.createQuery("SELECT i.ItemId, i.Code FROM ShopItem i");
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```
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
```
SELECT c.Name, p.Nickname FROM ShopCustomer c JOIN c.Profile p
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity field names keep the input property names (CustomerId, Name, Key, Login, ...) so that the JPQL attribute paths match them; getters and setters are named after them (getKey, setKey, ...).",
    "ShopCustomer.Profile is the inverse side of the one-to-one (mappedBy = \"Customer\"); ShopProfile.Customer owns the join column CustomerId, with @MapsId on the basic @Id CustomerId, which mirrors NHibernate's foreign id generator with constrained=\"true\".",
    "ShopProduct.Version (SQL Server ROWVERSION) is mapped as a read-only byte[] column (insertable = false, updatable = false) and not as a JPA @Version, because the database generates it and the queries only read it; NHibernate's optimistic locking is not reproduced.",
    "The table name User is a reserved word in T-SQL and the column name Key is a reserved word too; both are delimited with double quotes in the annotations, which EclipseLink prints with the SQL Server delimiters [ ] for the SQLServer target database.",
    "The JPQL attribute path u.Key is used unquoted; I assume the EclipseLink JPQL parser accepts Key after the dot, since it is a path attribute name and not a keyword in that position.",
    "The inner join of the HQL (join c.Profile p) is kept as JOIN in JPQL, so customers without a profile are excluded as in NHibernate.",
    "CHAR(6) column ShopItems.Code is mapped as a String of length 6; the database returns it space-padded, as NHibernate does for this column type, so no trimming is applied.",
    "The JPQL text is inlined as a string constant in each query class; the .jpql files carry the same text.",
    "Projection queries return the raw jakarta.persistence.Query, whose getResultList yields Object[] rows in select-list order.",
    "Parameter binding uses the name of the HQL parameter (key) with setParameter; the method takes a String key.",
    "The mapping uses the default EclipseLink access by field (annotations on fields) and the default no-argument constructors of the entity classes.",
    "Schema {{schema}} is written in every @Table annotation as required; no native SQL is used, so no SqlQuery file is produced."
  ]
}
```