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
                select top 2 x.[FeaturedName]
                from (
                    select v.[Name] as [FeaturedName]
                    from [{{schema}}].[Venues] v
                    where v.[City] = N'Brno'
                    union all
                    select e.[Title] as [FeaturedName]
                    from [{{schema}}].[Events] e
                    where e.[Capacity] >= 500
                ) x
                order by x.[FeaturedName] desc;
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
select top 2 x.[FeaturedName]
from (
    select v.[Name] as [FeaturedName]
    from [{{schema}}].[Venues] v
    where v.[City] = N'Brno'
    union all
    select e.[Title] as [FeaturedName]
    from [{{schema}}].[Events] e
    where e.[Capacity] >= 500
) x
order by x.[FeaturedName] desc;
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
                select e.[EventId], avg(cast(t.[Seats] as float)) as [averageSeats]
                from [{{schema}}].[Events] e
                inner join [{{schema}}].[Tickets] t on t.[EventId] = e.[EventId]
                group by e.[EventId];
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
select e.[EventId], avg(cast(t.[Seats] as float)) as [averageSeats]
from [{{schema}}].[Events] e
inner join [{{schema}}].[Tickets] t on t.[EventId] = e.[EventId]
group by e.[EventId];
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Hibernate's implicit join in 'select t.member' (FindRegularBuyers) is taken as an inner join, as HQL implicit joins are; it is written as an explicit 'join t.member m', so tickets without a member are dropped. If Hibernate in fact uses a left join there, the row set differs by the rows with a null member.",
    "'t.member.memberId' (FindTicketHolders) is read as returning the foreign key without a join, so it yields null for tickets without a member; it is written as 'left join t.member m' with 'm.memberId', which gives the same null.",
    "'left join Member m on m = t.member' (FindTicketBuyers) is equivalent to 'left join t.member m' because the foreign key is enforced; the relationship form is used.",
    "Duplicate rows are kept in FindEventsWithGroupBookings, FindRegularBuyers and FindAverageSeats, as the source has no DISTINCT and Hibernate returns one row per joined ticket; it is assumed EclipseLink also does not remove duplicates without DISTINCT.",
    "FindFeaturedNames uses UNION ALL and LIMIT, which EclipseLink's JPQL does not support, so it is native T-SQL: 'select top 2' over a derived union of both branches, ordered descending by the union column. Ordering by the union column gives the same values as ordering by e.title, since the ordered values are the same; ties are equal strings and so indistinguishable.",
    "Native queries with a single select column return scalar values, not Object[], in both Hibernate and EclipseLink; the caller is assumed to normalise single-column rows (FindFeaturedNames).",
    "avg(t.seats) in Hibernate returns a Double (JPA requires Double for AVG). JPQL over SQL Server would yield integer-truncated AVG, so FindAverageSeats is native T-SQL with cast(... as float), whose JDBC value is a Double. The EventId column comes back as Integer.",
    "The attribute name 'member' is a JPQL reserved word (MEMBER OF); it is kept as in the input, on the assumption that EclipseLink accepts it in path expressions. No entity named Member is referenced in any JPQL text.",
    "The .jpql and .sql files are named after the class (and so the method's query), e.g. FindTicketBuyers.jpql, matching the Java file names, rather than after the lower-case method name.",
    "Entity classes are kept as input: package BoxOffice, field access via @Id on fields, getCancelled/setCancelled kept for the boolean field; no EclipseLink-specific annotation was needed.",
    "Query methods return Query for projections and TypedQuery<TEntity> for entity results, as the input does; the native queries also return Query.",
    "Literal 'Brno' is written as N'Brno' in the native SQL to match the NVARCHAR column; the collation SQL_Latin1_General_CP1_CI_AS makes the comparison case-insensitive as in the source."
  ]
}
```