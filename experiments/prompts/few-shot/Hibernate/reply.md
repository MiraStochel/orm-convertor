FILE: Shipper.java | JavaEntity
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Shippers", schema = "{{schema}}")
public class Shipper {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ShipperId")
    private Integer ShipperId;

    @Column(name = "FullName", nullable = false)
    private String FullName;

    @Column(name = "Remarks")
    private String Remarks;

    public Integer getShipperId() {
        return ShipperId;
    }

    public void setShipperId(Integer value) {
        ShipperId = value;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String value) {
        FullName = value;
    }

    public String getRemarks() {
        return Remarks;
    }

    public void setRemarks(String value) {
        Remarks = value;
    }
}
```

FILE: Voyage.java | JavaEntity
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "Voyages", schema = "{{schema}}")
@IdClass(Voyage.VoyageKey.class)
public class Voyage {

    @Id
    @Column(name = "PortId")
    private Integer PortId;

    @Id
    @Column(name = "VoyageId")
    private Integer VoyageId;

    @Column(name = "ShipperId", nullable = false)
    private Integer ShipperId;

    @Column(name = "DepartedAt", nullable = false)
    private LocalDateTime DepartedAt;

    @Column(name = "IsAborted", nullable = false)
    private boolean IsAborted;

    public Integer getPortId() {
        return PortId;
    }

    public void setPortId(Integer value) {
        PortId = value;
    }

    public Integer getVoyageId() {
        return VoyageId;
    }

    public void setVoyageId(Integer value) {
        VoyageId = value;
    }

    public Integer getShipperId() {
        return ShipperId;
    }

    public void setShipperId(Integer value) {
        ShipperId = value;
    }

    public LocalDateTime getDepartedAt() {
        return DepartedAt;
    }

    public void setDepartedAt(LocalDateTime value) {
        DepartedAt = value;
    }

    public boolean isIsAborted() {
        return IsAborted;
    }

    public void setIsAborted(boolean value) {
        IsAborted = value;
    }

    public static class VoyageKey implements Serializable {
        private Integer PortId;
        private Integer VoyageId;

        public VoyageKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof VoyageKey other
                && Objects.equals(PortId, other.PortId)
                && Objects.equals(VoyageId, other.VoyageId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PortId, VoyageId);
        }
    }
}
```

FILE: Container.java | JavaEntity
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "Containers", schema = "{{schema}}")
@IdClass(Container.ContainerKey.class)
public class Container {

    @Id
    @Column(name = "PortId")
    private Integer PortId;

    @Id
    @Column(name = "VoyageId")
    private Integer VoyageId;

    @Id
    @Column(name = "SlotNumber")
    private Integer SlotNumber;

    @Column(name = "CargoId", nullable = false)
    private Integer CargoId;

    @Column(name = "Contents", nullable = false)
    private String Contents;

    @Column(name = "Pieces", nullable = false)
    private int Pieces;

    @Column(name = "Weight", nullable = false)
    private BigDecimal Weight;

    public Integer getPortId() {
        return PortId;
    }

    public void setPortId(Integer value) {
        PortId = value;
    }

    public Integer getVoyageId() {
        return VoyageId;
    }

    public void setVoyageId(Integer value) {
        VoyageId = value;
    }

    public Integer getSlotNumber() {
        return SlotNumber;
    }

    public void setSlotNumber(Integer value) {
        SlotNumber = value;
    }

    public Integer getCargoId() {
        return CargoId;
    }

    public void setCargoId(Integer value) {
        CargoId = value;
    }

    public String getContents() {
        return Contents;
    }

    public void setContents(String value) {
        Contents = value;
    }

    public int getPieces() {
        return Pieces;
    }

    public void setPieces(int value) {
        Pieces = value;
    }

    public BigDecimal getWeight() {
        return Weight;
    }

    public void setWeight(BigDecimal value) {
        Weight = value;
    }

    public static class ContainerKey implements Serializable {
        private Integer PortId;
        private Integer VoyageId;
        private Integer SlotNumber;

        public ContainerKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ContainerKey other
                && Objects.equals(PortId, other.PortId)
                && Objects.equals(VoyageId, other.VoyageId)
                && Objects.equals(SlotNumber, other.SlotNumber);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PortId, VoyageId, SlotNumber);
        }
    }
}
```

FILE: Cargo.java | JavaEntity
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Cargoes", schema = "{{schema}}")
public class Cargo {

    @Id
    @Column(name = "CargoId")
    private Integer CargoId;

    @Column(name = "CargoName", nullable = false)
    private String CargoName;

    @Column(name = "TariffCode", nullable = false)
    private String TariffCode;

    @Column(name = "Rate", nullable = false)
    private BigDecimal Rate;

    @Column(name = "IsHazardous", nullable = false)
    private boolean IsHazardous;

    public Integer getCargoId() {
        return CargoId;
    }

    public void setCargoId(Integer value) {
        CargoId = value;
    }

    public String getCargoName() {
        return CargoName;
    }

    public void setCargoName(String value) {
        CargoName = value;
    }

    public String getTariffCode() {
        return TariffCode;
    }

    public void setTariffCode(String value) {
        TariffCode = value;
    }

    public BigDecimal getRate() {
        return Rate;
    }

    public void setRate(BigDecimal value) {
        Rate = value;
    }

    public boolean isIsHazardous() {
        return IsHazardous;
    }

    public void setIsHazardous(boolean value) {
        IsHazardous = value;
    }
}
```

FILE: ListContainerContentsQuery.java | JavaQuery
```java
package Harbour;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class ListContainerContentsQuery {

    public static Query listContainerContents(EntityManager em) {
        return em.createQuery(
                "select ct.Contents as Goods, ct.Pieces as Amount from Container ct");
    }
}
```

FILE: ListContainerContents.jpql | JpqlQuery
```jpql
select ct.Contents as Goods, ct.Pieces as Amount from Container ct
```

FILE: ListHeavyContainersQuery.java | JavaQuery
```java
package Harbour;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ListHeavyContainersQuery {

    public static TypedQuery<Container> listHeavyContainers(EntityManager em) {
        return em.createQuery(
                "select ct from Container ct where (ct.Pieces > 4 or ct.Weight >= 250.5) and ct.Contents is not null and not (ct.CargoId = 2)",
                Container.class);
    }
}
```

FILE: ListHeavyContainers.jpql | JpqlQuery
```jpql
select ct from Container ct where (ct.Pieces > 4 or ct.Weight >= 250.5) and ct.Contents is not null and not (ct.CargoId = 2)
```

FILE: ListShippedContentsQuery.java | JavaQuery
```java
package Harbour;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class ListShippedContentsQuery {

    public static Query listShippedContents(EntityManager em) {
        return em.createQuery(
                "select ct.Contents as Goods, v.ShipperId as ShipperId "
                + "from Container ct "
                + "inner join Voyage v on v.PortId = ct.PortId and v.VoyageId = ct.VoyageId "
                + "where v.ShipperId > 0");
    }
}
```

FILE: ListShippedContents.jpql | JpqlQuery
```jpql
select ct.Contents as Goods, v.ShipperId as ShipperId
from Container ct
inner join Voyage v on v.PortId = ct.PortId and v.VoyageId = ct.VoyageId
where v.ShipperId > 0
```

FILE: CountContainersOfCargoesQuery.java | JavaQuery
```java
package Harbour;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class CountContainersOfCargoesQuery {

    public static Query countContainersOfCargoes(EntityManager em) {
        return em.createQuery(
                "select ct.CargoId as CargoId, sum(ct.Pieces) as PieceCount, count(ct) as ContainerCount "
                + "from Container ct "
                + "group by ct.CargoId "
                + "having sum(ct.Pieces) > 12");
    }
}
```

FILE: CountContainersOfCargoes.jpql | JpqlQuery
```jpql
select ct.CargoId as CargoId, sum(ct.Pieces) as PieceCount, count(ct) as ContainerCount
from Container ct
group by ct.CargoId
having sum(ct.Pieces) > 12
```

REPORT:

```json
{
  "model": "<the name and version of the model you are>",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": []
}
```
