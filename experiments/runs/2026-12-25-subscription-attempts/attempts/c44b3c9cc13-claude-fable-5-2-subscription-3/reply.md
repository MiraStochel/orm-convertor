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
        String jpql = "select e from Event e join e.tickets t where t.seats >= 4";
        return em.createQuery(jpql, Event.class);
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
        String jpql = "select t.ticketId, m.memberId from Ticket t left join t.member m";
        return em.createQuery(jpql);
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
        String jpql = "select m from Ticket t join t.member m where t.seats >= 2";
        return em.createQuery(jpql, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```
select m from Ticket t join t.member m where t.seats >= 2
```

FILE: FindFeaturedNames.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFeaturedNames {
    public static Query findFeaturedNames(EntityManager em) {
        String sql = """
                SELECT v.[Name]
                FROM [{{schema}}].[Venues] AS v
                WHERE v.[City] = N'Brno'
                UNION ALL
                SELECT f.[Title]
                FROM (
                    SELECT TOP (2) e.[Title]
                    FROM [{{schema}}].[Events] AS e
                    WHERE e.[Capacity] >= 500
                    ORDER BY e.[Title] DESC
                ) AS f
                """;
        return em.createNativeQuery(sql);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT v.[Name]
FROM [{{schema}}].[Venues] AS v
WHERE v.[City] = N'Brno'
UNION ALL
SELECT f.[Title]
FROM (
    SELECT TOP (2) e.[Title]
    FROM [{{schema}}].[Events] AS e
    WHERE e.[Capacity] >= 500
    ORDER BY e.[Title] DESC
) AS f
```

FILE: FindTicketBuyers.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketBuyers {
    public static Query findTicketBuyers(EntityManager em) {
        String jpql = "select t.ticketId, m.fullName from Ticket t left join t.member m";
        return em.createQuery(jpql);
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
        String jpql = "select e.eventId, avg(cast(t.seats as float)) as averageSeats from Event e join e.tickets t group by e.eventId";
        return em.createQuery(jpql);
    }
}
```

FILE: FindAverageSeats.jpql | JpqlQuery
```
select e.eventId, avg(cast(t.seats as float)) as averageSeats from Event e join e.tickets t group by e.eventId
```

REPORT:
```json
{
  "model": "Fable 5.2 (model ID claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached system reminder holding the user's account e-mail address; it was ignored and is not reproduced here.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); it was ignored except for the model name reported above."
  ],
  "assumptions": [
    "Nothing was run or compiled; the translation rests on what I know of Hibernate ORM 7.4.5.Final and EclipseLink 5.0.0.",
    "The package of the input, BoxOffice, is kept for all classes, because the task says to use the namespace of the input where it has one.",
    "Entities: the mappings are unchanged except that referencedColumnName is written out on the join columns. The schema is written as schema = \"{{schema}}\" exactly as in the input. FetchType.LAZY on the many-to-one attributes is kept; with weaving off EclipseLink loads them eagerly, which changes no result row.",
    "findEventsWithGroupBookings: Hibernate returns one Event per matching ticket and does not remove duplicates for a plain (non-fetch) join. The same JPQL is kept, on the assumption that EclipseLink adds no DISTINCT to a JPQL query that does not ask for one.",
    "findTicketHolders: Hibernate reads t.member.memberId from the foreign key column Tickets.MemberId without a join, so tickets without a member are returned with NULL. EclipseLink may turn the same path into an inner join and drop those tickets, so it is written as an explicit LEFT JOIN t.member m selecting m.memberId. The foreign key constraint makes that value equal to the foreign key value.",
    "findRegularBuyers: Hibernate treats the implicit join of 'select t.member' as an inner join, so tickets without a member give no row and duplicates are kept. It is written as an explicit inner join 'join t.member m'.",
    "findFeaturedNames: in HQL a trailing 'order by ... limit' belongs to the last operand of the union, not to the whole union (the order by uses the alias e of the second branch). The result is therefore every venue name in Brno plus the top 2 event titles with capacity >= 500 by title descending.",
    "findFeaturedNames is written as native T-SQL, because EclipseLink JPQL has no LIMIT and no ORDER BY inside a union operand, and setMaxResults would limit the whole union. A .sql file is supplied for it and no .jpql file, since no JPQL text exists for this query.",
    "findFeaturedNames returns each row as a single String value, not an Object[], on the assumption that an EclipseLink native query with one column does so, as Hibernate and EclipseLink JPQL do for a single select item.",
    "findTicketBuyers: the entity join 'left join Member m on m = t.member' is written as the equivalent association join 'left join t.member m', giving the same LEFT OUTER JOIN on MemberId.",
    "findAverageSeats: Hibernate's SQL Server dialect renders avg over an integer as avg(cast(Seats as float)) and returns a Double. A plain AVG(Seats) in EclipseLink would be SQL Server integer averaging and truncate, so the JPQL uses avg(cast(t.seats as float)). This assumes EclipseLink's JPQL accepts CAST and a scalar expression inside an aggregate.",
    "None of the queries has an outer ORDER BY, so row order is not defined by the source and I assume rows are compared without regard to order. Ties in the top 2 of findFeaturedNames are as undetermined as in the source."
  ]
}
```