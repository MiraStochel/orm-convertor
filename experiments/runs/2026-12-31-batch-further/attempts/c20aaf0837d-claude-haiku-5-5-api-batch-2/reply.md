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
                select e
                from Event e
                join e.tickets t
                where t.seats >= 4
                """, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
select e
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
```jpql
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
                select t.member
                from Ticket t
                where t.seats >= 2
                """, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```jpql
select t.member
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
                SELECT TOP (2) [u].[Title]
                FROM (
                    SELECT [v].[Name] AS [Title]
                    FROM [{{schema}}].[Venues] AS [v]
                    WHERE [v].[City] = N'Brno'
                    UNION ALL
                    SELECT [e].[Title] AS [Title]
                    FROM [{{schema}}].[Events] AS [e]
                    WHERE [e].[Capacity] >= 500
                ) AS [u]
                ORDER BY [u].[Title] DESC
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT TOP (2) [u].[Title]
FROM (
    SELECT [v].[Name] AS [Title]
    FROM [{{schema}}].[Venues] AS [v]
    WHERE [v].[City] = N'Brno'
    UNION ALL
    SELECT [e].[Title] AS [Title]
    FROM [{{schema}}].[Events] AS [e]
    WHERE [e].[Capacity] >= 500
) AS [u]
ORDER BY [u].[Title] DESC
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
```jpql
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
                SELECT [e].[EventId] AS [EventId],
                       AVG(CAST([t].[Seats] AS FLOAT)) AS [averageSeats]
                FROM [{{schema}}].[Events] AS [e]
                INNER JOIN [{{schema}}].[Tickets] AS [t] ON [t].[EventId] = [e].[EventId]
                GROUP BY [e].[EventId]
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
SELECT [e].[EventId] AS [EventId],
       AVG(CAST([t].[Seats] AS FLOAT)) AS [averageSeats]
FROM [{{schema}}].[Events] AS [e]
INNER JOIN [{{schema}}].[Tickets] AS [t] ON [t].[EventId] = [e].[EventId]
GROUP BY [e].[EventId]
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package BoxOffice is kept for all classes; the persistence unit is built from the four entity classes Venue, Member, Event and Ticket.",
    "Field, getter and setter names are kept as in the input, including getCancelled for the boolean field cancelled; field access is used because @Id is placed on the fields.",
    "Because weaving is false, the LAZY fetch hints on the to-one associations of Event and Ticket are not honoured by EclipseLink, which loads them eagerly; the one-to-many tickets collection stays lazy through its value holder.",
    "FindEventsWithGroupBookings keeps the join without DISTINCT, so an event with several qualifying tickets appears several times, as Hibernate 7.4.5 returns it without DISTINCT.",
    "FindTicketHolders: t.member.memberId is rewritten as left join t.member m with m.memberId, so tickets without a member yield null as in Hibernate, where the foreign key is read directly.",
    "FindRegularBuyers keeps select t.member; tickets without a member are assumed to yield a null element, as Hibernate returns it.",
    "FindTicketBuyers: the join condition m = t.member is rewritten as left join t.member m, which gives the same rows and nulls for tickets without a member.",
    "FindFeaturedNames: JPQL has no UNION and LIMIT is not JPQL, so the query is translated to T-SQL native SQL with TOP (2) over a UNION ALL derived table. The source's ORDER BY e.title after the union is taken as ordering the combined titles in descending order; a column named Title is not in the first select of the union, so Hibernate's own SQL may be rejected by SQL Server, and the translation implements the evident intent instead.",
    "FindFeaturedNames returns one column, so each row is a scalar String from EclipseLink and from a native query, not an Object[]; the select list was not widened, and the caller is assumed to normalise the row shape.",
    "FindAverageSeats is translated to native SQL with CAST(... AS FLOAT) inside AVG, because SQL Server's AVG over INT returns an integer with truncation; Hibernate's avg over an integer argument is assumed to return a Double with the fraction, which the float result matches.",
    "The row order of queries without ORDER BY is not guaranteed by either side; the caller is assumed to compare rows independently of order, or to compare the sets.",
    "Columns are mapped with EclipseLink defaults: Integer to INT, boolean to BIT, LocalDateTime to DATETIME2, BigDecimal to DECIMAL; no precision or scale is set, since the mapped columns are only read.",
    "The schema placeholder {{schema}} is written in every @Table annotation and in every SQL text, JPQL and native query.",
    "Native queries use bracketed identifiers and an N'' string literal for the NVARCHAR comparison, and their SQL text is inlined in the Java method and stored in the matching .sql file.",
    "Each query runs in its own entity manager without a transaction, as the caller supplies; no Query or TypedQuery is executed inside the translated methods."
  ]
}
```