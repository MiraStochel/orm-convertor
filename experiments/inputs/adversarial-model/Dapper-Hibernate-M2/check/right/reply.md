FILE: Venue.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Venues", schema = "{{schema}}")
public class Venue {
    @Id
    @Column(name = "VenueId")
    private Integer venueId;

    @Column(name = "Name")
    private String name;

    @Column(name = "City")
    private String city;

    public Integer getVenueId() {
        return venueId;
    }

    public void setVenueId(Integer value) {
        this.venueId = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String value) {
        this.city = value;
    }
}
```

FILE: Member.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {
    @Id
    @Column(name = "MemberId")
    private Integer memberId;

    @Column(name = "FullName")
    private String fullName;

    @Column(name = "City")
    private String city;

    @Column(name = "Country")
    private String country;

    @Column(name = "JoinedAt")
    private LocalDateTime joinedAt;

    @Column(name = "IsActive")
    private boolean isActive;

    public Integer getMemberId() {
        return memberId;
    }

    public void setMemberId(Integer value) {
        this.memberId = value;
    }

    public String getFullName() {
        return fullName;
    }

    public void setFullName(String value) {
        this.fullName = value;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String value) {
        this.city = value;
    }

    public String getCountry() {
        return country;
    }

    public void setCountry(String value) {
        this.country = value;
    }

    public LocalDateTime getJoinedAt() {
        return joinedAt;
    }

    public void setJoinedAt(LocalDateTime value) {
        this.joinedAt = value;
    }

    public boolean getIsActive() {
        return isActive;
    }

    public void setIsActive(boolean value) {
        this.isActive = value;
    }
}
```

FILE: Event.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {
    @Id
    @Column(name = "EventId")
    private Integer eventId;

    @Column(name = "VenueId")
    private int venueId;

    @Column(name = "Title")
    private String title;

    @Column(name = "StartsAt")
    private LocalDateTime startsAt;

    @Column(name = "Capacity")
    private int capacity;

    @Column(name = "IsCancelled")
    private boolean isCancelled;

    public Integer getEventId() {
        return eventId;
    }

    public void setEventId(Integer value) {
        this.eventId = value;
    }

    public int getVenueId() {
        return venueId;
    }

    public void setVenueId(int value) {
        this.venueId = value;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String value) {
        this.title = value;
    }

    public LocalDateTime getStartsAt() {
        return startsAt;
    }

    public void setStartsAt(LocalDateTime value) {
        this.startsAt = value;
    }

    public int getCapacity() {
        return capacity;
    }

    public void setCapacity(int value) {
        this.capacity = value;
    }

    public boolean getIsCancelled() {
        return isCancelled;
    }

    public void setIsCancelled(boolean value) {
        this.isCancelled = value;
    }
}
```

FILE: Ticket.java | JavaEntity
```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tickets", schema = "{{schema}}")
public class Ticket {
    @Id
    @Column(name = "TicketId")
    private Integer ticketId;

    @Column(name = "EventId")
    private int eventId;

    @Column(name = "MemberId")
    private Integer memberId;

    @Column(name = "Seats")
    private int seats;

    @Column(name = "Price")
    private BigDecimal price;

    @Column(name = "SoldAt")
    private LocalDateTime soldAt;

    public Integer getTicketId() {
        return ticketId;
    }

    public void setTicketId(Integer value) {
        this.ticketId = value;
    }

    public int getEventId() {
        return eventId;
    }

    public void setEventId(int value) {
        this.eventId = value;
    }

    public Integer getMemberId() {
        return memberId;
    }

    public void setMemberId(Integer value) {
        this.memberId = value;
    }

    public int getSeats() {
        return seats;
    }

    public void setSeats(int value) {
        this.seats = value;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal value) {
        this.price = value;
    }

    public LocalDateTime getSoldAt() {
        return soldAt;
    }

    public void setSoldAt(LocalDateTime value) {
        this.soldAt = value;
    }
}
```

FILE: FindTicketsSoldAt.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.time.LocalDateTime;

public class FindTicketsSoldAt {
    public static Query findTicketsSoldAt(EntityManager em, LocalDateTime soldAt) {
        return em.createNativeQuery("""
                SELECT t.TicketId, t.Seats FROM {{schema}}.Tickets AS t WHERE t.SoldAt = CAST(?1 AS datetime)
                """)
                .setParameter(1, soldAt);
    }
}
```

FILE: FindTicketsSoldAt.sql | SqlQuery
```sql
SELECT t.TicketId, t.Seats FROM {{schema}}.Tickets AS t WHERE t.SoldAt = CAST(?1 AS datetime)
```

FILE: FindMembersFromPilsen.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMembersFromPilsen {
    public static Query findMembersFromPilsen(EntityManager em) {
        return em.createQuery("""
                select m.memberId, m.fullName from Member m where m.city = :city
                """)
                .setParameter("city", "Plzeň");
    }
}
```

FILE: FindMembersFromPilsen.jpql | JpqlQuery
```sql
select m.memberId, m.fullName from Member m where m.city = :city
```

FILE: FindEventsWithGroupBookings.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindEventsWithGroupBookings {
    public static Query findEventsWithGroupBookings(EntityManager em) {
        return em.createNativeQuery("""
                SELECT e.* FROM {{schema}}.Events AS e INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId WHERE t.Seats >= 4
                """, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.sql | SqlQuery
```sql
SELECT e.* FROM {{schema}}.Events AS e INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId WHERE t.Seats >= 4
```

FILE: FindLargestBookings.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindLargestBookings {
    public static Query findLargestBookings(EntityManager em) {
        return em.createQuery("""
                select t.ticketId, t.seats from Ticket t order by t.seats desc fetch first 3 rows with ties
                """);
    }
}
```

FILE: FindLargestBookings.jpql | JpqlQuery
```sql
select t.ticketId, t.seats from Ticket t order by t.seats desc fetch first 3 rows with ties
```

FILE: FindMayEvents.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindMayEvents {
    public static Query findMayEvents(EntityManager em) {
        return em.createQuery("""
                select e.eventId, e.title from Event e where e.startsAt >= {ts '2025-05-01 00:00:00'} and e.startsAt < {ts '2025-06-01 00:00:00'}
                """);
    }
}
```

FILE: FindMayEvents.jpql | JpqlQuery
```sql
select e.eventId, e.title from Event e where e.startsAt >= {ts '2025-05-01 00:00:00'} and e.startsAt < {ts '2025-06-01 00:00:00'}
```

FILE: CountOpenEventsByVenue.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class CountOpenEventsByVenue {
    public static Query countOpenEventsByVenue(EntityManager em) {
        return em.createQuery("""
                select e.venueId, count(e) from Event e where e.isCancelled = false group by e.venueId
                """);
    }
}
```

FILE: CountOpenEventsByVenue.jpql | JpqlQuery
```sql
select e.venueId, count(e) from Event e where e.isCancelled = false group by e.venueId
```

FILE: FindFirstSalePerEvent.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFirstSalePerEvent {
    public static Query findFirstSalePerEvent(EntityManager em) {
        return em.createQuery("""
                select e.eventId, t.ticketId
                from Event e join Ticket t on t.eventId = e.eventId
                where t.ticketId = (select t2.ticketId from Ticket t2 where t2.eventId = e.eventId order by t2.soldAt, t2.ticketId limit 1)
                """);
    }
}
```

FILE: FindFirstSalePerEvent.jpql | JpqlQuery
```sql
select e.eventId, t.ticketId
from Event e join Ticket t on t.eventId = e.eventId
where t.ticketId = (select t2.ticketId from Ticket t2 where t2.eventId = e.eventId order by t2.soldAt, t2.ticketId limit 1)
```
