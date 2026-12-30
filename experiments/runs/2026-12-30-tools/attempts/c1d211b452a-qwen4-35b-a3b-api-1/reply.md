FILE: EmailDomain.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;
@Entity
@Table(name = "EmailDomain", schema = "{{schema}}")
public class EmailDomain {
@Id
@GeneratedValue(strategy = GenerationType.IDENTITY)
@Column(name = "EmailDomainId")
private Integer emailDomainId;
@Column(name = "Name")
private String name;
@Column(name = "NameHash")
private byte[] nameHash;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@OneToMany(mappedBy = "emailDomain")
private List<User> users;
public Integer getEmailDomainId() { return emailDomainId; }
public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }
public String getName() { return name; }
public void setName(String name) { this.name = name; }
public byte[] getNameHash() { return nameHash; }
public void setNameHash(byte[] nameHash) { this.nameHash = nameHash; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public List<User> getUsers() { return users; }
public void setUsers(List<User> users) { this.users = users; }
}
```
FILE: ImageAsset.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;
@Entity
@Table(name = "ImageAsset", schema = "{{schema}}")
public class ImageAsset {
@Id
@GeneratedValue(strategy = GenerationType.IDENTITY)
@Column(name = "ImageAssetId")
private Integer imageAssetId;
@Column(name = "FileName")
private String fileName;
@Column(name = "FileNameOnDisk")
private String fileNameOnDisk;
@Column(name = "FileExtension")
private String fileExtension;
@Column(name = "VerificationToken")
private String verificationToken;
@Column(name = "WidthInPixels")
private Integer widthInPixels;
@Column(name = "HeightInPixels")
private Integer heightInPixels;
@Column(name = "ImageCropAnchorLocationId")
private Integer defaultAnchorLocation;
@Column(name = "Title")
private String title;
@Column(name = "FileSizeInBytes")
private Long fileSizeInBytes;
@Column(name = "FileUpdateDate")
private LocalDateTime fileUpdateDate;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
@Column(name = "UpdateDate")
private LocalDateTime updateDate;
@Column(name = "UpdaterId", insertable = false, updatable = false)
private Integer updaterId;
@ManyToOne
@JoinColumn(name = "UpdaterId")
private User updater;
@OneToMany(mappedBy = "imageAsset")
private List<ImageAssetGroupItem> imageAssetGroupItems;
@OneToMany(mappedBy = "imageAsset")
private List<ImageAssetTag> imageAssetTags;
public Integer getImageAssetId() { return imageAssetId; }
public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
public String getFileName() { return fileName; }
public void setFileName(String fileName) { this.fileName = fileName; }
public String getFileNameOnDisk() { return fileNameOnDisk; }
public void setFileNameOnDisk(String fileNameOnDisk) { this.fileNameOnDisk = fileNameOnDisk; }
public String getFileExtension() { return fileExtension; }
public void setFileExtension(String fileExtension) { this.fileExtension = fileExtension; }
public String getVerificationToken() { return verificationToken; }
public void setVerificationToken(String verificationToken) { this.verificationToken = verificationToken; }
public Integer getWidthInPixels() { return widthInPixels; }
public void setWidthInPixels(Integer widthInPixels) { this.widthInPixels = widthInPixels; }
public Integer getHeightInPixels() { return heightInPixels; }
public void setHeightInPixels(Integer heightInPixels) { this.heightInPixels = heightInPixels; }
public Integer getDefaultAnchorLocation() { return defaultAnchorLocation; }
public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { this.defaultAnchorLocation = defaultAnchorLocation; }
public String getTitle() { return title; }
public void setTitle(String title) { this.title = title; }
public Long getFileSizeInBytes() { return fileSizeInBytes; }
public void setFileSizeInBytes(Long fileSizeInBytes) { this.fileSizeInBytes = fileSizeInBytes; }
public LocalDateTime getFileUpdateDate() { return fileUpdateDate; }
public void setFileUpdateDate(LocalDateTime fileUpdateDate) { this.fileUpdateDate = fileUpdateDate; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
public LocalDateTime getUpdateDate() { return updateDate; }
public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
public Integer getUpdaterId() { return updaterId; }
public void setUpdaterId(Integer updaterId) { this.updaterId = updaterId; }
public User getUpdater() { return updater; }
public void setUpdater(User updater) { this.updater = updater; }
public List<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
public void setImageAssetGroupItems(List<ImageAssetGroupItem> v) { this.imageAssetGroupItems = v; }
public List<ImageAssetTag> getImageAssetTags() { return imageAssetTags; }
public void setImageAssetTags(List<ImageAssetTag> v) { this.imageAssetTags = v; }
}
```
FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;
@Entity
@Table(name = "ImageAssetGroup", schema = "{{schema}}")
public class ImageAssetGroup {
@Id
@GeneratedValue(strategy = GenerationType.IDENTITY)
@Column(name = "ImageAssetGroupId")
private Integer imageAssetGroupId;
@Column(name = "GroupName")
private String groupName;
@Column(name = "ParentImageAssetGroupId", insertable = false, updatable = false)
private Integer parentImageAssetGroupId;
@ManyToOne
@JoinColumn(name = "ParentImageAssetGroupId")
private ImageAssetGroup parentImageAssetGroup;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
@OneToMany(mappedBy = "imageAssetGroup")
private List<ImageAssetGroupItem> imageAssetGroupItems;
@OneToMany(mappedBy = "parentImageAssetGroup")
private List<ImageAssetGroup> childImageAssetGroups;
public Integer getImageAssetGroupId() { return imageAssetGroupId; }
public void setImageAssetGroupId(Integer imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
public String getGroupName() { return groupName; }
public void setGroupName(String groupName) { this.groupName = groupName; }
public Integer getParentImageAssetGroupId() { return parentImageAssetGroupId; }
public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { this.parentImageAssetGroupId = parentImageAssetGroupId; }
public ImageAssetGroup getParentImageAssetGroup() { return parentImageAssetGroup; }
public void setParentImageAssetGroup(ImageAssetGroup parentImageAssetGroup) { this.parentImageAssetGroup = parentImageAssetGroup; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
public List<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
public void setImageAssetGroupItems(List<ImageAssetGroupItem> v) { this.imageAssetGroupItems = v; }
public List<ImageAssetGroup> getChildImageAssetGroups() { return childImageAssetGroups; }
public void setChildImageAssetGroups(List<ImageAssetGroup> v) { this.childImageAssetGroups = v; }
}
```
FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
@Entity
@Table(name = "ImageAssetGroupItem", schema = "{{schema}}")
@IdClass(ImageAssetGroupItemId.class)
public class ImageAssetGroupItem {
@Id
@Column(name = "ImageAssetId")
private Integer imageAssetId;
@Id
@Column(name = "ImageAssetGroupId")
private Integer imageAssetGroupId;
@Column(name = "Ordering")
private Integer ordering;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
@ManyToOne
@JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
private ImageAsset imageAsset;
@ManyToOne
@JoinColumn(name = "ImageAssetGroupId", insertable = false, updatable = false)
private ImageAssetGroup imageAssetGroup;
public Integer getImageAssetId() { return imageAssetId; }
public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
public Integer getImageAssetGroupId() { return imageAssetGroupId; }
public void setImageAssetGroupId(Integer imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
public Integer getOrdering() { return ordering; }
public void setOrdering(Integer ordering) { this.ordering = ordering; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
public ImageAsset getImageAsset() { return imageAsset; }
public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
public ImageAssetGroup getImageAssetGroup() { return imageAssetGroup; }
public void setImageAssetGroup(ImageAssetGroup imageAssetGroup) { this.imageAssetGroup = imageAssetGroup; }
}
```
FILE: ImageAssetGroupItemId.java | JavaEntity
```java
package Shop;
import java.io.Serializable;
import java.util.Objects;
public class ImageAssetGroupItemId implements Serializable {
public Integer imageAssetId;
public Integer imageAssetGroupId;
public ImageAssetGroupItemId() { }
public ImageAssetGroupItemId(Integer imageAssetId, Integer imageAssetGroupId) { this.imageAssetId = imageAssetId; this.imageAssetGroupId = imageAssetGroupId; }
public Integer getImageAssetId() { return imageAssetId; }
public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
public Integer getImageAssetGroupId() { return imageAssetGroupId; }
public void setImageAssetGroupId(Integer imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
@Override
public boolean equals(Object other) {
if (this == other) { return true; }
if (!(other instanceof ImageAssetGroupItemId)) { return false; }
ImageAssetGroupItemId o = (ImageAssetGroupItemId) other;
return Objects.equals(imageAssetId, o.imageAssetId) && Objects.equals(imageAssetGroupId, o.imageAssetGroupId);
}
@Override
public int hashCode() { return Objects.hash(imageAssetId, imageAssetGroupId); }
}
```
FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
@Entity
@Table(name = "ImageAssetTag", schema = "{{schema}}")
@IdClass(ImageAssetTagId.class)
public class ImageAssetTag {
@Id
@Column(name = "ImageAssetId")
private Integer imageAssetId;
@Id
@Column(name = "TagId")
private Integer tagId;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
@ManyToOne
@JoinColumn(name = "ImageAssetId", insertable = false, updatable = false)
private ImageAsset imageAsset;
@ManyToOne
@JoinColumn(name = "TagId", insertable = false, updatable = false)
private Tag tag;
public Integer getImageAssetId() { return imageAssetId; }
public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
public Integer getTagId() { return tagId; }
public void setTagId(Integer tagId) { this.tagId = tagId; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
public ImageAsset getImageAsset() { return imageAsset; }
public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
public Tag getTag() { return tag; }
public void setTag(Tag tag) { this.tag = tag; }
}
```
FILE: ImageAssetTagId.java | JavaEntity
```java
package Shop;
import java.io.Serializable;
import java.util.Objects;
public class ImageAssetTagId implements Serializable {
public Integer imageAssetId;
public Integer tagId;
public ImageAssetTagId() { }
public ImageAssetTagId(Integer imageAssetId, Integer tagId) { this.imageAssetId = imageAssetId; this.tagId = tagId; }
public Integer getImageAssetId() { return imageAssetId; }
public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
public Integer getTagId() { return tagId; }
public void setTagId(Integer tagId) { this.tagId = tagId; }
@Override
public boolean equals(Object other) {
if (this == other) { return true; }
if (!(other instanceof ImageAssetTagId)) { return false; }
ImageAssetTagId o = (ImageAssetTagId) other;
return Objects.equals(imageAssetId, o.imageAssetId) && Objects.equals(tagId, o.tagId);
}
@Override
public int hashCode() { return Objects.hash(imageAssetId, tagId); }
}
```
FILE: Locale.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.util.List;
@Entity
@Table(name = "Locale", schema = "{{schema}}")
public class Locale {
@Id
@GeneratedValue(strategy = GenerationType.IDENTITY)
@Column(name = "LocaleId")
private Integer localeId;
@Column(name = "ParentLocaleId", insertable = false, updatable = false)
private Integer parentLocaleId;
@ManyToOne
@JoinColumn(name = "ParentLocaleId")
private Locale parentLocale;
@Column(name = "IETFLanguageTag")
private String ietfLanguageTag;
@Column(name = "LocaleName")
private String localeName;
@Column(name = "IsActive")
private Boolean isActive;
@OneToMany(mappedBy = "parentLocale")
private List<Locale> childLocales;
public Integer getLocaleId() { return localeId; }
public void setLocaleId(Integer localeId) { this.localeId = localeId; }
public Integer getParentLocaleId() { return parentLocaleId; }
public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }
public Locale getParentLocale() { return parentLocale; }
public void setParentLocale(Locale parentLocale) { this.parentLocale = parentLocale; }
public String getIetfLanguageTag() { return ietfLanguageTag; }
public void setIetfLanguageTag(String ietfLanguageTag) { this.ietfLanguageTag = ietfLanguageTag; }
public String getLocaleName() { return localeName; }
public void setLocaleName(String localeName) { this.localeName = localeName; }
public Boolean getIsActive() { return isActive; }
public void setIsActive(Boolean isActive) { this.isActive = isActive; }
public List<Locale> getChildLocales() { return childLocales; }
public void setChildLocales(List<Locale> v) { this.childLocales = v; }
}
```
FILE: Page.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;
@Entity
@Table(name = "Page", schema = "{{schema}}")
public class Page {
@Id
@GeneratedValue(strategy = GenerationType.IDENTITY)
@Column(name = "PageId")
private Integer pageId;
@Column(name = "PageDirectoryId", insertable = false, updatable = false)
private Integer pageDirectoryId;
@ManyToOne
@JoinColumn(name = "PageDirectoryId")
private PageDirectory pageDirectory;
@Column(name = "LocaleId", insertable = false, updatable = false)
private Integer localeId;
@ManyToOne
@JoinColumn(name = "LocaleId")
private Locale locale;
@Column(name = "UrlPath")
private String urlPath;
@Column(name = "PageTypeId")
private Integer pageTypeId;
@Column(name = "CustomEntityDefinitionCode")
private String customEntityDefinitionCode;
@Column(name = "PublishStatusCode")
private String publishStatusCode;
@Column(name = "PublishDate")
private LocalDateTime publishDate;
@Column(name = "LastPublishDate")
private LocalDateTime lastPublishDate;
@Column(name = "AccessRuleViolationActionId")
private Integer accessRuleViolationActionId;
@Column(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
private String userAreaCodeForSignInRedirect;
@ManyToOne
@JoinColumn(name = "UserAreaCodeForSignInRedirect")
private UserArea userAreaForSignInRedirect;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
@OneToMany(mappedBy = "page")
private List<PageGroupItem> pageGroupItems;
@OneToMany(mappedBy = "page")
private List<PageTag> pageTags;
@OneToMany(mappedBy = "page")
private List<PageVersion> pageVersions;
@OneToMany(mappedBy = "page")
private List<PagePublishStatusQuery> pagePublishStatusQueries;
@OneToMany(mappedBy = "page")
private List<PageAccessRule> accessRules;
public Integer getPageId() { return pageId; }
public void setPageId(Integer pageId) { this.pageId = pageId; }
public Integer getPageDirectoryId() { return pageDirectoryId; }
public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
public PageDirectory getPageDirectory() { return pageDirectory; }
public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
public Integer getLocaleId() { return localeId; }
public void setLocaleId(Integer localeId) { this.localeId = localeId; }
public Locale getLocale() { return locale; }
public void setLocale(Locale locale) { this.locale = locale; }
public String getUrlPath() { return urlPath; }
public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
public Integer getPageTypeId() { return pageTypeId; }
public void setPageTypeId(Integer pageTypeId) { this.pageTypeId = pageTypeId; }
public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
public String getPublishStatusCode() { return publishStatusCode; }
public void setPublishStatusCode(String publishStatusCode) { this.publishStatusCode = publishStatusCode; }
public LocalDateTime getPublishDate() { return publishDate; }
public void setPublishDate(LocalDateTime publishDate) { this.publishDate = publishDate; }
public LocalDateTime getLastPublishDate() { return lastPublishDate; }
public void setLastPublishDate(LocalDateTime lastPublishDate) { this.lastPublishDate = lastPublishDate; }
public Integer getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
public void setAccessRuleViolationActionId(Integer accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
public UserArea getUserAreaForSignInRedirect() { return userAreaForSignInRedirect; }
public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { this.userAreaForSignInRedirect = userAreaForSignInRedirect; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
public List<PageGroupItem> getPageGroupItems() { return pageGroupItems; }
public void setPageGroupItems(List<PageGroupItem> v) { this.pageGroupItems = v; }
public List<PageTag> getPageTags() { return pageTags; }
public void setPageTags(List<PageTag> v) { this.pageTags = v; }
public List<PageVersion> getPageVersions() { return pageVersions; }
public void setPageVersions(List<PageVersion> v) { this.pageVersions = v; }
public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; }
public void setPagePublishStatusQueries(List<PagePublishStatusQuery> v) { this.pagePublishStatusQueries = v; }
public List<PageAccessRule> getAccessRules() { return accessRules; }
public void setAccessRules(List<PageAccessRule> v) { this.accessRules = v; }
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
@Column(name = "PageAccessRuleId")
private Integer pageAccessRuleId;
@Column(name = "PageId", insertable = false, updatable = false)
private Integer pageId;
@ManyToOne
@JoinColumn(name = "PageId")
private Page page;
@Column(name = "UserAreaCode", insertable = false, updatable = false)
private String userAreaCode;
@ManyToOne
@JoinColumn(name = "UserAreaCode")
private UserArea userArea;
@Column(name = "RoleId", insertable = false, updatable = false)
private Integer roleId;
@ManyToOne
@JoinColumn(name = "RoleId")
private Role role;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
public Integer getPageAccessRuleId() { return pageAccessRuleId; }
public void setPageAccessRuleId(Integer pageAccessRuleId) { this.pageAccessRuleId = pageAccessRuleId; }
public Integer getPageId() { return pageId; }
public void setPageId(Integer pageId) { this.pageId = pageId; }
public Page getPage() { return page; }
public void setPage(Page page) { this.page = page; }
public String getUserAreaCode() { return userAreaCode; }
public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
public UserArea getUserArea() { return userArea; }
public void setUserArea(UserArea userArea) { this.userArea = userArea; }
public Integer getRoleId() { return roleId; }
public void setRoleId(Integer roleId) { this.roleId = roleId; }
public Role getRole() { return role; }
public void setRole(Role role) { this.role = role; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
}
```
FILE: PageBlockType.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;
@Entity
@Table(name = "PageBlockType", schema = "{{schema}}")
public class PageBlockType {
@Id
@GeneratedValue(strategy = GenerationType.IDENTITY)
@Column(name = "PageBlockTypeId")
private Integer pageBlockTypeId;
@Column(name = "Name")
private String name;
@Column(name = "Description")
private String description;
@Column(name = "FileName")
private String fileName;
@Column(name = "IsArchived")
private Boolean isArchived;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "UpdateDate")
private LocalDateTime updateDate;
@OneToMany(mappedBy = "pageBlockType")
private List<PageBlockTypeTemplate> pageBlockTemplates;
@OneToMany(mappedBy = "pageBlockType")
private List<PageVersionBlock> pageVersionBlocks;
public Integer getPageBlockTypeId() { return pageBlockTypeId; }
public void setPageBlockTypeId(Integer pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
public String getName() { return name; }
public void setName(String name) { this.name = name; }
public String getDescription() { return description; }
public void setDescription(String description) { this.description = description; }
public String getFileName() { return fileName; }
public void setFileName(String fileName) { this.fileName = fileName; }
public Boolean getIsArchived() { return isArchived; }
public void setIsArchived(Boolean isArchived) { this.isArchived = isArchived; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public LocalDateTime getUpdateDate() { return updateDate; }
public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
public List<PageBlockTypeTemplate> getPageBlockTemplates() { return pageBlockTemplates; }
public void setPageBlockTemplates(List<PageBlockTypeTemplate> v) { this.pageBlockTemplates = v; }
public List<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
public void setPageVersionBlocks(List<PageVersionBlock> v) { this.pageVersionBlocks = v; }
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
@Column(name = "PageBlockTypeTemplateId")
private Integer pageBlockTypeTemplateId;
@Column(name = "PageBlockTypeId", insertable = false, updatable = false)
private Integer pageBlockTypeId;
@ManyToOne
@JoinColumn(name = "PageBlockTypeId")
private PageBlockType pageBlockType;
@Column(name = "Name")
private String name;
@Column(name = "Description")
private String description;
@Column(name = "FileName")
private String fileName;
@Column(name = "CreateDate")
private LocalDateTime createDate;
public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
public Integer getPageBlockTypeId() { return pageBlockTypeId; }
public void setPageBlockTypeId(Integer pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
public PageBlockType getPageBlockType() { return pageBlockType; }
public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }
public String getName() { return name; }
public void setName(String name) { this.name = name; }
public String getDescription() { return description; }
public void setDescription(String description) { this.description = description; }
public String getFileName() { return fileName; }
public void setFileName(String fileName) { this.fileName = fileName; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```
FILE: PageDirectory.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;
@Entity
@Table(name = "PageDirectory", schema = "{{schema}}")
public class PageDirectory {
@Id
@GeneratedValue(strategy = GenerationType.IDENTITY)
@Column(name = "PageDirectoryId")
private Integer pageDirectoryId;
@Column(name = "ParentPageDirectoryId", insertable = false, updatable = false)
private Integer parentPageDirectoryId;
@ManyToOne
@JoinColumn(name = "ParentPageDirectoryId")
private PageDirectory parentPageDirectory;
@Column(name = "Name")
private String name;
@Column(name = "UrlPath")
private String urlPath;
@Column(name = "AccessRuleViolationActionId")
private Integer accessRuleViolationActionId;
@Column(name = "UserAreaCodeForSignInRedirect", insertable = false, updatable = false)
private String userAreaCodeForSignInRedirect;
@ManyToOne
@JoinColumn(name = "UserAreaCodeForSignInRedirect")
private UserArea userAreaForSignInRedirect;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
@OneToMany(mappedBy = "pageDirectory")
private List<Page> pages;
@OneToMany(mappedBy = "parentPageDirectory")
private List<PageDirectory> childPageDirectories;
@OneToMany(mappedBy = "pageDirectory")
private List<PageDirectoryLocale> pageDirectoryLocales;
@OneToMany(mappedBy = "pageDirectory")
private List<PageDirectoryAccessRule> accessRules;
@OneToMany(mappedBy = "descendantPageDirectory")
private List<PageDirectoryClosure> ancestorPageDirectories;
@OneToMany(mappedBy = "ancestorPageDirectory")
private List<PageDirectoryClosure> descendantPageDirectories;
@OneToOne(mappedBy = "pageDirectory")
private PageDirectoryPath pageDirectoryPath;
public Integer getPageDirectoryId() { return pageDirectoryId; }
public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
public Integer getParentPageDirectoryId() { return parentPageDirectoryId; }
public void setParentPageDirectoryId(Integer parentPageDirectoryId) { this.parentPageDirectoryId = parentPageDirectoryId; }
public PageDirectory getParentPageDirectory() { return parentPageDirectory; }
public void setParentPageDirectory(PageDirectory parentPageDirectory) { this.parentPageDirectory = parentPageDirectory; }
public String getName() { return name; }
public void setName(String name) { this.name = name; }
public String getUrlPath() { return urlPath; }
public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
public Integer getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
public void setAccessRuleViolationActionId(Integer accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
public UserArea getUserAreaForSignInRedirect() { return userAreaForSignInRedirect; }
public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { this.userAreaForSignInRedirect = userAreaForSignInRedirect; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
public List<Page> getPages() { return pages; }
public void setPages(List<Page> v) { this.pages = v; }
public List<PageDirectory> getChildPageDirectories() { return childPageDirectories; }
public void setChildPageDirectories(List<PageDirectory> v) { this.childPageDirectories = v; }
public List<PageDirectoryLocale> getPageDirectoryLocales() { return pageDirectoryLocales; }
public void setPageDirectoryLocales(List<PageDirectoryLocale> v) { this.pageDirectoryLocales = v; }
public List<PageDirectoryAccessRule> getAccessRules() { return accessRules; }
public void setAccessRules(List<PageDirectoryAccessRule> v) { this.accessRules = v; }
public List<PageDirectoryClosure> getAncestorPageDirectories() { return ancestorPageDirectories; }
public void setAncestorPageDirectories(List<PageDirectoryClosure> v) { this.ancestorPageDirectories = v; }
public List<PageDirectoryClosure> getDescendantPageDirectories() { return descendantPageDirectories; }
public void setDescendantPageDirectories(List<PageDirectoryClosure> v) { this.descendantPageDirectories = v; }
public PageDirectoryPath getPageDirectoryPath() { return pageDirectoryPath; }
public void setPageDirectoryPath(PageDirectoryPath pageDirectoryPath) { this.pageDirectoryPath = pageDirectoryPath; }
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
@Column(name = "PageDirectoryAccessRuleId")
private Integer pageDirectoryAccessRuleId;
@Column(name = "PageDirectoryId", insertable = false, updatable = false)
private Integer pageDirectoryId;
@ManyToOne
@JoinColumn(name = "PageDirectoryId")
private PageDirectory pageDirectory;
@Column(name = "UserAreaCode", insertable = false, updatable = false)
private String userAreaCode;
@ManyToOne
@JoinColumn(name = "UserAreaCode")
private UserArea userArea;
@Column(name = "RoleId", insertable = false, updatable = false)
private Integer roleId;
@ManyToOne
@JoinColumn(name = "RoleId")
private Role role;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
public Integer getPageDirectoryAccessRuleId() { return pageDirectoryAccessRuleId; }
public void setPageDirectoryAccessRuleId(Integer pageDirectoryAccessRuleId) { this.pageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }
public Integer getPageDirectoryId() { return pageDirectoryId; }
public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
public PageDirectory getPageDirectory() { return pageDirectory; }
public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
public String getUserAreaCode() { return userAreaCode; }
public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
public UserArea getUserArea() { return userArea; }
public void setUserArea(UserArea userArea) { this.userArea = userArea; }
public Integer getRoleId() { return roleId; }
public void setRoleId(Integer roleId) { this.roleId = roleId; }
public Role getRole() { return role; }
public void setRole(Role role) { this.role = role; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
}
```
FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
@Entity
@Table(name = "PageDirectoryClosure", schema = "{{schema}}")
@IdClass(PageDirectoryClosureId.class)
public class PageDirectoryClosure {
@Id
@Column(name = "AncestorPageDirectoryId")
private Integer ancestorPageDirectoryId;
@Id
@Column(name = "DescendantPageDirectoryId")
private Integer descendantPageDirectoryId;
@Column(name = "Distance")
private Integer distance;
@ManyToOne
@JoinColumn(name = "AncestorPageDirectoryId", insertable = false, updatable = false)
private PageDirectory ancestorPageDirectory;
@ManyToOne
@JoinColumn(name = "DescendantPageDirectoryId", insertable = false, updatable = false)
private PageDirectory descendantPageDirectory;
public Integer getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
public void setAncestorPageDirectoryId(Integer ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
public Integer getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
public void setDescendantPageDirectoryId(Integer descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
public Integer getDistance() { return distance; }
public void setDistance(Integer distance) { this.distance = distance; }
public PageDirectory getAncestorPageDirectory() { return ancestorPageDirectory; }
public void setAncestorPageDirectory(PageDirectory ancestorPageDirectory) { this.ancestorPageDirectory = ancestorPageDirectory; }
public PageDirectory getDescendantPageDirectory() { return descendantPageDirectory; }
public void setDescendantPageDirectory(PageDirectory descendantPageDirectory) { this.descendantPageDirectory = descendantPageDirectory; }
}
```
FILE: PageDirectoryClosureId.java | JavaEntity
```java
package Shop;
import java.io.Serializable;
import java.util.Objects;
public class PageDirectoryClosureId implements Serializable {
public Integer ancestorPageDirectoryId;
public Integer descendantPageDirectoryId;
public PageDirectoryClosureId() { }
public PageDirectoryClosureId(Integer ancestorPageDirectoryId, Integer descendantPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; this.descendantPageDirectoryId = descendantPageDirectoryId; }
public Integer getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
public void setAncestorPageDirectoryId(Integer ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
public Integer getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
public void setDescendantPageDirectoryId(Integer descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
@Override
public boolean equals(Object other) {
if (this == other) { return true; }
if (!(other instanceof PageDirectoryClosureId)) { return false; }
PageDirectoryClosureId o = (PageDirectoryClosureId) other;
return Objects.equals(ancestorPageDirectoryId, o.ancestorPageDirectoryId) && Objects.equals(descendantPageDirectoryId, o.descendantPageDirectoryId);
}
@Override
public int hashCode() { return Objects.hash(ancestorPageDirectoryId, descendantPageDirectoryId); }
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
@Column(name = "PageDirectoryLocaleId")
private Integer pageDirectoryLocaleId;
@Column(name = "PageDirectoryId", insertable = false, updatable = false)
private Integer pageDirectoryId;
@ManyToOne
@JoinColumn(name = "PageDirectoryId")
private PageDirectory pageDirectory;
@Column(name = "LocaleId", insertable = false, updatable = false)
private Integer localeId;
@ManyToOne
@JoinColumn(name = "LocaleId")
private Locale locale;
@Column(name = "UrlPath")
private String urlPath;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
public Integer getPageDirectoryLocaleId() { return pageDirectoryLocaleId; }
public void setPageDirectoryLocaleId(Integer pageDirectoryLocaleId) { this.pageDirectoryLocaleId = pageDirectoryLocaleId; }
public Integer getPageDirectoryId() { return pageDirectoryId; }
public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
public PageDirectory getPageDirectory() { return pageDirectory; }
public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
public Integer getLocaleId() { return localeId; }
public void setLocaleId(Integer localeId) { this.localeId = localeId; }
public Locale getLocale() { return locale; }
public void setLocale(Locale locale) { this.locale = locale; }
public String getUrlPath() { return urlPath; }
public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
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
private Integer pageDirectoryId;
@OneToOne
@JoinColumn(name = "PageDirectoryId", insertable = false, updatable = false)
private PageDirectory pageDirectory;
@Column(name = "Depth")
private Integer depth;
@Column(name = "FullUrlPath")
private String fullUrlPath;
public Integer getPageDirectoryId() { return pageDirectoryId; }
public void setPageDirectoryId(Integer pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
public PageDirectory getPageDirectory() { return pageDirectory; }
public void setPageDirectory(PageDirectory pageDirectory) { this.pageDirectory = pageDirectory; }
public Integer getDepth() { return depth; }
public void setDepth(Integer depth) { this.depth = depth; }
public String getFullUrlPath() { return fullUrlPath; }
public void setFullUrlPath(String fullUrlPath) { this.fullUrlPath = fullUrlPath; }
}
```
FILE: PageGroup.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;
@Entity
@Table(name = "PageGroup", schema = "{{schema}}")
public class PageGroup {
@Id
@GeneratedValue(strategy = GenerationType.IDENTITY)
@Column(name = "PageGroupId")
private Integer pageGroupId;
@Column(name = "GroupName")
private String groupName;
@Column(name = "ParentPageGroupId", insertable = false, updatable = false)
private Integer parentGroupId;
@ManyToOne
@JoinColumn(name = "ParentPageGroupId")
private PageGroup parentPageGroup;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
@OneToMany(mappedBy = "pageGroup")
private List<PageGroupItem> pageGroupItems;
@OneToMany(mappedBy = "parentPageGroup")
private List<PageGroup> childPageGroups;
public Integer getPageGroupId() { return pageGroupId; }
public void setPageGroupId(Integer pageGroupId) { this.pageGroupId = pageGroupId; }
public String getGroupName() { return groupName; }
public void setGroupName(String groupName) { this.groupName = groupName; }
public Integer getParentGroupId() { return parentGroupId; }
public void setParentGroupId(Integer parentGroupId) { this.parentGroupId = parentGroupId; }
public PageGroup getParentPageGroup() { return parentPageGroup; }
public void setParentPageGroup(PageGroup parentPageGroup) { this.parentPageGroup = parentPageGroup; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
public List<PageGroupItem> getPageGroupItems() { return pageGroupItems; }
public void setPageGroupItems(List<PageGroupItem> v) { this.pageGroupItems = v; }
public List<PageGroup> getChildPageGroups() { return childPageGroups; }
public void setChildPageGroups(List<PageGroup> v) { this.childPageGroups = v; }
}
```
FILE: PageGroupItem.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
@Entity
@Table(name = "PageGroupItem", schema = "{{schema}}")
@IdClass(PageGroupItemId.class)
public class PageGroupItem {
@Id
@Column(name = "PageId")
private Integer pageId;
@Id
@Column(name = "PageGroupId")
private Integer pageGroupId;
@Column(name = "Ordering")
private Integer ordering;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
@ManyToOne
@JoinColumn(name = "PageId", insertable = false, updatable = false)
private Page page;
@ManyToOne
@JoinColumn(name = "PageGroupId", insertable = false, updatable = false)
private PageGroup pageGroup;
public Integer getPageId() { return pageId; }
public void setPageId(Integer pageId) { this.pageId = pageId; }
public Integer getPageGroupId() { return pageGroupId; }
public void setPageGroupId(Integer pageGroupId) { this.pageGroupId = pageGroupId; }
public Integer getOrdering() { return ordering; }
public void setOrdering(Integer ordering) { this.ordering = ordering; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
public Page getPage() { return page; }
public void setPage(Page page) { this.page = page; }
public PageGroup getPageGroup() { return pageGroup; }
public void setPageGroup(PageGroup pageGroup) { this.pageGroup = pageGroup; }
}
```
FILE: PageGroupItemId.java | JavaEntity
```java
package Shop;
import java.io.Serializable;
import java.util.Objects;
public class PageGroupItemId implements Serializable {
public Integer pageId;
public Integer pageGroupId;
public PageGroupItemId() { }
public PageGroupItemId(Integer pageId, Integer pageGroupId) { this.pageId = pageId; this.pageGroupId = pageGroupId; }
public Integer getPageId() { return pageId; }
public void setPageId(Integer pageId) { this.pageId = pageId; }
public Integer getPageGroupId() { return pageGroupId; }
public void setPageGroupId(Integer pageGroupId) { this.pageGroupId = pageGroupId; }
@Override
public boolean equals(Object other) {
if (this == other) { return true; }
if (!(other instanceof PageGroupItemId)) { return false; }
PageGroupItemId o = (PageGroupItemId) other;
return Objects.equals(pageId, o.pageId) && Objects.equals(pageGroupId, o.pageGroupId);
}
@Override
public int hashCode() { return Objects.hash(pageId, pageGroupId); }
}
```
FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
@Entity
@Table(name = "PagePublishStatusQuery", schema = "{{schema}}")
@IdClass(PagePublishStatusQueryId.class)
public class PagePublishStatusQuery {
@Id
@Column(name = "PageId")
private Integer pageId;
@Id
@Column(name = "PublishStatusQueryId")
private Short publishStatusQueryId;
@Column(name = "PageVersionId", insertable = false, updatable = false)
private Integer pageVersionId;
@ManyToOne
@JoinColumn(name = "PageId", insertable = false, updatable = false)
private Page page;
@ManyToOne
@JoinColumn(name = "PageVersionId")
private PageVersion pageVersion;
public Integer getPageId() { return pageId; }
public void setPageId(Integer pageId) { this.pageId = pageId; }
public Short getPublishStatusQueryId() { return publishStatusQueryId; }
public void setPublishStatusQueryId(Short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
public Integer getPageVersionId() { return pageVersionId; }
public void setPageVersionId(Integer pageVersionId) { this.pageVersionId = pageVersionId; }
public Page getPage() { return page; }
public void setPage(Page page) { this.page = page; }
public PageVersion getPageVersion() { return pageVersion; }
public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }
}
```
FILE: PagePublishStatusQueryId.java | JavaEntity
```java
package Shop;
import java.io.Serializable;
import java.util.Objects;
public class PagePublishStatusQueryId implements Serializable {
public Integer pageId;
public Short publishStatusQueryId;
public PagePublishStatusQueryId() { }
public PagePublishStatusQueryId(Integer pageId, Short publishStatusQueryId) { this.pageId = pageId; this.publishStatusQueryId = publishStatusQueryId; }
public Integer getPageId() { return pageId; }
public void setPageId(Integer pageId) { this.pageId = pageId; }
public Short getPublishStatusQueryId() { return publishStatusQueryId; }
public void setPublishStatusQueryId(Short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
@Override
public boolean equals(Object other) {
if (this == other) { return true; }
if (!(other instanceof PagePublishStatusQueryId)) { return false; }
PagePublishStatusQueryId o = (PagePublishStatusQueryId) other;
return Objects.equals(pageId, o.pageId) && Objects.equals(publishStatusQueryId, o.publishStatusQueryId);
}
@Override
public int hashCode() { return Objects.hash(pageId, publishStatusQueryId); }
}
```
FILE: PageTag.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
@Entity
@Table(name = "PageTag", schema = "{{schema}}")
@IdClass(PageTagId.class)
public class PageTag {
@Id
@Column(name = "PageId")
private Integer pageId;
@Id
@Column(name = "TagId")
private Integer tagId;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
@ManyToOne
@JoinColumn(name = "PageId", insertable = false, updatable = false)
private Page page;
@ManyToOne
@JoinColumn(name = "TagId", insertable = false, updatable = false)
private Tag tag;
public Integer getPageId() { return pageId; }
public void setPageId(Integer pageId) { this.pageId = pageId; }
public Integer getTagId() { return tagId; }
public void setTagId(Integer tagId) { this.tagId = tagId; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
public Page getPage() { return page; }
public void setPage(Page page) { this.page = page; }
public Tag getTag() { return tag; }
public void setTag(Tag tag) { this.tag = tag; }
}
```
FILE: PageTagId.java | JavaEntity
```java
package Shop;
import java.io.Serializable;
import java.util.Objects;
public class PageTagId implements Serializable {
public Integer pageId;
public Integer tagId;
public PageTagId() { }
public PageTagId(Integer pageId, Integer tagId) { this.pageId = pageId; this.tagId = tagId; }
public Integer getPageId() { return pageId; }
public void setPageId(Integer pageId) { this.pageId = pageId; }
public Integer getTagId() { return tagId; }
public void setTagId(Integer tagId) { this.tagId = tagId; }
@Override
public boolean equals(Object other) {
if (this == other) { return true; }
if (!(other instanceof PageTagId)) { return false; }
PageTagId o = (PageTagId) other;
return Objects.equals(pageId, o.pageId) && Objects.equals(tagId, o.tagId);
}
@Override
public int hashCode() { return Objects.hash(pageId, tagId); }
}
```
FILE: PageTemplate.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;
@Entity
@Table(name = "PageTemplate", schema = "{{schema}}")
public class PageTemplate {
@Id
@GeneratedValue(strategy = GenerationType.IDENTITY)
@Column(name = "PageTemplateId")
private Integer pageTemplateId;
@Column(name = "PageTypeId")
private Integer pageTypeId;
@Column(name = "FileName")
private String fileName;
@Column(name = "FullPath")
private String fullPath;
@Column(name = "Name")
private String name;
@Column(name = "Description")
private String description;
@Column(name = "CustomEntityDefinitionCode")
private String customEntityDefinitionCode;
@Column(name = "CustomEntityModelType")
private String customEntityModelType;
@Column(name = "IsArchived")
private Boolean isArchived;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "UpdateDate")
private LocalDateTime updateDate;
@OneToMany(mappedBy = "pageTemplate")
private List<PageTemplateRegion> pageTemplateRegions;
@OneToMany(mappedBy = "pageTemplate")
private List<PageVersion> pageVersions;
public Integer getPageTemplateId() { return pageTemplateId; }
public void setPageTemplateId(Integer pageTemplateId) { this.pageTemplateId = pageTemplateId; }
public Integer getPageTypeId() { return pageTypeId; }
public void setPageTypeId(Integer pageTypeId) { this.pageTypeId = pageTypeId; }
public String getFileName() { return fileName; }
public void setFileName(String fileName) { this.fileName = fileName; }
public String getFullPath() { return fullPath; }
public void setFullPath(String fullPath) { this.fullPath = fullPath; }
public String getName() { return name; }
public void setName(String name) { this.name = name; }
public String getDescription() { return description; }
public void setDescription(String description) { this.description = description; }
public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
public String getCustomEntityModelType() { return customEntityModelType; }
public void setCustomEntityModelType(String customEntityModelType) { this.customEntityModelType = customEntityModelType; }
public Boolean getIsArchived() { return isArchived; }
public void setIsArchived(Boolean isArchived) { this.isArchived = isArchived; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public LocalDateTime getUpdateDate() { return updateDate; }
public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
public List<PageTemplateRegion> getPageTemplateRegions() { return pageTemplateRegions; }
public void setPageTemplateRegions(List<PageTemplateRegion> v) { this.pageTemplateRegions = v; }
public List<PageVersion> getPageVersions() { return pageVersions; }
public void setPageVersions(List<PageVersion> v) { this.pageVersions = v; }
}
```
FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;
@Entity
@Table(name = "PageTemplateRegion", schema = "{{schema}}")
public class PageTemplateRegion {
@Id
@GeneratedValue(strategy = GenerationType.IDENTITY)
@Column(name = "PageTemplateRegionId")
private Integer pageTemplateRegionId;
@Column(name = "PageTemplateId", insertable = false, updatable = false)
private Integer pageTemplateId;
@ManyToOne
@JoinColumn(name = "PageTemplateId")
private PageTemplate pageTemplate;
@Column(name = "Name")
private String name;
@Column(name = "IsCustomEntityRegion")
private Boolean isCustomEntityRegion;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "UpdateDate")
private LocalDateTime updateDate;
@OneToMany(mappedBy = "pageTemplateRegion")
private List<PageVersionBlock> pageVersionBlocks;
public Integer getPageTemplateRegionId() { return pageTemplateRegionId; }
public void setPageTemplateRegionId(Integer pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
public Integer getPageTemplateId() { return pageTemplateId; }
public void setPageTemplateId(Integer pageTemplateId) { this.pageTemplateId = pageTemplateId; }
public PageTemplate getPageTemplate() { return pageTemplate; }
public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
public String getName() { return name; }
public void setName(String name) { this.name = name; }
public Boolean getIsCustomEntityRegion() { return isCustomEntityRegion; }
public void setIsCustomEntityRegion(Boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public LocalDateTime getUpdateDate() { return updateDate; }
public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
public List<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
public void setPageVersionBlocks(List<PageVersionBlock> v) { this.pageVersionBlocks = v; }
}
```
FILE: PageVersion.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.time.LocalDateTime;
import java.util.List;
@Entity
@Table(name = "PageVersion", schema = "{{schema}}")
public class PageVersion {
@Id
@GeneratedValue(strategy = GenerationType.IDENTITY)
@Column(name = "PageVersionId")
private Integer pageVersionId;
@Column(name = "PageId", insertable = false, updatable = false)
private Integer pageId;
@ManyToOne
@JoinColumn(name = "PageId")
private Page page;
@Column(name = "PageTemplateId", insertable = false, updatable = false)
private Integer pageTemplateId;
@ManyToOne
@JoinColumn(name = "PageTemplateId")
private PageTemplate pageTemplate;
@Column(name = "DisplayVersion")
private Integer displayVersion;
@Column(name = "Title")
private String title;
@Column(name = "MetaDescription")
private String metaDescription;
@Column(name = "WorkFlowStatusId")
private Integer workFlowStatusId;
@Column(name = "ExcludeFromSitemap")
private Boolean excludeFromSitemap;
@Column(name = "OpenGraphTitle")
private String openGraphTitle;
@Column(name = "OpenGraphDescription")
private String openGraphDescription;
@Column(name = "OpenGraphImageId", insertable = false, updatable = false)
private Integer openGraphImageId;
@ManyToOne
@JoinColumn(name = "OpenGraphImageId")
private ImageAsset openGraphImageAsset;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
@OneToMany(mappedBy = "pageVersion")
private List<PagePublishStatusQuery> pagePublishStatusQueries;
@OneToMany(mappedBy = "pageVersion")
private List<PageVersionBlock> pageVersionBlocks;
public Integer getPageVersionId() { return pageVersionId; }
public void setPageVersionId(Integer pageVersionId) { this.pageVersionId = pageVersionId; }
public Integer getPageId() { return pageId; }
public void setPageId(Integer pageId) { this.pageId = pageId; }
public Page getPage() { return page; }
public void setPage(Page page) { this.page = page; }
public Integer getPageTemplateId() { return pageTemplateId; }
public void setPageTemplateId(Integer pageTemplateId) { this.pageTemplateId = pageTemplateId; }
public PageTemplate getPageTemplate() { return pageTemplate; }
public void setPageTemplate(PageTemplate pageTemplate) { this.pageTemplate = pageTemplate; }
public Integer getDisplayVersion() { return displayVersion; }
public void setDisplayVersion(Integer displayVersion) { this.displayVersion = displayVersion; }
public String getTitle() { return title; }
public void setTitle(String title) { this.title = title; }
public String getMetaDescription() { return metaDescription; }
public void setMetaDescription(String metaDescription) { this.metaDescription = metaDescription; }
public Integer getWorkFlowStatusId() { return workFlowStatusId; }
public void setWorkFlowStatusId(Integer workFlowStatusId) { this.workFlowStatusId = workFlowStatusId; }
public Boolean getExcludeFromSitemap() { return excludeFromSitemap; }
public void setExcludeFromSitemap(Boolean excludeFromSitemap) { this.excludeFromSitemap = excludeFromSitemap; }
public String getOpenGraphTitle() { return openGraphTitle; }
public void setOpenGraphTitle(String openGraphTitle) { this.openGraphTitle = openGraphTitle; }
public String getOpenGraphDescription() { return openGraphDescription; }
public void setOpenGraphDescription(String openGraphDescription) { this.openGraphDescription = openGraphDescription; }
public Integer getOpenGraphImageId() { return openGraphImageId; }
public void setOpenGraphImageId(Integer openGraphImageId) { this.openGraphImageId = openGraphImageId; }
public ImageAsset getOpenGraphImageAsset() { return openGraphImageAsset; }
public void setOpenGraphImageAsset(ImageAsset openGraphImageAsset) { this.openGraphImageAsset = openGraphImageAsset; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
public List<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; }
public void setPagePublishStatusQueries(List<PagePublishStatusQuery> v) { this.pagePublishStatusQueries = v; }
public List<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
public void setPageVersionBlocks(List<PageVersionBlock> v) { this.pageVersionBlocks = v; }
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
@Column(name = "PageVersionBlockId")
private Integer pageVersionBlockId;
@Column(name = "PageVersionId", insertable = false, updatable = false)
private Integer pageVersionId;
@ManyToOne
@JoinColumn(name = "PageVersionId")
private PageVersion pageVersion;
@Column(name = "PageTemplateRegionId", insertable = false, updatable = false)
private Integer pageTemplateRegionId;
@ManyToOne
@JoinColumn(name = "PageTemplateRegionId")
private PageTemplateRegion pageTemplateRegion;
@Column(name = "PageBlockTypeId", insertable = false, updatable = false)
private Integer pageBlockTypeId;
@ManyToOne
@JoinColumn(name = "PageBlockTypeId")
private PageBlockType pageBlockType;
@Column(name = "SerializedData")
private String serializedData;
@Column(name = "Ordering")
private Integer ordering;
@Column(name = "PageBlockTypeTemplateId", insertable = false, updatable = false)
private Integer pageBlockTypeTemplateId;
@ManyToOne
@JoinColumn(name = "PageBlockTypeTemplateId")
private PageBlockTypeTemplate pageBlockTypeTemplate;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
@Column(name = "UpdateDate")
private LocalDateTime updateDate;
public Integer getPageVersionBlockId() { return pageVersionBlockId; }
public void setPageVersionBlockId(Integer pageVersionBlockId) { this.pageVersionBlockId = pageVersionBlockId; }
public Integer getPageVersionId() { return pageVersionId; }
public void setPageVersionId(Integer pageVersionId) { this.pageVersionId = pageVersionId; }
public PageVersion getPageVersion() { return pageVersion; }
public void setPageVersion(PageVersion pageVersion) { this.pageVersion = pageVersion; }
public Integer getPageTemplateRegionId() { return pageTemplateRegionId; }
public void setPageTemplateRegionId(Integer pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
public PageTemplateRegion getPageTemplateRegion() { return pageTemplateRegion; }
public void setPageTemplateRegion(PageTemplateRegion pageTemplateRegion) { this.pageTemplateRegion = pageTemplateRegion; }
public Integer getPageBlockTypeId() { return pageBlockTypeId; }
public void setPageBlockTypeId(Integer pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
public PageBlockType getPageBlockType() { return pageBlockType; }
public void setPageBlockType(PageBlockType pageBlockType) { this.pageBlockType = pageBlockType; }
public String getSerializedData() { return serializedData; }
public void setSerializedData(String serializedData) { this.serializedData = serializedData; }
public Integer getOrdering() { return ordering; }
public void setOrdering(Integer ordering) { this.ordering = ordering; }
public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
public PageBlockTypeTemplate getPageBlockTypeTemplate() { return pageBlockTypeTemplate; }
public void setPageBlockTypeTemplate(PageBlockTypeTemplate pageBlockTypeTemplate) { this.pageBlockTypeTemplate = pageBlockTypeTemplate; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
public LocalDateTime getUpdateDate() { return updateDate; }
public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```
FILE: Permission.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.util.List;
@Entity
@Table(name = "Permission", schema = "{{schema}}")
public class Permission {
@Id
@GeneratedValue(strategy = GenerationType.IDENTITY)
@Column(name = "PermissionId")
private Integer permissionId;
@Column(name = "EntityDefinitionCode")
private String entityDefinitionCode;
@Column(name = "PermissionCode")
private String permissionCode;
@OneToMany(mappedBy = "permission")
private List<RolePermission> rolePermissions;
public Integer getPermissionId() { return permissionId; }
public void setPermissionId(Integer permissionId) { this.permissionId = permissionId; }
public String getEntityDefinitionCode() { return entityDefinitionCode; }
public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }
public String getPermissionCode() { return permissionCode; }
public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }
public List<RolePermission> getRolePermissions() { return rolePermissions; }
public void setRolePermissions(List<RolePermission> v) { this.rolePermissions = v; }
}
```
FILE: Role.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.util.List;
@Entity
@Table(name = "Role", schema = "{{schema}}")
public class Role {
@Id
@GeneratedValue(strategy = GenerationType.IDENTITY)
@Column(name = "RoleId")
private Integer roleId;
@Column(name = "Title")
private String title;
@Column(name = "RoleCode")
private String roleCode;
@Column(name = "UserAreaCode", insertable = false, updatable = false)
private String userAreaCode;
@ManyToOne
@JoinColumn(name = "UserAreaCode")
private UserArea userArea;
@OneToMany(mappedBy = "role")
private List<RolePermission> rolePermissions;
@OneToMany(mappedBy = "role")
private List<PageAccessRule> pageAccessRules;
@OneToMany(mappedBy = "role")
private List<PageDirectoryAccessRule> pageDirectoryAccessRules;
public Integer getRoleId() { return roleId; }
public void setRoleId(Integer roleId) { this.roleId = roleId; }
public String getTitle() { return title; }
public void setTitle(String title) { this.title = title; }
public String getRoleCode() { return roleCode; }
public void setRoleCode(String roleCode) { this.roleCode = roleCode; }
public String getUserAreaCode() { return userAreaCode; }
public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
public UserArea getUserArea() { return userArea; }
public void setUserArea(UserArea userArea) { this.userArea = userArea; }
public List<RolePermission> getRolePermissions() { return rolePermissions; }
public void setRolePermissions(List<RolePermission> v) { this.rolePermissions = v; }
public List<PageAccessRule> getPageAccessRules() { return pageAccessRules; }
public void setPageAccessRules(List<PageAccessRule> v) { this.pageAccessRules = v; }
public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return pageDirectoryAccessRules; }
public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> v) { this.pageDirectoryAccessRules = v; }
}
```
FILE: RolePermission.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
@Entity
@Table(name = "RolePermission", schema = "{{schema}}")
@IdClass(RolePermissionId.class)
public class RolePermission {
@Id
@Column(name = "RoleId")
private Integer roleId;
@Id
@Column(name = "PermissionId")
private Integer permissionId;
@ManyToOne
@JoinColumn(name = "RoleId", insertable = false, updatable = false)
private Role role;
@ManyToOne
@JoinColumn(name = "PermissionId", insertable = false, updatable = false)
private Permission permission;
public Integer getRoleId() { return roleId; }
public void setRoleId(Integer roleId) { this.roleId = roleId; }
public Integer getPermissionId() { return permissionId; }
public void setPermissionId(Integer permissionId) { this.permissionId = permissionId; }
public Role getRole() { return role; }
public void setRole(Role role) { this.role = role; }
public Permission getPermission() { return permission; }
public void setPermission(Permission permission) { this.permission = permission; }
}
```
FILE: RolePermissionId.java | JavaEntity
```java
package Shop;
import java.io.Serializable;
import java.util.Objects;
public class RolePermissionId implements Serializable {
public Integer roleId;
public Integer permissionId;
public RolePermissionId() { }
public RolePermissionId(Integer roleId, Integer permissionId) { this.roleId = roleId; this.permissionId = permissionId; }
public Integer getRoleId() { return roleId; }
public void setRoleId(Integer roleId) { this.roleId = roleId; }
public Integer getPermissionId() { return permissionId; }
public void setPermissionId(Integer permissionId) { this.permissionId = permissionId; }
@Override
public boolean equals(Object other) {
if (this == other) { return true; }
if (!(other instanceof RolePermissionId)) { return false; }
RolePermissionId o = (RolePermissionId) other;
return Objects.equals(roleId, o.roleId) && Objects.equals(permissionId, o.permissionId);
}
@Override
public int hashCode() { return Objects.hash(roleId, permissionId); }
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
@Column(name = "TagId")
private Integer tagId;
@Column(name = "TagText")
private String tagText;
@Column(name = "CreateDate")
private LocalDateTime createDate;
public Integer getTagId() { return tagId; }
public void setTagId(Integer tagId) { this.tagId = tagId; }
public String getTagText() { return tagText; }
public void setTagText(String tagText) { this.tagText = tagText; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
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
@Column(name = "UserId")
private Integer userId;
@Column(name = "FirstName")
private String firstName;
@Column(name = "LastName")
private String lastName;
@Column(name = "DisplayName")
private String displayName;
@Column(name = "Email")
private String email;
@Column(name = "UniqueEmail")
private String uniqueEmail;
@Column(name = "Username")
private String username;
@Column(name = "UniqueUsername")
private String uniqueUsername;
@Column(name = "EmailDomainId", insertable = false, updatable = false)
private Integer emailDomainId;
@ManyToOne
@JoinColumn(name = "EmailDomainId")
private EmailDomain emailDomain;
@Column(name = "Password")
private String password;
@Column(name = "PasswordHashVersion")
private Integer passwordHashVersion;
@Column(name = "SecurityStamp")
private String securityStamp;
@Column(name = "DeletedDate")
private LocalDateTime deletedDate;
@Column(name = "DeactivatedDate")
private LocalDateTime deactivatedDate;
@Column(name = "LastPasswordChangeDate")
private LocalDateTime lastPasswordChangeDate;
@Column(name = "LastSignInDate")
private LocalDateTime lastSignInDate;
@Column(name = "PreviousSignInDate")
private LocalDateTime previousSignInDate;
@Column(name = "RequirePasswordChange")
private Boolean requirePasswordChange;
@Column(name = "RoleId", insertable = false, updatable = false)
private Integer roleId;
@ManyToOne
@JoinColumn(name = "RoleId")
private Role role;
@Column(name = "UserAreaCode", insertable = false, updatable = false)
private String userAreaCode;
@ManyToOne
@JoinColumn(name = "UserAreaCode")
private UserArea userArea;
@Column(name = "IsSystemAccount")
private Boolean isSystemAccount;
@Column(name = "AccountVerifiedDate")
private LocalDateTime accountVerifiedDate;
@Column(name = "CreateDate")
private LocalDateTime createDate;
@Column(name = "CreatorId", insertable = false, updatable = false)
private Integer creatorId;
@ManyToOne
@JoinColumn(name = "CreatorId")
private User creator;
public Integer getUserId() { return userId; }
public void setUserId(Integer userId) { this.userId = userId; }
public String getFirstName() { return firstName; }
public void setFirstName(String firstName) { this.firstName = firstName; }
public String getLastName() { return lastName; }
public void setLastName(String lastName) { this.lastName = lastName; }
public String getDisplayName() { return displayName; }
public void setDisplayName(String displayName) { this.displayName = displayName; }
public String getEmail() { return email; }
public void setEmail(String email) { this.email = email; }
public String getUniqueEmail() { return uniqueEmail; }
public void setUniqueEmail(String uniqueEmail) { this.uniqueEmail = uniqueEmail; }
public String getUsername() { return username; }
public void setUsername(String username) { this.username = username; }
public String getUniqueUsername() { return uniqueUsername; }
public void setUniqueUsername(String uniqueUsername) { this.uniqueUsername = uniqueUsername; }
public Integer getEmailDomainId() { return emailDomainId; }
public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }
public EmailDomain getEmailDomain() { return emailDomain; }
public void setEmailDomain(EmailDomain emailDomain) { this.emailDomain = emailDomain; }
public String getPassword() { return password; }
public void setPassword(String password) { this.password = password; }
public Integer getPasswordHashVersion() { return passwordHashVersion; }
public void setPasswordHashVersion(Integer passwordHashVersion) { this.passwordHashVersion = passwordHashVersion; }
public String getSecurityStamp() { return securityStamp; }
public void setSecurityStamp(String securityStamp) { this.securityStamp = securityStamp; }
public LocalDateTime getDeletedDate() { return deletedDate; }
public void setDeletedDate(LocalDateTime deletedDate) { this.deletedDate = deletedDate; }
public LocalDateTime getDeactivatedDate() { return deactivatedDate; }
public void setDeactivatedDate(LocalDateTime deactivatedDate) { this.deactivatedDate = deactivatedDate; }
public LocalDateTime getLastPasswordChangeDate() { return lastPasswordChangeDate; }
public void setLastPasswordChangeDate(LocalDateTime lastPasswordChangeDate) { this.lastPasswordChangeDate = lastPasswordChangeDate; }
public LocalDateTime getLastSignInDate() { return lastSignInDate; }
public void setLastSignInDate(LocalDateTime lastSignInDate) { this.lastSignInDate = lastSignInDate; }
public LocalDateTime getPreviousSignInDate() { return previousSignInDate; }
public void setPreviousSignInDate(LocalDateTime previousSignInDate) { this.previousSignInDate = previousSignInDate; }
public Boolean getRequirePasswordChange() { return requirePasswordChange; }
public void setRequirePasswordChange(Boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }
public Integer getRoleId() { return roleId; }
public void setRoleId(Integer roleId) { this.roleId = roleId; }
public Role getRole() { return role; }
public void setRole(Role role) { this.role = role; }
public String getUserAreaCode() { return userAreaCode; }
public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
public UserArea getUserArea() { return userArea; }
public void setUserArea(UserArea userArea) { this.userArea = userArea; }
public Boolean getIsSystemAccount() { return isSystemAccount; }
public void setIsSystemAccount(Boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }
public LocalDateTime getAccountVerifiedDate() { return accountVerifiedDate; }
public void setAccountVerifiedDate(LocalDateTime accountVerifiedDate) { this.accountVerifiedDate = accountVerifiedDate; }
public LocalDateTime getCreateDate() { return createDate; }
public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
public Integer getCreatorId() { return creatorId; }
public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
public User getCreator() { return creator; }
public void setCreator(User creator) { this.creator = creator; }
}
```
FILE: UserArea.java | JavaEntity
```java
package Shop;
import jakarta.persistence.*;
import java.util.List;
@Entity
@Table(name = "UserArea", schema = "{{schema}}")
public class UserArea {
@Id
@Column(name = "UserAreaCode")
private String userAreaCode;
@Column(name = "Name")
private String name;
@OneToMany(mappedBy = "userArea")
private List<User> users;
@OneToMany(mappedBy = "userArea")
private List<PageAccessRule> pageAccessRules;
@OneToMany(mappedBy = "userArea")
private List<PageDirectoryAccessRule> pageDirectoryAccessRules;
public String getUserAreaCode() { return userAreaCode; }
public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
public String getName() { return name; }
public void setName(String name) { this.name = name; }
public List<User> getUsers() { return users; }
public void setUsers(List<User> v) { this.users = v; }
public List<PageAccessRule> getPageAccessRules() { return pageAccessRules; }
public void setPageAccessRules(List<PageAccessRule> v) { this.pageAccessRules = v; }
public List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return pageDirectoryAccessRules; }
public void setPageDirectoryAccessRules(List<PageDirectoryAccessRule> v) { this.pageDirectoryAccessRules = v; }
}
```
FILE: AuthenticateUserCredentials.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class AuthenticateUserCredentials {
public static TypedQuery<User> authenticateUserCredentials(EntityManager em, String userAreaCode, String uniqueUsername) {
String jpql = "SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.isSystemAccount = FALSE AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.uniqueUsername = :uniqueUsername";
TypedQuery<User> query = em.createQuery(jpql, User.class);
query.setParameter("userAreaCode", userAreaCode);
query.setParameter("uniqueUsername", uniqueUsername);
return query;
}
}
```
FILE: AuthenticateUserCredentials.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.isSystemAccount = FALSE AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.uniqueUsername = :uniqueUsername
```
FILE: GetAllActiveLocales.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetAllActiveLocales {
public static TypedQuery<Locale> getAllActiveLocales(EntityManager em) {
String jpql = "SELECT l FROM Locale l WHERE l.isActive = TRUE ORDER BY l.localeName";
TypedQuery<Locale> query = em.createQuery(jpql, Locale.class);
return query;
}
}
```
FILE: GetAllActiveLocales.jpql | JpqlQuery
```
SELECT l FROM Locale l WHERE l.isActive = TRUE ORDER BY l.localeName
```
FILE: GetAllPageBlockTypeSummaries.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetAllPageBlockTypeSummaries {
public static TypedQuery<PageBlockType> getAllPageBlockTypeSummaries(EntityManager em) {
String jpql = "SELECT t FROM PageBlockType t WHERE t.isArchived = FALSE ORDER BY t.name";
TypedQuery<PageBlockType> query = em.createQuery(jpql, PageBlockType.class);
return query;
}
}
```
FILE: GetAllPageBlockTypeSummaries.jpql | JpqlQuery
```
SELECT t FROM PageBlockType t WHERE t.isArchived = FALSE ORDER BY t.name
```
FILE: GetAllPageDirectoryRoutes.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetAllPageDirectoryRoutes {
public static TypedQuery<PageDirectory> getAllPageDirectoryRoutes(EntityManager em) {
String jpql = "SELECT d FROM PageDirectory d";
TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
return query;
}
}
```
FILE: GetAllPageDirectoryRoutes.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d
```
FILE: GetAllPageGroupMicroSummaries.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
public class GetAllPageGroupMicroSummaries {
public static Query getAllPageGroupMicroSummaries(EntityManager em) {
String jpql = "SELECT g.groupName, g.pageGroupId, g.parentGroupId FROM PageGroup g ORDER BY g.groupName";
Query query = em.createQuery(jpql);
return query;
}
}
```
FILE: GetAllPageGroupMicroSummaries.jpql | JpqlQuery
```
SELECT g.groupName, g.pageGroupId, g.parentGroupId FROM PageGroup g ORDER BY g.groupName
```
FILE: GetAllPageGroupSummaries.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
public class GetAllPageGroupSummaries {
public static Query getAllPageGroupSummaries(EntityManager em) {
String jpql = "SELECT g, g.creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.pageGroup = g) FROM PageGroup g ORDER BY g.groupName";
Query query = em.createQuery(jpql);
return query;
}
}
```
FILE: GetAllPageGroupSummaries.jpql | JpqlQuery
```
SELECT g, g.creator, (SELECT COUNT(i) FROM PageGroupItem i WHERE i.pageGroup = g) FROM PageGroup g ORDER BY g.groupName
```
FILE: GetAllPageTemplateMicroSummaries.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetAllPageTemplateMicroSummaries {
public static TypedQuery<PageTemplate> getAllPageTemplateMicroSummaries(EntityManager em) {
String jpql = "SELECT t FROM PageTemplate t WHERE t.isArchived = FALSE ORDER BY t.fileName";
TypedQuery<PageTemplate> query = em.createQuery(jpql, PageTemplate.class);
return query;
}
}
```
FILE: GetAllPageTemplateMicroSummaries.jpql | JpqlQuery
```
SELECT t FROM PageTemplate t WHERE t.isArchived = FALSE ORDER BY t.fileName
```
FILE: GetPageAccessRuleSetDetailsByPageId.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetPageAccessRuleSetDetailsByPageId {
public static TypedQuery<Page> getPageAccessRuleSetDetailsByPageId(EntityManager em, Integer pageId) {
String jpql = "SELECT p FROM Page p WHERE p.pageId = :pageId";
TypedQuery<Page> query = em.createQuery(jpql, Page.class);
query.setParameter("pageId", pageId);
return query;
}
}
```
FILE: GetPageAccessRuleSetDetailsByPageId.jpql | JpqlQuery
```
SELECT p FROM Page p WHERE p.pageId = :pageId
```
FILE: GetPageAccessRuleSetDetailsByPageIdInherited.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetPageAccessRuleSetDetailsByPageIdInherited {
public static TypedQuery<PageDirectoryClosure> getPageAccessRuleSetDetailsByPageIdInherited(EntityManager em, Integer descendantPageDirectoryId) {
String jpql = "SELECT c FROM PageDirectoryClosure c JOIN c.ancestorPageDirectory a WHERE c.descendantPageDirectoryId = :descendantPageDirectoryId AND a.pageDirectoryAccessRules IS NOT EMPTY ORDER BY c.distance DESC";
TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
query.setParameter("descendantPageDirectoryId", descendantPageDirectoryId);
return query;
}
}
```
FILE: GetPageAccessRuleSetDetailsByPageIdInherited.jpql | JpqlQuery
```
SELECT c FROM PageDirectoryClosure c JOIN c.ancestorPageDirectory a WHERE c.descendantPageDirectoryId = :descendantPageDirectoryId AND a.pageDirectoryAccessRules IS NOT EMPTY ORDER BY c.distance DESC
```
FILE: GetPageDetailsById.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetPageDetailsById {
public static TypedQuery<PageVersion> getPageDetailsById(EntityManager em, Integer pageId) {
String jpql = "SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :pageId ORDER BY v.workFlowStatusId ASC, v.createDate DESC";
TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
query.setParameter("pageId", pageId);
return query;
}
}
```
FILE: GetPageDetailsById.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :pageId ORDER BY v.workFlowStatusId ASC, v.createDate DESC
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetPageDirectoryAccessDetailsByPageDirectoryId {
public static TypedQuery<PageDirectory> getPageDirectoryAccessDetailsByPageDirectoryId(EntityManager em, Integer pageDirectoryId) {
String jpql = "SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :pageDirectoryId";
TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
query.setParameter("pageDirectoryId", pageDirectoryId);
return query;
}
}
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryId.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :pageDirectoryId
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInherited.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetPageDirectoryAccessDetailsByPageDirectoryIdInherited {
public static TypedQuery<PageDirectoryClosure> getPageDirectoryAccessDetailsByPageDirectoryIdInherited(EntityManager em, Integer descendantPageDirectoryId) {
String jpql = "SELECT c FROM PageDirectoryClosure c JOIN c.ancestorPageDirectory a WHERE c.descendantPageDirectoryId = :descendantPageDirectoryId AND c.ancestorPageDirectoryId <> c.descendantPageDirectoryId AND a.pageDirectoryAccessRules IS NOT EMPTY ORDER BY c.distance DESC";
TypedQuery<PageDirectoryClosure> query = em.createQuery(jpql, PageDirectoryClosure.class);
query.setParameter("descendantPageDirectoryId", descendantPageDirectoryId);
return query;
}
}
```
FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdInherited.jpql | JpqlQuery
```
SELECT c FROM PageDirectoryClosure c JOIN c.ancestorPageDirectory a WHERE c.descendantPageDirectoryId = :descendantPageDirectoryId AND c.ancestorPageDirectoryId <> c.descendantPageDirectoryId AND a.pageDirectoryAccessRules IS NOT EMPTY ORDER BY c.distance DESC
```
FILE: GetPageDirectoryEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;
public class GetPageDirectoryEntityMicroSummariesByIdRange {
public static Query getPageDirectoryEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageDirectoryIds) {
String jpql = "SELECT d.pageDirectoryId, COALESCE(d.name, d.urlPath) FROM PageDirectory d WHERE d.pageDirectoryId IN :pageDirectoryIds";
Query query = em.createQuery(jpql);
query.setParameter("pageDirectoryIds", pageDirectoryIds);
return query;
}
}
```
FILE: GetPageDirectoryEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT d.pageDirectoryId, COALESCE(d.name, d.urlPath) FROM PageDirectory d WHERE d.pageDirectoryId IN :pageDirectoryIds
```
FILE: GetPageDirectoryTree.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
public class GetPageDirectoryTree {
public static Query getPageDirectoryTree(EntityManager em) {
String jpql = "SELECT d, d.creator, (SELECT COUNT(p) FROM Page p WHERE p.pageDirectory = d) FROM PageDirectory d";
Query query = em.createQuery(jpql);
return query;
}
}
```
FILE: GetPageDirectoryTree.jpql | JpqlQuery
```
SELECT d, d.creator, (SELECT COUNT(p) FROM Page p WHERE p.pageDirectory = d) FROM PageDirectory d
```
FILE: GetPageRenderDetailsByIdSpecificVersion.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetPageRenderDetailsByIdSpecificVersion {
public static TypedQuery<PageVersion> getPageRenderDetailsByIdSpecificVersion(EntityManager em, Integer pageId, Integer pageVersionId) {
String jpql = "SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :pageId AND v.pageVersionId = :pageVersionId";
TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
query.setParameter("pageId", pageId);
query.setParameter("pageVersionId", pageVersionId);
return query;
}
}
```
FILE: GetPageRenderDetailsByIdSpecificVersion.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :pageId AND v.pageVersionId = :pageVersionId
```
FILE: GetPageRenderDetailsByIdBlocks.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetPageRenderDetailsByIdBlocks {
public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdBlocks(EntityManager em, Integer pageVersionId) {
String jpql = "SELECT b FROM PageVersionBlock b WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId = :pageVersionId";
TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
query.setParameter("pageVersionId", pageVersionId);
return query;
}
}
```
FILE: GetPageRenderDetailsByIdBlocks.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId = :pageVersionId
```
FILE: GetPageRenderDetailsByIdRangeBlocks.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;
public class GetPageRenderDetailsByIdRangeBlocks {
public static TypedQuery<PageVersionBlock> getPageRenderDetailsByIdRangeBlocks(EntityManager em, List<Integer> pageVersionIds) {
String jpql = "SELECT b FROM PageVersionBlock b WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId IN :pageVersionIds";
TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
query.setParameter("pageVersionIds", pageVersionIds);
return query;
}
}
```
FILE: GetPageRenderDetailsByIdRangeBlocks.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.pageBlockType.isArchived = FALSE AND b.pageVersionId IN :pageVersionIds
```
FILE: GetPageRenderSummaryByIdSpecificVersion.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetPageRenderSummaryByIdSpecificVersion {
public static TypedQuery<PageVersion> getPageRenderSummaryByIdSpecificVersion(EntityManager em, Integer pageId, Integer pageVersionId) {
String jpql = "SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :pageId AND v.pageVersionId = :pageVersionId";
TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
query.setParameter("pageId", pageId);
query.setParameter("pageVersionId", pageVersionId);
return query;
}
}
```
FILE: GetPageRenderSummaryByIdSpecificVersion.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :pageId AND v.pageVersionId = :pageVersionId
```
FILE: GetPageSummariesByIdRange.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.List;
public class GetPageSummariesByIdRange {
public static TypedQuery<Page> getPageSummariesByIdRange(EntityManager em, List<Integer> pageIds) {
String jpql = "SELECT p.page FROM PagePublishStatusQuery p WHERE p.publishStatusQueryId = 1 AND p.pageVersion.pageTemplate.isArchived = FALSE AND p.pageId IN :pageIds";
TypedQuery<Page> query = em.createQuery(jpql, Page.class);
query.setParameter("pageIds", pageIds);
return query;
}
}
```
FILE: GetPageSummariesByIdRange.jpql | JpqlQuery
```
SELECT p.page FROM PagePublishStatusQuery p WHERE p.publishStatusQueryId = 1 AND p.pageVersion.pageTemplate.isArchived = FALSE AND p.pageId IN :pageIds
```
FILE: GetPageTemplateDetailsById.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetPageTemplateDetailsById {
public static TypedQuery<PageTemplate> getPageTemplateDetailsById(EntityManager em, Integer pageTemplateId) {
String jpql = "SELECT t FROM PageTemplate t WHERE t.pageTemplateId = :pageTemplateId";
TypedQuery<PageTemplate> query = em.createQuery(jpql, PageTemplate.class);
query.setParameter("pageTemplateId", pageTemplateId);
return query;
}
}
```
FILE: GetPageTemplateDetailsById.jpql | JpqlQuery
```
SELECT t FROM PageTemplate t WHERE t.pageTemplateId = :pageTemplateId
```
FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;
public class GetPageVersionBlockEntityMicroSummariesByIdRange {
public static Query getPageVersionBlockEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageVersionBlockIds) {
String jpql = "SELECT m.pageVersionBlockId, m.pageVersion.pageId, m.pageVersion.title, CASE WHEN (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.pageVersion = m) = 0 THEN TRUE ELSE FALSE END FROM PageVersionBlock m WHERE m.pageBlockType.isArchived = FALSE AND m.pageVersionBlockId IN :pageVersionBlockIds";
Query query = em.createQuery(jpql);
query.setParameter("pageVersionBlockIds", pageVersionBlockIds);
return query;
}
}
```
FILE: GetPageVersionBlockEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT m.pageVersionBlockId, m.pageVersion.pageId, m.pageVersion.title, CASE WHEN (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.pageVersion = m) = 0 THEN TRUE ELSE FALSE END FROM PageVersionBlock m WHERE m.pageBlockType.isArchived = FALSE AND m.pageVersionBlockId IN :pageVersionBlockIds
```
FILE: GetPageVersionEntityMicroSummariesByIdRange.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.List;
public class GetPageVersionEntityMicroSummariesByIdRange {
public static Query getPageVersionEntityMicroSummariesByIdRange(EntityManager em, List<Integer> pageVersionIds) {
String jpql = "SELECT m.pageVersionId, m.pageId, m.title, CASE WHEN (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.pageVersion = m) = 0 THEN TRUE ELSE FALSE END FROM PageVersion m WHERE m.pageVersionId IN :pageVersionIds";
Query query = em.createQuery(jpql);
query.setParameter("pageVersionIds", pageVersionIds);
return query;
}
}
```
FILE: GetPageVersionEntityMicroSummariesByIdRange.jpql | JpqlQuery
```
SELECT m.pageVersionId, m.pageId, m.title, CASE WHEN (SELECT COUNT(q) FROM PagePublishStatusQuery q WHERE q.pageVersion = m) = 0 THEN TRUE ELSE FALSE END FROM PageVersion m WHERE m.pageVersionId IN :pageVersionIds
```
FILE: GetPageVersionSummariesByPageId.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetPageVersionSummariesByPageId {
public static TypedQuery<PageVersion> getPageVersionSummariesByPageId(EntityManager em, Integer pageId) {
String jpql = "SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :pageId ORDER BY v.workFlowStatusId ASC, v.createDate DESC";
TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
query.setParameter("pageId", pageId);
return query;
}
}
```
FILE: GetPageVersionSummariesByPageId.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :pageId ORDER BY v.workFlowStatusId ASC, v.createDate DESC
```
FILE: GetPageRouteLookupPages.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetPageRouteLookupPages {
public static TypedQuery<Page> getPageRouteLookupPages(EntityManager em) {
String jpql = "SELECT p FROM Page p";
TypedQuery<Page> query = em.createQuery(jpql, Page.class);
return query;
}
}
```
FILE: GetPageRouteLookupPages.jpql | JpqlQuery
```
SELECT p FROM Page p
```
FILE: GetPageRouteLookupPageVersions.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
public class GetPageRouteLookupPageVersions {
public static Query getPageRouteLookupPageVersions(EntityManager em) {
String jpql = "SELECT v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE";
Query query = em.createQuery(jpql);
return query;
}
}
```
FILE: GetPageRouteLookupPageVersions.jpql | JpqlQuery
```
SELECT v.pageId, v.pageVersionId, v.title, v.workFlowStatusId, v.createDate, v.excludeFromSitemap, v.pageTemplateId FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE
```
FILE: GetPageRouteLookupPageTemplates.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
public class GetPageRouteLookupPageTemplates {
public static Query getPageRouteLookupPageTemplates(EntityManager em) {
String jpql = "SELECT t.pageTemplateId, CASE WHEN (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.pageTemplate = t AND r.isCustomEntityRegion = FALSE) > 0 THEN TRUE ELSE FALSE END, CASE WHEN (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.pageTemplate = t AND r.isCustomEntityRegion = TRUE) > 0 THEN TRUE ELSE FALSE END FROM PageTemplate t WHERE t.isArchived = FALSE";
Query query = em.createQuery(jpql);
return query;
}
}
```
FILE: GetPageRouteLookupPageTemplates.jpql | JpqlQuery
```
SELECT t.pageTemplateId, CASE WHEN (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.pageTemplate = t AND r.isCustomEntityRegion = FALSE) > 0 THEN TRUE ELSE FALSE END, CASE WHEN (SELECT COUNT(r) FROM PageTemplateRegion r WHERE r.pageTemplate = t AND r.isCustomEntityRegion = TRUE) > 0 THEN TRUE ELSE FALSE END FROM PageTemplate t WHERE t.isArchived = FALSE
```
FILE: GetPageRouteLookupAccessRules.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetPageRouteLookupAccessRules {
public static TypedQuery<PageAccessRule> getPageRouteLookupAccessRules(EntityManager em) {
String jpql = "SELECT r FROM PageAccessRule r ORDER BY r.userAreaCode ASC, r.roleId ASC";
TypedQuery<PageAccessRule> query = em.createQuery(jpql, PageAccessRule.class);
return query;
}
}
```
FILE: GetPageRouteLookupAccessRules.jpql | JpqlQuery
```
SELECT r FROM PageAccessRule r ORDER BY r.userAreaCode ASC, r.roleId ASC
```
FILE: GetRoleCodes.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
public class GetRoleCodes {
public static Query getRoleCodes(EntityManager em) {
String jpql = "SELECT r.roleCode, r.roleId FROM Role r WHERE r.roleCode IS NOT NULL";
Query query = em.createQuery(jpql);
return query;
}
}
```
FILE: GetRoleCodes.jpql | JpqlQuery
```
SELECT r.roleCode, r.roleId FROM Role r WHERE r.roleCode IS NOT NULL
```
FILE: GetUpdateCurrentUserCommandById.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
public class GetUpdateCurrentUserCommandById {
public static Query getUpdateCurrentUserCommandById(EntityManager em, Integer userId) {
String jpql = "SELECT u.email, u.firstName, u.lastName FROM User u WHERE u.isSystemAccount = FALSE AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.userId = :userId";
Query query = em.createQuery(jpql);
query.setParameter("userId", userId);
return query;
}
}
```
FILE: GetUpdateCurrentUserCommandById.jpql | JpqlQuery
```
SELECT u.email, u.firstName, u.lastName FROM User u WHERE u.isSystemAccount = FALSE AND u.deletedDate IS NULL AND u.deactivatedDate IS NULL AND u.userId = :userId
```
FILE: GetUpdatePageAccessRuleSetCommandById.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetUpdatePageAccessRuleSetCommandById {
public static TypedQuery<Page> getUpdatePageAccessRuleSetCommandById(EntityManager em, Integer id) {
String jpql = "SELECT p FROM Page p WHERE p.pageId = :id";
TypedQuery<Page> query = em.createQuery(jpql, Page.class);
query.setParameter("id", id);
return query;
}
}
```
FILE: GetUpdatePageAccessRuleSetCommandById.jpql | JpqlQuery
```
SELECT p FROM Page p WHERE p.pageId = :id
```
FILE: GetUpdatePageCommandById.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetUpdatePageCommandById {
public static TypedQuery<Page> getUpdatePageCommandById(EntityManager em, Integer id) {
String jpql = "SELECT p FROM Page p WHERE p.pageId = :id";
TypedQuery<Page> query = em.createQuery(jpql, Page.class);
query.setParameter("id", id);
return query;
}
}
```
FILE: GetUpdatePageCommandById.jpql | JpqlQuery
```
SELECT p FROM Page p WHERE p.pageId = :id
```
FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetUpdatePageDirectoryAccessRuleSetCommandById {
public static TypedQuery<PageDirectory> getUpdatePageDirectoryAccessRuleSetCommandById(EntityManager em, Integer id) {
String jpql = "SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :id";
TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
query.setParameter("id", id);
return query;
}
}
```
FILE: GetUpdatePageDirectoryAccessRuleSetCommandById.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :id
```
FILE: GetUpdatePageDirectoryCommandById.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetUpdatePageDirectoryCommandById {
public static TypedQuery<PageDirectory> getUpdatePageDirectoryCommandById(EntityManager em, Integer id) {
String jpql = "SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :id";
TypedQuery<PageDirectory> query = em.createQuery(jpql, PageDirectory.class);
query.setParameter("id", id);
return query;
}
}
```
FILE: GetUpdatePageDirectoryCommandById.jpql | JpqlQuery
```
SELECT d FROM PageDirectory d WHERE d.pageDirectoryId = :id
```
FILE: GetUpdatePageDraftVersionCommandById.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetUpdatePageDraftVersionCommandById {
public static TypedQuery<PageVersion> getUpdatePageDraftVersionCommandById(EntityManager em, Integer id) {
String jpql = "SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :id AND v.workFlowStatusId = 1";
TypedQuery<PageVersion> query = em.createQuery(jpql, PageVersion.class);
query.setParameter("id", id);
return query;
}
}
```
FILE: GetUpdatePageDraftVersionCommandById.jpql | JpqlQuery
```
SELECT v FROM PageVersion v WHERE v.pageTemplate.isArchived = FALSE AND v.pageId = :id AND v.workFlowStatusId = 1
```
FILE: GetUpdatePageVersionBlockCommandById.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetUpdatePageVersionBlockCommandById {
public static TypedQuery<PageVersionBlock> getUpdatePageVersionBlockCommandById(EntityManager em, Integer id) {
String jpql = "SELECT b FROM PageVersionBlock b WHERE b.pageVersionBlockId = :id";
TypedQuery<PageVersionBlock> query = em.createQuery(jpql, PageVersionBlock.class);
query.setParameter("id", id);
return query;
}
}
```
FILE: GetUpdatePageVersionBlockCommandById.jpql | JpqlQuery
```
SELECT b FROM PageVersionBlock b WHERE b.pageVersionBlockId = :id
```
FILE: GetUpdateUserCommandById.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetUpdateUserCommandById {
public static TypedQuery<User> getUpdateUserCommandById(EntityManager em, Integer id) {
String jpql = "SELECT u FROM User u WHERE u.deletedDate IS NULL AND u.isSystemAccount = FALSE AND u.userId = :id";
TypedQuery<User> query = em.createQuery(jpql, User.class);
query.setParameter("id", id);
return query;
}
}
```
FILE: GetUpdateUserCommandById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.deletedDate IS NULL AND u.isSystemAccount = FALSE AND u.userId = :id
```
FILE: GetUserDetailsById.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetUserDetailsById {
public static TypedQuery<User> getUserDetailsById(EntityManager em, Integer userId) {
String jpql = "SELECT u FROM User u WHERE u.userId = :userId";
TypedQuery<User> query = em.createQuery(jpql, User.class);
query.setParameter("userId", userId);
return query;
}
}
```
FILE: GetUserDetailsById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.userId = :userId
```
FILE: GetUserMicroSummaryByEmail.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetUserMicroSummaryByEmail {
public static TypedQuery<User> getUserMicroSummaryByEmail(EntityManager em, String userAreaCode, String email) {
String jpql = "SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.email = :email";
TypedQuery<User> query = em.createQuery(jpql, User.class);
query.setParameter("userAreaCode", userAreaCode);
query.setParameter("email", email);
return query;
}
}
```
FILE: GetUserMicroSummaryByEmail.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.email = :email
```
FILE: GetUserMicroSummaryById.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetUserMicroSummaryById {
public static TypedQuery<User> getUserMicroSummaryById(EntityManager em, Integer userId) {
String jpql = "SELECT u FROM User u WHERE u.userId = :userId";
TypedQuery<User> query = em.createQuery(jpql, User.class);
query.setParameter("userId", userId);
return query;
}
}
```
FILE: GetUserMicroSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.userId = :userId
```
FILE: GetUserMicroSummaryByUsername.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetUserMicroSummaryByUsername {
public static TypedQuery<User> getUserMicroSummaryByUsername(EntityManager em, String userAreaCode, String uniqueUsername) {
String jpql = "SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.uniqueUsername = :uniqueUsername";
TypedQuery<User> query = em.createQuery(jpql, User.class);
query.setParameter("userAreaCode", userAreaCode);
query.setParameter("uniqueUsername", uniqueUsername);
return query;
}
}
```
FILE: GetUserMicroSummaryByUsername.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.userAreaCode = :userAreaCode AND u.uniqueUsername = :uniqueUsername
```
FILE: GetUserSummaryById.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
public class GetUserSummaryById {
public static TypedQuery<User> getUserSummaryById(EntityManager em, Integer userId) {
String jpql = "SELECT u FROM User u WHERE u.userId = :userId";
TypedQuery<User> query = em.createQuery(jpql, User.class);
query.setParameter("userId", userId);
return query;
}
}
```
FILE: GetUserSummaryById.jpql | JpqlQuery
```
SELECT u FROM User u WHERE u.userId = :userId
```
FILE: ValidateUserAccountVerificationByEmail.java | JavaQuery
```java
package Shop;
import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
public class ValidateUserAccountVerificationByEmail {
public static Query validateUserAccountVerificationByEmail(EntityManager em, Integer userId) {
String jpql = "SELECT u.email FROM User u WHERE u.userId = :userId";
Query query = em.createQuery(jpql);
query.setParameter("userId", userId);
return query;
}
}
```
FILE: ValidateUserAccountVerificationByEmail.jpql | JpqlQuery
```
SELECT u.email FROM User u WHERE u.userId = :userId
```
REPORT:
```json
{
  "model": "Claude Sonnet 4.5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The check tool was called three times; the last run compiled every file and the framework accepted the mapping (level 3 of 3, no errors). That run reported that no query is run for this task, so the row comparison was never exercised.",
    "Every table of the input is mapped, in the schema {{schema}}, with the exact column names of the DDL; no table is created, altered or dropped.",
    "Composite primary keys are mapped with @IdClass; the key classes (ImageAssetGroupItemId, ImageAssetTagId, PageDirectoryClosureId, PageGroupItemId, PagePublishStatusQueryId, PageTagId, RolePermissionId) are extra public classes, one per file, because EclipseLink requires an @Id for every entity.",
    "Where the input has both a scalar foreign key property and a navigation property for the same column, the scalar column is mapped read-only (insertable = false, updatable = false), or the navigation is read-only when the column is part of the primary key; EclipseLink forbids two writable mappings for one column.",
    "datetime2 is mapped to java.time.LocalDateTime, binary(32) to byte[], bit to Boolean, int to Integer, bigint to Long, smallint to Short, char/nvarchar to String without a length restriction.",
    "Eager loading (Include/ThenInclude) has no JPQL equivalent, so those queries are plain selects of the root entity; the returned rows are the same.",
    "FirstOrDefault/SingleOrDefault/First semantics are not expressible in JPQL; the translated query returns all matching rows in the same order.",
    "WorkFlowStatus.Draft is assumed to have the value 1 (used as a filter in GetUpdatePageDraftVersionCommandById), and the orderings 'draft first, then published, then CreateDate descending' are expressed as ORDER BY workFlowStatusId ASC, createDate DESC, assuming the draft, published and archived status ids increase in that order.",
    "PublishStatusQuery.Latest is assumed to have the value 1 (used in GetPageSummariesByIdRange).",
    "The queries whose Entity Framework code is commented out or incomplete in the input were not translated: GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync, the non-specific-version branches of GetPageRenderDetailsByIdQueryHandler and GetPageRenderSummaryByIdQueryHandler, GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync and the commented page count in GetPageTemplateDetailsByIdQueryHandler.",
    "Query files and methods are named after the query handler they come from; where a handler contains two database queries it produces two query files (the second suffixed Inherited, Blocks or SpecificVersion).",
    "CofoundryDbContext.cs, the *Map.cs configuration files and the non-database parts of the handlers (permission lists, mappers, caching, logging) have no EclipseLink counterpart and are represented by the annotations of the entity classes."
  ]
}
```