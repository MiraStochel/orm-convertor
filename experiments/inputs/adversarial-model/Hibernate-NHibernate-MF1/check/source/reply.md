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
    private ShopCard Card;

    @OneToOne(mappedBy = "Customer")
    private ShopProfile Profile;
}
```

FILE: ShopCard.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCards", schema = "{{schema}}")
public class ShopCard {
    @Id
    @Column(name = "CardId")
    private Integer CardId;

    @Column(name = "CardNumber", nullable = false, length = 20)
    private String CardNumber;

    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId", nullable = false, unique = true)
    private ShopCustomer Customer;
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

    @Column(name = "Nickname", length = 50)
    private String Nickname;

    @MapsId
    @OneToOne(optional = false)
    @JoinColumn(name = "CustomerId")
    private ShopCustomer Customer;
}
```

FILE: ShopOrder.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "ShopOrders", schema = "{{schema}}")
@IdClass(ShopOrder.Key.class)
public class ShopOrder {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Column(name = "PlacedBy", nullable = false, length = 50)
    private String PlacedBy;

    @OneToOne(mappedBy = "Order")
    private ShopOrderNote Note;

    public static class Key implements Serializable {
        private Integer CompanyId;
        private Integer OrderId;

        public Key() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(OrderId, other.OrderId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, OrderId);
        }
    }
}
```

FILE: ShopOrderNote.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.JoinColumns;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "ShopOrderNotes", schema = "{{schema}}")
@IdClass(ShopOrderNote.Key.class)
public class ShopOrderNote {
    @Id
    @Column(name = "OrderId")
    private Integer OrderId;

    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Column(name = "Text", nullable = false, length = 200)
    private String Text;

    @OneToOne(optional = false)
    @JoinColumns({
        @JoinColumn(name = "OrderId", referencedColumnName = "OrderId", insertable = false, updatable = false),
        @JoinColumn(name = "CompanyId", referencedColumnName = "CompanyId", insertable = false, updatable = false)
    })
    private ShopOrder Order;

    public static class Key implements Serializable {
        private Integer OrderId;
        private Integer CompanyId;

        public Key() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(OrderId, other.OrderId)
                && Objects.equals(CompanyId, other.CompanyId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(OrderId, CompanyId);
        }
    }
}
```

FILE: ShopShipment.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.JoinColumns;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopShipments", schema = "{{schema}}")
public class ShopShipment {
    @Id
    @Column(name = "ShipmentId")
    private Integer ShipmentId;

    @Column(name = "Carrier", nullable = false, length = 50)
    private String Carrier;

    @ManyToOne(optional = false)
    @JoinColumns({
        @JoinColumn(name = "OrderRef", referencedColumnName = "OrderId"),
        @JoinColumn(name = "CompanyRef", referencedColumnName = "CompanyId")
    })
    private ShopOrder Order;
}
```

FILE: ShopQueries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ShopQueries {
    public static Query findCardNumbers(EntityManager em) {
        return em.createQuery("""
            select c.Name as Name, k.CardNumber as CardNumber
            from ShopCustomer c
                join c.Card k
            """);
    }

    public static Query findNicknames(EntityManager em) {
        return em.createQuery("""
            select c.Name as Name, p.Nickname as Nickname
            from ShopCustomer c
                join c.Profile p
            """);
    }

    public static Query findOrderNotes(EntityManager em) {
        return em.createQuery("""
            select o.CompanyId as CompanyId, o.OrderId as OrderId, n.Text as Text
            from ShopOrder o
                join o.Note n
            """);
    }

    public static Query findShipmentOrders(EntityManager em) {
        return em.createQuery("""
            select s.ShipmentId as ShipmentId, o.CompanyId as CompanyId, o.OrderId as OrderId, o.PlacedBy as PlacedBy
            from ShopShipment s
                join s.Order o
            """);
    }
}
```
