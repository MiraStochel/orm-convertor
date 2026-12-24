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
    @JoinColumn(name = "VenueId", referencedColumnName = "VenueId", nullable = false)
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
    @JoinColumn(name = "EventId", referencedColumnName = "EventId", nullable = false)
    private Event event;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "MemberId", referencedColumnName = "MemberId")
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
                select e
                from Ticket t
                join t.event e
                where t.seats >= 4
                """, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
select e
from Ticket t
join t.event e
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
                select m
                from Ticket t
                join t.member m
                where t.seats >= 2
                """, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```
select m
from Ticket t
join t.member m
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
                SELECT v.[Name]
                FROM [{{schema}}].[Venues] v
                WHERE v.[City] = N'Brno'
                UNION ALL
                SELECT x.[Title]
                FROM (
                    SELECT TOP (2) e.[Title]
                    FROM [{{schema}}].[Events] e
                    WHERE e.[Capacity] >= 500
                    ORDER BY e.[Title] DESC
                ) x
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT v.[Name]
FROM [{{schema}}].[Venues] v
WHERE v.[City] = N'Brno'
UNION ALL
SELECT x.[Title]
FROM (
    SELECT TOP (2) e.[Title]
    FROM [{{schema}}].[Events] e
    WHERE e.[Capacity] >= 500
    ORDER BY e.[Title] DESC
) x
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
                SELECT e.[EventId], AVG(CAST(t.[Seats] AS float)) AS [averageSeats]
                FROM [{{schema}}].[Events] e
                INNER JOIN [{{schema}}].[Tickets] t ON t.[EventId] = e.[EventId]
                GROUP BY e.[EventId]
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
SELECT e.[EventId], AVG(CAST(t.[Seats] AS float)) AS [averageSeats]
FROM [{{schema}}].[Events] e
INNER JOIN [{{schema}}].[Tickets] t ON t.[EventId] = e.[EventId]
GROUP BY e.[EventId]
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder attached by the interface carrying the user's account e-mail address; ignored and not used in the translation.",
    "Environment information supplied by the interface (working directory, platform, shell, OS version, current date, model name); ignored, except the model name used in this report."
  ],
  "assumptions": [
    "Package: the input declares package BoxOffice, so every file keeps 'package BoxOffice;' (the namespace of the input) instead of the example name Shop.",
    "Nothing was compiled or run; the behaviour of Hibernate ORM 7.4.5 and EclipseLink 5.0.0 described here is from knowledge, not from a test.",
    "Entities: field access is kept. FetchType.LAZY is kept on the many-to-one mappings; with eclipselink.weaving=false EclipseLink reverts them to eager loading, which changes the number of SQL statements but not the mapped tables or the rows. referencedColumnName was added to the join columns only to make the target column explicit.",
    "findEventsWithGroupBookings: Hibernate returns one Event per matching ticket (duplicates kept, since a plain join is not de-duplicated). The query is rooted at Ticket and joins the to-one t.event, so EclipseLink returns exactly one Event per ticket with seats >= 4 and cannot add an implicit DISTINCT for a to-many join. Tickets.EventId is NOT NULL with a foreign key, so the row set equals the source's.",
    "findTicketHolders: Hibernate resolves t.member.memberId to the foreign key column Tickets.MemberId without a join, so tickets without a member are returned with NULL. EclipseLink might render that path as an inner join and drop those rows, so the translation uses 'left join t.member m' and selects m.memberId; the foreign key guarantees the same values.",
    "findRegularBuyers: the implicit join of 'select t.member' is an inner join in Hibernate (tickets without a member are dropped, one Member per ticket, duplicates kept). It is written as an explicit inner join 'join t.member m' with the same semantics.",
    "findFeaturedNames: in the HQL grammar the trailing 'order by e.title desc limit 2' belongs to the last branch of the union, not to the whole union. The result is therefore all names of venues in Brno plus the top 2 titles (by title descending) of events with capacity >= 500. EclipseLink JPQL has no LIMIT inside a union branch, so the query is native T-SQL with the second branch as a derived table using TOP (2) ... ORDER BY. If titles tie at the cut-off, which of the tied rows is returned is not determined, in the source as in the translation.",
    "findAverageSeats: Hibernate renders avg over an integer attribute as avg(cast(Seats as float)) and returns a Double, whereas plain AVG over an INT column in SQL Server is an integer average. The query is native T-SQL with AVG(CAST(Seats AS float)), expected to return Object[]{Integer, Double} per row.",
    "Native queries: for the two native queries only the Java file and the .sql file (role SqlQuery) are supplied and no .jpql file, because no JPQL text exists for them. EclipseLink is expected to return the single column of findFeaturedNames as the String value itself per row (as a single-item JPQL select does) and the two columns of findAverageSeats as Object[]. The native SQL contains no '?' or '#' characters, which EclipseLink would read as parameter markers.",
    "findTicketBuyers: the entity join 'left join Member m on m = t.member' is equivalent to the association join 'left join t.member m', which is used.",
    "Row order: none of the source queries defines an order for its final result, so the row order is assumed not to be part of the comparison.",
    "The placeholder {{schema}} is assumed to be replaced by a regular identifier that is valid both unquoted (as EclipseLink renders the @Table schema) and inside square brackets (in the native SQL)."
  ]
}
```