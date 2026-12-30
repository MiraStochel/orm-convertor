FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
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

    @OneToOne
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", insertable = false, updatable = false)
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

    @OneToOne(mappedBy = "Profile")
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
@Table(name = "User", schema = "{{schema}}")
public class ShopUser {

    @Id
    @Column(name = "UserId")
    private Integer UserId;

    @Column(name = "Key", nullable = false, length = 20)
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

    @Column(name = "Code", nullable = false, length = 6)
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
                "select p.ProductId, p.Version from ShopProduct p");
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```jpql
select p.ProductId, p.Version from ShopProduct p
```

FILE: FindUserByKeyQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindUserByKeyQuery {

    public static Query findUserByKey(EntityManager em, String key) {
        Query query = em.createNativeQuery(
                "select [UserId], [Login] from {{schema}}.[User] where [Key] = ?");
        query.setParameter(1, key);
        return query;
    }
}
```

FILE: FindUserByKey.sql | SqlQuery
```sql
select [UserId], [Login] from {{schema}}.[User] where [Key] = ?
```

FILE: FindItemCodesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindItemCodesQuery {

    public static Query findItemCodes(EntityManager em) {
        return em.createQuery(
                "select i.ItemId, i.Code from ShopItem i");
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```jpql
select i.ItemId, i.Code from ShopItem i
```

FILE: FindNicknamesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindNicknamesQuery {

    public static Query findNicknames(EntityManager em) {
        return em.createQuery(
                "select c.Name, p.Nickname from ShopCustomer c join c.Profile p");
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```jpql
select c.Name, p.Nickname from ShopCustomer c join c.Profile p
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All identifiers are assigned in the input (NHibernate generator class=\"assigned\"), so no @GeneratedValue is used; field access is chosen by putting @Id on the field, and JPQL paths use the field names exactly as in the input (Name, Nickname, Key, Login, Version, Code, ItemId, ProductId, CustomerId, Profile).",
    "The shared-primary-key one-to-one (NHibernate <one-to-one> with generator class=\"foreign\" and constrained=\"true\") is mapped as: ShopCustomer.Profile owns the association with @JoinColumn(name=\"CustomerId\", referencedColumnName=\"CustomerId\", insertable=false, updatable=false) over ShopProfiles.CustomerId, and ShopProfile.Customer is the inverse side (@OneToOne(mappedBy=\"Profile\")). No @MapsId was used, so the primary key of ShopProfiles is mapped exactly once; the read-only join column reproduces the NHibernate join and the FK.",
    "ShopProduct.Version (ROWVERSION, NHibernate BinaryBlob version, generated=\"always\") is mapped as a plain read-only byte[] column instead of @Version, because EclipseLink's support for a byte[] optimistic-lock attribute is not guaranteed and a wrong choice would break the whole persistence unit; no query writes, so the projection returns the same value either way.",
    "ShopItem.Code is CHAR(6) mapped as String with length = 6; the value returned (including any CHAR padding) is what the JDBC driver gives, the same as through NHibernate's AnsiString.",
    "User (table) and Key (column) are T-SQL reserved keywords, and the input escaped them. Because it cannot be relied on that EclipseLink quotes reserved words when generating JPQL, FindUserByKey is written as native SQL with explicit bracket quoting so the emitted SQL is exact; the parameter is bound positionally with a plain JDBC '?' marker and setParameter(1, key), the form that works whether or not the provider rewrites the statement.",
    "The entity mapping names for that table and column are left unquoted (name = \"User\", name = \"Key\"): EclipseLink's treatment of pre-quoted names (brackets versus double quotes) is uncertain and a wrong guess could produce \"[\\\"Key\\\"]\". This affects only a full-entity read of ShopUser, which no query of the input performs; all queries that touch these names go through the native SQL.",
    "{{schema}} is written literally as the schema in every @Table and in the native SQL text; nothing is created, altered or dropped.",
    "All four queries are projections, so each method returns jakarta.persistence.Query and each row is an Object[] in the order of the select list, as with the HQL through NHibernate; a native multi-column query returns the same Object[] shape with Integer for INT and String for NVARCHAR columns.",
    "The JPQL join 'join c.Profile p' is an inner join, matching the NHibernate 'join c.Profile p'; since ShopProfiles.CustomerId is NOT NULL, no rows differ between inner and outer join semantics.",
    "Query wrapper classes are named <QueryName>Query (for example FindItemCodesQuery) with the method named after the HQL file with a lower-case first letter (findItemCodes), following the worked example; each query has its JPQL text in a .jpql file, except FindUserByKey, which has its SQL statement in a .sql file instead because it is written as native SQL."
  ]
}
```