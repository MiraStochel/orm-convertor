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
                with names as (
                    select v.[Name] as [Text]
                    from [{{schema}}].[Venues] as v
                    where v.[City] = N'Brno'
                    union all
                    select e.[Title] as [Text]
                    from [{{schema}}].[Events] as e
                    where e.[Capacity] >= 500
                )
                select [Text]
                from names
                order by [Text] desc
                offset 0 rows fetch next 2 rows only
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery

```sql
with names as (
    select v.[Name] as [Text]
    from [{{schema}}].[Venues] as v
    where v.[City] = N'Brno'
    union all
    select e.[Title] as [Text]
    from [{{schema}}].[Events] as e
    where e.[Capacity] >= 500
)
select [Text]
from names
order by [Text] desc
offset 0 rows fetch next 2 rows only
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
                left join Member m on m = t.member
                """);
    }
}
```

FILE: FindTicketBuyers.jpql | JpqlQuery

```
select t.ticketId, m.fullName
from Ticket t
left join Member m on m = t.member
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

FILE: FindAverageSeats.jpql | JpqlQuery

```
select e.eventId, avg(t.seats) as averageSeats
from Event e
join e.tickets t
group by e.eventId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the interface did not disclose an exact model version to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: the brief shows the literal 'package Shop;' but also says to use 'the namespace of the input where it has one'; the input's namespace is BoxOffice, so every file is declared 'package BoxOffice;'. All files share this package, so the query files need no import of the entity classes.",
    "The entity mappings needed no structural change: @Entity, @Table(name, schema), @Id, @Column, @ManyToOne/@OneToMany(mappedBy) are identical Jakarta Persistence annotations in Hibernate and EclipseLink, so the four entity classes are the input classes with the same annotations and the schema {{schema}} written literally into every @Table (it is substituted before compilation).",
    "Field access is used (as in the input, because @Id is on the field), so EclipseLink's field/property naming rules do not apply; with eclipselink.weaving=false the LAZY @ManyToOne associations may be read eagerly by EclipseLink, which does not change which rows a query returns.",
    "FindTicketHolders: the source 'select t.ticketId, t.member.memberId from Ticket t' is assumed to be answered by Hibernate from the foreign key column of Tickets without dropping tickets whose MemberId is NULL (Hibernate renders an association-id path as its FK). To obtain the same rows deterministically in EclipseLink - which might otherwise turn the implicit to-one path into an inner join - the JPQL was rewritten as an explicit 'left join t.member m' and selects m.memberId; the projected values are the same FK/PK values (NULL when there is no member) and every ticket is returned.",
    "FindRegularBuyers: the source 'select t.member ...' was rewritten as an explicit inner join ('join t.member m'), matching Hibernate, which resolves the association to an inner join on Members and therefore drops tickets with a NULL MemberId; duplicate rows per member are kept, as in the source (no distinct).",
    "FindEventsWithGroupBookings, FindTicketBuyers and FindAverageSeats are kept verbatim as JPQL: 'join e.tickets t' is an inner join in both providers (duplicate Event rows for several qualifying tickets are kept), 'left join Member m on m = t.member' is standard JPA, and 'avg(t.seats)' over an INT column yields the same T-SQL integer AVG in both providers.",
    "FindFeaturedNames is written as native T-SQL, because standard JPQL (and hence EclipseLink's JPQL parser) has no set operation ('union all'), no ORDER BY over a set operation and no 'limit'; em.createNativeQuery is used and the statement is supplied as FindFeaturedNames.sql.",
    "FindFeaturedNames semantics assumed: the ORDER BY applies to the whole union (ordering the single result column descending under the database's case-insensitive collation) and 'limit 2' means the first two rows of that ordering; T-SQL 'offset 0 rows fetch next 2 rows only' is used for it. A CTE gives the union a single column name so the ORDER BY is unambiguous. If the source ordering had a tie exactly at the second row, which of the tied rows is returned is not deterministic in either provider.",
    "FindFeaturedNames uses the literal N'Brno' so the comparison is NVARCHAR-to-NVARCHAR, as it is when the string is bound as a Unicode parameter (sendStringParametersAsUnicode=true); the result is unaffected by the choice because the collation makes the comparison case-insensitive either way.",
    "FindFeaturedNames returns a single column, so the provider may hand back the String itself rather than a one-element Object[] for each row (this is equally true of the single-select-item JPQL of the source query); no second column was added, since the row shape must follow the source select list.",
    "No table is created, altered or dropped, no persistence.xml, no schema generation and no session configuration is supplied; the schema placeholder {{schema}} is written literally in every @Table and in the native SQL text.",
    "I did not use any search, repository, file or code-execution tool, and I used no context beyond this message; everything above comes from this message and from my own knowledge of Hibernate and EclipseLink."
  ]
}
```