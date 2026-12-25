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
        return em.createQuery("""
                select distinct e
                from Event e
                join e.tickets t
                where t.seats >= 4
                """, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
select distinct e
from Event e
join e.tickets t
where t.seats >= 4
```

FILE: FindTicketHolders.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketHolders {
    public static Query findTicketHolders(EntityManager em) {
        return em.createQuery("""
                select t.ticketId, m.memberId
                from Ticket t
                left join t.member m
                """);
    }
}
```

FILE: FindTicketHolders.jpql | JpqlQuery
```
select t.ticketId, m.memberId
from Ticket t
left join t.member m
```

FILE: FindRegularBuyers.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindRegularBuyers {
    public static TypedQuery<Member> findRegularBuyers(EntityManager em) {
        return em.createQuery("""
                select distinct t.member
                from Ticket t
                where t.seats >= 2
                """, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```
select distinct t.member
from Ticket t
where t.seats >= 2
```

FILE: FindFeaturedNames.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFeaturedNames {
    public static Query findFeaturedNames(EntityManager em) {
        return em.createNativeQuery("""
                SELECT v.[Name] AS [name]
                FROM [{{schema}}].[Venues] v
                WHERE v.[City] = N'Brno'
                UNION ALL
                SELECT g.[Title]
                FROM (
                    SELECT TOP (2) e.[Title]
                    FROM [{{schema}}].[Events] e
                    WHERE e.[Capacity] >= 500
                    ORDER BY e.[Title] DESC
                ) g
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT v.[Name] AS [name]
FROM [{{schema}}].[Venues] v
WHERE v.[City] = N'Brno'
UNION ALL
SELECT g.[Title]
FROM (
    SELECT TOP (2) e.[Title]
    FROM [{{schema}}].[Events] e
    WHERE e.[Capacity] >= 500
    ORDER BY e.[Title] DESC
) g
```

FILE: FindTicketBuyers.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketBuyers {
    public static Query findTicketBuyers(EntityManager em) {
        return em.createQuery("""
                select t.ticketId, m.fullName
                from Ticket t
                left join t.member m
                """);
    }
}
```

FILE: FindTicketBuyers.jpql | JpqlQuery
```
select t.ticketId, m.fullName
from Ticket t
left join t.member m
```

FILE: FindAverageSeats.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAverageSeats {
    public static Query findAverageSeats(EntityManager em) {
        return em.createNativeQuery("""
                SELECT e.[EventId] AS [eventId], AVG(CAST(t.[Seats] AS float)) AS [averageSeats]
                FROM [{{schema}}].[Events] e
                INNER JOIN [{{schema}}].[Tickets] t ON t.[EventId] = e.[EventId]
                GROUP BY e.[EventId]
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
SELECT e.[EventId] AS [eventId], AVG(CAST(t.[Seats] AS float)) AS [averageSeats]
FROM [{{schema}}].[Events] e
INNER JOIN [{{schema}}].[Tickets] t ON t.[EventId] = e.[EventId]
GROUP BY e.[EventId]
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface carrying the user's email address; ignored and not used in the translation.",
    "An environment block supplied by the interface (working directory, platform, shell, OS version, current date, model name and ID, agent identity); ignored except for the model name reported here."
  ],
  "assumptions": [
    "Nothing was compiled or run; every statement about Hibernate and EclipseLink behaviour below comes from knowledge of the two products, not from a test.",
    "Package: the input uses the package BoxOffice, so all files stay in package BoxOffice, not Shop.",
    "Entities are unchanged from the input. With weaving off, EclipseLink loads the LAZY many-to-one associations eagerly; this does not change the rows or attribute values.",
    "findEventsWithGroupBookings: Hibernate 7 removes duplicate entity instances in memory when a query that joins a collection returns entities, so the source returns each Event once. EclipseLink would return one Event per matching ticket, so DISTINCT was added.",
    "findRegularBuyers: Hibernate inner-joins t.member and also removes duplicate entities when the selected entity is not the query root, so each Member is returned once and tickets without a member are dropped. EclipseLink inner-joins as well but keeps duplicates, so DISTINCT was added.",
    "findTicketHolders: Hibernate reads t.member.memberId from the foreign key column Tickets.MemberId without a join, so tickets without a member are returned with null. EclipseLink may inner-join for this path, so an explicit left join is used; the foreign key guarantees the same value.",
    "findTicketBuyers: the left entity join with ON m = t.member is written as the equivalent relationship join, left join t.member m.",
    "findFeaturedNames: in HQL the trailing order by and limit bind to the last branch of the union, not to the whole union. The result is therefore all venue names in Brno plus the first 2 event titles, by title descending, among events with capacity >= 500. EclipseLink JPQL cannot put an ordered, limited branch inside a union, so the query is native T-SQL with TOP (2) and ORDER BY in a derived table. If titles tie at the cut-off, the two returned values are still the same as in Hibernate.",
    "findAverageSeats: Hibernate's SQL Server dialect renders avg over an integer as avg(cast(Seats as float)) and returns a Double. EclipseLink would emit AVG over the int column, which SQL Server truncates to an integer. The query is therefore native T-SQL with the same cast; it returns Integer and Double per row.",
    "The two native queries have a .sql file and no .jpql file, because no JPQL text exists for them.",
    "findFeaturedNames selects one column, so EclipseLink returns each row as a single String value rather than an Object[], as Hibernate also does for a single select item.",
    "No query has an overall ORDER BY, so the row order is not defined on either side; the comparison is assumed to ignore row order.",
    "The literal N'Brno' is compared under the column's case-insensitive collation and matches the same rows as the literal 'Brno' in the Hibernate SQL."
  ]
}
```