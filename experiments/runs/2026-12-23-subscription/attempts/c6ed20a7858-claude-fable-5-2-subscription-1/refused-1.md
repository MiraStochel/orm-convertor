ILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```jpql
select v.MetaDescription as MetaDescription, v.OpenGraphDescription as OpenGraphDescription,
v.OpenGraphImageId as OpenGraphImageId, v.OpenGraphTitle as OpenGraphTitle, v.PageId as PageId,
case when v.ExcludeFromSitemap = false then true else false end as ShowInSiteMap,
v.Title as Title
from PageVersion v
inner join PageTemplate t on t.PageTemplateId = v.PageTemplateId
where t.IsArchived = false and v.PageId = :Id and v.WorkFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetUpdatePageVersionBlockCommandByIdQueryHandler {

    public static Query getUpdatePageVersionBlockCommandById(EntityManager em, int Id) {
        return em.createQuery(
                "select b as PageBlock, t.FileName as BlockTypeFileName "
                + "from PageVersionBlock b "
                + "inner join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId "
                + "where b.PageVersionBlockId = :Id")
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```jpql
select b as PageBlock, t.FileName as BlockTypeFileName
from PageVersionBlock b
inner join PageBlockType t on t.PageBlockTypeId = b.PageBlockTypeId
where b.PageVersionBlockId = :Id
```

FILE: GetUpdateUserCommandByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUpdateUserCommandByIdQueryHandler {

    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int Id) {
        return em.createQuery(
                "select u from User u "
                + "where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :Id",
                User.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```jpql
select u from User u
where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :Id
```

FILE: GetUserDetailsByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserDetailsByIdQueryHandler {

    public static TypedQuery<User> getUserDetailsById(EntityManager em, int UserId) {
        return em.createQuery(
                "select u from User u where u.UserId = :UserId",
                User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```jpql
select u from User u where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByEmailQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByEmailQueryHandler {

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String UserAreaCode, String email) {
        return em.createQuery(
                "select u from User u where u.UserAreaCode = :UserAreaCode and u.Email = :email",
                User.class)
            .setParameter("UserAreaCode", UserAreaCode)
            .setParameter("email", email);
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :UserAreaCode and u.Email = :email
```

FILE: GetUserMicroSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByIdQueryHandler {

    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int UserId) {
        return em.createQuery(
                "select u from User u where u.UserId = :UserId",
                User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```jpql
select u from User u where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserMicroSummaryByUsernameQueryHandler {

    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String UserAreaCode, String uniqueUsername) {
        return em.createQuery(
                "select u from User u where u.UserAreaCode = :UserAreaCode and u.UniqueUsername = :uniqueUsername",
                User.class)
            .setParameter("UserAreaCode", UserAreaCode)
            .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :UserAreaCode and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetUserSummaryByIdQueryHandler {

    public static TypedQuery<User> getUserSummaryById(EntityManager em, int UserId) {
        return em.createQuery(
                "select u from User u where u.UserId = :UserId",
                User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```jpql
select u from User u where u.UserId = :UserId
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class ValidateUserAccountVerificationByEmailQueryHandler {

    public static Query validateUserAccountVerificationByEmail(EntityManager em, int userId) {
        return em.createQuery(
                "select u.Email from User u where u.UserId = :userId")
            .setParameter("userId", userId);
    }
}
```

FILE: ValidateUserAccountVerificationByEmail.jpql | JpqlQuery
```jpql
select u.Email from User u where u.UserId = :userId
```

REPORT:

```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface carrying the user's e-mail address; ignored and not used in the translation.",
    "An environment description supplied by the interface (working directory, platform, shell, OS version, current date, model name); ignored except for the model name given in this report.",
    "The reply exceeded the output limit once; the interface asked for a direct continuation and the answer was resumed in a second part without any other change."
  ],
  "assumptions": [
    "Package: all classes are in package Cofoundry.Domain.Data, the namespace of the input entity classes; the query classes, whose source handlers live in Cofoundry.Domain.Internal or Cofoundry.Domain, are placed in the same package as the form requires.",
    "CofoundryDbContext.cs and the *Map.cs configuration files have no Java file of their own; their content (table names, keys, column renames ParentGroupId -> ParentPageGroupId and DefaultAnchorLocation -> ImageCropAnchorLocationId) is folded into the annotations of the entity classes. SettingMap and RewriteRuleMap are referenced but not given and are not translated.",
    "Only scalar columns are mapped, as in the worked example. Navigation properties (Creator, Page, PageTemplate, collections and so on) are not mapped as relationships; every navigation used by a query is expressed as an explicit join or a correlated subquery on the foreign key columns. Reason: with weaving disabled every to-one relationship would load eagerly, and fetch joins on collections would duplicate root rows.",
    "Include / ThenInclude do not change the root rows and are therefore dropped. Where EF Core appends the key of the root to ORDER BY because of a collection Include, the same key ordering is added to the JPQL so that the root rows come back in the same order.",
    "FirstOrDefault is translated with setMaxResults(1); SingleOrDefault is translated without a row limit (the caller decides how to fetch the single row).",
    "The table User is a reserved word in T-SQL and is mapped as [User].",
    "Fixed-length char columns: EclipseLink trims trailing blanks of CHAR columns by default while EF Core returns them padded. Three converters (FixedChar1Converter, FixedChar3Converter, FixedChar6Converter, role JavaEntity, marked @Converter) pad the value back to the column length so that the values equal those of EF Core. The primary key UserArea.UserAreaCode has no converter because a converter may not be applied to an id.",
    "User.IsSystemAccount is a nullable bit in the table and is mapped as Boolean; PageDirectory.AccessRuleViolationActionId is a nullable int in the table and is mapped as Integer.",
    "Enum constants written inline in the source are written as literals: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 4 (the values of the Cofoundry enum, which is not part of the input). Values held in local variables of the source (publishStatusQueryId, draft, userId, pageVersionId, id, email, uniqueUsername, versionIds) are parameters.",
    "Parameter names: a local variable keeps its name; a member access such as query.PageId, dbPage.PageDirectoryId or definition.Name is named after the member (PageId, PageDirectoryId, Name). Parameters are in the order of their first appearance in the source query.",
    "definition.Name and definition.EntityDefinitionCode, which EF Core evaluates on the client and writes into every result row, are passed as parameters and selected in the JPQL so that the rows have the same columns.",
    "Naming of the queries: the source handlers have methods with repeating names (ExecuteAsync, Query), so each query is named after its handler. A handler with one query gives the class <Handler>, the method <handler name without QueryHandler, first letter lower case> and the file <handler name without QueryHandler>.jpql. A handler with several queries gives one class per query named <Handler>_<SourceMethod>, with the method and the JPQL file named <handler name without QueryHandler>_<SourceMethod>.",
    "Queries that exist only as comments in the input are not translated: GetRegionsAsync in GetPageRegionDetailsByPageVersionIdQueryHandler, the PagePublishStatusQueries branch in GetPageRenderDetailsByIdQueryHandler and GetPageRenderSummaryByIdQueryHandler, GetPagesAsync in GetPageRenderDetailsByIdRangeQueryHandler and the count query in GetPageTemplateDetailsByIdQueryHandler. Where a comment is followed by an expanded live query, the live query is translated.",
    "GetPageVersionSummariesByPageIdQueryHandler: the method Query(id) is translated; the paging applied afterwards by ToPagedResultAsync is outside the query and is not translated.",
    "GetRoleDetailsByRoleCodeQueryHandler: ToDictionaryAsync runs on the client over Role entities, so the query returns Role entities.",
    "GetPageSummariesByIdRangeQueryHandler and GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler join several entities; they are written with range variables and where conditions, which is equivalent to the inner joins EF Core generates.",
    "Collection parameters are typed java.util.Collection<Integer>; an empty collection is not handled specially.",
    "String parameters are sent as Unicode by the driver; for the char(3) column UserAreaCode the comparison is then made under Unicode rules instead of the non-Unicode rules of the SQL collation, which is assumed not to change the result for the codes in use.",
    "A null email or username parameter is not translated to IS NULL as EF Core would do; the source guards against null before the query runs.",
    "datetime2 columns are mapped to java.time.LocalDateTime; the IsUtc marking of the source has no counterpart and the process runs in UTC.",
    "No tool was used and no source outside this conversation was consulted; nothing was compiled or run, so the code is untested."
  ]
}
```