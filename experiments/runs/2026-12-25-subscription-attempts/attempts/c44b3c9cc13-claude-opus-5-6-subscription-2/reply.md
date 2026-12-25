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

    @Column(name = "Price", nullable = false, precision = 10, scale = 2)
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
                select distinct e
                from Event e
                join e.tickets t
                where t.seats >= 4
                """, Event.class);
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
                select distinct m
                from Ticket t
                join t.member m
                where t.seats >= 2
                """, Member.class);
    }
}
```

FILE: FindRegularBuyers.jpql | JpqlQuery
```jpql
select distinct m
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
                select v.[Name] as [name]
                from [{{schema}}].[Venues] v
                where v.[City] = N'Brno'
                union all
                select f.[Title]
                from (
                    select top (2) e.[Title]
                    from [{{schema}}].[Events] e
                    where e.[Capacity] >= 500
                    order by e.[Title] desc
                ) f
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
select v.[Name] as [name]
from [{{schema}}].[Venues] v
where v.[City] = N'Brno'
union all
select f.[Title]
from (
    select top (2) e.[Title]
    from [{{schema}}].[Events] e
    where e.[Capacity] >= 500
    order by e.[Title] desc
) f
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
                select e.[EventId] as [eventId], avg(cast(t.[Seats] as float(53))) as [averageSeats]
                from [{{schema}}].[Events] e
                join [{{schema}}].[Tickets] t on t.[EventId] = e.[EventId]
                group by e.[EventId]
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
select e.[EventId] as [eventId], avg(cast(t.[Seats] as float(53))) as [averageSeats]
from [{{schema}}].[Events] e
join [{{schema}}].[Tickets] t on t.[EventId] = e.[EventId]
group by e.[EventId]
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address; it was not used for the translation.",
    "The interface supplied environment information (working directory, operating system, shell, current date, model name); only the model name was used, for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the statements about Hibernate and EclipseLink behaviour come from prior knowledge.",
    "findEventsWithGroupBookings: Hibernate ORM 7 removes repeated references to the same entity in memory when a query selects a single entity, so an event with several matching tickets appears once in its result list. EclipseLink keeps the repeated rows, so the translation uses select distinct.",
    "findRegularBuyers: the same in-memory removal of duplicates is assumed for select t.member, so the translation uses select distinct. This is the least certain assumption: if Hibernate does not remove duplicates for this query, the distinct has to be dropped. The implicit join of the source is an inner join, so tickets without a member give no row; it is written as an explicit inner join.",
    "findTicketHolders: Hibernate reads t.member.memberId from the foreign key column of Tickets without a join, so tickets without a member stay in the result with a null. The translation uses an explicit left join so that EclipseLink cannot drop these rows; the foreign key constraint guarantees the same values.",
    "findFeaturedNames: in HQL a trailing order by and limit without parentheses belong to the last branch of the union, which the use of the alias e confirms. The result is therefore every venue name in Brno plus the first two event titles in descending order. JPQL in EclipseLink has no limit clause and no ordering inside a union branch, so the query is native T-SQL.",
    "findFeaturedNames selects a single column, so EclipseLink, like Hibernate for an untyped query, is expected to return each row as the plain String value and not as an Object[] of one element.",
    "findTicketBuyers: the entity join on m = t.member is equivalent to a left join over the association t.member and is written that way, which also avoids the entity name Member, close to the JPQL keyword MEMBER, in the from clause.",
    "findAverageSeats: Hibernate casts the integer argument of avg to a double on SQL Server, while EclipseLink would send AVG over the INT column, which SQL Server truncates to an integer. The query is native T-SQL with a cast to float(53), so that the average is a full-precision Double.",
    "No query has an order by that applies to its whole result, so the row order is taken as unspecified.",
    "Without weaving, EclipseLink loads the LAZY many-to-one associations eagerly; the annotations are kept as in the input, and only the number of SQL statements changes, not the values.",
    "referencedColumnName on the join columns and precision and scale on Price were added explicitly from the given table definitions; they do not change the mapping."
  ]
}
```