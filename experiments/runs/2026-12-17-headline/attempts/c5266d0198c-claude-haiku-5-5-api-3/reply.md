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
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", insertable = false, updatable = false)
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
        String jpql = "select p.ProductId, p.Version from ShopProduct p";
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```text
select p.ProductId, p.Version from ShopProduct p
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
```text
select u.UserId, u.Login from ShopUser u where u.Key = :key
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
```text
select i.ItemId, i.Code from ShopItem i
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
```text
select c.Name, p.Nickname from ShopCustomer c join c.Profile p
```

REPORT:
```json
{
  "model": "Claude (Anthropic), exact version not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The hbm.xml mapping is translated into jakarta.persistence annotations on the entity classes; no XML or persistence.xml is emitted, as the form forbids configuration.",
    "Entity class and property names are kept as in the input (PascalCase); fields are annotated, so field access is used.",
    "The Shop namespace becomes package Shop for all files.",
    "Table ShopUser maps to the table User; its name is delimited with double quotes so EclipseLink emits [User]. The column Key is delimited the same way ([Key]) because it is a T-SQL reserved word.",
    "The JPQL attribute path u.Key and the parameter :key are assumed to be accepted by the EclipseLink JPQL parser even though KEY is a JPQL reserved word; the names are kept because the rules require the parameter name to stay key.",
    "Version is a ROWVERSION column; it is mapped as a read-only byte[] basic column (insertable and updatable false) rather than with @Version, since EclipseLink does not support a byte[] version attribute and the database generates the value.",
    "ShopCustomer.Profile is the inverse side of a one-to-one (mappedBy Customer). ShopProfile keeps the basic @Id CustomerId and maps Customer as the owning one-to-one over the same CustomerId column, read-only, so the foreign key is not written twice.",
    "Code is CHAR(6) mapped to a Java String with length 6 and no trimming; both NHibernate (AnsiString) and EclipseLink return the value padded to six characters from SQL Server.",
    "FindNicknames uses the inner join of c.Profile, as the HQL join does, so customers without a profile are excluded.",
    "Every query returns a projection, so each method returns javax-free jakarta.persistence.Query (not TypedQuery) and the caller receives Object[] rows in select-list order.",
    "The JPQL text is held as a Java string literal in each query class; the .jpql file repeats the same single-line text. No file is read at run time.",
    "No query is written as native SQL, so no SqlQuery file is produced.",
    "The schema {{schema}} is written in the schema attribute of every @Table annotation, as required."
  ]
}
```