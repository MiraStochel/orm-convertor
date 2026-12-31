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

    @Column(name = "Name", nullable = false)
    private String name;

    @Column(name = "City", nullable = false)
    private String city;

    public Integer getVenueId() {
        return venueId;
    }

    public void setVenueId(Integer venueId) {
        this.venueId = venueId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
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

@Entity
@Table(name = "Members", schema = "{{schema}}")
public class Member {
    @Id
    @Column(name = "MemberId")
    private Integer memberId;

    @Column(name = "FullName", nullable = false)
    private String fullName;

    @Column(name = "City")
    private String city;

    public Integer getMemberId() {
        return memberId;
    }

    public void setMemberId(Integer memberId) {
        this.memberId = memberId;
    }

    public String getFullName() {
        return fullName;
    }

    public void setFullName(String fullName) {
        this.fullName = fullName;
    }

    public String getCity() {
        return city;
    }

    public void setCity(String city) {
        this.city = city;
    }
}
```

FILE: Event.java | JavaEntity

```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Events", schema = "{{schema}}")
public class Event {
    @Id
    @Column(name = "EventId")
    private Integer eventId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "VenueId", nullable = false)
    private Venue venue;

    @Column(name = "Title", nullable = false)
    private String title;

    @Column(name = "StartsAt", nullable = false)
    private LocalDateTime startsAt;

    @Column(name = "Capacity", nullable = false)
    private int capacity;

    @Column(name = "IsCancelled", nullable = false)
    private boolean cancelled;

    @OneToMany(mappedBy = "event")
    private List<Ticket> tickets = new ArrayList<>();

    public Integer getEventId() {
        return eventId;
    }

    public void setEventId(Integer eventId) {
        this.eventId = eventId;
    }

    public Venue getVenue() {
        return venue;
    }

    public void setVenue(Venue venue) {
        this.venue = venue;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public LocalDateTime getStartsAt() {
        return startsAt;
    }

    public void setStartsAt(LocalDateTime startsAt) {
        this.startsAt = startsAt;
    }

    public int getCapacity() {
        return capacity;
    }

    public void setCapacity(int capacity) {
        this.capacity = capacity;
    }

    public boolean getCancelled() {
        return cancelled;
    }

    public void setCancelled(boolean cancelled) {
        this.cancelled = cancelled;
    }

    public List<Ticket> getTickets() {
        return tickets;
    }

    public void setTickets(List<Ticket> tickets) {
        this.tickets = tickets;
    }
}
```

FILE: Ticket.java | JavaEntity

```java
package BoxOffice;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Tickets", schema = "{{schema}}")
public class Ticket {
    @Id
    @Column(name = "TicketId")
    private Integer ticketId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "EventId", nullable = false)
    private Event event;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "MemberId")
    private Member member;

    @Column(name = "Seats", nullable = false)
    private int seats;

    @Column(name = "Price", nullable = false)
    private BigDecimal price;

    public Integer getTicketId() {
        return ticketId;
    }

    public void setTicketId(Integer ticketId) {
        this.ticketId = ticketId;
    }

    public Event getEvent() {
        return event;
    }

    public void setEvent(Event event) {
        this.event = event;
    }

    public Member getMember() {
        return member;
    }

    public void setMember(Member member) {
        this.member = member;
    }

    public int getSeats() {
        return seats;
    }

    public void setSeats(int seats) {
        this.seats = seats;
    }

    public BigDecimal getPrice() {
        return price;
    }

    public void setPrice(BigDecimal price) {
        this.price = price;
    }
}
```

FILE: FindEventsWithGroupBookings.java | JavaQuery

```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindEventsWithGroupBookings {
    public static TypedQuery<Event> findEventsWithGroupBookings(EntityManager em) {
        return em.createQuery(
                "select e from Event e join e.tickets t where t.seats >= 4",
                Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery

```
select e from Event e join e.tickets t where t.seats >= 4
```

FILE: FindTicketHolders.java | JavaQuery

```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketHolders {
    public static Query findTicketHolders(EntityManager em) {
        return em.createQuery(
                "select t.ticketId, t.member.memberId from Ticket t");
    }
}
```

FILE: FindTicketHolders.jpql | JpqlQuery

```
select t.ticketId, t.member.memberId from Ticket t
```

FILE: FindRegularBuyers.java | JavaQuery

```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindRegularBuyers {
    public static TypedQuery<Member> findRegularBuyers(EntityManager em) {
        return em.createQuery(
                "select t.member from Ticket t where t.seats >= 2",
                Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery

```
select t.member from Ticket t where t.seats >= 2
```

FILE: FindFeaturedNames.java | JavaQuery

```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFeaturedNames {
    public static Query findFeaturedNames(EntityManager em) {
        return em.createNativeQuery(
                "SELECT TOP (2) u.[Name] "
                + "FROM ( "
                + "SELECT v.[Name] AS [Name] FROM {{schema}}.[Venues] v WHERE v.[City] = 'Brno' "
                + "UNION ALL "
                + "SELECT e.[Title] AS [Name] FROM {{schema}}.[Events] e WHERE e.[Capacity] >= 500 "
                + ") AS u "
                + "ORDER BY u.[Name] DESC");
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery

```sql
SELECT TOP (2) u.[Name]
FROM (
    SELECT v.[Name] AS [Name]
    FROM {{schema}}.[Venues] v
    WHERE v.[City] = 'Brno'
    UNION ALL
    SELECT e.[Title] AS [Name]
    FROM {{schema}}.[Events] e
    WHERE e.[Capacity] >= 500
) AS u
ORDER BY u.[Name] DESC
```

FILE: FindTicketBuyers.java | JavaQuery

```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketBuyers {
    public static Query findTicketBuyers(EntityManager em) {
        return em.createQuery(
                "select t.ticketId, m.fullName from Ticket t left join t.member m");
    }
}
```

FILE: FindTicketBuyers.jpql | JpqlQuery

```
select t.ticketId, m.fullName from Ticket t left join t.member m
```

FILE: FindAverageSeats.java | JavaQuery

```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAverageSeats {
    public static Query findAverageSeats(EntityManager em) {
        return em.createQuery(
                "select e.eventId, avg(t.seats) from Event e join e.tickets t group by e.eventId");
    }
}
```

FILE: FindAverageSeats.jpql | JpqlQuery

```
select e.eventId, avg(t.seats) from Event e join e.tickets t group by e.eventId
```

REPORT:

```json
{
  "model": "Claude Opus 5 (as delivered through this assistant interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package name: the instruction text says 'package Shop;' but immediately qualifies it as 'the namespace of the input where it has one', and the input namespace is BoxOffice; rule 5 (keep the input's names) wins, so every class uses package BoxOffice. Only the package spelling is at stake - all files share it, so the caller compiles them together unchanged.",
    "FindFeaturedNames: EclipseLink 5.0 has no JPQL support for set operations (UNION ALL) nor for LIMIT/OFFSET, so the query is issued with em.createNativeQuery in T-SQL instead. The JPQL 'limit 2' applies to the whole union, and in T-SQL a TOP placed on a branch of a UNION applies only to that branch, therefore the union is wrapped in a derived table and TOP (2) with ORDER BY ... DESC is applied to the union result. The ordering column is the single result column of the union (Name / Title), sorted descending under the database collation, which is the same ordering Hibernate produces against the same server.",
    "FindFeaturedNames returns one column, so each result row is the String value itself (the single-element select list of the source query) rather than an Object[]; a native query cannot be made to return one-element Object[] rows. No .jpql file is supplied for this query because its text is SQL, only the .sql file.",
    "The many-to-one associations keep fetch = LAZY although the persistence unit runs with eclipselink.weaving=false and no javaagent: with no indirection available EclipseLink reads the to-one value eagerly. The caller only reads basic attributes of Event and Member, so the rows and values are unaffected; the annotation is kept as in the input rather than changed to EAGER.",
    "FindTicketHolders is left as 't.member.memberId': EclipseLink, like Hibernate, builds a LEFT OUTER JOIN for a dereferenced many-to-one whose join column is nullable, so tickets without a member still appear with a null MemberId.",
    "FindTicketBuyers' Hibernate-only 'left join Member m on m = t.member' is written as the standard JPQL association join 'left join t.member m', which preserves the outer-join (null-preserving) semantics of the source query.",
    "FindAverageSeats keeps avg() in JPQL and drops the JPQL result alias 'as averageSeats' (JPA has no select-list aliases). The second column is the AVG of an INT column; both providers type it as a Double, so the row values are compared as numbers (SQL Server AVG over INT is exact/truncated integer arithmetic in both cases).",
    "Entities are mapped with field access (the @Id is on the field), the tables are addressed with the literal schema '{{schema}}', and no schema generation, validation, cascade or extra mapping is added; the bidirectional Event.tickets / Ticket.event pair uses mappedBy = \"event\" as in the input.",
    "No tools, no external sources and no context beyond this message were used; the documentation excerpts inside the message were read but not treated as consulted sources."
  ]
}
```