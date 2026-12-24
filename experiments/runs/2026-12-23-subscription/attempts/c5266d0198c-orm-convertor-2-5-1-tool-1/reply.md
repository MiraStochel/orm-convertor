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

    @Column(name = "Name", length = 100, nullable = false, columnDefinition = "nvarchar(100)")
    private String Name;

    @OneToOne(mappedBy = "Customer")
    private ShopProfile Profile;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        this.CustomerId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public ShopProfile getProfile() {
        return Profile;
    }

    public void setProfile(ShopProfile value) {
        this.Profile = value;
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
    @Column(name = "CustomerId")
    private Integer CustomerId;

    @Column(name = "Nickname", length = 50, nullable = true, columnDefinition = "nvarchar(50)")
    private String Nickname;

    @OneToOne
    @MapsId
    @JoinColumn(name = "CustomerId", referencedColumnName = "CustomerId", unique = true)
    private ShopCustomer Customer;

    public Integer getCustomerId() {
        return CustomerId;
    }

    public void setCustomerId(Integer value) {
        this.CustomerId = value;
    }

    public String getNickname() {
        return Nickname;
    }

    public void setNickname(String value) {
        this.Nickname = value;
    }

    public ShopCustomer getCustomer() {
        return Customer;
    }

    public void setCustomer(ShopCustomer value) {
        this.Customer = value;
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

    @Column(name = "Name", length = 100, nullable = false, columnDefinition = "nvarchar(100)")
    private String Name;

    @Column(name = "Version", length = 8, nullable = false, insertable = false, updatable = false)
    private byte[] Version;

    public Integer getProductId() {
        return ProductId;
    }

    public void setProductId(Integer value) {
        this.ProductId = value;
    }

    public String getName() {
        return Name;
    }

    public void setName(String value) {
        this.Name = value;
    }

    public byte[] getVersion() {
        return Version;
    }

    public void setVersion(byte[] value) {
        this.Version = value;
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

    @Column(name = "\"Key\"", length = 20, nullable = false, columnDefinition = "nvarchar(20)")
    private String Key;

    @Column(name = "Login", length = 50, nullable = false, columnDefinition = "nvarchar(50)")
    private String Login;

    public Integer getUserId() {
        return UserId;
    }

    public void setUserId(Integer value) {
        this.UserId = value;
    }

    public String getKey() {
        return Key;
    }

    public void setKey(String value) {
        this.Key = value;
    }

    public String getLogin() {
        return Login;
    }

    public void setLogin(String value) {
        this.Login = value;
    }
}
```

FILE: ShopItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.AttributeConverter;
import jakarta.persistence.Column;
import jakarta.persistence.Convert;
import jakarta.persistence.Converter;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopItems", schema = "{{schema}}")
public class ShopItem {

    @Id
    @Column(name = "ItemId")
    private Integer ItemId;

    @Column(name = "Code", length = 6, nullable = false, columnDefinition = "char(6)")
    @Convert(converter = ShopItem.FixedWidth6.class)
    private String Code;

    @Converter
    public static class FixedWidth6 implements AttributeConverter<String, String> {
        @Override
        public String convertToDatabaseColumn(String value) {
            return value;
        }

        @Override
        public String convertToEntityAttribute(String value) {
            return value == null ? null : String.format("%-6s", value);
        }
    }

    public Integer getItemId() {
        return ItemId;
    }

    public void setItemId(Integer value) {
        this.ItemId = value;
    }

    public String getCode() {
        return Code;
    }

    public void setCode(String value) {
        this.Code = value;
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
    return em.createQuery("""
        select p.ProductId, p.Version
        from ShopProduct p
        """);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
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
    return em.createQuery("""
        select u.UserId, u.Login
        from ShopUser u
        where u.Key = :key
        """)
        .setParameter("key", key);
}
}
```

FILE: JpqlQuery2.jpql | JpqlQuery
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
    return em.createQuery("""
        select i.ItemId, concat(i.Code, '') as Code
        from ShopItem i
        """);
}
}
```

FILE: JpqlQuery3.jpql | JpqlQuery
```jpql
select i.ItemId, concat(i.Code, '') as Code
from ShopItem i
```

FILE: FindNicknamesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindNicknamesQuery {
public static Query findNicknames(EntityManager em) {
    return em.createQuery("""
        select c.Name, p.Nickname
        from ShopCustomer c
            join ShopProfile p on p.CustomerId = c.CustomerId
        """);
}
}
```

FILE: JpqlQuery4.jpql | JpqlQuery
```jpql
select c.Name, p.Nickname
from ShopCustomer c
    join ShopProfile p on p.CustomerId = c.CustomerId
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (ShopProduct.Version, unit Shop.hbm.xml): The attribute unsaved-value=\"null\" of <version> has no counterpart in the intermediate representation and was dropped (decision 048): it names the version value that marks an instance as not yet saved, and without it the target decides by the identifier.",
    "Supplied (ShopCustomer.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopCustomers'.",
    "Supplied (ShopProfile.CustomerId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProfiles'.",
    "Supplied (ShopProfile.Nickname): Nullability (NULL) supplied by the database catalog from '{{schema}}.ShopProfiles'.",
    "Supplied (ShopProfile.CustomerId): Assigned generation supplied by the database catalog: 'CustomerId' of '{{schema}}.ShopProfiles' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ShopProduct.ProductId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Conflict (ShopProduct.Version): The source maps the property as Blob, the catalog column 'Version' is VarBinary. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (ShopProduct.Version): Length 8 supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopProduct.Version): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopProducts'.",
    "Supplied (ShopUser.UserId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.User'.",
    "Supplied (ShopItem.ItemId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ShopItems'.",
    "Loss (ShopCustomer.Name, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped.",
    "Loss (ShopProfile.Customer, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped.",
    "Loss (ShopProduct.Name, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped.",
    "Loss (ShopProduct.Version, artifact JavaEntity): The source states a version over a binary column, which the database produces on every write; EclipseLink 5.0.0 carries a version only over an integral or a timestamp type (EclipseLink-7168, measured), so the column is written read-only without @Version and optimistic concurrency over it is not carried (decision 179).",
    "Loss (ShopUser.Key, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped.",
    "Loss (ShopUser.Login, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped.",
    "Convention (ShopItem.Code, artifact JavaEntity): EclipseLink hands the value of the fixed-width column 'Code' over without the trailing spaces SQL pads it with; the artifact restores them with the nested converter ShopItem.FixedWidth6, which the persistence unit lists beside the entity. A value whose last character before the padding is a control character comes back with a space in its place, and under a collation with a multi-byte code page the width counts bytes, not characters; a session with shouldTrimStrings switched off (eclipselink.target-database-properties) leaves the converter nothing to do and the value exact (decision 169).",
    "Loss (ShopItem.Code, artifact JavaEntity): The initializer 'null!' is not a literal both languages spell alike; it was dropped.",
    "Convention (query FindItemCodes, unit FindItemCodes.hql, artifact JavaQuery): EclipseLink hands a fixed-width value over without the trailing spaces SQL pads it with; the projection of 'i.Code' is written as a concatenation with empty text, which reaches it as variable-width text and keeps the padding (decision 169)."
  ]
}
```
