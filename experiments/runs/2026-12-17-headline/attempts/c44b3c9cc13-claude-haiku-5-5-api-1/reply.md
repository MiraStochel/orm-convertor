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

FILE: findEventsWithGroupBookings.jpql | JpqlQuery
```text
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

FILE: findTicketHolders.jpql | JpqlQuery
```text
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

FILE: findRegularBuyers.jpql | JpqlQuery
```text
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
                SELECT TOP (2) [u].[Label]
                FROM (
                    SELECT [v].[Name] AS [Label]
                    FROM [{{schema}}].[Venues] AS [v]
                    WHERE [v].[City] = N'Brno'
                    UNION ALL
                    SELECT [e].[Title] AS [Label]
                    FROM [{{schema}}].[Events] AS [e]
                    WHERE [e].[Capacity] >= 500
                ) AS [u]
                ORDER BY [u].[Label] DESC
                """);
    }
}
```

FILE: findFeaturedNames.sql | SqlQuery
```sql
SELECT TOP (2) [u].[Label]
FROM (
    SELECT [v].[Name] AS [Label]
    FROM [{{schema}}].[Venues] AS [v]
    WHERE [v].[City] = N'Brno'
    UNION ALL
    SELECT [e].[Title] AS [Label]
    FROM [{{schema}}].[Events] AS [e]
    WHERE [e].[Capacity] >= 500
) AS [u]
ORDER BY [u].[Label] DESC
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

FILE: findTicketBuyers.jpql | JpqlQuery
```text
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
        return em.createQuery("""
                select e.eventId, avg(t.seats) as averageSeats
                from Event e
                join e.tickets t
                group by e.eventId
                """);
    }
}
```

FILE: findAverageSeats.jpql | JpqlQuery
```text
select e.eventId, avg(t.seats) as averageSeats
from Event e
join e.tickets t
group by e.eventId
```

REPORT:
```json
{
  "model": "Claude by Anthropic",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package is BoxOffice, as in the input; the entity classes, the query classes and the JPQL/SQL files all use it.",
    "Entity mappings are kept as in the input: EclipseLink reads the jakarta.persistence annotations on fields (field access, since @Id sits on the fields); Event.getCancelled and the boolean field are kept as written.",
    "Hibernate 7.4.5 renders a select-clause navigation to a nullable to-one association (t.member) as a left outer join, so tickets without a member yield null rather than being dropped. The translation therefore uses explicit 'left join t.member m' in findTicketHolders, findRegularBuyers and findTicketBuyers, which yields the same rows in EclipseLink. If Hibernate in fact dropped these rows, findRegularBuyers would need an inner join instead.",
    "findTicketBuyers used 'left join Member m on m = t.member'; it is rewritten as the association join 'left join t.member m', which yields the same rows (one per ticket, member fields null when the FK is null).",
    "findTicketHolders used 't.member.memberId'; it is rewritten as 'left join t.member m' selecting m.memberId, so the member id is null for tickets without a member and the row count is unchanged.",
    "findFeaturedNames cannot be expressed in JPQL: JPQL has no UNION and no LIMIT. It is translated as native T-SQL on SQL Server 2022: the union of both selects is placed in a derived table, the ORDER BY applies to the whole union, and SELECT TOP (2) replaces LIMIT 2. The result column is named Label. The table names are written with the schema placeholder {{schema}} in brackets.",
    "The string literal 'Brno' is written as N'Brno' because the City column is NVARCHAR; for ASCII data the comparison is the same.",
    "Ordering by the title or name strings depends on the database collation, which is the same for the source and the translation because both sort in SQL Server.",
    "findFeaturedNames is a native query: its Java file carries the SQL text inline and the same SQL is given in findFeaturedNames.sql. No JpqlQuery file is written for it.",
    "A single-column native query returns each row as a scalar (String), as Hibernate does for a single select item, not as an Object[]; the caller must treat it that way.",
    "findEventsWithGroupBookings keeps the plain join without DISTINCT, so an event appears once per matching ticket, as in Hibernate 7.4.5.",
    "findAverageSeats keeps the 'as averageSeats' result alias; avg over an int column returns Double in both Hibernate and EclipseLink.",
    "Names of .jpql files use the method name (for example findEventsWithGroupBookings.jpql), and the .sql file uses the method name as well.",
    "The entity name Member is not used as a JPQL identifier, because MEMBER is a reserved word in JPQL; the queries reach Member through the association path t.member.",
    "DATETIME2(0) is mapped to java.time.LocalDateTime and BIT to boolean, as in the input; EclipseLink supports both natively.",
    "No persistence.xml, configuration or connection string is written, as required."
  ]
}
```