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
                "SELECT v.[Name] "
                + "FROM [{{schema}}].[Venues] v "
                + "WHERE v.[City] = N'Brno' "
                + "UNION ALL "
                + "SELECT x.[Title] "
                + "FROM (SELECT TOP (2) e.[Title] "
                + "FROM [{{schema}}].[Events] e "
                + "WHERE e.[Capacity] >= 500 "
                + "ORDER BY e.[Title] DESC) x");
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
FROM (SELECT TOP (2) e.[Title]
      FROM [{{schema}}].[Events] e
      WHERE e.[Capacity] >= 500
      ORDER BY e.[Title] DESC) x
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
                "SELECT e.[EventId], AVG(CAST(t.[Seats] AS float)) AS averageSeats "
                + "FROM [{{schema}}].[Events] e "
                + "INNER JOIN [{{schema}}].[Tickets] t ON t.[EventId] = e.[EventId] "
                + "GROUP BY e.[EventId]");
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
SELECT e.[EventId], AVG(CAST(t.[Seats] AS float)) AS averageSeats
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
    "A system reminder from the interface carrying the user's e-mail address: ignored and not used anywhere in the answer.",
    "An environment description from the interface (working directory, platform, shell, current date, model name): ignored, except that the model name is taken from it for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of Hibernate ORM 7 and EclipseLink 5 behaviour.",
    "The package of the input (BoxOffice) is kept for all entity and query classes.",
    "The entity mappings are plain Jakarta Persistence and are kept unchanged. Without weaving, EclipseLink loads the LAZY many-to-one associations eagerly, which does not change any returned row.",
    "findEventsWithGroupBookings: Hibernate 6+/7 filters duplicate entity instances in memory when a query returns entities and its joins can multiply rows. Each Event therefore appears once even with several matching tickets. EclipseLink does not filter, so DISTINCT is added.",
    "findRegularBuyers: Hibernate treats the path t.member in the select list as an inner join, so tickets without a member give no row, and it also filters duplicate Member instances. It is translated as an explicit inner join with DISTINCT.",
    "findTicketHolders: Hibernate reads t.member.memberId from the foreign key column Tickets.MemberId without a join, so tickets without a member are returned with null. It is translated with a LEFT JOIN so that EclipseLink cannot drop those rows through an inner join.",
    "findFeaturedNames: in the HQL grammar the trailing ORDER BY and LIMIT belong to the last operand of the UNION ALL, not to the whole union. The result is all venue names in Brno plus the top 2 titles (descending) of events with capacity >= 500.",
    "findFeaturedNames is written as native T-SQL because JPQL has no row limit inside one branch of a union. It therefore has a .sql file and no .jpql file.",
    "findTicketBuyers: the entity join 'left join Member m on m = t.member' is rewritten as the equivalent 'left join t.member m'. Tickets without a member are kept with a null name.",
    "findAverageSeats: on SQL Server Hibernate renders avg over an integer attribute as avg(cast(Seats as float)) and returns an exact Double. EclipseLink's AVG(t.seats) would send AVG over the INT column, which SQL Server computes as a truncated integer.",
    "findAverageSeats is written as native T-SQL with the same cast, because I was not sure how EclipseLink 5.0.0 renders a JPQL CAST type on SQL Server. It has a .sql file and no .jpql file. Its rows are Object[] { Integer, Double } as delivered by the JDBC driver.",
    "Queries with one select item (findFeaturedNames) return one scalar value per row rather than an Object[], as the Hibernate source query does.",
    "No source query has an ORDER BY over its whole result, so row order is unspecified in both ORMs. I assume the caller compares rows irrespective of order.",
    "The JPQL files are named after the query class (for example FindTicketHolders.jpql), and the SQL files likewise.",
    "In native SQL the schema is written as [{{schema}}], as in the DDL of the task. In the annotations it is written as schema = \"{{schema}}\", as in the input."
  ]
}
```