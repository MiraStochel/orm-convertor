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

    public ShopCustomer() {
    }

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
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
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

    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", insertable = false, updatable = false)
    private ShopCustomer Customer;

    public ShopProfile() {
    }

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
        if (customer != null) {
            this.CustomerId = customer.getCustomerId();
        }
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

@Entity
@Access(AccessType.FIELD)
@Table(name = "ShopProducts", schema = "{{schema}}")
public class ShopProduct {

    @Id
    @Column(name = "ProductId", nullable = false)
    private int ProductId;

    @Column(name = "Name", length = 100, nullable = false)
    private String Name;

    @Column(name = "Version", insertable = false, updatable = false)
    private byte[] Version;

    public ShopProduct() {
    }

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

    public ShopUser() {
    }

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
import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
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

    @Column(name = "Code", length = 6, nullable = false, columnDefinition = "char(6)")
    @Convert(converter = ShopItem.Char6Converter.class)
    private String Code;

    public ShopItem() {
    }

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

    /**
     * EclipseLink right-trims CHAR values read from JDBC by default, while NHibernate
     * returns them as the database pads them. The column is CHAR(6), so every stored
     * value is padded with blanks to six characters; padding the read value back to six
     * characters restores exactly what the database returns.
     */
    @Converter(autoApply = false)
    public static class Char6Converter implements AttributeConverter<String, String> {

        private static final int LENGTH = 6;

        public Char6Converter() {
        }

        @Override
        public String convertToDatabaseColumn(String attribute) {
            return attribute;
        }

        @Override
        public String convertToEntityAttribute(String dbData) {
            if (dbData == null) {
                return null;
            }
            if (dbData.length() >= LENGTH) {
                return dbData;
            }
            StringBuilder sb = new StringBuilder(LENGTH);
            sb.append(dbData);
            while (sb.length() < LENGTH) {
                sb.append(' ');
            }
            return sb.toString();
        }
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
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: FindProductVersions.jpql | JpqlQuery
```sql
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
```sql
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
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: FindItemCodes.jpql | JpqlQuery
```sql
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
        Query query = em.createQuery(jpql);
        return query;
    }
}
```

FILE: FindNicknames.jpql | JpqlQuery
```sql
select c.Name, p.Nickname from ShopCustomer c join c.Profile p
```

REPORT:
```json
{
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's account e-mail address as automatic context (system reminder). It was ignored for the translation and is not reproduced here."
  ],
  "assumptions": [
    "Property names are kept with their C# spelling (capitalized) as Java field names with explicit field access, so the JPQL attribute names (e.g. p.ProductId, u.Key) match the input HQL; getters/setters use standard Java bean names.",
    "All query methods return jakarta.persistence.Query (untyped) because every query returns a multi-column projection whose rows are Object[] in select-list order.",
    "The table [User] and the column [Key] are reserved words in T-SQL, so they are mapped as delimited identifiers (\"User\", \"Key\"), relying on the SQL Server JDBC default QUOTED_IDENTIFIER ON; this mirrors the backtick quoting in the hbm.xml.",
    "JPA/EclipseLink does not support byte[] as an @Version attribute, so the ROWVERSION column ShopProducts.Version is mapped as a read-only basic byte[] (insertable=false, updatable=false). Query results are identical; NHibernate's optimistic-locking behaviour on that column is not reproduced.",
    "EclipseLink right-trims CHAR/NCHAR values by default (shouldTrimStrings), whereas NHibernate returns the blank-padded CHAR(6) value. Since no configuration may be supplied, an AttributeConverter nested in ShopItem pads Code back to 6 characters on read, which restores exactly the value SQL Server returns for a CHAR(6) column. EclipseLink applies the mapping converter to attributes selected in report (projection) queries.",
    "The NHibernate one-to-one with a foreign-generator id is translated as: ShopProfile has a basic @Id on CustomerId plus a read-only @OneToOne join column on the same CustomerId column; ShopCustomer.Profile is the inverse side (mappedBy = \"Customer\"). The inner join in FindNicknames therefore joins ShopCustomers.CustomerId = ShopProfiles.CustomerId, as NHibernate does.",
    "EclipseLink's JPQL parser accepts 'Key' as a state-field name after a dot in the path expression u.Key, so FindUserByKey is written in JPQL rather than native SQL.",
    "The key parameter of findUserByKey is a String, bound as given; comparison semantics (collation, trailing-space handling) are those of SQL Server, as with NHibernate.",
    "Entity names are the default (unqualified class names), matching the class names used in the HQL."
  ]
}
```