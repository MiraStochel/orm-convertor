FILE: EmailDomain.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "EmailDomainId", nullable = false)
    private Integer EmailDomainId;

    @Column(name = "Name", nullable = false, length = 255)
    private String Name;

    @Column(name = "NameHash", nullable = false, columnDefinition = "binary(32)")
    private byte[] NameHash;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @OneToMany(mappedBy = "EmailDomain", fetch = FetchType.LAZY)
    private Set<User> Users = new HashSet<>();

    public Integer getEmailDomainId() { return EmailDomainId; }
    public void setEmailDomainId(Integer value) { this.EmailDomainId = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public byte[] getNameHash() { return NameHash; }
    public void setNameHash(byte[] value) { this.NameHash = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Set<User> getUsers() { return Users; }
    public void setUsers(Set<User> value) { this.Users = value; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetId", nullable = false)
    private Integer ImageAssetId;

    @Column(name = "FileName", nullable = false, length = 130)
    private String FileName;

    @Column(name = "FileNameOnDisk", nullable = false, length = 50)
    private String FileNameOnDisk;

    @Column(name = "FileExtension", nullable = false, length = 30)
    private String FileExtension;

    @Column(name = "VerificationToken", nullable = false, length = 6, columnDefinition = "char(6)")
    private String VerificationToken;

    @Column(name = "WidthInPixels", nullable = false)
    private Integer WidthInPixels;

    @Column(name = "HeightInPixels", nullable = false)
    private Integer HeightInPixels;

    @Column(name = "ImageCropAnchorLocationId")
    private Integer DefaultAnchorLocation;

    @Column(name = "Title", nullable = false, length = 130)
    private String Title;

    @Column(name = "FileSizeInBytes", nullable = false)
    private Long FileSizeInBytes;

    @Column(name = "FileUpdateDate", nullable = false)
    private LocalDateTime FileUpdateDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @Column(name = "UpdaterId", nullable = false)
    private Integer UpdaterId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UpdaterId", nullable = false, insertable = false, updatable = false)
    private User Updater;

    @OneToMany(mappedBy = "ImageAsset", fetch = FetchType.LAZY)
    private Set<ImageAssetGroupItem> ImageAssetGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "ImageAsset", fetch = FetchType.LAZY)
    private Set<ImageAssetTag> ImageAssetTags = new HashSet<>();

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { this.ImageAssetId = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }

    public String getFileNameOnDisk() { return FileNameOnDisk; }
    public void setFileNameOnDisk(String value) { this.FileNameOnDisk = value; }

    public String getFileExtension() { return FileExtension; }
    public void setFileExtension(String value) { this.FileExtension = value; }

    public String getVerificationToken() { return VerificationToken; }
    public void setVerificationToken(String value) { this.VerificationToken = value; }

    public Integer getWidthInPixels() { return WidthInPixels; }
    public void setWidthInPixels(Integer value) { this.WidthInPixels = value; }

    public Integer getHeightInPixels() { return HeightInPixels; }
    public void setHeightInPixels(Integer value) { this.HeightInPixels = value; }

    public Integer getDefaultAnchorLocation() { return DefaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer value) { this.DefaultAnchorLocation = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }

    public Long getFileSizeInBytes() { return FileSizeInBytes; }
    public void setFileSizeInBytes(Long value) { this.FileSizeInBytes = value; }

    public LocalDateTime getFileUpdateDate() { return FileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime value) { this.FileUpdateDate = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public Integer getUpdaterId() { return UpdaterId; }
    public void setUpdaterId(Integer value) { this.UpdaterId = value; }

    public User getUpdater() { return Updater; }
    public void setUpdater(User value) { this.Updater = value; }

    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Set<ImageAssetGroupItem> value) { this.ImageAssetGroupItems = value; }

    public Set<ImageAssetTag> getImageAssetTags() { return ImageAssetTags; }
    public void setImageAssetTags(Set<ImageAssetTag> value) { this.ImageAssetTags = value; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ImageAssetGroupId", nullable = false)
    private Integer ImageAssetGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName;

    @Column(name = "ParentImageAssetGroupId")
    private Integer ParentImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
    private ImageAssetGroup ParentImageAssetGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "ImageAssetGroup", fetch = FetchType.LAZY)
    private Set<ImageAssetGroupItem> ImageAssetGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "ParentImageAssetGroup", fetch = FetchType.LAZY)
    private Set<ImageAssetGroup> ChildImageAssetGroups = new HashSet<>();

    public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(Integer value) { this.ImageAssetGroupId = value; }

    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { this.GroupName = value; }

    public Integer getParentImageAssetGroupId() { return ParentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer value) { this.ParentImageAssetGroupId = value; }

    public ImageAssetGroup getParentImageAssetGroup() { return ParentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup value) { this.ParentImageAssetGroup = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public Set<ImageAssetGroupItem> getImageAssetGroupItems() { return ImageAssetGroupItems; }
    public void setImageAssetGroupItems(Set<ImageAssetGroupItem> value) { this.ImageAssetGroupItems = value; }

    public Set<ImageAssetGroup> getChildImageAssetGroups() { return ChildImageAssetGroups; }
    public void setChildImageAssetGroups(Set<ImageAssetGroup> value) { this.ChildImageAssetGroups = value; }
}
```

FILE: ImageAssetGroupItemKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetGroupItemKey implements Serializable {
    private static final long serialVersionUID = 1L;

    private Integer ImageAssetId;
    private Integer ImageAssetGroupId;

    public ImageAssetGroupItemKey() {
    }

    public ImageAssetGroupItemKey(Integer imageAssetId, Integer imageAssetGroupId) {
        this.ImageAssetId = imageAssetId;
        this.ImageAssetGroupId = imageAssetGroupId;
    }

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { this.ImageAssetId = value; }

    public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(Integer value) { this.ImageAssetGroupId = value; }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ImageAssetGroupItemKey)) {
            return false;
        }
        ImageAssetGroupItemKey that = (ImageAssetGroupItemKey) other;
        return Objects.equals(ImageAssetId, that.ImageAssetId)
            && Objects.equals(ImageAssetGroupId, that.ImageAssetGroupId);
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
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItemKey.class)
public class ImageAssetGroupItem {
    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private Integer ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetId", nullable = false, insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "ImageAssetGroupId", nullable = false)
    private Integer ImageAssetGroupId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetGroupId", nullable = false, insertable = false, updatable = false)
    private ImageAssetGroup ImageAssetGroup;

    @Column(name = "Ordering", nullable = false)
    private Integer Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { this.ImageAssetId = value; }

    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { this.ImageAsset = value; }

    public Integer getImageAssetGroupId() { return ImageAssetGroupId; }
    public void setImageAssetGroupId(Integer value) { this.ImageAssetGroupId = value; }

    public ImageAssetGroup getImageAssetGroup() { return ImageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup value) { this.ImageAssetGroup = value; }

    public Integer getOrdering() { return Ordering; }
    public void setOrdering(Integer value) { this.Ordering = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: ImageAssetTagKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class ImageAssetTagKey implements Serializable {
    private static final long serialVersionUID = 1L;

    private Integer ImageAssetId;
    private Integer TagId;

    public ImageAssetTagKey() {
    }

    public ImageAssetTagKey(Integer imageAssetId, Integer tagId) {
        this.ImageAssetId = imageAssetId;
        this.TagId = tagId;
    }

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { this.ImageAssetId = value; }

    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { this.TagId = value; }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof ImageAssetTagKey)) {
            return false;
        }
        ImageAssetTagKey that = (ImageAssetTagKey) other;
        return Objects.equals(ImageAssetId, that.ImageAssetId)
            && Objects.equals(TagId, that.TagId);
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
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTagKey.class)
public class ImageAssetTag {
    @Id
    @Column(name = "ImageAssetId", nullable = false)
    private Integer ImageAssetId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "ImageAssetId", nullable = false, insertable = false, updatable = false)
    private ImageAsset ImageAsset;

    @Id
    @Column(name = "TagId", nullable = false)
    private Integer TagId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TagId", nullable = false, insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    public Integer getImageAssetId() { return ImageAssetId; }
    public void setImageAssetId(Integer value) { this.ImageAssetId = value; }

    public ImageAsset getImageAsset() { return ImageAsset; }
    public void setImageAsset(ImageAsset value) { this.ImageAsset = value; }

    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { this.TagId = value; }

    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { this.Tag = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: Locale.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "LocaleId", nullable = false)
    private Integer LocaleId;

    @Column(name = "ParentLocaleId")
    private Integer ParentLocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentLocaleId", insertable = false, updatable = false)
    private Locale ParentLocale;

    @Column(name = "IETFLanguageTag", nullable = false, length = 16)
    private String IETFLanguageTag;

    @Column(name = "LocaleName", nullable = false, length = 64)
    private String LocaleName;

    @Column(name = "IsActive", nullable = false)
    private Boolean IsActive;

    @OneToMany(mappedBy = "ParentLocale", fetch = FetchType.LAZY)
    private Set<Locale> ChildLocales = new HashSet<>();

    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { this.LocaleId = value; }

    public Integer getParentLocaleId() { return ParentLocaleId; }
    public void setParentLocaleId(Integer value) { this.ParentLocaleId = value; }

    public Locale getParentLocale() { return ParentLocale; }
    public void setParentLocale(Locale value) { this.ParentLocale = value; }

    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String value) { this.IETFLanguageTag = value; }

    public String getLocaleName() { return LocaleName; }
    public void setLocaleName(String value) { this.LocaleName = value; }

    public Boolean getIsActive() { return IsActive; }
    public void setIsActive(Boolean value) { this.IsActive = value; }

    public Set<Locale> getChildLocales() { return ChildLocales; }
    public void setChildLocales(Set<Locale> value) { this.ChildLocales = value; }
}
```

FILE: Page.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", nullable = false, insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId")
    private Integer LocaleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "LocaleId", insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath;

    @Column(name = "PageTypeId", nullable = false)
    private Integer PageTypeId;

    @Column(name = "CustomEntityDefinitionCode", length = 6, columnDefinition = "char(6)")
    private String CustomEntityDefinitionCode;

    @Column(name = "PublishStatusCode", nullable = false, length = 1, columnDefinition = "char(1)")
    private String PublishStatusCode;

    @Column(name = "PublishDate")
    private LocalDateTime PublishDate;

    @Column(name = "LastPublishDate")
    private LocalDateTime LastPublishDate;

    @Column(name = "AccessRuleViolationActionId", nullable = false)
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3, columnDefinition = "char(3)")
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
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

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { this.PageId = value; }

    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { this.LocaleId = value; }

    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { this.Locale = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }

    public Integer getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(Integer value) { this.PageTypeId = value; }

    public String getCustomEntityDefinitionCode() { return CustomEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String value) { this.CustomEntityDefinitionCode = value; }

    public String getPublishStatusCode() { return PublishStatusCode; }
    public void setPublishStatusCode(String value) { this.PublishStatusCode = value; }

    public LocalDateTime getPublishDate() { return PublishDate; }
    public void setPublishDate(LocalDateTime value) { this.PublishDate = value; }

    public LocalDateTime getLastPublishDate() { return LastPublishDate; }
    public void setLastPublishDate(LocalDateTime value) { this.LastPublishDate = value; }

    public Integer getAccessRuleViolationActionId() { return AccessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer value) { this.AccessRuleViolationActionId = value; }

    public String getUserAreaCodeForSignInRedirect() { return UserAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String value) { this.UserAreaCodeForSignInRedirect = value; }

    public UserArea getUserAreaForSignInRedirect() { return UserAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea value) { this.UserAreaForSignInRedirect = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public Set<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Set<PageGroupItem> value) { this.PageGroupItems = value; }

    public Set<PageTag> getPageTags() { return PageTags; }
    public void setPageTags(Set<PageTag> value) { this.PageTags = value; }

    public Set<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Set<PageVersion> value) { this.PageVersions = value; }

    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> value) { this.PagePublishStatusQueries = value; }

    public Set<PageAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Set<PageAccessRule> value) { this.AccessRules = value; }

    public Integer getId() { return PageId; }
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
    private Integer PageAccessRuleId;

    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", nullable = false, insertable = false, updatable = false)
    private Page Page;

    @Column(name = "UserAreaCode", nullable = false, length = 3, columnDefinition = "char(3)")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", nullable = false, insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    public Integer getPageAccessRuleId() { return PageAccessRuleId; }
    public void setPageAccessRuleId(Integer value) { this.PageAccessRuleId = value; }

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { this.PageId = value; }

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

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public Integer getId() { return PageAccessRuleId; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageBlockTypeId", nullable = false)
    private Integer PageBlockTypeId;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "Description", columnDefinition = "nvarchar(max)")
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName;

    @Column(name = "IsArchived", nullable = false)
    private Boolean IsArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageBlockType", fetch = FetchType.LAZY)
    private Set<PageBlockTypeTemplate> PageBlockTemplates = new HashSet<>();

    @OneToMany(mappedBy = "PageBlockType", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public Integer getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(Integer value) { this.PageBlockTypeId = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public String getDescription() { return Description; }
    public void setDescription(String value) { this.Description = value; }

    public String getFileName() { return FileName; }
    public void setFileName(String value) { this.FileName = value; }

    public Boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(Boolean value) { this.IsArchived = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public Set<PageBlockTypeTemplate> getPageBlockTemplates() { return PageBlockTemplates; }
    public void setPageBlockTemplates(Set<PageBlockTypeTemplate> value) { this.PageBlockTemplates = value; }

    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> value) { this.PageVersionBlocks = value; }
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
    private Integer PageBlockTypeTemplateId;

    @Column(name = "PageBlockTypeId", nullable = false)
    private Integer PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageBlockTypeId", nullable = false, insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "Description", columnDefinition = "nvarchar(max)")
    private String Description;

    @Column(name = "FileName", nullable = false, length = 50)
    private String FileName;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { this.PageBlockTypeTemplateId = value; }

    public Integer getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(Integer value) { this.PageBlockTypeId = value; }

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
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @Column(name = "ParentPageDirectoryId")
    private Integer ParentPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageDirectoryId", insertable = false, updatable = false)
    private PageDirectory ParentPageDirectory;

    @Column(name = "Name", length = 200)
    private String Name;

    @Column(name = "UrlPath", nullable = false, length = 200)
    private String UrlPath;

    @Column(name = "AccessRuleViolationActionId")
    private Integer AccessRuleViolationActionId;

    @Column(name = "UserAreaCodeForSignInRedirect", length = 3, columnDefinition = "char(3)")
    private String UserAreaCodeForSignInRedirect;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
    private UserArea UserAreaForSignInRedirect;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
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

    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { this.PageDirectoryId = value; }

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

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public Set<Page> getPages() { return Pages; }
    public void setPages(Set<Page> value) { this.Pages = value; }

    public Set<PageDirectory> getChildPageDirectories() { return ChildPageDirectories; }
    public void setChildPageDirectories(Set<PageDirectory> value) { this.ChildPageDirectories = value; }

    public Set<PageDirectoryLocale> getPageDirectoryLocales() { return PageDirectoryLocales; }
    public void setPageDirectoryLocales(Set<PageDirectoryLocale> value) { this.PageDirectoryLocales = value; }

    public Set<PageDirectoryAccessRule> getAccessRules() { return AccessRules; }
    public void setAccessRules(Set<PageDirectoryAccessRule> value) { this.AccessRules = value; }

    public Set<PageDirectoryClosure> getAncestorPageDirectories() { return AncestorPageDirectories; }
    public void setAncestorPageDirectories(Set<PageDirectoryClosure> value) { this.AncestorPageDirectories = value; }

    public Set<PageDirectoryClosure> getDescendantPageDirectories() { return DescendantPageDirectories; }
    public void setDescendantPageDirectories(Set<PageDirectoryClosure> value) { this.DescendantPageDirectories = value; }

    public PageDirectoryPath getPageDirectoryPath() { return PageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath value) { this.PageDirectoryPath = value; }

    public Integer getId() { return PageDirectoryId; }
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
    private Integer PageDirectoryAccessRuleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", nullable = false, insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "UserAreaCode", nullable = false, length = 3, columnDefinition = "char(3)")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", nullable = false, insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "RoleId")
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "RoleId", insertable = false, updatable = false)
    private Role Role;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    public Integer getPageDirectoryAccessRuleId() { return PageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(Integer value) { this.PageDirectoryAccessRuleId = value; }

    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { this.PageDirectoryId = value; }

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

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public Integer getId() { return PageDirectoryAccessRuleId; }
}
```

FILE: PageDirectoryClosureKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageDirectoryClosureKey implements Serializable {
    private static final long serialVersionUID = 1L;

    private Integer AncestorPageDirectoryId;
    private Integer DescendantPageDirectoryId;

    public PageDirectoryClosureKey() {
    }

    public PageDirectoryClosureKey(Integer ancestorPageDirectoryId, Integer descendantPageDirectoryId) {
        this.AncestorPageDirectoryId = ancestorPageDirectoryId;
        this.DescendantPageDirectoryId = descendantPageDirectoryId;
    }

    public Integer getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(Integer value) { this.AncestorPageDirectoryId = value; }

    public Integer getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(Integer value) { this.DescendantPageDirectoryId = value; }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof PageDirectoryClosureKey)) {
            return false;
        }
        PageDirectoryClosureKey that = (PageDirectoryClosureKey) other;
        return Objects.equals(AncestorPageDirectoryId, that.AncestorPageDirectoryId)
            && Objects.equals(DescendantPageDirectoryId, that.DescendantPageDirectoryId);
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
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosureKey.class)
public class PageDirectoryClosure {
    @Id
    @Column(name = "AncestorPageDirectoryId", nullable = false)
    private Integer AncestorPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "AncestorPageDirectoryId", nullable = false, insertable = false, updatable = false)
    private PageDirectory AncestorPageDirectory;

    @Id
    @Column(name = "DescendantPageDirectoryId", nullable = false)
    private Integer DescendantPageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "DescendantPageDirectoryId", nullable = false, insertable = false, updatable = false)
    private PageDirectory DescendantPageDirectory;

    @Column(name = "Distance", nullable = false)
    private Integer Distance;

    public Integer getAncestorPageDirectoryId() { return AncestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(Integer value) { this.AncestorPageDirectoryId = value; }

    public PageDirectory getAncestorPageDirectory() { return AncestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory value) { this.AncestorPageDirectory = value; }

    public Integer getDescendantPageDirectoryId() { return DescendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(Integer value) { this.DescendantPageDirectoryId = value; }

    public PageDirectory getDescendantPageDirectory() { return DescendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory value) { this.DescendantPageDirectory = value; }

    public Integer getDistance() { return Distance; }
    public void setDistance(Integer value) { this.Distance = value; }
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
    private Integer PageDirectoryLocaleId;

    @Column(name = "PageDirectoryId", nullable = false)
    private Integer PageDirectoryId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageDirectoryId", nullable = false, insertable = false, updatable = false)
    private PageDirectory PageDirectory;

    @Column(name = "LocaleId", nullable = false)
    private Integer LocaleId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "LocaleId", nullable = false, insertable = false, updatable = false)
    private Locale Locale;

    @Column(name = "UrlPath", nullable = false, length = 64)
    private String UrlPath;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    public Integer getPageDirectoryLocaleId() { return PageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(Integer value) { this.PageDirectoryLocaleId = value; }

    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public Integer getLocaleId() { return LocaleId; }
    public void setLocaleId(Integer value) { this.LocaleId = value; }

    public Locale getLocale() { return Locale; }
    public void setLocale(Locale value) { this.Locale = value; }

    public String getUrlPath() { return UrlPath; }
    public void setUrlPath(String value) { this.UrlPath = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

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
    private Integer PageDirectoryId;

    @OneToOne(fetch = FetchType.LAZY, optional = false)
    @MapsId
    @JoinColumn(name = "PageDirectoryId", nullable = false)
    private PageDirectory PageDirectory;

    @Column(name = "Depth", nullable = false)
    private Integer Depth;

    @Column(name = "FullUrlPath", nullable = false, columnDefinition = "nvarchar(max)")
    private String FullUrlPath;

    public Integer getPageDirectoryId() { return PageDirectoryId; }
    public void setPageDirectoryId(Integer value) { this.PageDirectoryId = value; }

    public PageDirectory getPageDirectory() { return PageDirectory; }
    public void setPageDirectory(PageDirectory value) { this.PageDirectory = value; }

    public Integer getDepth() { return Depth; }
    public void setDepth(Integer value) { this.Depth = value; }

    public String getFullUrlPath() { return FullUrlPath; }
    public void setFullUrlPath(String value) { this.FullUrlPath = value; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageGroupId", nullable = false)
    private Integer PageGroupId;

    @Column(name = "GroupName", nullable = false, length = 64)
    private String GroupName;

    @Column(name = "ParentPageGroupId")
    private Integer ParentGroupId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ParentPageGroupId", insertable = false, updatable = false)
    private PageGroup ParentPageGroup;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageGroup", fetch = FetchType.LAZY)
    private Set<PageGroupItem> PageGroupItems = new HashSet<>();

    @OneToMany(mappedBy = "ParentPageGroup", fetch = FetchType.LAZY)
    private Set<PageGroup> ChildPageGroups = new HashSet<>();

    public Integer getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(Integer value) { this.PageGroupId = value; }

    public String getGroupName() { return GroupName; }
    public void setGroupName(String value) { this.GroupName = value; }

    public Integer getParentGroupId() { return ParentGroupId; }
    public void setParentGroupId(Integer value) { this.ParentGroupId = value; }

    public PageGroup getParentPageGroup() { return ParentPageGroup; }
    public void setParentPageGroup(PageGroup value) { this.ParentPageGroup = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public Set<PageGroupItem> getPageGroupItems() { return PageGroupItems; }
    public void setPageGroupItems(Set<PageGroupItem> value) { this.PageGroupItems = value; }

    public Set<PageGroup> getChildPageGroups() { return ChildPageGroups; }
    public void setChildPageGroups(Set<PageGroup> value) { this.ChildPageGroups = value; }
}
```

FILE: PageGroupItemKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageGroupItemKey implements Serializable {
    private static final long serialVersionUID = 1L;

    private Integer PageId;
    private Integer PageGroupId;

    public PageGroupItemKey() {
    }

    public PageGroupItemKey(Integer pageId, Integer pageGroupId) {
        this.PageId = pageId;
        this.PageGroupId = pageGroupId;
    }

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { this.PageId = value; }

    public Integer getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(Integer value) { this.PageGroupId = value; }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof PageGroupItemKey)) {
            return false;
        }
        PageGroupItemKey that = (PageGroupItemKey) other;
        return Objects.equals(PageId, that.PageId)
            && Objects.equals(PageGroupId, that.PageGroupId);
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
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItemKey.class)
public class PageGroupItem {
    @Id
    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", nullable = false, insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "PageGroupId", nullable = false)
    private Integer PageGroupId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageGroupId", nullable = false, insertable = false, updatable = false)
    private PageGroup PageGroup;

    @Column(name = "Ordering", nullable = false)
    private Integer Ordering;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { this.PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }

    public Integer getPageGroupId() { return PageGroupId; }
    public void setPageGroupId(Integer value) { this.PageGroupId = value; }

    public PageGroup getPageGroup() { return PageGroup; }
    public void setPageGroup(PageGroup value) { this.PageGroup = value; }

    public Integer getOrdering() { return Ordering; }
    public void setOrdering(Integer value) { this.Ordering = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: PagePublishStatusQueryKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PagePublishStatusQueryKey implements Serializable {
    private static final long serialVersionUID = 1L;

    private Integer PageId;
    private Short PublishStatusQueryId;

    public PagePublishStatusQueryKey() {
    }

    public PagePublishStatusQueryKey(Integer pageId, Short publishStatusQueryId) {
        this.PageId = pageId;
        this.PublishStatusQueryId = publishStatusQueryId;
    }

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { this.PageId = value; }

    public Short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(Short value) { this.PublishStatusQueryId = value; }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof PagePublishStatusQueryKey)) {
            return false;
        }
        PagePublishStatusQueryKey that = (PagePublishStatusQueryKey) other;
        return Objects.equals(PageId, that.PageId)
            && Objects.equals(PublishStatusQueryId, that.PublishStatusQueryId);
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
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQueryKey.class)
public class PagePublishStatusQuery {
    @Id
    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @Id
    @Column(name = "PublishStatusQueryId", nullable = false)
    private Short PublishStatusQueryId;

    @Column(name = "PageVersionId", nullable = false)
    private Integer PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", nullable = false, insertable = false, updatable = false)
    private Page Page;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageVersionId", nullable = false, insertable = false, updatable = false)
    private PageVersion PageVersion;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { this.PageId = value; }

    public Short getPublishStatusQueryId() { return PublishStatusQueryId; }
    public void setPublishStatusQueryId(Short value) { this.PublishStatusQueryId = value; }

    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer value) { this.PageVersionId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }

    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { this.PageVersion = value; }
}
```

FILE: PageTagKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class PageTagKey implements Serializable {
    private static final long serialVersionUID = 1L;

    private Integer PageId;
    private Integer TagId;

    public PageTagKey() {
    }

    public PageTagKey(Integer pageId, Integer tagId) {
        this.PageId = pageId;
        this.TagId = tagId;
    }

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { this.PageId = value; }

    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { this.TagId = value; }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof PageTagKey)) {
            return false;
        }
        PageTagKey that = (PageTagKey) other;
        return Objects.equals(PageId, that.PageId)
            && Objects.equals(TagId, that.TagId);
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
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTagKey.class)
public class PageTag {
    @Id
    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", nullable = false, insertable = false, updatable = false)
    private Page Page;

    @Id
    @Column(name = "TagId", nullable = false)
    private Integer TagId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "TagId", nullable = false, insertable = false, updatable = false)
    private Tag Tag;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { this.PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }

    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { this.TagId = value; }

    public Tag getTag() { return Tag; }
    public void setTag(Tag value) { this.Tag = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateId", nullable = false)
    private Integer PageTemplateId;

    @Column(name = "PageTypeId", nullable = false)
    private Integer PageTypeId;

    @Column(name = "FileName", nullable = false, length = 100)
    private String FileName;

    @Column(name = "FullPath", nullable = false, length = 400)
    private String FullPath;

    @Column(name = "Name", nullable = false, length = 100)
    private String Name;

    @Column(name = "Description", columnDefinition = "nvarchar(max)")
    private String Description;

    @Column(name = "CustomEntityDefinitionCode", length = 6, columnDefinition = "char(6)")
    private String CustomEntityDefinitionCode;

    @Column(name = "CustomEntityModelType", length = 400)
    private String CustomEntityModelType;

    @Column(name = "IsArchived", nullable = false)
    private Boolean IsArchived;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplate", fetch = FetchType.LAZY)
    private Set<PageTemplateRegion> PageTemplateRegions = new HashSet<>();

    @OneToMany(mappedBy = "PageTemplate", fetch = FetchType.LAZY)
    private Set<PageVersion> PageVersions = new HashSet<>();

    public Integer getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(Integer value) { this.PageTemplateId = value; }

    public Integer getPageTypeId() { return PageTypeId; }
    public void setPageTypeId(Integer value) { this.PageTypeId = value; }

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

    public Boolean getIsArchived() { return IsArchived; }
    public void setIsArchived(Boolean value) { this.IsArchived = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public Set<PageTemplateRegion> getPageTemplateRegions() { return PageTemplateRegions; }
    public void setPageTemplateRegions(Set<PageTemplateRegion> value) { this.PageTemplateRegions = value; }

    public Set<PageVersion> getPageVersions() { return PageVersions; }
    public void setPageVersions(Set<PageVersion> value) { this.PageVersions = value; }

    public boolean isCustomEntityTemplate() {
        return CustomEntityDefinitionCode != null && !CustomEntityDefinitionCode.isBlank();
    }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageTemplateRegionId", nullable = false)
    private Integer PageTemplateRegionId;

    @Column(name = "PageTemplateId", nullable = false)
    private Integer PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateId", nullable = false, insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "Name", nullable = false, length = 50)
    private String Name;

    @Column(name = "IsCustomEntityRegion", nullable = false)
    private Boolean IsCustomEntityRegion;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    @OneToMany(mappedBy = "PageTemplateRegion", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public Integer getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(Integer value) { this.PageTemplateRegionId = value; }

    public Integer getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(Integer value) { this.PageTemplateId = value; }

    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { this.PageTemplate = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public Boolean getIsCustomEntityRegion() { return IsCustomEntityRegion; }
    public void setIsCustomEntityRegion(Boolean value) { this.IsCustomEntityRegion = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> value) { this.PageVersionBlocks = value; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PageVersionId", nullable = false)
    private Integer PageVersionId;

    @Column(name = "PageId", nullable = false)
    private Integer PageId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageId", nullable = false, insertable = false, updatable = false)
    private Page Page;

    @Column(name = "PageTemplateId", nullable = false)
    private Integer PageTemplateId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateId", nullable = false, insertable = false, updatable = false)
    private PageTemplate PageTemplate;

    @Column(name = "DisplayVersion", nullable = false)
    private Integer DisplayVersion;

    @Column(name = "Title", nullable = false, length = 300)
    private String Title;

    @Column(name = "MetaDescription", length = 300)
    private String MetaDescription;

    @Column(name = "WorkFlowStatusId", nullable = false)
    private Integer WorkFlowStatusId;

    @Column(name = "ExcludeFromSitemap", nullable = false)
    private Boolean ExcludeFromSitemap;

    @Column(name = "OpenGraphTitle", length = 300)
    private String OpenGraphTitle;

    @Column(name = "OpenGraphDescription", columnDefinition = "nvarchar(max)")
    private String OpenGraphDescription;

    @Column(name = "OpenGraphImageId")
    private Integer OpenGraphImageId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "OpenGraphImageId", insertable = false, updatable = false)
    private ImageAsset OpenGraphImageAsset;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    @OneToMany(mappedBy = "PageVersion", fetch = FetchType.LAZY)
    private Set<PagePublishStatusQuery> PagePublishStatusQueries = new HashSet<>();

    @OneToMany(mappedBy = "PageVersion", fetch = FetchType.LAZY)
    private Set<PageVersionBlock> PageVersionBlocks = new HashSet<>();

    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer value) { this.PageVersionId = value; }

    public Integer getPageId() { return PageId; }
    public void setPageId(Integer value) { this.PageId = value; }

    public Page getPage() { return Page; }
    public void setPage(Page value) { this.Page = value; }

    public Integer getPageTemplateId() { return PageTemplateId; }
    public void setPageTemplateId(Integer value) { this.PageTemplateId = value; }

    public PageTemplate getPageTemplate() { return PageTemplate; }
    public void setPageTemplate(PageTemplate value) { this.PageTemplate = value; }

    public Integer getDisplayVersion() { return DisplayVersion; }
    public void setDisplayVersion(Integer value) { this.DisplayVersion = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }

    public String getMetaDescription() { return MetaDescription; }
    public void setMetaDescription(String value) { this.MetaDescription = value; }

    public Integer getWorkFlowStatusId() { return WorkFlowStatusId; }
    public void setWorkFlowStatusId(Integer value) { this.WorkFlowStatusId = value; }

    public Boolean getExcludeFromSitemap() { return ExcludeFromSitemap; }
    public void setExcludeFromSitemap(Boolean value) { this.ExcludeFromSitemap = value; }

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

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public Set<PagePublishStatusQuery> getPagePublishStatusQueries() { return PagePublishStatusQueries; }
    public void setPagePublishStatusQueries(Set<PagePublishStatusQuery> value) { this.PagePublishStatusQueries = value; }

    public Set<PageVersionBlock> getPageVersionBlocks() { return PageVersionBlocks; }
    public void setPageVersionBlocks(Set<PageVersionBlock> value) { this.PageVersionBlocks = value; }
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
    private Integer PageVersionBlockId;

    @Column(name = "PageVersionId", nullable = false)
    private Integer PageVersionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageVersionId", nullable = false, insertable = false, updatable = false)
    private PageVersion PageVersion;

    @Column(name = "PageTemplateRegionId", nullable = false)
    private Integer PageTemplateRegionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageTemplateRegionId", nullable = false, insertable = false, updatable = false)
    private PageTemplateRegion PageTemplateRegion;

    @Column(name = "PageBlockTypeId", nullable = false)
    private Integer PageBlockTypeId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PageBlockTypeId", nullable = false, insertable = false, updatable = false)
    private PageBlockType PageBlockType;

    @Column(name = "SerializedData", nullable = false, columnDefinition = "nvarchar(max)")
    private String SerializedData;

    @Column(name = "Ordering", nullable = false)
    private Integer Ordering;

    @Column(name = "PageBlockTypeTemplateId")
    private Integer PageBlockTypeTemplateId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
    private PageBlockTypeTemplate PageBlockTypeTemplate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId", nullable = false)
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "CreatorId", nullable = false, insertable = false, updatable = false)
    private User Creator;

    @Column(name = "UpdateDate", nullable = false)
    private LocalDateTime UpdateDate;

    public Integer getPageVersionBlockId() { return PageVersionBlockId; }
    public void setPageVersionBlockId(Integer value) { this.PageVersionBlockId = value; }

    public Integer getPageVersionId() { return PageVersionId; }
    public void setPageVersionId(Integer value) { this.PageVersionId = value; }

    public PageVersion getPageVersion() { return PageVersion; }
    public void setPageVersion(PageVersion value) { this.PageVersion = value; }

    public Integer getPageTemplateRegionId() { return PageTemplateRegionId; }
    public void setPageTemplateRegionId(Integer value) { this.PageTemplateRegionId = value; }

    public PageTemplateRegion getPageTemplateRegion() { return PageTemplateRegion; }
    public void setPageTemplateRegion(PageTemplateRegion value) { this.PageTemplateRegion = value; }

    public Integer getPageBlockTypeId() { return PageBlockTypeId; }
    public void setPageBlockTypeId(Integer value) { this.PageBlockTypeId = value; }

    public PageBlockType getPageBlockType() { return PageBlockType; }
    public void setPageBlockType(PageBlockType value) { this.PageBlockType = value; }

    public String getSerializedData() { return SerializedData; }
    public void setSerializedData(String value) { this.SerializedData = value; }

    public Integer getOrdering() { return Ordering; }
    public void setOrdering(Integer value) { this.Ordering = value; }

    public Integer getPageBlockTypeTemplateId() { return PageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer value) { this.PageBlockTypeTemplateId = value; }

    public PageBlockTypeTemplate getPageBlockTypeTemplate() { return PageBlockTypeTemplate; }
    public void setPageBlockTypeTemplate(PageBlockTypeTemplate value) { this.PageBlockTypeTemplate = value; }

    public LocalDateTime getCreateDate() { return CreateDate; }
    public void setCreateDate(LocalDateTime value) { this.CreateDate = value; }

    public Integer getCreatorId() { return CreatorId; }
    public void setCreatorId(Integer value) { this.CreatorId = value; }

    public User getCreator() { return Creator; }
    public void setCreator(User value) { this.Creator = value; }

    public LocalDateTime getUpdateDate() { return UpdateDate; }
    public void setUpdateDate(LocalDateTime value) { this.UpdateDate = value; }

    public Integer getVersionBlockId() { return PageVersionBlockId; }
}
```

FILE: Permission.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "PermissionId", nullable = false)
    private Integer PermissionId;

    @Column(name = "EntityDefinitionCode", length = 6, columnDefinition = "char(6)")
    private String EntityDefinitionCode;

    @Column(name = "PermissionCode", nullable = false, length = 6, columnDefinition = "char(6)")
    private String PermissionCode;

    @OneToMany(mappedBy = "Permission", fetch = FetchType.LAZY)
    private Set<RolePermission> RolePermissions = new HashSet<>();

    public Integer getPermissionId() { return PermissionId; }
    public void setPermissionId(Integer value) { this.PermissionId = value; }

    public String getEntityDefinitionCode() { return EntityDefinitionCode; }
    public void setEntityDefinitionCode(String value) { this.EntityDefinitionCode = value; }

    public String getPermissionCode() { return PermissionCode; }
    public void setPermissionCode(String value) { this.PermissionCode = value; }

    public Set<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(Set<RolePermission> value) { this.RolePermissions = value; }

    public String getUniqueCode() {
        String code = (EntityDefinitionCode == null ? "" : EntityDefinitionCode)
            + (PermissionCode == null ? "" : PermissionCode);
        return code.toUpperCase(java.util.Locale.ROOT);
    }

    public String getRequiredUniqueCode() {
        String code = getUniqueCode();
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
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "RoleId", nullable = false)
    private Integer RoleId;

    @Column(name = "Title", nullable = false, length = 50)
    private String Title;

    @Column(name = "RoleCode", length = 3, columnDefinition = "char(3)")
    private String RoleCode;

    @Column(name = "UserAreaCode", nullable = false, length = 3, columnDefinition = "char(3)")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", nullable = false, insertable = false, updatable = false)
    private UserArea UserArea;

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private Set<RolePermission> RolePermissions = new HashSet<>();

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private Set<PageAccessRule> PageAccessRules = new HashSet<>();

    @OneToMany(mappedBy = "Role", fetch = FetchType.LAZY)
    private Set<PageDirectoryAccessRule> PageDirectoryAccessRules = new HashSet<>();

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { this.RoleId = value; }

    public String getTitle() { return Title; }
    public void setTitle(String value) { this.Title = value; }

    public String getRoleCode() { return RoleCode; }
    public void setRoleCode(String value) { this.RoleCode = value; }

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public UserArea getUserArea() { return UserArea; }
    public void setUserArea(UserArea value) { this.UserArea = value; }

    public Set<RolePermission> getRolePermissions() { return RolePermissions; }
    public void setRolePermissions(Set<RolePermission> value) { this.RolePermissions = value; }

    public Set<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(Set<PageAccessRule> value) { this.PageAccessRules = value; }

    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> value) { this.PageDirectoryAccessRules = value; }
}
```

FILE: RolePermissionKey.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import java.io.Serializable;
import java.util.Objects;

public class RolePermissionKey implements Serializable {
    private static final long serialVersionUID = 1L;

    private Integer RoleId;
    private Integer PermissionId;

    public RolePermissionKey() {
    }

    public RolePermissionKey(Integer roleId, Integer permissionId) {
        this.RoleId = roleId;
        this.PermissionId = permissionId;
    }

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { this.RoleId = value; }

    public Integer getPermissionId() { return PermissionId; }
    public void setPermissionId(Integer value) { this.PermissionId = value; }

    @Override
    public boolean equals(Object other) {
        if (this == other) {
            return true;
        }
        if (!(other instanceof RolePermissionKey)) {
            return false;
        }
        RolePermissionKey that = (RolePermissionKey) other;
        return Objects.equals(RoleId, that.RoleId)
            && Objects.equals(PermissionId, that.PermissionId);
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
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermissionKey.class)
public class RolePermission {
    @Id
    @Column(name = "RoleId", nullable = false)
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "RoleId", nullable = false, insertable = false, updatable = false)
    private Role Role;

    @Id
    @Column(name = "PermissionId", nullable = false)
    private Integer PermissionId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "PermissionId", nullable = false, insertable = false, updatable = false)
    private Permission Permission;

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { this.RoleId = value; }

    public Role getRole() { return Role; }
    public void setRole(Role value) { this.Role = value; }

    public Integer getPermissionId() { return PermissionId; }
    public void setPermissionId(Integer value) { this.PermissionId = value; }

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
    private Integer TagId;

    @Column(name = "TagText", nullable = false, length = 32)
    private String TagText;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    public Integer getTagId() { return TagId; }
    public void setTagId(Integer value) { this.TagId = value; }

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

@Entity
@Table(name = "`User`", schema = "{{schema}}")
public class User {
    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "UserId", nullable = false)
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

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "EmailDomainId", insertable = false, updatable = false)
    private EmailDomain EmailDomain;

    @Column(name = "Password", columnDefinition = "nvarchar(max)")
    private String Password;

    @Column(name = "PasswordHashVersion")
    private Integer PasswordHashVersion;

    @Column(name = "SecurityStamp", nullable = false, columnDefinition = "nvarchar(max)")
    private String SecurityStamp;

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
    private Boolean RequirePasswordChange;

    @Column(name = "RoleId", nullable = false)
    private Integer RoleId;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "RoleId", nullable = false, insertable = false, updatable = false)
    private Role Role;

    @Column(name = "UserAreaCode", nullable = false, length = 3, columnDefinition = "char(3)")
    private String UserAreaCode;

    @ManyToOne(fetch = FetchType.LAZY, optional = false)
    @JoinColumn(name = "UserAreaCode", nullable = false, insertable = false, updatable = false)
    private UserArea UserArea;

    @Column(name = "IsSystemAccount")
    private Boolean IsSystemAccount;

    @Column(name = "AccountVerifiedDate")
    private LocalDateTime AccountVerifiedDate;

    @Column(name = "CreateDate", nullable = false)
    private LocalDateTime CreateDate;

    @Column(name = "CreatorId")
    private Integer CreatorId;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CreatorId", insertable = false, updatable = false)
    private User Creator;

    public Integer getUserId() { return UserId; }
    public void setUserId(Integer value) { this.UserId = value; }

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

    public Boolean getRequirePasswordChange() { return RequirePasswordChange; }
    public void setRequirePasswordChange(Boolean value) { this.RequirePasswordChange = value; }

    public Integer getRoleId() { return RoleId; }
    public void setRoleId(Integer value) { this.RoleId = value; }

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

    public boolean isEnabled() {
        return DeletedDate == null && DeactivatedDate == null;
    }

    public boolean canSignIn() {
        return !Boolean.TRUE.equals(IsSystemAccount) && DeletedDate == null && DeactivatedDate == null;
    }
}
```

FILE: UserArea.java | JavaEntity
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.*;
import java.util.HashSet;
import java.util.Set;

@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
    @Id
    @Column(name = "UserAreaCode", nullable = false, length = 3, columnDefinition = "char(3)")
    private String UserAreaCode;

    @Column(name = "Name", length = 20)
    private String Name;

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private Set<User> Users = new HashSet<>();

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private Set<PageAccessRule> PageAccessRules = new HashSet<>();

    @OneToMany(mappedBy = "UserArea", fetch = FetchType.LAZY)
    private Set<PageDirectoryAccessRule> PageDirectoryAccessRules = new HashSet<>();

    public String getUserAreaCode() { return UserAreaCode; }
    public void setUserAreaCode(String value) { this.UserAreaCode = value; }

    public String getName() { return Name; }
    public void setName(String value) { this.Name = value; }

    public Set<User> getUsers() { return Users; }
    public void setUsers(Set<User> value) { this.Users = value; }

    public Set<PageAccessRule> getPageAccessRules() { return PageAccessRules; }
    public void setPageAccessRules(Set<PageAccessRule> value) { this.PageAccessRules = value; }

    public Set<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return PageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(Set<PageDirectoryAccessRule> value) { this.PageDirectoryAccessRules = value; }
}
```

FILE: AuthenticateUserCredentialsQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AuthenticateUserCredentialsQuery {
    public static TypedQuery<User> authenticateUserCredentialsQuery(EntityManager em, String userAreaCode, String uniqueUsername) {
        String jpql = """
            select u
            from User u
            where u.UserAreaCode = :userAreaCode
              and u.IsSystemAccount = false
              and u.DeletedDate is null
              and u.DeactivatedDate is null
              and u.UniqueUsername = :uniqueUsername
            """;
        return em.createQuery(jpql, User.class)
            .setParameter("userAreaCode", userAreaCode)
            .setParameter("uniqueUsername", uniqueUsername)
            .setMaxResults(1);
    }
}
```

FILE: AuthenticateUserCredentialsQuery.jpql | JpqlQuery
```jpql
select u
from User u
where u.UserAreaCode = :userAreaCode
  and u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllActiveLocalesQuery {
    public static TypedQuery<Locale> getAllActiveLocalesQuery(EntityManager em) {
        String jpql = """
            select l
            from Locale l
            where l.IsActive = true
            order by l.LocaleName
            """;
        return em.createQuery(jpql, Locale.class);
    }
}
```

FILE: GetAllActiveLocalesQuery.jpql | JpqlQuery
```jpql
select l
from Locale l
where l.IsActive = true
order by l.LocaleName
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageBlockTypeSummariesQuery {
    public static TypedQuery<PageBlockType> getAllPageBlockTypeSummariesQuery(EntityManager em) {
        String jpql = """
            select p
            from PageBlockType p
            left join fetch p.PageBlockTemplates
            where p.IsArchived = false
            order by p.Name
            """;
        return em.createQuery(jpql, PageBlockType.class);
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.jpql | JpqlQuery
```jpql
select p
from PageBlockType p
left join fetch p.PageBlockTemplates
where p.IsArchived = false
order by p.Name
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageDirectoryRoutesQuery {
    public static TypedQuery<PageDirectory> getAllPageDirectoryRoutesQuery(EntityManager em) {
        String jpql = """
            select d
            from PageDirectory d
            left join fetch d.AccessRules
            left join fetch d.PageDirectoryLocales
            """;
        return em.createQuery(jpql, PageDirectory.class);
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.jpql | JpqlQuery
```jpql
select d
from PageDirectory d
left join fetch d.AccessRules
left join fetch d.PageDirectoryLocales
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupMicroSummariesQuery {
    public static Query getAllPageGroupMicroSummariesQuery(EntityManager em) {
        String jpql = """
            select g.GroupName as Name,
                   g.PageGroupId as PageGroupId,
                   g.ParentGroupId as ParentGroupId
            from PageGroup g
            order by g.GroupName
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.jpql | JpqlQuery
```jpql
select g.GroupName as Name,
       g.PageGroupId as PageGroupId,
       g.ParentGroupId as ParentGroupId
from PageGroup g
order by g.GroupName
```

FILE: GetAllPageGroupSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAllPageGroupSummariesQuery {
    public static Query getAllPageGroupSummariesQuery(EntityManager em) {
        String jpql = """
            select g as PageGroup,
                   c as Creator,
                   (select count(i.PageId) from PageGroupItem i where i.PageGroupId = g.PageGroupId) as NumPages
            from PageGroup g
            join g.Creator c
            order by g.GroupName
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetAllPageGroupSummariesQuery.jpql | JpqlQuery
```jpql
select g as PageGroup,
       c as Creator,
       (select count(i.PageId) from PageGroupItem i where i.PageGroupId = g.PageGroupId) as NumPages
from PageGroup g
join g.Creator c
order by g.GroupName
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetAllPageTemplateMicroSummariesQuery {
    public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummariesQuery(EntityManager em) {
        String jpql = """
            select p
            from PageTemplate p
            where p.IsArchived = false
            order by p.FileName
            """;
        return em.createQuery(jpql, PageTemplate.class);
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.jpql | JpqlQuery
```jpql
select p
from PageTemplate p
where p.IsArchived = false
order by p.FileName
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryExecute.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryExecute {
    public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageIdQueryExecute(EntityManager em, Integer PageId) {
        String jpql = """
            select p
            from Page p
            left join fetch p.AccessRules
            where p.PageId = :PageId
            """;
        return em.createQuery(jpql, Page.class)
            .setParameter("PageId", PageId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryExecute.jpql | JpqlQuery
```jpql
select p
from Page p
left join fetch p.AccessRules
where p.PageId = :PageId
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryMapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageAccessRuleSetDetailsByPageIdQueryMapInheritedRules {
    public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdQueryMapInheritedRules(EntityManager em, Integer PageDirectoryId) {
        String jpql = """
            select d
            from PageDirectoryClosure d
            join fetch d.AncestorPageDirectory a
            left join fetch a.AccessRules
            left join fetch a.PageDirectoryPath
            where d.DescendantPageDirectoryId = :PageDirectoryId
              and exists (
                select r.PageDirectoryAccessRuleId
                from PageDirectoryAccessRule r
                where r.PageDirectoryId = d.AncestorPageDirectoryId
              )
            order by d.Distance desc
            """;
        return em.createQuery(jpql, PageDirectoryClosure.class)
            .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryMapInheritedRules.jpql | JpqlQuery
```jpql
select d
from PageDirectoryClosure d
join fetch d.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where d.DescendantPageDirectoryId = :PageDirectoryId
  and exists (
    select r.PageDirectoryAccessRuleId
    from PageDirectoryAccessRule r
    where r.PageDirectoryId = d.AncestorPageDirectoryId
  )
order by d.Distance desc
```

FILE: GetPageDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDetailsByIdQuery {
    public static TypedQuery<PageVersion> getPageDetailsByIdQuery(EntityManager em, Integer id) {
        String jpql = """
            select v
            from PageVersion v
            join fetch v.Creator
            join fetch v.PageTemplate t
            join fetch v.Page p
            join fetch p.Creator
            left join fetch p.PageTags pt
            left join fetch pt.Tag
            left join fetch v.OpenGraphImageAsset o
            left join fetch o.Creator
            where t.IsArchived = false
              and v.PageId = :id
            order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
                     case when v.WorkFlowStatusId = 4 then 1 else 0 end desc,
                     v.CreateDate desc
            """;
        return em.createQuery(jpql, PageVersion.class)
            .setParameter("id", id)
            .setMaxResults(1);
    }
}
```

FILE: GetPageDetailsByIdQuery.jpql | JpqlQuery
```jpql
select v
from PageVersion v
join fetch v.Creator
join fetch v.PageTemplate t
join fetch v.Page p
join fetch p.Creator
left join fetch p.PageTags pt
left join fetch pt.Tag
left join fetch v.OpenGraphImageAsset o
left join fetch o.Creator
where t.IsArchived = false
  and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
         case when v.WorkFlowStatusId = 4 then 1 else 0 end desc,
         v.CreateDate desc
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryExecute.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryExecute {
    public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryIdQueryExecute(EntityManager em, Integer PageDirectoryId) {
        String jpql = """
            select d
            from PageDirectory d
            left join fetch d.AccessRules
            where d.PageDirectoryId = :PageDirectoryId
            """;
        return em.createQuery(jpql, PageDirectory.class)
            .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryExecute.jpql | JpqlQuery
```jpql
select d
from PageDirectory d
left join fetch d.AccessRules
where d.PageDirectoryId = :PageDirectoryId
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapInheritedRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapInheritedRules {
    public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdQueryMapInheritedRules(EntityManager em, Integer PageDirectoryId) {
        String jpql = """
            select d
            from PageDirectoryClosure d
            join fetch d.AncestorPageDirectory a
            left join fetch a.AccessRules
            left join fetch a.PageDirectoryPath
            where d.DescendantPageDirectoryId = :PageDirectoryId
              and d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
              and exists (
                select r.PageDirectoryAccessRuleId
                from PageDirectoryAccessRule r
                where r.PageDirectoryId = d.AncestorPageDirectoryId
              )
            order by d.Distance desc
            """;
        return em.createQuery(jpql, PageDirectoryClosure.class)
            .setParameter("PageDirectoryId", PageDirectoryId);
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapInheritedRules.jpql | JpqlQuery
```jpql
select d
from PageDirectoryClosure d
join fetch d.AncestorPageDirectory a
left join fetch a.AccessRules
left join fetch a.PageDirectoryPath
where d.DescendantPageDirectoryId = :PageDirectoryId
  and d.AncestorPageDirectoryId <> d.DescendantPageDirectoryId
  and exists (
    select r.PageDirectoryAccessRuleId
    from PageDirectoryAccessRule r
    where r.PageDirectoryId = d.AncestorPageDirectoryId
  )
order by d.Distance desc
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageDirectoryEntityMicroSummariesByIdRangeQuery {
    public static Query getPageDirectoryEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> PageDirectoryIds, String Name, String EntityDefinitionCode) {
        String jpql = """
            select d.PageDirectoryId as RootEntityId,
                   coalesce(d.Name, d.UrlPath) as RootEntityTitle,
                   cast(:Name as String) as EntityDefinitionName,
                   cast(:EntityDefinitionCode as String) as EntityDefinitionCode
            from PageDirectory d
            where d.PageDirectoryId in (:PageDirectoryIds)
            """;
        return em.createQuery(jpql)
            .setParameter("PageDirectoryIds", PageDirectoryIds)
            .setParameter("Name", Name)
            .setParameter("EntityDefinitionCode", EntityDefinitionCode);
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```jpql
select d.PageDirectoryId as RootEntityId,
       coalesce(d.Name, d.UrlPath) as RootEntityTitle,
       cast(:Name as String) as EntityDefinitionName,
       cast(:EntityDefinitionCode as String) as EntityDefinitionCode
from PageDirectory d
where d.PageDirectoryId in (:PageDirectoryIds)
```

FILE: GetPageDirectoryTreeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageDirectoryTreeQuery {
    public static Query getPageDirectoryTreeQuery(EntityManager em) {
        String jpql = """
            select c as Creator,
                   d as PageDirectory,
                   (select count(p.PageId) from Page p where p.PageDirectoryId = d.PageDirectoryId) as NumPages
            from PageDirectory d
            join d.Creator c
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageDirectoryTreeQuery.jpql | JpqlQuery
```jpql
select c as Creator,
       d as PageDirectory,
       (select count(p.PageId) from Page p where p.PageDirectoryId = d.PageDirectoryId) as NumPages
from PageDirectory d
join d.Creator c
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRegionDetailsByPageVersionIdQuery {
    public static TypedQuery<PageVersionBlock> getPageRegionDetailsByPageVersionIdQuery(EntityManager em, Integer PageVersionId) {
        String jpql = """
            select m
            from PageVersionBlock m
            join m.PageBlockType t
            where t.IsArchived = false
              and m.PageVersionId = :PageVersionId
            """;
        return em.createQuery(jpql, PageVersionBlock.class)
            .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.jpql | JpqlQuery
```jpql
select m
from PageVersionBlock m
join m.PageBlockType t
where t.IsArchived = false
  and m.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdQueryQueryPage.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryQueryPage {
    public static TypedQuery<PageVersion> getPageRenderDetailsByIdQueryQueryPage(EntityManager em, Integer PageId, Integer pageVersionId) {
        String jpql = """
            select v
            from PageVersion v
            join fetch v.Page
            left join fetch v.OpenGraphImageAsset
            join fetch v.PageTemplate t
            left join fetch t.PageTemplateRegions
            where t.IsArchived = false
              and v.PageId = :PageId
              and v.PageVersionId = :pageVersionId
            """;
        return em.createQuery(jpql, PageVersion.class)
            .setParameter("PageId", PageId)
            .setParameter("pageVersionId", pageVersionId);
    }
}
```

FILE: GetPageRenderDetailsByIdQueryQueryPage.jpql | JpqlQuery
```jpql
select v
from PageVersion v
join fetch v.Page
left join fetch v.OpenGraphImageAsset
join fetch v.PageTemplate t
left join fetch t.PageTemplateRegions
where t.IsArchived = false
  and v.PageId = :PageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRenderDetailsByIdQueryGetPageBlocks.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderDetailsByIdQueryGetPageBlocks {
    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdQueryGetPageBlocks(EntityManager em, Integer PageVersionId) {
        String jpql = """
            select m
            from PageVersionBlock m
            join m.PageBlockType t
            where t.IsArchived = false
              and m.PageVersionId = :PageVersionId
            """;
        return em.createQuery(jpql, PageVersionBlock.class)
            .setParameter("PageVersionId", PageVersionId);
    }
}
```

FILE: GetPageRenderDetailsByIdQueryGetPageBlocks.jpql | JpqlQuery
```jpql
select m
from PageVersionBlock m
join m.PageBlockType t
where t.IsArchived = false
  and m.PageVersionId = :PageVersionId
```

FILE: GetPageRenderDetailsByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageRenderDetailsByIdRangeQuery {
    public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRangeQuery(EntityManager em, Collection<Integer> versionIds) {
        String jpql = """
            select m
            from PageVersionBlock m
            join m.PageBlockType t
            where t.IsArchived = false
              and m.PageVersionId in (:versionIds)
            """;
        return em.createQuery(jpql, PageVersionBlock.class)
            .setParameter("versionIds", versionIds);
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.jpql | JpqlQuery
```jpql
select m
from PageVersionBlock m
join m.PageBlockType t
where t.IsArchived = false
  and m.PageVersionId in (:versionIds)
```

FILE: GetPageRenderSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRenderSummaryByIdQuery {
    public static TypedQuery<PageVersion> getPageRenderSummaryByIdQuery(EntityManager em, Integer PageId, Integer pageVersionId) {
        String jpql = """
            select v
            from PageVersion v
            left join fetch v.OpenGraphImageAsset
            join v.PageTemplate t
            where t.IsArchived = false
              and v.PageId = :PageId
              and v.PageVersionId = :pageVersionId
            """;
        return em.createQuery(jpql, PageVersion.class)
            .setParameter("PageId", PageId)
            .setParameter("pageVersionId", pageVersionId)
            .setMaxResults(1);
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.jpql | JpqlQuery
```jpql
select v
from PageVersion v
left join fetch v.OpenGraphImageAsset
join v.PageTemplate t
where t.IsArchived = false
  and v.PageId = :PageId
  and v.PageVersionId = :pageVersionId
```

FILE: GetPageRouteLookupQueryGetPages.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryGetPages {
    public static TypedQuery<Page> getPageRouteLookupQueryGetPages(EntityManager em) {
        String jpql = """
            select p
            from Page p
            left join fetch p.AccessRules
            """;
        return em.createQuery(jpql, Page.class);
    }
}
```

FILE: GetPageRouteLookupQueryGetPages.jpql | JpqlQuery
```jpql
select p
from Page p
left join fetch p.AccessRules
```

FILE: GetPageRouteLookupQueryGetPageVersions.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryGetPageVersions {
    public static Query getPageRouteLookupQueryGetPageVersions(EntityManager em) {
        String jpql = """
            select v.PageId as PageId,
                   v.PageVersionId as PageVersionId,
                   v.Title as Title,
                   v.WorkFlowStatusId as WorkFlowStatusId,
                   v.CreateDate as CreateDate,
                   v.ExcludeFromSitemap as ExcludeFromSitemap,
                   v.PageTemplateId as PageTemplateId
            from PageVersion v
            join v.PageTemplate t
            where t.IsArchived = false
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupQueryGetPageVersions.jpql | JpqlQuery
```jpql
select v.PageId as PageId,
       v.PageVersionId as PageVersionId,
       v.Title as Title,
       v.WorkFlowStatusId as WorkFlowStatusId,
       v.CreateDate as CreateDate,
       v.ExcludeFromSitemap as ExcludeFromSitemap,
       v.PageTemplateId as PageTemplateId
from PageVersion v
join v.PageTemplate t
where t.IsArchived = false
```

FILE: GetPageRouteLookupQueryGetPageTemplates.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageRouteLookupQueryGetPageTemplates {
    public static Query getPageRouteLookupQueryGetPageTemplates(EntityManager em) {
        String jpql = """
            select t.PageTemplateId as PageTemplateId,
                   case when exists (
                     select r1.PageTemplateRegionId
                     from PageTemplateRegion r1
                     where r1.PageTemplateId = t.PageTemplateId and r1.IsCustomEntityRegion = false
                   ) then true else false end as HasPageRegions,
                   case when exists (
                     select r2.PageTemplateRegionId
                     from PageTemplateRegion r2
                     where r2.PageTemplateId = t.PageTemplateId and r2.IsCustomEntityRegion = true
                   ) then true else false end as HasCustomEntityRegions
            from PageTemplate t
            where t.IsArchived = false
            """;
        return em.createQuery(jpql);
    }
}
```

FILE: GetPageRouteLookupQueryGetPageTemplates.jpql | JpqlQuery
```jpql
select t.PageTemplateId as PageTemplateId,
       case when exists (
         select r1.PageTemplateRegionId
         from PageTemplateRegion r1
         where r1.PageTemplateId = t.PageTemplateId and r1.IsCustomEntityRegion = false
       ) then true else false end as HasPageRegions,
       case when exists (
         select r2.PageTemplateRegionId
         from PageTemplateRegion r2
         where r2.PageTemplateId = t.PageTemplateId and r2.IsCustomEntityRegion = true
       ) then true else false end as HasCustomEntityRegions
from PageTemplate t
where t.IsArchived = false
```

FILE: GetPageRouteLookupQueryGetAccessRules.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageRouteLookupQueryGetAccessRules {
    public static TypedQuery<PageAccessRule> getPageRouteLookupQueryGetAccessRules(EntityManager em) {
        String jpql = """
            select r
            from PageAccessRule r
            order by r.UserAreaCode, r.RoleId
            """;
        return em.createQuery(jpql, PageAccessRule.class);
    }
}
```

FILE: GetPageRouteLookupQueryGetAccessRules.jpql | JpqlQuery
```jpql
select r
from PageAccessRule r
order by r.UserAreaCode, r.RoleId
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public class GetPageSummariesByIdRangeQuery {
    public static TypedQuery<Page> getPageSummariesByIdRangeQuery(EntityManager em, Short publishStatusQueryId, Collection<Integer> PageIds) {
        String jpql = """
            select pg
            from PagePublishStatusQuery q
            join q.Page pg
            join fetch pg.Creator
            join q.PageVersion v
            join v.PageTemplate t
            where q.PublishStatusQueryId = :publishStatusQueryId
              and t.IsArchived = false
              and q.PageId in (:PageIds)
            """;
        return em.createQuery(jpql, Page.class)
            .setParameter("publishStatusQueryId", publishStatusQueryId)
            .setParameter("PageIds", PageIds);
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.jpql | JpqlQuery
```jpql
select pg
from PagePublishStatusQuery q
join q.Page pg
join fetch pg.Creator
join q.PageVersion v
join v.PageTemplate t
where q.PublishStatusQueryId = :publishStatusQueryId
  and t.IsArchived = false
  and q.PageId in (:PageIds)
```

FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageTemplateDetailsByIdQuery {
    public static TypedQuery<PageTemplate> getPageTemplateDetailsByIdQuery(EntityManager em, Integer PageTemplateId) {
        String jpql = """
            select t
            from PageTemplate t
            left join fetch t.PageTemplateRegions
            where t.PageTemplateId = :PageTemplateId
            """;
        return em.createQuery(jpql, PageTemplate.class)
            .setParameter("PageTemplateId", PageTemplateId);
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.jpql | JpqlQuery
```jpql
select t
from PageTemplate t
left join fetch t.PageTemplateRegions
where t.PageTemplateId = :PageTemplateId
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery {
    public static Query getPageVersionBlockEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> PageVersionBlockIds, String EntityDefinitionCode, String Name) {
        String jpql = """
            select m.PageVersionBlockId as ChildEntityId,
                   v.PageId as RootEntityId,
                   v.Title as RootEntityTitle,
                   cast(:EntityDefinitionCode as String) as EntityDefinitionCode,
                   cast(:Name as String) as EntityDefinitionName,
                   case when not exists (
                     select q.PageId
                     from PagePublishStatusQuery q
                     where q.PageVersionId = v.PageVersionId
                   ) then true else false end as IsPreviousVersion
            from PageVersionBlock m
            join m.PageBlockType t
            join m.PageVersion v
            where t.IsArchived = false
              and m.PageVersionBlockId in (:PageVersionBlockIds)
            """;
        return em.createQuery(jpql)
            .setParameter("PageVersionBlockIds", PageVersionBlockIds)
            .setParameter("EntityDefinitionCode", EntityDefinitionCode)
            .setParameter("Name", Name);
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```jpql
select m.PageVersionBlockId as ChildEntityId,
       v.PageId as RootEntityId,
       v.Title as RootEntityTitle,
       cast(:EntityDefinitionCode as String) as EntityDefinitionCode,
       cast(:Name as String) as EntityDefinitionName,
       case when not exists (
         select q.PageId
         from PagePublishStatusQuery q
         where q.PageVersionId = v.PageVersionId
       ) then true else false end as IsPreviousVersion
from PageVersionBlock m
join m.PageBlockType t
join m.PageVersion v
where t.IsArchived = false
  and m.PageVersionBlockId in (:PageVersionBlockIds)
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryQueryBlock.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryQueryBlock {
    public static Query getPageVersionBlockRenderDetailsByIdQueryQueryBlock(EntityManager em, Integer pageVersionBlockId) {
        String jpql = """
            select b as PageBlock,
                   t.FileName as BlockTypeFileName
            from PageVersionBlock b
            join b.PageBlockType t
            where t.IsArchived = false
              and b.PageVersionBlockId = :pageVersionBlockId
            """;
        return em.createQuery(jpql)
            .setParameter("pageVersionBlockId", pageVersionBlockId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryQueryBlock.jpql | JpqlQuery
```jpql
select b as PageBlock,
       t.FileName as BlockTypeFileName
from PageVersionBlock b
join b.PageBlockType t
where t.IsArchived = false
  and b.PageVersionBlockId = :pageVersionBlockId
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryGetOrderedBlockIds.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetPageVersionBlockRenderDetailsByIdQueryGetOrderedBlockIds {
    public static Query getPageVersionBlockRenderDetailsByIdQueryGetOrderedBlockIds(EntityManager em, Integer PageVersionId, Integer PageTemplateRegionId) {
        String jpql = """
            select m.PageVersionBlockId
            from PageVersionBlock m
            join m.PageBlockType t
            where t.IsArchived = false
              and m.PageVersionId = :PageVersionId
              and m.PageTemplateRegionId = :PageTemplateRegionId
            order by m.Ordering
            """;
        return em.createQuery(jpql)
            .setParameter("PageVersionId", PageVersionId)
            .setParameter("PageTemplateRegionId", PageTemplateRegionId);
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryGetOrderedBlockIds.jpql | JpqlQuery
```jpql
select m.PageVersionBlockId
from PageVersionBlock m
join m.PageBlockType t
where t.IsArchived = false
  and m.PageVersionId = :PageVersionId
  and m.PageTemplateRegionId = :PageTemplateRegionId
order by m.Ordering
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public class GetPageVersionEntityMicroSummariesByIdRangeQuery {
    public static Query getPageVersionEntityMicroSummariesByIdRangeQuery(EntityManager em, Collection<Integer> PageVersionIds, String EntityDefinitionCode, String Name) {
        String jpql = """
            select v.PageVersionId as ChildEntityId,
                   v.PageId as RootEntityId,
                   v.Title as RootEntityTitle,
                   cast(:EntityDefinitionCode as String) as EntityDefinitionCode,
                   cast(:Name as String) as EntityDefinitionName,
                   case when not exists (
                     select q.PageId
                     from PagePublishStatusQuery q
                     where q.PageVersionId = v.PageVersionId
                   ) then true else false end as IsPreviousVersion
            from PageVersion v
            where v.PageVersionId in (:PageVersionIds)
            """;
        return em.createQuery(jpql)
            .setParameter("PageVersionIds", PageVersionIds)
            .setParameter("EntityDefinitionCode", EntityDefinitionCode)
            .setParameter("Name", Name);
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.jpql | JpqlQuery
```jpql
select v.PageVersionId as ChildEntityId,
       v.PageId as RootEntityId,
       v.Title as RootEntityTitle,
       cast(:EntityDefinitionCode as String) as EntityDefinitionCode,
       cast(:Name as String) as EntityDefinitionName,
       case when not exists (
         select q.PageId
         from PagePublishStatusQuery q
         where q.PageVersionId = v.PageVersionId
       ) then true else false end as IsPreviousVersion
from PageVersion v
where v.PageVersionId in (:PageVersionIds)
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetPageVersionSummariesByPageIdQuery {
    public static TypedQuery<PageVersion> getPageVersionSummariesByPageIdQuery(EntityManager em, Integer id) {
        String jpql = """
            select v
            from PageVersion v
            join fetch v.Creator
            join fetch v.PageTemplate t
            left join fetch v.OpenGraphImageAsset
            where t.IsArchived = false
              and v.PageId = :id
            order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
                     v.CreateDate desc
            """;
        return em.createQuery(jpql, PageVersion.class)
            .setParameter("id", id);
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.jpql | JpqlQuery
```jpql
select v
from PageVersion v
join fetch v.Creator
join fetch v.PageTemplate t
left join fetch v.OpenGraphImageAsset
where t.IsArchived = false
  and v.PageId = :id
order by case when v.WorkFlowStatusId = 1 then 1 else 0 end desc,
         v.CreateDate desc
```

FILE: GetRoleDetailsByRoleCodeQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRoleDetailsByRoleCodeQuery {
    public static TypedQuery<Role> getRoleDetailsByRoleCodeQuery(EntityManager em) {
        String jpql = """
            select r
            from Role r
            where r.RoleCode is not null
            """;
        return em.createQuery(jpql, Role.class);
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.jpql | JpqlQuery
```jpql
select r
from Role r
where r.RoleCode is not null
```

FILE: GetUpdateCurrentUserCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdateCurrentUserCommandByIdQuery {
    public static Query getUpdateCurrentUserCommandByIdQuery(EntityManager em, Integer userId) {
        String jpql = """
            select u.Email as Email,
                   u.FirstName as FirstName,
                   u.LastName as LastName
            from User u
            where u.IsSystemAccount = false
              and u.DeletedDate is null
              and u.DeactivatedDate is null
              and u.UserId = :userId
            """;
        return em.createQuery(jpql)
            .setParameter("userId", userId);
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.jpql | JpqlQuery
```jpql
select u.Email as Email,
       u.FirstName as FirstName,
       u.LastName as LastName
from User u
where u.IsSystemAccount = false
  and u.DeletedDate is null
  and u.DeactivatedDate is null
  and u.UserId = :userId
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageAccessRuleSetCommandByIdQuery {
    public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandByIdQuery(EntityManager em, Integer Id) {
        String jpql = """
            select p
            from Page p
            left join fetch p.AccessRules
            where p.PageId = :Id
            """;
        return em.createQuery(jpql, Page.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```jpql
select p
from Page p
left join fetch p.AccessRules
where p.PageId = :Id
```

FILE: GetUpdatePageCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageCommandByIdQuery {
    public static TypedQuery<Page> getUpdatePageCommandByIdQuery(EntityManager em, Integer Id) {
        String jpql = """
            select p
            from Page p
            left join fetch p.PageTags pt
            left join fetch pt.Tag
            where p.PageId = :Id
            """;
        return em.createQuery(jpql, Page.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.jpql | JpqlQuery
```jpql
select p
from Page p
left join fetch p.PageTags pt
left join fetch pt.Tag
where p.PageId = :Id
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandByIdQuery(EntityManager em, Integer Id) {
        String jpql = """
            select d
            from PageDirectory d
            left join fetch d.AccessRules
            where d.PageDirectoryId = :Id
            """;
        return em.createQuery(jpql, PageDirectory.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.jpql | JpqlQuery
```jpql
select d
from PageDirectory d
left join fetch d.AccessRules
where d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdatePageDirectoryCommandByIdQuery {
    public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandByIdQuery(EntityManager em, Integer Id) {
        String jpql = """
            select d
            from PageDirectory d
            where d.PageDirectoryId = :Id
            """;
        return em.createQuery(jpql, PageDirectory.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.jpql | JpqlQuery
```jpql
select d
from PageDirectory d
where d.PageDirectoryId = :Id
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageDraftVersionCommandByIdQuery {
    public static Query getUpdatePageDraftVersionCommandByIdQuery(EntityManager em, Integer Id, Integer draft) {
        String jpql = """
            select v.MetaDescription as MetaDescription,
                   v.OpenGraphDescription as OpenGraphDescription,
                   v.OpenGraphImageId as OpenGraphImageId,
                   v.OpenGraphTitle as OpenGraphTitle,
                   v.PageId as PageId,
                   case when v.ExcludeFromSitemap = false then true else false end as ShowInSiteMap,
                   v.Title as Title
            from PageVersion v
            join v.PageTemplate t
            where t.IsArchived = false
              and v.PageId = :Id
              and v.WorkFlowStatusId = :draft
            """;
        return em.createQuery(jpql)
            .setParameter("Id", Id)
            .setParameter("draft", draft);
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.jpql | JpqlQuery
```jpql
select v.MetaDescription as MetaDescription,
       v.OpenGraphDescription as OpenGraphDescription,
       v.OpenGraphImageId as OpenGraphImageId,
       v.OpenGraphTitle as OpenGraphTitle,
       v.PageId as PageId,
       case when v.ExcludeFromSitemap = false then true else false end as ShowInSiteMap,
       v.Title as Title
from PageVersion v
join v.PageTemplate t
where t.IsArchived = false
  and v.PageId = :Id
  and v.WorkFlowStatusId = :draft
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetUpdatePageVersionBlockCommandByIdQuery {
    public static Query getUpdatePageVersionBlockCommandByIdQuery(EntityManager em, Integer Id) {
        String jpql = """
            select b as PageBlock,
                   t.FileName as BlockTypeFileName
            from PageVersionBlock b
            join b.PageBlockType t
            where b.PageVersionBlockId = :Id
            """;
        return em.createQuery(jpql)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.jpql | JpqlQuery
```jpql
select b as PageBlock,
       t.FileName as BlockTypeFileName
from PageVersionBlock b
join b.PageBlockType t
where b.PageVersionBlockId = :Id
```

FILE: GetUpdateUserCommandByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUpdateUserCommandByIdQuery {
    public static TypedQuery<User> getUpdateUserCommandByIdQuery(EntityManager em, Integer Id) {
        String jpql = """
            select u
            from User u
            where u.DeletedDate is null
              and u.IsSystemAccount = false
              and u.UserId = :Id
            """;
        return em.createQuery(jpql, User.class)
            .setParameter("Id", Id);
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.jpql | JpqlQuery
```jpql
select u
from User u
where u.DeletedDate is null
  and u.IsSystemAccount = false
  and u.UserId = :Id
```

FILE: GetUserDetailsByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserDetailsByIdQuery {
    public static TypedQuery<User> getUserDetailsByIdQuery(EntityManager em, Integer UserId) {
        String jpql = """
            select u
            from User u
            left join fetch u.Creator
            join fetch u.Role
            where u.UserId = :UserId
            """;
        return em.createQuery(jpql, User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserDetailsByIdQuery.jpql | JpqlQuery
```jpql
select u
from User u
left join fetch u.Creator
join fetch u.Role
where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByEmailQuery {
    public static TypedQuery<User> getUserMicroSummaryByEmailQuery(EntityManager em, String UserAreaCode, String email) {
        String jpql = """
            select u
            from User u
            where u.UserAreaCode = :UserAreaCode
              and u.Email = :email
            """;
        return em.createQuery(jpql, User.class)
            .setParameter("UserAreaCode", UserAreaCode)
            .setParameter("email", email);
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.jpql | JpqlQuery
```jpql
select u
from User u
where u.UserAreaCode = :UserAreaCode
  and u.Email = :email
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByIdQuery {
    public static TypedQuery<User> getUserMicroSummaryByIdQuery(EntityManager em, Integer UserId) {
        String jpql = """
            select u
            from User u
            where u.UserId = :UserId
            """;
        return em.createQuery(jpql, User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.jpql | JpqlQuery
```jpql
select u
from User u
where u.UserId = :UserId
```

FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserMicroSummaryByUsernameQuery {
    public static TypedQuery<User> getUserMicroSummaryByUsernameQuery(EntityManager em, String UserAreaCode, String uniqueUsername) {
        String jpql = """
            select u
            from User u
            where u.UserAreaCode = :UserAreaCode
              and u.UniqueUsername = :uniqueUsername
            """;
        return em.createQuery(jpql, User.class)
            .setParameter("UserAreaCode", UserAreaCode)
            .setParameter("uniqueUsername", uniqueUsername);
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.jpql | JpqlQuery
```jpql
select u
from User u
where u.UserAreaCode = :UserAreaCode
  and u.UniqueUsername = :uniqueUsername
```

FILE: GetUserSummaryByIdQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetUserSummaryByIdQuery {
    public static TypedQuery<User> getUserSummaryByIdQuery(EntityManager em, Integer UserId) {
        String jpql = """
            select u
            from User u
            join fetch u.Role
            left join fetch u.Creator
            where u.UserId = :UserId
            """;
        return em.createQuery(jpql, User.class)
            .setParameter("UserId", UserId);
    }
}
```

FILE: GetUserSummaryByIdQuery.jpql | JpqlQuery
```jpql
select u
from User u
join fetch u.Role
left join fetch u.Creator
where u.UserId = :UserId
```

FILE: ValidateUserAccountVerificationByEmailQuery.java | JavaQuery
```java
package Cofoundry.Domain.Data;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ValidateUserAccountVerificationByEmailQuery {
    public static Query validateUserAccountVerificationByEmailQuery(EntityManager em, Integer userId) {
        String jpql = """
            select u.Email
            from User u
            where u.UserId = :userId
            """;
        return em.createQuery(jpql)
            .setParameter("userId", userId);
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.jpql | JpqlQuery
```jpql
select u.Email
from User u
where u.UserId = :userId
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "System prompt of the interface (Claude Agent SDK / Claude Code): agent identity, a note on output speed and time estimates, model name, knowledge cutoff. Not used for the translation, except the model name in this report.",
    "Environment block supplied by the interface: working directory, platform, shell, operating system version, current date, handling rules for downloaded files. Not used for the translation.",
    "The user's e-mail address, attached automatically by the interface. Not used."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation rests on knowledge of EF Core and Hibernate only.",
    "All classes, queries included, are in the package Cofoundry.Domain.Data, the namespace of the input entities.",
    "Each query is named after its handler without the suffix 'Handler'. Where a handler holds several live queries, the name of the source method (without 'Async') is appended: Execute, MapInheritedRules, QueryPage, GetPageBlocks, GetPages, GetPageVersions, GetPageTemplates, GetAccessRules, QueryBlock, GetOrderedBlockIds.",
    "Queries that exist in the input only as comments (published-status branches, page regions, page count of a template, and similar) are treated as removed and were not translated.",
    "Property names keep their PascalCase spelling as Java field names with field access, so JPQL uses the same names. Accessors are getX/setX for every field, also for booleans.",
    "A parameter written as a member access in the source (query.PageId, dbPage.PageDirectoryId, query.Id, definition.Name) takes the member name (PageId, PageDirectoryId, Id, Name); captured locals and method parameters keep their own name (id, draft, email, userId, versionIds, pageVersionId, publishStatusQueryId).",
    "The enum WorkFlowStatus is not part of the input. Draft = 1 and Published = 4 are assumed from general knowledge of Cofoundry and written as literals in the ORDER BY of GetPageDetailsByIdQuery and GetPageVersionSummariesByPageIdQuery. The locals draft and publishStatusQueryId are parameters, so the caller supplies their values ((int)WorkFlowStatus.Draft and (short)PublishStatusQuery.Latest).",
    "definition.Name and definition.EntityDefinitionCode, which the source projects as constants, are the method parameters Name and EntityDefinitionCode and are selected through cast(:x as String). Hibernate is expected to render this as a varchar cast, so characters outside the database code page would not survive in these two columns.",
    "FirstOrDefault is setMaxResults(1), which is not visible in the .jpql files. In GetPageDetailsByIdQuery the limit meets a collection fetch, so Hibernate applies it in memory over the versions of one page. GetPageRenderDetailsByIdQueryQueryPage sets no limit because it filters by primary key.",
    "SingleOrDefault sets no limit; the caller detects more than one result, for example with getSingleResultOrNull.",
    "The paging of GetPageVersionSummariesByPageIdQuery (ToPagedResultAsync, not shown in the input) is left to the caller; the query returns all versions in the source order.",
    "ToDictionaryAsync, GroupBy after ToArrayAsync, mapping, caching and permission checks run on the client in the source and are not part of the translated queries. GetRoleDetailsByRoleCodeQuery therefore returns Role entities.",
    "Projections return Object[] rows, or a single value for one column, in the column order of the source with the source member names as aliases. Counts are Long instead of int.",
    "AsNoTracking has no counterpart in the translation; the entities are managed by the entity manager of the caller.",
    "Include is translated as join fetch: inner for required references, left for optional references and collections. Collections are Set, so that several can be fetched in one query without a multiple bag fetch error.",
    "Foreign keys are mapped twice: as a writable scalar column and as a read-only lazy association.",
    "PageDirectory.PageDirectoryPath is the inverse side of a one-to-one. Without bytecode enhancement Hibernate may load it with additional selects where a query does not fetch it; the rows returned are not affected.",
    "All columns use wrapper types. User.IsSystemAccount, PageDirectory.AccessRuleViolationActionId, PageVersion.MetaDescription and UserArea.Name follow the nullability of the database, not that of the C# model. '!IsSystemAccount' is '= false', which excludes NULL as the SQL of EF Core does.",
    "datetime2 columns are LocalDateTime holding the stored UTC value; the UTC kind set by IsUtc() is not represented.",
    "nvarchar columns are plain String without @Nationalized, because the driver sends string parameters as Unicode by default.",
    "The table User is quoted with backticks because USER is a reserved word in T-SQL.",
    "Composite keys use additional @IdClass classes with the suffix Key, delivered as separate files of role JavaEntity.",
    "CofoundryDbContext has no counterpart file: its DbSets correspond to the entity classes. SettingMap, RewriteRuleMap, the mapping helpers, the audit interfaces and NavigationPropertyNotInitializedException are not in the input and were not translated; navigation getters return null instead of throwing. The *Map classes are merged into the annotations, and HasTrigger has no Hibernate mapping and is omitted.",
    "The simple helper methods of the entities were carried over in Java spelling. Role.IsAnonymousRole and Role.IsSuperAdminRole were omitted because the constants they compare with are not in the input."
  ]
}
```