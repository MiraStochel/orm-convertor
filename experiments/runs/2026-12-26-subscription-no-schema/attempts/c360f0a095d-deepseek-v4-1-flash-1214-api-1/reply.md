FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"EmailDomain\"", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"EmailDomainId\"")
    private int EmailDomainId;

    @Column(name = "\"Name\"")
    private String Name = "";

    @Column(name = "\"NameHash\"")
    private byte[] NameHash = new byte[0];

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain", fetch = FetchType.LAZY)
    private Set<User> Users = new HashSet<>();

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int emailDomainId) { EmailDomainId = emailDomainId; }
    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] nameHash) { NameHash = nameHash; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public Set<User> getUsers() { return Users; }
    public void setUsers(Set<User> users) { Users = users; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"ImageAsset\"", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"ImageAssetId\"")
    private int ImageAssetId;

    @Column(name = "\"FileName\"")
    private String FileName = "";

    @Column(name = "\"FileNameOnDisk\"")
    private String FileNameOnDisk = "";

    @Column(name = "\"FileExtension\"")
    private String FileExtension = "";

    @Column(name = "\"VerificationToken\"")
    private String VerificationToken = "";

    @Column(name = "\"WidthInPixels\"")
    private int WidthInPixels;

    @Column(name = "\"HeightInPixels\"")
    private int HeightInPixels;

    @Column(name = "\"ImageCropAnchorLocationId\"")
    private Integer DefaultAnchorLocation;

    @Column(name = "\"Title\"")
    private String Title = "";

    @Column(name = "\"FileSizeInBytes\"")
    private long FileSizeInBytes;

    @Column(name = "\"FileUpdateDate\"")
    private LocalDateTime FileUpdateDate;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "\"UpdateDate\"")
    private LocalDateTime UpdateDate;

    @Column(name = "\"UpdaterId\"")
    private int UpdaterId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"UpdaterId\"", insertable = false, updatable = false)
    private User Updater;

    @OneToMany(mappedBy = "ImageAsset", fetch = FetchType.LAZY)
    private Set<ImageAssetGroupItem> ImageAssetGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "ImageAsset", fetch = FetchType.LAZY)
    private Set<ImageAssetTag> ImageAssetTags = new HashSet<>();

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int imageAssetId) { ImageAssetId = imageAssetId; }
    public String getFileName() { return FileName; }
    public void setFileName(String fileName) { FileName = fileName; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String fileNameOnDisk) { FileNameOnDisk = fileNameOnDisk; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String fileExtension) { FileExtension = fileExtension; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String verificationToken) { VerificationToken = verificationToken; }
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int widthInPixels) { WidthInPixels = widthInPixels; }
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int heightInPixels) { HeightInPixels = heightInPixels; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { DefaultAnchorLocation = defaultAnchorLocation; }
    public String getTitle() { return Title; }
    public void setTitle(String title) { Title = title; }
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long fileSizeInBytes) { FileSizeInBytes = fileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime fileUpdateDate) { FileUpdateDate = fileUpdateDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { UpdateDate = updateDate; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int updaterId) { UpdaterId = updaterId; }
    public User getUpdater() { return Updater; }
    public void setUpdater(User updater) { Updater = updater; }
    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Set<ImageAssetGroupItem> imageAssetGroupItems) { ImageAssetGroupItems = imageAssetGroupItems; }
    public Set<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(Set<ImageAssetTag> imageAssetTags) { ImageAssetTags = imageAssetTags; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"ImageAssetGroup\"", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"ImageAssetGroupId\"")
    private int ImageAssetGroupId;

    @Column(name = "\"GroupName\"")
    private String GroupName = "";

    @Column(name = "\"ParentImageAssetGroupId\"")
    private Integer ParentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"ParentImageAssetGroupId\"", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "ImageAssetGroup", fetch = FetchType.LAZY)
    private Set<ImageAssetGroupItem> ImageAssetGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "ParentImageAssetGroup", fetch = FetchType.LAZY)
    private Set<ImageAssetGroup> ChildImageAssetGroups = new HashSet<>();

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { ImageAssetGroupId = imageAssetGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String groupName) { GroupName = groupName; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { ParentImageAssetGroupId = parentImageAssetGroupId; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup parentImageAssetGroup) { ParentImageAssetGroup = parentImageAssetGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Set<ImageAssetGroupItem> imageAssetGroupItems) { ImageAssetGroupItems = imageAssetGroupItems; }
    public Set<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(Set<ImageAssetGroup> childImageAssetGroups) { ChildImageAssetGroups = childImageAssetGroups; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "\"ImageAssetGroupItem\"", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.Id.class)
public class ImageAssetGroupItem {
    @Id
    @Column(name = "\"ImageAssetId\"")
    private int ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"ImageAssetId\"", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "\"ImageAssetGroupId\"")
    private int ImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"ImageAssetGroupId\"", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @Column(name = "\"Ordering\"")
    private int Ordering;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    public static class Id implements Serializable {
        public int ImageAssetId;
        public int ImageAssetGroupId;

        public Id() { }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Id other)) return false;
            return ImageAssetId == other.ImageAssetId && ImageAssetGroupId == other.ImageAssetGroupId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(ImageAssetId, ImageAssetGroupId);
        }
    }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int imageAssetId) { ImageAssetId = imageAssetId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { ImageAsset = imageAsset; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { ImageAssetGroupId = imageAssetGroupId; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup imageAssetGroup) { ImageAssetGroup = imageAssetGroup; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int ordering) { Ordering = ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "\"ImageAssetTag\"", schema = "{{schema}}")
@IdClass(ImageAssetTag.Id.class)
public class ImageAssetTag {
    @Id
    @Column(name = "\"ImageAssetId\"")
    private int ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"ImageAssetId\"", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "\"TagId\"")
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"TagId\"", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    public static class Id implements Serializable {
        public int ImageAssetId;
        public int TagId;

        public Id() { }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Id other)) return false;
            return ImageAssetId == other.ImageAssetId && TagId == other.TagId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(ImageAssetId, TagId);
        }
    }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int imageAssetId) { ImageAssetId = imageAssetId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { ImageAsset = imageAsset; }
    public int getTagId() { return TagId; }
    public void setTagId(int tagId) { TagId = tagId; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag tag) { Tag = tag; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"Locale\"", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"LocaleId\"")
    private int LocaleId;

    @Column(name = "\"ParentLocaleId\"")
    private Integer ParentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"ParentLocaleId\"", insertable = false, updatable = false)
    private Locale ParentLocale;

    @Column(name = "\"IETFLanguageTag\"")
    private String IETFLanguageTag = "";

    @Column(name = "\"LocaleName\"")
    private String LocaleName = "";

    @Column(name = "\"IsActive\"")
    private boolean IsActive;

    @OneToMany(mappedBy = "ParentLocale", fetch = FetchType.LAZY)
    private Set<Locale> ChildLocales = new HashSet<>();

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int localeId) { LocaleId = localeId; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { ParentLocaleId = parentLocaleId; }
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale parentLocale) { ParentLocale = parentLocale; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String ietfLanguageTag) { IETFLanguageTag = ietfLanguageTag; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String localeName) { LocaleName = localeName; }
    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean isActive) { IsActive = isActive; }
    public Set<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(Set<Locale> childLocales) { ChildLocales = childLocales; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"Page\"", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"PageId\"")
    private int PageId;

    @Column(name = "\"PageDirectoryId\"")
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageDirectoryId\"", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "\"LocaleId\"")
    private Integer LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"LocaleId\"", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "\"UrlPath\"")
    private String UrlPath = "";

    @Column(name = "\"PageTypeId\"")
    private int PageTypeId;

    @Column(name = "\"CustomEntityDefinitionCode\"")
    private String CustomEntityDefinitionCode;

    @Column(name = "\"PublishStatusCode\"")
    private String PublishStatusCode = "";

    @Column(name = "\"PublishDate\"")
    private LocalDateTime PublishDate;

    @Column(name = "\"LastPublishDate\"")
    private LocalDateTime LastPublishDate;

    @Column(name = "\"AccessRuleViolationActionId\"")
    private int AccessRuleViolationActionId;

    @Column(name = "\"UserAreaCodeForSignInRedirect\"")
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"UserAreaCodeForSignInRedirect\"", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PageGroupItem> PageGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PageTag> PageTags = new HashSet<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PageVersion> PageVersions = new HashSet<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PagePublishStatusQuery> PagePublishStatusQueries = new HashSet<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private Set<PageAccessRule> AccessRules = new HashSet<>();

    public int getPageId() { return PageId; }
    public void setPageId(int pageId) { PageId = pageId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { PageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { PageDirectory = pageDirectory; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer localeId) { LocaleId = localeId; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale locale) { Locale = locale; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String urlPath) { UrlPath = urlPath; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int pageTypeId) { PageTypeId = pageTypeId; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { CustomEntityDefinitionCode = customEntityDefinitionCode; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String publishStatusCode) { PublishStatusCode = publishStatusCode; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime publishDate) { PublishDate = publishDate; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime lastPublishDate) { LastPublishDate = lastPublishDate; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { AccessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { UserAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { UserAreaForSignInRedirect = userAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
    public Set<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Set<PageGroupItem> pageGroupItems) { PageGroupItems = pageGroupItems; }
    public Set<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(Set<PageTag> pageTags) { PageTags = pageTags; }
    public Set<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Set<PageVersion> pageVersions) { PageVersions = pageVersions; }
    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> pagePublishStatusQueries) { PagePublishStatusQueries = pagePublishStatusQueries; }
    public Set<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Set<PageAccessRule> accessRules) { AccessRules = accessRules; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageAccessRule\"", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"PageAccessRuleId\"")
    private int PageAccessRuleId;

    @Column(name = "\"PageId\"")
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageId\"", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "\"UserAreaCode\"")
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"UserAreaCode\"", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "\"RoleId\"")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"RoleId\"", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int pageAccessRuleId) { PageAccessRuleId = pageAccessRuleId; }
    public int getPageId() { return PageId; }
    public void setPageId(int pageId) { PageId = pageId; }
    public Page getPage() { return Page; }
    public void setPage(Page page) { Page = page; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String userAreaCode) { UserAreaCode = userAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea userArea) { UserArea = userArea; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer roleId) { RoleId = roleId; }
    public Role getRole() { return Role; }
    public void setRole(Role role) { Role = role; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"PageBlockType\"", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"PageBlockTypeId\"")
    private int PageBlockTypeId;

    @Column(name = "\"Name\"")
    private String Name = "";

    @Column(name = "\"Description\"")
    private String Description;

    @Column(name = "\"FileName\"")
    private String FileName = "";

    @Column(name = "\"IsArchived\"")
    private boolean IsArchived;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"UpdateDate\"")
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType", fetch = FetchType.LAZY)
    private Set<PageBlockTypeTemplate> PageBlockTemplates = new HashSet<>();

    @OneToMany(mappedBy = "PageBlockType", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { PageBlockTypeId = pageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
    public String getDescription() { return Description; }
    public void setDescription(String description) { Description = description; }
    public String getFileName() { return FileName; }
    public void setFileName(String fileName) { FileName = fileName; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean isArchived) { IsArchived = isArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { UpdateDate = updateDate; }
    public Set<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(Set<PageBlockTypeTemplate> pageBlockTemplates) { PageBlockTemplates = pageBlockTemplates; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> pageVersionBlocks) { PageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageBlockTypeTemplate\"", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"PageBlockTypeTemplateId\"")
    private int PageBlockTypeTemplateId;

    @Column(name = "\"PageBlockTypeId\"")
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageBlockTypeId\"", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "\"Name\"")
    private String Name = "";

    @Column(name = "\"Description\"")
    private String Description;

    @Column(name = "\"FileName\"")
    private String FileName = "";

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int pageBlockTypeTemplateId) { PageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { PageBlockTypeId = pageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { PageBlockType = pageBlockType; }
    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
    public String getDescription() { return Description; }
    public void setDescription(String description) { Description = description; }
    public String getFileName() { return FileName; }
    public void setFileName(String fileName) { FileName = fileName; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"PageDirectory\"", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"PageDirectoryId\"")
    private int PageDirectoryId;

    @Column(name = "\"ParentPageDirectoryId\"")
    private Integer ParentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"ParentPageDirectoryId\"", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @Column(name = "\"Name\"")
    private String Name;

    @Column(name = "\"UrlPath\"")
    private String UrlPath = "";

    @Column(name = "\"AccessRuleViolationActionId\"")
    private int AccessRuleViolationActionId;

    @Column(name = "\"UserAreaCodeForSignInRedirect\"")
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"UserAreaCodeForSignInRedirect\"", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private Set<Page> Pages = new HashSet<>();

    @OneToMany(mappedBy = "ParentPageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectory> ChildPageDirectories = new HashSet<>();

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryLocale> PageDirectoryLocales = new HashSet<>();

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryAccessRule> AccessRules = new HashSet<>();

    @OneToMany(mappedBy = "DescendantPageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryClosure> AncestorPageDirectories = new HashSet<>();

    @OneToMany(mappedBy = "AncestorPageDirectory", fetch = FetchType.LAZY)
    private Set<PageDirectoryClosure> DescendantPageDirectories = new HashSet<>();

    @OneToOne(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { PageDirectoryId = pageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer parentPageDirectoryId) { ParentPageDirectoryId = parentPageDirectoryId; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory parentPageDirectory) { ParentPageDirectory = parentPageDirectory; }
    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String urlPath) { UrlPath = urlPath; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { AccessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { UserAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { UserAreaForSignInRedirect = userAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
    public Set<Page> getPages() { return Pages; }
    public void setPages(Set<Page> pages) { Pages = pages; }
    public Set<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(Set<PageDirectory> childPageDirectories) { ChildPageDirectories = childPageDirectories; }
    public Set<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(Set<PageDirectoryLocale> pageDirectoryLocales) { PageDirectoryLocales = pageDirectoryLocales; }
    public Set<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Set<PageDirectoryAccessRule> accessRules) { AccessRules = accessRules; }
    public Set<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(Set<PageDirectoryClosure> ancestorPageDirectories) { AncestorPageDirectories = ancestorPageDirectories; }
    public Set<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(Set<PageDirectoryClosure> descendantPageDirectories) { DescendantPageDirectories = descendantPageDirectories; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath pageDirectoryPath) { PageDirectoryPath = pageDirectoryPath; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageDirectoryAccessRule\"", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"PageDirectoryAccessRuleId\"")
    private int PageDirectoryAccessRuleId;

    @Column(name = "\"PageDirectoryId\"")
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageDirectoryId\"", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "\"UserAreaCode\"")
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"UserAreaCode\"", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "\"RoleId\"")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"RoleId\"", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int pageDirectoryAccessRuleId) { PageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { PageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { PageDirectory = pageDirectory; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String userAreaCode) { UserAreaCode = userAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea userArea) { UserArea = userArea; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer roleId) { RoleId = roleId; }
    public Role getRole() { return Role; }
    public void setRole(Role role) { Role = role; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "\"PageDirectoryClosure\"", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.Id.class)
public class PageDirectoryClosure {
    @Id
    @Column(name = "\"AncestorPageDirectoryId\"")
    private int AncestorPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"AncestorPageDirectoryId\"", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @Id
    @Column(name = "\"DescendantPageDirectoryId\"")
    private int DescendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"DescendantPageDirectoryId\"", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    @Column(name = "\"Distance\"")
    private int Distance;

    public static class Id implements Serializable {
        public int AncestorPageDirectoryId;
        public int DescendantPageDirectoryId;

        public Id() { }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Id other)) return false;
            return AncestorPageDirectoryId == other.AncestorPageDirectoryId
                && DescendantPageDirectoryId == other.DescendantPageDirectoryId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId);
        }
    }

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { AncestorPageDirectoryId = ancestorPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory ancestorPageDirectory) { AncestorPageDirectory = ancestorPageDirectory; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { DescendantPageDirectoryId = descendantPageDirectoryId; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory descendantPageDirectory) { DescendantPageDirectory = descendantPageDirectory; }
    public int getDistance() { return Distance; }
    public void setDistance(int distance) { Distance = distance; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageDirectoryLocale\"", schema = "{{schema}}")
public class PageDirectoryLocale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"PageDirectoryLocaleId\"")
    private int PageDirectoryLocaleId;

    @Column(name = "\"PageDirectoryId\"")
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageDirectoryId\"", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "\"LocaleId\"")
    private int LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"LocaleId\"", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "\"UrlPath\"")
    private String UrlPath = "";

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int pageDirectoryLocaleId) { PageDirectoryLocaleId = pageDirectoryLocaleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { PageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { PageDirectory = pageDirectory; }
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int localeId) { LocaleId = localeId; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale locale) { Locale = locale; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String urlPath) { UrlPath = urlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;

@Entity
@Table(name = "\"PageDirectoryPath\"", schema = "{{schema}}")
public class PageDirectoryPath {
    @Id
    @Column(name = "\"PageDirectoryId\"")
    private int PageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageDirectoryId\"", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "\"Depth\"")
    private int Depth;

    @Column(name = "\"FullUrlPath\"")
    private String FullUrlPath = "";

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { PageDirectoryId = pageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory pageDirectory) { PageDirectory = pageDirectory; }
    public int getDepth() { return Depth; }
    public void setDepth(int depth) { Depth = depth; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String fullUrlPath) { FullUrlPath = fullUrlPath; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"PageGroup\"", schema = "{{schema}}")
public class PageGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"PageGroupId\"")
    private int PageGroupId;

    @Column(name = "\"GroupName\"")
    private String GroupName = "";

    @Column(name = "\"ParentPageGroupId\"")
    private Integer ParentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"ParentPageGroupId\"", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup", fetch = FetchType.LAZY)
    private Set<PageGroupItem> PageGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "ParentPageGroup", fetch = FetchType.LAZY)
    private Set<PageGroup> ChildPageGroups = new HashSet<>();

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int pageGroupId) { PageGroupId = pageGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String groupName) { GroupName = groupName; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer parentGroupId) { ParentGroupId = parentGroupId; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup parentPageGroup) { ParentPageGroup = parentPageGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
    public Set<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Set<PageGroupItem> pageGroupItems) { PageGroupItems = pageGroupItems; }
    public Set<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(Set<PageGroup> childPageGroups) { ChildPageGroups = childPageGroups; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "\"PageGroupItem\"", schema = "{{schema}}")
@IdClass(PageGroupItem.Id.class)
public class PageGroupItem {
    @Id
    @Column(name = "\"PageId\"")
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageId\"", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "\"PageGroupId\"")
    private int PageGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageGroupId\"", insertable = false, updatable = false)
    private PageGroup PageGroup;

    @Column(name = "\"Ordering\"")
    private int Ordering;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    public static class Id implements Serializable {
        public int PageId;
        public int PageGroupId;

        public Id() { }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Id other)) return false;
            return PageId == other.PageId && PageGroupId == other.PageGroupId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, PageGroupId);
        }
    }

    public int getPageId() { return PageId; }
    public void setPageId(int pageId) { PageId = pageId; }
    public Page getPage() { return Page; }
    public void setPage(Page page) { Page = page; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int pageGroupId) { PageGroupId = pageGroupId; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup pageGroup) { PageGroup = pageGroup; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int ordering) { Ordering = ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "\"PagePublishStatusQuery\"", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.Id.class)
public class PagePublishStatusQuery {
    @Id
    @Column(name = "\"PageId\"")
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageId\"", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "\"PublishStatusQueryId\"")
    private short PublishStatusQueryId;

    @Column(name = "\"PageVersionId\"")
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageVersionId\"", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public static class Id implements Serializable {
        public int PageId;
        public short PublishStatusQueryId;

        public Id() { }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Id other)) return false;
            return PageId == other.PageId && PublishStatusQueryId == other.PublishStatusQueryId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, PublishStatusQueryId);
        }
    }

    public int getPageId() { return PageId; }
    public void setPageId(int pageId) { PageId = pageId; }
    public Page getPage() { return Page; }
    public void setPage(Page page) { Page = page; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { PublishStatusQueryId = publishStatusQueryId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int pageVersionId) { PageVersionId = pageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion pageVersion) { PageVersion = pageVersion; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "\"PageTag\"", schema = "{{schema}}")
@IdClass(PageTag.Id.class)
public class PageTag {
    @Id
    @Column(name = "\"PageId\"")
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageId\"", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "\"TagId\"")
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"TagId\"", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    public static class Id implements Serializable {
        public int PageId;
        public int TagId;

        public Id() { }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Id other)) return false;
            return PageId == other.PageId && TagId == other.TagId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, TagId);
        }
    }

    public int getPageId() { return PageId; }
    public void setPageId(int pageId) { PageId = pageId; }
    public Page getPage() { return Page; }
    public void setPage(Page page) { Page = page; }
    public int getTagId() { return TagId; }
    public void setTagId(int tagId) { TagId = tagId; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag tag) { Tag = tag; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"PageTemplate\"", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"PageTemplateId\"")
    private int PageTemplateId;

    @Column(name = "\"PageTypeId\"")
    private int PageTypeId;

    @Column(name = "\"FileName\"")
    private String FileName = "";

    @Column(name = "\"FullPath\"")
    private String FullPath = "";

    @Column(name = "\"Name\"")
    private String Name = "";

    @Column(name = "\"Description\"")
    private String Description;

    @Column(name = "\"CustomEntityDefinitionCode\"")
    private String CustomEntityDefinitionCode;

    @Column(name = "\"CustomEntityModelType\"")
    private String CustomEntityModelType;

    @Column(name = "\"IsArchived\"")
    private boolean IsArchived;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"UpdateDate\"")
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate", fetch = FetchType.LAZY)
    private Set<PageTemplateRegion> PageTemplateRegions = new HashSet<>();

    @OneToMany(mappedBy = "PageTemplate", fetch = FetchType.LAZY)
    private Set<PageVersion> PageVersions = new HashSet<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { PageTemplateId = pageTemplateId; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int pageTypeId) { PageTypeId = pageTypeId; }
    public String getFileName() { return FileName; }
    public void setFileName(String fileName) { FileName = fileName; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String fullPath) { FullPath = fullPath; }
    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
    public String getDescription() { return Description; }
    public void setDescription(String description) { Description = description; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { CustomEntityDefinitionCode = customEntityDefinitionCode; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String customEntityModelType) { CustomEntityModelType = customEntityModelType; }
    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean isArchived) { IsArchived = isArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { UpdateDate = updateDate; }
    public Set<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(Set<PageTemplateRegion> pageTemplateRegions) { PageTemplateRegions = pageTemplateRegions; }
    public Set<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Set<PageVersion> pageVersions) { PageVersions = pageVersions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"PageTemplateRegion\"", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"PageTemplateRegionId\"")
    private int PageTemplateRegionId;

    @Column(name = "\"PageTemplateId\"")
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageTemplateId\"", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "\"Name\"")
    private String Name = "";

    @Column(name = "\"IsCustomEntityRegion\"")
    private boolean IsCustomEntityRegion;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"UpdateDate\"")
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplateRegion", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { PageTemplateRegionId = pageTemplateRegionId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { PageTemplateId = pageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { PageTemplate = pageTemplate; }
    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
    public boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean isCustomEntityRegion) { IsCustomEntityRegion = isCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { UpdateDate = updateDate; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> pageVersionBlocks) { PageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"PageVersion\"", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"PageVersionId\"")
    private int PageVersionId;

    @Column(name = "\"PageId\"")
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageId\"", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "\"PageTemplateId\"")
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageTemplateId\"", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "\"DisplayVersion\"")
    private int DisplayVersion;

    @Column(name = "\"Title\"")
    private String Title = "";

    @Column(name = "\"MetaDescription\"")
    private String MetaDescription;

    @Column(name = "\"WorkFlowStatusId\"")
    private int WorkFlowStatusId;

    @Column(name = "\"ExcludeFromSitemap\"")
    private boolean ExcludeFromSitemap;

    @Column(name = "\"OpenGraphTitle\"")
    private String OpenGraphTitle;

    @Column(name = "\"OpenGraphDescription\"")
    private String OpenGraphDescription;

    @Column(name = "\"OpenGraphImageId\"")
    private Integer OpenGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"OpenGraphImageId\"", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageVersion", fetch = FetchType.LAZY)
    private Set<PagePublishStatusQuery> PagePublishStatusQueries = new HashSet<>();

    @OneToMany(mappedBy = "PageVersion", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int pageVersionId) { PageVersionId = pageVersionId; }
    public int getPageId() { return PageId; }
    public void setPageId(int pageId) { PageId = pageId; }
    public Page getPage() { return Page; }
    public void setPage(Page page) { Page = page; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { PageTemplateId = pageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate pageTemplate) { PageTemplate = pageTemplate; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int displayVersion) { DisplayVersion = displayVersion; }
    public String getTitle() { return Title; }
    public void setTitle(String title) { Title = title; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String metaDescription) { MetaDescription = metaDescription; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int workFlowStatusId) { WorkFlowStatusId = workFlowStatusId; }
    public boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean excludeFromSitemap) { ExcludeFromSitemap = excludeFromSitemap; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String openGraphTitle) { OpenGraphTitle = openGraphTitle; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String openGraphDescription) { OpenGraphDescription = openGraphDescription; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer openGraphImageId) { OpenGraphImageId = openGraphImageId; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset openGraphImageAsset) { OpenGraphImageAsset = openGraphImageAsset; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> pagePublishStatusQueries) { PagePublishStatusQueries = pagePublishStatusQueries; }
    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> pageVersionBlocks) { PageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"PageVersionBlock\"", schema = "{{schema}}")
public class PageVersionBlock {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"PageVersionBlockId\"")
    private int PageVersionBlockId;

    @Column(name = "\"PageVersionId\"")
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageVersionId\"", insertable = false, updatable = false)
    private PageVersion PageVersion;

    @Column(name = "\"PageTemplateRegionId\"")
    private int PageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageTemplateRegionId\"", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    @Column(name = "\"PageBlockTypeId\"")
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageBlockTypeId\"", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "\"SerializedData\"")
    private String SerializedData = "";

    @Column(name = "\"Ordering\"")
    private int Ordering;

    @Column(name = "\"PageBlockTypeTemplateId\"")
    private Integer PageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PageBlockTypeTemplateId\"", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "\"UpdateDate\"")
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int pageVersionBlockId) { PageVersionBlockId = pageVersionBlockId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int pageVersionId) { PageVersionId = pageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion pageVersion) { PageVersion = pageVersion; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { PageTemplateRegionId = pageTemplateRegionId; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion pageTemplateRegion) { PageTemplateRegion = pageTemplateRegion; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { PageBlockTypeId = pageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType pageBlockType) { PageBlockType = pageBlockType; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String serializedData) { SerializedData = serializedData; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int ordering) { Ordering = ordering; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { PageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate pageBlockTypeTemplate) { PageBlockTypeTemplate = pageBlockTypeTemplate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { UpdateDate = updateDate; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"Permission\"", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"PermissionId\"")
    private int PermissionId;

    @Column(name = "\"EntityDefinitionCode\"")
    private String EntityDefinitionCode;

    @Column(name = "\"PermissionCode\"")
    private String PermissionCode = "";

    @OneToMany(mappedBy = "Permission", fetch = FetchType.LAZY)
    private Set<RolePermission> RolePermissions = new HashSet<>();

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int permissionId) { PermissionId = permissionId; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String entityDefinitionCode) { EntityDefinitionCode = entityDefinitionCode; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String permissionCode) { PermissionCode = permissionCode; }
    public Set<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(Set<RolePermission> rolePermissions) { RolePermissions = rolePermissions; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"Role\"", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"RoleId\"")
    private int RoleId;

    @Column(name = "\"Title\"")
    private String Title = "";

    @Column(name = "\"RoleCode\"")
    private String RoleCode;

    @Column(name = "\"UserAreaCode\"")
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"UserAreaCode\"", insertable = false, updatable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private Set<RolePermission> RolePermissions = new HashSet<>();

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private Set<PageAccessRule> PageAccessRules = new HashSet<>();

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private Set<PageDirectoryAccessRule> PageDirectoryAccessRules = new HashSet<>();

    public int getRoleId() { return RoleId; }
    public void setRoleId(int roleId) { RoleId = roleId; }
    public String getTitle() { return Title; }
    public void setTitle(String title) { Title = title; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String roleCode) { RoleCode = roleCode; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String userAreaCode) { UserAreaCode = userAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea userArea) { UserArea = userArea; }
    public Set<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(Set<RolePermission> rolePermissions) { RolePermissions = rolePermissions; }
    public Set<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(Set<PageAccessRule> pageAccessRules) { PageAccessRules = pageAccessRules; }
    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> pageDirectoryAccessRules) { PageDirectoryAccessRules = pageDirectoryAccessRules; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "\"RolePermission\"", schema = "{{schema}}")
@IdClass(RolePermission.Id.class)
public class RolePermission {
    @Id
    @Column(name = "\"RoleId\"")
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"RoleId\"", insertable = false, updatable = false)
    private Role Role;

    @Id
    @Column(name = "\"PermissionId\"")
    private int PermissionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"PermissionId\"", insertable = false, updatable = false)
    private Permission Permission;

    public static class Id implements Serializable {
        public int RoleId;
        public int PermissionId;

        public Id() { }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof Id other)) return false;
            return RoleId == other.RoleId && PermissionId == other.PermissionId;
        }

        @Override
        public int hashCode() {
            return Objects.hash(RoleId, PermissionId);
        }
    }

    public int getRoleId() { return RoleId; }
    public void setRoleId(int roleId) { RoleId = roleId; }
    public Role getRole() { return Role; }
    public void setRole(Role role) { Role = role; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int permissionId) { PermissionId = permissionId; }
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission permission) { Permission = permission; }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "\"Tag\"", schema = "{{schema}}")
public class Tag {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "\"TagId\"")
    private int TagId;

    @Column(name = "\"TagText\"")
    private String TagText = "";

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; }
    public void setTagId(int tagId) { TagId = tagId; }
    public String getTagText() { return TagText; }
    public void setTagText(String tagText) { TagText = tagText; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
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
    @Column(name = "\"UserId\"")
    private int UserId;

    @Column(name = "\"FirstName\"")
    private String FirstName;

    @Column(name = "\"LastName\"")
    private String LastName;

    @Column(name = "\"DisplayName\"")
    private String DisplayName;

    @Column(name = "\"Email\"")
    private String Email;

    @Column(name = "\"UniqueEmail\"")
    private String UniqueEmail;

    @Column(name = "\"Username\"")
    private String Username = "";

    @Column(name = "\"UniqueUsername\"")
    private String UniqueUsername = "";

    @Column(name = "\"EmailDomainId\"")
    private Integer EmailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"EmailDomainId\"", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    @Column(name = "\"Password\"")
    private String Password;

    @Column(name = "\"PasswordHashVersion\"")
    private Integer PasswordHashVersion;

    @Column(name = "\"SecurityStamp\"")
    private String SecurityStamp = "";

    @Column(name = "\"DeletedDate\"")
    private LocalDateTime DeletedDate;

    @Column(name = "\"DeactivatedDate\"")
    private LocalDateTime DeactivatedDate;

    @Column(name = "\"LastPasswordChangeDate\"")
    private LocalDateTime LastPasswordChangeDate;

    @Column(name = "\"LastSignInDate\"")
    private LocalDateTime LastSignInDate;

    @Column(name = "\"PreviousSignInDate\"")
    private LocalDateTime PreviousSignInDate;

    @Column(name = "\"RequirePasswordChange\"")
    private boolean RequirePasswordChange;

    @Column(name = "\"RoleId\"")
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"RoleId\"", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "\"UserAreaCode\"")
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"UserAreaCode\"", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "\"IsSystemAccount\"")
    private boolean IsSystemAccount;

    @Column(name = "\"AccountVerifiedDate\"")
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "\"CreateDate\"")
    private LocalDateTime CreateDate;

    @Column(name = "\"CreatorId\"")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "\"CreatorId\"", insertable = false, updatable = false)
    private User Creator;

    public int getUserId() { return UserId; }
    public void setUserId(int userId) { UserId = userId; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String firstName) { FirstName = firstName; }
    public String getLastName() { return LastName; }
    public void setLastName(String lastName) { LastName = lastName; }
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String displayName) { DisplayName = displayName; }
    public String getEmail() { return Email; }
    public void setEmail(String email) { Email = email; }
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String uniqueEmail) { UniqueEmail = uniqueEmail; }
    public String getUsername() { return Username; }
    public void setUsername(String username) { Username = username; }
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String uniqueUsername) { UniqueUsername = uniqueUsername; }
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer emailDomainId) { EmailDomainId = emailDomainId; }
    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain emailDomain) { EmailDomain = emailDomain; }
    public String getPassword() { return Password; }
    public void setPassword(String password) { Password = password; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer passwordHashVersion) { PasswordHashVersion = passwordHashVersion; }
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String securityStamp) { SecurityStamp = securityStamp; }
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime deletedDate) { DeletedDate = deletedDate; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime deactivatedDate) { DeactivatedDate = deactivatedDate; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime lastPasswordChangeDate) { LastPasswordChangeDate = lastPasswordChangeDate; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime lastSignInDate) { LastSignInDate = lastSignInDate; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime previousSignInDate) { PreviousSignInDate = previousSignInDate; }
    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean requirePasswordChange) { RequirePasswordChange = requirePasswordChange; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int roleId) { RoleId = roleId; }
    public Role getRole() { return Role; }
    public void setRole(Role role) { Role = role; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String userAreaCode) { UserAreaCode = userAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea userArea) { UserArea = userArea; }
    public boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(boolean isSystemAccount) { IsSystemAccount = isSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime accountVerifiedDate) { AccountVerifiedDate = accountVerifiedDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime createDate) { CreateDate = createDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer creatorId) { CreatorId = creatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User creator) { Creator = creator; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "\"UserArea\"", schema = "{{schema}}")
public class UserArea {
    @Id
    @Column(name = "\"UserAreaCode\"")
    private String UserAreaCode = "";

    @Column(name = "\"Name\"")
    private String Name = "";

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private Set<User> Users = new HashSet<>();

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private Set<PageAccessRule> PageAccessRules = new HashSet<>();

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private Set<PageDirectoryAccessRule> PageDirectoryAccessRules = new HashSet<>();

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String userAreaCode) { UserAreaCode = userAreaCode; }
    public String getName() { return Name; }
    public void setName(String name) { Name = name; }
    public Set<User> getUsers() { return Users; }
    public void setUsers(Set<User> users) { Users = users; }
    public Set<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(Set<PageAccessRule> pageAccessRules) { PageAccessRules = pageAccessRules; }
    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> pageDirectoryAccessRules) { PageDirectoryAccessRules = pageDirectoryAccessRules; }
}
```

FILE: AuthenticateUserCredentialsQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQuery {
    public static TypedQuery<User> AuthenticateUserCredentialsQuery(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> q = em.createQuery(
            "select u from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername",
            User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("uniqueUsername", uniqueUsername);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: AuthenticateUserCredentialsQuery.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :userAreaCode and u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQuery {
    public static TypedQuery<Locale> GetAllActiveLocalesQuery(EntityManager em) {
        return em.createQuery(
            "select l from Locale l where l.IsActive = true order by l.LocaleName asc",
            Locale.class);
    }
}
```

FILE: GetAllActiveLocalesQuery.jpql | JpqlQuery
```jpql
select l from Locale l where l.IsActive = true order by l.LocaleName asc
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQuery {
    public static TypedQuery<PageBlockType> GetAllPageBlockTypeSummariesQuery(EntityManager em) {
        return em.createQuery(
            "select distinct p from PageBlockType p left join fetch p.PageBlockTemplates where p.IsArchived = false order by p.Name asc",
            PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.jpql | JpqlQuery
```jpql
select distinct p from PageBlockType p left join fetch p.PageBlockTemplates where p.IsArchived = false order by p.Name asc
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQuery {
    public static TypedQuery<PageDirectory> GetAllPageDirectoryRoutesQuery(EntityManager em) {
        return em.createQuery(
            "select distinct d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryLocales",
            PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.jpql | JpqlQuery
```jpql
select distinct d from PageDirectory d left join fetch d.AccessRules left join fetch d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQuery {
    public static Query GetAllPageGroupMicroSummariesQuery(EntityManager em) {
        return em.createQuery(
            "select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName asc");
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.jpql | JpqlQuery
```jpql
select g.GroupName, g.PageGroupId, g.ParentGroupId from PageGroup g order by g.GroupName asc
```

FILE: GetAllPageGroupSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQuery {
    public static Query GetAllPageGroupSummariesQuery(EntityManager em) {
        return em.createQuery(
            "select g, c, size(g.PageGroupItems) from PageGroup g join g.Creator c order by g.GroupName asc");
    }
}
```

FILE: GetAllPageGroupSummariesQuery.jpql | JpqlQuery
```jpql
select g, c, size(g.PageGroupItems) from PageGroup g join g.Creator c order by g.GroupName asc
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQuery {
    public static TypedQuery<PageTemplate> GetAllPageTemplateMicroSummariesQuery(EntityManager em) {
        return em.createQuery(
            "select p from PageTemplate p where p.IsArchived = false order by p.FileName asc",
            PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.jpql | JpqlQuery
```jpql
select p from PageTemplate p where p.IsArchived = false order by p.FileName asc
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_Page.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQuery_Page {
    public static TypedQuery<Page> GetPageAccessRuleSetDetailsByPageIdQuery_Page(EntityManager em, int pageId) {
        TypedQuery<Page> q = em.createQuery(
            "select distinct p from Page p left join fetch p.AccessRules where p.PageId = :pageId",
            Page.class);
        q.setParameter("pageId", pageId);
        return q;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_Page.jpql | JpqlQuery
```jpql
select distinct p from Page p left join fetch p.AccessRules where p.PageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_InheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQuery_InheritedRules {
    public static TypedQuery<PageDirectoryClosure> GetPageAccessRuleSetDetailsByPageIdQuery_InheritedRules(EntityManager em, int descendantPageDirectoryId) {
        TypedQuery<PageDirectoryClosure> q = em.createQuery(
            "select distinct c from PageDirectoryClosure c left join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :descendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc",
            PageDirectoryClosure.class);
        q.setParameter("descendantPageDirectoryId", descendantPageDirectoryId);
        return q;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_InheritedRules.jpql | JpqlQuery
```jpql
select distinct c from PageDirectoryClosure c left join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :descendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetPageDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQuery {
    public static TypedQuery<PageVersion> GetPageDetailsByIdQuery(EntityManager em, int id) {
        TypedQuery<PageVersion> q = em.createQuery(
            "select v from PageVersion v left join fetch v.Creator left join fetch v.PageTemplate left join fetch v.Page p left join fetch p.Creator left join fetch p.PageTags pt left join fetch pt.Tag left join fetch v.OpenGraphImageAsset oi left join fetch oi.Creator where v.PageTemplate.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, case when v.WorkFlowStatusId = 2 then 1 else 0 end desc, v.CreateDate desc",
            PageVersion.class);
        q.setParameter("id", id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageDetailsByIdQuery.jpql | JpqlQuery
```jpql
select v from PageVersion v left join fetch v.Creator left join fetch v.PageTemplate left join fetch v.Page p left join fetch p.Creator left join fetch p.PageTags pt left join fetch pt.Tag left join fetch v.OpenGraphImageAsset oi left join fetch oi.Creator where v.PageTemplate.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, case when v.WorkFlowStatusId = 2 then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_Directory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_Directory {
    public static TypedQuery<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_Directory(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectory> q = em.createQuery(
            "select distinct d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :pageDirectoryId",
            PageDirectory.class);
        q.setParameter("pageDirectoryId", pageDirectoryId);
        return q;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_Directory.jpql | JpqlQuery
```jpql
select distinct d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_InheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_InheritedRules {
    public static TypedQuery<PageDirectoryClosure> GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_InheritedRules(EntityManager em, int descendantPageDirectoryId) {
        TypedQuery<PageDirectoryClosure> q = em.createQuery(
            "select distinct c from PageDirectoryClosure c left join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :descendantPageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc",
            PageDirectoryClosure.class);
        q.setParameter("descendantPageDirectoryId", descendantPageDirectoryId);
        return q;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_InheritedRules.jpql | JpqlQuery
```jpql
select distinct c from PageDirectoryClosure c left join fetch c.AncestorPageDirectory a left join fetch a.AccessRules left join fetch a.PageDirectoryPath where c.DescendantPageDirectoryId = :descendantPageDirectoryId and c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId and exists (select r from PageDirectoryAccessRule r where r.PageDirectoryId = c.AncestorPageDirectoryId) order by c.Distance desc
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQuery {
    public static Query GetPageDirectoryEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageDirectoryIds) {
        Query q = em.createQuery(
            "select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in :pageDirectoryIds");
        q.setParameter("pageDirectoryIds", pageDirectoryIds);
        return q;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```jpql
select d.PageDirectoryId, coalesce(d.Name, d.UrlPath) from PageDirectory d where d.PageDirectoryId in :pageDirectoryIds
```

FILE: GetPageDirectoryTreeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQuery {
    public static Query GetPageDirectoryTreeQuery(EntityManager em) {
        return em.createQuery(
            "select c, d, size(d.Pages) from PageDirectory d join d.Creator c");
    }
}
```

FILE: GetPageDirectoryTreeQuery.jpql | JpqlQuery
```jpql
select c, d, size(d.Pages) from PageDirectory d join d.Creator c
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQuery {
    public static TypedQuery<PageVersionBlock> GetPageRegionDetailsByPageVersionIdQuery(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> q = em.createQuery(
            "select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId",
            PageVersionBlock.class);
        q.setParameter("pageVersionId", pageVersionId);
        return q;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQuery_QueryPage.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQuery_QueryPage {
    public static TypedQuery<PageVersion> GetPageRenderDetailsByIdQuery_QueryPage(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> q = em.createQuery(
            "select distinct v from PageVersion v left join fetch v.Page left join fetch v.OpenGraphImageAsset left join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId",
            PageVersion.class);
        q.setParameter("pageId", pageId);
        q.setParameter("pageVersionId", pageVersionId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageRenderDetailsByIdQuery_QueryPage.jpql | JpqlQuery
```jpql
select distinct v from PageVersion v left join fetch v.Page left join fetch v.OpenGraphImageAsset left join fetch v.PageTemplate t left join fetch t.PageTemplateRegions where t.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQuery_GetPageBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQuery_GetPageBlocks {
    public static TypedQuery<PageVersionBlock> GetPageRenderDetailsByIdQuery_GetPageBlocks(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> q = em.createQuery(
            "select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId",
            PageVersionBlock.class);
        q.setParameter("pageVersionId", pageVersionId);
        return q;
    }
}
```

FILE: GetPageRenderDetailsByIdQuery_GetPageBlocks.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangeQuery {
    public static TypedQuery<PageVersionBlock> GetPageRenderDetailsByIdRangeQuery(EntityManager em, Collection<Integer> versionIds) {
        TypedQuery<PageVersionBlock> q = em.createQuery(
            "select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId in :versionIds",
            PageVersionBlock.class);
        q.setParameter("versionIds", versionIds);
        return q;
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.jpql | JpqlQuery
```jpql
select b from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId in :versionIds
```

FILE: GetPageRenderSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQuery {
    public static TypedQuery<PageVersion> GetPageRenderSummaryByIdQuery(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> q = em.createQuery(
            "select v from PageVersion v left join fetch v.OpenGraphImageAsset join v.PageTemplate t where t.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId",
            PageVersion.class);
        q.setParameter("pageId", pageId);
        q.setParameter("pageVersionId", pageVersionId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.jpql | JpqlQuery
```jpql
select v from PageVersion v left join fetch v.OpenGraphImageAsset join v.PageTemplate t where t.IsArchived = false and v.PageId = :pageId and v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQuery_GetPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQuery_GetPages {
    public static TypedQuery<Page> GetPageRouteLookupQuery_GetPages(EntityManager em) {
        return em.createQuery(
            "select distinct p from Page p left join fetch p.AccessRules",
            Page.class);
    }
}
```

FILE: GetPageRouteLookupQuery_GetPages.jpql | JpqlQuery
```jpql
select distinct p from Page p left join fetch p.AccessRules
```

FILE: GetPageRouteLookupQuery_GetPageVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQuery_GetPageVersions {
    public static Query GetPageRouteLookupQuery_GetPageVersions(EntityManager em) {
        return em.createQuery(
            "select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v join v.PageTemplate t where t.IsArchived = false");
    }
}
```

FILE: GetPageRouteLookupQuery_GetPageVersions.jpql | JpqlQuery
```jpql
select v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId from PageVersion v join v.PageTemplate t where t.IsArchived = false
```

FILE: GetPageRouteLookupQuery_GetPageTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQuery_GetPageTemplates {
    public static Query GetPageRouteLookupQuery_GetPageTemplates(EntityManager em) {
        return em.createQuery(
            "select t.PageTemplateId, case when (select count(r) from PageTemplateRegion r where r.PageTemplate = t and r.IsCustomEntityRegion = false) > 0 then true else false end, case when (select count(r) from PageTemplateRegion r where r.PageTemplate = t and r.IsCustomEntityRegion = true) > 0 then true else false end from PageTemplate t where t.IsArchived = false");
    }
}
```

FILE: GetPageRouteLookupQuery_GetPageTemplates.jpql | JpqlQuery
```jpql
select t.PageTemplateId, case when (select count(r) from PageTemplateRegion r where r.PageTemplate = t and r.IsCustomEntityRegion = false) > 0 then true else false end, case when (select count(r) from PageTemplateRegion r where r.PageTemplate = t and r.IsCustomEntityRegion = true) > 0 then true else false end from PageTemplate t where t.IsArchived = false
```

FILE: GetPageRouteLookupQuery_GetAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQuery_GetAccessRules {
    public static TypedQuery<PageAccessRule> GetPageRouteLookupQuery_GetAccessRules(EntityManager em) {
        return em.createQuery(
            "select r from PageAccessRule r order by r.UserAreaCode asc, r.RoleId asc",
            PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupQuery_GetAccessRules.jpql | JpqlQuery
```jpql
select r from PageAccessRule r order by r.UserAreaCode asc, r.RoleId asc
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRangeQuery {
    public static TypedQuery<Page> GetPageSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageIds) {
        TypedQuery<Page> q = em.createQuery(
            "select distinct pg from PagePublishStatusQuery p join fetch p.Page pg left join fetch pg.Creator join p.PageVersion pv join pv.PageTemplate pt where p.PublishStatusQueryId = 2 and pt.IsArchived = false and p.PageId in :pageIds",
            Page.class);
        q.setParameter("pageIds", pageIds);
        return q;
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.jpql | JpqlQuery
```jpql
select distinct pg from PagePublishStatusQuery p join fetch p.Page pg left join fetch pg.Creator join p.PageVersion pv join pv.PageTemplate pt where p.PublishStatusQueryId = 2 and pt.IsArchived = false and p.PageId in :pageIds
```

FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQuery {
    public static TypedQuery<PageTemplate> GetPageTemplateDetailsByIdQuery(EntityManager em, int pageTemplateId) {
        TypedQuery<PageTemplate> q = em.createQuery(
            "select distinct t from PageTemplate t left join fetch t.PageTemplateRegions where t.PageTemplateId = :pageTemplateId",
            PageTemplate.class);
        q.setParameter("pageTemplateId", pageTemplateId);
        return q;
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.jpql | JpqlQuery
```jpql
select distinct t from PageTemplate t left join fetch t.PageTemplateRegions where t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery {
    public static Query GetPageVersionBlockEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        Query q = em.createQuery(
            "select b.PageVersionBlockId, v.PageId, v.Title, case when size(v.PagePublishStatusQueries) = 0 then true else false end from PageVersionBlock b join b.PageVersion v where b.PageBlockType.IsArchived = false and b.PageVersionBlockId in :pageVersionBlockIds");
        q.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return q;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```jpql
select b.PageVersionBlockId, v.PageId, v.Title, case when size(v.PagePublishStatusQueries) = 0 then true else false end from PageVersionBlock b join b.PageVersion v where b.PageBlockType.IsArchived = false and b.PageVersionBlockId in :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_QueryBlock.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQuery_QueryBlock {
    public static Query GetPageVersionBlockRenderDetailsByIdQuery_QueryBlock(EntityManager em, int pageVersionBlockId) {
        Query q = em.createQuery(
            "select b, b.PageBlockType.FileName from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId");
        q.setParameter("pageVersionBlockId", pageVersionBlockId);
        return q;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_QueryBlock.jpql | JpqlQuery
```jpql
select b, b.PageBlockType.FileName from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds {
    public static Query GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds(EntityManager em, int pageVersionId, int pageTemplateRegionId) {
        Query q = em.createQuery(
            "select b.PageVersionBlockId from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId and b.PageTemplateRegionId = :pageTemplateRegionId order by b.Ordering asc");
        q.setParameter("pageVersionId", pageVersionId);
        q.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return q;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds.jpql | JpqlQuery
```jpql
select b.PageVersionBlockId from PageVersionBlock b where b.PageBlockType.IsArchived = false and b.PageVersionId = :pageVersionId and b.PageTemplateRegionId = :pageTemplateRegionId order by b.Ordering asc
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRangeQuery {
    public static Query GetPageVersionEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> pageVersionIds) {
        Query q = em.createQuery(
            "select v.PageVersionId, v.PageId, v.Title, case when size(v.PagePublishStatusQueries) = 0 then true else false end from PageVersion v where v.PageVersionId in :pageVersionIds");
        q.setParameter("pageVersionIds", pageVersionIds);
        return q;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```jpql
select v.PageVersionId, v.PageId, v.Title, case when size(v.PagePublishStatusQueries) = 0 then true else false end from PageVersion v where v.PageVersionId in :pageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQuery {
    public static TypedQuery<PageVersion> GetPageVersionSummariesByPageIdQuery(EntityManager em, int id) {
        TypedQuery<PageVersion> q = em.createQuery(
            "select v from PageVersion v left join fetch v.Creator left join fetch v.PageTemplate t left join fetch v.OpenGraphImageAsset where t.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc",
            PageVersion.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.jpql | JpqlQuery
```jpql
select v from PageVersion v left join fetch v.Creator left join fetch v.PageTemplate t left join fetch v.OpenGraphImageAsset where t.IsArchived = false and v.PageId = :id order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc, v.CreateDate desc
```

FILE: GetRoleDetailsByRoleCodeQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleDetailsByRoleCodeQuery {
    public static Query GetRoleDetailsByRoleCodeQuery(EntityManager em) {
        return em.createQuery(
            "select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null");
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.jpql | JpqlQuery
```jpql
select r.RoleCode, r.RoleId from Role r where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQuery {
    public static Query GetUpdateCurrentUserCommandByIdQuery(EntityManager em, int userId) {
        Query q = em.createQuery(
            "select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId");
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.jpql | JpqlQuery
```jpql
select u.Email, u.FirstName, u.LastName from User u where u.IsSystemAccount = false and u.DeletedDate is null and u.DeactivatedDate is null and u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQuery {
    public static TypedQuery<Page> GetUpdatePageAccessRuleSetCommandByIdQuery(EntityManager em, int id) {
        TypedQuery<Page> q = em.createQuery(
            "select distinct p from Page p left join fetch p.AccessRules where p.PageId = :id",
            Page.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```jpql
select distinct p from Page p left join fetch p.AccessRules where p.PageId = :id
```

FILE: GetUpdatePageCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQuery {
    public static TypedQuery<Page> GetUpdatePageCommandByIdQuery(EntityManager em, int id) {
        TypedQuery<Page> q = em.createQuery(
            "select distinct p from Page p left join fetch p.PageTags pt left join fetch pt.Tag where p.PageId = :id",
            Page.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.jpql | JpqlQuery
```jpql
select distinct p from Page p left join fetch p.PageTags pt left join fetch pt.Tag where p.PageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery {
    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery(EntityManager em, int id) {
        TypedQuery<PageDirectory> q = em.createQuery(
            "select distinct d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :id",
            PageDirectory.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```jpql
select distinct d from PageDirectory d left join fetch d.AccessRules where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQuery {
    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryCommandByIdQuery(EntityManager em, int id) {
        TypedQuery<PageDirectory> q = em.createQuery(
            "select d from PageDirectory d where d.PageDirectoryId = :id",
            PageDirectory.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.jpql | JpqlQuery
```jpql
select d from PageDirectory d where d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQuery {
    public static Query GetUpdatePageDraftVersionCommandByIdQuery(EntityManager em, int id) {
        Query q = em.createQuery(
            "select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, case when v.ExcludeFromSitemap = false then true else false end, v.Title from PageVersion v join v.PageTemplate t where t.IsArchived = false and v.PageId = :id and v.WorkFlowStatusId = 1");
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.jpql | JpqlQuery
```jpql
select v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, case when v.ExcludeFromSitemap = false then true else false end, v.Title from PageVersion v join v.PageTemplate t where t.IsArchived = false and v.PageId = :id and v.WorkFlowStatusId = 1
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQuery {
    public static Query GetUpdatePageVersionBlockCommandByIdQuery(EntityManager em, int id) {
        Query q = em.createQuery(
            "select b, b.PageBlockType.FileName from PageVersionBlock b where b.PageVersionBlockId = :id");
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.jpql | JpqlQuery
```jpql
select b, b.PageBlockType.FileName from PageVersionBlock b where b.PageVersionBlockId = :id
```

FILE: GetUpdateUserCommandByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQuery {
    public static TypedQuery<User> GetUpdateUserCommandByIdQuery(EntityManager em, int id) {
        TypedQuery<User> q = em.createQuery(
            "select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :id",
            User.class);
        q.setParameter("id", id);
        return q;
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.jpql | JpqlQuery
```jpql
select u from User u where u.DeletedDate is null and u.IsSystemAccount = false and u.UserId = :id
```

FILE: GetUserDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQuery {
    public static TypedQuery<User> GetUserDetailsByIdQuery(EntityManager em, int userId) {
        TypedQuery<User> q = em.createQuery(
            "select u from User u left join fetch u.Creator left join fetch u.Role where u.UserId = :userId",
            User.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: GetUserDetailsByIdQuery.jpql | JpqlQuery
```jpql
select u from User u left join fetch u.Creator left join fetch u.Role where u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQuery {
    public static TypedQuery<User> GetUserMicroSummaryByEmailQuery(EntityManager em, String userAreaCode, String email) {
        TypedQuery<User> q = em.createQuery(
            "select u from User u where u.UserAreaCode = :userAreaCode and u.Email = :email",
            User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("email", email);
        return q;
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :userAreaCode and u.Email = :email
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQuery {
    public static TypedQuery<User> GetUserMicroSummaryByIdQuery(EntityManager em, int userId) {
        TypedQuery<User> q = em.createQuery(
            "select u from User u where u.UserId = :userId",
            User.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.jpql | JpqlQuery
```jpql
select u from User u where u.UserId = :userId
```

FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQuery {
    public static TypedQuery<User> GetUserMicroSummaryByUsernameQuery(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> q = em.createQuery(
            "select u from User u where u.UserAreaCode = :userAreaCode and u.UniqueUsername = :uniqueUsername",
            User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("uniqueUsername", uniqueUsername);
        return q;
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.jpql | JpqlQuery
```jpql
select u from User u where u.UserAreaCode = :userAreaCode and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQuery {
    public static TypedQuery<User> GetUserSummaryByIdQuery(EntityManager em, int userId) {
        TypedQuery<User> q = em.createQuery(
            "select u from User u left join fetch u.Role left join fetch u.Creator where u.UserId = :userId",
            User.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: GetUserSummaryByIdQuery.jpql | JpqlQuery
```jpql
select u from User u left join fetch u.Role left join fetch u.Creator where u.UserId = :userId
```

FILE: ValidateUserAccountVerificationByEmailQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQuery {
    public static Query ValidateUserAccountVerificationByEmailQuery(EntityManager em, int userId) {
        Query q = em.createQuery(
            "select u.Email from User u where u.UserId = :userId");
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.jpql | JpqlQuery
```jpql
select u.Email from User u where u.UserId = :userId
```

REPORT:
```json
{
  "model": "OpenAI GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input C# namespace Cofoundry.Domain.Data was replaced with the required Java package Shop, as instructed.",
    "The input mapping files were folded into the corresponding Hibernate entity annotations; mapping-helper classes and DbContext plumbing have no separate Java counterpart.",
    "All database identifiers are double-quoted in Hibernate annotations so that Hibernate's default physical naming strategy does not change the existing PascalCase SQL Server table and column names.",
    "Composite primary keys use nested static @IdClass classes; collection navigations are mapped as Sets.",
    "Numeric enum constants not defined in the input were taken as WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 2, and PublishStatusQuery.Latest = 2.",
    "Only executable LINQ-to-SQL expressions were translated; commented-out query code and queries that call application-level query executors without showing their database expression were not translated.",
    "Each directly visible DbContext query was emitted as a separate query file. Handler query names were used where unique; an underscore plus the source helper name was used for handlers containing multiple direct queries.",
    "Query-object properties used by a LINQ query were exposed as method parameters named after the corresponding source property or local variable, and collection parameters use java.util.Collection<Integer>.",
    "Projection queries return jakarta.persistence.Query and select the database-derived columns in source order; application-only constant fields and in-memory DTO mapping are not part of the database query.",
    "Pagination applied outside the visible LINQ expression by ToPagedResultAsync was not added because the paging properties and extension implementation are not present in the input.",
    "DateTime values were mapped as java.time.LocalDateTime because the SQL Server columns are datetime2 values without an offset; UTC conversion remains an application concern."
  ]
}
```