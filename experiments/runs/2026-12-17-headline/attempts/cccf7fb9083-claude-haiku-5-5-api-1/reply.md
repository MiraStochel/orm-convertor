FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int EmailDomainId;

    @Column(length = 255, nullable = false)
    private String Name;

    private byte[] NameHash;

    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain")
    private List<User> Users;

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int v) { EmailDomainId = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] v) { NameHash = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> v) { Users = v; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetId;

    @Column(length = 130, nullable = false)
    private String FileName;

    @Column(length = 50, nullable = false)
    private String FileNameOnDisk;

    @Column(length = 30, nullable = false)
    private String FileExtension;

    @Column(length = 6, nullable = false)
    private String VerificationToken;

    private int WidthInPixels;
    private int HeightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(length = 130, nullable = false)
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

    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetGroupItem> ImageAssetGroupItems;

    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetTag> ImageAssetTags;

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
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> v) { ImageAssetGroupItems = v; }
    public List<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(List<ImageAssetTag> v) { ImageAssetTags = v; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetGroupId;

    @Column(length = 64, nullable = false)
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

    @OneToMany(mappedBy = "ImageAssetGroup")
    private List<ImageAssetGroupItem> ImageAssetGroupItems;

    @OneToMany(mappedBy = "ParentImageAssetGroup")
    private List<ImageAssetGroup> ChildImageAssetGroups;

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
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> v) { ImageAssetGroupItems = v; }
    public List<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> v) { ChildImageAssetGroups = v; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.Key.class)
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

    public static class Key implements Serializable {
        public int ImageAssetId;
        public int ImageAssetGroupId;
        public Key() { }
        public Key(int ImageAssetId, int ImageAssetGroupId) { this.ImageAssetId = ImageAssetId; this.ImageAssetGroupId = ImageAssetGroupId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
        @Override public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.Key.class)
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

    public static class Key implements Serializable {
        public int ImageAssetId;
        public int TagId;
        public Key() { }
        public Key(int ImageAssetId, int TagId) { this.ImageAssetId = ImageAssetId; this.TagId = TagId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
        @Override public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.List;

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

    @Column(length = 16, nullable = false)
    private String IETFLanguageTag;

    @Column(length = 64, nullable = false)
    private String LocaleName;

    private boolean IsActive;

    @OneToMany(mappedBy = "ParentLocale")
    private List<Locale> ChildLocales;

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
    public List<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(List<Locale> v) { ChildLocales = v; }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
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

    @Column(length = 200, nullable = false)
    private String UrlPath;

    private int PageTypeId;

    @Column(length = 6)
    private String CustomEntityDefinitionCode;

    @Column(length = 1)
    private String PublishStatusCode;

    private LocalDateTime PublishDate;
    private LocalDateTime LastPublishDate;
    private int AccessRuleViolationActionId;

    @Column(length = 3)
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
    private List<PageGroupItem> PageGroupItems;

    @OneToMany(mappedBy = "Page")
    private List<PageTag> PageTags;

    @OneToMany(mappedBy = "Page")
    private List<PageVersion> PageVersions;

    @OneToMany(mappedBy = "Page")
    private List<PagePublishStatusQuery> PagePublishStatusQueries;

    @OneToMany(mappedBy = "Page")
    private List<PageAccessRule> AccessRules;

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
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> v) { PageGroupItems = v; }
    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> v) { PageTags = v; }
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> v) { PageVersions = v; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> v) { PagePublishStatusQueries = v; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> v) { AccessRules = v; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

    @Column(length = 3, nullable = false)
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageBlockTypeId;

    @Column(length = 50, nullable = false)
    private String Name;

    private String Description;

    @Column(length = 50, nullable = false)
    private String FileName;

    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType")
    private List<PageBlockTypeTemplate> PageBlockTemplates;

    @OneToMany(mappedBy = "PageBlockType")
    private List<PageVersionBlock> PageVersionBlocks;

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
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> v) { PageVersionBlocks = v; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

    @Column(length = 50, nullable = false)
    private String Name;

    private String Description;

    @Column(length = 50, nullable = false)
    private String FileName;

    private LocalDateTime CreateDate;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int v) { PageBlockTypeTemplateId = v; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int v) { PageBlockTypeId = v; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType v) { PageBlockType = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public String getDescription() { return Description; }
    public void setDescription(String v) { Description = v; }
    public String getFileName() { return FileName; }
    public void setFileName(String v) { FileName = v; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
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

    @Column(length = 200)
    private String Name;

    @Column(length = 200, nullable = false)
    private String UrlPath;

    private int AccessRuleViolationActionId;

    @Column(length = 3)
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
    private List<Page> Pages;

    @OneToMany(mappedBy = "ParentPageDirectory")
    private List<PageDirectory> ChildPageDirectories;

    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryLocale> PageDirectoryLocales;

    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryAccessRule> AccessRules;

    @OneToMany(mappedBy = "DescendantPageDirectory")
    private List<PageDirectoryClosure> AncestorPageDirectories;

    @OneToMany(mappedBy = "AncestorPageDirectory")
    private List<PageDirectoryClosure> DescendantPageDirectories;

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
    public List<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(List<PageDirectory> v) { ChildPageDirectories = v; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> v) { PageDirectoryLocales = v; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> v) { AccessRules = v; }
    public List<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(List<PageDirectoryClosure> v) { AncestorPageDirectories = v; }
    public List<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(List<PageDirectoryClosure> v) { DescendantPageDirectories = v; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath v) { PageDirectoryPath = v; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

    @Column(length = 3, nullable = false)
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.Key.class)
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

    public static class Key implements Serializable {
        public int AncestorPageDirectoryId;
        public int DescendantPageDirectoryId;
        public Key() { }
        public Key(int AncestorPageDirectoryId, int DescendantPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
        @Override public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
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
package Cofoundry.Domain.Data;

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

    @Column(length = 64, nullable = false)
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
package Cofoundry.Domain.Data;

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

    @Column(nullable = false)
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageGroupId;

    @Column(length = 64, nullable = false)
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
    private List<PageGroupItem> PageGroupItems;

    @OneToMany(mappedBy = "ParentPageGroup")
    private List<PageGroup> ChildPageGroups;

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
    public List<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(List<PageGroup> v) { ChildPageGroups = v; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.Key.class)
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
    private LocalDateTime CreateDate;
    private int CreatorId;

    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public static class Key implements Serializable {
        public int PageId;
        public int PageGroupId;
        public Key() { }
        public Key(int PageId, int PageGroupId) { this.PageId = PageId; this.PageGroupId = PageGroupId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
        @Override public int hashCode() { return Objects.hash(PageId, PageGroupId); }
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
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime v) { CreateDate = v; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int v) { CreatorId = v; }
    public User getCreator() { return Creator; }
    public void setCreator(User v) { Creator = v; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.Key.class)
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

    public static class Key implements Serializable {
        public int PageId;
        public short PublishStatusQueryId;
        public Key() { }
        public Key(int PageId, short PublishStatusQueryId) { this.PageId = PageId; this.PublishStatusQueryId = PublishStatusQueryId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
        @Override public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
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

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.Key.class)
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

    public static class Key implements Serializable {
        public int PageId;
        public int TagId;
        public Key() { }
        public Key(int PageId, int TagId) { this.PageId = PageId; this.TagId = TagId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.PageId == PageId && k.TagId == TagId; }
        @Override public int hashCode() { return Objects.hash(PageId, TagId); }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateId;

    private int PageTypeId;

    @Column(length = 100, nullable = false)
    private String FileName;

    @Column(length = 400, nullable = false)
    private String FullPath;

    @Column(length = 100, nullable = false)
    private String Name;

    private String Description;

    @Column(length = 6)
    private String CustomEntityDefinitionCode;

    @Column(length = 400)
    private String CustomEntityModelType;

    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions;

    @OneToMany(mappedBy = "PageTemplate")
    private List<PageVersion> PageVersions;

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
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> v) { PageVersions = v; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;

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

    @Column(length = 50, nullable = false)
    private String Name;

    private boolean IsCustomEntityRegion;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplateRegion")
    private List<PageVersionBlock> PageVersionBlocks;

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
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> v) { PageVersionBlocks = v; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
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

    @Column(length = 300, nullable = false)
    private String Title;

    @Column(length = 300, nullable = false)
    private String MetaDescription;

    private int WorkFlowStatusId;
    private boolean ExcludeFromSitemap;

    @Column(length = 300)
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
    private List<PagePublishStatusQuery> PagePublishStatusQueries;

    @OneToMany(mappedBy = "PageVersion")
    private List<PageVersionBlock> PageVersionBlocks;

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
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> v) { PageVersionBlocks = v; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Cofoundry.Domain.Data;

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

    @Column(nullable = false)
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

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.List;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PermissionId;

    @Column(length = 6)
    private String EntityDefinitionCode;

    @Column(length = 6, nullable = false)
    private String PermissionCode;

    @OneToMany(mappedBy = "Permission")
    private List<RolePermission> RolePermissions;

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int v) { PermissionId = v; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String v) { EntityDefinitionCode = v; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String v) { PermissionCode = v; }
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> v) { RolePermissions = v; }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.List;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int RoleId;

    @Column(length = 50, nullable = false)
    private String Title;

    @Column(length = 3)
    private String RoleCode;

    @Column(length = 3, nullable = false)
    private String UserAreaCode;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role")
    private List<RolePermission> RolePermissions;

    @OneToMany(mappedBy = "Role")
    private List<PageAccessRule> PageAccessRules;

    @OneToMany(mappedBy = "Role")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules;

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
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> v) { RolePermissions = v; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> v) { PageAccessRules = v; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> v) { PageDirectoryAccessRules = v; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.Key.class)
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

    public static class Key implements Serializable {
        public int RoleId;
        public int PermissionId;
        public Key() { }
        public Key(int RoleId, int PermissionId) { this.RoleId = RoleId; this.PermissionId = PermissionId; }
        @Override public boolean equals(Object o) { return o instanceof Key k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
        @Override public int hashCode() { return Objects.hash(RoleId, PermissionId); }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int TagId;

    @Column(length = 32, nullable = false)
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int UserId;

    @Column(length = 32)
    private String FirstName;

    @Column(length = 32)
    private String LastName;

    @Column(length = 150)
    private String DisplayName;

    @Column(length = 150)
    private String Email;

    @Column(length = 150)
    private String UniqueEmail;

    @Column(length = 150, nullable = false)
    private String Username;

    @Column(length = 150, nullable = false)
    private String UniqueUsername;

    private Integer EmailDomainId;

    @ManyToOne
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    private String Password;
    private Integer PasswordHashVersion;

    @Column(nullable = false)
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

    @Column(length = 3, nullable = false)
    private String UserAreaCode;

    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    private boolean IsSystemAccount;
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
    public boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(boolean v) { IsSystemAccount = v; }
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
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.List;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    @Column(length = 3, nullable = false)
    private String UserAreaCode;

    @Column(length = 20, nullable = false)
    private String Name;

    @OneToMany(mappedBy = "UserArea")
    private List<User> Users;

    @OneToMany(mappedBy = "UserArea")
    private List<PageAccessRule> PageAccessRules;

    @OneToMany(mappedBy = "UserArea")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules;

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String v) { UserAreaCode = v; }
    public String getName() { return Name; }
    public void setName(String v) { Name = v; }
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> v) { Users = v; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> v) { PageAccessRules = v; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> v) { PageDirectoryAccessRules = v; }
}
```

FILE: GetUserForAuthentication.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserForAuthentication {
    static final String JPQL = """
            SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
            """;

    public static TypedQuery<User> getUserForAuthentication(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> q = em.createQuery(JPQL, User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("uniqueUsername", uniqueUsername);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUserForAuthentication.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    static final String JPQL = """
            SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName
            """;

    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery(JPQL, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {
    static final String JPQL = """
            SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = FALSE ORDER BY t.Name
            """;

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery(JPQL, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = FALSE ORDER BY t.Name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    static final String JPQL = """
            SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
            """;

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery(JPQL, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
    static final String JPQL = """
            SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
            """;

    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    static final String JPQL = """
            SELECT g, g.Creator, SIZE(g.PageGroupItems) FROM PageGroup g ORDER BY g.GroupName
            """;

    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```
SELECT g, g.Creator, SIZE(g.PageGroupItems) FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    static final String JPQL = """
            SELECT t FROM PageTemplate t WHERE t.IsArchived = FALSE ORDER BY t.FileName
            """;

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery(JPQL, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```
SELECT t FROM PageTemplate t WHERE t.IsArchived = FALSE ORDER BY t.FileName
```

FILE: GetPageAccessRuleSetByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetByPageId {
    static final String JPQL = """
            SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId
            """;

    public static TypedQuery<Page> getPageAccessRuleSetByPageId(EntityManager em, int pageId) {
        TypedQuery<Page> q = em.createQuery(JPQL, Page.class);
        q.setParameter("pageId", pageId);
        return q;
    }
}
```

FILE: GetPageAccessRuleSetByPageId.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId
```

FILE: GetPageInheritedAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageInheritedAccessRules {
    static final String JPQL = """
            SELECT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
            """;

    public static TypedQuery<PageDirectoryClosure> getPageInheritedAccessRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> q = em.createQuery(JPQL, PageDirectoryClosure.class);
        q.setParameter("pageDirectoryId", pageDirectoryId);
        return q;
    }
}
```

FILE: GetPageInheritedAccessRules.jpql | JpqlQuery
```
SELECT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {
    static final String JPQL = """
            SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId
            """;

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectory> q = em.createQuery(JPQL, PageDirectory.class);
        q.setParameter("pageDirectoryId", pageDirectoryId);
        return q;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryInheritedAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryInheritedAccessRules {
    static final String JPQL = """
            SELECT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
            """;

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryInheritedAccessRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> q = em.createQuery(JPQL, PageDirectoryClosure.class);
        q.setParameter("pageDirectoryId", pageDirectoryId);
        return q;
    }
}
```

FILE: GetPageDirectoryInheritedAccessRules.jpql | JpqlQuery
```
SELECT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :pageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageDirectoryEntityMicroSummariesByIdRange {
    static final String JPQL = """
            SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
            """;

    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageDirectoryIds) {
        Query q = em.createQuery(JPQL);
        q.setParameter("pageDirectoryIds", pageDirectoryIds);
        return q;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {
    static final String JPQL = """
            SELECT d, d.Creator, SIZE(d.Pages) FROM PageDirectory d
            """;

    public static Query getPageDirectoryTree(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```
SELECT d, d.Creator, SIZE(d.Pages) FROM PageDirectory d
```

FILE: GetPageDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsById {
    static final String JPQL = """
            SELECT v FROM PageVersion v
            JOIN FETCH v.Creator
            JOIN FETCH v.PageTemplate
            JOIN FETCH v.Page p
            JOIN FETCH p.Creator
            LEFT JOIN FETCH p.PageTags pt
            LEFT JOIN FETCH pt.Tag
            LEFT JOIN FETCH v.OpenGraphImageAsset oga
            LEFT JOIN FETCH oga.Creator
            WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id
            ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = :publishedWorkFlowStatusId THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            """;

    public static TypedQuery<PageVersion> getPageDetailsById(EntityManager em, int id, int draftWorkFlowStatusId, int publishedWorkFlowStatusId) {
        TypedQuery<PageVersion> q = em.createQuery(JPQL, PageVersion.class);
        q.setParameter("id", id);
        q.setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
        q.setParameter("publishedWorkFlowStatusId", publishedWorkFlowStatusId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageDetailsById.jpql | JpqlQuery
```
SELECT v FROM PageVersion v
JOIN FETCH v.Creator
JOIN FETCH v.PageTemplate
JOIN FETCH v.Page p
JOIN FETCH p.Creator
LEFT JOIN FETCH p.PageTags pt
LEFT JOIN FETCH pt.Tag
LEFT JOIN FETCH v.OpenGraphImageAsset oga
LEFT JOIN FETCH oga.Creator
WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id
ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC,
         CASE WHEN v.WorkFlowStatusId = :publishedWorkFlowStatusId THEN 1 ELSE 0 END DESC,
         v.CreateDate DESC
```

FILE: GetSpecificPageVersionForRender.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSpecificPageVersionForRender {
    static final String JPQL = """
            SELECT v FROM PageVersion v
            JOIN FETCH v.Page
            LEFT JOIN FETCH v.OpenGraphImageAsset
            JOIN FETCH v.PageTemplate t
            LEFT JOIN FETCH t.PageTemplateRegions
            WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
            """;

    public static TypedQuery<PageVersion> getSpecificPageVersionForRender(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> q = em.createQuery(JPQL, PageVersion.class);
        q.setParameter("pageId", pageId);
        q.setParameter("pageVersionId", pageVersionId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetSpecificPageVersionForRender.jpql | JpqlQuery
```
SELECT v FROM PageVersion v
JOIN FETCH v.Page
LEFT JOIN FETCH v.OpenGraphImageAsset
JOIN FETCH v.PageTemplate t
LEFT JOIN FETCH t.PageTemplateRegions
WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {
    static final String JPQL = """
            SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId
            """;

    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> q = em.createQuery(JPQL, PageVersionBlock.class);
        q.setParameter("pageVersionId", pageVersionId);
        return q;
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId
```

FILE: GetPageVersionBlocksByPageVersionIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageVersionBlocksByPageVersionIds {
    static final String JPQL = """
            SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId IN :pageVersionIds
            """;

    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionIds(EntityManager em, List<Integer> pageVersionIds) {
        TypedQuery<PageVersionBlock> q = em.createQuery(JPQL, PageVersionBlock.class);
        q.setParameter("pageVersionIds", pageVersionIds);
        return q;
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId IN :pageVersionIds
```

FILE: GetSpecificPageVersionForSummary.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetSpecificPageVersionForSummary {
    static final String JPQL = """
            SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset
            WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
            """;

    public static TypedQuery<PageVersion> getSpecificPageVersionForSummary(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> q = em.createQuery(JPQL, PageVersion.class);
        q.setParameter("pageId", pageId);
        q.setParameter("pageVersionId", pageVersionId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetSpecificPageVersionForSummary.jpql | JpqlQuery
```
SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset
WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPages {
    static final String JPQL = """
            SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
            """;

    public static TypedQuery<Page> getPageRouteLookupPages(EntityManager em) {
        return em.createQuery(JPQL, Page.class);
    }
}
```

FILE: GetPageRouteLookupPages.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
```

FILE: GetPageRouteLookupPageVersions.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupPageVersions {
    static final String JPQL = """
            SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
            FROM PageVersion v
            WHERE v.PageTemplate.IsArchived = FALSE
            ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC
            """;

    public static Query getPageRouteLookupPageVersions(EntityManager em, int draftWorkFlowStatusId) {
        Query q = em.createQuery(JPQL);
        q.setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
        return q;
    }
}
```

FILE: GetPageRouteLookupPageVersions.jpql | JpqlQuery
```
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
FROM PageVersion v
WHERE v.PageTemplate.IsArchived = FALSE
ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageRouteLookupTemplates.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupTemplates {
    static final String JPQL = """
            SELECT t.PageTemplateId, r.IsCustomEntityRegion FROM PageTemplate t LEFT JOIN t.PageTemplateRegions r WHERE t.IsArchived = FALSE
            """;

    public static Query getPageRouteLookupTemplates(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageRouteLookupTemplates.jpql | JpqlQuery
```
SELECT t.PageTemplateId, r.IsCustomEntityRegion FROM PageTemplate t LEFT JOIN t.PageTemplateRegions r WHERE t.IsArchived = FALSE
```

FILE: GetPageRouteLookupAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupAccessRules {
    static final String JPQL = """
            SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
            """;

    public static TypedQuery<PageAccessRule> getPageRouteLookupAccessRules(EntityManager em) {
        return em.createQuery(JPQL, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupAccessRules.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageSummariesByIdRange {
    static final String JPQL = """
            SELECT p FROM PagePublishStatusQuery q JOIN q.Page p JOIN FETCH p.Creator
            WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = FALSE AND q.PageId IN :pageIds
            """;

    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, short publishStatusQueryId, List<Integer> pageIds) {
        TypedQuery<Page> q = em.createQuery(JPQL, Page.class);
        q.setParameter("publishStatusQueryId", publishStatusQueryId);
        q.setParameter("pageIds", pageIds);
        return q;
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```
SELECT p FROM PagePublishStatusQuery q JOIN q.Page p JOIN FETCH p.Creator
WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = FALSE AND q.PageId IN :pageIds
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {
    static final String JPQL = """
            SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId
            """;

    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        TypedQuery<PageTemplate> q = em.createQuery(JPQL, PageTemplate.class);
        q.setParameter("pageTemplateId", pageTemplateId);
        return q;
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionBlockEntityMicroSummariesByIdRange {
    static final String JPQL = """
            SELECT b.PageVersionBlockId, b.PageVersion.PageId, b.PageVersion.Title, SIZE(b.PageVersion.PagePublishStatusQueries) FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId IN :pageVersionBlockIds
            """;

    public static Query getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageVersionBlockIds) {
        Query q = em.createQuery(JPQL);
        q.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return q;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId, b.PageVersion.PageId, b.PageVersion.Title, SIZE(b.PageVersion.PagePublishStatusQueries) FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsById {
    static final String JPQL = """
            SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId = :pageVersionBlockId
            """;

    public static Query getPageVersionBlockRenderDetailsById(EntityManager em, int pageVersionBlockId) {
        Query q = em.createQuery(JPQL);
        q.setParameter("pageVersionBlockId", pageVersionBlockId);
        return q;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetOrderedPageVersionBlockIds {
    static final String JPQL = """
            SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering
            """;

    public static TypedQuery<Integer> getOrderedPageVersionBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        TypedQuery<Integer> q = em.createQuery(JPQL, Integer.class);
        q.setParameter("pageVersionId", pageVersionId);
        q.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return q;
    }
}
```

FILE: GetOrderedPageVersionBlockIds.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionEntityMicroSummariesByIdRange {
    static final String JPQL = """
            SELECT v.PageVersionId, v.PageId, v.Title, SIZE(v.PagePublishStatusQueries) FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds
            """;

    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageVersionIds) {
        Query q = em.createQuery(JPQL);
        q.setParameter("pageVersionIds", pageVersionIds);
        return q;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT v.PageVersionId, v.PageId, v.Title, SIZE(v.PagePublishStatusQueries) FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {
    static final String JPQL = """
            SELECT v FROM PageVersion v
            JOIN FETCH v.Creator
            JOIN FETCH v.PageTemplate
            LEFT JOIN FETCH v.OpenGraphImageAsset
            WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id
            ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC
            """;

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int id, int draftWorkFlowStatusId) {
        TypedQuery<PageVersion> q = em.createQuery(JPQL, PageVersion.class);
        q.setParameter("id", id);
        q.setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
        return q;
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```
SELECT v FROM PageVersion v
JOIN FETCH v.Creator
JOIN FETCH v.PageTemplate
LEFT JOIN FETCH v.OpenGraphImageAsset
WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id
ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleCodes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodes {
    static final String JPQL = """
            SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
            """;

    public static Query getRoleCodes(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetRoleCodes.jpql | JpqlQuery
```
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandById {
    static final String JPQL = """
            SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
            """;

    public static Query getUpdateCurrentUserCommandById(EntityManager em, int userId) {
        Query q = em.createQuery(JPQL);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetPatchablePage.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPatchablePage {
    static final String JPQL = """
            SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :id
            """;

    public static TypedQuery<Page> getPatchablePage(EntityManager em, int id) {
        TypedQuery<Page> q = em.createQuery(JPQL, Page.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetPatchablePage.jpql | JpqlQuery
```
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :id
```

FILE: GetPatchablePageDraftVersion.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPatchablePageDraftVersion {
    static final String JPQL = """
            SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id AND v.WorkFlowStatusId = :draftWorkFlowStatusId
            """;

    public static Query getPatchablePageDraftVersion(EntityManager em, int id, int draftWorkFlowStatusId) {
        Query q = em.createQuery(JPQL);
        q.setParameter("id", id);
        q.setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
        return q;
    }
}
```

FILE: GetPatchablePageDraftVersion.jpql | JpqlQuery
```
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id AND v.WorkFlowStatusId = :draftWorkFlowStatusId
```

FILE: GetPatchablePageDirectory.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPatchablePageDirectory {
    static final String JPQL = """
            SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id
            """;

    public static TypedQuery<PageDirectory> getPatchablePageDirectory(EntityManager em, int id) {
        TypedQuery<PageDirectory> q = em.createQuery(JPQL, PageDirectory.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetPatchablePageDirectory.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id
```

FILE: GetPatchablePageVersionBlock.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPatchablePageVersionBlock {
    static final String JPQL = """
            SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :id
            """;

    public static Query getPatchablePageVersionBlock(EntityManager em, int id) {
        Query q = em.createQuery(JPQL);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetPatchablePageVersionBlock.jpql | JpqlQuery
```
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :id
```

FILE: GetPatchableUser.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPatchableUser {
    static final String JPQL = """
            SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = FALSE AND u.UserId = :id
            """;

    public static TypedQuery<User> getPatchableUser(EntityManager em, int id) {
        TypedQuery<User> q = em.createQuery(JPQL, User.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetPatchableUser.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = FALSE AND u.UserId = :id
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsById {
    static final String JPQL = """
            SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role WHERE u.UserId = :userId
            """;

    public static TypedQuery<User> getUserDetailsById(EntityManager em, int userId) {
        TypedQuery<User> q = em.createQuery(JPQL, User.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```
SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {
    static final String JPQL = """
            SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
            """;

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        TypedQuery<User> q = em.createQuery(JPQL, User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("email", email);
        return q;
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
```

FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById {
    static final String JPQL = """
            SELECT u FROM User u WHERE u.UserId = :userId
            """;

    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int userId) {
        TypedQuery<User> q = em.createQuery(JPQL, User.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {
    static final String JPQL = """
            SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername
            """;

    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> q = em.createQuery(JPQL, User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("uniqueUsername", uniqueUsername);
        return q;
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryById {
    static final String JPQL = """
            SELECT u FROM User u JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId
            """;

    public static TypedQuery<User> getUserSummaryById(EntityManager em, int userId) {
        TypedQuery<User> q = em.createQuery(JPQL, User.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId
```

FILE: GetUserEmailById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUserEmailById {
    static final String JPQL = """
            SELECT u.Email FROM User u WHERE u.UserId = :userId
            """;

    public static Query getUserEmailById(EntityManager em, int userId) {
        Query q = em.createQuery(JPQL);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: GetUserEmailById.jpql | JpqlQuery
```
SELECT u.Email FROM User u WHERE u.UserId = :userId
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model (exact version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: every file uses package Cofoundry.Domain.Data, the namespace of the input's entity classes; query classes from handlers in Cofoundry.Domain.Internal and Cofoundry.Domain are placed in the same package, as one package was required.",
    "Schema: every @Table carries schema = \"{{schema}}\". The translation contains no SQL text and no native query, so no SqlQuery file was needed.",
    "The table User is a T-SQL reserved word; its name is written as the delimited identifier \"\\\"User\\\"\" in @Table. This relies on EclipseLink quoting delimited identifiers for SQL Server; not verified.",
    "Entity classes are mapped with field access (annotations on fields). Column names default to the field names, as in the EF conventions of the input. Exceptions taken from the input: DefaultAnchorLocation -> ImageCropAnchorLocationId; ParentGroupId -> ParentPageGroupId (the corrected column of PageGroupMap).",
    "Primary keys named ...Id of type int use IDENTITY generation where the input configures a generated key (no ValueGeneratedNever); junction keys and the PageDirectoryPath key are not generated. The database's actual identity settings were not in the input.",
    "Composite keys are mapped with @IdClass to a public static nested class named Key in each entity; the relationships that share a key column are read-only (insertable and updatable false), and the scalar key fields carry the writes.",
    "DateTime is mapped as java.time.LocalDateTime. The EF IsUtc value conversion is not reproduced; values are read as stored.",
    "Excerpt enum types are mapped as their column types: ImageAsset.DefaultAnchorLocation as Integer (per the excerpt note). WorkFlowStatus values and the PublishStatusQuery.Latest value are not in the excerpt, so they are passed as parameters (draftWorkFlowStatusId, publishedWorkFlowStatusId, publishStatusQueryId) instead of being hard-coded. These parameters go beyond the source query parameters.",
    "Navigations to entities outside the excerpt (Page.CustomEntityDefinition, PageTemplate.CustomEntityDefinition, Permission.EntityDefinition, PageBlockType.CustomEntityVersionPageBlocks) are left out; their columns stay as scalar fields.",
    "Behaviour methods of the entity classes (GetId, GetVersionBlockId, GetUniqueCode, GetRequiredUniqueCode, IsEnabled, CanSignIn, IsCustomEntityTemplate, IsAnonymousRole, IsSuperAdminRole) are not translated; they are not mapped members.",
    "Triggers declared with HasTrigger are not reproduced; the translation creates, alters and drops nothing.",
    "CofoundryDbContext is not translated to a file: the list of entity classes belongs to the persistence unit, which the task excludes. Its HasDefaultSchema is expressed through {{schema}}. Its DbSet properties for entities outside the excerpt are absent in the input and are not invented.",
    "The Map classes (EmailDomainMap through UserMap) are folded into the annotations of the entity classes. CreateAuditableMappingHelper and UpdateAuditableMappingHelper are not in the input; the CreatorId/Creator and UpdaterId/Updater columns are assumed to follow the names used in the handlers.",
    "Query methods take EntityManager em first, then the parameters of the source query under the names the source uses for the value passed (for example userAreaCode, uniqueUsername, pageId, pageVersionId, userId, email). Names are camelCase where the handler's local or parameter name is camelCase, and PascalCase where the source only has a property name.",
    "FirstOrDefaultAsync is mirrored with setMaxResults(1) where the source takes the first row of a non-unique result. SingleOrDefaultAsync is not capped; the key predicate makes it unique.",
    "Projections (anonymous or summary shapes) are returned as raw jakarta.persistence.Query with Object[] rows; mapping to the summary types, ToDictionary, grouping, the Has* flags, and in-memory ordering (OrderByLatest assumed to be draft first, then CreateDate descending) are left to the caller.",
    "SIZE(...) inside a SELECT clause (used for NumPages, the previous-version flag and the page version count) and COALESCE are assumed to be supported by EclipseLink's JPQL; this was not verified.",
    "GetPageRouteLookupTemplates returns the template joined to its regions; the caller folds the rows into HasPageRegions and HasCustomEntityRegions, since a correlated subquery in SELECT was not used.",
    "GetPageSummariesByIdRange: the FilterByStatus(Latest) branch is assumed to be a filter on PublishStatusQueryId equal to the Latest value; the FilterActive is assumed to exclude archived templates through PageVersion.PageTemplate.IsArchived.",
    "Filters assumed from the names of the extension methods: FilterActive on PageBlockType and PageTemplate is IsArchived = false; FilterActive on Page returns all pages (as the excerpt states); FilterActive on PageVersion excludes archived templates.",
    "ToPagedResultAsync in GetPageVersionSummariesByPageId: paging parameters are absent from the excerpt, so the query returns all matching versions; the paged wrapper is left to the caller.",
    "GetPageSummariesByIdRange orders nothing; the C# query has no ordering either.",
    "Left out, because the excerpt does not show the EF query or it depends on the status branch chosen at run time: the status branches of GetPageRenderDetailsByIdQueryHandler.QueryPageAsync and GetPageRenderSummaryByIdQueryHandler.QueryPageAsync (FilterByStatus), GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync, the region query GetRegionsAsync of GetPageRegionDetailsByPageVersionIdQueryHandler (a join across two associations), the count in GetPageTemplateDetailsByIdQueryHandler (CountAsync), the custom template lookup in GetPageVersionBlockRenderDetailsByIdQueryHandler, and the authentication attempt query HasExceededMaxAuthenticationAttemptsQuery (not in the excerpt).",
    "Left out, because they are writes or non-query behaviour: RehashPasswordIfNeededAsync and the logging commands in AuthenticateUserCredentialsQueryHandler, the mapping and permission logic in the handlers, and the caches (IPageCache, IRoleCache, ILocaleCache, IPageBlockTypeCache).",
    "Queries shared between handlers are written once: GetPageAccessRuleSetByPageId serves GetPageAccessRuleSetDetailsByPageIdQueryHandler and GetUpdatePageAccessRuleSetCommandByIdQueryHandler (both pages with AccessRules); GetPageDirectoryAccessDetailsByPageDirectoryId serves its handler and GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler; GetPageVersionBlocksByPageVersionId serves GetPageRegionDetailsByPageVersionIdQueryHandler and GetPageRenderDetailsByIdQueryHandler.",
    "The PageDirectory inherited rules are split into two queries: GetPageInheritedAccessRules (the page variant, no self filter) and GetPageDirectoryInheritedAccessRules (the directory variant, excludes the self-referencing node), and the Any(...) predicate is an EXISTS subquery.",
    "The GetUserMicroSummary* and GetUserSummaryById queries have identical filters where the source uses them; the Include calls are kept as JOIN FETCH or LEFT JOIN FETCH according to whether the navigation is required.",
    "Java 25 text blocks are used for the JPQL constant. The .jpql file and the constant hold identical text.",
    "Not compiled, not run, and not checked against a database; the translation has not been verified against EclipseLink 5.0.0 or the SQL Server schema."
  ]
}
```