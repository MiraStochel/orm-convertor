FILE: CofoundryDbContext.java | JavaEntity
```java
package Shop;

import java.util.List;

/**
 * Translation of CofoundryDbContext.cs.
 *
 * Hibernate ORM has no DbContext; the two things the C# context carries are the
 * default schema applied to every table and the set of mapped entity types
 * (the DbSet properties). Both are expressed here as plain constants - the class
 * is deliberately not annotated so that the persistence unit, which is built
 * from the @Entity classes only, ignores it.
 */
public class CofoundryDbContext {

    /** DbConstants.CofoundrySchema of the input. */
    public static final String COFOUNDRIY_SCHEMA = "{{schema}}";

    /** The DbSet properties of the input. */
    public static final List<Class<?>> ENTITY_TYPES = List.of(
            EmailDomain.class,
            ImageAssetGroupItem.class,
            ImageAssetGroup.class,
            ImageAsset.class,
            ImageAssetTag.class,
            PageTemplate.class,
            PageTemplateRegion.class,
            Locale.class,
            Page.class,
            PageAccessRule.class,
            PageDirectory.class,
            PageDirectoryPath.class,
            PageDirectoryClosure.class,
            PageDirectoryAccessRule.class,
            PageDirectoryLocale.class,
            PageBlockTypeTemplate.class,
            PageBlockType.class,
            PageGroupItem.class,
            PageGroup.class,
            PageTag.class,
            PageVersion.class,
            PageVersionBlock.class,
            PagePublishStatusQuery.class,
            Permission.class,
            Role.class,
            RolePermission.class,
            Tag.class,
            User.class,
            UserArea.class);

    private CofoundryDbContext() {
    }
}
```

FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/** A domain used as part of an email address. */
@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @Column(name = "Name", nullable = false, length = 255)
    private String Name;

    @Column(name = "NameHash")
    private byte[] NameHash;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain", fetch = FetchType.LAZY)
    private List<User> Users = new ArrayList<>();

    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] NameHash) { this.NameHash = NameHash; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> Users) { this.Users = Users; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/** Represents an image file that has been uploaded to the CMS. */
@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @Column(name = "FileName", nullable = false, length = 130)
    private String FileName;

    @Column(name = "FileNameOnDisk", nullable = false, length = 50)
    private String FileNameOnDisk;

    @Column(name = "FileExtension", nullable = false, length = 30)
    private String FileExtension;

    /** IsCharType(6) in the input: a fixed length char(6) column. */
    @Column(name = "VerificationToken", nullable = false, length = 6, columnDefinition = "char(6)")
    private String VerificationToken;

    /** Renamed column in the input: HasColumnName("ImageCropAnchorLocationId"). */
    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(name = "Title", nullable = false, length = 130)
    private String Title;

    @Column(name = "FileSizeInBytes")
    private Long FileSizeInBytes;

    @Column(name = "FileUpdateDate")
    private LocalDateTime FileUpdateDate;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @Column(name = "UpdaterId")
    private Integer UpdaterId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;

    @OneToMany(mappedBy = "ImageAsset", fetch = FetchType.LAZY)
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ImageAsset", fetch = FetchType.LAZY)
    private List<ImageAssetTag> ImageAssetTags = new ArrayList<>();

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String FileNameOnDisk) { this.FileNameOnDisk = FileNameOnDisk; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String FileExtension) { this.FileExtension = FileExtension; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String VerificationToken) { this.VerificationToken = VerificationToken; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) { this.DefaultAnchorLocation = DefaultAnchorLocation; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public Long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(Long FileSizeInBytes) { this.FileSizeInBytes = FileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime FileUpdateDate) { this.FileUpdateDate = FileUpdateDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public Integer getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(Integer UpdaterId) { this.UpdaterId = UpdaterId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public User getUpdater() { return Updater; }
    public void setUpdater(User Updater) { this.Updater = Updater; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> ImageAssetGroupItems) { this.ImageAssetGroupItems = ImageAssetGroupItems; }
    public List<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(List<ImageAssetTag> ImageAssetTags) { this.ImageAssetTags = ImageAssetTags; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Deprecated
@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId")
    private Integer ImageAssetGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName;

    @Column(name = "ParentImageAssetGroupId")
    private Integer ParentImageAssetGroupId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "ImageAssetGroup", fetch = FetchType.LAZY)
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentImageAssetGroup", fetch = FetchType.LAZY)
    private List<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

    public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(Integer ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer ParentImageAssetGroupId) { this.ParentImageAssetGroupId = ParentImageAssetGroupId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup ParentImageAssetGroup) { this.ParentImageAssetGroup = ParentImageAssetGroup; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> ImageAssetGroupItems) { this.ImageAssetGroupItems = ImageAssetGroupItems; }
    public List<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> ChildImageAssetGroups) { this.ChildImageAssetGroups = ChildImageAssetGroups; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Deprecated
@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {

    @Id
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @Id
    @Column(name = "ImageAssetGroupId")
    private Integer ImageAssetGroupId;

    @Column(name = "Ordering")
    private Integer Ordering;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public static class ImageAssetGroupItemId implements Serializable {
        private Integer ImageAssetId;
        private Integer ImageAssetGroupId;

        public ImageAssetGroupItemId() {
        }

        public ImageAssetGroupItemId(Integer ImageAssetId, Integer ImageAssetGroupId) {
            this.ImageAssetId = ImageAssetId;
            this.ImageAssetGroupId = ImageAssetGroupId;
        }

        public Integer getImageAssetId() { return ImageAssetId; }
        public void setImageAssetId(Integer ImageAssetId) { this.ImageAssetId = ImageAssetId; }
        public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
        public void setImageAssetGroupId(Integer ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof ImageAssetGroupItemId other)) return false;
            return Objects.equals(ImageAssetId, other.ImageAssetId)
                    && Objects.equals(ImageAssetGroupId, other.ImageAssetGroupId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ImageAssetId, ImageAssetGroupId);
        }
    }

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(Integer ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public Integer getOrdering() { return Ordering; }
    public void setOrdering(Integer Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup ImageAssetGroup) { this.ImageAssetGroup = ImageAssetGroup; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.ImageAssetTagId.class)
public class ImageAssetTag {

    @Id
    @Column(name = "ImageAssetId")
    private Integer ImageAssetId;

    @Id
    @Column(name = "TagId")
    private Integer TagId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public static class ImageAssetTagId implements Serializable {
        private Integer ImageAssetId;
        private Integer TagId;

        public ImageAssetTagId() {
        }

        public ImageAssetTagId(Integer ImageAssetId, Integer TagId) {
            this.ImageAssetId = ImageAssetId;
            this.TagId = TagId;
        }

        public Integer getImageAssetId() { return ImageAssetId; }
        public void setImageAssetId(Integer ImageAssetId) { this.ImageAssetId = ImageAssetId; }
        public Integer getTagId() { return TagId; }
        public void setTagId(Integer TagId) { this.TagId = TagId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof ImageAssetTagId other)) return false;
            return Objects.equals(ImageAssetId, other.ImageAssetId)
                    && Objects.equals(TagId, other.TagId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(ImageAssetId, TagId);
        }
    }

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public Integer getTagId() { return TagId; }
    public void setTagId(Integer TagId) { this.TagId = TagId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId")
    private Integer LocaleId;

    @Column(name = "ParentLocaleId")
    private Integer ParentLocaleId;

    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String IETFLanguageTag;

    @Column(name = "LocaleName", nullable = false, length = 64)
    private String LocaleName;

    @Column(name = "IsActive", nullable = false)
    private Boolean IsActive;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;

    @OneToMany(mappedBy = "ParentLocale", fetch = FetchType.LAZY)
    private List<Locale> ChildLocales = new ArrayList<>();

    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer ParentLocaleId) { this.ParentLocaleId = ParentLocaleId; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String LocaleName) { this.LocaleName = LocaleName; }
    public Boolean getIsActive() { return IsActive; }
    public void setIsActive(Boolean IsActive) { this.IsActive = IsActive; }
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale ParentLocale) { this.ParentLocale = ParentLocale; }
    public List<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(List<Locale> ChildLocales) { this.ChildLocales = ChildLocales; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/** Pages represent the dynamically navigable pages of your website. */
@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId")
    private Integer PageId;

    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath;

    @Column(name = "PageTypeId")
    private Integer PageTypeId;

    /** HasMaxLength(6).IsUnicode(false): a varchar(6) column. */
    @Column(name = "CustomEntityDefinitionCode", length = 6, columnDefinition = "varchar(6)")
    private String CustomEntityDefinitionCode;

    /** HasMaxLength(1).IsUnicode(false): a varchar(1) column. */
    @Column(name = "PublishStatusCode", length = 1, columnDefinition = "varchar(1)")
    private String PublishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    @Column(name = "AccessRuleViolationActionId")
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3, columnDefinition = "char(3)")
    private String UserAreaCodeForSignInRedirect;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private List<PageTag> PageTags = new ArrayList<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private List<PageVersion> PageVersions = new ArrayList<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "Page", fetch = FetchType.LAZY)
    private List<PageAccessRule> AccessRules = new ArrayList<>();

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer PageId) { this.PageId = PageId; }
    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public Integer getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(Integer PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String PublishStatusCode) { this.PublishStatusCode = PublishStatusCode; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime PublishDate) { this.PublishDate = PublishDate; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime LastPublishDate) { this.LastPublishDate = LastPublishDate; }
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale Locale) { this.Locale = Locale; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> PageTags) { this.PageTags = PageTags; }
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> PageVersions) { this.PageVersions = PageVersions; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> PagePublishStatusQueries) { this.PagePublishStatusQueries = PagePublishStatusQueries; }
    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> AccessRules) { this.AccessRules = AccessRules; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageAccessRuleId")
    private Integer PageAccessRuleId;

    @Column(name = "PageId")
    private Integer PageId;

    @Column(name = "UserAreaCode", nullable = false, length = 3, columnDefinition = "char(3)")
    private String UserAreaCode;

    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(Integer PageAccessRuleId) { this.PageAccessRuleId = PageAccessRuleId; }
    public Integer getPageId() { return PageId; }
    public void setPageId(Integer PageId) { this.PageId = PageId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/** Page block types represent a type of content that can be inserted into a page. */
@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId")
    private Integer PageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    /** IsNVarCharMaxType(): nvarchar(max). */
    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName;

    @Column(name = "IsArchived", nullable = false)
    private Boolean IsArchived;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType", fetch = FetchType.LAZY)
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    @OneToMany(mappedBy = "PageBlockType", fetch = FetchType.LAZY)
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public Integer getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(Integer PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public Boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(Boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> PageBlockTemplates) { this.PageBlockTemplates = PageBlockTemplates; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId")
    private Integer PageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public Integer getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(Integer PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/** Represents a folder in the dynamic web page hierarchy. */
@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer ParentPageDirectoryId;

    @Column(name = "Name", length = 200)
    private String Name;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath;

    @Column(name = "AccessRuleViolationActionId")
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3, columnDefinition = "char(3)")
    private String UserAreaCodeForSignInRedirect;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private List<Page> Pages = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectory> ChildPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();

    /** The closure table records where this directory is the descendant. */
    @OneToMany(mappedBy = "DescendantPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryClosure> AncestorPageDirectories = new ArrayList<>();

    /** The closure table records where this directory is the ancestor. */
    @OneToMany(mappedBy = "AncestorPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryClosure> DescendantPageDirectories = new ArrayList<>();

    @OneToOne(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath PageDirectoryPath;

    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer ParentPageDirectoryId) { this.ParentPageDirectoryId = ParentPageDirectoryId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory ParentPageDirectory) { this.ParentPageDirectory = ParentPageDirectory; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<Page> getPages() { return Pages; }
    public void setPages(List<Page> Pages) { this.Pages = Pages; }
    public List<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(List<PageDirectory> ChildPageDirectories) { this.ChildPageDirectories = ChildPageDirectories; }
    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> PageDirectoryLocales) { this.PageDirectoryLocales = PageDirectoryLocales; }
    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> AccessRules) { this.AccessRules = AccessRules; }
    public List<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(List<PageDirectoryClosure> AncestorPageDirectories) { this.AncestorPageDirectories = AncestorPageDirectories; }
    public List<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(List<PageDirectoryClosure> DescendantPageDirectories) { this.DescendantPageDirectories = DescendantPageDirectories; }
    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath PageDirectoryPath) { this.PageDirectoryPath = PageDirectoryPath; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryAccessRuleId")
    private Integer PageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @Column(name = "UserAreaCode", nullable = false, length = 3, columnDefinition = "char(3)")
    private String UserAreaCode;

    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(Integer PageDirectoryAccessRuleId) { this.PageDirectoryAccessRuleId = PageDirectoryAccessRuleId; }
    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import java.io.Serializable;
import java.util.Objects;

/** A "closure table" for the page directory hierarchy structure. */
@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.PageDirectoryClosureId.class)
public class PageDirectoryClosure {

    @Id
    @Column(name = "AncestorPageDirectoryId")
    private Integer AncestorPageDirectoryId;

    @Id
    @Column(name = "DescendantPageDirectoryId")
    private Integer DescendantPageDirectoryId;

    @Column(name = "Distance")
    private Integer Distance;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    public static class PageDirectoryClosureId implements Serializable {
        private Integer AncestorPageDirectoryId;
        private Integer DescendantPageDirectoryId;

        public PageDirectoryClosureId() {
        }

        public PageDirectoryClosureId(Integer AncestorPageDirectoryId, Integer DescendantPageDirectoryId) {
            this.AncestorPageDirectoryId = AncestorPageDirectoryId;
            this.DescendantPageDirectoryId = DescendantPageDirectoryId;
        }

        public Integer getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
        public void setAncestorPageDirectoryId(Integer AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
        public Integer getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
        public void setDescendantPageDirectoryId(Integer DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageDirectoryClosureId other)) return false;
            return Objects.equals(AncestorPageDirectoryId, other.AncestorPageDirectoryId)
                    && Objects.equals(DescendantPageDirectoryId, other.DescendantPageDirectoryId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId);
        }
    }

    public Integer getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(Integer AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public Integer getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(Integer DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public Integer getDistance() { return Distance; }
    public void setDistance(Integer Distance) { this.Distance = Distance; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory AncestorPageDirectory) { this.AncestorPageDirectory = AncestorPageDirectory; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory DescendantPageDirectory) { this.DescendantPageDirectory = DescendantPageDirectory; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryLocale", schema = "{{schema}}")
public class PageDirectoryLocale {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryLocaleId")
    private Integer PageDirectoryLocaleId;

    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @Column(name = "UrlPath", nullable = false, length = 64)
    private String UrlPath;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(Integer PageDirectoryLocaleId) { this.PageDirectoryLocaleId = PageDirectoryLocaleId; }
    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale Locale) { this.Locale = Locale; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;

/** Information about the full directory path and its position in the hierarchy. */
@Entity
@Table(name = "PageDirectoryPath", schema = "{{schema}}")
public class PageDirectoryPath {

    @Id
    @Column(name = "PageDirectoryId")
    private Integer PageDirectoryId;

    @Column(name = "Depth")
    private Integer Depth;

    /** IsNVarCharMaxType(): nvarchar(max). */
    @Column(name = "FullUrlPath", nullable = false)
    private String FullUrlPath;

    @OneToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getDepth() { return Depth; }
    public void setDepth(Integer Depth) { this.Depth = Depth; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String FullUrlPath) { this.FullUrlPath = FullUrlPath; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Deprecated
@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId")
    private Integer PageGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName;

    /** HasColumnName("ParentPageGroupId") in the input. */
    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup", fetch = FetchType.LAZY)
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageGroup", fetch = FetchType.LAZY)
    private List<PageGroup> ChildPageGroups = new ArrayList<>();

    public Integer getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(Integer PageGroupId) { this.PageGroupId = PageGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer ParentGroupId) { this.ParentGroupId = ParentGroupId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup ParentPageGroup) { this.ParentPageGroup = ParentPageGroup; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> PageGroupItems) { this.PageGroupItems = PageGroupItems; }
    public List<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(List<PageGroup> ChildPageGroups) { this.ChildPageGroups = ChildPageGroups; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Deprecated
@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.PageGroupItemId.class)
public class PageGroupItem {

    @Id
    @Column(name = "PageId")
    private Integer PageId;

    @Id
    @Column(name = "PageGroupId")
    private Integer PageGroupId;

    @Column(name = "Ordering")
    private Integer Ordering;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public static class PageGroupItemId implements Serializable {
        private Integer PageId;
        private Integer PageGroupId;

        public PageGroupItemId() {
        }

        public PageGroupItemId(Integer PageId, Integer PageGroupId) {
            this.PageId = PageId;
            this.PageGroupId = PageGroupId;
        }

        public Integer getPageId() { return PageId; }
        public void setPageId(Integer PageId) { this.PageId = PageId; }
        public Integer getPageGroupId() { return PageGroupId; }
        public void setPageGroupId(Integer PageGroupId) { this.PageGroupId = PageGroupId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageGroupItemId other)) return false;
            return Objects.equals(PageId, other.PageId)
                    && Objects.equals(PageGroupId, other.PageGroupId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, PageGroupId);
        }
    }

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer PageId) { this.PageId = PageId; }
    public Integer getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(Integer PageGroupId) { this.PageGroupId = PageGroupId; }
    public Integer getOrdering() { return Ordering; }
    public void setOrdering(Integer Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup PageGroup) { this.PageGroup = PageGroup; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import java.io.Serializable;
import java.util.Objects;

/** Lookup cache used for quickly finding the correct version for a publish status query. */
@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {

    @Id
    @Column(name = "PageId")
    private Integer PageId;

    @Id
    @Column(name = "PublishStatusQueryId")
    private Short PublishStatusQueryId;

    @Column(name = "PageVersionId")
    private Integer PageVersionId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public static class PagePublishStatusQueryId implements Serializable {
        private Integer PageId;
        private Short PublishStatusQueryId;

        public PagePublishStatusQueryId() {
        }

        public PagePublishStatusQueryId(Integer PageId, Short PublishStatusQueryId) {
            this.PageId = PageId;
            this.PublishStatusQueryId = PublishStatusQueryId;
        }

        public Integer getPageId() { return PageId; }
        public void setPageId(Integer PageId) { this.PageId = PageId; }
        public Short getPublishStatusQueryId() { return PublishStatusQueryId; }
        public void setPublishStatusQueryId(Short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PagePublishStatusQueryId other)) return false;
            return Objects.equals(PageId, other.PageId)
                    && Objects.equals(PublishStatusQueryId, other.PublishStatusQueryId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, PublishStatusQueryId);
        }
    }

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer PageId) { this.PageId = PageId; }
    public Short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(Short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }
    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer PageVersionId) { this.PageVersionId = PageVersionId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.PageTagId.class)
public class PageTag {

    @Id
    @Column(name = "PageId")
    private Integer PageId;

    @Id
    @Column(name = "TagId")
    private Integer TagId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public static class PageTagId implements Serializable {
        private Integer PageId;
        private Integer TagId;

        public PageTagId() {
        }

        public PageTagId(Integer PageId, Integer TagId) {
            this.PageId = PageId;
            this.TagId = TagId;
        }

        public Integer getPageId() { return PageId; }
        public void setPageId(Integer PageId) { this.PageId = PageId; }
        public Integer getTagId() { return TagId; }
        public void setTagId(Integer TagId) { this.TagId = TagId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof PageTagId other)) return false;
            return Objects.equals(PageId, other.PageId) && Objects.equals(TagId, other.TagId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PageId, TagId);
        }
    }

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer PageId) { this.PageId = PageId; }
    public Integer getTagId() { return TagId; }
    public void setTagId(Integer TagId) { this.TagId = TagId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/** A Page Template represents a physical view template file. */
@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId")
    private Integer PageTemplateId;

    @Column(name = "PageTypeId")
    private Integer PageTypeId;

    @Column(name = "FileName", nullable = false, length = 100)
    private String FileName;

    @Column(name = "FullPath", nullable = false, length = 400)
    private String FullPath;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Description")
    private String Description;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String CustomEntityDefinitionCode;

    @Column(name = "CustomEntityModelType", length = 400)
    private String CustomEntityModelType;

    @Column(name = "IsArchived", nullable = false)
    private Boolean IsArchived;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate", fetch = FetchType.LAZY)
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    @OneToMany(mappedBy = "PageTemplate", fetch = FetchType.LAZY)
    private List<PageVersion> PageVersions = new ArrayList<>();

    public Integer getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(Integer PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public Integer getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(Integer PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFullPath() { return FullPath; }
    public void setFullPath(String FullPath) { this.FullPath = FullPath; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String CustomEntityModelType) { this.CustomEntityModelType = CustomEntityModelType; }
    public Boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(Boolean IsArchived) { this.IsArchived = IsArchived; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> PageTemplateRegions) { this.PageTemplateRegions = PageTemplateRegions; }
    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> PageVersions) { this.PageVersions = PageVersions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/** Regions defined in a page template file. */
@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId")
    private Integer PageTemplateRegionId;

    @Column(name = "PageTemplateId")
    private Integer PageTemplateId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private Boolean IsCustomEntityRegion;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @OneToMany(mappedBy = "PageTemplateRegion", fetch = FetchType.LAZY)
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public Integer getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(Integer PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public Integer getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(Integer PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public Boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(Boolean IsCustomEntityRegion) { this.IsCustomEntityRegion = IsCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/** A version of a page. */
@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId")
    private Integer PageVersionId;

    @Column(name = "PageId")
    private Integer PageId;

    @Column(name = "PageTemplateId")
    private Integer PageTemplateId;

    @Column(name = "DisplayVersion")
    private Integer DisplayVersion;

    @Column(name = "Title", nullable = false, length = 300)
    private String Title;

    @Column(name = "MetaDescription", nullable = false, length = 300)
    private String MetaDescription;

    @Column(name = "WorkFlowStatusId")
    private Integer WorkFlowStatusId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private Boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle", length = 300)
    private String OpenGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageVersion", fetch = FetchType.LAZY)
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "PageVersion", fetch = FetchType.LAZY)
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer PageVersionId) { this.PageVersionId = PageVersionId; }
    public Integer getPageId() { return PageId; }
    public void setPageId(Integer PageId) { this.PageId = PageId; }
    public Integer getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(Integer PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public Integer getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(Integer DisplayVersion) { this.DisplayVersion = DisplayVersion; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String MetaDescription) { this.MetaDescription = MetaDescription; }
    public Integer getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(Integer WorkFlowStatusId) { this.WorkFlowStatusId = WorkFlowStatusId; }
    public Boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(Boolean ExcludeFromSitemap) { this.ExcludeFromSitemap = ExcludeFromSitemap; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String OpenGraphTitle) { this.OpenGraphTitle = OpenGraphTitle; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String OpenGraphDescription) { this.OpenGraphDescription = OpenGraphDescription; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer OpenGraphImageId) { this.OpenGraphImageId = OpenGraphImageId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset OpenGraphImageAsset) { this.OpenGraphImageAsset = OpenGraphImageAsset; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> PagePublishStatusQueries) { this.PagePublishStatusQueries = PagePublishStatusQueries; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import java.time.LocalDateTime;

/** Page block data for a specific page version. */
@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionBlockId")
    private Integer PageVersionBlockId;

    @Column(name = "PageVersionId")
    private Integer PageVersionId;

    @Column(name = "PageTemplateRegionId")
    private Integer PageTemplateRegionId;

    @Column(name = "PageBlockTypeId")
    private Integer PageBlockTypeId;

    /** IsNVarCharMaxType(): nvarchar(max). */
    @Column(name = "SerializedData", nullable = false)
    private String SerializedData;

    @Column(name = "Ordering")
    private Integer Ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public Integer getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(Integer PageVersionBlockId) { this.PageVersionBlockId = PageVersionBlockId; }
    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer PageVersionId) { this.PageVersionId = PageVersionId; }
    public Integer getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(Integer PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public Integer getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(Integer PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String SerializedData) { this.SerializedData = SerializedData; }
    public Integer getOrdering() { return Ordering; }
    public void setOrdering(Integer Ordering) { this.Ordering = Ordering; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion PageTemplateRegion) { this.PageTemplateRegion = PageTemplateRegion; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate PageBlockTypeTemplate) { this.PageBlockTypeTemplate = PageBlockTypeTemplate; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

import java.util.ArrayList;
import java.util.List;

/** A permission represents a type of action a user can be permitted to perform. */
@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId")
    private Integer PermissionId;

    @Column(name = "EntityDefinitionCode", length = 6, columnDefinition = "char(6)")
    private String EntityDefinitionCode;

    @Column(name = "PermissionCode", nullable = false, length = 6, columnDefinition = "char(6)")
    private String PermissionCode;

    @OneToMany(mappedBy = "Permission", fetch = FetchType.LAZY)
    private List<RolePermission> RolePermissions = new ArrayList<>();

    public Integer getPermissionId() { return PermissionId; }
    public void setPermissionId(Integer PermissionId) { this.PermissionId = PermissionId; }
    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String EntityDefinitionCode) { this.EntityDefinitionCode = EntityDefinitionCode; }
    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String PermissionCode) { this.PermissionCode = PermissionCode; }
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> RolePermissions) { this.RolePermissions = RolePermissions; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

import java.util.ArrayList;
import java.util.List;

/** Roles are an assignable collection of permissions. */
@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "Title", nullable = false, length = 50)
    private String Title;

    @Column(name = "RoleCode", length = 3, columnDefinition = "char(3)")
    private String RoleCode;

    @Column(name = "UserAreaCode", nullable = false, length = 3, columnDefinition = "char(3)")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private List<RolePermission> RolePermissions = new ArrayList<>();

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String RoleCode) { this.RoleCode = RoleCode; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> RolePermissions) { this.RolePermissions = RolePermissions; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> PageAccessRules) { this.PageAccessRules = PageAccessRules; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> PageDirectoryAccessRules) { this.PageDirectoryAccessRules = PageDirectoryAccessRules; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.RolePermissionId.class)
public class RolePermission {

    @Id
    @Column(name = "RoleId")
    private Integer RoleId;

    @Id
    @Column(name = "PermissionId")
    private Integer PermissionId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public static class RolePermissionId implements Serializable {
        private Integer RoleId;
        private Integer PermissionId;

        public RolePermissionId() {
        }

        public RolePermissionId(Integer RoleId, Integer PermissionId) {
            this.RoleId = RoleId;
            this.PermissionId = PermissionId;
        }

        public Integer getRoleId() { return RoleId; }
        public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
        public Integer getPermissionId() { return PermissionId; }
        public void setPermissionId(Integer PermissionId) { this.PermissionId = PermissionId; }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (!(o instanceof RolePermissionId other)) return false;
            return Objects.equals(RoleId, other.RoleId) && Objects.equals(PermissionId, other.PermissionId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(RoleId, PermissionId);
        }
    }

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Integer getPermissionId() { return PermissionId; }
    public void setPermissionId(Integer PermissionId) { this.PermissionId = PermissionId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission Permission) { this.Permission = Permission; }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

import java.time.LocalDateTime;

@Entity
@Table(name = "Tag", schema = "{{schema}}")
public class Tag {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "TagId")
    private Integer TagId;

    @Column(name = "TagText", nullable = false, length = 32)
    private String TagText;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    public Integer getTagId() { return TagId; }
    public void setTagId(Integer TagId) { this.TagId = TagId; }
    public String getTagText() { return TagText; }
    public void setTagText(String TagText) { this.TagText = TagText; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

import java.time.LocalDateTime;

/** Represents a user in the custom identity system. */
@Entity
@Table(name = "User", schema = "{{schema}}")
public class User {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId")
    private Integer UserId;

    @Column(name = "FirstName", length = 32)
    private String FirstName;

    @Column(name = "LastName", length = 32)
    private String LastName;

    @Column(name = "DisplayName", length = 150)
    private String DisplayName;

    @Column(name = "Email", length = 150)
    private String Email;

    @Column(name = "UniqueEmail", length = 150)
    private String UniqueEmail;

    @Column(name = "Username", nullable = false, length = 150)
    private String Username;

    @Column(name = "UniqueUsername", nullable = false, length = 150)
    private String UniqueUsername;

    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @Column(name = "Password")
    private String Password;

    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;

    @Column(name = "SecurityStamp", nullable = false)
    private String SecurityStamp;

    @Column(name = "DeletedDate")
    private LocalDateTime DeletedDate;

    @Column(name = "DeactivatedDate")
    private LocalDateTime DeactivatedDate;

    @Column(name = "LastPasswordChangeDate")
    private LocalDateTime LastPasswordChangeDate;

    @Column(name = "LastSignInDate")
    private LocalDateTime LastSignInDate;

    @Column(name = "PreviousSignInDate")
    private LocalDateTime PreviousSignInDate;

    @Column(name = "RequirePasswordChange", nullable = false)
    private Boolean RequirePasswordChange;

    @Column(name = "RoleId")
    private Integer RoleId;

    @Column(name = "UserAreaCode", nullable = false, length = 3, columnDefinition = "char(3)")
    private String UserAreaCode;

    @Column(name = "IsSystemAccount", nullable = false)
    private Boolean IsSystemAccount;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @ManyToOne(fetch = FetchType.EAGER)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public Integer getUserId() { return UserId; }
    public void setUserId(Integer UserId) { this.UserId = UserId; }
    public String getFirstName() { return FirstName; }
    public void setFirstName(String FirstName) { this.FirstName = FirstName; }
    public String getLastName() { return LastName; }
    public void setLastName(String LastName) { this.LastName = LastName; }
    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String DisplayName) { this.DisplayName = DisplayName; }
    public String getEmail() { return Email; }
    public void setEmail(String Email) { this.Email = Email; }
    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String UniqueEmail) { this.UniqueEmail = UniqueEmail; }
    public String getUsername() { return Username; }
    public void setUsername(String Username) { this.Username = Username; }
    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String UniqueUsername) { this.UniqueUsername = UniqueUsername; }
    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer EmailDomainId) { this.EmailDomainId = EmailDomainId; }
    public String getPassword() { return Password; }
    public void setPassword(String Password) { this.Password = Password; }
    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer PasswordHashVersion) { this.PasswordHashVersion = PasswordHashVersion; }
    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String SecurityStamp) { this.SecurityStamp = SecurityStamp; }
    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime DeletedDate) { this.DeletedDate = DeletedDate; }
    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime DeactivatedDate) { this.DeactivatedDate = DeactivatedDate; }
    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime LastPasswordChangeDate) { this.LastPasswordChangeDate = LastPasswordChangeDate; }
    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime LastSignInDate) { this.LastSignInDate = LastSignInDate; }
    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime PreviousSignInDate) { this.PreviousSignInDate = PreviousSignInDate; }
    public Boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(Boolean RequirePasswordChange) { this.RequirePasswordChange = RequirePasswordChange; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) { this.AccountVerifiedDate = AccountVerifiedDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain EmailDomain) { this.EmailDomain = EmailDomain; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;

import java.util.ArrayList;
import java.util.List;

/** User areas partition the user system. */
@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {

    @Id
    @Column(name = "UserAreaCode", nullable = false, length = 3, columnDefinition = "char(3)")
    private String UserAreaCode;

    @Column(name = "Name", nullable = false, length = 20)
    private String Name;

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private List<User> Users = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> Users) { this.Users = Users; }
    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> PageAccessRules) { this.PageAccessRules = PageAccessRules; }
    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> PageDirectoryAccessRules) { this.PageDirectoryAccessRules = PageDirectoryAccessRules; }
}
```

FILE: AuthenticateUserCredentialsQueryHandlerGetUser.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQueryHandlerGetUser {

    public static TypedQuery<User> GetUser(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery(
                "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = FALSE "
                        + "AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL "
                        + "AND u.UniqueUsername = :uniqueUsername",
                User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: AuthenticateUserCredentialsQueryHandlerGetUser.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQueryHandlerGetAllLocales.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQueryHandlerGetAllLocales {

    public static TypedQuery<Locale> GetAllLocales(EntityManager em) {
        return em.createQuery(
                "SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName",
                Locale.class);
    }
}
```

FILE: GetAllActiveLocalesQueryHandlerGetAllLocales.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.IsActive = TRUE ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQueryHandlerQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQueryHandlerQuery {

    public static TypedQuery<PageBlockType> Query(EntityManager em) {
        return em.createQuery(
                "SELECT p FROM PageBlockType p WHERE p.IsArchived = FALSE ORDER BY p.Name",
                PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandlerQuery.jpql | JpqlQuery
```
SELECT p FROM PageBlockType p WHERE p.IsArchived = FALSE ORDER BY p.Name
```

FILE: GetAllPageDirectoryRoutesQueryHandlerGetAllPageDirectories.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQueryHandlerGetAllPageDirectories {

    public static TypedQuery<PageDirectory> GetAllPageDirectories(EntityManager em) {
        return em.createQuery("SELECT d FROM PageDirectory d", PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandlerGetAllPageDirectories.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d
```

FILE: GetAllPageGroupMicroSummariesQueryHandlerGetAllPageGroups.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQueryHandlerGetAllPageGroups {

    public static Query GetAllPageGroups(EntityManager em) {
        return em.createQuery(
                "SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName");
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandlerGetAllPageGroups.jpql | JpqlQuery
```
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummariesQueryHandlerGetAllPageGroups.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQueryHandlerGetAllPageGroups {

    public static Query GetAllPageGroups(EntityManager em) {
        return em.createQuery(
                "SELECT g, g.Creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroup = g) "
                        + "FROM PageGroup g ORDER BY g.GroupName");
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandlerGetAllPageGroups.jpql | JpqlQuery
```
SELECT g, g.Creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.PageGroup = g) FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQueryHandlerGetAllPageTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQueryHandlerGetAllPageTemplates {

    public static TypedQuery<PageTemplate> GetAllPageTemplates(EntityManager em) {
        return em.createQuery(
                "SELECT p FROM PageTemplate p WHERE p.IsArchived = FALSE ORDER BY p.FileName",
                PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandlerGetAllPageTemplates.jpql | JpqlQuery
```
SELECT p FROM PageTemplate p WHERE p.IsArchived = FALSE ORDER BY p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandlerGetPage.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandlerGetPage {

    public static TypedQuery<Page> GetPage(EntityManager em, int pageId) {
        TypedQuery<Page> query = em.createQuery(
                "SELECT p FROM Page p WHERE p.PageId = :pageId", Page.class);
        query.setParameter("pageId", pageId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandlerGetPage.jpql | JpqlQuery
```
SELECT p FROM Page p WHERE p.PageId = :pageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandlerMapInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryHandlerMapInheritedRules {

    public static TypedQuery<PageDirectoryClosure> MapInheritedRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery(
                "SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :pageDirectoryId "
                        + "AND EXISTS (SELECT 1 FROM PageDirectoryAccessRule r "
                        + "WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) "
                        + "ORDER BY d.Distance DESC",
                PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandlerMapInheritedRules.jpql | JpqlQuery
```
SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :pageDirectoryId AND EXISTS (SELECT 1 FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerGetPageDirectory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerGetPageDirectory {

    public static TypedQuery<PageDirectory> GetPageDirectory(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectory> query = em.createQuery(
                "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId",
                PageDirectory.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerGetPageDirectory.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :pageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerMapInheritedRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerMapInheritedRules {

    public static TypedQuery<PageDirectoryClosure> MapInheritedRules(EntityManager em, int pageDirectoryId) {
        TypedQuery<PageDirectoryClosure> query = em.createQuery(
                "SELECT d FROM PageDirectoryClosure d "
                        + "WHERE d.DescendantPageDirectoryId = :pageDirectoryId "
                        + "AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId "
                        + "AND EXISTS (SELECT 1 FROM PageDirectoryAccessRule r "
                        + "WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) "
                        + "ORDER BY d.Distance DESC",
                PageDirectoryClosure.class);
        query.setParameter("pageDirectoryId", pageDirectoryId);
        return query;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandlerMapInheritedRules.jpql | JpqlQuery
```
SELECT d FROM PageDirectoryClosure d WHERE d.DescendantPageDirectoryId = :pageDirectoryId AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId AND EXISTS (SELECT 1 FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId) ORDER BY d.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandlerGetPageDirectories.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandlerGetPageDirectories {

    public static Query GetPageDirectories(EntityManager em, Collection<Integer> pageDirectoryIds) {
        Query query = em.createQuery(
                "SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d "
                        + "WHERE d.PageDirectoryId IN :pageDirectoryIds");
        query.setParameter("pageDirectoryIds", pageDirectoryIds);
        return query;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandlerGetPageDirectories.jpql | JpqlQuery
```
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :pageDirectoryIds
```

FILE: GetPageDirectoryTreeQueryHandlerGetPageDirectoryTreeNodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQueryHandlerGetPageDirectoryTreeNodes {

    public static Query GetPageDirectoryTreeNodes(EntityManager em) {
        return em.createQuery(
                "SELECT d, d.Creator, (SELECT COUNT(p) FROM Page p WHERE p.PageDirectory = d) "
                        + "FROM PageDirectory d");
    }
}
```

FILE: GetPageDirectoryTreeQueryHandlerGetPageDirectoryTreeNodes.jpql | JpqlQuery
```
SELECT d, d.Creator, (SELECT COUNT(p) FROM Page p WHERE p.PageDirectory = d) FROM PageDirectory d
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandlerGetPageVersionBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQueryHandlerGetPageVersionBlocks {

    public static TypedQuery<PageVersionBlock> GetPageVersionBlocks(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> query = em.createQuery(
                "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE "
                        + "AND b.PageVersionId = :pageVersionId",
                PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandlerGetPageVersionBlocks.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandlerGetRegions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQueryHandlerGetRegions {

    public static TypedQuery<PageTemplateRegion> GetRegions(EntityManager em, int pageVersionId) {
        TypedQuery<PageTemplateRegion> query = em.createQuery(
                "SELECT r FROM PageVersion v JOIN v.PageTemplate t JOIN t.PageTemplateRegions r "
                        + "WHERE v.PageVersionId = :pageVersionId AND t.IsArchived = FALSE "
                        + "AND r.IsCustomEntityRegion = FALSE ORDER BY r.UpdateDate",
                PageTemplateRegion.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandlerGetRegions.jpql | JpqlQuery
```
SELECT r FROM PageVersion v JOIN v.PageTemplate t JOIN t.PageTemplateRegions r WHERE v.PageVersionId = :pageVersionId AND t.IsArchived = FALSE AND r.IsCustomEntityRegion = FALSE ORDER BY r.UpdateDate
```

FILE: GetPageRenderDetailsByIdQueryHandlerQueryPage.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandlerQueryPage {

    public static TypedQuery<PageVersion> QueryPage(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery(
                "SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE "
                        + "AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId",
                PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandlerQueryPage.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryHandlerGetPageBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryHandlerGetPageBlocks {

    public static TypedQuery<PageVersionBlock> GetPageBlocks(EntityManager em, int pageVersionId) {
        TypedQuery<PageVersionBlock> query = em.createQuery(
                "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE "
                        + "AND b.PageVersionId = :pageVersionId",
                PageVersionBlock.class);
        query.setParameter("pageVersionId", pageVersionId);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandlerGetPageBlocks.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQueryHandlerGetPageBlocks.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

import java.util.Collection;

public class GetPageRenderDetailsByIdRangeQueryHandlerGetPageBlocks {

    public static TypedQuery<PageVersionBlock> GetPageBlocks(EntityManager em, Collection<Integer> pageVersionIds) {
        TypedQuery<PageVersionBlock> query = em.createQuery(
                "SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE "
                        + "AND b.PageVersionId IN :pageVersionIds",
                PageVersionBlock.class);
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandlerGetPageBlocks.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId IN :pageVersionIds
```

FILE: GetPageRenderSummaryByIdQueryHandlerQueryPage.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQueryHandlerQueryPage {

    public static TypedQuery<PageVersion> QueryPage(EntityManager em, int pageId, int pageVersionId) {
        TypedQuery<PageVersion> query = em.createQuery(
                "SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE "
                        + "AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId",
                PageVersion.class);
        query.setParameter("pageId", pageId);
        query.setParameter("pageVersionId", pageVersionId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandlerQueryPage.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :pageId AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQueryHandlerGetPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryHandlerGetPages {

    public static TypedQuery<Page> GetPages(EntityManager em) {
        return em.createQuery("SELECT p FROM Page p", Page.class);
    }
}
```

FILE: GetPageRouteLookupQueryHandlerGetPages.jpql | JpqlQuery
```
SELECT p FROM Page p
```

FILE: GetPageRouteLookupQueryHandlerGetPageVersions.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryHandlerGetPageVersions {

    public static Query GetPageVersions(EntityManager em) {
        return em.createQuery(
                "SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, "
                        + "v.ExcludeFromSitemap, v.PageTemplateId "
                        + "FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE");
    }
}
```

FILE: GetPageRouteLookupQueryHandlerGetPageVersions.jpql | JpqlQuery
```
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE
```

FILE: GetPageRouteLookupQueryHandlerGetPageTemplates.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryHandlerGetPageTemplates {

    public static Query GetPageTemplates(EntityManager em) {
        return em.createQuery(
                "SELECT t.PageTemplateId, "
                        + "CASE WHEN EXISTS (SELECT 1 FROM PageTemplateRegion r "
                        + "WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = FALSE) THEN TRUE ELSE FALSE END, "
                        + "CASE WHEN EXISTS (SELECT 1 FROM PageTemplateRegion r "
                        + "WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = TRUE) THEN TRUE ELSE FALSE END "
                        + "FROM PageTemplate t WHERE t.IsArchived = FALSE");
    }
}
```

FILE: GetPageRouteLookupQueryHandlerGetPageTemplates.jpql | JpqlQuery
```
SELECT t.PageTemplateId, CASE WHEN EXISTS (SELECT 1 FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = FALSE) THEN TRUE ELSE FALSE END, CASE WHEN EXISTS (SELECT 1 FROM PageTemplateRegion r WHERE r.PageTemplate = t AND r.IsCustomEntityRegion = TRUE) THEN TRUE ELSE FALSE END FROM PageTemplate t WHERE t.IsArchived = FALSE
```

FILE: GetPageRouteLookupQueryHandlerGetAccessRules.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryHandlerGetAccessRules {

    public static TypedQuery<PageAccessRule> GetAccessRules(EntityManager em) {
        return em.createQuery(
                "SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId",
                PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupQueryHandlerGetAccessRules.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQueryHandlerQueryPages.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

import java.util.Collection;

public class GetPageSummariesByIdRangeQueryHandlerQueryPages {

    public static TypedQuery<Page> QueryPages(EntityManager em, short publishStatusQueryId,
                                              Collection<Integer> pageIds) {
        TypedQuery<Page> query = em.createQuery(
                "SELECT p.Page FROM PagePublishStatusQuery p "
                        + "WHERE p.PublishStatusQueryId = :publishStatusQueryId "
                        + "AND p.PageVersion.PageTemplate.IsArchived = FALSE "
                        + "AND p.PageId IN :pageIds",
                Page.class);
        query.setParameter("publishStatusQueryId", publishStatusQueryId);
        query.setParameter("pageIds", pageIds);
        return query;
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandlerQueryPages.jpql | JpqlQuery
```
SELECT p.Page FROM PagePublishStatusQuery p WHERE p.PublishStatusQueryId = :publishStatusQueryId AND p.PageVersion.PageTemplate.IsArchived = FALSE AND p.PageId IN :pageIds
```

FILE: GetPageTemplateDetailsByIdQueryHandlerGetPageTemplate.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQueryHandlerGetPageTemplate {

    public static TypedQuery<PageTemplate> GetPageTemplate(EntityManager em, int pageTemplateId) {
        TypedQuery<PageTemplate> query = em.createQuery(
                "SELECT t FROM PageTemplate t WHERE t.PageTemplateId = :pageTemplateId",
                PageTemplate.class);
        query.setParameter("pageTemplateId", pageTemplateId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandlerGetPageTemplate.jpql | JpqlQuery
```
SELECT t FROM PageTemplate t WHERE t.PageTemplateId = :pageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler {

    public static Query GetPageVersionBlocks(EntityManager em, Collection<Integer> pageVersionBlockIds) {
        Query query = em.createQuery(
                "SELECT b.PageVersionBlockId, b.PageVersion.PageId, b.PageVersion.Title, "
                        + "CASE WHEN (SELECT COUNT(q) FROM PagePublishStatusQuery q "
                        + "WHERE q.PageVersion = b.PageVersion) = 0 THEN TRUE ELSE FALSE END "
                        + "FROM PageVersionBlock b "
                        + "WHERE b.PageBlockType.IsArchived = FALSE "
                        + "AND b.PageVersionBlockId IN :pageVersionBlockIds");
        query.setParameter("pageVersionBlockIds", pageVersionBlockIds);
        return query;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId, b.PageVersion.PageId, b.PageVersion.Title, CASE WHEN (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = b.PageVersion) = 0 THEN TRUE ELSE FALSE END FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId IN :pageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandlerQueryBlock.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryHandlerQueryBlock {

    public static Query QueryBlock(EntityManager em, int pageVersionBlockId) {
        Query query = em.createQuery(
                "SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b "
                        + "WHERE b.PageBlockType.IsArchived = FALSE "
                        + "AND b.PageVersionBlockId = :pageVersionBlockId");
        query.setParameter("pageVersionBlockId", pageVersionBlockId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandlerQueryBlock.jpql | JpqlQuery
```
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandlerGetOrderedBlockIds.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionBlockRenderDetailsByIdQueryHandlerGetOrderedBlockIds {

    public static TypedQuery<Integer> GetOrderedBlockIds(EntityManager em, int pageVersionId,
                                                         int pageTemplateRegionId) {
        TypedQuery<Integer> query = em.createQuery(
                "SELECT b.PageVersionBlockId FROM PageVersionBlock b "
                        + "WHERE b.PageBlockType.IsArchived = FALSE "
                        + "AND b.PageVersionId = :pageVersionId "
                        + "AND b.PageTemplateRegionId = :pageTemplateRegionId "
                        + "ORDER BY b.Ordering",
                Integer.class);
        query.setParameter("pageVersionId", pageVersionId);
        query.setParameter("pageTemplateRegionId", pageTemplateRegionId);
        return query;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandlerGetOrderedBlockIds.jpql | JpqlQuery
```
SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = FALSE AND b.PageVersionId = :pageVersionId AND b.PageTemplateRegionId = :pageTemplateRegionId ORDER BY b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler {

    public static Query GetPageVersions(EntityManager em, Collection<Integer> pageVersionIds) {
        Query query = em.createQuery(
                "SELECT v.PageVersionId, v.PageId, v.Title, "
                        + "CASE WHEN (SELECT COUNT(q) FROM PagePublishStatusQuery q "
                        + "WHERE q.PageVersion = v) = 0 THEN TRUE ELSE FALSE END "
                        + "FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds");
        query.setParameter("pageVersionIds", pageVersionIds);
        return query;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.jpql | JpqlQuery
```
SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.PageVersion = v) = 0 THEN TRUE ELSE FALSE END FROM PageVersion v WHERE v.PageVersionId IN :pageVersionIds
```

FILE: GetPageVersionSummariesByPageIdQueryHandlerQuery.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQueryHandlerQuery {

    public static TypedQuery<PageVersion> Query(EntityManager em, int id) {
        return em.createQuery(
                "SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id "
                        + "ORDER BY CASE WHEN v.WorkFlowStatusId = 3 THEN 0 ELSE 1 END, v.CreateDate DESC",
                PageVersion.class)
                .setParameter("id", id);
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandlerQuery.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 3 THEN 0 ELSE 1 END, v.CreateDate DESC
```

FILE: GetRoleDetailsByRoleCodeQueryHandlerGetRoleCodes.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleDetailsByRoleCodeQueryHandlerGetRoleCodes {

    public static Query GetRoleCodes(EntityManager em) {
        return em.createQuery(
                "SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL");
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandlerGetRoleCodes.jpql | JpqlQuery
```
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQueryHandler {

    public static Query GetUpdateCurrentUserCommand(EntityManager em, int userId) {
        Query query = em.createQuery(
                "SELECT u.Email, u.FirstName, u.LastName FROM User u "
                        + "WHERE u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL "
                        + "AND u.DeactivatedDate IS NULL AND u.UserId = :userId");
        query.setParameter("userId", userId);
        return query;
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.jpql | JpqlQuery
```
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = FALSE AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandlerGetPage.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQueryHandlerGetPage {

    public static TypedQuery<Page> GetPage(EntityManager em, int id) {
        TypedQuery<Page> query = em.createQuery("SELECT p FROM Page p WHERE p.PageId = :id", Page.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandlerGetPage.jpql | JpqlQuery
```
SELECT p FROM Page p WHERE p.PageId = :id
```

FILE: GetUpdatePageCommandByIdQueryHandlerGetPage.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQueryHandlerGetPage {

    public static TypedQuery<Page> GetPage(EntityManager em, int id) {
        TypedQuery<Page> query = em.createQuery("SELECT p FROM Page p WHERE p.PageId = :id", Page.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandlerGetPage.jpql | JpqlQuery
```
SELECT p FROM Page p WHERE p.PageId = :id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandlerGetPageDirectory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandlerGetPageDirectory {

    public static TypedQuery<PageDirectory> GetPageDirectory(EntityManager em, int id) {
        TypedQuery<PageDirectory> query = em.createQuery(
                "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id", PageDirectory.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandlerGetPageDirectory.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandlerGetPageDirectory.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQueryHandlerGetPageDirectory {

    public static TypedQuery<PageDirectory> GetPageDirectory(EntityManager em, int id) {
        TypedQuery<PageDirectory> query = em.createQuery(
                "SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id", PageDirectory.class);
        query.setParameter("id", id);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandlerGetPageDirectory.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :id
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQueryHandler {

    /** WorkFlowStatus.Draft of the input; the enum is not part of the translated code. */
    public static final int DRAFT_WORK_FLOW_STATUS_ID = 3;

    public static Query GetUpdatePageDraftVersionCommand(EntityManager em, int id) {
        Query query = em.createQuery(
                "SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, "
                        + "v.PageId, CASE WHEN v.ExcludeFromSitemap = FALSE THEN TRUE ELSE FALSE END, v.Title "
                        + "FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE "
                        + "AND v.PageId = :id AND v.WorkFlowStatusId = 3");
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.jpql | JpqlQuery
```
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = FALSE THEN TRUE ELSE FALSE END, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id AND v.WorkFlowStatusId = 3
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQueryHandler {

    public static Query GetUpdatePageVersionBlockCommand(EntityManager em, int id) {
        Query query = em.createQuery(
                "SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b "
                        + "WHERE b.PageVersionBlockId = :id");
        query.setParameter("id", id);
        return query;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.jpql | JpqlQuery
```
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :id
```

FILE: GetUserDetailsByIdQueryHandlerGetUser.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQueryHandlerGetUser {

    public static TypedQuery<User> GetUser(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery("SELECT u FROM User u WHERE u.UserId = :userId", User.class);
        query.setParameter("userId", userId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetUserDetailsByIdQueryHandlerGetUser.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserId = :userId
```

FILE: GetUserMicroSummaryByEmailQueryHandlerGetUser.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQueryHandlerGetUser {

    public static TypedQuery<User> GetUser(EntityManager em, String userAreaCode, String email) {
        TypedQuery<User> query = em.createQuery(
                "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email",
                User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("email", email);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandlerGetUser.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.Email = :email
```

FILE: GetUserMicroSummaryByUsernameQueryHandlerGetUser.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQueryHandlerGetUser {

    public static TypedQuery<User> GetUser(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> query = em.createQuery(
                "SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode "
                        + "AND u.UniqueUsername = :uniqueUsername",
                User.class);
        query.setParameter("userAreaCode", userAreaCode);
        query.setParameter("uniqueUsername", uniqueUsername);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandlerGetUser.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQueryHandlerGetUser.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQueryHandlerGetUser {

    public static TypedQuery<User> GetUser(EntityManager em, int userId) {
        TypedQuery<User> query = em.createQuery("SELECT u FROM User u WHERE u.UserId = :userId", User.class);
        query.setParameter("userId", userId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: GetUserSummaryByIdQueryHandlerGetUser.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.UserId = :userId
```

FILE: ValidateUserAccountVerificationByEmailQueryHandlerGetEmail.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class ValidateUserAccountVerificationByEmailQueryHandlerGetEmail {

    public static TypedQuery<String> GetEmail(EntityManager em, int userId) {
        TypedQuery<String> query = em.createQuery(
                "SELECT u.Email FROM User u WHERE u.UserId = :userId", String.class);
        query.setParameter("userId", userId);
        query.setMaxResults(1);
        return query;
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandlerGetEmail.jpql | JpqlQuery
```
SELECT u.Email FROM User u WHERE u.UserId = :userId
```

FILE: GetPageDetailsByIdQueryHandlerGetPageVersionById.java | JavaQuery
```java
package Shop;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQueryHandlerGetPageVersionById {

    /** WorkFlowStatus.Draft of the input; the enum is not part of the translated code. */
    public static final int DRAFT_WORK_FLOW_STATUS_ID = 3;

    public static TypedQuery<PageVersion> GetPageVersionById(EntityManager em, int id) {
        return em.createQuery(
                "SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id "
                        + "ORDER BY CASE WHEN v.WorkFlowStatusId = 3 THEN 0 ELSE 1 END, v.CreateDate DESC",
                PageVersion.class)
                .setParameter("id", id)
                .setMaxResults(1);
    }
}
```

FILE: GetPageDetailsByIdQueryHandlerGetPageVersionById.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.PageTemplate.IsArchived = FALSE AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = 3 THEN 0 ELSE 1 END, v.CreateDate DESC
```

REPORT:

```json
{
  "model": "Anthropic Claude (Sonnet 4.5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Schema: every table is annotated with schema = \"{{schema}}\" (DbConstants.CofoundrySchema of the input); the placeholder is left verbatim inside the Java string literals as instructed.",
    "Names: C# property names are kept as the JPA attribute names (PascalCase, e.g. EmailDomainId, UserAreaCode) so that the JPQL reads like the LINQ of the input; the getters/setters follow JavaBean spelling. Every column and table name is given explicitly with @Column/@Table so the default implicit and physical naming strategies cannot alter the mapping.",
    "Types: int -> Integer, int? -> Integer, long -> Long, bool -> Boolean, short -> Short, string -> String, byte[] -> byte[] (varbinary), DateTime and DateTime? -> java.time.LocalDateTime (datetime2 columns). IsUtc() value conversion (EF convention) has no Hibernate equivalent and is not reproduced: the raw datetime2 value is read. IsNVarCharMaxType() and IsCharType(n) columns are mapped as plain String with an explicit length/columnDefinition hint (columnDefinition only matters for DDL, which is disabled); no @Lob is used so the columns are read with ordinary VARCHAR binding.",
    "Keys: identity columns use GenerationType.IDENTITY (EF ValueGeneratedOnAdd). Composite keys (ImageAssetGroupItem, ImageAssetTag, PageGroupItem, PageTag, RolePermission, PagePublishStatusQuery, PageDirectoryClosure) use @IdClass with a static nested key class inside the entity file, so that each file still declares a single top-level public class. Every association whose foreign-key column is also mapped as a scalar property (which is the case for all of them, since the input maps both the FK property and the navigation) is read-only: @JoinColumn(..., insertable = false, updatable = false).",
    "Fetch strategy: @ManyToOne/@OneToOne owning sides are EAGER (JPA default, as in EF's tracking graph) and collections are LAZY, because the classes are not enhanced and eager collections in a bidirectional cycle are unsafe. EF's Include()/ThenInclude() therefore do not appear as JOIN FETCH; the same rows are returned and the included entities are loaded eagerly by the mapping.",
    "WorkFlowStatus.Draft: the enum lives outside the input. It is assumed to be 3 (Published = 1, Scheduled = 2, Draft = 3) and is written as a literal in the two ORDER BY CASE expressions (GetPageDetailsByIdQueryHandlerGetPageVersionById, GetPageVersionSummariesByPageIdQueryHandlerQuery) and in the draft filter of GetUpdatePageDraftVersionCommandByIdQueryHandler, where a named constant DRAFT_WORK_FLOW_STATUS_ID documents the assumption.",
    "PublishStatusQuery.Latest: in GetPageSummariesByIdRangeQueryHandler the source computes (short)PublishStatusQuery.Latest into a local variable publishStatusQueryId; that value is exposed as the query parameter :publishStatusQueryId instead of being hard-coded, because the enum is not part of the input.",
    "FirstOrDefaultAsync/SingleOrDefaultAsync are translated as the same JPQL with setMaxResults(1); the SingleOrDefault 'at most one row, otherwise error' check cannot be expressed in JPQL and is left to the caller.",
    "Projections (PageGroupMicroSummary, PageGroupSummaryQueryModel, PageDirectoryTreeNodeQueryModel, PageVersionQueryResult, PageTemplateQueryResult, RootEntityMicroSummary, ChildEntityMicroSummary, UpdateCurrentUserCommand, UpdatePageDraftVersionCommand, anonymous { PageBlock, BlockTypeFileName }) have no Java class in the input, so they are returned as JPQL select-list tuples through em.createQuery(jpql) (raw Query, rows as Object[]); a single scalar projection (ValidateUserAccountVerificationByEmail ...Email) is returned as TypedQuery<String>. Sub-query counts replace g.PageGroupItems.Count() and d.Pages.Count(); COALESCE replaces the ?? operator; CASE WHEN EXISTS(...) replaces Any(); CASE WHEN x = FALSE THEN TRUE ELSE FALSE END replaces the negations in the projections.",
    "GetPageRouteLookupQueryHandlerGetPageTemplates relies on HQL support for subqueries in the select clause (CASE WHEN EXISTS ...). If a stricter parser were used, the same information can be obtained with two correlated COUNT sub-selects.",
    "Three input files contain code that does not compile because the active statement refers to an undefined variable and the real query is only present as a comment: GetPageRegionDetailsByPageVersionIdQueryHandler (dbRegions), GetPageRenderDetailsByIdQueryHandler (queryResult) and GetPageRenderSummaryByIdQueryHandler (result never assigned in the else branch). For each I translated the live queries and, where the commented block was complete, also the commented query (GetPageRegionDetailsByPageVersionIdQueryHandlerGetRegions). The PagePublishStatusQuery-based branches of GetPageRenderDetailsByIdQueryHandler, GetPageRenderSummaryByIdQueryHandler and GetPageRenderDetailsByIdRangeQueryHandler were not translated: they depend on the FilterByStatus extension plus the PublishStatusQuery enum and the execution date, none of which are in the input.",
    "The Cofoundry extension method FilterActive() (only visible in the commented blocks) is interpreted as 'the page template is not archived', i.e. PageTemplate.IsArchived = FALSE; FilterByDescendantId/FilterByPageVersionId/FilterByStatus/FilterNotSelfReferencing/FilterCanSignIn are inline predicates in the live code and were translated literally (the self-referencing exclusion appears as AncestorPageDirectoryId <> DescendantPageDirectoryId).",
    "Query file naming: one query per class, so a class is named <source handler> + <source private method> (e.g. GetPageAccessRuleSetDetailsByPageIdQueryHandlerMapInheritedRules) and its JPQL companion file uses the same stem with a .jpql extension (the form suggested MethodName.jpql would collide between handlers, since several handlers have a GetUser/QueryPage/GetPage method).",
    "CofoundryDbContext.cs has no Hibernate counterpart; it is translated as a non-annotated class holding the default schema constant and the list of mapped entity types (the DbSet properties). Domain helper methods that touch no data (GetId, IsEnabled, CanSignIn, IsAnonymousRole, IsSuperAdminRole, IsCustomEntityTemplate, GetUniqueCode, GetRequiredUniqueCode) and all non-data-access handler logic (caches, mappers, permission checks, password verification, logging) are not translated.",
    "No native SQL was needed, so there are no SqlQuery files; nothing is created, altered or dropped by the translated code."
  ]
}
```