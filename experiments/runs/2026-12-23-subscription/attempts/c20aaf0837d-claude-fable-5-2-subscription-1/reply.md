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
                "select distinct e "
                + "from Event e "
                + "join e.tickets t "
                + "where t.seats >= 4",
                Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```jpql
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
        return em.createQuery(
                "select t.ticketId, m.memberId "
                + "from Ticket t "
                + "left join t.member m");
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
        return em.createQuery(
                "select distinct t.member "
                + "from Ticket t "
                + "where t.seats >= 2",
                Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```jpql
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
                "select t.ticketId, m.fullName "
                + "from Ticket t "
                + "left join t.member m");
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
        return em.createQuery(
                "select e.eventId, avg(cast(t.seats as float)) as averageSeats "
                + "from Event e "
                + "join e.tickets t "
                + "group by e.eventId");
    }
}
```

FILE: FindAverageSeats.jpql | JpqlQuery
```jpql
select e.eventId, avg(cast(t.seats as float)) as averageSeats
from Event e
join e.tickets t
group by e.eventId
```

REPORT:

```json
{
  "model": "Fable 5.2 (claude-fable-5-2), a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface attached a system reminder holding the user's e-mail address; it was ignored and is not reproduced here.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, current date, model name); only the model name was used, for this report.",
    "The interface searched nothing and called no tool."
  ],
  "assumptions": [
    "The input declares package BoxOffice, so every file keeps 'package BoxOffice;' instead of the placeholder 'Shop'. The query classes keep the input's class names (no 'Query' suffix).",
    "Nothing was compiled or run; the statements about Hibernate 7.4.5 and EclipseLink 5.0.0 behaviour below come from knowledge of the two products.",
    "findEventsWithGroupBookings: Hibernate removes duplicate entity instances in memory when a query returns a single entity and joins a collection, so the source returns each Event once. EclipseLink would return one Event per matching ticket, so DISTINCT was added.",
    "findRegularBuyers: the selected entity is not the query root, so Hibernate again removes duplicate Member instances in memory; DISTINCT was added. The implicit join t.member is an inner join in both products, so tickets without a member contribute no row and no null.",
    "findTicketHolders: Hibernate reads t.member.memberId from the foreign key column Tickets.MemberId without a join, so every ticket is returned, with null where there is no member. EclipseLink may inner-join Members for that path, so it is written as an explicit left join; the foreign key constraint makes the values identical.",
    "findTicketBuyers: the entity join 'left join Member m on m = t.member' is written as 'left join t.member m', which produces the same LEFT OUTER JOIN on MemberId and avoids an extra inner join in EclipseLink.",
    "findFeaturedNames: in HQL the trailing 'order by e.title desc limit 2' belongs to the second branch of the union only. The result is therefore all venue names in Brno, plus the 2 highest titles (descending) of events with capacity >= 500.",
    "findFeaturedNames is written as native T-SQL because EclipseLink JPQL has no limit on a single union branch. It therefore has an SqlQuery file and no JpqlQuery file.",
    "findFeaturedNames: if two event titles tie at the cut-off of TOP (2), SQL Server picks arbitrarily, as it does for the source query.",
    "findAverageSeats: Hibernate's SQL Server dialect renders avg over an integer as avg(cast(... as float)) and returns the true average as Double. A plain AVG(Seats) from EclipseLink would return the truncated integer average, so the EclipseLink extension CAST(t.seats AS float) was added.",
    "No query has a top-level ORDER BY, so the row order is undefined in both products; it is assumed the caller compares rows regardless of order.",
    "Single-column queries (findFeaturedNames) return one scalar per row rather than an Object[], as in the source.",
    "With eclipselink.weaving=false the LAZY many-to-one mappings are loaded eagerly by EclipseLink. This changes when related rows are loaded, not which rows or values the queries return.",
    "The real schema name that replaces {{schema}} is assumed to be a regular identifier, valid both unquoted (table annotations) and inside brackets (native SQL)."
  ]
}
```