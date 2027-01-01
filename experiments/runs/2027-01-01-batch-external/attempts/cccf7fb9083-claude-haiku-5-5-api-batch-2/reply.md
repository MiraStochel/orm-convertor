FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int EmailDomainId;
    private String Name = "";
    private byte[] NameHash = new byte[0];
    private LocalDateTime CreateDate;
    @OneToMany(mappedBy = "EmailDomain")
    private List<User> Users = new ArrayList<>();

    public int getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(int EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public String getName() { return Name; } public void setName(String Name) { this.Name = Name; }
    public byte[] getNameHash() { return NameHash; } public void setNameHash(byte[] NameHash) { this.NameHash = NameHash; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public List<User> getUsers() { return Users; } public void setUsers(List<User> Users) { this.Users = Users; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetId;
    private String FileName = "";
    private String FileNameOnDisk = "";
    private String FileExtension = "";
    private String VerificationToken = "";
    private int WidthInPixels;
    private int HeightInPixels;
    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;
    private String Title = "";
    private long FileSizeInBytes;
    private LocalDateTime FileUpdateDate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime UpdateDate;
    private int UpdaterId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;
    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();
    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetTag> ImageAssetTags = new ArrayList<>();

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public String getFileName() { return FileName; } public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFileNameOnDisk() { return FileNameOnDisk; } public void setFileNameOnDisk(String FileNameOnDisk) { this.FileNameOnDisk = FileNameOnDisk; }
    public String getFileExtension() { return FileExtension; } public void setFileExtension(String FileExtension) { this.FileExtension = FileExtension; }
    public String getVerificationToken() { return VerificationToken; } public void setVerificationToken(String VerificationToken) { this.VerificationToken = VerificationToken; }
    public int getWidthInPixels() { return WidthInPixels; } public void setWidthInPixels(int WidthInPixels) { this.WidthInPixels = WidthInPixels; }
    public int getHeightInPixels() { return HeightInPixels; } public void setHeightInPixels(int HeightInPixels) { this.HeightInPixels = HeightInPixels; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; } public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) { this.DefaultAnchorLocation = DefaultAnchorLocation; }
    public String getTitle() { return Title; } public void setTitle(String Title) { this.Title = Title; }
    public long getFileSizeInBytes() { return FileSizeInBytes; } public void setFileSizeInBytes(long FileSizeInBytes) { this.FileSizeInBytes = FileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; } public void setFileUpdateDate(LocalDateTime FileUpdateDate) { this.FileUpdateDate = FileUpdateDate; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public int getUpdaterId() { return UpdaterId; } public void setUpdaterId(int UpdaterId) { this.UpdaterId = UpdaterId; }
    public User getUpdater() { return Updater; } public void setUpdater(User Updater) { this.Updater = Updater; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; } public void setImageAssetGroupItems(List<ImageAssetGroupItem> ImageAssetGroupItems) { this.ImageAssetGroupItems = ImageAssetGroupItems; }
    public List<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; } public void setImageAssetTags(List<ImageAssetTag> ImageAssetTags) { this.ImageAssetTags = ImageAssetTags; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int ImageAssetGroupId;
    private String GroupName = "";
    private Integer ParentImageAssetGroupId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "ImageAssetGroup")
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();
    @OneToMany(mappedBy = "ParentImageAssetGroup")
    private List<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public String getGroupName() { return GroupName; } public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; } public void setParentImageAssetGroupId(Integer ParentImageAssetGroupId) { this.ParentImageAssetGroupId = ParentImageAssetGroupId; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; } public void setParentImageAssetGroup(ImageAssetGroup ParentImageAssetGroup) { this.ParentImageAssetGroup = ParentImageAssetGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; } public void setImageAssetGroupItems(List<ImageAssetGroupItem> ImageAssetGroupItems) { this.ImageAssetGroupItems = ImageAssetGroupItems; }
    public List<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; } public void setChildImageAssetGroups(List<ImageAssetGroup> ChildImageAssetGroups) { this.ChildImageAssetGroups = ChildImageAssetGroups; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetGroupItemKey.class)
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
public class ImageAssetGroupItem {
    @Id
    private int ImageAssetId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;
    @Id
    private int ImageAssetGroupId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public ImageAsset getImageAsset() { return ImageAsset; } public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; } public void setImageAssetGroup(ImageAssetGroup ImageAssetGroup) { this.ImageAssetGroup = ImageAssetGroup; }
    public int getOrdering() { return Ordering; } public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetGroupItemKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemKey implements Serializable {
    private int ImageAssetId;
    private int ImageAssetGroupId;

    public ImageAssetGroupItemKey() { }
    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; } public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }

    @Override public boolean equals(Object o) { return o instanceof ImageAssetGroupItemKey k && k.ImageAssetId == ImageAssetId && k.ImageAssetGroupId == ImageAssetGroupId; }
    @Override public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetTagKey.class)
@Table(name = "ImageAssetTag", schema = "{{schema}}")
public class ImageAssetTag {
    @Id
    private int ImageAssetId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;
    @Id
    private int TagId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public ImageAsset getImageAsset() { return ImageAsset; } public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public int getTagId() { return TagId; } public void setTagId(int TagId) { this.TagId = TagId; }
    public Tag getTag() { return Tag; } public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetTagKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagKey implements Serializable {
    private int ImageAssetId;
    private int TagId;

    public ImageAssetTagKey() { }
    public int getImageAssetId() { return ImageAssetId; } public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getTagId() { return TagId; } public void setTagId(int TagId) { this.TagId = TagId; }

    @Override public boolean equals(Object o) { return o instanceof ImageAssetTagKey k && k.ImageAssetId == ImageAssetId && k.TagId == TagId; }
    @Override public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int LocaleId;
    private Integer ParentLocaleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;
    private String IETFLanguageTag = "";
    private String LocaleName = "";
    private boolean IsActive;
    @OneToMany(mappedBy = "ParentLocale")
    private List<Locale> ChildLocales = new ArrayList<>();

    public int getLocaleId() { return LocaleId; } public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Integer getParentLocaleId() { return ParentLocaleId; } public void setParentLocaleId(Integer ParentLocaleId) { this.ParentLocaleId = ParentLocaleId; }
    public Locale getParentLocale() { return ParentLocale; } public void setParentLocale(Locale ParentLocale) { this.ParentLocale = ParentLocale; }
    public String getIETFLanguageTag() { return IETFLanguageTag; } public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }
    public String getLocaleName() { return LocaleName; } public void setLocaleName(String LocaleName) { this.LocaleName = LocaleName; }
    public boolean getIsActive() { return IsActive; } public void setIsActive(boolean IsActive) { this.IsActive = IsActive; }
    public List<Locale> getChildLocales() { return ChildLocales; } public void setChildLocales(List<Locale> ChildLocales) { this.ChildLocales = ChildLocales; }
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
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private Integer LocaleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;
    private String UrlPath = "";
    private int PageTypeId;
    private String CustomEntityDefinitionCode;
    private String PublishStatusCode = "";
    private LocalDateTime PublishDate;
    private LocalDateTime LastPublishDate;
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "Page")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();
    @OneToMany(mappedBy = "Page")
    private List<PageTag> PageTags = new ArrayList<>();
    @OneToMany(mappedBy = "Page")
    private List<PageVersion> PageVersions = new ArrayList<>();
    @OneToMany(mappedBy = "Page")
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();
    @OneToMany(mappedBy = "Page")
    private List<PageAccessRule> AccessRules = new ArrayList<>();

    public int getId() { return PageId; }

    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public Integer getLocaleId() { return LocaleId; } public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; } public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getPublishStatusCode() { return PublishStatusCode; } public void setPublishStatusCode(String PublishStatusCode) { this.PublishStatusCode = PublishStatusCode; }
    public LocalDateTime getPublishDate() { return PublishDate; } public void setPublishDate(LocalDateTime PublishDate) { this.PublishDate = PublishDate; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; } public void setLastPublishDate(LocalDateTime LastPublishDate) { this.LastPublishDate = LastPublishDate; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; } public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; } public void setPageGroupItems(List<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
    public List<PageTag> getPageTags() { return PageTags; } public void setPageTags(List<PageTag> PageTags) { this.PageTags = PageTags; }
    public List<PageVersion> getPageVersions() { return PageVersions; } public void setPageVersions(List<PageVersion> PageVersions) { this.PageVersions = PageVersions; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; } public void setPagePublishStatusQueries(List<PagePublishStatusQuery> PagePublishStatusQueries) { this.PagePublishStatusQueries = PagePublishStatusQueries; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; } public void setAccessRules(List<PageAccessRule> AccessRules) { this.AccessRules = AccessRules; }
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
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    private String UserAreaCode = "";
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private Integer RoleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getId() { return PageAccessRuleId; }

    public int getPageAccessRuleId() { return PageAccessRuleId; } public void setPageAccessRuleId(int PageAccessRuleId) { this.PageAccessRuleId = PageAccessRuleId; }
    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; } public void setPage(Page Page) { this.Page = Page; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; } public void setRole(Role Role) { this.Role = Role; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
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
    private String Name = "";
    private String Description;
    private String FileName = "";
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageBlockType")
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();
    @OneToMany(mappedBy = "PageBlockType")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; } public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; } public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; } public void setFileName(String FileName) { this.FileName = FileName; }
    public boolean getIsArchived() { return IsArchived; } public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; } public void setPageBlockTemplates(List<PageBlockTypeTemplate> PageBlockTemplates) { this.PageBlockTemplates = PageBlockTemplates; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; } public void setPageVersionBlocks(List<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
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
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    private String Name = "";
    private String Description;
    private String FileName = "";
    private LocalDateTime CreateDate;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(int PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; } public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getName() { return Name; } public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; } public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; } public void setFileName(String FileName) { this.FileName = FileName; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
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
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;
    private String Name;
    private String UrlPath = "";
    private int AccessRuleViolationActionId;
    private String UserAreaCodeForSignInRedirect;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageDirectory")
    private List<Page> Pages = new ArrayList<>();
    @OneToMany(mappedBy = "ParentPageDirectory")
    private List<PageDirectory> ChildPageDirectories = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();
    @OneToMany(mappedBy = "PageDirectory")
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "DescendantPageDirectory")
    private List<PageDirectoryClosure> AncestorPageDirectories = new ArrayList<>();
    @OneToMany(mappedBy = "AncestorPageDirectory")
    private List<PageDirectoryClosure> DescendantPageDirectories = new ArrayList<>();
    @OneToOne(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath PageDirectoryPath;

    public int getId() { return PageDirectoryId; }

    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; } public void setParentPageDirectoryId(Integer ParentPageDirectoryId) { this.ParentPageDirectoryId = ParentPageDirectoryId; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; } public void setParentPageDirectory(PageDirectory ParentPageDirectory) { this.ParentPageDirectory = ParentPageDirectory; }
    public String getName() { return Name; } public void setName(String Name) { this.Name = Name; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; } public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; } public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; } public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public List<Page> getPages() { return Pages; } public void setPages(List<Page> Pages) { this.Pages = Pages; }
    public List<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; } public void setChildPageDirectories(List<PageDirectory> ChildPageDirectories) { this.ChildPageDirectories = ChildPageDirectories; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; } public void setPageDirectoryLocales(List<PageDirectoryLocale> PageDirectoryLocales) { this.PageDirectoryLocales = PageDirectoryLocales; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; } public void setAccessRules(List<PageDirectoryAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public List<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; } public void setAncestorPageDirectories(List<PageDirectoryClosure> AncestorPageDirectories) { this.AncestorPageDirectories = AncestorPageDirectories; }
    public List<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; } public void setDescendantPageDirectories(List<PageDirectoryClosure> DescendantPageDirectories) { this.DescendantPageDirectories = DescendantPageDirectories; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; } public void setPageDirectoryPath(PageDirectoryPath PageDirectoryPath) { this.PageDirectoryPath = PageDirectoryPath; }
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
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private String UserAreaCode = "";
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private Integer RoleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getId() { return PageDirectoryAccessRuleId; }

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; } public void setPageDirectoryAccessRuleId(int PageDirectoryAccessRuleId) { this.PageDirectoryAccessRuleId = PageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Integer getRoleId() { return RoleId; } public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; } public void setRole(Role Role) { this.Role = Role; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@IdClass(PageDirectoryClosureKey.class)
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
public class PageDirectoryClosure {
    @Id
    private int AncestorPageDirectoryId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;
    @Id
    private int DescendantPageDirectoryId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; } public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; } public void setAncestorPageDirectory(PageDirectory AncestorPageDirectory) { this.AncestorPageDirectory = AncestorPageDirectory; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; } public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; } public void setDescendantPageDirectory(PageDirectory DescendantPageDirectory) { this.DescendantPageDirectory = DescendantPageDirectory; }
    public int getDistance() { return Distance; } public void setDistance(int Distance) { this.Distance = Distance; }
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
    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; } public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; } public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }

    @Override public boolean equals(Object o) { return o instanceof PageDirectoryClosureKey k && k.AncestorPageDirectoryId == AncestorPageDirectoryId && k.DescendantPageDirectoryId == DescendantPageDirectoryId; }
    @Override public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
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
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private int LocaleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;
    private String UrlPath = "";
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; } public void setPageDirectoryLocaleId(int PageDirectoryLocaleId) { this.PageDirectoryLocaleId = PageDirectoryLocaleId; }
    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public int getLocaleId() { return LocaleId; } public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; } public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; } public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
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
    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    private int Depth;
    private String FullUrlPath = "";

    public int getPageDirectoryId() { return PageDirectoryId; } public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; } public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public int getDepth() { return Depth; } public void setDepth(int Depth) { this.Depth = Depth; }
    public String getFullUrlPath() { return FullUrlPath; } public void setFullUrlPath(String FullUrlPath) { this.FullUrlPath = FullUrlPath; }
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
    private String GroupName = "";
    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageGroup")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();
    @OneToMany(mappedBy = "ParentPageGroup")
    private List<PageGroup> ChildPageGroups = new ArrayList<>();

    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public String getGroupName() { return GroupName; } public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentGroupId() { return ParentGroupId; } public void setParentGroupId(Integer ParentGroupId) { this.ParentGroupId = ParentGroupId; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; } public void setParentPageGroup(PageGroup ParentPageGroup) { this.ParentPageGroup = ParentPageGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; } public void setPageGroupItems(List<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
    public List<PageGroup> getChildPageGroups() { return ChildPageGroups; } public void setChildPageGroups(List<PageGroup> ChildPageGroups) { this.ChildPageGroups = ChildPageGroups; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(PageGroupItemKey.class)
@Table(name = "PageGroupItem", schema = "{{schema}}")
public class PageGroupItem {
    @Id
    private int PageId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private int PageGroupId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;
    private int Ordering;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; } public void setPage(Page Page) { this.Page = Page; }
    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public PageGroup getPageGroup() { return PageGroup; } public void setPageGroup(PageGroup PageGroup) { this.PageGroup = PageGroup; }
    public int getOrdering() { return Ordering; } public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageGroupItemKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemKey implements Serializable {
    private int PageId;
    private int PageGroupId;

    public PageGroupItemKey() { }
    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageGroupId() { return PageGroupId; } public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }

    @Override public boolean equals(Object o) { return o instanceof PageGroupItemKey k && k.PageId == PageId && k.PageGroupId == PageGroupId; }
    @Override public int hashCode() { return Objects.hash(PageId, PageGroupId); }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(PageTagKey.class)
@Table(name = "PageTag", schema = "{{schema}}")
public class PageTag {
    @Id
    private int PageId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private int TagId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; } public void setPage(Page Page) { this.Page = Page; }
    public int getTagId() { return TagId; } public void setTagId(int TagId) { this.TagId = TagId; }
    public Tag getTag() { return Tag; } public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageTagKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PageTagKey implements Serializable {
    private int PageId;
    private int TagId;

    public PageTagKey() { }
    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public int getTagId() { return TagId; } public void setTagId(int TagId) { this.TagId = TagId; }

    @Override public boolean equals(Object o) { return o instanceof PageTagKey k && k.PageId == PageId && k.TagId == TagId; }
    @Override public int hashCode() { return Objects.hash(PageId, TagId); }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@IdClass(PagePublishStatusQueryKey.class)
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
public class PagePublishStatusQuery {
    @Id
    private int PageId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Id
    private short PublishStatusQueryId;
    private int PageVersionId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; } public void setPage(Page Page) { this.Page = Page; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; } public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; } public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
}
```

FILE: PagePublishStatusQueryKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class PagePublishStatusQueryKey implements Serializable {
    private int PageId;
    private short PublishStatusQueryId;

    public PagePublishStatusQueryKey() { }
    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; } public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }

    @Override public boolean equals(Object o) { return o instanceof PagePublishStatusQueryKey k && k.PageId == PageId && k.PublishStatusQueryId == PublishStatusQueryId; }
    @Override public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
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
    private String FileName = "";
    private String FullPath = "";
    private String Name = "";
    private String Description;
    private String CustomEntityDefinitionCode;
    private String CustomEntityModelType;
    private boolean IsArchived;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();
    @OneToMany(mappedBy = "PageTemplate")
    private List<PageVersion> PageVersions = new ArrayList<>();

    public boolean isCustomEntityTemplate() { return CustomEntityDefinitionCode != null && !CustomEntityDefinitionCode.isBlank(); }

    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public int getPageTypeId() { return PageTypeId; } public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getFileName() { return FileName; } public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFullPath() { return FullPath; } public void setFullPath(String FullPath) { this.FullPath = FullPath; }
    public String getName() { return Name; } public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; } public void setDescription(String Description) { this.Description = Description; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; } public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getCustomEntityModelType() { return CustomEntityModelType; } public void setCustomEntityModelType(String CustomEntityModelType) { this.CustomEntityModelType = CustomEntityModelType; }
    public boolean getIsArchived() { return IsArchived; } public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; } public void setPageTemplateRegions(List<PageTemplateRegion> PageTemplateRegions) { this.PageTemplateRegions = PageTemplateRegions; }
    public List<PageVersion> getPageVersions() { return PageVersions; } public void setPageVersions(List<PageVersion> PageVersions) { this.PageVersions = PageVersions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PageTemplateRegionId;
    private int PageTemplateId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    private String Name = "";
    private boolean IsCustomEntityRegion;
    private LocalDateTime CreateDate;
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplateRegion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; } public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public String getName() { return Name; } public void setName(String Name) { this.Name = Name; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; } public void setIsCustomEntityRegion(boolean IsCustomEntityRegion) { this.IsCustomEntityRegion = IsCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; } public void setPageVersionBlocks(List<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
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
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    private int PageTemplateId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    private int DisplayVersion;
    private String Title = "";
    private String MetaDescription;
    private int WorkFlowStatusId;
    private boolean ExcludeFromSitemap;
    private String OpenGraphTitle;
    private String OpenGraphDescription;
    private Integer OpenGraphImageId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageVersion")
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();
    @OneToMany(mappedBy = "PageVersion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageId() { return PageId; } public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; } public void setPage(Page Page) { this.Page = Page; }
    public int getPageTemplateId() { return PageTemplateId; } public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; } public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public int getDisplayVersion() { return DisplayVersion; } public void setDisplayVersion(int DisplayVersion) { this.DisplayVersion = DisplayVersion; }
    public String getTitle() { return Title; } public void setTitle(String Title) { this.Title = Title; }
    public String getMetaDescription() { return MetaDescription; } public void setMetaDescription(String MetaDescription) { this.MetaDescription = MetaDescription; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; } public void setWorkFlowStatusId(int WorkFlowStatusId) { this.WorkFlowStatusId = WorkFlowStatusId; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; } public void setExcludeFromSitemap(boolean ExcludeFromSitemap) { this.ExcludeFromSitemap = ExcludeFromSitemap; }
    public String getOpenGraphTitle() { return OpenGraphTitle; } public void setOpenGraphTitle(String OpenGraphTitle) { this.OpenGraphTitle = OpenGraphTitle; }
    public String getOpenGraphDescription() { return OpenGraphDescription; } public void setOpenGraphDescription(String OpenGraphDescription) { this.OpenGraphDescription = OpenGraphDescription; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; } public void setOpenGraphImageId(Integer OpenGraphImageId) { this.OpenGraphImageId = OpenGraphImageId; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; } public void setOpenGraphImageAsset(ImageAsset OpenGraphImageAsset) { this.OpenGraphImageAsset = OpenGraphImageAsset; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; } public void setPagePublishStatusQueries(List<PagePublishStatusQuery> PagePublishStatusQueries) { this.PagePublishStatusQueries = PagePublishStatusQueries; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; } public void setPageVersionBlocks(List<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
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
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;
    private int PageTemplateRegionId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;
    private int PageBlockTypeId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    private String SerializedData = "";
    private int Ordering;
    private Integer PageBlockTypeTemplateId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;
    private LocalDateTime CreateDate;
    private int CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    private LocalDateTime UpdateDate;

    public int getVersionBlockId() { return PageVersionBlockId; }

    public int getPageVersionBlockId() { return PageVersionBlockId; } public void setPageVersionBlockId(int PageVersionBlockId) { this.PageVersionBlockId = PageVersionBlockId; }
    public int getPageVersionId() { return PageVersionId; } public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; } public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; } public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; } public void setPageTemplateRegion(PageTemplateRegion PageTemplateRegion) { this.PageTemplateRegion = PageTemplateRegion; }
    public int getPageBlockTypeId() { return PageBlockTypeId; } public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; } public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getSerializedData() { return SerializedData; } public void setSerializedData(String SerializedData) { this.SerializedData = SerializedData; }
    public int getOrdering() { return Ordering; } public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; } public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; } public void setPageBlockTypeTemplate(PageBlockTypeTemplate PageBlockTypeTemplate) { this.PageBlockTypeTemplate = PageBlockTypeTemplate; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; } public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; } public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int PermissionId;
    private String EntityDefinitionCode;
    private String PermissionCode = "";
    @OneToMany(mappedBy = "Permission")
    private List<RolePermission> RolePermissions = new ArrayList<>();

    public String getUniqueCode() {
        String code = (EntityDefinitionCode == null ? "" : EntityDefinitionCode) + PermissionCode;
        return code.toUpperCase(java.util.Locale.ROOT);
    }

    public String getRequiredUniqueCode() {
        String code = getUniqueCode();
        if (code.isEmpty()) {
            throw new IllegalStateException("Unique code for permission with id " + PermissionId + " is expected to have a value");
        }
        return code;
    }

    public int getPermissionId() { return PermissionId; } public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; } public void setEntityDefinitionCode(String EntityDefinitionCode) { this.EntityDefinitionCode = EntityDefinitionCode; }
    public String getPermissionCode() { return PermissionCode; } public void setPermissionCode(String PermissionCode) { this.PermissionCode = PermissionCode; }
    public List<RolePermission> getRolePermissions() { return RolePermissions; } public void setRolePermissions(List<RolePermission> RolePermissions) { this.RolePermissions = RolePermissions; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int RoleId;
    private String Title = "";
    private String RoleCode;
    private String UserAreaCode = "";
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    @OneToMany(mappedBy = "Role")
    private List<RolePermission> RolePermissions = new ArrayList<>();
    @OneToMany(mappedBy = "Role")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "Role")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public int getRoleId() { return RoleId; } public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public String getTitle() { return Title; } public void setTitle(String Title) { this.Title = Title; }
    public String getRoleCode() { return RoleCode; } public void setRoleCode(String RoleCode) { this.RoleCode = RoleCode; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public List<RolePermission> getRolePermissions() { return RolePermissions; } public void setRolePermissions(List<RolePermission> RolePermissions) { this.RolePermissions = RolePermissions; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; } public void setPageAccessRules(List<PageAccessRule> PageAccessRules) { this.PageAccessRules = PageAccessRules; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; } public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> PageDirectoryAccessRules) { this.PageDirectoryAccessRules = PageDirectoryAccessRules; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@IdClass(RolePermissionKey.class)
@Table(name = "RolePermission", schema = "{{schema}}")
public class RolePermission {
    @Id
    private int RoleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    @Id
    private int PermissionId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public int getRoleId() { return RoleId; } public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; } public void setRole(Role Role) { this.Role = Role; }
    public int getPermissionId() { return PermissionId; } public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public Permission getPermission() { return Permission; } public void setPermission(Permission Permission) { this.Permission = Permission; }
}
```

FILE: RolePermissionKey.java | JavaEntity
```java
package Shop;

import java.io.Serializable;
import java.util.Objects;

public class RolePermissionKey implements Serializable {
    private int RoleId;
    private int PermissionId;

    public RolePermissionKey() { }
    public int getRoleId() { return RoleId; } public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; } public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }

    @Override public boolean equals(Object o) { return o instanceof RolePermissionKey k && k.RoleId == RoleId && k.PermissionId == PermissionId; }
    @Override public int hashCode() { return Objects.hash(RoleId, PermissionId); }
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
    private String TagText = "";
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; } public void setTagId(int TagId) { this.TagId = TagId; }
    public String getTagText() { return TagText; } public void setTagText(String TagText) { this.TagText = TagText; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    private int UserId;
    private String FirstName;
    private String LastName;
    private String DisplayName;
    private String Email;
    private String UniqueEmail;
    private String Username = "";
    private String UniqueUsername = "";
    private Integer EmailDomainId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;
    private String Password;
    private Integer PasswordHashVersion;
    private String SecurityStamp = "";
    private LocalDateTime DeletedDate;
    private LocalDateTime DeactivatedDate;
    private LocalDateTime LastPasswordChangeDate;
    private LocalDateTime LastSignInDate;
    private LocalDateTime PreviousSignInDate;
    private boolean RequirePasswordChange;
    private int RoleId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    private String UserAreaCode = "";
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    private boolean IsSystemAccount;
    private LocalDateTime AccountVerifiedDate;
    private LocalDateTime CreateDate;
    private Integer CreatorId;
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public boolean isEnabled() { return DeletedDate == null && DeactivatedDate == null; }
    public boolean canSignIn() { return !IsSystemAccount && DeletedDate == null && DeactivatedDate == null; }

    public int getUserId() { return UserId; } public void setUserId(int UserId) { this.UserId = UserId; }
    public String getFirstName() { return FirstName; } public void setFirstName(String FirstName) { this.FirstName = FirstName; }
    public String getLastName() { return LastName; } public void setLastName(String LastName) { this.LastName = LastName; }
    public String getDisplayName() { return DisplayName; } public void setDisplayName(String DisplayName) { this.DisplayName = DisplayName; }
    public String getEmail() { return Email; } public void setEmail(String Email) { this.Email = Email; }
    public String getUniqueEmail() { return UniqueEmail; } public void setUniqueEmail(String UniqueEmail) { this.UniqueEmail = UniqueEmail; }
    public String getUsername() { return Username; } public void setUsername(String Username) { this.Username = Username; }
    public String getUniqueUsername() { return UniqueUsername; } public void setUniqueUsername(String UniqueUsername) { this.UniqueUsername = UniqueUsername; }
    public Integer getEmailDomainId() { return EmailDomainId; } public void setEmailDomainId(Integer EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public EmailDomain getEmailDomain() { return EmailDomain; } public void setEmailDomain(EmailDomain EmailDomain) { this.EmailDomain = EmailDomain; }
    public String getPassword() { return Password; } public void setPassword(String Password) { this.Password = Password; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; } public void setPasswordHashVersion(Integer PasswordHashVersion) { this.PasswordHashVersion = PasswordHashVersion; }
    public String getSecurityStamp() { return SecurityStamp; } public void setSecurityStamp(String SecurityStamp) { this.SecurityStamp = SecurityStamp; }
    public LocalDateTime getDeletedDate() { return DeletedDate; } public void setDeletedDate(LocalDateTime DeletedDate) { this.DeletedDate = DeletedDate; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; } public void setDeactivatedDate(LocalDateTime DeactivatedDate) { this.DeactivatedDate = DeactivatedDate; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; } public void setLastPasswordChangeDate(LocalDateTime LastPasswordChangeDate) { this.LastPasswordChangeDate = LastPasswordChangeDate; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; } public void setLastSignInDate(LocalDateTime LastSignInDate) { this.LastSignInDate = LastSignInDate; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; } public void setPreviousSignInDate(LocalDateTime PreviousSignInDate) { this.PreviousSignInDate = PreviousSignInDate; }
    public boolean getRequirePasswordChange() { return RequirePasswordChange; } public void setRequirePasswordChange(boolean RequirePasswordChange) { this.RequirePasswordChange = RequirePasswordChange; }
    public int getRoleId() { return RoleId; } public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; } public void setRole(Role Role) { this.Role = Role; }
    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; } public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public boolean getIsSystemAccount() { return IsSystemAccount; } public void setIsSystemAccount(boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; } public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) { this.AccountVerifiedDate = AccountVerifiedDate; }
    public LocalDateTime getCreateDate() { return CreateDate; } public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; } public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; } public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    private String UserAreaCode = "";
    private String Name = "";
    @OneToMany(mappedBy = "UserArea")
    private List<User> Users = new ArrayList<>();
    @OneToMany(mappedBy = "UserArea")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "UserArea")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() { return UserAreaCode; } public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public String getName() { return Name; } public void setName(String Name) { this.Name = Name; }
    public List<User> getUsers() { return Users; } public void setUsers(List<User> Users) { this.Users = Users; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; } public void setPageAccessRules(List<PageAccessRule> PageAccessRules) { this.PageAccessRules = PageAccessRules; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; } public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> PageDirectoryAccessRules) { this.PageDirectoryAccessRules = PageDirectoryAccessRules; }
}
```

FILE: GetUserForAuthentication.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserForAuthentication {
    private static final String JPQL = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername";

    public static TypedQuery<User> getUserForAuthentication(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(JPQL, User.class).setParameter("userAreaCode", userAreaCode).setParameter("uniqueUsername", uniqueUsername).setMaxResults(1);
    }
}
```

FILE: GetUserForAuthentication.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales {
    private static final String JPQL = "SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName";

    public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
        return em.createQuery(JPQL, Locale.class);
    }
}
```

FILE: GetAllActiveLocales.jpql | JpqlQuery
```text
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries {
    private static final String JPQL = "SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = false ORDER BY t.Name";

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
        return em.createQuery(JPQL, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```text
SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = false ORDER BY t.Name
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    private static final String JPQL = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales";

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery(JPQL, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```text
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummaries {
    private static final String JPQL = "SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName";

    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```text
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummaries {
    private static final String JPQL = "SELECT g, g.Creator, COUNT(i) FROM PageGroup g LEFT JOIN g.PageGroupItems i GROUP BY g, g.Creator ORDER BY g.GroupName";

    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```text
SELECT g, g.Creator, COUNT(i) FROM PageGroup g LEFT JOIN g.PageGroupItems i GROUP BY g, g.Creator ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    private static final String JPQL = "SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName";

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery(JPQL, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```text
SELECT p FROM PageTemplate p WHERE p.IsArchived = false ORDER BY p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {
    private static final String JPQL = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId";

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int pageId) {
        return em.createQuery(JPQL, Page.class).setParameter("pageId", pageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId
```

FILE: GetPageInheritedAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageInheritedAccessRules {
    private static final String JPQL = "SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :descendantPageDirectoryId AND EXISTS (SELECT r.PageDirectoryAccessRuleId FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";

    public static TypedQuery<PageDirectoryClosure> getPageInheritedAccessRules(EntityManager em, int descendantPageDirectoryId) {
        return em.createQuery(JPQL, PageDirectoryClosure.class).setParameter("descendantPageDirectoryId", descendantPageDirectoryId);
    }
}
```

FILE: GetPageInheritedAccessRules.jpql | JpqlQuery
```text
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :descendantPageDirectoryId AND EXISTS (SELECT r.PageDirectoryAccessRuleId FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageVersionById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionById {
    private static final String JPQL = "SELECT v FROM PageVersion v LEFT JOIN FETCH v.Creator JOIN FETCH v.PageTemplate JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag LEFT JOIN FETCH v.OpenGraphImageAsset og LEFT JOIN FETCH og.Creator WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = :publishedWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC";

    public static TypedQuery<PageVersion> getPageVersionById(EntityManager em, int id, int draftWorkFlowStatusId, int publishedWorkFlowStatusId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("id", id)
                .setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId)
                .setParameter("publishedWorkFlowStatusId", publishedWorkFlowStatusId)
                .setMaxResults(1);
    }
}
```

FILE: GetPageVersionById.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v LEFT JOIN FETCH v.Creator JOIN FETCH v.PageTemplate JOIN FETCH v.Page p JOIN FETCH p.Creator LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag LEFT JOIN FETCH v.OpenGraphImageAsset og LEFT JOIN FETCH og.Creator WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = :publishedWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {
    private static final String JPQL = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId";

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectory.class).setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```text
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryInheritedAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryInheritedAccessRules {
    private static final String JPQL = "SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :descendantPageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r.PageDirectoryAccessRuleId FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC";

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryInheritedAccessRules(EntityManager em, int descendantPageDirectoryId) {
        return em.createQuery(JPQL, PageDirectoryClosure.class).setParameter("descendantPageDirectoryId", descendantPageDirectoryId);
    }
}
```

FILE: GetPageDirectoryInheritedAccessRules.jpql | JpqlQuery
```text
SELECT DISTINCT c FROM PageDirectoryClosure c JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :descendantPageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r.PageDirectoryAccessRuleId FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageDirectoryEntityMicroSummariesByIdRange {
    private static final String JPQL = "SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds";

    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageDirectoryIds) {
        return em.createQuery(JPQL).setParameter("pageDirectoryIds", pageDirectoryIds);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```text
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTree {
    private static final String JPQL = "SELECT d, d.Creator, COUNT(p) FROM PageDirectory d LEFT JOIN d.Pages p GROUP BY d, d.Creator";

    public static Query getPageDirectoryTree(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```text
SELECT d, d.Creator, COUNT(p) FROM PageDirectory d LEFT JOIN d.Pages p GROUP BY d, d.Creator
```

FILE: GetPageRegionRows.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRegionRows {
    private static final String JPQL = "SELECT r.PageTemplateRegionId, r.Name FROM PageVersion v JOIN v.PageTemplate t JOIN t.PageTemplateRegions r WHERE v.PageVersionId = :pageVersionId AND t.IsArchived = false AND r.IsCustomEntityRegion = false ORDER BY r.UpdateDate";

    public static Query getPageRegionRows(EntityManager em, int pageVersionId) {
        return em.createQuery(JPQL).setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRegionRows.jpql | JpqlQuery
```text
SELECT r.PageTemplateRegionId, r.Name FROM PageVersion v JOIN v.PageTemplate t JOIN t.PageTemplateRegions r WHERE v.PageVersionId = :pageVersionId AND t.IsArchived = false AND r.IsCustomEntityRegion = false ORDER BY r.UpdateDate
```

FILE: GetPageVersionBlocksByPageVersionId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlocksByPageVersionId {
    private static final String JPQL = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId";

    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionId(EntityManager em, int pageVersionId) {
        return em.createQuery(JPQL, PageVersionBlock.class).setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionId.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdSpecificVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdSpecificVersion {
    private static final String JPQL = "SELECT v FROM PageVersion v JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";

    public static TypedQuery<PageVersion> getPageRenderDetailsByIdSpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("pageVersionId", pageVersionId)
                .setMaxResults(1);
    }
}
```

FILE: GetPageRenderDetailsByIdSpecificVersion.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdPublishStatus.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdPublishStatus {
    private static final String JPQL = "SELECT v FROM PagePublishStatusQuery q JOIN q.PageVersion v JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageId = :pageId AND v.PageTemplate.IsArchived = false";

    public static TypedQuery<PageVersion> getPageRenderDetailsByIdPublishStatus(EntityManager em, int pageId, short publishStatusQueryId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("publishStatusQueryId", publishStatusQueryId)
                .setMaxResults(1);
    }
}
```

FILE: GetPageRenderDetailsByIdPublishStatus.jpql | JpqlQuery
```text
SELECT v FROM PagePublishStatusQuery q JOIN q.PageVersion v JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageId = :pageId AND v.PageTemplate.IsArchived = false
```

FILE: GetPageRenderDetailsByIdRangePages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageRenderDetailsByIdRangePages {
    private static final String JPQL = "SELECT v FROM PagePublishStatusQuery q JOIN q.PageVersion v JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageId IN :pageIds AND v.PageTemplate.IsArchived = false";

    public static TypedQuery<PageVersion> getPageRenderDetailsByIdRangePages(EntityManager em, List<Integer> pageIds, short publishStatusQueryId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageIds", pageIds)
                .setParameter("publishStatusQueryId", publishStatusQueryId);
    }
}
```

FILE: GetPageRenderDetailsByIdRangePages.jpql | JpqlQuery
```text
SELECT v FROM PagePublishStatusQuery q JOIN q.PageVersion v JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset JOIN FETCH v.PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageId IN :pageIds AND v.PageTemplate.IsArchived = false
```

FILE: GetPageVersionBlocksByPageVersionIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageVersionBlocksByPageVersionIds {
    private static final String JPQL = "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :versionIds";

    public static TypedQuery<PageVersionBlock> getPageVersionBlocksByPageVersionIds(EntityManager em, List<Integer> versionIds) {
        return em.createQuery(JPQL, PageVersionBlock.class).setParameter("versionIds", versionIds);
    }
}
```

FILE: GetPageVersionBlocksByPageVersionIds.jpql | JpqlQuery
```text
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :versionIds
```

FILE: GetPageRenderSummaryByIdSpecificVersion.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdSpecificVersion {
    private static final String JPQL = "SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId";

    public static TypedQuery<PageVersion> getPageRenderSummaryByIdSpecificVersion(EntityManager em, int pageId, int pageVersionId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("pageVersionId", pageVersionId)
                .setMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryByIdSpecificVersion.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderSummaryByIdPublishStatus.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdPublishStatus {
    private static final String JPQL = "SELECT v FROM PagePublishStatusQuery q JOIN q.PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageId = :pageId AND v.PageTemplate.IsArchived = false";

    public static TypedQuery<PageVersion> getPageRenderSummaryByIdPublishStatus(EntityManager em, int pageId, short publishStatusQueryId) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("publishStatusQueryId", publishStatusQueryId)
                .setMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryByIdPublishStatus.jpql | JpqlQuery
```text
SELECT v FROM PagePublishStatusQuery q JOIN q.PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageId = :pageId AND v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupPages {
    private static final String JPQL = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules";

    public static TypedQuery<Page> getPageRouteLookupPages(EntityManager em) {
        return em.createQuery(JPQL, Page.class);
    }
}
```

FILE: GetPageRouteLookupPages.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
```

FILE: GetPageRouteLookupVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupVersions {
    private static final String JPQL = "SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false";

    public static Query getPageRouteLookupVersions(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageRouteLookupVersions.jpql | JpqlQuery
```text
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupTemplates {
    private static final String JPQL = "SELECT t.PageTemplateId, COUNT(CASE WHEN r.IsCustomEntityRegion = false THEN r.PageTemplateRegionId END), COUNT(CASE WHEN r.IsCustomEntityRegion = true THEN r.PageTemplateRegionId END) FROM PageTemplate t LEFT JOIN t.PageTemplateRegions r WHERE t.IsArchived = false GROUP BY t.PageTemplateId";

    public static Query getPageRouteLookupTemplates(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageRouteLookupTemplates.jpql | JpqlQuery
```text
SELECT t.PageTemplateId, COUNT(CASE WHEN r.IsCustomEntityRegion = false THEN r.PageTemplateRegionId END), COUNT(CASE WHEN r.IsCustomEntityRegion = true THEN r.PageTemplateRegionId END) FROM PageTemplate t LEFT JOIN t.PageTemplateRegions r WHERE t.IsArchived = false GROUP BY t.PageTemplateId
```

FILE: GetPageRouteLookupAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupAccessRules {
    private static final String JPQL = "SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId";

    public static TypedQuery<PageAccessRule> getPageRouteLookupAccessRules(EntityManager em) {
        return em.createQuery(JPQL, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupAccessRules.jpql | JpqlQuery
```text
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;

public class GetPageSummariesByIdRange {
    private static final String JPQL = "SELECT p FROM PagePublishStatusQuery q JOIN q.Page p JOIN FETCH p.Creator WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = false AND q.PageId IN :pageIds";

    public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, short publishStatusQueryId, List<Integer> pageIds) {
        return em.createQuery(JPQL, Page.class)
                .setParameter("publishStatusQueryId", publishStatusQueryId)
                .setParameter("pageIds", pageIds);
    }
}
```

FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```text
SELECT p FROM PagePublishStatusQuery q JOIN q.Page p JOIN FETCH p.Creator WHERE q.PublishStatusQueryId = :publishStatusQueryId AND q.PageVersion.PageTemplate.IsArchived = false AND q.PageId IN :pageIds
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {
    private static final String JPQL = "SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId";

    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int pageTemplateId) {
        return em.createQuery(JPQL, PageTemplate.class).setParameter("pageTemplateId", pageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```text
SELECT DISTINCT t FROM PageTemplate t LEFT JOIN FETCH t.PageTemplateRegions WHERE t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionBlockEntityMicroSummariesByIdRange {
    private static final String JPQL = "SELECT b.PageVersionBlockId, v.PageId, v.Title, CASE WHEN SIZE(v.PagePublishStatusQueries) = 0 THEN TRUE ELSE FALSE END FROM PageVersionBlock b JOIN b.PageVersion v WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId IN :pageVersionBlockIds";

    public static Query getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageVersionBlockIds) {
        return em.createQuery(JPQL).setParameter("pageVersionBlockIds", pageVersionBlockIds);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```text
SELECT b.PageVersionBlockId, v.PageId, v.Title, CASE WHEN SIZE(v.PagePublishStatusQueries) = 0 THEN TRUE ELSE FALSE END FROM PageVersionBlock b JOIN b.PageVersion v WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderRow.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderRow {
    private static final String JPQL = "SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId";

    public static Query getPageVersionBlockRenderRow(EntityManager em, int pageVersionBlockId) {
        return em.createQuery(JPQL).setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderRow.jpql | JpqlQuery
```text
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetOrderedPageVersionBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetOrderedPageVersionBlockIds {
    private static final String JPQL = "SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering";

    public static Query getOrderedPageVersionBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        return em.createQuery(JPQL)
                .setParameter("pageVersionId", pageVersionId)
                .setParameter("pageTemplateRegionId", pageTemplateRegionId);
    }
}
```

FILE: GetOrderedPageVersionBlockIds.jpql | JpqlQuery
```text
SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;

public class GetPageVersionEntityMicroSummariesByIdRange {
    private static final String JPQL = "SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN SIZE(v.PagePublishStatusQueries) = 0 THEN TRUE ELSE FALSE END FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds";

    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageVersionIds) {
        return em.createQuery(JPQL).setParameter("pageVersionIds", pageVersionIds);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```text
SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN SIZE(v.PagePublishStatusQueries) = 0 THEN TRUE ELSE FALSE END FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds
```

FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId {
    private static final String JPQL = "SELECT v FROM PageVersion v LEFT JOIN FETCH v.Creator JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC";

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, int pageId, int draftWorkFlowStatusId, int firstResult, int maxResults) {
        return em.createQuery(JPQL, PageVersion.class)
                .setParameter("pageId", pageId)
                .setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId)
                .setFirstResult(firstResult)
                .setMaxResults(maxResults);
    }
}
```

FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```text
SELECT v FROM PageVersion v LEFT JOIN FETCH v.Creator JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId ORDER BY CASE WHEN v.WorkFlowStatusId = :draftWorkFlowStatusId THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleCodes {
    private static final String JPQL = "SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL";

    public static Query getRoleCodes(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetRoleCodes.jpql | JpqlQuery
```text
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandById {
    private static final String JPQL = "SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId";

    public static Query getUpdateCurrentUserCommandById(EntityManager em, int userId) {
        return em.createQuery(JPQL).setParameter("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```text
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandById {
    private static final String JPQL = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId";

    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, int pageId) {
        return em.createQuery(JPQL, Page.class).setParameter("pageId", pageId);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :pageId
```

FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandById {
    private static final String JPQL = "SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :pageId";

    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int pageId) {
        return em.createQuery(JPQL, Page.class).setParameter("pageId", pageId);
    }
}
```

FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```text
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.PageTags pt LEFT JOIN FETCH pt.Tag WHERE p.PageId = :pageId
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandById {
    private static final String JPQL = "SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId";

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectory.class).setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```text
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandById {
    private static final String JPQL = "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId";

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, int pageDirectoryId) {
        return em.createQuery(JPQL, PageDirectory.class).setParameter("pageDirectoryId", pageDirectoryId);
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.jpql | JpqlQuery
```text
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandById {
    private static final String JPQL = "SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.WorkFlowStatusId = :draftWorkFlowStatusId";

    public static Query getUpdatePageDraftVersionCommandById(EntityManager em, int pageId, int draftWorkFlowStatusId) {
        return em.createQuery(JPQL).setParameter("pageId", pageId).setParameter("draftWorkFlowStatusId", draftWorkFlowStatusId);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```text
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, v.ExcludeFromSitemap, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :pageId AND v.WorkFlowStatusId = :draftWorkFlowStatusId
```

FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandById {
    private static final String JPQL = "SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :pageVersionBlockId";

    public static Query getUpdatePageVersionBlockCommandById(EntityManager em, int pageVersionBlockId) {
        return em.createQuery(JPQL).setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```text
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandById {
    private static final String JPQL = "SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :userId";

    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int userId) {
        return em.createQuery(JPQL, User.class).setParameter("userId", userId);
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :userId
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsById {
    private static final String JPQL = "SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role WHERE u.UserId = :userId";

    public static TypedQuery<User> getUserDetailsById(EntityManager em, int userId) {
        return em.createQuery(JPQL, User.class).setParameter("userId", userId);
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```text
SELECT u FROM User u LEFT JOIN FETCH u.Creator JOIN FETCH u.Role WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {
    private static final String JPQL = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email";

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
        return em.createQuery(JPQL, User.class).setParameter("userAreaCode", userAreaCode).setParameter("email", email);
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
```

FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById {
    private static final String JPQL = "SELECT u FROM User u WHERE u.UserId = :userId";

    public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, int userId) {
        return em.createQuery(JPQL, User.class).setParameter("userId", userId);
    }
}
```

FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {
    private static final String JPQL = "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername";

    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(JPQL, User.class).setParameter("userAreaCode", userAreaCode).setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```text
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryById {
    private static final String JPQL = "SELECT u FROM User u JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId";

    public static TypedQuery<User> getUserSummaryById(EntityManager em, int userId) {
        return em.createQuery(JPQL, User.class).setParameter("userId", userId);
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```text
SELECT u FROM User u JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :userId
```

FILE: GetUserEmailById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUserEmailById {
    private static final String JPQL = "SELECT u.Email FROM User u WHERE u.UserId = :userId";

    public static Query getUserEmailById(EntityManager em, int userId) {
        return em.createQuery(JPQL).setParameter("userId", userId);
    }
}
```

FILE: GetUserEmailById.jpql | JpqlQuery
```text
SELECT u.Email FROM User u WHERE u.UserId = :userId
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Nothing was compiled or run; the JPQL and the EclipseLink behaviour below are unverified.",
    "CofoundryDbContext.cs has no output file: its only effect is the DbSet list and the default schema, which the persistence unit built from the entity classes replaces.",
    "The *Map.cs files have no output file of their own; their table, column, key, length, trigger and relationship settings are carried into the annotations of the matching entity class. Column lengths, nullability, char/varchar types and IsUtc are not mapped, since no schema is generated and they do not change which rows are read.",
    "Entity class names and property names are kept in PascalCase as in the input; fields are mapped (field access) and each has a getter and a setter. Navigation properties are mapped with LAZY fetch; with eclipselink.weaving=false EclipseLink loads to-one relations eagerly anyway, which changes only the number of statements.",
    "Foreign-key columns are mapped twice: once as a writable basic field and once as a read-only relationship (insertable=false, updatable=false). This keeps the scalar id usable in queries such as SELECT g.ParentGroupId.",
    "Composite keys use @IdClass with a separate Serializable key class per entity (ImageAssetGroupItemKey, ImageAssetTagKey, PageDirectoryClosureKey, PageGroupItemKey, PageTagKey, PagePublishStatusQueryKey, RolePermissionKey).",
    "Integer identity keys use GenerationType.IDENTITY. No write is performed by the translated code.",
    "The table User is a reserved word in T-SQL; its name is given as the quoted identifier \"User\", which relies on QUOTED_IDENTIFIER being on as the environment states. Other table and column names are not quoted.",
    "Column ImageAsset.DefaultAnchorLocation is mapped to ImageCropAnchorLocationId and PageGroup.ParentGroupId to ParentPageGroupId, as the input's HasColumnName calls say.",
    "ImageAsset.Updater is assumed to use the column UpdaterId, following the CreatorId pattern; the helper mapping classes were not in the input.",
    "Database triggers named in HasTrigger calls are not represented; JPA has no trigger mapping and the translated code creates nothing.",
    "Obsolete entities (ImageAssetGroup, ImageAssetGroupItem, PageGroup, PageGroupItem) are translated unchanged without @Deprecated, since their tables still exist.",
    "Domain methods were translated only where they need no external constant (GetId, IsEnabled, CanSignIn, IsCustomEntityTemplate, Permission unique code, GetVersionBlockId). Role.IsAnonymousRole and Role.IsSuperAdminRole need external constants and are not translated.",
    "Each query handler data access became one query file (JavaQuery plus JpqlQuery). Query names are derived from the handler method or the handler and its purpose, with Async dropped where the name would clash; the method is the class name in camelCase.",
    "Queries returning entities return TypedQuery<Entity>; queries returning several columns return Query with Object[] rows, in place of the EF anonymous or projection types, which are external to the input.",
    "The source's FirstOrDefault and FirstOrDefaultAsync queries add setMaxResults(1), which translates to the same TOP(1) result. SingleOrDefault queries are not limited, so the caller must call getSingleResult.",
    "AsNoTracking has no JPA counterpart and is not represented; the caller opens the entity manager per query as stated.",
    "Query parameters that are enum or constant values from outside the input (WorkFlowStatus.Draft, WorkFlowStatus.Published, PublishStatusQuery values) are passed as parameters (draftWorkFlowStatusId, publishedWorkFlowStatusId, publishStatusQueryId) rather than hard-coded. The caller must resolve PreferPublished and the other status values to a PublishStatusQueryId.",
    "FilterActive() is assumed to mean that the page template is not archived, as the other handlers filter; FilterByStatus's execution-date dependency is not reproduced because the PagePublishStatusQuery lookup table is generated on publish.",
    "Handlers with unfinished or non-compiling code (GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync, GetPageRenderDetailsByIdQueryHandler.QueryPageAsync else branch, GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync, GetPageRenderSummaryByIdQueryHandler.QueryPageAsync else branch, GetPageSummariesByIdRangeQueryHandler) were translated from their commented-out intent, which is the only clear specification.",
    "The paged GetPageVersionSummariesByPageId takes firstResult and maxResults parameters for the paging helper; the helper's separate count query is not translated.",
    "Collection fetch joins are combined with DISTINCT where they can duplicate roots. Where DISTINCT would break the ORDER BY of a CASE expression, duplicates are left for EclipseLink to de-duplicate.",
    "The CASE WHEN SIZE(...) = 0 expressions in select lists and the GROUP BY on an entity with a joined creator are assumed to be accepted by EclipseLink's JPQL and to be expanded to all columns on SQL Server; this is not verified.",
    "Dates are LocalDateTime values in UTC, bound as datetime2 by the SQL Server driver. Booleans are boolean fields mapped to bit; JPQL boolean literals are used.",
    "String parameters are bound as Unicode by the driver default (sendStringParametersAsUnicode=true), so comparisons to varchar columns rely on SQL Server's implicit conversion.",
    "An empty collection passed to an IN parameter is not guarded; the caller must not pass an empty list to the range queries.",
    "Key and entity files use the same class name as the file, so each .java file is one public class; the JPQL text is repeated verbatim inside each Java file and in its .jpql file.",
    "No native SQL is used, so no SqlQuery file is produced."
  ]
}
```