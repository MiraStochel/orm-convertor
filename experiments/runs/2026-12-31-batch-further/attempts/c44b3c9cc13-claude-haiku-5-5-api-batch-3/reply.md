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
```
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
                left join t.member m
                where t.seats >= 2
                """, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```
select m
from Ticket t
left join t.member m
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
                SELECT [FeaturedName]
                FROM (
                    SELECT v.[Name] AS [FeaturedName]
                    FROM [{{schema}}].[Venues] v
                    WHERE v.[City] = N'Brno'
                    UNION ALL
                    SELECT e.[Title]
                    FROM [{{schema}}].[Events] e
                    WHERE e.[Capacity] >= 500
                ) AS featured
                ORDER BY [FeaturedName] DESC
                OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT [FeaturedName]
FROM (
    SELECT v.[Name] AS [FeaturedName]
    FROM [{{schema}}].[Venues] v
    WHERE v.[City] = N'Brno'
    UNION ALL
    SELECT e.[Title]
    FROM [{{schema}}].[Events] e
    WHERE e.[Capacity] >= 500
) AS featured
ORDER BY [FeaturedName] DESC
OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY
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
                SELECT e.[EventId], AVG(CAST(t.[Seats] AS FLOAT)) AS [averageSeats]
                FROM [{{schema}}].[Events] e
                INNER JOIN [{{schema}}].[Tickets] t ON t.[EventId] = e.[EventId]
                GROUP BY e.[EventId]
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
SELECT e.[EventId], AVG(CAST(t.[Seats] AS FLOAT)) AS [averageSeats]
FROM [{{schema}}].[Events] e
INNER JOIN [{{schema}}].[Tickets] t ON t.[EventId] = e.[EventId]
GROUP BY e.[EventId]
```

REPORT:

```json
{
  "model": "Claude, an Anthropic large language model (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package stays BoxOffice, the namespace of the input; the Shop example name was not used.",
    "The schema placeholder {{schema}} is written in every @Table annotation and every SQL text.",
    "Entity classes are translated with field access (annotations on fields); the boolean getter getCancelled is kept as the input has it.",
    "FindEventsWithGroupBookings and FindRegularBuyers keep no DISTINCT, so duplicate entities appear as they do in Hibernate's join results.",
    "FindRegularBuyers: Hibernate's implicit join in the select clause is assumed to behave as a left join, so tickets without a member yield a null element. If Hibernate used an inner join, those null rows would be missing; this is the least certain point of the translation.",
    "FindTicketHolders: t.member.memberId is rewritten as left join t.member m with m.memberId. Hibernate reads the foreign-key column directly, so both give null for tickets without a member and the same value otherwise, because the foreign key guarantees the member exists.",
    "FindTicketBuyers: the entity comparison in 'left join Member m on m = t.member' is rewritten as 'left join t.member m', which matches the same member row per ticket and yields null when there is none.",
    "FindFeaturedNames uses UNION ALL, ORDER BY and LIMIT, none of which JPQL supports, so it is a native SQL query. The ORDER BY applies to the combined column, and the limit of 2 is written as OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY. The query is written with a text block inside the Java file and also as FindFeaturedNames.sql.",
    "FindFeaturedNames is a single-column native query, so EclipseLink returns each row as a scalar object, not as Object[] as the caller's description says. The caller must accept the scalar form for this query.",
    "FindFeaturedNames has no JpqlQuery file because it has no JPQL text.",
    "FindAverageSeats is a native SQL query. SQL Server's AVG on an integer column truncates, while Hibernate's avg returns a Double for integer arguments, so Seats is cast to FLOAT, which gives a Double in JDBC.",
    "FindAverageSeats keeps the column alias averageSeats in the SQL. The JPQL alias was dropped in the earlier draft, but since this query is native the alias is kept.",
    "Multi-column native results are returned by EclipseLink as Object[], with elements in select-list order, as the caller expects.",
    "The JPQL text is written inline in each Java file and repeated in its .jpql file; the two are identical."
  ]
}
```