FILE: EmailDomain.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @Column(name = "EmailDomainId")
    private int EmailDomainId;
    @Column(name = "Name")
    private String Name;
    @Column(name = "NameHash")
    private byte[] NameHash;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @OneToMany(mappedBy = "EmailDomain")
    private List<User> Users = new ArrayList<>();

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int EmailDomainId) { this.EmailDomainId = EmailDomainId; }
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
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @Column(name = "ImageAssetId")
    private int ImageAssetId;
    @Column(name = "FileName")
    private String FileName;
    @Column(name = "FileNameOnDisk")
    private String FileNameOnDisk;
    @Column(name = "FileExtension")
    private String FileExtension;
    @Column(name = "VerificationToken")
    private String VerificationToken;
    @Column(name = "WidthInPixels")
    private int WidthInPixels;
    @Column(name = "HeightInPixels")
    private int HeightInPixels;
    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;
    @Column(name = "Title")
    private String Title;
    @Column(name = "FileSizeInBytes")
    private long FileSizeInBytes;
    @Column(name = "FileUpdateDate")
    private LocalDateTime FileUpdateDate;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;
    @Column(name = "UpdaterId")
    private int UpdaterId;
    @ManyToOne
    @JoinColumn(name = "UpdaterId", insertable = false, updatable = false)
    private User Updater;
    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();
    @OneToMany(mappedBy = "ImageAsset")
    private List<ImageAssetTag> ImageAssetTags = new ArrayList<>();

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String FileNameOnDisk) { this.FileNameOnDisk = FileNameOnDisk; }
    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String FileExtension) { this.FileExtension = FileExtension; }
    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String VerificationToken) { this.VerificationToken = VerificationToken; }
    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int WidthInPixels) { this.WidthInPixels = WidthInPixels; }
    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int HeightInPixels) { this.HeightInPixels = HeightInPixels; }
    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer DefaultAnchorLocation) { this.DefaultAnchorLocation = DefaultAnchorLocation; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long FileSizeInBytes) { this.FileSizeInBytes = FileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime FileUpdateDate) { this.FileUpdateDate = FileUpdateDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int UpdaterId) { this.UpdaterId = UpdaterId; }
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
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @Column(name = "ImageAssetGroupId")
    private int ImageAssetGroupId;
    @Column(name = "GroupName")
    private String GroupName;
    @Column(name = "ParentImageAssetGroupId")
    private Integer ParentImageAssetGroupId;
    @ManyToOne
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "ImageAssetGroup")
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();
    @OneToMany(mappedBy = "ParentImageAssetGroup")
    private List<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer ParentImageAssetGroupId) { this.ParentImageAssetGroupId = ParentImageAssetGroupId; }
    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup ParentImageAssetGroup) { this.ParentImageAssetGroup = ParentImageAssetGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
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
import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItem.ImageAssetGroupItemPK.class)
public class ImageAssetGroupItem {
    @Id
    @Column(name = "ImageAssetId")
    private int ImageAssetId;
    @Id
    @Column(name = "ImageAssetGroupId")
    private int ImageAssetGroupId;
    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;
    @ManyToOne
    @JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;
    @Column(name = "Ordering")
    private int Ordering;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public static class ImageAssetGroupItemPK implements Serializable {
        private static final long serialVersionUID = 1L;
        public int ImageAssetId;
        public int ImageAssetGroupId;
        public ImageAssetGroupItemPK() { }
        @Override public boolean equals(Object o) {
            if (!(o instanceof ImageAssetGroupItemPK p)) return false;
            return ImageAssetId == p.ImageAssetId && ImageAssetGroupId == p.ImageAssetGroupId;
        }
        @Override public int hashCode() { return Objects.hash(ImageAssetId, ImageAssetGroupId); }
    }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int ImageAssetGroupId) { this.ImageAssetGroupId = ImageAssetGroupId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup ImageAssetGroup) { this.ImageAssetGroup = ImageAssetGroup; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTag.ImageAssetTagPK.class)
public class ImageAssetTag {
    @Id
    @Column(name = "ImageAssetId")
    private int ImageAssetId;
    @Id
    @Column(name = "TagId")
    private int TagId;
    @ManyToOne
    @JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;
    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public static class ImageAssetTagPK implements Serializable {
        private static final long serialVersionUID = 1L;
        public int ImageAssetId;
        public int TagId;
        public ImageAssetTagPK() { }
        @Override public boolean equals(Object o) {
            if (!(o instanceof ImageAssetTagPK p)) return false;
            return ImageAssetId == p.ImageAssetId && TagId == p.TagId;
        }
        @Override public int hashCode() { return Objects.hash(ImageAssetId, TagId); }
    }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int ImageAssetId) { this.ImageAssetId = ImageAssetId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset ImageAsset) { this.ImageAsset = ImageAsset; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    @Column(name = "LocaleId")
    private int LocaleId;
    @Column(name = "ParentLocaleId")
    private Integer ParentLocaleId;
    @ManyToOne
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;
    @Column(name = "IETFLanguageTag")
    private String IETFLanguageTag;
    @Column(name = "LocaleName")
    private String LocaleName;
    @Column(name = "IsActive")
    private boolean IsActive;
    @OneToMany(mappedBy = "ParentLocale")
    private List<Locale> ChildLocales = new ArrayList<>();

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer ParentLocaleId) { this.ParentLocaleId = ParentLocaleId; }
    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale ParentLocale) { this.ParentLocale = ParentLocale; }
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }
    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String LocaleName) { this.LocaleName = LocaleName; }
    public boolean isIsActive() { return IsActive; }
    public void setIsActive(boolean IsActive) { this.IsActive = IsActive; }
    public List<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(List<Locale> ChildLocales) { this.ChildLocales = ChildLocales; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id
    @Column(name = "PageId")
    private int PageId;
    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    @Column(name = "LocaleId")
    private Integer LocaleId;
    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;
    @Column(name = "UrlPath")
    private String UrlPath;
    @Column(name = "PageTypeId")
    private int PageTypeId;
    @Column(name = "CustomEntityDefinitionCode")
    private String CustomEntityDefinitionCode;
    @Column(name = "PublishStatusCode")
    private String PublishStatusCode;
    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;
    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;
    @Column(name = "AccessRuleViolationActionId")
    private int AccessRuleViolationActionId;
    @Column(name = "UserAreaCodeForSignInRedirect")
    private String UserAreaCodeForSignInRedirect;
    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private int CreatorId;
    @ManyToOne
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

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String CustomEntityDefinitionCode) { this.CustomEntityDefinitionCode = CustomEntityDefinitionCode; }
    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String PublishStatusCode) { this.PublishStatusCode = PublishStatusCode; }
    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime PublishDate) { this.PublishDate = PublishDate; }
    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime LastPublishDate) { this.LastPublishDate = LastPublishDate; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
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
import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageAccessRule", schema = "{{schema}}")
public class PageAccessRule {
    @Id
    @Column(name = "PageAccessRuleId")
    private int PageAccessRuleId;
    @Column(name = "PageId")
    private int PageId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Column(name = "UserAreaCode")
    private String UserAreaCode;
    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    @Column(name = "RoleId")
    private Integer RoleId;
    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int PageAccessRuleId) { this.PageAccessRuleId = PageAccessRuleId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @Column(name = "PageBlockTypeId")
    private int PageBlockTypeId;
    @Column(name = "Name")
    private String Name;
    @Column(name = "Description")
    private String Description;
    @Column(name = "FileName")
    private String FileName;
    @Column(name = "IsArchived")
    private boolean IsArchived;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageBlockType")
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();
    @OneToMany(mappedBy = "PageBlockType")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public boolean isIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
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
import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageBlockTypeTemplate", schema = "{{schema}}")
public class PageBlockTypeTemplate {
    @Id
    @Column(name = "PageBlockTypeTemplateId")
    private int PageBlockTypeTemplateId;
    @Column(name = "PageBlockTypeId")
    private int PageBlockTypeId;
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    @Column(name = "Name")
    private String Name;
    @Column(name = "Description")
    private String Description;
    @Column(name = "FileName")
    private String FileName;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    public int getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getDescription() { return Description; }
    public void setDescription(String Description) { this.Description = Description; }
    public String getFileName() { return FileName; }
    public void setFileName(String FileName) { this.FileName = FileName; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;
    @Column(name = "ParentPageDirectoryId")
    private Integer ParentPageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;
    @Column(name = "Name")
    private String Name;
    @Column(name = "UrlPath")
    private String UrlPath;
    @Column(name = "AccessRuleViolationActionId")
    private int AccessRuleViolationActionId;
    @Column(name = "UserAreaCodeForSignInRedirect")
    private String UserAreaCodeForSignInRedirect;
    @ManyToOne
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private int CreatorId;
    @ManyToOne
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
    @OneToOne(mappedBy = "PageDirectory")
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer ParentPageDirectoryId) { this.ParentPageDirectoryId = ParentPageDirectoryId; }
    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory ParentPageDirectory) { this.ParentPageDirectory = ParentPageDirectory; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int AccessRuleViolationActionId) { this.AccessRuleViolationActionId = AccessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String UserAreaCodeForSignInRedirect) { this.UserAreaCodeForSignInRedirect = UserAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea UserAreaForSignInRedirect) { this.UserAreaForSignInRedirect = UserAreaForSignInRedirect; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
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
import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageDirectoryAccessRule", schema = "{{schema}}")
public class PageDirectoryAccessRule {
    @Id
    @Column(name = "PageDirectoryAccessRuleId")
    private int PageDirectoryAccessRuleId;
    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    @Column(name = "UserAreaCode")
    private String UserAreaCode;
    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    @Column(name = "RoleId")
    private Integer RoleId;
    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int PageDirectoryAccessRuleId) { this.PageDirectoryAccessRuleId = PageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.io.Serializable;
import java.util.*;

@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosure.PageDirectoryClosurePK.class)
public class PageDirectoryClosure {
    @Id
    @Column(name = "AncestorPageDirectoryId")
    private int AncestorPageDirectoryId;
    @Id
    @Column(name = "DescendantPageDirectoryId")
    private int DescendantPageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;
    @ManyToOne
    @JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;
    @Column(name = "Distance")
    private int Distance;

    public static class PageDirectoryClosurePK implements Serializable {
        private static final long serialVersionUID = 1L;
        public int AncestorPageDirectoryId;
        public int DescendantPageDirectoryId;
        public PageDirectoryClosurePK() { }
        @Override public boolean equals(Object o) {
            if (!(o instanceof PageDirectoryClosurePK p)) return false;
            return AncestorPageDirectoryId == p.AncestorPageDirectoryId && DescendantPageDirectoryId == p.DescendantPageDirectoryId;
        }
        @Override public int hashCode() { return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId); }
    }

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int AncestorPageDirectoryId) { this.AncestorPageDirectoryId = AncestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int DescendantPageDirectoryId) { this.DescendantPageDirectoryId = DescendantPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory AncestorPageDirectory) { this.AncestorPageDirectory = AncestorPageDirectory; }
    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory DescendantPageDirectory) { this.DescendantPageDirectory = DescendantPageDirectory; }
    public int getDistance() { return Distance; }
    public void setDistance(int Distance) { this.Distance = Distance; }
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
    @Column(name = "PageDirectoryLocaleId")
    private int PageDirectoryLocaleId;
    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;
    @ManyToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    @Column(name = "LocaleId")
    private int LocaleId;
    @ManyToOne
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;
    @Column(name = "UrlPath")
    private String UrlPath;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int PageDirectoryLocaleId) { this.PageDirectoryLocaleId = PageDirectoryLocaleId; }
    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int LocaleId) { this.LocaleId = LocaleId; }
    public Locale getLocale() { return Locale; }
    public void setLocale(Locale Locale) { this.Locale = Locale; }
    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String UrlPath) { this.UrlPath = UrlPath; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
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
    @Column(name = "PageDirectoryId")
    private int PageDirectoryId;
    @OneToOne
    @JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;
    @Column(name = "Depth")
    private int Depth;
    @Column(name = "FullUrlPath")
    private String FullUrlPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int PageDirectoryId) { this.PageDirectoryId = PageDirectoryId; }
    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory PageDirectory) { this.PageDirectory = PageDirectory; }
    public int getDepth() { return Depth; }
    public void setDepth(int Depth) { this.Depth = Depth; }
    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String FullUrlPath) { this.FullUrlPath = FullUrlPath; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id
    @Column(name = "PageGroupId")
    private int PageGroupId;
    @Column(name = "GroupName")
    private String GroupName;
    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;
    @ManyToOne
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageGroup")
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();
    @OneToMany(mappedBy = "ParentPageGroup")
    private List<PageGroup> ChildPageGroups = new ArrayList<>();

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public String getGroupName() { return GroupName; }
    public void setGroupName(String GroupName) { this.GroupName = GroupName; }
    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer ParentGroupId) { this.ParentGroupId = ParentGroupId; }
    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup ParentPageGroup) { this.ParentPageGroup = ParentPageGroup; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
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
import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItem.PageGroupItemPK.class)
public class PageGroupItem {
    @Id
    @Column(name = "PageId")
    private int PageId;
    @Id
    @Column(name = "PageGroupId")
    private int PageGroupId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @ManyToOne
    @JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;
    @Column(name = "Ordering")
    private int Ordering;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public static class PageGroupItemPK implements Serializable {
        private static final long serialVersionUID = 1L;
        public int PageId;
        public int PageGroupId;
        public PageGroupItemPK() { }
        @Override public boolean equals(Object o) {
            if (!(o instanceof PageGroupItemPK p)) return false;
            return PageId == p.PageId && PageGroupId == p.PageGroupId;
        }
        @Override public int hashCode() { return Objects.hash(PageId, PageGroupId); }
    }

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int PageGroupId) { this.PageGroupId = PageGroupId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup PageGroup) { this.PageGroup = PageGroup; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.io.Serializable;
import java.util.*;

@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQuery.PagePublishStatusQueryPK.class)
public class PagePublishStatusQuery {
    @Id
    @Column(name = "PageId")
    private int PageId;
    @Id
    @Column(name = "PublishStatusQueryId")
    private short PublishStatusQueryId;
    @Column(name = "PageVersionId")
    private int PageVersionId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public static class PagePublishStatusQueryPK implements Serializable {
        private static final long serialVersionUID = 1L;
        public int PageId;
        public short PublishStatusQueryId;
        public PagePublishStatusQueryPK() { }
        @Override public boolean equals(Object o) {
            if (!(o instanceof PagePublishStatusQueryPK p)) return false;
            return PageId == p.PageId && PublishStatusQueryId == p.PublishStatusQueryId;
        }
        @Override public int hashCode() { return Objects.hash(PageId, PublishStatusQueryId); }
    }

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short PublishStatusQueryId) { this.PublishStatusQueryId = PublishStatusQueryId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTag.PageTagPK.class)
public class PageTag {
    @Id
    @Column(name = "PageId")
    private int PageId;
    @Id
    @Column(name = "TagId")
    private int TagId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @ManyToOne
    @JoinColumn(name = "TagId", insertable = false, updatable = false)
    private Tag Tag;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public static class PageTagPK implements Serializable {
        private static final long serialVersionUID = 1L;
        public int PageId;
        public int TagId;
        public PageTagPK() { }
        @Override public boolean equals(Object o) {
            if (!(o instanceof PageTagPK p)) return false;
            return PageId == p.PageId && TagId == p.TagId;
        }
        @Override public int hashCode() { return Objects.hash(PageId, TagId); }
    }

    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public Tag getTag() { return Tag; }
    public void setTag(Tag Tag) { this.Tag = Tag; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @Column(name = "PageTemplateId")
    private int PageTemplateId;
    @Column(name = "PageTypeId")
    private int PageTypeId;
    @Column(name = "FileName")
    private String FileName;
    @Column(name = "FullPath")
    private String FullPath;
    @Column(name = "Name")
    private String Name;
    @Column(name = "Description")
    private String Description;
    @Column(name = "CustomEntityDefinitionCode")
    private String CustomEntityDefinitionCode;
    @Column(name = "CustomEntityModelType")
    private String CustomEntityModelType;
    @Column(name = "IsArchived")
    private boolean IsArchived;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplate")
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();
    @OneToMany(mappedBy = "PageTemplate")
    private List<PageVersion> PageVersions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int PageTypeId) { this.PageTypeId = PageTypeId; }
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
    public boolean isIsArchived() { return IsArchived; }
    public void setIsArchived(boolean IsArchived) { this.IsArchived = IsArchived; }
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
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @Column(name = "PageTemplateRegionId")
    private int PageTemplateRegionId;
    @Column(name = "PageTemplateId")
    private int PageTemplateId;
    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    @Column(name = "Name")
    private String Name;
    @Column(name = "IsCustomEntityRegion")
    private boolean IsCustomEntityRegion;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;
    @OneToMany(mappedBy = "PageTemplateRegion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }
    public boolean isIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean IsCustomEntityRegion) { this.IsCustomEntityRegion = IsCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> PageVersionBlocks) { this.PageVersionBlocks = PageVersionBlocks; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.*;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    @Column(name = "PageVersionId")
    private int PageVersionId;
    @Column(name = "PageId")
    private int PageId;
    @ManyToOne
    @JoinColumn(name = "PageId", insertable = false, updatable = false)
    private Page Page;
    @Column(name = "PageTemplateId")
    private int PageTemplateId;
    @ManyToOne
    @JoinColumn(name = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;
    @Column(name = "DisplayVersion")
    private int DisplayVersion;
    @Column(name = "Title")
    private String Title;
    @Column(name = "MetaDescription")
    private String MetaDescription;
    @Column(name = "WorkFlowStatusId")
    private int WorkFlowStatusId;
    @Column(name = "ExcludeFromSitemap")
    private boolean ExcludeFromSitemap;
    @Column(name = "OpenGraphTitle")
    private String OpenGraphTitle;
    @Column(name = "OpenGraphDescription")
    private String OpenGraphDescription;
    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;
    @ManyToOne
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @OneToMany(mappedBy = "PageVersion")
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();
    @OneToMany(mappedBy = "PageVersion")
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public int getPageId() { return PageId; }
    public void setPageId(int PageId) { this.PageId = PageId; }
    public Page getPage() { return Page; }
    public void setPage(Page Page) { this.Page = Page; }
    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int PageTemplateId) { this.PageTemplateId = PageTemplateId; }
    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate PageTemplate) { this.PageTemplate = PageTemplate; }
    public int getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(int DisplayVersion) { this.DisplayVersion = DisplayVersion; }
    public String getTitle() { return Title; }
    public void setTitle(String Title) { this.Title = Title; }
    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String MetaDescription) { this.MetaDescription = MetaDescription; }
    public int getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(int WorkFlowStatusId) { this.WorkFlowStatusId = WorkFlowStatusId; }
    public boolean isExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(boolean ExcludeFromSitemap) { this.ExcludeFromSitemap = ExcludeFromSitemap; }
    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String OpenGraphTitle) { this.OpenGraphTitle = OpenGraphTitle; }
    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String OpenGraphDescription) { this.OpenGraphDescription = OpenGraphDescription; }
    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer OpenGraphImageId) { this.OpenGraphImageId = OpenGraphImageId; }
    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset OpenGraphImageAsset) { this.OpenGraphImageAsset = OpenGraphImageAsset; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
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
import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@Table(name = "PageVersionBlock", schema = "{{schema}}")
public class PageVersionBlock {
    @Id
    @Column(name = "PageVersionBlockId")
    private int PageVersionBlockId;
    @Column(name = "PageVersionId")
    private int PageVersionId;
    @ManyToOne
    @JoinColumn(name = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;
    @Column(name = "PageTemplateRegionId")
    private int PageTemplateRegionId;
    @ManyToOne
    @JoinColumn(name = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;
    @Column(name = "PageBlockTypeId")
    private int PageBlockTypeId;
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;
    @Column(name = "SerializedData")
    private String SerializedData;
    @Column(name = "Ordering")
    private int Ordering;
    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;
    @ManyToOne
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private int CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;
    @Column(name = "UpdateDate")
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int PageVersionBlockId) { this.PageVersionBlockId = PageVersionBlockId; }
    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int PageVersionId) { this.PageVersionId = PageVersionId; }
    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion PageVersion) { this.PageVersion = PageVersion; }
    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int PageTemplateRegionId) { this.PageTemplateRegionId = PageTemplateRegionId; }
    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion PageTemplateRegion) { this.PageTemplateRegion = PageTemplateRegion; }
    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int PageBlockTypeId) { this.PageBlockTypeId = PageBlockTypeId; }
    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType PageBlockType) { this.PageBlockType = PageBlockType; }
    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String SerializedData) { this.SerializedData = SerializedData; }
    public int getOrdering() { return Ordering; }
    public void setOrdering(int Ordering) { this.Ordering = Ordering; }
    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer PageBlockTypeTemplateId) { this.PageBlockTypeTemplateId = PageBlockTypeTemplateId; }
    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate PageBlockTypeTemplate) { this.PageBlockTypeTemplate = PageBlockTypeTemplate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime UpdateDate) { this.UpdateDate = UpdateDate; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @Column(name = "PermissionId")
    private int PermissionId;
    @Column(name = "EntityDefinitionCode")
    private String EntityDefinitionCode;
    @Column(name = "PermissionCode")
    private String PermissionCode;
    @OneToMany(mappedBy = "Permission")
    private List<RolePermission> RolePermissions = new ArrayList<>();

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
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
import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @Column(name = "RoleId")
    private int RoleId;
    @Column(name = "Title")
    private String Title;
    @Column(name = "RoleCode")
    private String RoleCode;
    @Column(name = "UserAreaCode")
    private String UserAreaCode;
    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    @OneToMany(mappedBy = "Role")
    private List<RolePermission> RolePermissions = new ArrayList<>();
    @OneToMany(mappedBy = "Role")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "Role")
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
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
import jakarta.persistence.*;
import java.io.Serializable;
import java.util.*;

@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermission.RolePermissionPK.class)
public class RolePermission {
    @Id
    @Column(name = "RoleId")
    private int RoleId;
    @Id
    @Column(name = "PermissionId")
    private int PermissionId;
    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    @ManyToOne
    @JoinColumn(name = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public static class RolePermissionPK implements Serializable {
        private static final long serialVersionUID = 1L;
        public int RoleId;
        public int PermissionId;
        public RolePermissionPK() { }
        @Override public boolean equals(Object o) {
            if (!(o instanceof RolePermissionPK p)) return false;
            return RoleId == p.RoleId && PermissionId == p.PermissionId;
        }
        @Override public int hashCode() { return Objects.hash(RoleId, PermissionId); }
    }

    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int PermissionId) { this.PermissionId = PermissionId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public Permission getPermission() { return Permission; }
    public void setPermission(Permission Permission) { this.Permission = Permission; }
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
    @Column(name = "TagId")
    private int TagId;
    @Column(name = "TagText")
    private String TagText;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; }
    public void setTagId(int TagId) { this.TagId = TagId; }
    public String getTagText() { return TagText; }
    public void setTagText(String TagText) { this.TagText = TagText; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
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
    @Column(name = "UserId")
    private int UserId;
    @Column(name = "FirstName")
    private String FirstName;
    @Column(name = "LastName")
    private String LastName;
    @Column(name = "DisplayName")
    private String DisplayName;
    @Column(name = "Email")
    private String Email;
    @Column(name = "UniqueEmail")
    private String UniqueEmail;
    @Column(name = "Username")
    private String Username;
    @Column(name = "UniqueUsername")
    private String UniqueUsername;
    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;
    @ManyToOne
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;
    @Column(name = "Password")
    private String Password;
    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;
    @Column(name = "SecurityStamp")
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
    @Column(name = "RequirePasswordChange")
    private boolean RequirePasswordChange;
    @Column(name = "RoleId")
    private int RoleId;
    @ManyToOne
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;
    @Column(name = "UserAreaCode")
    private String UserAreaCode;
    @ManyToOne
    @JoinColumn(name = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;
    @Column(name = "IsSystemAccount")
    private boolean IsSystemAccount;
    @Column(name = "AccountVerifiedDate")
    private LocalDateTime AccountVerifiedDate;
    @Column(name = "CreateDate")
    private LocalDateTime CreateDate;
    @Column(name = "CreatorId")
    private Integer CreatorId;
    @ManyToOne
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public int getUserId() { return UserId; }
    public void setUserId(int UserId) { this.UserId = UserId; }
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
    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain EmailDomain) { this.EmailDomain = EmailDomain; }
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
    public boolean isRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean RequirePasswordChange) { this.RequirePasswordChange = RequirePasswordChange; }
    public int getRoleId() { return RoleId; }
    public void setRoleId(int RoleId) { this.RoleId = RoleId; }
    public Role getRole() { return Role; }
    public void setRole(Role Role) { this.Role = Role; }
    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String UserAreaCode) { this.UserAreaCode = UserAreaCode; }
    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea UserArea) { this.UserArea = UserArea; }
    public boolean isIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(boolean IsSystemAccount) { this.IsSystemAccount = IsSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime AccountVerifiedDate) { this.AccountVerifiedDate = AccountVerifiedDate; }
    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime CreateDate) { this.CreateDate = CreateDate; }
    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer CreatorId) { this.CreatorId = CreatorId; }
    public User getCreator() { return Creator; }
    public void setCreator(User Creator) { this.Creator = Creator; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.util.*;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    @Column(name = "UserAreaCode")
    private String UserAreaCode;
    @Column(name = "Name")
    private String Name;
    @OneToMany(mappedBy = "UserArea")
    private List<User> Users = new ArrayList<>();
    @OneToMany(mappedBy = "UserArea")
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();
    @OneToMany(mappedBy = "UserArea")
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

FILE: AuthenticateUserCredentialsQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class AuthenticateUserCredentialsQuery {
    public static TypedQuery<User> AuthenticateUserCredentialsQuery(EntityManager em, String userAreaCode, String uniqueUsername) {
        TypedQuery<User> q = em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername", User.class);
        q.setParameter("userAreaCode", userAreaCode);
        q.setParameter("uniqueUsername", uniqueUsername);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: AuthenticateUserCredentialsQuery.jpql | JpqlQuery
```jpql
SELECT u FROM User u WHERE u.UserAreaCode = :userAreaCode AND u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetAllActiveLocalesQuery {
    public static TypedQuery<Locale> GetAllActiveLocalesQuery(EntityManager em) {
        return em.createQuery("SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName", Locale.class);
    }
}
```

FILE: GetAllActiveLocalesQuery.jpql | JpqlQuery
```jpql
SELECT l FROM Locale l WHERE l.IsActive = true ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetAllPageBlockTypeSummariesQuery {
    public static TypedQuery<PageBlockType> GetAllPageBlockTypeSummariesQuery(EntityManager em) {
        return em.createQuery("SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = false ORDER BY t.Name", PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.jpql | JpqlQuery
```jpql
SELECT DISTINCT t FROM PageBlockType t LEFT JOIN FETCH t.PageBlockTemplates WHERE t.IsArchived = false ORDER BY t.Name
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetAllPageDirectoryRoutesQuery {
    public static TypedQuery<PageDirectory> GetAllPageDirectoryRoutesQuery(EntityManager em) {
        return em.createQuery("SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales", PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.jpql | JpqlQuery
```jpql
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetAllPageGroupMicroSummariesQuery {
    public static Query GetAllPageGroupMicroSummariesQuery(EntityManager em) {
        return em.createQuery("SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName");
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.jpql | JpqlQuery
```jpql
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId FROM PageGroup g ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummariesQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetAllPageGroupSummariesQuery {
    public static Query GetAllPageGroupSummariesQuery(EntityManager em) {
        return em.createQuery("SELECT g, c, COUNT(i) FROM PageGroup g LEFT JOIN g.Creator c LEFT JOIN g.PageGroupItems i GROUP BY g, c ORDER BY g.GroupName");
    }
}
```

FILE: GetAllPageGroupSummariesQuery.jpql | JpqlQuery
```jpql
SELECT g, c, COUNT(i) FROM PageGroup g LEFT JOIN g.Creator c LEFT JOIN g.PageGroupItems i GROUP BY g, c ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetAllPageTemplateMicroSummariesQuery {
    public static TypedQuery<PageTemplate> GetAllPageTemplateMicroSummariesQuery(EntityManager em) {
        return em.createQuery("SELECT t FROM PageTemplate t WHERE t.IsArchived = false ORDER BY t.FileName", PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.jpql | JpqlQuery
```jpql
SELECT t FROM PageTemplate t WHERE t.IsArchived = false ORDER BY t.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageAccessRuleSetDetailsByPageIdQuery {
    public static TypedQuery<Page> GetPageAccessRuleSetDetailsByPageIdQuery(EntityManager em, int PageId) {
        TypedQuery<Page> q = em.createQuery("SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :PageId", Page.class);
        q.setParameter("PageId", PageId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.jpql | JpqlQuery
```jpql
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :PageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_Inherited.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageAccessRuleSetDetailsByPageIdQuery_Inherited {
    public static TypedQuery<PageDirectoryClosure> GetPageAccessRuleSetDetailsByPageIdQuery_Inherited(EntityManager em, int PageDirectoryId) {
        TypedQuery<PageDirectoryClosure> q = em.createQuery("SELECT DISTINCT c FROM PageDirectoryClosure c LEFT JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :PageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC", PageDirectoryClosure.class);
        q.setParameter("PageDirectoryId", PageDirectoryId);
        return q;
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_Inherited.jpql | JpqlQuery
```jpql
SELECT DISTINCT c FROM PageDirectoryClosure c LEFT JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :PageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDetailsByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageDetailsByIdQuery {
    public static TypedQuery<PageVersion> GetPageDetailsByIdQuery(EntityManager em, int PageId) {
        TypedQuery<PageVersion> q = em.createQuery("SELECT v FROM PageVersion v LEFT JOIN FETCH v.Creator LEFT JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.Page p LEFT JOIN FETCH p.Creator LEFT JOIN FETCH v.OpenGraphImageAsset oi LEFT JOIN FETCH oi.Creator WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId ORDER BY CASE WHEN v.WorkFlowStatusId = :Draft THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = :Published THEN 1 ELSE 0 END DESC, v.CreateDate DESC", PageVersion.class);
        q.setParameter("PageId", PageId);
        q.setParameter("Draft", 1);
        q.setParameter("Published", 2);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageDetailsByIdQuery.jpql | JpqlQuery
```jpql
SELECT v FROM PageVersion v LEFT JOIN FETCH v.Creator LEFT JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.Page p LEFT JOIN FETCH p.Creator LEFT JOIN FETCH v.OpenGraphImageAsset oi LEFT JOIN FETCH oi.Creator WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId ORDER BY CASE WHEN v.WorkFlowStatusId = :Draft THEN 1 ELSE 0 END DESC, CASE WHEN v.WorkFlowStatusId = :Published THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery {
    public static TypedQuery<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryIdQuery(EntityManager em, int PageDirectoryId) {
        TypedQuery<PageDirectory> q = em.createQuery("SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :PageDirectoryId", PageDirectory.class);
        q.setParameter("PageDirectoryId", PageDirectoryId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.jpql | JpqlQuery
```jpql
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :PageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_Inherited.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_Inherited {
    public static TypedQuery<PageDirectoryClosure> GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_Inherited(EntityManager em, int PageDirectoryId) {
        TypedQuery<PageDirectoryClosure> q = em.createQuery("SELECT DISTINCT c FROM PageDirectoryClosure c LEFT JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :PageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC", PageDirectoryClosure.class);
        q.setParameter("PageDirectoryId", PageDirectoryId);
        return q;
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_Inherited.jpql | JpqlQuery
```jpql
SELECT DISTINCT c FROM PageDirectoryClosure c LEFT JOIN FETCH c.AncestorPageDirectory a LEFT JOIN FETCH a.AccessRules LEFT JOIN FETCH a.PageDirectoryPath WHERE c.DescendantPageDirectoryId = :PageDirectoryId AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId AND EXISTS (SELECT r FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = c.AncestorPageDirectoryId) ORDER BY c.Distance DESC
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
import java.util.Collection;
public class GetPageDirectoryEntityMicroSummariesByIdRangeQuery {
    public static Query GetPageDirectoryEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> PageDirectoryIds) {
        Query q = em.createQuery("SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :PageDirectoryIds");
        q.setParameter("PageDirectoryIds", PageDirectoryIds);
        return q;
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```jpql
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath) FROM PageDirectory d WHERE d.PageDirectoryId IN :PageDirectoryIds
```

FILE: GetPageDirectoryTreeQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageDirectoryTreeQuery {
    public static Query GetPageDirectoryTreeQuery(EntityManager em) {
        return em.createQuery("SELECT d, c, COUNT(p) FROM PageDirectory d LEFT JOIN d.Creator c LEFT JOIN d.Pages p GROUP BY d, c");
    }
}
```

FILE: GetPageDirectoryTreeQuery.jpql | JpqlQuery
```jpql
SELECT d, c, COUNT(p) FROM PageDirectory d LEFT JOIN d.Creator c LEFT JOIN d.Pages p GROUP BY d, c
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageRegionDetailsByPageVersionIdQuery {
    public static Query GetPageRegionDetailsByPageVersionIdQuery(EntityManager em, int PageVersionId) {
        Query q = em.createQuery("SELECT s.PageTemplateRegionId, s.Name FROM PageVersion v JOIN v.PageTemplate t JOIN t.PageTemplateRegions s WHERE t.IsArchived = false AND v.PageVersionId = :PageVersionId AND s.IsCustomEntityRegion = false ORDER BY s.UpdateDate");
        q.setParameter("PageVersionId", PageVersionId);
        return q;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.jpql | JpqlQuery
```jpql
SELECT s.PageTemplateRegionId, s.Name FROM PageVersion v JOIN v.PageTemplate t JOIN t.PageTemplateRegions s WHERE t.IsArchived = false AND v.PageVersionId = :PageVersionId AND s.IsCustomEntityRegion = false ORDER BY s.UpdateDate
```

FILE: GetPageRegionDetailsByPageVersionIdQuery_Blocks.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageRegionDetailsByPageVersionIdQuery_Blocks {
    public static TypedQuery<PageVersionBlock> GetPageRegionDetailsByPageVersionIdQuery_Blocks(EntityManager em, int PageVersionId) {
        TypedQuery<PageVersionBlock> q = em.createQuery("SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId", PageVersionBlock.class);
        q.setParameter("PageVersionId", PageVersionId);
        return q;
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery_Blocks.jpql | JpqlQuery
```jpql
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
public class GetPageRenderDetailsByIdQuery {
    public static TypedQuery<PageVersion> GetPageRenderDetailsByIdQuery(EntityManager em, int PageId, short PublishStatus, LocalDateTime executionDate) {
        TypedQuery<PageVersion> q = em.createQuery("SELECT v FROM PagePublishStatusQuery p JOIN p.PageVersion v LEFT JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset LEFT JOIN FETCH v.PageTemplate WHERE p.PublishStatusQueryId = :PublishStatus AND (:PublishStatus <> 1 OR (v.Page.PublishDate IS NOT NULL AND v.Page.PublishDate <= :executionDate)) AND v.PageTemplate.IsArchived = false AND p.PageId = :PageId", PageVersion.class);
        q.setParameter("PageId", PageId);
        q.setParameter("PublishStatus", PublishStatus);
        q.setParameter("executionDate", executionDate);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.jpql | JpqlQuery
```jpql
SELECT v FROM PagePublishStatusQuery p JOIN p.PageVersion v LEFT JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset LEFT JOIN FETCH v.PageTemplate WHERE p.PublishStatusQueryId = :PublishStatus AND (:PublishStatus <> 1 OR (v.Page.PublishDate IS NOT NULL AND v.Page.PublishDate <= :executionDate)) AND v.PageTemplate.IsArchived = false AND p.PageId = :PageId
```

FILE: GetPageRenderDetailsByIdQuery_SpecificVersion.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageRenderDetailsByIdQuery_SpecificVersion {
    public static TypedQuery<PageVersion> GetPageRenderDetailsByIdQuery_SpecificVersion(EntityManager em, int PageId, int PageVersionId) {
        TypedQuery<PageVersion> q = em.createQuery("SELECT v FROM PageVersion v LEFT JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset LEFT JOIN FETCH v.PageTemplate WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId", PageVersion.class);
        q.setParameter("PageId", PageId);
        q.setParameter("PageVersionId", PageVersionId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageRenderDetailsByIdQuery_SpecificVersion.jpql | JpqlQuery
```jpql
SELECT v FROM PageVersion v LEFT JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset LEFT JOIN FETCH v.PageTemplate WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdQuery_Blocks.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageRenderDetailsByIdQuery_Blocks {
    public static TypedQuery<PageVersionBlock> GetPageRenderDetailsByIdQuery_Blocks(EntityManager em, int PageVersionId) {
        TypedQuery<PageVersionBlock> q = em.createQuery("SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId", PageVersionBlock.class);
        q.setParameter("PageVersionId", PageVersionId);
        return q;
    }
}
```

FILE: GetPageRenderDetailsByIdQuery_Blocks.jpql | JpqlQuery
```jpql
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.Collection;
public class GetPageRenderDetailsByIdRangeQuery {
    public static TypedQuery<PageVersion> GetPageRenderDetailsByIdRangeQuery(EntityManager em, Collection<Integer> PageIds, short PublishStatus, LocalDateTime executionDate) {
        TypedQuery<PageVersion> q = em.createQuery("SELECT v FROM PagePublishStatusQuery p JOIN p.PageVersion v LEFT JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset LEFT JOIN FETCH v.PageTemplate WHERE p.PublishStatusQueryId = :PublishStatus AND (:PublishStatus <> 1 OR (v.Page.PublishDate IS NOT NULL AND v.Page.PublishDate <= :executionDate)) AND v.PageTemplate.IsArchived = false AND p.PageId IN :PageIds", PageVersion.class);
        q.setParameter("PageIds", PageIds);
        q.setParameter("PublishStatus", PublishStatus);
        q.setParameter("executionDate", executionDate);
        return q;
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.jpql | JpqlQuery
```jpql
SELECT v FROM PagePublishStatusQuery p JOIN p.PageVersion v LEFT JOIN FETCH v.Page LEFT JOIN FETCH v.OpenGraphImageAsset LEFT JOIN FETCH v.PageTemplate WHERE p.PublishStatusQueryId = :PublishStatus AND (:PublishStatus <> 1 OR (v.Page.PublishDate IS NOT NULL AND v.Page.PublishDate <= :executionDate)) AND v.PageTemplate.IsArchived = false AND p.PageId IN :PageIds
```

FILE: GetPageRenderDetailsByIdRangeQuery_Blocks.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
import java.util.Collection;
public class GetPageRenderDetailsByIdRangeQuery_Blocks {
    public static TypedQuery<PageVersionBlock> GetPageRenderDetailsByIdRangeQuery_Blocks(EntityManager em, Collection<Integer> versionIds) {
        TypedQuery<PageVersionBlock> q = em.createQuery("SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :versionIds", PageVersionBlock.class);
        q.setParameter("versionIds", versionIds);
        return q;
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery_Blocks.jpql | JpqlQuery
```jpql
SELECT b FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId IN :versionIds
```

FILE: GetPageRenderSummaryByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
public class GetPageRenderSummaryByIdQuery {
    public static TypedQuery<PageVersion> GetPageRenderSummaryByIdQuery(EntityManager em, int PageId, short PublishStatus, LocalDateTime executionDate) {
        TypedQuery<PageVersion> q = em.createQuery("SELECT v FROM PagePublishStatusQuery p JOIN p.PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE p.PublishStatusQueryId = :PublishStatus AND (:PublishStatus <> 1 OR (v.Page.PublishDate IS NOT NULL AND v.Page.PublishDate <= :executionDate)) AND v.PageTemplate.IsArchived = false AND p.PageId = :PageId", PageVersion.class);
        q.setParameter("PageId", PageId);
        q.setParameter("PublishStatus", PublishStatus);
        q.setParameter("executionDate", executionDate);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.jpql | JpqlQuery
```jpql
SELECT v FROM PagePublishStatusQuery p JOIN p.PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE p.PublishStatusQueryId = :PublishStatus AND (:PublishStatus <> 1 OR (v.Page.PublishDate IS NOT NULL AND v.Page.PublishDate <= :executionDate)) AND v.PageTemplate.IsArchived = false AND p.PageId = :PageId
```

FILE: GetPageRenderSummaryByIdQuery_SpecificVersion.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageRenderSummaryByIdQuery_SpecificVersion {
    public static TypedQuery<PageVersion> GetPageRenderSummaryByIdQuery_SpecificVersion(EntityManager em, int PageId, int PageVersionId) {
        TypedQuery<PageVersion> q = em.createQuery("SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId", PageVersion.class);
        q.setParameter("PageId", PageId);
        q.setParameter("PageVersionId", PageVersionId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageRenderSummaryByIdQuery_SpecificVersion.jpql | JpqlQuery
```jpql
SELECT v FROM PageVersion v LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :PageId AND v.PageVersionId = :PageVersionId
```

FILE: GetPageRouteLookupQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageRouteLookupQuery {
    public static TypedQuery<Page> GetPageRouteLookupQuery(EntityManager em) {
        return em.createQuery("SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules", Page.class);
    }
}
```

FILE: GetPageRouteLookupQuery.jpql | JpqlQuery
```jpql
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules
```

FILE: GetPageRouteLookupQuery_PageVersions.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageRouteLookupQuery_PageVersions {
    public static Query GetPageRouteLookupQuery_PageVersions(EntityManager em) {
        return em.createQuery("SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false");
    }
}
```

FILE: GetPageRouteLookupQuery_PageVersions.jpql | JpqlQuery
```jpql
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId FROM PageVersion v WHERE v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookupQuery_PageTemplates.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageRouteLookupQuery_PageTemplates {
    public static Query GetPageRouteLookupQuery_PageTemplates(EntityManager em) {
        return em.createQuery("SELECT t.PageTemplateId, CASE WHEN SUM(CASE WHEN r.IsCustomEntityRegion = false THEN 1 ELSE 0 END) > 0 THEN TRUE ELSE FALSE END, CASE WHEN SUM(CASE WHEN r.IsCustomEntityRegion = true THEN 1 ELSE 0 END) > 0 THEN TRUE ELSE FALSE END FROM PageTemplate t LEFT JOIN t.PageTemplateRegions r WHERE t.IsArchived = false GROUP BY t.PageTemplateId");
    }
}
```

FILE: GetPageRouteLookupQuery_PageTemplates.jpql | JpqlQuery
```jpql
SELECT t.PageTemplateId, CASE WHEN SUM(CASE WHEN r.IsCustomEntityRegion = false THEN 1 ELSE 0 END) > 0 THEN TRUE ELSE FALSE END, CASE WHEN SUM(CASE WHEN r.IsCustomEntityRegion = true THEN 1 ELSE 0 END) > 0 THEN TRUE ELSE FALSE END FROM PageTemplate t LEFT JOIN t.PageTemplateRegions r WHERE t.IsArchived = false GROUP BY t.PageTemplateId
```

FILE: GetPageRouteLookupQuery_AccessRules.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageRouteLookupQuery_AccessRules {
    public static TypedQuery<PageAccessRule> GetPageRouteLookupQuery_AccessRules(EntityManager em) {
        return em.createQuery("SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId", PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupQuery_AccessRules.jpql | JpqlQuery
```jpql
SELECT r FROM PageAccessRule r ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
import java.util.Collection;
public class GetPageSummariesByIdRangeQuery {
    public static TypedQuery<Page> GetPageSummariesByIdRangeQuery(EntityManager em, Collection<Integer> PageIds) {
        TypedQuery<Page> q = em.createQuery("SELECT p FROM PagePublishStatusQuery q JOIN q.Page p LEFT JOIN FETCH p.Creator WHERE q.PublishStatusQueryId = :Latest AND q.PageVersion.PageTemplate.IsArchived = false AND q.PageId IN :PageIds", Page.class);
        q.setParameter("Latest", (short)0);
        q.setParameter("PageIds", PageIds);
        return q;
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.jpql | JpqlQuery
```jpql
SELECT p FROM PagePublishStatusQuery q JOIN q.Page p LEFT JOIN FETCH p.Creator WHERE q.PublishStatusQueryId = :Latest AND q.PageVersion.PageTemplate.IsArchived = false AND q.PageId IN :PageIds
```

FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageTemplateDetailsByIdQuery {
    public static TypedQuery<PageTemplate> GetPageTemplateDetailsByIdQuery(EntityManager em, int PageTemplateId) {
        TypedQuery<PageTemplate> q = em.createQuery("SELECT t FROM PageTemplate t WHERE t.PageTemplateId = :PageTemplateId", PageTemplate.class);
        q.setParameter("PageTemplateId", PageTemplateId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.jpql | JpqlQuery
```jpql
SELECT t FROM PageTemplate t WHERE t.PageTemplateId = :PageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
import java.util.Collection;
public class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery {
    public static Query GetPageVersionBlockEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> PageVersionBlockIds) {
        Query q = em.createQuery("SELECT b.PageVersionBlockId, v.PageId, v.Title, CASE WHEN COUNT(q) = 0 THEN TRUE ELSE FALSE END FROM PageVersionBlock b JOIN b.PageVersion v LEFT JOIN v.PagePublishStatusQueries q WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId IN :PageVersionBlockIds GROUP BY b.PageVersionBlockId, v.PageId, v.Title");
        q.setParameter("PageVersionBlockIds", PageVersionBlockIds);
        return q;
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```jpql
SELECT b.PageVersionBlockId, v.PageId, v.Title, CASE WHEN COUNT(q) = 0 THEN TRUE ELSE FALSE END FROM PageVersionBlock b JOIN b.PageVersion v LEFT JOIN v.PagePublishStatusQueries q WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId IN :PageVersionBlockIds GROUP BY b.PageVersionBlockId, v.PageId, v.Title
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageVersionBlockRenderDetailsByIdQuery {
    public static Query GetPageVersionBlockRenderDetailsByIdQuery(EntityManager em, int PageVersionBlockId) {
        Query q = em.createQuery("SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :PageVersionBlockId");
        q.setParameter("PageVersionBlockId", PageVersionBlockId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.jpql | JpqlQuery
```jpql
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionBlockId = :PageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_OrderedBlockIds.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageVersionBlockRenderDetailsByIdQuery_OrderedBlockIds {
    public static Query GetPageVersionBlockRenderDetailsByIdQuery_OrderedBlockIds(EntityManager em, int PageVersionId, int PageTemplateRegionId) {
        Query q = em.createQuery("SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId AND b.PageTemplateRegionId = :PageTemplateRegionId ORDER BY b.Ordering");
        q.setParameter("PageVersionId", PageVersionId);
        q.setParameter("PageTemplateRegionId", PageTemplateRegionId);
        return q;
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_OrderedBlockIds.jpql | JpqlQuery
```jpql
SELECT b.PageVersionBlockId FROM PageVersionBlock b WHERE b.PageBlockType.IsArchived = false AND b.PageVersionId = :PageVersionId AND b.PageTemplateRegionId = :PageTemplateRegionId ORDER BY b.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
import java.util.Collection;
public class GetPageVersionEntityMicroSummariesByIdRangeQuery {
    public static Query GetPageVersionEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> PageVersionIds) {
        Query q = em.createQuery("SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN COUNT(q) = 0 THEN TRUE ELSE FALSE END FROM PageVersion v LEFT JOIN v.PagePublishStatusQueries q WHERE v.PageVersionId IN :PageVersionIds GROUP BY v.PageVersionId, v.PageId, v.Title");
        q.setParameter("PageVersionIds", PageVersionIds);
        return q;
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```jpql
SELECT v.PageVersionId, v.PageId, v.Title, CASE WHEN COUNT(q) = 0 THEN TRUE ELSE FALSE END FROM PageVersion v LEFT JOIN v.PagePublishStatusQueries q WHERE v.PageVersionId IN :PageVersionIds GROUP BY v.PageVersionId, v.PageId, v.Title
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetPageVersionSummariesByPageIdQuery {
    public static TypedQuery<PageVersion> GetPageVersionSummariesByPageIdQuery(EntityManager em, int id) {
        TypedQuery<PageVersion> q = em.createQuery("SELECT v FROM PageVersion v LEFT JOIN FETCH v.Creator LEFT JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = :Draft THEN 1 ELSE 0 END DESC, v.CreateDate DESC", PageVersion.class);
        q.setParameter("id", id);
        q.setParameter("Draft", 1);
        return q;
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.jpql | JpqlQuery
```jpql
SELECT v FROM PageVersion v LEFT JOIN FETCH v.Creator LEFT JOIN FETCH v.PageTemplate LEFT JOIN FETCH v.OpenGraphImageAsset WHERE v.PageTemplate.IsArchived = false AND v.PageId = :id ORDER BY CASE WHEN v.WorkFlowStatusId = :Draft THEN 1 ELSE 0 END DESC, v.CreateDate DESC
```

FILE: GetRoleDetailsByRoleCodeQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetRoleDetailsByRoleCodeQuery {
    public static Query GetRoleDetailsByRoleCodeQuery(EntityManager em) {
        return em.createQuery("SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL");
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.jpql | JpqlQuery
```jpql
SELECT r.RoleCode, r.RoleId FROM Role r WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetUpdateCurrentUserCommandByIdQuery {
    public static Query GetUpdateCurrentUserCommandByIdQuery(EntityManager em, int userId) {
        Query q = em.createQuery("SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId");
        q.setParameter("userId", userId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.jpql | JpqlQuery
```jpql
SELECT u.Email, u.FirstName, u.LastName FROM User u WHERE u.IsSystemAccount = false AND u.DeletedDate IS NULL AND u.DeactivatedDate IS NULL AND u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetUpdatePageAccessRuleSetCommandByIdQuery {
    public static TypedQuery<Page> GetUpdatePageAccessRuleSetCommandByIdQuery(EntityManager em, int Id) {
        TypedQuery<Page> q = em.createQuery("SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :Id", Page.class);
        q.setParameter("Id", Id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```jpql
SELECT DISTINCT p FROM Page p LEFT JOIN FETCH p.AccessRules WHERE p.PageId = :Id
```

FILE: GetUpdatePageCommandByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetUpdatePageCommandByIdQuery {
    public static TypedQuery<Page> GetUpdatePageCommandByIdQuery(EntityManager em, int Id) {
        TypedQuery<Page> q = em.createQuery("SELECT p FROM Page p WHERE p.PageId = :Id", Page.class);
        q.setParameter("Id", Id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.jpql | JpqlQuery
```jpql
SELECT p FROM Page p WHERE p.PageId = :Id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery {
    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery(EntityManager em, int Id) {
        TypedQuery<PageDirectory> q = em.createQuery("SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :Id", PageDirectory.class);
        q.setParameter("Id", Id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```jpql
SELECT DISTINCT d FROM PageDirectory d LEFT JOIN FETCH d.AccessRules WHERE d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetUpdatePageDirectoryCommandByIdQuery {
    public static TypedQuery<PageDirectory> GetUpdatePageDirectoryCommandByIdQuery(EntityManager em, int Id) {
        TypedQuery<PageDirectory> q = em.createQuery("SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id", PageDirectory.class);
        q.setParameter("Id", Id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.jpql | JpqlQuery
```jpql
SELECT d FROM PageDirectory d WHERE d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetUpdatePageDraftVersionCommandByIdQuery {
    public static Query GetUpdatePageDraftVersionCommandByIdQuery(EntityManager em, int Id) {
        Query q = em.createQuery("SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = true THEN FALSE ELSE TRUE END, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :Id AND v.WorkFlowStatusId = :Draft");
        q.setParameter("Id", Id);
        q.setParameter("Draft", 1);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.jpql | JpqlQuery
```jpql
SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId, CASE WHEN v.ExcludeFromSitemap = true THEN FALSE ELSE TRUE END, v.Title FROM PageVersion v WHERE v.PageTemplate.IsArchived = false AND v.PageId = :Id AND v.WorkFlowStatusId = :Draft
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetUpdatePageVersionBlockCommandByIdQuery {
    public static Query GetUpdatePageVersionBlockCommandByIdQuery(EntityManager em, int Id) {
        Query q = em.createQuery("SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :Id");
        q.setParameter("Id", Id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.jpql | JpqlQuery
```jpql
SELECT b, b.PageBlockType.FileName FROM PageVersionBlock b WHERE b.PageVersionBlockId = :Id
```

FILE: GetUpdateUserCommandByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetUpdateUserCommandByIdQuery {
    public static TypedQuery<User> GetUpdateUserCommandByIdQuery(EntityManager em, int Id) {
        TypedQuery<User> q = em.createQuery("SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :Id", User.class);
        q.setParameter("Id", Id);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.jpql | JpqlQuery
```jpql
SELECT u FROM User u WHERE u.DeletedDate IS NULL AND u.IsSystemAccount = false AND u.UserId = :Id
```

FILE: GetUserDetailsByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetUserDetailsByIdQuery {
    public static TypedQuery<User> GetUserDetailsByIdQuery(EntityManager em, int UserId) {
        TypedQuery<User> q = em.createQuery("SELECT u FROM User u LEFT JOIN FETCH u.Creator LEFT JOIN FETCH u.Role WHERE u.UserId = :UserId", User.class);
        q.setParameter("UserId", UserId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUserDetailsByIdQuery.jpql | JpqlQuery
```jpql
SELECT u FROM User u LEFT JOIN FETCH u.Creator LEFT JOIN FETCH u.Role WHERE u.UserId = :UserId
```

FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetUserMicroSummaryByEmailQuery {
    public static TypedQuery<User> GetUserMicroSummaryByEmailQuery(EntityManager em, String UserAreaCode, String email) {
        TypedQuery<User> q = em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.Email = :email", User.class);
        q.setParameter("UserAreaCode", UserAreaCode);
        q.setParameter("email", email);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.jpql | JpqlQuery
```jpql
SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.Email = :email
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetUserMicroSummaryByIdQuery {
    public static TypedQuery<User> GetUserMicroSummaryByIdQuery(EntityManager em, int UserId) {
        TypedQuery<User> q = em.createQuery("SELECT u FROM User u WHERE u.UserId = :UserId", User.class);
        q.setParameter("UserId", UserId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.jpql | JpqlQuery
```jpql
SELECT u FROM User u WHERE u.UserId = :UserId
```

FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetUserMicroSummaryByUsernameQuery {
    public static TypedQuery<User> GetUserMicroSummaryByUsernameQuery(EntityManager em, String UserAreaCode, String uniqueUsername) {
        TypedQuery<User> q = em.createQuery("SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.UniqueUsername = :uniqueUsername", User.class);
        q.setParameter("UserAreaCode", UserAreaCode);
        q.setParameter("uniqueUsername", uniqueUsername);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.jpql | JpqlQuery
```jpql
SELECT u FROM User u WHERE u.UserAreaCode = :UserAreaCode AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class GetUserSummaryByIdQuery {
    public static TypedQuery<User> GetUserSummaryByIdQuery(EntityManager em, int UserId) {
        TypedQuery<User> q = em.createQuery("SELECT u FROM User u LEFT JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :UserId", User.class);
        q.setParameter("UserId", UserId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: GetUserSummaryByIdQuery.jpql | JpqlQuery
```jpql
SELECT u FROM User u LEFT JOIN FETCH u.Role LEFT JOIN FETCH u.Creator WHERE u.UserId = :UserId
```

FILE: ValidateUserAccountVerificationByEmailQuery.java | JavaQuery
```java
package Shop;
import jakarta.persistence.*;
public class ValidateUserAccountVerificationByEmailQuery {
    public static Query ValidateUserAccountVerificationByEmailQuery(EntityManager em, int userId) {
        Query q = em.createQuery("SELECT u.Email FROM User u WHERE u.UserId = :userId");
        q.setParameter("userId", userId);
        q.setMaxResults(1);
        return q;
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.jpql | JpqlQuery
```jpql
SELECT u.Email FROM User u WHERE u.UserId = :userId
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (GPT-5.1)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input C# DbContext, map classes, and query-handler plumbing were translated into JPA entities and query methods; only active database-access expressions were emitted as query methods, except that missing or commented query bodies whose results are still consumed in the supplied code (page regions, page render status branches, and render-range pages) were reconstructed from the supplied comments.",
    "Handlers containing more than one distinct database query were split into additional query classes and JPQL files with a descriptive suffix; a single handler query with two mutually exclusive branches was likewise split.",
    "Cofoundry WorkFlowStatus numeric values were assumed to be Draft = 1 and Published = 2, PublishStatusQuery.Latest = 0 and Published = 1, and PreferPublished = 2.",
    "FilterByStatus was assumed to add the publish-date condition only for PublishStatusQuery.Published, namely that Page.PublishDate is non-null and not after the execution date; the JPQL implements this through the status test.",
    "Projection query methods return Jakarta Persistence Query objects with Object[]-style selections because the C# projection DTO types are not part of the translated class set. Values supplied from in-memory domain definitions rather than the database (for example entity-definition names/codes) were omitted from projections.",
    "Collection Include operations that would cause duplicate roots or first-row truncation were represented through normal JPA relationships, which EclipseLink can load lazily; to-many fetch joins were retained where they do not conflict with ordering or single-row limits.",
    "All tables were mapped with schema {{schema}} and explicit column names, including the renamed columns ImageCropAnchorLocationId and ParentPageGroupId. Composite keys use nested serializable IdClass implementations, and relationships sharing a scalar foreign-key column are read-only on the association side to avoid duplicate writable mappings.",
    "Nullable CLR reference/value types were mapped to nullable Java wrapper types and LocalDateTime; non-nullable values use Java primitives. No persistence.xml, schema generation, or validation was added.",
    "Parameter names follow the names used by the source query expressions where they are explicit; CQRS query properties retain their source spelling, such as PageId and UserAreaCode."
  ]
}
```