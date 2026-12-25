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
                "SELECT e FROM Ticket t JOIN t.event e WHERE t.seats >= 4",
                Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
SELECT e FROM Ticket t JOIN t.event e WHERE t.seats >= 4
```

FILE: FindTicketHolders.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketHolders {
    public static Query findTicketHolders(EntityManager em) {
        return em.createQuery(
                "SELECT t.ticketId, m.memberId FROM Ticket t LEFT JOIN t.member m");
    }
}
```

FILE: FindTicketHolders.jpql | JpqlQuery
```
SELECT t.ticketId, m.memberId FROM Ticket t LEFT JOIN t.member m
```

FILE: FindRegularBuyers.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindRegularBuyers {
    public static TypedQuery<Member> findRegularBuyers(EntityManager em) {
        return em.createQuery(
                "SELECT m FROM Ticket t JOIN t.member m WHERE t.seats >= 2",
                Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```
SELECT m FROM Ticket t JOIN t.member m WHERE t.seats >= 2
```

FILE: FindFeaturedNames.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindFeaturedNames {
    public static Query findFeaturedNames(EntityManager em) {
        return em.createNativeQuery(
                "SELECT v.[Name] FROM [{{schema}}].[Venues] v WHERE v.[City] = N'Brno' "
                + "UNION ALL "
                + "SELECT f.[Title] FROM ("
                + "SELECT TOP (2) e.[Title] FROM [{{schema}}].[Events] e "
                + "WHERE e.[Capacity] >= 500 ORDER BY e.[Title] DESC"
                + ") f");
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT v.[Name] FROM [{{schema}}].[Venues] v WHERE v.[City] = N'Brno' UNION ALL SELECT f.[Title] FROM (SELECT TOP (2) e.[Title] FROM [{{schema}}].[Events] e WHERE e.[Capacity] >= 500 ORDER BY e.[Title] DESC) f
```

FILE: FindTicketBuyers.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindTicketBuyers {
    public static Query findTicketBuyers(EntityManager em) {
        return em.createQuery(
                "SELECT t.ticketId, m.fullName FROM Ticket t LEFT JOIN t.member m");
    }
}
```

FILE: FindTicketBuyers.jpql | JpqlQuery
```
SELECT t.ticketId, m.fullName FROM Ticket t LEFT JOIN t.member m
```

FILE: FindAverageSeats.java | JavaQuery
```java
package BoxOffice;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAverageSeats {
    public static Query findAverageSeats(EntityManager em) {
        return em.createQuery(
                "SELECT e.eventId, AVG(CAST(t.seats AS float)) AS averageSeats "
                + "FROM Event e JOIN e.tickets t GROUP BY e.eventId");
    }
}
```

FILE: FindAverageSeats.jpql | JpqlQuery
```
SELECT e.eventId, AVG(CAST(t.seats AS float)) AS averageSeats FROM Event e JOIN e.tickets t GROUP BY e.eventId
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt with environment details (working directory, operating system, shell, current date, model name); only the model name was used, for this report.",
    "The interface automatically attached a note with the user's account e-mail address; it was ignored and is not reproduced here."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on my knowledge of Hibernate ORM 7 and EclipseLink 5 behaviour.",
    "The package of all files is BoxOffice, the package of the input, following the rule that the namespace of the input is kept where it has one.",
    "Entity mappings are kept unchanged. With eclipselink.weaving=false EclipseLink loads the LAZY many-to-one associations eagerly; this changes neither the mapped tables nor the rows the queries return.",
    "findEventsWithGroupBookings: Hibernate returns one Event per matching ticket, without removing duplicates. The query is re-rooted at Ticket (JOIN t.event e), so the path crosses no collection and EclipseLink cannot add an implicit DISTINCT; Tickets.EventId is NOT NULL with a foreign key, so the row multiset is the same.",
    "findTicketHolders: Hibernate reads t.member.memberId from the foreign-key column Tickets.MemberId without a join, so tickets without a member are returned with NULL. EclipseLink would inner-join that path and drop those tickets, so the query uses an explicit LEFT JOIN t.member m and selects m.memberId.",
    "findRegularBuyers: Hibernate treats the implicit join of 'select t.member' as an inner join, so tickets without a member are excluded and one Member is returned per matching ticket. This is written as an explicit JOIN t.member m.",
    "findTicketBuyers: the Hibernate entity join 'left join Member m on m = t.member' is equivalent to LEFT JOIN t.member m, which is used.",
    "findFeaturedNames: in HQL the trailing 'order by e.title desc limit 2' belongs to the last branch of the union, not to the whole union. The result is therefore all names of venues in Brno, plus the two highest titles (descending) of events with capacity >= 500.",
    "findFeaturedNames is written as native T-SQL because EclipseLink JPQL has no row limit inside a union branch. It therefore has a .sql file and no .jpql file. The limited branch is a derived table with TOP (2) ... ORDER BY.",
    "findFeaturedNames: where event titles tie at the second place, the choice among them is as unspecified as in the source query.",
    "findFeaturedNames selects a single column. Both Hibernate and EclipseLink (JPQL or native) return such a row as the bare value rather than an Object[] of length 1; I assume the caller treats both alike.",
    "findAverageSeats: Hibernate casts the integer argument of avg() to float on SQL Server and returns a Double, whereas a plain AVG over an INT column would truncate to an integer. The JPQL therefore uses AVG(CAST(t.seats AS float)), relying on EclipseLink's CAST and on its acceptance of scalar expressions inside aggregate functions.",
    "No ORDER BY was added to any query, because the source queries have none at the outer level; I assume the caller compares rows independently of their order.",
    "The JPQL files are named after the query class (for example FindTicketHolders.jpql).",
    "The schema placeholder is written unquoted in @Table(schema = \"{{schema}}\"), as in the input, and bracketed as [{{schema}}] in the native SQL, as in the DDL; I assume the real schema name is a regular identifier valid in both forms."
  ]
}
```