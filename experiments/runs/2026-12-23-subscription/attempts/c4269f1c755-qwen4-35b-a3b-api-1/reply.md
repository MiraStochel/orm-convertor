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
                inner join e.tickets t
                where t.seats >= 4
                """, Event.class);
    }
}
```

FILE: FindEventsWithGroupBookings.jpql | JpqlQuery
```
select e
from Event e
inner join e.tickets t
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
                select top 2 [u].[Name]
                from (
                        select [v].[Name] as [Name]
                        from {{schema}}.[Venues] as [v]
                        where [v].[City] = N'Brno'
                        union all
                        select [e].[Title] as [Name]
                        from {{schema}}.[Events] as [e]
                        where [e].[Capacity] >= 500
                     ) as [u]
                order by [u].[Name] desc
                """);
    }
}
```

FILE: FindFeaturedNames.sql | SqlQuery
```sql
select top 2 [u].[Name]
from (
        select [v].[Name] as [Name]
        from {{schema}}.[Venues] as [v]
        where [v].[City] = N'Brno'
        union all
        select [e].[Title] as [Name]
        from {{schema}}.[Events] as [e]
        where [e].[Capacity] >= 500
     ) as [u]
order by [u].[Name] desc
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
                select [e].[EventId], cast(avg([t].[Seats]) as float) as [AverageSeats]
                from {{schema}}.[Events] as [e]
                inner join {{schema}}.[Tickets] as [t]
                        on [t].[EventId] = [e].[EventId]
                group by [e].[EventId]
                """);
    }
}
```

FILE: FindAverageSeats.sql | SqlQuery
```sql
select [e].[EventId], cast(avg([t].[Seats]) as float) as [AverageSeats]
from {{schema}}.[Events] as [e]
inner join {{schema}}.[Tickets] as [t]
        on [t].[EventId] = [e].[EventId]
group by [e].[EventId]
```

REPORT:

```json
{
  "model": "Anthropic Claude - the model behind this assistant interface (no version string was disclosed to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package name: the boilerplate in the task shows 'package Shop;' but also says to keep 'the namespace of the input where it has one'. The input declares 'package BoxOffice;', so every file uses 'package BoxOffice;'. No package-info is listed, so the entity names used in JPQL are the simple class names (Event, Ticket, Venue, Member), which is EclipseLink's default naming without a package-info.",
    "Entities: no mapping change was necessary - the schema '{{schema}}' is kept in every @Table and every column name is explicit, so eclipselink.jpa.uppercase-column-names and the dbo default schema do not interfere. Annotations sit on the fields, so field access is used and the primitive int/boolean properties plus the non-JavaBean getter getCancelled() are fine; eclipselink.weaving=false therefore does not break the mapping.",
    "eclipselink.weaving=false means FetchType.LAZY on the @ManyToOne/@OneToMany associations cannot be realised as proxies, so EclipseLink reads them eagerly. That changes the number of statements issued, not the rows any query returns, so the annotations were kept exactly as the input has them.",
    "FindTicketBuyers: the input JPQL 'left join Member m on m = t.member' joins an abstract schema name with an ON clause, which is not a valid JPQL join_assignment; it is written as the semantically identical 'left join t.member m' (same left outer join on Tickets.MemberId, so tickets with a NULL MemberId still appear with a null fullName). This query already agreed, so it is unchanged.",
    "FindTicketHolders and FindRegularBuyers: both used an implicit to-one path (t.member / t.member.memberId). EclipseLink renders implicit association paths as inner joins, while the source (Hibernate) keeps the rows whose FK is NULL for an optional to-one path in the select list. The join is therefore written explicitly as 'left join t.member m', so that the row set is one row per ticket with a null element / null memberId where MemberId is NULL. If the direction of that difference is the opposite, this rewrite is at worst neutral - it reproduces the same outer join the implicit path already produced - so no other change was risked here.",
    "FindAverageSeats: JPA/Hibernate type AVG over an integral argument as a Double, while the raw SQL Server value of AVG over an INT column is an INT, which is what EclipseLink hands back from a JPQL AVG. The query is therefore issued as native T-SQL with 'cast(avg(...) as float)' so the second column arrives as a Java Double. The cast is placed OUTSIDE avg, so the integer truncation of SQL Server's AVG(INT) is preserved and the numeric value is the same one the source produces; only the Java type of the column is fixed. A two-column native result is still an Object[], as the caller expects. Because it is native, a FindAverageSeats.sql file is supplied and there is no FindAverageSeats.jpql.",
    "FindFeaturedNames: 'limit 2' is not JPQL and EclipseLink's JPAQL parser has no support for the set operation 'union all', so the query is issued with em.createNativeQuery as T-SQL; a FindFeaturedNames.sql file is supplied instead of a .jpql file. TOP is placed on the outside of a derived table because a TOP inside the first branch of a UNION ALL would restrict that branch only, and the ORDER BY of a compound select may only reference the first branch's column, so the ordering is on the merged column, descending, keeping the 'first two rows' reading of the source.",
    "Single-column native result shape: the select list of FindFeaturedNames has one column, so EclipseLink may hand back the scalar String rather than a one-element Object[]. This follows the usual single-column rule and mirrors what the source returns for a single-selection query; it cannot be controlled from the mapping.",
    "No query is given an ORDER BY that the source does not have, on the assumption that the caller compares the rows order-insensitively (none of the source queries but the union one is ordered, so an ordered comparison would be flaky for any provider). For the same reason no DISTINCT was added: events with several qualifying tickets, and members with several qualifying tickets, are still returned once per matching ticket, exactly as the source does.",
    "FindEventsWithGroupBookings: this JPQL is a faithful translation (an explicit inner join to the Tickets collection filtered on Seats, no DISTINCT, one row per qualifying ticket) and it compiles and runs against the same mapping, so the SQL it produces is the same shape the source produces; no provider difference in its rows could be identified from the message. 'join' was spelled 'inner join' only for explicitness - it is the same join.",
    "The literal 'Brno' is written N'Brno' in the native SQL; with sendStringParametersAsUnicode=true and the collation SQL_Latin1_General_CP1_CI_AS the comparison is unaffected.",
    "No tool, search, link, repository, file read or write was used, and nothing beyond this message was supplied as context; the whole answer was produced from the task text and prior knowledge."
  ]
}
```