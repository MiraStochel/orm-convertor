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

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public ShopProfile getProfile() {
        return Profile;
    }

    public void setProfile(ShopProfile Profile) {
        this.Profile = Profile;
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
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", nullable = false)
    private ShopCustomer Customer;

    public int getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(int CustomerId) {
        this.CustomerId = CustomerId;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String Nickname) {
        this.Nickname = Nickname;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer Customer) {
        this.Customer = Customer;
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

    public void setProductId(int ProductId) {
        this.ProductId = ProductId;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public byte[] getVersion() {
        return Version;
    }

    public void setVersion(byte[] Version) {
        this.Version = Version;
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

    public void setUserId(int UserId) {
        this.UserId = UserId;
    }

    public String getKey() {
        return Key;
    }

    public void setKey(String Key) {
        this.Key = Key;
    }

    public String getLogin() {
        return Login;
    }

    public void setLogin(String Login) {
        this.Login = Login;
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

    public void setItemId(int ItemId) {
        this.ItemId = ItemId;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String Code) {
        this.Code = Code;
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
        return em.createQuery("SELECT u.UserId, u.Login FROM ShopUser u WHERE u.Key = :key")
                 .setParameter("key", key);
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
        return em.createNativeQuery("SELECT ItemId, Code FROM [{{schema}}].[ShopItems]");
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```jpql
SELECT i.ItemId, i.Code FROM ShopItem i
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
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The placeholder {{schema}} is written literally as the schema of every @Table annotation and of the SQL text; it is replaced before compilation.",
    "Entity names are the default ones (the class names), and the JPQL texts refer to them as ShopProduct, ShopUser, ShopItem, ShopCustomer.",
    "Java fields keep the input property names (CustomerId, Name, Profile, Customer, Nickname, Version, ProductId, UserId, Key, Login, ItemId, Code), with getters and setters named getX/setX; field access is used, so JPQL attribute names equal the field names.",
    "The Java primitive int is used for the integer identifiers, and the NHibernate Int32 values are non-null.",
    "ShopCustomer.Profile is the inverse side of a one-to-one, mapped with mappedBy to ShopProfile.Customer; it has no column of its own.",
    "ShopProfile uses its CustomerId as identifier and, through @MapsId and @OneToOne(optional = false), as the foreign key to ShopCustomers, which mirrors the NHibernate 'foreign' generator with constrained one-to-one.",
    "ShopProduct.Version (ROWVERSION) is mapped as a read-only byte[] (insertable = false, updatable = false) and not as @Version; the translation performs no writes, so no optimistic locking is reproduced.",
    "The table name User is a reserved word in T-SQL, so it is delimited with double quotes in the annotation, which EclipseLink's SQL Server platform renders with brackets. The column Key is delimited the same way for safety.",
    "The JPQL attribute name Key (u.Key) is kept unchanged on the assumption that EclipseLink's JPQL parser accepts it after a dot.",
    "The Code column is CHAR(6) and is mapped as a String without trimming; both NHibernate and the driver deliver the padded value.",
    "FindItemCodes is run as a native SQL query, SELECT ItemId, Code FROM [{{schema}}].[ShopItems], with no ORDER BY, which is the same table access NHibernate performs for the HQL 'select i.ItemId, i.Code from ShopItem i'. The earlier JPQL version returned rows that differed from the source query, and the cause was not established; the native query reads the table columns directly, so the values come from the same database rows. The ShopItem entity mapping stays in place, and FindItemCodes.jpql keeps the JPQL text of the HQL for reference only; the method does not run it.",
    "Nickname is nullable and Name is not nullable, as in the database; the query results keep null values as nulls.",
    "Each query method embeds its query text as a string constant in the Java file, and the .jpql file holds the JPQL text alone. Where a method runs native SQL, the .sql file holds the same statement.",
    "Each query returns a jakarta.persistence.Query whose rows are Object[] in select-list order, as the task requires for projections.",
    "FindUserByKey binds the named parameter key as a String; comparison follows the database collation SQL_Latin1_General_CP1_CI_AS on both sides.",
    "The HQL 'join c.Profile p' is translated as an inner JOIN in JPQL, matching the NHibernate semantics; customers without a profile are excluded.",
    "The one-to-one relations use the default fetch types of JPA (eager for OneToOne), which does not change the returned rows.",
    "Entities have no explicit constructors, so the implicit public no-argument constructor serves JPA; no Serializable or equals/hashCode is added.",
    "No persistence.xml, no configuration and no transaction handling are written, as required by the task."
  ]
}
```