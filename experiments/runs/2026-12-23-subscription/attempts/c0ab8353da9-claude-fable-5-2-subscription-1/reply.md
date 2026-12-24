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
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Nickname", length = 50)
    private String Nickname;

    @MapsId
    @OneToOne(optional = false, fetch = FetchType.LAZY)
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
    @Column(name = "ItemId")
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
        Query query = em.createQuery(
                "select u.UserId, u.Login "
                + "from ShopUser u "
                + "where u.Key = :key");
        query.setParameter("key", key);
        return query;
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
                "select i.ItemId, cast(i.Code as varchar(6)) "
                + "from ShopItem i");
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```jpql
select i.ItemId, cast(i.Code as varchar(6))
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
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, to fill the 'model' field of this report."
  ],
  "assumptions": [
    "Query classes follow the naming of the worked example: class and file <QueryName>Query (e.g. FindItemCodesQuery.java), static method named after the .hql file with a lower-case first letter (findItemCodes), JPQL text in <QueryName>.jpql.",
    "ShopItem.Code is CHAR(6): NHibernate returns the value blank-padded to 6 characters, while EclipseLink by default right-trims values whose JDBC type is CHAR (DatabasePlatform.shouldTrimStrings = true), and that cannot be switched off without a session customizer. FindItemCodes therefore selects cast(i.Code as varchar(6)), which keeps the trailing blanks and returns the same string as NHibernate.",
    "When a ShopItem entity itself is loaded, EclipseLink will still deliver Code right-trimmed; this cannot be changed from the mapping alone and does not affect the given queries.",
    "ShopProduct.Version is a SQL Server ROWVERSION mapped by NHibernate as a byte[] version. Jakarta Persistence / EclipseLink @Version does not support byte[], so the column is mapped as a read-only byte[] basic attribute (insertable = false, updatable = false) without @Lob. The projection returns the same 8 bytes; optimistic locking on this column is not reproduced, and the value is not refreshed automatically after a write.",
    "The table User and the column Key are reserved words in T-SQL; they are mapped as delimited identifiers (\"User\", \"Key\"), which EclipseLink emits in quotes and which is valid because QUOTED_IDENTIFIER is on. EclipseLink then also delimits the schema qualifier of that table, which assumes the real schema name is a plain single identifier.",
    "The JPQL named parameter :key and the path u.Key are kept as in the input; EclipseLink's parser is assumed to accept them although KEY is a JPQL identifier (the whole words ':key' and 'u.Key' are parsed as an input parameter and a state field path).",
    "The primary-key one-to-one association is mapped as ShopProfile.Customer with @MapsId and @JoinColumn(CustomerId) (the equivalent of the 'foreign' generator with constrained=true) and ShopCustomer.Profile as its inverse side (mappedBy). FetchType.LAZY on ShopProfile.Customer mirrors the NHibernate proxy default; with weaving disabled EclipseLink reverts it to eager loading, which does not change query results.",
    "FindNicknames keeps the inner join, so customers without a profile are omitted, as in the HQL.",
    "No ORDER BY was added to any query, as the HQL has none; row order is whatever the server returns.",
    "The string parameter key is bound as Unicode (nvarchar) through the driver default, matching NHibernate's String type; AnsiString binding for ShopItem.Code is not relevant because no query takes a parameter for it.",
    "Integer ids are mapped as java.lang.Integer and are assumed to be compared by value with the .NET Int32 values."
  ]
}
```