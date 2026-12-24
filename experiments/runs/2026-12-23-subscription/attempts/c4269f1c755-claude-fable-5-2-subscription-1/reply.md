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
                "select distinct e from Event e join e.tickets t where t.seats >= 4",
                Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
select distinct e from Event e join e.tickets t where t.seats >= 4
```

FILE: FindTicketHolders.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketHolders {
    public static Query findTicketHolders(EntityManager em) {
        return em.createQuery(
                "select t.ticketId, m.memberId from Ticket t left join t.member m");
    }
}
```

FILE: FindTicketHolders.jpql | JpqlQuery
```
select t.ticketId, m.memberId from Ticket t left join t.member m
```

FILE: FindRegularBuyers.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindRegularBuyers {
    public static TypedQuery<Member> findRegularBuyers(EntityManager em) {
        return em.createQuery(
                "select distinct m from Ticket t join t.member m where t.seats >= 2",
                Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```
select distinct m from Ticket t join t.member m where t.seats >= 2
```

FILE: FindFeaturedNames.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFeaturedNames {
    public static Query findFeaturedNames(EntityManager em) {
        return em.createNativeQuery(
                "SELECT v.[Name] AS [name] FROM [{{schema}}].[Venues] AS v WHERE v.[City] = N'Brno' "
                + "UNION ALL "
                + "SELECT g.[Title] FROM (SELECT TOP (2) e.[Title] FROM [{{schema}}].[Events] AS e "
                + "WHERE e.[Capacity] >= 500 ORDER BY e.[Title] DESC) AS g");
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT v.[Name] AS [name] FROM [{{schema}}].[Venues] AS v WHERE v.[City] = N'Brno' UNION ALL SELECT g.[Title] FROM (SELECT TOP (2) e.[Title] FROM [{{schema}}].[Events] AS e WHERE e.[Capacity] >= 500 ORDER BY e.[Title] DESC) AS g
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
        return em.createNativeQuery(
                "SELECT e.[EventId] AS [eventId], AVG(CAST(t.[Seats] AS float)) AS [averageSeats] "
                + "FROM [{{schema}}].[Events] AS e "
                + "INNER JOIN [{{schema}}].[Tickets] AS t ON t.[EventId] = e.[EventId] "
                + "GROUP BY e.[EventId]");
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
SELECT e.[EventId] AS [eventId], AVG(CAST(t.[Seats] AS float)) AS [averageSeats] FROM [{{schema}}].[Events] AS e INNER JOIN [{{schema}}].[Tickets] AS t ON t.[EventId] = e.[EventId] GROUP BY e.[EventId]
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "Account context attached by the interface (the user's e-mail address): ignored, not used in the translation.",
    "Environment description attached by the interface (agent identity, working directory, operating system, shell, current date, model name): ignored, except the model name, which is used in this report only.",
    "The earlier answer and the result of its check, both given in this message: used to correct findEventsWithGroupBookings and findRegularBuyers."
  ],
  "assumptions": [
    "Nothing was compiled or run by me; every statement about Hibernate or EclipseLink behaviour below comes from knowledge of the two products and from the check result quoted in the message, not from a test of my own.",
    "Package: the input declares package BoxOffice, so all files keep BoxOffice ('the namespace of the input where it has one') instead of Shop.",
    "Entity mappings are unchanged. With eclipselink.weaving=false the LAZY many-to-one associations are loaded eagerly by EclipseLink; this changes no row and no attribute value.",
    "findEventsWithGroupBookings: the check showed that the earlier version, which returned one Event per qualifying ticket, differs from the source. I assume the cause is that Hibernate 7 removes duplicate entity instances from the result list in memory when a query selects an entity over a collection join and cannot prove the rows unique, so each Event with at least one ticket of 4 or more seats comes back once. The query now uses SELECT DISTINCT to return each such Event once.",
    "findRegularBuyers: Hibernate turns the implicit path t.member in the select list into an inner join, so tickets without a member are excluded. I assume the same in-memory removal of duplicates applies because the selected entity is not the query root, so each Member comes back once. The query now uses an explicit inner join with SELECT DISTINCT.",
    "In both DISTINCT queries the select list includes the primary key, so DISTINCT merges only rows of the same entity; the case-insensitive collation cannot merge different entities.",
    "findTicketHolders: Hibernate reads t.member.memberId from the foreign key column Tickets.MemberId without a join, so tickets without a member are returned with NULL. EclipseLink would inner join Members for this path and drop those tickets, so the query uses an explicit LEFT JOIN and selects m.memberId.",
    "findFeaturedNames: in HQL the trailing 'order by e.title desc limit 2' belongs to the second branch of the union only, so the result is every Brno venue name plus the two highest event titles among events with capacity >= 500. EclipseLink JPQL has no limit for a single union branch, so the query is native T-SQL (TOP (2) with ORDER BY in a derived table). If titles tie at the limit, either choice yields the same title values.",
    "findTicketBuyers: 'left join Member m on m = t.member' is the same join as 'left join t.member m', which is used.",
    "findAverageSeats: Hibernate's SQL Server dialect renders avg over an integer column as avg(cast(... as float)) and returns a Double. EclipseLink would emit AVG over the INT column, which SQL Server truncates to an integer. The query is therefore native T-SQL with the same cast and returns Integer and Double per row.",
    "The two native queries have a .sql file and no .jpql file, because they have no JPQL text.",
    "findFeaturedNames selects one column, so each row is the bare String value, as in Hibernate, not an Object[] of length 1.",
    "No source query has a top-level ORDER BY, so the order of the rows is unspecified in both products; rows are assumed to be compared regardless of order."
  ]
}
```