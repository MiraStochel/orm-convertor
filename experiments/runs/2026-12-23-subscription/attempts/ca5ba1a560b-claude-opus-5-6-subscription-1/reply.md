FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId", nullable = false)
    private int EmailDomainId;

    @Column(name = "Name", nullable = false, length = 255)
    private String Name = "";

    @Column(name = "NameHash", nullable = false)
    private byte[] NameHash = new byte[0];

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain", fetch = FetchType.LAZY)
    private List<User> Users = new ArrayList<>();

    public int getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(int value) { this.EmailDomainId = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] value) { this.NameHash = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> value) { this.Users = value; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId", nullable = false)
    private int ImageAssetId;

    @Column(name = "FileName", nullable = false, length = 130)
    private String FileName = "";

    @Column(name = "FileNameOnDisk", nullable = false, length = 50)
    private String FileNameOnDisk = "";

    @Column(name = "FileExtension", nullable = false, length = 30)
    private String FileExtension = "";

    @Column(name = "VerificationToken", nullable = false, length = 6)
    private String VerificationToken = "";

    @Column(name = "WidthInPixels", nullable = false)
    private int WidthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private int HeightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(name = "Title", nullable = false, length = 130)
    private String Title = "";

    @Column(name = "FileSizeInBytes", nullable = false)
    private long FileSizeInBytes;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime FileUpdateDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "UpdaterId", nullable = false)
    private int UpdaterId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UpdaterId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Updater;

    @OneToMany(mappedBy = "ImageAsset", fetch = FetchType.LAZY)
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ImageAsset", fetch = FetchType.LAZY)
    private List<ImageAssetTag> ImageAssetTags = new ArrayList<>();

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }

    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String value) { this.FileNameOnDisk = value; }

    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String value) { this.FileExtension = value; }

    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String value) { this.VerificationToken = value; }

    public int getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(int value) { this.WidthInPixels = value; }

    public int getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(int value) { this.HeightInPixels = value; }

    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer value) { this.DefaultAnchorLocation = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }

    public long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(long value) { this.FileSizeInBytes = value; }

    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime value) { this.FileUpdateDate = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public int getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(int value) { this.UpdaterId = value; }

    public User getUpdater() { return Updater; }
    public void setUpdater(User value) { this.Updater = value; }

    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) { this.ImageAssetGroupItems = value; }

    public List<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(List<ImageAssetTag> value) { this.ImageAssetTags = value; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId", nullable = false)
    private int ImageAssetGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName = "";

    @Column(name = "ParentImageAssetGroupId")
    private Integer ParentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", referencedColumnName = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "ImageAssetGroup", fetch = FetchType.LAZY)
    private List<ImageAssetGroupItem> ImageAssetGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentImageAssetGroup", fetch = FetchType.LAZY)
    private List<ImageAssetGroup> ChildImageAssetGroups = new ArrayList<>();

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { this.ImageAssetGroupId = value; }

    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { this.GroupName = value; }

    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer value) { this.ParentImageAssetGroupId = value; }

    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup value) { this.ParentImageAssetGroup = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public List<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(List<ImageAssetGroupItem> value) { this.ImageAssetGroupItems = value; }

    public List<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(List<ImageAssetGroup> value) { this.ChildImageAssetGroups = value; }
}
```

FILE: ImageAssetGroupItemId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemId implements Serializable {
    private static final long serialVersionUID = 1L;

    private int ImageAssetId;
    private int ImageAssetGroupId;

    public ImageAssetGroupItemId() {
    }

    public ImageAssetGroupItemId(int imageAssetId, int imageAssetGroupId) {
        this.ImageAssetId = imageAssetId;
        this.ImageAssetGroupId = imageAssetGroupId;
    }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { this.ImageAssetGroupId = value; }

    @Override
    public boolean equals(Object other) {
        return other instanceof ImageAssetGroupItemId that
            && ImageAssetId == that.ImageAssetId
            && ImageAssetGroupId == that.ImageAssetGroupId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(ImageAssetId, ImageAssetGroupId);
    }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetGroupItemId.class)
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
public class ImageAssetGroupItem {
    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "ImageAssetGroupId", nullable = false)
    private int ImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetGroupId", referencedColumnName = "ImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }

    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { this.ImageAsset = value; }

    public int getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(int value) { this.ImageAssetGroupId = value; }

    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup value) { this.ImageAssetGroup = value; }

    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { this.Ordering = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: ImageAssetTagId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagId implements Serializable {
    private static final long serialVersionUID = 1L;

    private int ImageAssetId;
    private int TagId;

    public ImageAssetTagId() {
    }

    public ImageAssetTagId(int imageAssetId, int tagId) {
        this.ImageAssetId = imageAssetId;
        this.TagId = tagId;
    }

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }

    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }

    @Override
    public boolean equals(Object other) {
        return other instanceof ImageAssetTagId that
            && ImageAssetId == that.ImageAssetId
            && TagId == that.TagId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(ImageAssetId, TagId);
    }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(ImageAssetTagId.class)
@Table(name = "ImageAssetTag", schema = "{{schema}}")
public class ImageAssetTag {
    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private int ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ImageAssetId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "TagId", nullable = false)
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", referencedColumnName = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public int getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(int value) { this.ImageAssetId = value; }

    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { this.ImageAsset = value; }

    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }

    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { this.Tag = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId", nullable = false)
    private int LocaleId;

    @Column(name = "ParentLocaleId")
    private Integer ParentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;

    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String IETFLanguageTag = "";

    @Column(name = "LocaleName", nullable = false, length = 64)
    private String LocaleName = "";

    @Column(name = "IsActive", nullable = false)
    private boolean IsActive;

    @OneToMany(mappedBy = "ParentLocale", fetch = FetchType.LAZY)
    private List<Locale> ChildLocales = new ArrayList<>();

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { this.LocaleId = value; }

    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer value) { this.ParentLocaleId = value; }

    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale value) { this.ParentLocale = value; }

    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String value) { this.IETFLanguageTag = value; }

    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String value) { this.LocaleName = value; }

    public boolean getIsActive() { return IsActive; }
    public void setIsActive(boolean value) { this.IsActive = value; }

    public List<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(List<Locale> value) { this.ChildLocales = value; }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId", nullable = false)
    private int PageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath = "";

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false, length = 1)
    private String PublishStatusCode = "";

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private int AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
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

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { this.LocaleId = value; }

    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { this.Locale = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }

    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { this.PageTypeId = value; }

    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { this.CustomEntityDefinitionCode = value; }

    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String value) { this.PublishStatusCode = value; }

    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime value) { this.PublishDate = value; }

    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime value) { this.LastPublishDate = value; }

    public int getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int value) { this.AccessRuleViolationActionId = value; }

    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { this.UserAreaCodeForSignInRedirect = value; }

    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { this.UserAreaForSignInRedirect = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> value) { this.PageGroupItems = value; }

    public List<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(List<PageTag> value) { this.PageTags = value; }

    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> value) { this.PageVersions = value; }

    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) { this.PagePublishStatusQueries = value; }

    public List<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageAccessRule> value) { this.AccessRules = value; }

    public int GetId() {
        return PageId;
    }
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
    @Column(name = "PageAccessRuleId", nullable = false)
    private int PageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public int getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(int value) { this.PageAccessRuleId = value; }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { this.RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public int GetId() {
        return PageAccessRuleId;
    }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name = "";

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName = "";

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType", fetch = FetchType.LAZY)
    private List<PageBlockTypeTemplate> PageBlockTemplates = new ArrayList<>();

    @OneToMany(mappedBy = "PageBlockType", fetch = FetchType.LAZY)
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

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

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public List<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(List<PageBlockTypeTemplate> value) { this.PageBlockTemplates = value; }

    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { this.PageVersionBlocks = value; }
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
    @Column(name = "PageBlockTypeTemplateId", nullable = false)
    private int PageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name = "";

    @Column(name = "Description")
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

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

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer ParentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @Column(name = "Name", length = 200)
    private String Name;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath = "";

    // The column allows NULL although the source property is a non-nullable int.
    @Column(name = "AccessRuleViolationActionId")
    private Integer AccessRuleViolationActionId = 0;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3)
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private List<Page> Pages = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectory> ChildPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryLocale> PageDirectoryLocales = new ArrayList<>();

    @OneToMany(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> AccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "DescendantPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryClosure> AncestorPageDirectories = new ArrayList<>();

    @OneToMany(mappedBy = "AncestorPageDirectory", fetch = FetchType.LAZY)
    private List<PageDirectoryClosure> DescendantPageDirectories = new ArrayList<>();

    @OneToOne(mappedBy = "PageDirectory", fetch = FetchType.LAZY)
    private PageDirectoryPath PageDirectoryPath;

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public Integer getParentPageDirectoryId() { return ParentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer value) { this.ParentPageDirectoryId = value; }

    public PageDirectory getParentPageDirectory() { return ParentPageDirectory; }
    public void setParentPageDirectory(PageDirectory value) { this.ParentPageDirectory = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }

    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer value) { this.AccessRuleViolationActionId = value; }

    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { this.UserAreaCodeForSignInRedirect = value; }

    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { this.UserAreaForSignInRedirect = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public List<Page> getPages() { return Pages; }
    public void setPages(List<Page> value) { this.Pages = value; }

    public List<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(List<PageDirectory> value) { this.ChildPageDirectories = value; }

    public List<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(List<PageDirectoryLocale> value) { this.PageDirectoryLocales = value; }

    public List<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(List<PageDirectoryAccessRule> value) { this.AccessRules = value; }

    public List<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(List<PageDirectoryClosure> value) { this.AncestorPageDirectories = value; }

    public List<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(List<PageDirectoryClosure> value) { this.DescendantPageDirectories = value; }

    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath value) { this.PageDirectoryPath = value; }

    public int GetId() {
        return PageDirectoryId;
    }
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
    @Column(name = "PageDirectoryAccessRuleId", nullable = false)
    private int PageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int value) { this.PageDirectoryAccessRuleId = value; }

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { this.RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public int GetId() {
        return PageDirectoryAccessRuleId;
    }
}
```

FILE: PageDirectoryClosureId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureId implements Serializable {
    private static final long serialVersionUID = 1L;

    private int AncestorPageDirectoryId;
    private int DescendantPageDirectoryId;

    public PageDirectoryClosureId() {
    }

    public PageDirectoryClosureId(int ancestorPageDirectoryId, int descendantPageDirectoryId) {
        this.AncestorPageDirectoryId = ancestorPageDirectoryId;
        this.DescendantPageDirectoryId = descendantPageDirectoryId;
    }

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { this.AncestorPageDirectoryId = value; }

    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { this.DescendantPageDirectoryId = value; }

    @Override
    public boolean equals(Object other) {
        return other instanceof PageDirectoryClosureId that
            && AncestorPageDirectoryId == that.AncestorPageDirectoryId
            && DescendantPageDirectoryId == that.DescendantPageDirectoryId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(AncestorPageDirectoryId, DescendantPageDirectoryId);
    }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@IdClass(PageDirectoryClosureId.class)
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
public class PageDirectoryClosure {
    @Id
    @Column(name = "AncestorPageDirectoryId", nullable = false)
    private int AncestorPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "AncestorPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @Id
    @Column(name = "DescendantPageDirectoryId", nullable = false)
    private int DescendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "DescendantPageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    @Column(name = "Distance", nullable = false)
    private int Distance;

    public int getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int value) { this.AncestorPageDirectoryId = value; }

    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory value) { this.AncestorPageDirectory = value; }

    public int getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int value) { this.DescendantPageDirectoryId = value; }

    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory value) { this.DescendantPageDirectory = value; }

    public int getDistance() { return Distance; }
    public void setDistance(int value) { this.Distance = value; }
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
    @Column(name = "PageDirectoryLocaleId", nullable = false)
    private int PageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId", nullable = false)
    private int LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", referencedColumnName = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 64)
    private String UrlPath = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public int getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int value) { this.PageDirectoryLocaleId = value; }

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public int getLocaleId() { return LocaleId; }
    public void setLocaleId(int value) { this.LocaleId = value; }

    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { this.Locale = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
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
    @Column(name = "PageDirectoryId", nullable = false)
    private int PageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageDirectoryId", referencedColumnName = "PageDirectoryId", insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "Depth", nullable = false)
    private int Depth;

    @Column(name = "FullUrlPath", nullable = false)
    private String FullUrlPath = "";

    public int getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(int value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public int getDepth() { return Depth; }
    public void setDepth(int value) { this.Depth = value; }

    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String value) { this.FullUrlPath = value; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId", nullable = false)
    private int PageGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName = "";

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", referencedColumnName = "PageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup", fetch = FetchType.LAZY)
    private List<PageGroupItem> PageGroupItems = new ArrayList<>();

    @OneToMany(mappedBy = "ParentPageGroup", fetch = FetchType.LAZY)
    private List<PageGroup> ChildPageGroups = new ArrayList<>();

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { this.PageGroupId = value; }

    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { this.GroupName = value; }

    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer value) { this.ParentGroupId = value; }

    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup value) { this.ParentPageGroup = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public List<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(List<PageGroupItem> value) { this.PageGroupItems = value; }

    public List<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(List<PageGroup> value) { this.ChildPageGroups = value; }
}
```

FILE: PageGroupItemId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemId implements Serializable {
    private static final long serialVersionUID = 1L;

    private int PageId;
    private int PageGroupId;

    public PageGroupItemId() {
    }

    public PageGroupItemId(int pageId, int pageGroupId) {
        this.PageId = pageId;
        this.PageGroupId = pageGroupId;
    }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { this.PageGroupId = value; }

    @Override
    public boolean equals(Object other) {
        return other instanceof PageGroupItemId that
            && PageId == that.PageId
            && PageGroupId == that.PageGroupId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PageId, PageGroupId);
    }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(PageGroupItemId.class)
@Table(name = "PageGroupItem", schema = "{{schema}}")
public class PageGroupItem {
    @Id
    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "PageGroupId", nullable = false)
    private int PageGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageGroupId", referencedColumnName = "PageGroupId", insertable = false, updatable = false)
    private PageGroup PageGroup;

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }

    public int getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(int value) { this.PageGroupId = value; }

    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup value) { this.PageGroup = value; }

    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { this.Ordering = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: PagePublishStatusQueryId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PagePublishStatusQueryId implements Serializable {
    private static final long serialVersionUID = 1L;

    private int PageId;
    private short PublishStatusQueryId;

    public PagePublishStatusQueryId() {
    }

    public PagePublishStatusQueryId(int pageId, short publishStatusQueryId) {
        this.PageId = pageId;
        this.PublishStatusQueryId = publishStatusQueryId;
    }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short value) { this.PublishStatusQueryId = value; }

    @Override
    public boolean equals(Object other) {
        return other instanceof PagePublishStatusQueryId that
            && PageId == that.PageId
            && PublishStatusQueryId == that.PublishStatusQueryId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PageId, PublishStatusQueryId);
    }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@IdClass(PagePublishStatusQueryId.class)
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
public class PagePublishStatusQuery {
    @Id
    @Column(name = "PageId", nullable = false)
    private int PageId;

    @Id
    @Column(name = "PublishStatusQueryId", nullable = false)
    private short PublishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", referencedColumnName = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(short value) { this.PublishStatusQueryId = value; }

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }

    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { this.PageVersion = value; }
}
```

FILE: PageTagId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageTagId implements Serializable {
    private static final long serialVersionUID = 1L;

    private int PageId;
    private int TagId;

    public PageTagId() {
    }

    public PageTagId(int pageId, int tagId) {
        this.PageId = pageId;
        this.TagId = tagId;
    }

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }

    @Override
    public boolean equals(Object other) {
        return other instanceof PageTagId that
            && PageId == that.PageId
            && TagId == that.TagId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(PageId, TagId);
    }
}
```

FILE: PageTag.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

@Entity
@IdClass(PageTagId.class)
@Table(name = "PageTag", schema = "{{schema}}")
public class PageTag {
    @Id
    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "TagId", nullable = false)
    private int TagId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "TagId", referencedColumnName = "TagId", insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public int getPageId() { return PageId; }
    public void setPageId(int value) { this.PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }

    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }

    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { this.Tag = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @Column(name = "PageTypeId", nullable = false)
    private int PageTypeId;

    @Column(name = "FileName", nullable = false, length = 100)
    private String FileName = "";

    @Column(name = "FullPath", nullable = false, length = 400)
    private String FullPath = "";

    @Column(name = "Name", nullable = false, length = 100)
    private String Name = "";

    @Column(name = "Description")
    private String Description;

    @Column(name = "CustomEntityDefinitionCode", length = 6)
    private String CustomEntityDefinitionCode;

    @Column(name = "CustomEntityModelType", length = 400)
    private String CustomEntityModelType;

    @Column(name = "IsArchived", nullable = false)
    private boolean IsArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate", fetch = FetchType.LAZY)
    private List<PageTemplateRegion> PageTemplateRegions = new ArrayList<>();

    @OneToMany(mappedBy = "PageTemplate", fetch = FetchType.LAZY)
    private List<PageVersion> PageVersions = new ArrayList<>();

    public int getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(int value) { this.PageTemplateId = value; }

    public int getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(int value) { this.PageTypeId = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }

    public String getFullPath() { return FullPath; }
    public void setFullPath(String value) { this.FullPath = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public String getDescription() { return Description; }
    public void setDescription(String value) { this.Description = value; }

    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { this.CustomEntityDefinitionCode = value; }

    public String getCustomEntityModelType() { return CustomEntityModelType; }
    public void setCustomEntityModelType(String value) { this.CustomEntityModelType = value; }

    public boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(boolean value) { this.IsArchived = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public List<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(List<PageTemplateRegion> value) { this.PageTemplateRegions = value; }

    public List<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(List<PageVersion> value) { this.PageVersions = value; }

    public boolean IsCustomEntityTemplate() {
        return CustomEntityDefinitionCode != null && !CustomEntityDefinitionCode.isBlank();
    }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId", nullable = false)
    private int PageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name = "";

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private boolean IsCustomEntityRegion;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplateRegion", fetch = FetchType.LAZY)
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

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

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { this.PageVersionBlocks = value; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;

    @Column(name = "PageId", nullable = false)
    private int PageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageId", referencedColumnName = "PageId", insertable = false, updatable = false)
    private Page Page;

    @Column(name = "PageTemplateId", nullable = false)
    private int PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateId", referencedColumnName = "PageTemplateId", insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "DisplayVersion", nullable = false)
    private int DisplayVersion;

    @Column(name = "Title", nullable = false, length = 300)
    private String Title = "";

    @Column(name = "MetaDescription", length = 300)
    private String MetaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private int WorkFlowStatusId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle", length = 300)
    private String OpenGraphTitle;

    @Column(name = "OpenGraphDescription")
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", referencedColumnName = "ImageAssetId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageVersion", fetch = FetchType.LAZY)
    private List<PagePublishStatusQuery> PagePublishStatusQueries = new ArrayList<>();

    @OneToMany(mappedBy = "PageVersion", fetch = FetchType.LAZY)
    private List<PageVersionBlock> PageVersionBlocks = new ArrayList<>();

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

    public String getOpenGraphTitle() { return OpenGraphTitle; }
    public void setOpenGraphTitle(String value) { this.OpenGraphTitle = value; }

    public String getOpenGraphDescription() { return OpenGraphDescription; }
    public void setOpenGraphDescription(String value) { this.OpenGraphDescription = value; }

    public Integer getOpenGraphImageId() { return OpenGraphImageId; }
    public void setOpenGraphImageId(Integer value) { this.OpenGraphImageId = value; }

    public ImageAsset getOpenGraphImageAsset() { return OpenGraphImageAsset; }
    public void setOpenGraphImageAsset(ImageAsset value) { this.OpenGraphImageAsset = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(List<PagePublishStatusQuery> value) { this.PagePublishStatusQueries = value; }

    public List<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(List<PageVersionBlock> value) { this.PageVersionBlocks = value; }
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
    @Column(name = "PageVersionBlockId", nullable = false)
    private int PageVersionBlockId;

    @Column(name = "PageVersionId", nullable = false)
    private int PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageVersionId", referencedColumnName = "PageVersionId", insertable = false, updatable = false)
    private PageVersion PageVersion;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private int PageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageTemplateRegionId", referencedColumnName = "PageTemplateRegionId", insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    @Column(name = "PageBlockTypeId", nullable = false)
    private int PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeId", referencedColumnName = "PageBlockTypeId", insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "SerializedData", nullable = false)
    private String SerializedData = "";

    @Column(name = "Ordering", nullable = false)
    private int Ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", referencedColumnName = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private int CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    public int getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(int value) { this.PageVersionBlockId = value; }

    public int getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(int value) { this.PageVersionId = value; }

    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { this.PageVersion = value; }

    public int getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(int value) { this.PageTemplateRegionId = value; }

    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion value) { this.PageTemplateRegion = value; }

    public int getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(int value) { this.PageBlockTypeId = value; }

    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { this.PageBlockType = value; }

    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String value) { this.SerializedData = value; }

    public int getOrdering() { return Ordering; }
    public void setOrdering(int value) { this.Ordering = value; }

    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { this.PageBlockTypeTemplateId = value; }

    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) { this.PageBlockTypeTemplate = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public int getCreatorId() { return CreatorId; }
    public void setCreatorId(int value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public int GetVersionBlockId() {
        return PageVersionBlockId;
    }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId", nullable = false)
    private int PermissionId;

    @Column(name = "EntityDefinitionCode", length = 6)
    private String EntityDefinitionCode;

    @Column(name = "PermissionCode", nullable = false, length = 6)
    private String PermissionCode = "";

    @OneToMany(mappedBy = "Permission", fetch = FetchType.LAZY)
    private List<RolePermission> RolePermissions = new ArrayList<>();

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { this.PermissionId = value; }

    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String value) { this.EntityDefinitionCode = value; }

    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String value) { this.PermissionCode = value; }

    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> value) { this.RolePermissions = value; }

    public String GetUniqueCode() {
        String code = (EntityDefinitionCode == null ? "" : EntityDefinitionCode)
            + (PermissionCode == null ? "" : PermissionCode);
        return code.toUpperCase(java.util.Locale.ROOT);
    }

    public String GetRequiredUniqueCode() {
        String code = GetUniqueCode();
        if (code.isEmpty()) {
            throw new IllegalStateException(
                "Unique code for permission with id " + PermissionId + " is expected to have a value");
        }
        return code;
    }
}
```

FILE: Role.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId", nullable = false)
    private int RoleId;

    @Column(name = "Title", nullable = false, length = 50)
    private String Title = "";

    @Column(name = "RoleCode", length = 3)
    private String RoleCode;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private List<RolePermission> RolePermissions = new ArrayList<>();

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }

    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String value) { this.RoleCode = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public List<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(List<RolePermission> value) { this.RolePermissions = value; }

    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> value) { this.PageAccessRules = value; }

    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) { this.PageDirectoryAccessRules = value; }
}
```

FILE: RolePermissionId.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class RolePermissionId implements Serializable {
    private static final long serialVersionUID = 1L;

    private int RoleId;
    private int PermissionId;

    public RolePermissionId() {
    }

    public RolePermissionId(int roleId, int permissionId) {
        this.RoleId = roleId;
        this.PermissionId = permissionId;
    }

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { this.PermissionId = value; }

    @Override
    public boolean equals(Object other) {
        return other instanceof RolePermissionId that
            && RoleId == that.RoleId
            && PermissionId == that.PermissionId;
    }

    @Override
    public int hashCode() {
        return Objects.hash(RoleId, PermissionId);
    }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;

@Entity
@IdClass(RolePermissionId.class)
@Table(name = "RolePermission", schema = "{{schema}}")
public class RolePermission {
    @Id
    @Column(name = "RoleId", nullable = false)
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Id
    @Column(name = "PermissionId", nullable = false)
    private int PermissionId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PermissionId", referencedColumnName = "PermissionId", insertable = false, updatable = false)
    private Permission Permission;

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }

    public int getPermissionId() { return PermissionId; }
    public void setPermissionId(int value) { this.PermissionId = value; }

    public Permission getPermission() { return Permission; }
    public void setPermission(Permission value) { this.Permission = value; }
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
    @Column(name = "TagId", nullable = false)
    private int TagId;

    @Column(name = "TagText", nullable = false, length = 32)
    private String TagText = "";

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public int getTagId() { return TagId; }
    public void setTagId(int value) { this.TagId = value; }

    public String getTagText() { return TagText; }
    public void setTagText(String value) { this.TagText = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }
}
```

FILE: User.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;

// USER is a reserved word in T-SQL, so the table name is a delimited identifier.
@Entity
@Table(name = "\"User\"", schema = "{{schema}}")
public class User {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId", nullable = false)
    private int UserId;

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
    private String Username = "";

    @Column(name = "UniqueUsername", nullable = false, length = 150)
    private String UniqueUsername = "";

    @Column(name = "EmailDomainId")
    private Integer EmailDomainId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", referencedColumnName = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    @Column(name = "Password")
    private String Password;

    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;

    @Column(name = "SecurityStamp", nullable = false)
    private String SecurityStamp = "";

    @Column(name = "DeletedDate")
    private LocalDateTime DeletedDate;

    @Column(name = "DeactivatedDate")
    private LocalDateTime DeactivatedDate;

    @Column(name = "LastPasswordChangeDate", nullable = false)
    private LocalDateTime LastPasswordChangeDate;

    @Column(name = "LastSignInDate")
    private LocalDateTime LastSignInDate;

    @Column(name = "PreviousSignInDate")
    private LocalDateTime PreviousSignInDate;

    @Column(name = "RequirePasswordChange", nullable = false)
    private boolean RequirePasswordChange;

    @Column(name = "RoleId", nullable = false)
    private int RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", referencedColumnName = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCode", referencedColumnName = "UserAreaCode", insertable = false, updatable = false)
    private UserArea UserArea;

    // The column allows NULL although the source property is a non-nullable bool.
    @Column(name = "IsSystemAccount")
    private Boolean IsSystemAccount = false;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", referencedColumnName = "UserId", insertable = false, updatable = false)
    private User Creator;

    public int getUserId() { return UserId; }
    public void setUserId(int value) { this.UserId = value; }

    public String getFirstName() { return FirstName; }
    public void setFirstName(String value) { this.FirstName = value; }

    public String getLastName() { return LastName; }
    public void setLastName(String value) { this.LastName = value; }

    public String getDisplayName() { return DisplayName; }
    public void setDisplayName(String value) { this.DisplayName = value; }

    public String getEmail() { return Email; }
    public void setEmail(String value) { this.Email = value; }

    public String getUniqueEmail() { return UniqueEmail; }
    public void setUniqueEmail(String value) { this.UniqueEmail = value; }

    public String getUsername() { return Username; }
    public void setUsername(String value) { this.Username = value; }

    public String getUniqueUsername() { return UniqueUsername; }
    public void setUniqueUsername(String value) { this.UniqueUsername = value; }

    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer value) { this.EmailDomainId = value; }

    public EmailDomain getEmailDomain() { return EmailDomain; }
    public void setEmailDomain(EmailDomain value) { this.EmailDomain = value; }

    public String getPassword() { return Password; }
    public void setPassword(String value) { this.Password = value; }

    public Integer getPasswordHashVersion() { return PasswordHashVersion; }
    public void setPasswordHashVersion(Integer value) { this.PasswordHashVersion = value; }

    public String getSecurityStamp() { return SecurityStamp; }
    public void setSecurityStamp(String value) { this.SecurityStamp = value; }

    public LocalDateTime getDeletedDate() { return DeletedDate; }
    public void setDeletedDate(LocalDateTime value) { this.DeletedDate = value; }

    public LocalDateTime getDeactivatedDate() { return DeactivatedDate; }
    public void setDeactivatedDate(LocalDateTime value) { this.DeactivatedDate = value; }

    public LocalDateTime getLastPasswordChangeDate() { return LastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime value) { this.LastPasswordChangeDate = value; }

    public LocalDateTime getLastSignInDate() { return LastSignInDate; }
    public void setLastSignInDate(LocalDateTime value) { this.LastSignInDate = value; }

    public LocalDateTime getPreviousSignInDate() { return PreviousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime value) { this.PreviousSignInDate = value; }

    public boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(boolean value) { this.RequirePasswordChange = value; }

    public int getRoleId() { return RoleId; }
    public void setRoleId(int value) { this.RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public Boolean getIsSystemAccount() { return IsSystemAccount; }
    public void setIsSystemAccount(Boolean value) { this.IsSystemAccount = value; }

    public LocalDateTime getAccountVerifiedDate() { return AccountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime value) { this.AccountVerifiedDate = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public boolean IsEnabled() {
        return DeletedDate == null && DeactivatedDate == null;
    }

    public boolean CanSignIn() {
        return !Boolean.TRUE.equals(IsSystemAccount) && DeletedDate == null && DeactivatedDate == null;
    }
}
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    @Column(name = "UserAreaCode", nullable = false, length = 3)
    private String UserAreaCode = "";

    @Column(name = "Name", length = 20)
    private String Name = "";

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private List<User> Users = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private List<PageAccessRule> PageAccessRules = new ArrayList<>();

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private List<PageDirectoryAccessRule> PageDirectoryAccessRules = new ArrayList<>();

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public List<User> getUsers() { return Users; }
    public void setUsers(List<User> value) { this.Users = value; }

    public List<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(List<PageAccessRule> value) { this.PageAccessRules = value; }

    public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> value) { this.PageDirectoryAccessRules = value; }
}
```

FILE: AuthenticateUserCredentials_GetUser.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentials_GetUser {
    private static final String JPQL = """
        SELECT u
        FROM User u
        WHERE u.UserAreaCode = :userAreaCode
          AND u.IsSystemAccount = false
          AND u.DeletedDate IS NULL
          AND u.DeactivatedDate IS NULL
          AND u.UniqueUsername = :uniqueUsername
        """;

    public static TypedQuery<User> authenticateUserCredentials_GetUser(EntityManager em, String userAreaCode, String uniqueUsername) {
        return em.createQuery(JPQL, User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername)
            .setMaxResults(1);
    }
}
```

FILE: AuthenticateUserCredentials_GetUser.jpql | JpqlQuery
```jpql
SELECT u
FROM User u
WHERE u.UserAreaCode = :userAreaCode
  AND u.IsSystemAccount = false
  AND u.DeletedDate IS NULL
  AND u.DeactivatedDate IS NULL
  AND u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocales_GetAllLocales.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocales_GetAllLocales {
    private static final String JPQL = """
        SELECT l
        FROM Locale l
        WHERE l.IsActive = true
        ORDER BY l.LocaleName
        """;

    public static TypedQuery<Locale> getAllActiveLocales_GetAllLocales(EntityManager em) {
        return em.createQuery(JPQL, Locale.class);
    }
}
```

FILE: GetAllActiveLocales_GetAllLocales.jpql | JpqlQuery
```jpql
SELECT l
FROM Locale l
WHERE l.IsActive = true
ORDER BY l.LocaleName
```

FILE: GetAllPageBlockTypeSummaries_Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummaries_Query {
    private static final String JPQL = """
        SELECT DISTINCT p
        FROM PageBlockType p
        LEFT JOIN FETCH p.PageBlockTemplates
        WHERE p.IsArchived = false
        ORDER BY p.Name, p.PageBlockTypeId
        """;

    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries_Query(EntityManager em) {
        return em.createQuery(JPQL, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummaries_Query.jpql | JpqlQuery
```jpql
SELECT DISTINCT p
FROM PageBlockType p
LEFT JOIN FETCH p.PageBlockTemplates
WHERE p.IsArchived = false
ORDER BY p.Name, p.PageBlockTypeId
```

FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutes {
    private static final String JPQL = """
        SELECT DISTINCT d
        FROM PageDirectory d
        LEFT JOIN FETCH d.AccessRules
        LEFT JOIN FETCH d.PageDirectoryLocales
        """;

    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
        return em.createQuery(JPQL, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```jpql
SELECT DISTINCT d
FROM PageDirectory d
LEFT JOIN FETCH d.AccessRules
LEFT JOIN FETCH d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/** Columns of a row: Name, PageGroupId, ParentGroupId. */
public class GetAllPageGroupMicroSummaries {
    private static final String JPQL = """
        SELECT g.GroupName, g.PageGroupId, g.ParentGroupId
        FROM PageGroup g
        ORDER BY g.GroupName
        """;

    public static Query getAllPageGroupMicroSummaries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```jpql
SELECT g.GroupName, g.PageGroupId, g.ParentGroupId
FROM PageGroup g
ORDER BY g.GroupName
```

FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/** Columns of a row: PageGroup, Creator, NumPages. */
public class GetAllPageGroupSummaries {
    private static final String JPQL = """
        SELECT g, c, (SELECT COUNT(i.PageId) FROM PageGroupItem i WHERE i.PageGroupId = g.PageGroupId)
        FROM PageGroup g
        JOIN g.Creator c
        ORDER BY g.GroupName
        """;

    public static Query getAllPageGroupSummaries(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```jpql
SELECT g, c, (SELECT COUNT(i.PageId) FROM PageGroupItem i WHERE i.PageGroupId = g.PageGroupId)
FROM PageGroup g
JOIN g.Creator c
ORDER BY g.GroupName
```

FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummaries {
    private static final String JPQL = """
        SELECT p
        FROM PageTemplate p
        WHERE p.IsArchived = false
        ORDER BY p.FileName
        """;

    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
        return em.createQuery(JPQL, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```jpql
SELECT p
FROM PageTemplate p
WHERE p.IsArchived = false
ORDER BY p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId {
    private static final String JPQL = """
        SELECT DISTINCT p
        FROM Page p
        LEFT JOIN FETCH p.AccessRules
        WHERE p.PageId = :PageId
        """;

    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, int PageId) {
        return em.createQuery(JPQL, Page.class)
            .setParameter("PageId", PageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```jpql
SELECT DISTINCT p
FROM Page p
LEFT JOIN FETCH p.AccessRules
WHERE p.PageId = :PageId
```

FILE: GetPageAccessRuleSetDetailsByPageId_MapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageId_MapInheritedRules {
    private static final String JPQL = """
        SELECT DISTINCT d
        FROM PageDirectoryClosure d
        JOIN FETCH d.AncestorPageDirectory a
        LEFT JOIN FETCH a.AccessRules
        LEFT JOIN FETCH a.PageDirectoryPath
        WHERE d.DescendantPageDirectoryId = :PageDirectoryId
          AND EXISTS (SELECT r.PageDirectoryAccessRuleId FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId)
        ORDER BY d.Distance DESC, d.AncestorPageDirectoryId, d.DescendantPageDirectoryId
        """;

    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageId_MapInheritedRules(EntityManager em, int PageDirectoryId) {
        return em.createQuery(JPQL, PageDirectoryClosure.class)
            .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId_MapInheritedRules.jpql | JpqlQuery
```jpql
SELECT DISTINCT d
FROM PageDirectoryClosure d
JOIN FETCH d.AncestorPageDirectory a
LEFT JOIN FETCH a.AccessRules
LEFT JOIN FETCH a.PageDirectoryPath
WHERE d.DescendantPageDirectoryId = :PageDirectoryId
  AND EXISTS (SELECT r.PageDirectoryAccessRuleId FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId)
ORDER BY d.Distance DESC, d.AncestorPageDirectoryId, d.DescendantPageDirectoryId
```

FILE: GetPageDetailsById_GetPageVersionById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsById_GetPageVersionById {
    // WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 4.
    // Page.PageTags is not join-fetched, because the row limit would cut the joined rows;
    // the collection loads when it is first read.
    private static final String JPQL = """
        SELECT v
        FROM PageVersion v
        JOIN FETCH v.Creator
        JOIN FETCH v.PageTemplate
        JOIN FETCH v.Page p
        JOIN FETCH p.Creator
        LEFT JOIN FETCH v.OpenGraphImageAsset i
        LEFT JOIN FETCH i.Creator
        WHERE v.PageTemplate.IsArchived = false
          AND v.PageId = :id
        ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                 CASE WHEN v.WorkFlowStatusId = 4 THEN 1 ELSE 0 END DESC,
                 v.CreateDate DESC
        """;

    public static TypedQuery<PageVersion> getPageDetailsById_GetPageVersionById(EntityManager em, int id) {
        return em.createQuery(JPQL, PageVersion.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```

FILE: GetPageDetailsById_GetPageVersionById.jpql | JpqlQuery
```jpql
SELECT v
FROM PageVersion v
JOIN FETCH v.Creator
JOIN FETCH v.PageTemplate
JOIN FETCH v.Page p
JOIN FETCH p.Creator
LEFT JOIN FETCH v.OpenGraphImageAsset i
LEFT JOIN FETCH i.Creator
WHERE v.PageTemplate.IsArchived = false
  AND v.PageId = :id
ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
         CASE WHEN v.WorkFlowStatusId = 4 THEN 1 ELSE 0 END DESC,
         v.CreateDate DESC
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId {
    private static final String JPQL = """
        SELECT DISTINCT d
        FROM PageDirectory d
        LEFT JOIN FETCH d.AccessRules
        WHERE d.PageDirectoryId = :PageDirectoryId
        """;

    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, int PageDirectoryId) {
        return em.createQuery(JPQL, PageDirectory.class)
            .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```jpql
SELECT DISTINCT d
FROM PageDirectory d
LEFT JOIN FETCH d.AccessRules
WHERE d.PageDirectoryId = :PageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules {
    private static final String JPQL = """
        SELECT DISTINCT d
        FROM PageDirectoryClosure d
        JOIN FETCH d.AncestorPageDirectory a
        LEFT JOIN FETCH a.AccessRules
        LEFT JOIN FETCH a.PageDirectoryPath
        WHERE d.DescendantPageDirectoryId = :PageDirectoryId
          AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
          AND EXISTS (SELECT r.PageDirectoryAccessRuleId FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId)
        ORDER BY d.Distance DESC, d.AncestorPageDirectoryId, d.DescendantPageDirectoryId
        """;

    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules(EntityManager em, int PageDirectoryId) {
        return em.createQuery(JPQL, PageDirectoryClosure.class)
            .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules.jpql | JpqlQuery
```jpql
SELECT DISTINCT d
FROM PageDirectoryClosure d
JOIN FETCH d.AncestorPageDirectory a
LEFT JOIN FETCH a.AccessRules
LEFT JOIN FETCH a.PageDirectoryPath
WHERE d.DescendantPageDirectoryId = :PageDirectoryId
  AND d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
  AND EXISTS (SELECT r.PageDirectoryAccessRuleId FROM PageDirectoryAccessRule r WHERE r.PageDirectoryId = d.AncestorPageDirectoryId)
ORDER BY d.Distance DESC, d.AncestorPageDirectoryId, d.DescendantPageDirectoryId
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.List;

/** Columns of a row: RootEntityId, RootEntityTitle. */
public class GetPageDirectoryEntityMicroSummariesByIdRange {
    private static final String JPQL = """
        SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath)
        FROM PageDirectory d
        WHERE d.PageDirectoryId IN :PageDirectoryIds
        """;

    public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageDirectoryIds) {
        // An empty list would give an invalid "IN ()"; the substitute is no value of the identity column.
        Collection<Integer> ids = PageDirectoryIds.isEmpty() ? List.of(Integer.MIN_VALUE) : PageDirectoryIds;
        return em.createQuery(JPQL)
            .setParameter("PageDirectoryIds", ids);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```jpql
SELECT d.PageDirectoryId, COALESCE(d.Name, d.UrlPath)
FROM PageDirectory d
WHERE d.PageDirectoryId IN :PageDirectoryIds
```

FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/** Columns of a row: Creator, PageDirectory, NumPages. */
public class GetPageDirectoryTree {
    private static final String JPQL = """
        SELECT c, d, (SELECT COUNT(p.PageId) FROM Page p WHERE p.PageDirectoryId = d.PageDirectoryId)
        FROM PageDirectory d
        JOIN d.Creator c
        """;

    public static Query getPageDirectoryTree(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageDirectoryTree.jpql | JpqlQuery
```jpql
SELECT c, d, (SELECT COUNT(p.PageId) FROM Page p WHERE p.PageDirectoryId = d.PageDirectoryId)
FROM PageDirectory d
JOIN d.Creator c
```

FILE: GetPageRegionDetailsByPageVersionId_GetPageVersionBlocks.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionId_GetPageVersionBlocks {
    private static final String JPQL = """
        SELECT m
        FROM PageVersionBlock m
        WHERE m.PageBlockType.IsArchived = false
          AND m.PageVersionId = :PageVersionId
        """;

    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionId_GetPageVersionBlocks(EntityManager em, int PageVersionId) {
        return em.createQuery(JPQL, PageVersionBlock.class)
            .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionId_GetPageVersionBlocks.jpql | JpqlQuery
```jpql
SELECT m
FROM PageVersionBlock m
WHERE m.PageBlockType.IsArchived = false
  AND m.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsById_QueryPage.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsById_QueryPage {
    // The filter on the primary key gives at most one entity, so no row limit is set:
    // it would cut the joined PageTemplateRegions.
    private static final String JPQL = """
        SELECT DISTINCT v
        FROM PageVersion v
        JOIN FETCH v.Page
        LEFT JOIN FETCH v.OpenGraphImageAsset
        JOIN FETCH v.PageTemplate t
        LEFT JOIN FETCH t.PageTemplateRegions
        WHERE v.PageTemplate.IsArchived = false
          AND v.PageId = :PageId
          AND v.PageVersionId = :pageVersionId
        """;

    public static TypedQuery<PageVersion> getPageRenderDetailsById_QueryPage(EntityManager em, int PageId, int pageVersionId) {
        return em.createQuery(JPQL, PageVersion.class)
            .setParameter("PageId", PageId)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRenderDetailsById_QueryPage.jpql | JpqlQuery
```jpql
SELECT DISTINCT v
FROM PageVersion v
JOIN FETCH v.Page
LEFT JOIN FETCH v.OpenGraphImageAsset
JOIN FETCH v.PageTemplate t
LEFT JOIN FETCH t.PageTemplateRegions
WHERE v.PageTemplate.IsArchived = false
  AND v.PageId = :PageId
  AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsById_GetPageBlocks.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsById_GetPageBlocks {
    private static final String JPQL = """
        SELECT m
        FROM PageVersionBlock m
        WHERE m.PageBlockType.IsArchived = false
          AND m.PageVersionId = :PageVersionId
        """;

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsById_GetPageBlocks(EntityManager em, int PageVersionId) {
        return em.createQuery(JPQL, PageVersionBlock.class)
            .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRenderDetailsById_GetPageBlocks.jpql | JpqlQuery
```jpql
SELECT m
FROM PageVersionBlock m
WHERE m.PageBlockType.IsArchived = false
  AND m.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdRange_GetPageBlocks.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;
import java.util.List;

public class GetPageRenderDetailsByIdRange_GetPageBlocks {
    private static final String JPQL = """
        SELECT m
        FROM PageVersionBlock m
        WHERE m.PageBlockType.IsArchived = false
          AND m.PageVersionId IN :versionIds
        """;

    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRange_GetPageBlocks(EntityManager em, Collection<Integer> versionIds) {
        // An empty list would give an invalid "IN ()"; the substitute is no value of the identity column.
        Collection<Integer> ids = versionIds.isEmpty() ? List.of(Integer.MIN_VALUE) : versionIds;
        return em.createQuery(JPQL, PageVersionBlock.class)
            .setParameter("versionIds", ids);
    }
}
```

FILE: GetPageRenderDetailsByIdRange_GetPageBlocks.jpql | JpqlQuery
```jpql
SELECT m
FROM PageVersionBlock m
WHERE m.PageBlockType.IsArchived = false
  AND m.PageVersionId IN :versionIds
```

FILE: GetPageRenderSummaryById_QueryPage.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryById_QueryPage {
    private static final String JPQL = """
        SELECT v
        FROM PageVersion v
        LEFT JOIN FETCH v.OpenGraphImageAsset
        WHERE v.PageTemplate.IsArchived = false
          AND v.PageId = :PageId
          AND v.PageVersionId = :pageVersionId
        """;

    public static TypedQuery<PageVersion> getPageRenderSummaryById_QueryPage(EntityManager em, int PageId, int pageVersionId) {
        return em.createQuery(JPQL, PageVersion.class)
            .setParameter("PageId", PageId)
            .setParameter("pageVersionId", pageVersionId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryById_QueryPage.jpql | JpqlQuery
```jpql
SELECT v
FROM PageVersion v
LEFT JOIN FETCH v.OpenGraphImageAsset
WHERE v.PageTemplate.IsArchived = false
  AND v.PageId = :PageId
  AND v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookup_GetPages.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookup_GetPages {
    private static final String JPQL = """
        SELECT DISTINCT p
        FROM Page p
        LEFT JOIN FETCH p.AccessRules
        """;

    public static TypedQuery<Page> getPageRouteLookup_GetPages(EntityManager em) {
        return em.createQuery(JPQL, Page.class);
    }
}
```

FILE: GetPageRouteLookup_GetPages.jpql | JpqlQuery
```jpql
SELECT DISTINCT p
FROM Page p
LEFT JOIN FETCH p.AccessRules
```

FILE: GetPageRouteLookup_GetPageVersions.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/** Columns of a row: PageId, PageVersionId, Title, WorkFlowStatusId, CreateDate, ExcludeFromSitemap, PageTemplateId. */
public class GetPageRouteLookup_GetPageVersions {
    private static final String JPQL = """
        SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
        FROM PageVersion v
        WHERE v.PageTemplate.IsArchived = false
        """;

    public static Query getPageRouteLookup_GetPageVersions(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageRouteLookup_GetPageVersions.jpql | JpqlQuery
```jpql
SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap, v.PageTemplateId
FROM PageVersion v
WHERE v.PageTemplate.IsArchived = false
```

FILE: GetPageRouteLookup_GetPageTemplates.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/** Columns of a row: PageTemplateId, HasPageRegions, HasCustomEntityRegions. */
public class GetPageRouteLookup_GetPageTemplates {
    private static final String JPQL = """
        SELECT t.PageTemplateId,
               CASE WHEN EXISTS (SELECT r.PageTemplateRegionId FROM PageTemplateRegion r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = false) THEN true ELSE false END,
               CASE WHEN EXISTS (SELECT s.PageTemplateRegionId FROM PageTemplateRegion s WHERE s.PageTemplateId = t.PageTemplateId AND s.IsCustomEntityRegion = true) THEN true ELSE false END
        FROM PageTemplate t
        WHERE t.IsArchived = false
        """;

    public static Query getPageRouteLookup_GetPageTemplates(EntityManager em) {
        return em.createQuery(JPQL);
    }
}
```

FILE: GetPageRouteLookup_GetPageTemplates.jpql | JpqlQuery
```jpql
SELECT t.PageTemplateId,
       CASE WHEN EXISTS (SELECT r.PageTemplateRegionId FROM PageTemplateRegion r WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = false) THEN true ELSE false END,
       CASE WHEN EXISTS (SELECT s.PageTemplateRegionId FROM PageTemplateRegion s WHERE s.PageTemplateId = t.PageTemplateId AND s.IsCustomEntityRegion = true) THEN true ELSE false END
FROM PageTemplate t
WHERE t.IsArchived = false
```

FILE: GetPageRouteLookup_GetAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookup_GetAccessRules {
    private static final String JPQL = """
        SELECT r
        FROM PageAccessRule r
        ORDER BY r.UserAreaCode, r.RoleId
        """;

    public static TypedQuery<PageAccessRule> getPageRouteLookup_GetAccessRules(EntityManager em) {
        return em.createQuery(JPQL, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookup_GetAccessRules.jpql | JpqlQuery
```jpql
SELECT r
FROM PageAccessRule r
ORDER BY r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRange_QueryPages.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;
import java.util.List;

public class GetPageSummariesByIdRange_QueryPages {
    private static final String JPQL = """
        SELECT g
        FROM PagePublishStatusQuery p
        JOIN p.Page g
        WHERE p.PublishStatusQueryId = :publishStatusQueryId
          AND p.PageVersion.PageTemplate.IsArchived = false
          AND p.PageId IN :PageIds
        """;

    public static TypedQuery<Page> getPageSummariesByIdRange_QueryPages(EntityManager em, short publishStatusQueryId, Collection<Integer> PageIds) {
        // An empty list would give an invalid "IN ()"; the substitute is no value of the identity column.
        Collection<Integer> ids = PageIds.isEmpty() ? List.of(Integer.MIN_VALUE) : PageIds;
        return em.createQuery(JPQL, Page.class)
            .setParameter("publishStatusQueryId", publishStatusQueryId)
            .setParameter("PageIds", ids);
    }
}
```

FILE: GetPageSummariesByIdRange_QueryPages.jpql | JpqlQuery
```jpql
SELECT g
FROM PagePublishStatusQuery p
JOIN p.Page g
WHERE p.PublishStatusQueryId = :publishStatusQueryId
  AND p.PageVersion.PageTemplate.IsArchived = false
  AND p.PageId IN :PageIds
```

FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsById {
    private static final String JPQL = """
        SELECT DISTINCT t
        FROM PageTemplate t
        LEFT JOIN FETCH t.PageTemplateRegions
        WHERE t.PageTemplateId = :PageTemplateId
        """;

    public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, int PageTemplateId) {
        return em.createQuery(JPQL, PageTemplate.class)
            .setParameter("PageTemplateId", PageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```jpql
SELECT DISTINCT t
FROM PageTemplate t
LEFT JOIN FETCH t.PageTemplateRegions
WHERE t.PageTemplateId = :PageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.List;

/** Columns of a row: ChildEntityId, RootEntityId, RootEntityTitle, IsPreviousVersion. */
public class GetPageVersionBlockEntityMicroSummariesByIdRange {
    private static final String JPQL = """
        SELECT m.PageVersionBlockId,
               v.PageId,
               v.Title,
               CASE WHEN EXISTS (SELECT q.PageId FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) THEN false ELSE true END
        FROM PageVersionBlock m
        JOIN m.PageVersion v
        WHERE m.PageBlockType.IsArchived = false
          AND m.PageVersionBlockId IN :PageVersionBlockIds
        """;

    public static Query getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageVersionBlockIds) {
        // An empty list would give an invalid "IN ()"; the substitute is no value of the identity column.
        Collection<Integer> ids = PageVersionBlockIds.isEmpty() ? List.of(Integer.MIN_VALUE) : PageVersionBlockIds;
        return em.createQuery(JPQL)
            .setParameter("PageVersionBlockIds", ids);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```jpql
SELECT m.PageVersionBlockId,
       v.PageId,
       v.Title,
       CASE WHEN EXISTS (SELECT q.PageId FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) THEN false ELSE true END
FROM PageVersionBlock m
JOIN m.PageVersion v
WHERE m.PageBlockType.IsArchived = false
  AND m.PageVersionBlockId IN :PageVersionBlockIds
```

FILE: GetPageVersionBlockRenderDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/** Columns of a row: PageBlock, BlockTypeFileName. */
public class GetPageVersionBlockRenderDetailsById {
    private static final String JPQL = """
        SELECT b, t.FileName
        FROM PageVersionBlock b
        JOIN b.PageBlockType t
        WHERE t.IsArchived = false
          AND b.PageVersionBlockId = :pageVersionBlockId
        """;

    public static Query getPageVersionBlockRenderDetailsById(EntityManager em, int pageVersionBlockId) {
        return em.createQuery(JPQL)
            .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById.jpql | JpqlQuery
```jpql
SELECT b, t.FileName
FROM PageVersionBlock b
JOIN b.PageBlockType t
WHERE t.IsArchived = false
  AND b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsById_GetOrderedBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/** The single column of a row: PageVersionBlockId. */
public class GetPageVersionBlockRenderDetailsById_GetOrderedBlockIds {
    private static final String JPQL = """
        SELECT m.PageVersionBlockId
        FROM PageVersionBlock m
        WHERE m.PageBlockType.IsArchived = false
          AND m.PageVersionId = :PageVersionId
          AND m.PageTemplateRegionId = :PageTemplateRegionId
        ORDER BY m.Ordering
        """;

    public static Query getPageVersionBlockRenderDetailsById_GetOrderedBlockIds(EntityManager em, int PageVersionId, int PageTemplateRegionId) {
        return em.createQuery(JPQL)
            .setParameter("PageVersionId", PageVersionId)
            .setParameter("PageTemplateRegionId", PageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById_GetOrderedBlockIds.jpql | JpqlQuery
```jpql
SELECT m.PageVersionBlockId
FROM PageVersionBlock m
WHERE m.PageBlockType.IsArchived = false
  AND m.PageVersionId = :PageVersionId
  AND m.PageTemplateRegionId = :PageTemplateRegionId
ORDER BY m.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;
import java.util.List;

/** Columns of a row: ChildEntityId, RootEntityId, RootEntityTitle, IsPreviousVersion. */
public class GetPageVersionEntityMicroSummariesByIdRange {
    private static final String JPQL = """
        SELECT v.PageVersionId,
               v.PageId,
               v.Title,
               CASE WHEN EXISTS (SELECT q.PageId FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) THEN false ELSE true END
        FROM PageVersion v
        WHERE v.PageVersionId IN :PageVersionIds
        """;

    public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, Collection<Integer> PageVersionIds) {
        // An empty list would give an invalid "IN ()"; the substitute is no value of the identity column.
        Collection<Integer> ids = PageVersionIds.isEmpty() ? List.of(Integer.MIN_VALUE) : PageVersionIds;
        return em.createQuery(JPQL)
            .setParameter("PageVersionIds", ids);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```jpql
SELECT v.PageVersionId,
       v.PageId,
       v.Title,
       CASE WHEN EXISTS (SELECT q.PageId FROM PagePublishStatusQuery q WHERE q.PageVersionId = v.PageVersionId) THEN false ELSE true END
FROM PageVersion v
WHERE v.PageVersionId IN :PageVersionIds
```

FILE: GetPageVersionSummariesByPageId_Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageId_Query {
    // WorkFlowStatus.Draft = 1. Only to-one relations are fetched, so the caller may page the
    // result with setFirstResult and setMaxResults.
    private static final String JPQL = """
        SELECT v
        FROM PageVersion v
        JOIN FETCH v.Creator
        JOIN FETCH v.PageTemplate
        LEFT JOIN FETCH v.OpenGraphImageAsset
        WHERE v.PageTemplate.IsArchived = false
          AND v.PageId = :id
        ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                 v.CreateDate DESC
        """;

    public static TypedQuery<PageVersion> getPageVersionSummariesByPageId_Query(EntityManager em, int id) {
        return em.createQuery(JPQL, PageVersion.class)
            .setParameter("id", id);
    }
}
```

FILE: GetPageVersionSummariesByPageId_Query.jpql | JpqlQuery
```jpql
SELECT v
FROM PageVersion v
JOIN FETCH v.Creator
JOIN FETCH v.PageTemplate
LEFT JOIN FETCH v.OpenGraphImageAsset
WHERE v.PageTemplate.IsArchived = false
  AND v.PageId = :id
ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
         v.CreateDate DESC
```

FILE: GetRoleDetailsByRoleCode_GetRoleCodes.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRoleDetailsByRoleCode_GetRoleCodes {
    private static final String JPQL = """
        SELECT r
        FROM Role r
        WHERE r.RoleCode IS NOT NULL
        """;

    public static TypedQuery<Role> getRoleDetailsByRoleCode_GetRoleCodes(EntityManager em) {
        return em.createQuery(JPQL, Role.class);
    }
}
```

FILE: GetRoleDetailsByRoleCode_GetRoleCodes.jpql | JpqlQuery
```jpql
SELECT r
FROM Role r
WHERE r.RoleCode IS NOT NULL
```

FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/** Columns of a row: Email, FirstName, LastName. */
public class GetUpdateCurrentUserCommandById {
    private static final String JPQL = """
        SELECT u.Email, u.FirstName, u.LastName
        FROM User u
        WHERE u.IsSystemAccount = false
          AND u.DeletedDate IS NULL
          AND u.DeactivatedDate IS NULL
          AND u.UserId = :userId
        """;

    public static Query getUpdateCurrentUserCommandById(EntityManager em, int userId) {
        return em.createQuery(JPQL)
            .setParameter("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```jpql
SELECT u.Email, u.FirstName, u.LastName
FROM User u
WHERE u.IsSystemAccount = false
  AND u.DeletedDate IS NULL
  AND u.DeactivatedDate IS NULL
  AND u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandById {
    private static final String JPQL = """
        SELECT DISTINCT p
        FROM Page p
        LEFT JOIN FETCH p.AccessRules
        WHERE p.PageId = :Id
        """;

    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, int Id) {
        return em.createQuery(JPQL, Page.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```jpql
SELECT DISTINCT p
FROM Page p
LEFT JOIN FETCH p.AccessRules
WHERE p.PageId = :Id
```

FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandById {
    private static final String JPQL = """
        SELECT DISTINCT p
        FROM Page p
        LEFT JOIN FETCH p.PageTags pt
        LEFT JOIN FETCH pt.Tag
        WHERE p.PageId = :Id
        """;

    public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, int Id) {
        return em.createQuery(JPQL, Page.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```jpql
SELECT DISTINCT p
FROM Page p
LEFT JOIN FETCH p.PageTags pt
LEFT JOIN FETCH pt.Tag
WHERE p.PageId = :Id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandById {
    private static final String JPQL = """
        SELECT DISTINCT d
        FROM PageDirectory d
        LEFT JOIN FETCH d.AccessRules
        WHERE d.PageDirectoryId = :Id
        """;

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, int Id) {
        return em.createQuery(JPQL, PageDirectory.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```jpql
SELECT DISTINCT d
FROM PageDirectory d
LEFT JOIN FETCH d.AccessRules
WHERE d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandById {
    private static final String JPQL = """
        SELECT d
        FROM PageDirectory d
        WHERE d.PageDirectoryId = :Id
        """;

    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, int Id) {
        return em.createQuery(JPQL, PageDirectory.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryCommandById.jpql | JpqlQuery
```jpql
SELECT d
FROM PageDirectory d
WHERE d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/** Columns of a row: MetaDescription, OpenGraphDescription, OpenGraphImageId, OpenGraphTitle, PageId, ShowInSiteMap, Title. */
public class GetUpdatePageDraftVersionCommandById {
    private static final String JPQL = """
        SELECT v.MetaDescription,
               v.OpenGraphDescription,
               v.OpenGraphImageId,
               v.OpenGraphTitle,
               v.PageId,
               CASE WHEN v.ExcludeFromSitemap = true THEN false ELSE true END,
               v.Title
        FROM PageVersion v
        WHERE v.PageTemplate.IsArchived = false
          AND v.PageId = :Id
          AND v.WorkFlowStatusId = :draft
        """;

    public static Query getUpdatePageDraftVersionCommandById(EntityManager em, int Id, int draft) {
        return em.createQuery(JPQL)
            .setParameter("Id", Id)
            .setParameter("draft", draft);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```jpql
SELECT v.MetaDescription,
       v.OpenGraphDescription,
       v.OpenGraphImageId,
       v.OpenGraphTitle,
       v.PageId,
       CASE WHEN v.ExcludeFromSitemap = true THEN false ELSE true END,
       v.Title
FROM PageVersion v
WHERE v.PageTemplate.IsArchived = false
  AND v.PageId = :Id
  AND v.WorkFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/** Columns of a row: PageBlock, BlockTypeFileName. */
public class GetUpdatePageVersionBlockCommandById {
    private static final String JPQL = """
        SELECT b, t.FileName
        FROM PageVersionBlock b
        JOIN b.PageBlockType t
        WHERE b.PageVersionBlockId = :Id
        """;

    public static Query getUpdatePageVersionBlockCommandById(EntityManager em, int Id) {
        return em.createQuery(JPQL)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```jpql
SELECT b, t.FileName
FROM PageVersionBlock b
JOIN b.PageBlockType t
WHERE b.PageVersionBlockId = :Id
```

FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandById {
    private static final String JPQL = """
        SELECT u
        FROM User u
        WHERE u.DeletedDate IS NULL
          AND u.IsSystemAccount = false
          AND u.UserId = :Id
        """;

    public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, int Id) {
        return em.createQuery(JPQL, User.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```jpql
SELECT u
FROM User u
WHERE u.DeletedDate IS NULL
  AND u.IsSystemAccount = false
  AND u.UserId = :Id
```

FILE: GetUserDetailsById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsById {
    private static final String JPQL = """
        SELECT u
        FROM User u
        LEFT JOIN FETCH u.Creator
        JOIN FETCH u.Role
        WHERE u.UserId = :UserId
        """;

    public static TypedQuery<User> getUserDetailsById(EntityManager em, int UserId) {
        return em.createQuery(JPQL, User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserDetailsById.jpql | JpqlQuery
```jpql
SELECT u
FROM User u
LEFT JOIN FETCH u.Creator
JOIN FETCH u.Role
WHERE u.UserId = :UserId
```

FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmail {
    private static final String JPQL = """
        SELECT u
        FROM User u
        WHERE u.UserAreaCode = :UserAreaCode
          AND u.Email = :email
        """;

    public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String UserAreaCode, String email) {
        return em.createQuery(JPQL, User.class)
            .setParameter("UserAreaCode", UserAreaCode)
            .setParameter("email", email);
    }
}
```

FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```jpql
SELECT u
FROM User u
WHERE u.UserAreaCode = :UserAreaCode
  AND u.Email = :email
```

FILE: GetUserMicroSummaryById_Query.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryById_Query {
    private static final String JPQL = """
        SELECT u
        FROM User u
        WHERE u.UserId = :UserId
        """;

    public static TypedQuery<User> getUserMicroSummaryById_Query(EntityManager em, int UserId) {
        return em.createQuery(JPQL, User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserMicroSummaryById_Query.jpql | JpqlQuery
```jpql
SELECT u
FROM User u
WHERE u.UserId = :UserId
```

FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsername {
    private static final String JPQL = """
        SELECT u
        FROM User u
        WHERE u.UserAreaCode = :UserAreaCode
          AND u.UniqueUsername = :uniqueUsername
        """;

    public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String UserAreaCode, String uniqueUsername) {
        return em.createQuery(JPQL, User.class)
            .setParameter("UserAreaCode", UserAreaCode)
            .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```jpql
SELECT u
FROM User u
WHERE u.UserAreaCode = :UserAreaCode
  AND u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryById.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryById {
    private static final String JPQL = """
        SELECT u
        FROM User u
        JOIN FETCH u.Role
        LEFT JOIN FETCH u.Creator
        WHERE u.UserId = :UserId
        """;

    public static TypedQuery<User> getUserSummaryById(EntityManager em, int UserId) {
        return em.createQuery(JPQL, User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserSummaryById.jpql | JpqlQuery
```jpql
SELECT u
FROM User u
JOIN FETCH u.Role
LEFT JOIN FETCH u.Creator
WHERE u.UserId = :UserId
```

FILE: ValidateUserAccountVerificationByEmail_RunAdditionalValidation.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

/** The single column of a row: Email. */
public class ValidateUserAccountVerificationByEmail_RunAdditionalValidation {
    private static final String JPQL = """
        SELECT u.Email
        FROM User u
        WHERE u.UserId = :userId
        """;

    public static Query validateUserAccountVerificationByEmail_RunAdditionalValidation(EntityManager em, int userId) {
        return em.createQuery(JPQL)
            .setParameter("userId", userId);
    }
}
```

FILE: ValidateUserAccountVerificationByEmail_RunAdditionalValidation.jpql | JpqlQuery
```jpql
SELECT u.Email
FROM User u
WHERE u.UserId = :userId
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied a system prompt for a Claude agent with environment details (working directory, platform, shell, OS version, current date, model name). It was not used for the translation; only the model name was used, for this report.",
    "The interface supplied the e-mail address of the user's account. It was not used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EclipseLink and Jakarta Persistence only.",
    "All classes are in the package Cofoundry.Domain.Data, the namespace of the source entities; the query classes are there too, although their handlers are in other namespaces.",
    "Mapped fields keep the exact spelling of the source properties (PascalCase) with field access; accessors are getX/setX, also for booleans (getIsArchived). JPQL paths therefore use the PascalCase names.",
    "A query that stands in ExecuteAsync is named after its handler without the suffix QueryHandler; a query in another method is named <handler>_<method>, without the suffix Async. The Java method has the same name with a lower-case first letter.",
    "Query parameters keep the name of the source variable or property, for example id, Id, PageId, uniqueUsername. The captured local variables draft and publishStatusQueryId are parameters of the source queries and so are method parameters; the source passes WorkFlowStatus.Draft and PublishStatusQuery.Latest.",
    "The enum WorkFlowStatus is not in the input. Where the source uses it as a constant in an ORDER BY, the values Draft = 1 and Published = 4 were assumed from knowledge of Cofoundry.",
    "Queries that are only present as comments were not translated: GetRegionsAsync in GetPageRegionDetailsByPageVersionId, the PagePublishStatusQueries branches of GetPageRenderDetailsById, GetPageRenderDetailsByIdRange and GetPageRenderSummaryById, and the page count in GetPageTemplateDetailsById.",
    "Projections return Object[] rows, or the single value, in the order of the source initializer, which a comment in each class states. The values definition.Name and definition.EntityDefinitionCode do not come from the database and are neither selected nor parameters; the caller adds them.",
    "ToPagedResultAsync is not in the input. GetPageVersionSummariesByPageId_Query returns the full ordered query, and the caller applies setFirstResult and setMaxResults and does the count.",
    "FirstOrDefaultAsync became setMaxResults(1), except in GetPageRenderDetailsById_QueryPage, where the primary key filter already gives at most one entity and a limit would cut the join-fetched collection. SingleOrDefaultAsync sets no limit; the caller decides how to treat no row or more than one.",
    "Include became JOIN FETCH for required and LEFT JOIN FETCH for optional relations and collections; SELECT DISTINCT removes the root duplicates that a fetched collection causes. In GetPageDetailsById_GetPageVersionById the collection Page.PageTags and its Tag are not join-fetched because of the row limit, and load on first access. In GetPageSummariesByIdRange_QueryPages Page.Creator is loaded by its mapping, not by a fetch join.",
    "In the queries that fetch a collection and are ordered, the primary key follows as the last sort key, as EF Core adds it to its own SQL.",
    "Relations are declared LAZY. Without weaving EclipseLink is expected to load the to-one relations eagerly with additional SELECT statements; this changes the number of statements, not the rows. Collections stay lazy.",
    "Each foreign key column is mapped twice, as in the source: the scalar property is writable, the relation is read-only (insertable = false, updatable = false).",
    "The seven composite keys need an IdClass in Jakarta Persistence; the classes <Entity>Id were added in files of their own with the role JavaEntity.",
    "User.IsSystemAccount and PageDirectory.AccessRuleViolationActionId are non-nullable in the source but NULL is allowed in the table; they are mapped as Boolean and Integer, so a NULL is read as null where EF Core would throw. UserArea.Name and PageVersion.MetaDescription are treated as nullable for the same reason.",
    "DateTime became LocalDateTime. The IsUtc converters only set the kind of the value and have no counterpart. AsNoTracking has no counterpart either, because every query runs in an entity manager of its own.",
    "The table User is written as a delimited identifier because USER is a reserved word in T-SQL. The schema is written undelimited, assuming that the real schema name is a regular identifier.",
    "An empty id list is replaced by a list with Integer.MIN_VALUE, which no identity column holds, so that the query returns no row instead of failing. Id lists are assumed to stay below the limit of 2100 parameters of SQL Server.",
    "The creator and updater relations are mapped to User although the bodies of CreateAuditableMappingHelper and UpdateAuditableMappingHelper are not in the input; the foreign keys of the tables confirm them.",
    "SettingMap, RewriteRuleMap and other entities of MapCofoundryContent are not in the input and were not translated. The triggers named with HasTrigger have no counterpart in the mapping.",
    "The getters return null for a relation that is not set instead of throwing NavigationPropertyNotInitializedException. The self-contained helper methods of the entities were kept under their source names; Role.IsAnonymousRole and Role.IsSuperAdminRole were left out because they use constants that are not in the input.",
    "Handler logic outside the database queries (caching, mapping, permissions, logging, commands) is not data access and was not translated."
  ]
}
```