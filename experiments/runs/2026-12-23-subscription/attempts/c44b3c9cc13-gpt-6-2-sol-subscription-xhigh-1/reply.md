FILE: Venue.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Venues", schema = "{{schema}}")
public class Venue {
    @Id
    @Column(name = "VenueId", nullable = false)
    private Integer venueId;

    @Column(name = "Name", nullable = false, length = 100)
    private String name;

    @Column(name = "City", nullable = false, length = 60)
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
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity(name = "ShopMember")
@Table(name = "Members", schema = "{{schema}}")
public class Member {
    @Id
    @Column(name = "MemberId", nullable = false)
    private Integer memberId;

    @Column(name = "FullName", nullable = false, length = 100)
    private String fullName;

    @Column(name = "City", length = 60)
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
package Shop;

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
    @Column(name = "EventId", nullable = false)
    private Integer eventId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "VenueId", nullable = false)
    private Venue venue;

    @Column(name = "Title", nullable = false, length = 200)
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
package Shop;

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
    @Column(name = "TicketId", nullable = false)
    private Integer ticketId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "EventId", nullable = false)
    private Event event;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "MemberId")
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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import org.eclipse.persistence.config.QueryHints;
import org.eclipse.persistence.config.ResultType;

public class FindFeaturedNames {
    public static Query findFeaturedNames(EntityManager em) {
        return em.createNativeQuery("""
                SELECT v.[Name]
                FROM [{{schema}}].[Venues] AS v
                WHERE v.[City] = N'Brno'
                UNION ALL
                SELECT featured.[Title]
                FROM (
                    SELECT TOP (2) e.[Title]
                    FROM [{{schema}}].[Events] AS e
                    WHERE e.[Capacity] >= 500
                    ORDER BY e.[Title] DESC
                ) AS featured
                """)
                .setHint(QueryHints.RESULT_TYPE, ResultType.Array);
    }
}
```
FILE: FindFeaturedNames.jpql | JpqlQuery
```jpql
select v.name
from Venue v
where v.city = 'Brno'
union all
select e.title
from Event e
where e.capacity >= 500
  and (select count(other)
       from Event other
       where other.capacity >= 500
         and (other.title > e.title
              or (other.title = e.title and other.eventId < e.eventId))) < 2
```
FILE: FindFeaturedNames.sql | SqlQuery
```sql
SELECT v.[Name]
FROM [{{schema}}].[Venues] AS v
WHERE v.[City] = N'Brno'
UNION ALL
SELECT featured.[Title]
FROM (
    SELECT TOP (2) e.[Title]
    FROM [{{schema}}].[Events] AS e
    WHERE e.[Capacity] >= 500
    ORDER BY e.[Title] DESC
) AS featured
```
FILE: FindTicketBuyers.java | JavaQuery
```java
package Shop;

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
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindAverageSeats {
    public static Query findAverageSeats(EntityManager em) {
        return em.createNativeQuery("""
                SELECT e.[EventId], AVG(CAST(t.[Seats] AS float(53))) AS averageSeats
                FROM [{{schema}}].[Events] AS e
                INNER JOIN [{{schema}}].[Tickets] AS t ON t.[EventId] = e.[EventId]
                GROUP BY e.[EventId]
                """);
    }
}
```
FILE: FindAverageSeats.jpql | JpqlQuery
```jpql
select e.eventId, avg(t.seats * 1.0D) as averageSeats
from Event e
join e.tickets t
group by e.eventId
```
FILE: FindAverageSeats.sql | SqlQuery
```sql
SELECT e.[EventId], AVG(CAST(t.[Seats] AS float(53))) AS averageSeats
FROM [{{schema}}].[Events] AS e
INNER JOIN [{{schema}}].[Tickets] AS t ON t.[EventId] = e.[EventId]
GROUP BY e.[EventId]
```
REPORT:
```json
{
  "model": "GPT-6, exact deployment version unavailable",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied Codex coding and communication instructions, a tool and skills catalog, sandbox permissions, previously approved command prefixes, and agent collaboration settings.",
    "The interface supplied the workspace path [redacted], PowerShell shell, Windows user paths, date 2026-12-31, and Europe/Prague time zone. I ignored these details for the translation."
  ],
  "assumptions": [
    "I used Shop as explicitly required by the output specification despite the BoxOffice package in the input.",
    "I used ShopMember as the JPQL entity name because MEMBER is a reserved JPQL keyword. The Java class remains Member.",
    "I assumed Hibernate removes repeated entity identities from both entity result lists. The translated queries request distinct entities explicitly.",
    "I assumed Hibernate reads t.member.memberId directly from the nullable foreign key, preserving tickets with no member, while selecting t.member as an entity excludes those tickets.",
    "I interpreted the trailing order by and limit in FindFeaturedNames as applying to the event branch alone. The native SQL preserves all qualifying venue names and duplicate values. The source supplies no tie-breaker for titles that compare equal under the database collation, so the exact spelling chosen at the cutoff can vary. The companion JPQL uses eventId to break ties.",
    "I followed the requested Object[] row shape for the single-column projection using EclipseLink's Array result hint. A single scalar select ordinarily returns scalar values in Hibernate, so I assumed the caller normalizes that source result to one-element rows.",
    "I assumed Hibernate averages integer seats as double precision. The native SQL casts before AVG to preserve fractional values and return a JDBC Double.",
    "For native queries the SQL files contain the executable statements. The JPQL files express the corresponding selections separately.",
    "I did not compile or execute the translation. No tool use or automatic search was visible to me."
  ]
}
```