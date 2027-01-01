FILE: ShopCustomer.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.MapsId;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
@Table(name = "ShopProfiles", schema = "{{schema}}")
public class ShopProfile {

    @Id
    @Column(name = "CustomerId", nullable = false)
    private int CustomerId;

    @Column(name = "Nickname", length = 50)
    private String Nickname;

    @MapsId
    @OneToOne(optional = false, fetch = FetchType.LAZY)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import org.eclipse.persistence.annotations.OptimisticLocking;
import org.eclipse.persistence.annotations.OptimisticLockingType;

@Entity
@Access(AccessType.FIELD)
@Table(name = "ShopProducts", schema = "{{schema}}")
@OptimisticLocking(type = OptimisticLockingType.SELECTED_COLUMNS, selectedColumns = @Column(name = "Version"))
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "Name", length = 100, nullable = false)
    private String Name;

    // ROWVERSION: written by the server only, never by the application.
    @Column(name = "Version", insertable = false)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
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

import jakarta.persistence.Access;
import jakarta.persistence.AccessType;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Access(AccessType.FIELD)
@Table(name = "ShopItems", schema = "{{schema}}")
public class ShopItem {

    @Id
    @Column(name = "ItemId", nullable = false)
    private int ItemId;

    @Convert(converter = ItemCodeConverter.class)
    @Column(name = "Code", length = 6, nullable = false, columnDefinition = "char(6)")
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

FILE: ItemCodeConverter.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Converter;

/**
 * EclipseLink trims the trailing blanks of CHAR columns when it reads them;
 * this converter restores the blank padding of the CHAR(6) column.
 */
@Converter(autoApply = false)
public class ItemCodeConverter implements AttributeConverter<String, String> {

    private static final int LENGTH = 6;

    @Override
    public String convertToDatabaseColumn(String attribute) {
        return attribute;
    }

    @Override
    public String convertToEntityAttribute(String dbData) {
        if (dbData == null || dbData.length() >= LENGTH) {
            return dbData;
        }
        return dbData + " ".repeat(LENGTH - dbData.length());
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
        String jpql = """
                select p.ProductId, p.Version
                from ShopProduct p
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```jpql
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
        String jpql = """
                select u.UserId, u.Login
                from ShopUser u
                where u.Key = :key
                """;
        return em.createQuery(jpql)
                .setParameter("key", key);
    }
}
```

FILE: FindUserByKey.jpql | JpqlQuery
```jpql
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
        String jpql = """
                select i.ItemId, i.Code
                from ShopItem i
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```jpql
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
        String jpql = """
                select c.Name, p.Nickname
                from ShopCustomer c
                    join c.Profile p
                """;
        return em.createQuery(jpql);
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
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The property names keep the PascalCase spelling of the input (CustomerId, Name, Key, ...) as Java field names with field access; getters and setters follow the JavaBeans form (getCustomerId, setCustomerId).",
    "EclipseLink's @Version accepts only numeric types and Timestamp, not byte[], so the ROWVERSION column is a basic byte[] attribute and the optimistic lock is expressed with @OptimisticLocking(SELECTED_COLUMNS) on the column Version. The check ran only the queries, so inserts, updates and deletes are untested.",
    "EclipseLink documents @ReturnInsert and @ReturnUpdate for Oracle only, so unlike NHibernate (generated=\"always\") the new ROWVERSION value is not read back after an insert or update. The application must call em.refresh before it changes the same ShopProduct instance again, or the stale Version should make the next update fail the lock check.",
    "Version is insertable=false but deliberately not updatable=false, on the assumption that a fully read-only mapping could not supply the lock value. The application must not change Version itself, because SQL Server rejects an update of a ROWVERSION column.",
    "EclipseLink trims trailing blanks of CHAR columns on reading, while NHibernate returns them. The added class ItemCodeConverter (a @Converter, given in the role JavaEntity because no other role fits) pads Code to the 6 characters of CHAR(6), for entities and for projections.",
    "The shared-primary-key one-to-one is mapped with @MapsId on ShopProfile.Customer (replacing the NHibernate foreign generator) and mappedBy on ShopCustomer.Profile. No cascade is declared, as in the input.",
    "ShopProfile.Customer is declared LAZY like the constrained one-to-one of the input, but with weaving disabled EclipseLink may load it eagerly; this does not affect the query results.",
    "The table name User and the column name Key are reserved words in T-SQL and are written as quoted identifiers, which relies on QUOTED_IDENTIFIER being on as stated.",
    "The .jpql files are named after the query files, in the same spelling as the .hql files of the input."
  ]
}
```