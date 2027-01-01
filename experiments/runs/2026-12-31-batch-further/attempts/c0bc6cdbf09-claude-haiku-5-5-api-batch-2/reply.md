FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int EmailDomainId;
    private String Name;
    private byte[] NameHash;
    private LocalDateTime CreateDate;

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int v) { EmailDomainId = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] v) { NameHash = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetId;
    private String FileName;
    private String FileNameOnDisk;
    private String FileExtension;
    private String VerificationToken;
    private int WidthInPixels;
    private int HeightInPixels;
    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;
    private String Title;
    private long FileSizeInBytes;
    private LocalDateTime FileUpdateDate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime UpdateDate;
    private int UpdaterId;
    @ManyToOne
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int v) { ImageAssetId = v; }
    public String getFileName() { return FileName; }
    public void setFileName(String v) { FileName = v; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String v) { FileNameOnDisk = v; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String v) { FileExtension = v; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String v) { VerificationToken = v; }
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int v) { WidthInPixels = v; }
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int v) { HeightInPixels = v; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer v) { DefaultAnchorLocation = v; }
    public String getTitle() { return Title; }
    public void setTitle(String v) { Title = v; }
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long v) { FileSizeInBytes = v; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime v) { FileUpdateDate = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int v) { UpdaterId = v; }
    public User getUpdater() { return Updater; }
    public void setUpdater(User v) { Updater = v; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetGroupId;
    private String GroupName;
    private Integer ParentImageAssetGroupId;
    @ManyToOne
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String v) { GroupName = v; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer v) { ParentImageAssetGroupId = v; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup v) { ParentImageAssetGroup = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {
    @Id
    private int ImageAssetId;
    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;
    @Id
    private int ImageAssetGroupId;
    @ManyToOne
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public static class ImageAssetGroupItemId implements java.io.Serializable {
        public int ImageAssetId;
        public int ImageAssetGroupId;
        public ImageAssetGroupItemId() {}
        @Override public boolean equals(Object o) { return o instanceof ImageAssetGroupItemId k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
        @Override public int hashCode() { return java.util.Objects.hash(ImageAssetId, ImageAssetGroupId); }
    }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int v) { ImageAssetId = v; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset v) { ImageAsset = v; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int v) { ImageAssetGroupId = v; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup v) { ImageAssetGroup = v; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int v) { Ordering = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.ImageAssetTagId.class)
public class ImageAssetTag {
    @Id
    private int ImageAssetId;
    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;
    @Id
    private int TagId;
    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public static class ImageAssetTagId implements java.io.Serializable {
        public int ImageAssetId;
        public int TagId;
        public ImageAssetTagId() {}
        @Override public boolean equals(Object o) { return o instanceof ImageAssetTagId k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
        @Override public int hashCode() { return java.util.Objects.hash(ImageAssetId, TagId); }
    }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int v) { ImageAssetId = v; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset v) { ImageAsset = v; }
    public int getTagId() { return TagId; }
    public void setTagId(int v) { TagId = v; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag v) { Tag = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int LocaleId;
    private Integer ParentLocaleId;
    @ManyToOne
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;
    private String IETFLanguageTag;
    private String LocaleName;
    private boolean IsActive;

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int v) { LocaleId = v; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer v) { ParentLocaleId = v; }
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale v) { ParentLocale = v; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String v) { IETFLanguageTag = v; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String v) { LocaleName = v; }
    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean v) { IsActive = v; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageId;
    private int PageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private Integer LocaleId;
    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;
    private String UrlPath;
    private int PageTypeId;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode;
    private LocalDateTime PublishDate;
    private LocalDateTime LastPublishDate;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "Page")
    private List<PageAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "Page")
    private List<PageTag> PageTags = new ArrayList<>();
    @OneToMany(mappedBy = "Page")
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer v) { LocaleId = v; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale v) { Locale = v; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String v) { UrlPath = v; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int v) { PageTypeId = v; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String v) { PublishStatusCode = v; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime v) { PublishDate = v; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime v) { LastPublishDate = v; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int v) { AccessRuleViolationActionId = v; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea v) { UserAreaForSignInRedirect = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> v) { AccessRules = v; }
    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> v) { PageTags = v; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> v) { PagePublishStatusQueries = v; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageAccessRuleId;
    private int PageId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    private String UserAreaCode;
    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private Integer RoleId;
    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int v) { PageAccessRuleId = v; }
    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea v) { UserArea = v; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer v) { RoleId = v; }
    public Role getRole() { return Role; }
    public void setRole(Role v) { Role = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeId;
    private String Name;
    private String Description;
    private String FileName;
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageBlockType")
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public String getDescription() { return Description; }
    public void setDescription(String v) { Description = v; }
    public String getFileName() { return FileName; }
    public void setFileName(String v) { FileName = v; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean v) { IsArchived = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> v) { PageBlockTemplates = v; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeTemplateId;
    private int PageBlockTypeId;
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    private String Name;
    private String FileName;
    private LocalDateTime CreateDate;
    private String Description;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int v) { PageBlockTypeTemplateId = v; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType v) { PageBlockType = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public String getFileName() { return FileName; }
    public void setFileName(String v) { FileName = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public String getDescription() { return Description; }
    public void setDescription(String v) { Description = v; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryId;
    private Integer ParentPageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;
    private String Name;
    private String UrlPath;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageDirectory")
    private List<Page> Pages = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();
    @OneToOne(mappedBy = "PageDirectory")
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer v) { ParentPageDirectoryId = v; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory v) { ParentPageDirectory = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String v) { UrlPath = v; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int v) { AccessRuleViolationActionId = v; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String v) { UserAreaCodeForSignInRedirect = v; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea v) { UserAreaForSignInRedirect = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public List<Page> getPages() { return Pages; }
    public void setPages(List<Page> v) { Pages = v; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> v) { AccessRules = v; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> v) { PageDirectoryLocales = v; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath v) { PageDirectoryPath = v; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryAccessRuleId;
    private int PageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private String UserAreaCode;
    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private Integer RoleId;
    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int v) { PageDirectoryAccessRuleId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea v) { UserArea = v; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer v) { RoleId = v; }
    public Role getRole() { return Role; }
    public void setRole(Role v) { Role = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.PageDirectoryClosureId.class)
public class PageDirectoryClosure {
    @Id
    private int AncestorPageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;
    @Id
    private int DescendantPageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;
    private int Distance;

    public static class PageDirectoryClosureId implements java.io.Serializable {
        public int AncestorPageDirectoryId;
        public int DescendantPageDirectoryId;
        public PageDirectoryClosureId() {}
        @Override public boolean equals(Object o) { return o instanceof PageDirectoryClosureId k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
        @Override public int hashCode() { return java.util.Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
    }

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int v) { AncestorPageDirectoryId = v; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory v) { AncestorPageDirectory = v; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int v) { DescendantPageDirectoryId = v; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory v) { DescendantPageDirectory = v; }
    public int getDistance() { return Distance; }
    public void setDistance(int v) { Distance = v; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageDirectoryLocaleId;
    private int PageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private int LocaleId;
    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;
    private String UrlPath;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int v) { PageDirectoryLocaleId = v; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int v) { LocaleId = v; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale v) { Locale = v; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String v) { UrlPath = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id
    private int PageDirectoryId;
    @OneToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private int Depth;
    private String FullUrlPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int v) { PageDirectoryId = v; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory v) { PageDirectory = v; }
    public int getDepth() { return Depth; }
    public void setDepth(int v) { Depth = v; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String v) { FullUrlPath = v; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageGroupId;
    private String GroupName;
    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;
    @ManyToOne
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageGroup")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int v) { PageGroupId = v; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String v) { GroupName = v; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer v) { ParentGroupId = v; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup v) { ParentPageGroup = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> v) { PageGroupItems = v; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.PageGroupItemId.class)
public class PageGroupItem {
    @Id
    private int PageId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private int PageGroupId;
    @ManyToOne
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;
    private int Ordering;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime CreateDate;

    public static class PageGroupItemId implements java.io.Serializable {
        public int PageId;
        public int PageGroupId;
        public PageGroupItemId() {}
        @Override public boolean equals(Object o) { return o instanceof PageGroupItemId k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
        @Override public int hashCode() { return java.util.Objects.hash(PageId, PageGroupId); }
    }

    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int v) { PageGroupId = v; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup v) { PageGroup = v; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int v) { Ordering = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.PageTagId.class)
public class PageTag {
    @Id
    private int PageId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private int TagId;
    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public static class PageTagId implements java.io.Serializable {
        public int PageId;
        public int TagId;
        public PageTagId() {}
        @Override public boolean equals(Object o) { return o instanceof PageTagId k && k.PageId == PageId && k.TagId == TagId; }
        @Override public int hashCode() { return java.util.Objects.hash(PageId, TagId); }
    }

    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }
    public int getTagId() { return TagId; }
    public void setTagId(int v) { TagId = v; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag v) { Tag = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateId;
    private int PageTypeId;
    private String FileName;
    private String FullPath;
    private String Name;
    private String Description;
    private String CustomEntityDefinitionCode;
    private String CustomEntityModelType;
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int v) { PageTemplateId = v; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int v) { PageTypeId = v; }
    public String getFileName() { return FileName; }
    public void setFileName(String v) { FileName = v; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String v) { FullPath = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public String getDescription() { return Description; }
    public void setDescription(String v) { Description = v; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String v) { CustomEntityDefinitionCode = v; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String v) { CustomEntityModelType = v; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean v) { IsArchived = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> v) { PageTemplateRegions = v; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateRegionId;
    private int PageTemplateId;
    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    private String Name;
    private boolean IsCustomEntityRegion;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int v) { PageTemplateId = v; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate v) { PageTemplate = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean v) { IsCustomEntityRegion = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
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
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    @ManyToOne
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageVersion")
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int v) { PageVersionId = v; }
    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int v) { PageTemplateId = v; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate v) { PageTemplate = v; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int v) { DisplayVersion = v; }
    public String getTitle() { return Title; }
    public void setTitle(String v) { Title = v; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String v) { MetaDescription = v; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int v) { WorkFlowStatusId = v; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean v) { ExcludeFromSitemap = v; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String v) { OpenGraphTitle = v; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String v) { OpenGraphDescription = v; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer v) { OpenGraphImageId = v; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset v) { OpenGraphImageAsset = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> v) { PagePublishStatusQueries = v; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageVersionBlockId;
    private int PageVersionId;
    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;
    private int PageTemplateRegionId;
    @ManyToOne
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;
    private int PageBlockTypeId;
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    private String SerializedData;
    private int Ordering;
    private Integer PageBlockTypeTemplateId;
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int v) { PageVersionBlockId = v; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int v) { PageVersionId = v; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion v) { PageVersion = v; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int v) { PageTemplateRegionId = v; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion v) { PageTemplateRegion = v; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType v) { PageBlockType = v; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String v) { SerializedData = v; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int v) { Ordering = v; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer v) { PageBlockTypeTemplateId = v; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate v) { PageBlockTypeTemplate = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime v) { UpdateDate = v; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {
    @Id
    private int PageId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private short PublishStatusQueryId;
    private int PageVersionId;
    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public static class PagePublishStatusQueryId implements java.io.Serializable {
        public int PageId;
        public short PublishStatusQueryId;
        public PagePublishStatusQueryId() {}
        @Override public boolean equals(Object o) { return o instanceof PagePublishStatusQueryId k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
        @Override public int hashCode() { return java.util.Objects.hash(PageId, PublishStatusQueryId); }
    }

    public int getPageId() { return PageId; }
    public void setPageId(int v) { PageId = v; }
    public Page getPage() { return Page; }
    public void setPage(Page v) { Page = v; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short v) { PublishStatusQueryId = v; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int v) { PageVersionId = v; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion v) { PageVersion = v; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PermissionId;
    private String EntityDefinitionCode;
    private String PermissionCode;

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int v) { PermissionId = v; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String v) { EntityDefinitionCode = v; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String v) { PermissionCode = v; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int RoleId;
    private String Title;
    private String RoleCode;
    private String UserAreaCode;
    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int v) { RoleId = v; }
    public String getTitle() { return Title; }
    public void setTitle(String v) { Title = v; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String v) { RoleCode = v; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea v) { UserArea = v; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.RolePermissionId.class)
public class RolePermission {
    @Id
    private int RoleId;
    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    @Id
    private int PermissionId;
    @ManyToOne
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public static class RolePermissionId implements java.io.Serializable {
        public int RoleId;
        public int PermissionId;
        public RolePermissionId() {}
        @Override public boolean equals(Object o) { return o instanceof RolePermissionId k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
        @Override public int hashCode() { return java.util.Objects.hash(RoleId, PermissionId); }
    }

    public int getRoleId() { return RoleId; }
    public void setRoleId(int v) { RoleId = v; }
    public Role getRole() { return Role; }
    public void setRole(Role v) { Role = v; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int v) { PermissionId = v; }
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission v) { Permission = v; }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int TagId;
    private String TagText;
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; }
    public void setTagId(int v) { TagId = v; }
    public String getTagText() { return TagText; }
    public void setTagText(String v) { TagText = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "User", schema = "{{schema}}")
public class User {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int UserId;
    private String FirstName;
    private String LastName;
    private String DisplayName;
    private String Email;
    private String UniqueEmail;
    private String Username;
    private String UniqueUsername;
    private Integer EmailDomainId;
    @ManyToOne
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;
    private String Password;
    private Integer PasswordHashVersion;
    private String SecurityStamp;
    private LocalDateTime DeletedDate;
    private LocalDateTime DeactivatedDate;
    private LocalDateTime LastPasswordChangeDate;
    private LocalDateTime LastSignInDate;
    private LocalDateTime PreviousSignInDate;
    private boolean RequirePasswordChange;
    private int RoleId;
    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private String UserAreaCode;
    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private Boolean IsSystemAccount;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getUserId() { return UserId; }
    public void setUserId(int v) { UserId = v; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String v) { FirstName = v; }
    public String getLastName() { return LastName; }
    public void setLastName(String v) { LastName = v; }
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String v) { DisplayName = v; }
    public String getEmail() { return Email; }
    public void setEmail(String v) { Email = v; }
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String v) { UniqueEmail = v; }
    public String getUsername() { return Username; }
    public void setUsername(String v) { Username = v; }
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String v) { UniqueUsername = v; }
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer v) { EmailDomainId = v; }
    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain v) { EmailDomain = v; }
    public String getPassword() { return Password; }
    public void setPassword(String v) { Password = v; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer v) { PasswordHashVersion = v; }
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String v) { SecurityStamp = v; }
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime v) { DeletedDate = v; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime v) { DeactivatedDate = v; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime v) { LastPasswordChangeDate = v; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime v) { LastSignInDate = v; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime v) { PreviousSignInDate = v; }
    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean v) { RequirePasswordChange = v; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int v) { RoleId = v; }
    public Role getRole() { return Role; }
    public void setRole(Role v) { Role = v; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea v) { UserArea = v; }
    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean v) { IsSystemAccount = v; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime v) { AccountVerifiedDate = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    private String UserAreaCode;
    private String Name;

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
}
```

FILE: GetUserAsync.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserAsync {
    public static TypedQuery<User> getUserAsync(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> q = em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername", User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("uniqueUsername", uniqueUsername);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: getUserAsync.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery("SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName", Locale.class);
    }
}
```

FILE: getAllActiveLocales.jpql | JpqlQuery
```sql
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {
    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery("SELECT DISTINCT p FROM PageBlockType p LEFT JOIN FETCH p.PageBlockTemplates WHERE p.IsArchived = false ORDER BY p.Name", PageBlockType.class);
    }
}
```

FILE: getAllPageBlockTypeSummaries.jpql | JpqlQuery
```sql
SELECT DISTINCT p FROM PageBlockType p LEFT JOIN FETCH p.PageBlockTemplates WHERE p.IsArchived = false ORDER BY p.Name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery("SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales", PageDirectory.class);
    }
}
```

FILE: getAllPageDirectoryRoutes.jpql | JpqlQuery
```sql
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery("SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName");
    }
}
```

FILE: getAllPageGroupMicroSummaries.jpql | JpqlQuery
```sql
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery("SELECT g, g.Creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroup = g) FROM PageGroup g ORDER BY g.GroupName");
    }
}
```

FILE: getAllPageGroupSummaries.jpql | JpqlQuery
```sql
SELECT g, g.Creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroup = g) FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery("SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName", PageTemplate.class);
    }
}
```

FILE: getAllPageTemplateMicroSummaries.jpql | JpqlQuery
```sql
SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName
```

FILE: GetPageAccessRuleSetByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetByPageId {
    public static TypedQuery<Page> getPageAccessRuleSetByPageId(EntityManager em, int pageId) {
        TypedQuery<Page> q = em.createQuery("SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId", Page.class);
        q.setParameter("pageId", pageId);
        return q;
    }
}
```

FILE: getPageAccessRuleSetByPageId.jpql | JpqlQuery
```sql
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId
```

FILE: GetInheritedPageAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageAccessRules {
    public static TypedQuery<PageDirectoryClosure> getInheritedPageAccessRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> q = em.createQuery("SELECT DISTINCT c FROM PageDirectoryClosure c LEFT JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC", PageDirectoryClosure.class);
        q.setParameter("pageDirectoryId", pageDirectoryId);
        return q;
    }
}
```

FILE: getInheritedPageAccessRules.jpql | JpqlQuery
```sql
SELECT DISTINCT c FROM PageDirectoryClosure c LEFT JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageVersionById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionById {
    public static TypedQuery<PageVersion> getPageVersionById(EntityManager em, int id) {
        TypedQuery<PageVersion> q = em.createQuery("SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate JOIN FETCH v.Page pg JOIN FETCH pg.Creator LEFT JOIN FETCH pg.PageTags pt LEFT JOIN FETCH pt.Tag LEFT JOIN FETCH v.OpenGraphImageAsset oga LEFT JOIN FETCH oga.Creator WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC", PageVersion.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: getPageVersionById.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate JOIN FETCH v.Page pg JOIN FETCH pg.Creator LEFT JOIN FETCH pg.PageTags pt LEFT JOIN FETCH pt.Tag LEFT JOIN FETCH v.OpenGraphImageAsset oga LEFT JOIN FETCH oga.Creator WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageDirectoryAccessDetails.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetails {
    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetails(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectory> q = em.createQuery("SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId", PageDirectory.class);
        q.setParameter("pageDirectoryId", pageDirectoryId);
        return q;
    }
}
```

FILE: getPageDirectoryAccessDetails.jpql | JpqlQuery
```sql
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetInheritedPageDirectoryAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetInheritedPageDirectoryAccessRules {
    public static TypedQuery<PageDirectoryClosure> getInheritedPageDirectoryAccessRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> q = em.createQuery("SELECT DISTINCT c FROM PageDirectoryClosure c LEFT JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC", PageDirectoryClosure.class);
        q.setParameter("pageDirectoryId", pageDirectoryId);
        return q;
    }
}
```

FILE: getInheritedPageDirectoryAccessRules.jpql | JpqlQuery
```sql
SELECT DISTINCT c FROM PageDirectoryClosure c LEFT JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummaries.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryEntityMicroSummaries {
    public static Query getPageDirectoryEntityMicroSummaries(EntityManager em, Collection<Integer> pageDirectoryIds) {
        Query q = em.createQuery("SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds");
        q.setParameter("pageDirectoryIds", pageDirectoryIds);
        return q;
    }
}
```

FILE: getPageDirectoryEntityMicroSummaries.jpql | JpqlQuery
```sql
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {
    public static Query getPageDirectoryTree(EntityManager em) {
        return em.createQuery("SELECT d, d.Creator, (SELECT COUNT(p) FROM Page p WHERE p.PageDirectory = d) FROM PageDirectory d");
    }
}
```

FILE: getPageDirectoryTree.jpql | JpqlQuery
```sql
SELECT d, d.Creator, (SELECT COUNT(p) FROM Page p WHERE p.PageDirectory = d) FROM PageDirectory d
```

FILE: GetPageVersionBlocksForRegions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksForRegions {
    public static TypedQuery<PageVersionBlock> getPageVersionBlocksForRegions(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> q = em.createQuery("SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId", PageVersionBlock.class);
        q.setParameter("pageVersionId", pageVersionId);
        return q;
    }
}
```

FILE: getPageVersionBlocksForRegions.jpql | JpqlQuery
```sql
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId
```

FILE: GetPageVersionForRender.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForRender {
    public static TypedQuery<PageVersion> getPageVersionForRender(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> q = em.createQuery("SELECT v FROM PageVersion v JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId", PageVersion.class);
        q.setParameter("pageId", pageId);
        q.setParameter("pageVersionId", pageVersionId);
        return q;
    }
}
```

FILE: getPageVersionForRender.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageVersionBlocksForRender.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksForRender {
    public static TypedQuery<PageVersionBlock> getPageVersionBlocksForRender(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> q = em.createQuery("SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId", PageVersionBlock.class);
        q.setParameter("pageVersionId", pageVersionId);
        return q;
    }
}
```

FILE: getPageVersionBlocksForRender.jpql | JpqlQuery
```sql
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId
```

FILE: GetPageVersionBlocksForRenderRange.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksForRenderRange {
    public static TypedQuery<PageVersionBlock> getPageVersionBlocksForRenderRange(EntityManager em, Collection<Integer> pageVersionIds) {
        TypedQuery<PageVersionBlock> q = em.createQuery("SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :pageVersionIds", PageVersionBlock.class);
        q.setParameter("pageVersionIds", pageVersionIds);
        return q;
    }
}
```

FILE: getPageVersionBlocksForRenderRange.jpql | JpqlQuery
```sql
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :pageVersionIds
```

FILE: GetPageVersionForRenderSummary.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionForRenderSummary {
    public static TypedQuery<PageVersion> getPageVersionForRenderSummary(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> q = em.createQuery("SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId", PageVersion.class);
        q.setParameter("pageId", pageId);
        q.setParameter("pageVersionId", pageVersionId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: getPageVersionForRenderSummary.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPagesForRouteLookup.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPagesForRouteLookup {
    public static TypedQuery<Page> getPagesForRouteLookup(EntityManager em) {
        return em.createQuery("SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules", Page.class);
    }
}
```

FILE: getPagesForRouteLookup.jpql | JpqlQuery
```sql
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
```

FILE: GetPageVersionsForRouteLookup.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionsForRouteLookup {
    public static Query getPageVersionsForRouteLookup(EntityManager em) {
        return em.createQuery("SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false");
    }
}
```

FILE: getPageVersionsForRouteLookup.jpql | JpqlQuery
```sql
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false
```

FILE: GetPageTemplatesForRouteLookup.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageTemplatesForRouteLookup {
    public static Query getPageTemplatesForRouteLookup(EntityManager em) {
        return em.createQuery("SELECT t.PageTemplateId, (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = false), (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = true) FROM PageTemplate t WHERE t.IsArchived = false");
    }
}
```

FILE: getPageTemplatesForRouteLookup.jpql | JpqlQuery
```sql
SELECT t.PageTemplateId, (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = false), (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = true) FROM PageTemplate t WHERE t.IsArchived = false
```

FILE: GetPageAccessRulesForRouteLookup.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRulesForRouteLookup {
    public static TypedQuery<PageAccessRule> getPageAccessRulesForRouteLookup(EntityManager em) {
        return em.createQuery("SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId", PageAccessRule.class);
    }
}
```

FILE: getPageAccessRulesForRouteLookup.jpql | JpqlQuery
```sql
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageSummariesByIdRange {
    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, Collection<Integer> pageIds) {
        TypedQuery<Page> q = em.createQuery("SELECT pg FROM PagePublishStatusQuery q JOIN q.Page pg LEFT JOIN FETCH pg.Creator WHERE q.PublishStatusQueryId = 1 AND q.PageVersion.PageTemplate.IsArchived = false AND q.PageId IN :pageIds", Page.class);
        q.setParameter("pageIds", pageIds);
        return q;
    }
}
```

FILE: getPageSummariesByIdRange.jpql | JpqlQuery
```sql
SELECT pg FROM PagePublishStatusQuery q JOIN q.Page pg LEFT JOIN FETCH pg.Creator WHERE q.PublishStatusQueryId = 1 AND q.PageVersion.PageTemplate.IsArchived = false AND q.PageId IN :pageIds
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {
    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        TypedQuery<PageTemplate> q = em.createQuery("SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId", PageTemplate.class);
        q.setParameter("pageTemplateId", pageTemplateId);
        return q;
    }
}
```

FILE: getPageTemplateDetailsById.jpql | JpqlQuery
```sql
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummaries.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockEntityMicroSummaries {
    public static Query getPageVersionBlockEntityMicroSummaries(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        Query q = em.createQuery("SELECT m.PageVersionBlockId, m.PageVersion.PageId, m.PageVersion.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = m.PageVersion) FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionBlockId IN :pageVersionBlockIds");
        q.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return q;
    }
}
```

FILE: getPageVersionBlockEntityMicroSummaries.jpql | JpqlQuery
```sql
SELECT m.PageVersionBlockId, m.PageVersion.PageId, m.PageVersion.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = m.PageVersion) FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionEntityMicroSummaries.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionEntityMicroSummaries {
    public static Query getPageVersionEntityMicroSummaries(EntityManager em, Collection<Integer> pageVersionIds) {
        Query q = em.createQuery("SELECT v.PageVersionId, v.PageId, v.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = v) FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds");
        q.setParameter("pageVersionIds", pageVersionIds);
        return q;
    }
}
```

FILE: getPageVersionEntityMicroSummaries.jpql | JpqlQuery
```sql
SELECT v.PageVersionId, v.PageId, v.Title, (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = v) FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds
```

FILE: GetPageVersionBlockForRender.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockForRender {
    public static Query getPageVersionBlockForRender(EntityManager em, int pageVersionBlockId) {
        Query q = em.createQuery("SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId");
        q.setParameter("pageVersionBlockId", pageVersionBlockId);
        return q;
    }
}
```

FILE: getPageVersionBlockForRender.jpql | JpqlQuery
```sql
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrderedPageVersionBlockIds {
    public static TypedQuery<Integer> getOrderedPageVersionBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        TypedQuery<Integer> q = em.createQuery("SELECT m.PageVersionBlockId FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId = :pageVersionId AND m.PageTemplateRegionId = :pageTemplateRegionId ORDER BY m.Ordering", Integer.class);
        q.setParameter("pageVersionId", pageVersionId);
        q.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return q;
    }
}
```

FILE: getOrderedPageVersionBlockIds.jpql | JpqlQuery
```sql
SELECT m.PageVersionBlockId FROM PageVersionBlock m WHERE m.PageBlockType.IsArchived = false AND m.PageVersionId = :pageVersionId AND m.PageTemplateRegionId = :pageTemplateRegionId ORDER BY m.Ordering
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int pageId, int pageNumber, int pageSize) {
        TypedQuery<PageVersion> q = em.createQuery("SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC", PageVersion.class);
        q.setParameter("pageId", pageId);
        q.setFirstResult((pageNumber - 1) * pageSize);
        q.setMaxResults(pageSize);
        return q;
    }
}
```

FILE: getPageVersionSummariesByPageId.jpql | JpqlQuery
```sql
SELECT v FROM PageVersion v JOIN FETCH v.Creator JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodes {
    public static Query getRoleCodes(EntityManager em) {
        return em.createQuery("SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL");
    }
}
```

FILE: getRoleCodes.jpql | JpqlQuery
```sql
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandById {
    public static Query getUpdateCurrentUserCommandById(EntityManager em, int userId) {
        Query q = em.createQuery("SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId");
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: getUpdateCurrentUserCommandById.jpql | JpqlQuery
```sql
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandById {
    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, int id) {
        TypedQuery<Page> q = em.createQuery("SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :id", Page.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: getUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```sql
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :id
```

FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandById {
    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int id) {
        TypedQuery<Page> q = em.createQuery("SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :id", Page.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: getUpdatePageCommandById.jpql | JpqlQuery
```sql
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandById {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int id) {
        TypedQuery<PageDirectory> q = em.createQuery("SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :id", PageDirectory.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: getUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```sql
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandById {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, int id) {
        TypedQuery<PageDirectory> q = em.createQuery("SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id", PageDirectory.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: getUpdatePageDirectoryCommandById.jpql | JpqlQuery
```sql
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandById {
    public static Query getUpdatePageDraftVersionCommandById(EntityManager em, int id) {
        Query q = em.createQuery("SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id AND v.WorkFlowStatusId = 1");
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: getUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```sql
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id AND v.WorkFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandById {
    public static Query getUpdatePageVersionBlockCommandById(EntityManager em, int id) {
        Query q = em.createQuery("SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :id");
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: getUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```sql
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :id
```

FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandById {
    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int id) {
        TypedQuery<User> q = em.createQuery("SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :id", User.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: getUpdateUserCommandById.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :id
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsById {
    public static TypedQuery<User> getUserDetailsById(EntityManager em, int userId) {
        TypedQuery<User> q = em.createQuery("SELECT u FROM User u LEFT JOIN FETCH u.Creator LEFT JOIN FETCH u.Role WHERE u.UserId = :userId", User.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: getUserDetailsById.jpql | JpqlQuery
```sql
SELECT u FROM User u LEFT JOIN FETCH u.Creator LEFT JOIN FETCH u.Role WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {
    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        TypedQuery<User> q = em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email", User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("email", email);
        return q;
    }
}
```

FILE: getUserMicroSummaryByEmail.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
```

FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById {
    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int userId) {
        TypedQuery<User> q = em.createQuery("SELECT u FROM User u WHERE u.UserId = :userId", User.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: getUserMicroSummaryById.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {
    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> q = em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername", User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("uniqueUsername", uniqueUsername);
        return q;
    }
}
```

FILE: getUserMicroSummaryByUsername.jpql | JpqlQuery
```sql
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryById {
    public static TypedQuery<User> getUserSummaryById(EntityManager em, int userId) {
        TypedQuery<User> q = em.createQuery("SELECT u FROM User u LEFT JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId", User.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: getUserSummaryById.jpql | JpqlQuery
```sql
SELECT u FROM User u LEFT JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId
```

FILE: GetUserEmailById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserEmailById {
    public static TypedQuery<String> getUserEmailById(EntityManager em, int userId) {
        TypedQuery<String> q = em.createQuery("SELECT u.Email FROM User u WHERE u.UserId = :userId", String.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: getUserEmailById.jpql | JpqlQuery
```sql
SELECT u.Email FROM User u WHERE u.UserId = :userId
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package is 'Shop' as the form's example states for every entity and query file; the input's C# namespace Cofoundry.Domain.Data is not used as the Java package.",
    "CofoundryDbContext has no counterpart: EclipseLink builds the persistence unit from the @Entity classes, and DbSets are replaced by JPQL queries. No file is produced for it.",
    "Map classes (IEntityTypeConfiguration) are translated into annotations on the entity classes: ToTable -> @Table with schema {{schema}}, HasKey/composite keys -> @Id/@IdClass, IDENTITY ids -> GenerationType.IDENTITY, ValueGeneratedNever -> plain @Id, HasForeignKey -> @ManyToOne/@OneToMany/@OneToOne with insertable=false, updatable=false on the relation, HasColumnName -> @Column. IsUtc, IsNVarCharMaxType, IsCharType, IsUnicode and HasMaxLength have no read-side effect and are not reproduced.",
    "HasTrigger declarations are not mapped; triggers belong to the existing database.",
    "Type mapping: int -> int (Integer for nullable), bit NOT NULL -> boolean, bit NULL -> Boolean, bigint -> long, smallint -> short, datetime2 -> java.time.LocalDateTime, binary(32) -> byte[], nvarchar/char/varchar -> String. Column names default to the attribute names, so @Column is given only where the names differ.",
    "Property names are kept in PascalCase as the input has them (fields and accessors such as getUserId), not converted to Java camelCase.",
    "Composite keys use @IdClass with a public static nested Serializable class inside the entity (for example PageTag.PageTagId) instead of separate top-level files; these nested classes are the only public types beyond the one top-level public class per file.",
    "Only the inverse collections that the active query code uses are mapped (Page.AccessRules, Page.PageTags, Page.PagePublishStatusQueries, PageVersion.PagePublishStatusQueries, PageDirectory.Pages, PageDirectory.AccessRules, PageDirectory.PageDirectoryLocales, PageDirectory.PageDirectoryPath, PageBlockType.PageBlockTemplates, PageTemplate.PageTemplateRegions, PageGroup.PageGroupItems). Other inverse collections such as UserArea.Users, Role.RolePermissions, Locale.ChildLocales, EmailDomain.Users, ImageAsset.ImageAssetTags and PageVersion.PageVersionBlocks are omitted.",
    "Non-mapped members are dropped: interfaces (IEntityTag, IEntityAccessRule, ICreateAuditable and similar), Obsolete attributes (the classes ImageAssetGroup, ImageAssetGroupItem and PageGroup, PageGroupItem remain mapped), and logic methods such as Permission.GetUniqueCode, PageTemplate.IsCustomEntityTemplate, Role.IsAnonymousRole, User.IsEnabled and User.CanSignIn.",
    "Enum values are assumed: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2 (used as literals in JPQL), and PublishStatusQuery.Latest = 1 (used as a literal in getPageSummariesByIdRange).",
    "Queries are translated only from active code. Queries inside commented-out bodies or in handlers whose active code does not compile are not translated: GetRegionsAsync (its region query is commented out and the return refers to an undefined variable), the PagePublishStatusQueries branch of GetPageDetails render queries (QueryPageAsync else-branch uses an undefined queryResult), the GetPages query of GetPageRenderDetailsByIdRange (commented out, dbResults undefined), the PagePublishStatusQueries branch of GetPageRenderSummaryById (commented out), and the custom template lookup of GetPageVersionBlockRenderDetails (commented out).",
    "Query naming: each query file's class and method are named after the DB query (for example GetUserAsync / getUserAsync for the private helper GetUserAsync in AuthenticateUserCredentialsQueryHandler). Parameter names follow the handler's local variables or query properties.",
    "Projections (PageGroupMicroSummary, PageGroupSummaryQueryModel, RootEntityMicroSummary, PageTemplateQueryResult and similar) are not in the input, so projection queries return javax-free Query rows as Object[] (positional columns in the order of the JPQL SELECT list); the caller maps them. Entity-returning queries that EF projects into DTOs return the entity itself.",
    "EF Include on required navigations becomes JOIN FETCH and on optional navigations LEFT JOIN FETCH; collection fetches use DISTINCT where ORDER BY does not conflict with SQL Server DISTINCT rules, and otherwise rely on the first row (getPageVersionById, getPageVersionSummariesByPageId, getPageVersionForRender), which is the only row the handler uses.",
    "The ORDER BY CASE WHEN ... expressions (getPageVersionById, getPageVersionSummariesByPageId) are not standard JPQL ordering items; EclipseLink is assumed to accept them. The aliased JOIN FETCH forms are an EclipseLink extension and are assumed to be accepted.",
    "Paging for getPageVersionSummariesByPageId is assumed to come from the source query's PageNumber (1-based) and PageSize parameters; the total count of ToPagedResultAsync is not translated and must be run by the caller.",
    "FirstOrDefaultAsync is translated with setMaxResults(1) (getUserAsync, getPageVersionForRenderSummary); SingleOrDefaultAsync and FirstOrDefaultAsync elsewhere leave the result list to the caller (getSingleResult or the first row).",
    "AsNoTracking is not translated: it does not change the returned rows.",
    "EF's Contains over an empty collection has no JPQL equivalent with an empty IN list; the caller must not pass an empty collection to the IN-parameter queries (getPageDirectoryEntityMicroSummaries, getPageVersionBlocksForRenderRange, getPageSummariesByIdRange, getPageVersionBlockEntityMicroSummaries, getPageVersionEntityMicroSummaries).",
    "IsPreviousVersion (Count == 0) is returned as a count from a COUNT subquery in getPageVersionBlockEntityMicroSummaries and getPageVersionEntityMicroSummaries; the caller converts it to a boolean (count == 0).",
    "The EF projection of d.Name ?? d.UrlPath is translated as COALESCE(d.Name, d.UrlPath); the entity definition name and code of the EF projection come from a repository outside the database and are not translated.",
    "The role-code lookup (GetRoleCodes) returns all role codes; the dictionary creation with duplicate-key behavior is left to the caller.",
    "The data-access files contain no native SQL, so no SqlQuery file is produced.",
    "Each query method is a static method and takes the EntityManager as its first parameter; the Query and TypedQuery results are returned with all parameters set and not executed.",
    "Dates are stored in UTC (process and server time zone is UTC), so LocalDateTime values need no conversion."
  ]
}
```