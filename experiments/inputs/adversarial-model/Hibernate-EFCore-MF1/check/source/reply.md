FILE: ShopClient.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "Client")
@Table(schema = "{{schema}}")
public class ShopClient {
    @Id
    @Column(name = "ClientId")
    private Integer ClientId;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;
}
```

FILE: ShopCarrier.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "ShopCarriers", schema = "{{schema}}")
public class ShopCarrier {
    @Id
    @Column(name = "CarrierId")
    private Integer CarrierId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;
}
```

FILE: PurchaseState.java | JavaEntity
```java
package Shop;

public enum PurchaseState {
    OPEN,
    SHIPPED,
    CLOSED
}
```

FILE: ShopPurchase.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "ShopPurchases", schema = "{{schema}}")
@IdClass(ShopPurchase.Key.class)
public class ShopPurchase {
    @Id
    @Column(name = "CompanyId")
    private Integer CompanyId;

    @Id
    @Column(name = "PurchaseId")
    private Integer PurchaseId;

    @Enumerated(EnumType.STRING)
    @Column(name = "State", nullable = false, length = 16)
    private PurchaseState State;

    @Column(name = "Total", nullable = false, precision = 10, scale = 2)
    private BigDecimal Total;

    public static class Key implements Serializable {
        private Integer CompanyId;
        private Integer PurchaseId;

        public Key() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(CompanyId, other.CompanyId)
                && Objects.equals(PurchaseId, other.PurchaseId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CompanyId, PurchaseId);
        }
    }
}
```

FILE: ShopShipment.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Column;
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

    @ManyToOne(optional = false)
    private ShopCarrier Carrier;

    @ManyToOne(optional = false)
    @JoinColumns({
        @JoinColumn(name = "PurchaseRef", referencedColumnName = "PurchaseId"),
        @JoinColumn(name = "CompanyRef", referencedColumnName = "CompanyId")
    })
    private ShopPurchase Purchase;
}
```

FILE: ShopQueries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ShopQueries {
    public static Query findShipmentCarriers(EntityManager em) {
        return em.createQuery("""
            select s.ShipmentId as ShipmentId, c.Name as CarrierName
            from ShopShipment s
                join s.Carrier c
            """);
    }

    public static Query findPurchasesInState(EntityManager em, PurchaseState state) {
        return em.createQuery("""
            select p.CompanyId as CompanyId, p.PurchaseId as PurchaseId, p.Total as Total
            from ShopPurchase p
            where p.State = :state
            """).setParameter("state", state);
    }

    public static Query findClients(EntityManager em) {
        return em.createQuery("""
            select c.ClientId as ClientId, c.Name as Name
            from Client c
            """);
    }

    public static Query findShipmentPurchases(EntityManager em) {
        return em.createQuery("""
            select s.ShipmentId as ShipmentId, p.CompanyId as CompanyId, p.PurchaseId as PurchaseId, p.Total as Total
            from ShopShipment s
                join s.Purchase p
            """);
    }
}
```
