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
    @JoinColumn(name = "CustomerId", nullable = false)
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

    @Column(name = "Name", length = 100, nullable = false)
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

    @Column(name = "\"Key\"", length = 20, nullable = false)
    private String Key;

    @Column(name = "Login", length = 50, nullable = false)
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

    @Column(name = "Code", length = 6, nullable = false)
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
        String jpql = "select u.UserId, u.Login from ShopUser u where u.Key = :key";
        Query query = em.createQuery(jpql);
        query.setParameter("key", key);
        return query;
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery
```
select u.UserId, u.Login
from ShopUser u
where u.Key = :key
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
  "model": "Claude, a large language model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Every @Table carries schema {{schema}} as a placeholder, as required; the table name 'User' is delimited with double quotes (\"\\\"User\\\"\") because USER is a reserved word in T-SQL; EclipseLink passes the delimited name through, and QUOTED_IDENTIFIER is on in the session.",
    "The column Key of ShopUser is delimited the same way (\"\\\"Key\\\"\") because KEY is a reserved word in T-SQL; the Java attribute keeps the name Key.",
    "The JPQL path u.Key uses the attribute name Key unchanged (rule 5); I assume EclipseLink's JPQL parser accepts a reserved word as an attribute name after a dot. If it does not, the attribute would have to be renamed.",
    "ShopProduct.Version is assumed to be a SQL Server rowversion column generated by the database. It is mapped as byte[] with insertable=false and updatable=false; no @Version is used, so NHibernate's optimistic locking is not reproduced. This does not change the projected rows.",
    "ShopProfile is the owning side of the one-to-one: its CustomerId is both the primary key and the foreign key to ShopCustomers, expressed with @Id plus @OneToOne @MapsId @JoinColumn(name=\"CustomerId\"). ShopCustomer.Profile is the inverse side, mappedBy=\"Customer\".",
    "The NHibernate 'foreign' generator and 'assigned' generators are mapped as plain @Id without @GeneratedValue, so the application supplies the keys.",
    "The JPQL 'join c.Profile p' is an inner join, as 'join' in HQL is; customers without a profile are therefore excluded, matching NHibernate.",
    "ShopItem.Code is a char(6) column read by the driver as a padded value; the Java field is String, and the padded value is returned as stored, as NHibernate's AnsiString mapping does. Length is set to 6; no columnDefinition is needed because no DDL is generated.",
    "Entity names in JPQL are the default class names (ShopCustomer, ShopProfile, ShopProduct, ShopUser, ShopItem) because no entity name was given.",
    "Each query's JPQL text is inlined as a string constant in its Java file, and the same text is given as the .jpql file. All projection queries return jakarta.persistence.Query; parameters are set before the query is returned and not executed.",
    "Default fetch types are used; no cascade, lazy loading, or converters are declared, because the queries only read projections.",
    "Getters and setters are written for every mapped field, with the field names kept as in the input (capitalized), so the getter names are getX/setX.",
    "No native SQL is used, so no SqlQuery file is produced."
  ]
}
```