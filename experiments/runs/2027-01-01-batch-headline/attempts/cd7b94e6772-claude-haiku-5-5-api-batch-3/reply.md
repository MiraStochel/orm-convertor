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
        String jpql = """
                select e
                from Event e
                join e.tickets t
                where t.seats >= 4
                """;
        return em.createQuery(jpql, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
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
        String jpql = """
                select t.ticketId, m.memberId
                from Ticket t
                left join t.member m
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindTicketHolders.jpql | JpqlQuery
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
        String jpql = """
                select m
                from Ticket t
                left join t.member m
                where t.seats >= 2
                """;
        return em.createQuery(jpql, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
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
        String sql = """
                SELECT u.Label
                FROM (
                    SELECT v.Name AS Label
                    FROM {{schema}}.Venues AS v
                    WHERE v.City = 'Brno'
                    UNION ALL
                    SELECT e.Title AS Label
                    FROM {{schema}}.Events AS e
                    WHERE e.Capacity >= 500
                ) AS u
                ORDER BY u.Label DESC
                OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT u.Label
FROM (
    SELECT v.Name AS Label
    FROM {{schema}}.Venues AS v
    WHERE v.City = 'Brno'
    UNION ALL
    SELECT e.Title AS Label
    FROM {{schema}}.Events AS e
    WHERE e.Capacity >= 500
) AS u
ORDER BY u.Label DESC
OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY
```

FILE: FindTicketBuyers.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketBuyers {
    public static Query findTicketBuyers(EntityManager em) {
        String jpql = """
                select t.ticketId, m.fullName
                from Ticket t
                left join t.member m
                """;
        return em.createQuery(jpql);
    }
}
```

FILE: FindTicketBuyers.jpql | JpqlQuery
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
        String sql = """
                SELECT e.EventId, AVG(CAST(t.Seats AS FLOAT)) AS averageSeats
                FROM {{schema}}.Events AS e
                INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
                GROUP BY e.EventId
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
SELECT e.EventId, AVG(CAST(t.Seats AS FLOAT)) AS averageSeats
FROM {{schema}}.Events AS e
INNER JOIN {{schema}}.Tickets AS t ON t.EventId = e.EventId
GROUP BY e.EventId
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not available to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity classes are already jakarta.persistence annotated and are kept as they are; the only schema reference is {{schema}} in @Table, as in the input. Field access applies because @Id sits on the fields.",
    "The package BoxOffice of the input is kept for all files.",
    "FindFeaturedNames is translated as native T-SQL: JPQL/EclipseLink has no UNION ALL and no LIMIT. The union is wrapped in a derived table and ordered by its single column with OFFSET 0 ROWS FETCH NEXT 2 ROWS ONLY, so the ordering and the limit apply to the whole union as in the source. Ties have equal values, so their order does not change the rows.",
    "FindAverageSeats is translated as native T-SQL: AVG over an int column on SQL Server truncates, so the seats are cast to FLOAT to give the exact Double average that the JPA avg function declares. This assumes Hibernate 7.4.5 returns the exact average and not a truncated value.",
    "FindTicketHolders: t.member.memberId is rewritten as left join t.member m with m.memberId. Hibernate reads the foreign key without a join, so tickets with no member give null; the left join gives the same null and keeps every ticket.",
    "FindRegularBuyers: select t.member is rewritten as select m from Ticket t left join t.member m. I assume Hibernate renders the select-clause implicit join as a left join, so tickets with no member yield a null element; the explicit left join gives the same rows.",
    "FindTicketBuyers: the ON clause 'm = t.member' is rewritten as left join t.member m, which has the same join condition (Members.MemberId = Tickets.MemberId) and avoids entity comparison in ON.",
    "FindEventsWithGroupBookings keeps its JPQL; no DISTINCT is added, so a event is returned once per matching ticket, as Hibernate 6/7 does without fetch joins.",
    "Single-column results (FindFeaturedNames, and the JPQL queries that select one entity) come back as scalars or entities, not Object[]; the caller is assumed to normalise them the same way for both providers.",
    "Each JPQL or SQL text is kept in a Java text block in the query file and repeated in the JpqlQuery or SqlQuery file; the Java file is the one that runs.",
    "JpqlQuery and SqlQuery file names use the class name (for example FindTicketBuyers.jpql), matching the class of the query file.",
    "No tools, searches, sources or outside context were used; the lists above are empty for that reason."
  ]
}
```