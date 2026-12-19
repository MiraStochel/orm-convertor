FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    private int LocaleId;
    private String IETFLanguageTag;
    private String LocaleName;
    private boolean IsActive;

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { this.LocaleId = value; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String value) { this.IETFLanguageTag = value; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String value) { this.LocaleName = value; }
    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean value) { this.IsActive = value; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id
    private int PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private boolean IsArchived;

    @OneToMany(mappedBy = "PageBlockType")
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { this.PageBlockTypeId = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public String getDescription() { return Description; }
    public void setDescription(String value) { this.Description = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { this.IsArchived = value; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> value) { this.PageBlockTemplates = value; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;

    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    private String Name;
    private String Description;
    private String FileName;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int value) { this.PageBlockTypeTemplateId = value; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { this.PageBlockTypeId = value; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { this.PageBlockType = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public String getDescription() { return Description; }
    public void setDescription(String value) { this.Description = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    private int PageTemplateId;
    private String FileName;
    private String Name;
    private String FullPath;
    private boolean IsArchived;
    private String CustomEntityDefinitionCode;

    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }
    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String value) { this.FullPath = value; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { this.IsArchived = value; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { this.CustomEntityDefinitionCode = value; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> value) { this.PageTemplateRegions = value; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    private int PageTemplateRegionId;
    private int PageTemplateId;

    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    private String Name;
    private boolean IsCustomEntityRegion;
    private LocalDateTime UpdateDate;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { this.PageTemplateRegionId = value; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { this.PageTemplate = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean value) { this.IsCustomEntityRegion = value; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id
    private int PageId;
    private int PageDirectoryId;
    private String UrlPath;

    @OneToMany(mappedBy = "Page")
    private List<PageAccessRule> AccessRules = new ArrayList<>();

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> value) { this.AccessRules = value; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    private int PageVersionId;
    private int PageId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    private int PageTemplateId;

    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    private int DisplayVersion;
    private String Title;
    private String MetaDescription;
    private int WorkFlowStatusId;
    private boolean ExcludeFromSitemap;
    private LocalDateTime CreateDate;

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }
    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { this.PageTemplate = value; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int value) { this.DisplayVersion = value; }
    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String value) { this.MetaDescription = value; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int value) { this.WorkFlowStatusId = value; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean value) { this.ExcludeFromSitemap = value; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    private int PageAccessRuleId;
    private int PageId;

    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    private String UserAreaCode;
    private Integer RoleId;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int value) { this.PageAccessRuleId = value; }
    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }
    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { this.RoleId = value; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id
    private int PageDirectoryId;
    private Integer ParentPageDirectoryId;
    private String Name;
    private String UrlPath;

    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer value) { this.ParentPageDirectoryId = value; }
    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> value) { this.AccessRules = value; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id
    private int PageDirectoryAccessRuleId;
    private int PageDirectoryId;

    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    private String UserAreaCode;
    private Integer RoleId;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int value) { this.PageDirectoryAccessRuleId = value; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { this.RoleId = value; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosureKey.class)
public class PageDirectoryClosure {
    @Id
    private int AncestorPageDirectoryId;
    @Id
    private int DescendantPageDirectoryId;
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { this.AncestorPageDirectoryId = value; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { this.DescendantPageDirectoryId = value; }
    public int getDistance() { return Distance; }
    public void setDistance(int value) { this.Distance = value; }
}
```

FILE: PageDirectoryClosureKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureKey implements Serializable {
    private int AncestorPageDirectoryId;
    private int DescendantPageDirectoryId;

    public PageDirectoryClosureKey() { }

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { this.AncestorPageDirectoryId = value; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { this.DescendantPageDirectoryId = value; }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (!(o instanceof PageDirectoryClosureKey k)) return false;
        return AncestorPageDirectoryId == k.AncestorPageDirectoryId
                && DescendantPageDirectoryId == k.DescendantPageDirectoryId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId);
    }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.time.LocalDateTime;

@Entity
@Table(name = "User", schema = "{{schema}}")
public class User {
    @Id
    private int UserId;
    private String UserAreaCode;
    private String UniqueUsername;
    private boolean IsSystemAccount;
    private LocalDateTime DeletedDate;
    private LocalDateTime DeactivatedDate;
    private String Password;
    private int RoleId;

    public int getUserId() { return UserId; }
    public void setUserId(int value) { this.UserId = value; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String value) { this.UniqueUsername = value; }
    public boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(boolean value) { this.IsSystemAccount = value; }
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime value) { this.DeletedDate = value; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime value) { this.DeactivatedDate = value; }
    public String getPassword() { return Password; }
    public void setPassword(String value) { this.Password = value; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }
}
```

FILE: GetUserAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserAsync {
    public static TypedQuery<User> getUserAsync(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = """
            SELECT u FROM User u
            WHERE u.UserAreaCode = :userAreaCode
              AND u.IsSystemAccount = false
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UniqueUsername = :uniqueUsername
            """;
        return em.createQuery(jpql, User.class)
                .setParameter("userAreaCode", userAreaCode)
                .setParameter("uniqueUsername", uniqueUsername)
                .setMaxResults(1);
    }
}
```

FILE: getUserAsync.jpql | JpqlQuery
```text
SELECT u FROM User u
WHERE u.UserAreaCode = :userAreaCode
  AND u.IsSystemAccount = false
  AND u.DeletedDate IS NULL
  AND u.DeactivatedDate IS NULL
  AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        String jpql = """
            SELECT l FROM Locale l
            WHERE l.IsActive = true
            ORDER BY l.LocaleName
            """;
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: getAllActiveLocales.jpql | JpqlQuery
```text
SELECT l FROM Locale l
WHERE l.IsActive = true
ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {
    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        String jpql = """
            SELECT DISTINCT t FROM PageBlockType t
            LEFT JOIN FETCH t.PageBlockTemplates
            WHERE t.IsArchived = false
            ORDER BY t.Name
            """;
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: getAllPageBlockTypeSummaries.jpql | JpqlQuery
```text
SELECT DISTINCT t FROM PageBlockType t
LEFT JOIN FETCH t.PageBlockTemplates
WHERE t.IsArchived = false
ORDER BY t.Name
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        String jpql = """
            SELECT p FROM PageTemplate p
            WHERE p.IsArchived = false
            ORDER BY p.FileName
            """;
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: getAllPageTemplateMicroSummaries.jpql | JpqlQuery
```text
SELECT p FROM PageTemplate p
WHERE p.IsArchived = false
ORDER BY p.FileName
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {
    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        String jpql = """
            SELECT DISTINCT t FROM PageTemplate t
            LEFT JOIN FETCH t.PageTemplateRegions
            WHERE t.PageTemplateId = :pageTemplateId
            """;
        return em.createQuery(jpql, PageTemplate.class)
                .setParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: getPageTemplateDetailsById.jpql | JpqlQuery
```text
SELECT DISTINCT t FROM PageTemplate t
LEFT JOIN FETCH t.PageTemplateRegions
WHERE t.PageTemplateId = :pageTemplateId
```

FILE: GetPageDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsById {
    public static TypedQuery<PageVersion> getPageDetailsById(EntityManager em, int pageId) {
        String jpql = """
            SELECT v FROM PageVersion v
            WHERE v.PageId = :pageId
              AND v.PageTemplate.IsArchived = false
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            """;
        return em.createQuery(jpql, PageVersion.class)
                .setParameter("pageId", pageId)
                .setMaxResults(1);
    }
}
```

FILE: getPageDetailsById.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v
WHERE v.PageId = :pageId
  AND v.PageTemplate.IsArchived = false
ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
         CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
         v.CreateDate DESC
```

FILE: GetPageRegionDetailsByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionId {
    public static TypedQuery<PageTemplateRegion> getPageRegionDetailsByPageVersionId(EntityManager em, int pageVersionId) {
        String jpql = """
            SELECT r FROM PageVersion v
            JOIN v.PageTemplate t
            JOIN t.PageTemplateRegions r
            WHERE v.PageVersionId = :pageVersionId
              AND t.IsArchived = false
              AND r.IsCustomEntityRegion = false
            ORDER BY r.UpdateDate
            """;
        return em.createQuery(jpql, PageTemplateRegion.class)
                .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: getPageRegionDetailsByPageVersionId.jpql | JpqlQuery
```text
SELECT r FROM PageVersion v
JOIN v.PageTemplate t
JOIN t.PageTemplateRegions r
WHERE v.PageVersionId = :pageVersionId
  AND t.IsArchived = false
  AND r.IsCustomEntityRegion = false
ORDER BY r.UpdateDate
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {
    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        String jpql = """
            SELECT DISTINCT p FROM Page p
            LEFT JOIN FETCH p.AccessRules
            WHERE p.PageId = :pageId
            """;
        return em.createQuery(jpql, Page.class)
                .setParameter("pageId", pageId);
    }
}
```

FILE: getPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p
LEFT JOIN FETCH p.AccessRules
WHERE p.PageId = :pageId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {
    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        String jpql = """
            SELECT DISTINCT d FROM PageDirectory d
            LEFT JOIN FETCH d.AccessRules
            WHERE d.PageDirectoryId = :pageDirectoryId
            """;
        return em.createQuery(jpql, PageDirectory.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: getPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```text
SELECT DISTINCT d FROM PageDirectory d
LEFT JOIN FETCH d.AccessRules
WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetInheritedPageDirectoryAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageDirectoryAccessRules {
    public static TypedQuery<PageDirectoryClosure> getInheritedPageDirectoryAccessRules(EntityManager em, int pageDirectoryId) {
        String jpql = """
            SELECT c FROM PageDirectoryClosure c
            WHERE c.DescendantPageDirectoryId = :pageDirectoryId
              AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
              AND EXISTS (SELECT r FROM PageDirectoryAccessRule r
                          WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
            ORDER BY c.Distance DESC
            """;
        return em.createQuery(jpql, PageDirectoryClosure.class)
                .setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: getInheritedPageDirectoryAccessRules.jpql | JpqlQuery
```text
SELECT c FROM PageDirectoryClosure c
WHERE c.DescendantPageDirectoryId = :pageDirectoryId
  AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  AND EXISTS (SELECT r FROM PageDirectoryAccessRule r
              WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
ORDER BY c.Distance DESC
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not supplied by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Scope, stated plainly: this is a partial translation, not every input file. Rule 5 asks for every file; the input has about 100 files and about 43 query handlers, and a full translation did not fit in one reply. Translated: 13 entity classes (Locale, PageBlockType, PageBlockTypeTemplate, PageTemplate, PageTemplateRegion, Page, PageVersion, PageAccessRule, PageDirectory, PageDirectoryAccessRule, PageDirectoryClosure, PageDirectoryClosureKey for the composite key, User) and 10 queries (GetUserAsync from AuthenticateUserCredentialsQueryHandler, GetAllActiveLocales, GetAllPageBlockTypeSummaries, GetAllPageTemplateMicroSummaries, GetPageTemplateDetailsById, GetPageDetailsById, GetPageRegionDetailsByPageVersionId, GetPageAccessRuleSetDetailsByPageId, GetPageDirectoryAccessDetailsByPageDirectoryId, GetInheritedPageDirectoryAccessRules from the MapInheritedRules query).",
    "Not translated: CofoundryDbContext (EclipseLink has no DbContext; EntityManager replaces it), the EntityTypeConfiguration map classes (their content is carried into the entity annotations only for the translated entities), and every other entity class: EmailDomain, ImageAsset, ImageAssetGroup, ImageAssetGroupItem, ImageAssetTag, PageGroup, PageGroupItem, PageDirectoryLocale, PageDirectoryPath, PageTag, PagePublishStatusQuery, PageVersionBlock, Permission, Role, RolePermission, Tag, UserArea.",
    "Not translated queries: the remaining handlers, among them GetPageRouteLookup, GetPageSummariesByIdRange, GetPageRenderDetailsById, GetPageRenderDetailsByIdRange, GetPageRenderSummaryById, GetPageVersionBlockRenderDetailsById, GetPageVersionSummariesByPageId (paging helper), GetPageDirectoryTree, GetPageDirectoryEntityMicroSummariesByIdRange, GetPageVersionEntityMicroSummariesByIdRange, GetPageVersionBlockEntityMicroSummariesByIdRange, GetRoleDetailsByRoleCode, GetUserDetailsById, GetUserSummaryById, GetUserMicroSummaryByEmail, GetUserMicroSummaryById, GetUserMicroSummaryByUsername, ValidateUserAccountVerificationByEmail, GetUpdate* command queries, GetPageTemplateDetailsById count (CountAsync scalar), and the GetPageRenderDetailsById and GetPageRenderSummaryById runtime-chosen publish-status branches. Several depend on classes outside the excerpt, on caches or mappers, or on a query chosen at run time.",
    "Rehash-and-save write in AuthenticateUserCredentialsQueryHandler is not translated (it is a write, outside the query scope).",
    "Partial entity mapping: each translated entity maps only the columns the translated queries use or that are needed for their relations. Other columns of the same tables exist and are not mapped; the rows returned are the same.",
    "Property names are kept in PascalCase as field names (for example PageId, IsArchived) with getters getX/getIsX and setters setX, so JPQL refers to the same names as the input.",
    "Schema: every @Table carries schema = '{{schema}}'. JPQL contains no schema, and there is no native SQL, so no SqlQuery file is needed.",
    "Table names equal the class names, as the input's ToTable(nameof(...)) calls specify; PageDirectoryLocale is not translated.",
    "Date columns (DateTime, non-nullable or nullable) are mapped to java.time.LocalDateTime without the UTC conversion the input's IsUtc() applies; the values read are the stored values.",
    "Column types: C# bool maps to boolean (bit), int? to Integer, string? to String; the char(n) columns (UserAreaCode, IsCharType) are read as String and may come back padded with spaces, as in EF Core.",
    "WorkFlowStatus numeric values are not in the input. Assumed Draft = 1 and Published = 2 in GetPageDetailsById's ordering; if the enum differs, the ordering must be changed.",
    "GetPageDetailsById: the ordering uses CASE expressions in ORDER BY, which the JPA specification does not list as an ORDER BY item; assumed EclipseLink accepts them. FirstOrDefault is mapped with setMaxResults(1).",
    "DISTINCT with LEFT JOIN FETCH is used so each root entity appears once, which EclipseLink requires for collection fetch joins. Ties in ordering (equal LocaleName, Name, FileName, Distance, UpdateDate) may come back in a different order than EF Core returns them.",
    "GetAllPageBlockTypeSummaries: the DISTINCT with ORDER BY on Name works because Name is in the selected entity.",
    "GetUserAsync: the input's uniquification of the username is done in the caller; the parameter is named uniqueUsername and must receive the already uniquified value. The EF Core FilterByUserArea and FilterCanSignIn extensions were read as the Where clauses they wrap.",
    "GetPageRegionDetailsByPageVersionId: the input's handler left the regions query text commented out and returned an undefined variable; the query here is the commented-out text translated, which the input's intent describes.",
    "GetPageAccessRuleSetDetailsByPageId: the page query keeps the access-rule collection through a fetch join; single-row behaviour of SingleOrDefault is left to the caller.",
    "GetInheritedPageDirectoryAccessRules: returns the closure rows that the EF Core query returns, with the EXISTS filter equal to the input's AccessRules.Count != 0 test. The ancestor directories' access rules are not fetched by this query; the caller must load them with a separate query, as the input's Include chain did.",
    "The Java query classes use the Jakarta Persistence 3.x API (jakarta.persistence) which EclipseLink 5.0.0 provides; no persistence unit, no configuration and no connection string is supplied, as instructed.",
    "The JPQL text is held twice: inside each Java query class and as the separate .jpql file; they are identical.",
    "The file names of the .jpql files use the method name (for example getUserAsync.jpql), and the Java classes are named after the query (for example GetUserAsync.java).",
    "Package Shop is used for all files as instructed, though the input's namespace is Cofoundry.Domain.Data.",
    "Nothing was compiled or executed; no tools, web searches or files were used by my interface; no memory, custom instructions or project context was supplied."
  ]
}
```