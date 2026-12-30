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
    @Column(name = "CustomerId")
    private int CustomerId;

    @Column(name = "Nickname", length = 50)
    private String Nickname;

    @OneToOne
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", insertable = false, updatable = false)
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
    @Column(name = "ProductId")
    private int ProductId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Version")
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
    @Column(name = "UserId")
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
    @Column(name = "ItemId")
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
        String jpql = "select p.ProductId, p.Version from ShopProduct p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```
select p.ProductId, p.Version
from ShopProduct p
```

FILE: FindUserByKey.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindUserByKey {

    public static Query findUserByKey(EntityManager em, String key) {
        String sql = "SELECT [UserId], [Login] FROM {{schema}}.[User] WHERE [Key] = ?";
        Query query = em.createNativeQuery(sql);
        query.setParameter(1, key);
        return query;
    }
}
```

FILE: FindUserByKey.sql | SqlQuery
```sql
SELECT [UserId], [Login] FROM {{schema}}.[User] WHERE [Key] = ?
```

FILE: FindItemCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindItemCodes {

    public static Query findItemCodes(EntityManager em) {
        String jpql = "select i.ItemId, i.Code from ShopItem i";
        return em.createQuery(jpql);
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```
select i.ItemId, i.Code
from ShopItem i
```

FILE: FindNicknames.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindNicknames {

    public static Query findNicknames(EntityManager em) {
        String jpql = "select c.Name, p.Nickname from ShopCustomer c join c.Profile p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```
select c.Name, p.Nickname
from ShopCustomer c
    join c.Profile p
```

REPORT:

```json
{
  "model": "Claude Opus 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Class, property and query names are kept as in the input (ShopCustomer, ShopProfile, ShopProduct, ShopUser, ShopItem; CustomerId, Name, Profile, Nickname, Customer, ProductId, Version, UserId, Key, Login, ItemId, Code; findProductVersions, findUserByKey, findItemCodes, findNicknames); all classes are in package Shop, so the JPQL entity names equal the HQL ones.",
    "The mapped fields keep the input's PascalCase spelling and every Jakarta Persistence annotation sits on the field, so EclipseLink uses FIELD access and the persistence attribute names are exactly CustomerId, Name, Profile, Nickname, Customer, ProductId, Version, UserId, Key, Login, ItemId, Code; the JPQL therefore reads like the original HQL. The accessor methods are plain JavaBeans (getCustomerId/setCustomerId, ...) with no annotations, so with FIELD access they take no part in the mapping. ShopProfile keeps a real mapped CustomerId field, so no unannotated helper accessors are needed.",
    "The one-to-one between ShopCustomer and ShopProfile (NHibernate 'foreign' generator plus 'constrained' one-to-one, i.e. the shared primary key / foreign key pattern) is mapped bidirectionally WITHOUT @MapsId, because @Id and @MapsId placed on one association field is what made the persistence unit fail to predeploy (NullPointerException on 'idAccessor'). ShopProfile is the owning side: @Id @Column(name = \"CustomerId\") for the primary key and @OneToOne @JoinColumn(name = \"CustomerId\", referencedColumnName = \"CustomerId\", insertable = false, updatable = false) for the association; ShopCustomer.Profile is the inverse side @OneToOne(mappedBy = \"Customer\"). No cascade and no orphan removal, since the input declared none and nothing is written. No fetch is declared, so the to-one association stays EAGER, which is what eclipselink.weaving = false requires.",
    "As a consequence, the single column {{schema}}.ShopProfiles.CustomerId is mapped twice inside ShopProfile - once as the primary key and once as the read-only foreign key of the association (insertable/updatable false, so only the primary key mapping is writable). This is the ordinary pre-@MapsId way of mapping a shared primary key and it is harmless here because no code in the translation writes to the database. It is assumed to be accepted by the EclipseLink 5.0.0 provider; if it were rejected the only alternative that keeps every property is @MapsId, which has just been shown to break predeployment.",
    "The 'join c.Profile p' of FindNicknames uses the inverse side, so EclipseLink emits the same inner join ShopCustomers x ShopProfiles on CustomerId; customers without a profile are excluded, as in the HQL.",
    "The NHibernate 'assigned' generators map to plain @Id without @GeneratedValue, because the application supplies the identifiers.",
    "ShopProduct.Version (ROWVERSION, NHibernate BinaryBlob, generated always) is mapped as a plain byte[] @Column and not as @Version: the application only reads, and a plain byte[] read of binary(8) returns the same value NHibernate returned, so no optimistic-locking semantics were reproduced.",
    "The table name User and the column Key are Transact-SQL reserved words, so in the mapping they are written as quoted identifiers: @Table(name = \"\\\"User\\\"\") and @Column(name = \"\\\"Key\\\"\"). QUOTED_IDENTIFIER is ON in the session, so the double-quoted form is valid. All other names are left unquoted so that eclipselink.jpa.uppercase-column-names stays irrelevant.",
    "Because the quoting of an identifier inside a generated statement could not be verified, FindUserByKey - the only query that touches {{schema}}.[User] or its Key column - is written as native T-SQL with bracket-quoted identifiers (em.createNativeQuery, parameter bound positionally, with the statement also given as FindUserByKey.sql); its rows are the same two columns in the same order that the HQL selects, and the SQL Server driver returns INT as Integer and NVARCHAR as String, as NHibernate did. The other three queries touch no reserved identifier and stay JPQL. The ShopUser mapping itself carries the quoted names so that the class still maps the same table and columns.",
    "All four queries are projections, so each method returns the raw jakarta.persistence.Query from em.createQuery(jpql) or em.createNativeQuery(sql), sets every parameter and runs nothing; FindUserByKey takes (EntityManager em, String key) and binds the key as a String, which the driver sends as nvarchar and which compares with the nvarchar(20) Key column.",
    "ShopItem.Code (CHAR(6), AnsiString) is mapped as a String column of length 6 with no columnDefinition; the fixed-length padding comes from the database in both runs.",
    "{{schema}} is written literally as the schema attribute of every @Table and inside the one native SQL statement; no table is created, altered or dropped, and no persistence.xml, orm.xml, package-info or other configuration is supplied.",
    "No tool, search, link, repository, file or external context was used in producing this answer; everything comes from this message and prior knowledge."
  ]
}
```