FILE: EmailDomain.java | JavaEntity
```java
package Shop;

public class EmailDomain {
    private Integer emailDomainId;
    private String name;
    private byte[] nameHash;
    private java.time.LocalDateTime createDate;
    private java.util.List<User> users;

    public Integer getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public byte[] getNameHash() { return nameHash; }
    public void setNameHash(byte[] nameHash) { this.nameHash = nameHash; }
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public java.util.List<User> getUsers() { return users; }
    public void setUsers(java.util.List<User> users) { this.users = users; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

public class ImageAsset {
    private Integer imageAssetId;
    private String fileName;
    private String fileNameOnDisk;
    private String fileExtension;
    private String verificationToken;
    private Integer widthInPixels;
    private Integer heightInPixels;
    private Integer defaultAnchorLocation;
    private String title;
    private Long fileSizeInBytes;
    private java.time.LocalDateTime fileUpdateDate;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
    private User creator;
    private java.time.LocalDateTime updateDate;
    private Integer updaterId;
    private User updater;
    private java.util.List<ImageAssetGroupItem> imageAssetGroupItems;
    private java.util.List<ImageAssetTag> imageAssetTags;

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
    public java.time.LocalDateTime getFileUpdateDate() { return fileUpdateDate; }
    public void setFileUpdateDate(java.time.LocalDateTime fileUpdateDate) { this.fileUpdateDate = fileUpdateDate; }
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public java.time.LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(java.time.LocalDateTime updateDate) { this.updateDate = updateDate; }
    public Integer getUpdaterId() { return updaterId; }
    public void setUpdaterId(Integer updaterId) { this.updaterId = updaterId; }
    public User getUpdater() { return updater; }
    public void setUpdater(User updater) { this.updater = updater; }
    public java.util.List<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
    public void setImageAssetGroupItems(java.util.List<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }
    public java.util.List<ImageAssetTag> getImageAssetTags() { return imageAssetTags; }
    public void setImageAssetTags(java.util.List<ImageAssetTag> imageAssetTags) { this.imageAssetTags = imageAssetTags; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

public class ImageAssetGroup {
    private Integer imageAssetGroupId;
    private String groupName;
    private Integer parentImageAssetGroupId;
    private ImageAssetGroup parentImageAssetGroup;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
    private User creator;
    private java.util.List<ImageAssetGroupItem> imageAssetGroupItems;
    private java.util.List<ImageAssetGroup> childImageAssetGroups;

    public Integer getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(Integer imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentImageAssetGroupId() { return parentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { this.parentImageAssetGroupId = parentImageAssetGroupId; }
    public ImageAssetGroup getParentImageAssetGroup() { return parentImageAssetGroup; }
    public void setParentImageAssetGroup(ImageAssetGroup parentImageAssetGroup) { this.parentImageAssetGroup = parentImageAssetGroup; }
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public java.util.List<ImageAssetGroupItem> getImageAssetGroupItems() { return imageAssetGroupItems; }
    public void setImageAssetGroupItems(java.util.List<ImageAssetGroupItem> imageAssetGroupItems) { this.imageAssetGroupItems = imageAssetGroupItems; }
    public java.util.List<ImageAssetGroup> getChildImageAssetGroups() { return childImageAssetGroups; }
    public void setChildImageAssetGroups(java.util.List<ImageAssetGroup> childImageAssetGroups) { this.childImageAssetGroups = childImageAssetGroups; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

public class ImageAssetGroupItem {
    private Integer imageAssetId;
    private ImageAsset imageAsset;
    private Integer imageAssetGroupId;
    private ImageAssetGroup imageAssetGroup;
    private Integer ordering;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
    private User creator;

    public Integer getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
    public Integer getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(Integer imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public ImageAssetGroup getImageAssetGroup() { return imageAssetGroup; }
    public void setImageAssetGroup(ImageAssetGroup imageAssetGroup) { this.imageAssetGroup = imageAssetGroup; }
    public Integer getOrdering() { return ordering; }
    public void setOrdering(Integer ordering) { this.ordering = ordering; }
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

public class ImageAssetTag {
    private Integer imageAssetId;
    private ImageAsset imageAsset;
    private Integer tagId;
    private Tag tag;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
    private User creator;

    public Integer getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(Integer imageAssetId) { this.imageAssetId = imageAssetId; }
    public ImageAsset getImageAsset() { return imageAsset; }
    public void setImageAsset(ImageAsset imageAsset) { this.imageAsset = imageAsset; }
    public Integer getTagId() { return tagId; }
    public void setTagId(Integer tagId) { this.tagId = tagId; }
    public Tag getTag() { return tag; }
    public void setTag(Tag tag) { this.tag = tag; }
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

public class Locale {
    private Integer localeId;
    private Integer parentLocaleId;
    private Locale parentLocale;
    private String ietfLanguageTag;
    private String localeName;
    private Boolean isActive;
    private java.util.List<Locale> childLocales;

    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    public Integer getParentLocaleId() { return parentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }
    public Locale getParentLocale() { return parentLocale; }
    public void setParentLocale(Locale parentLocale) { this.parentLocale = parentLocale; }
    public String getIETFLanguageTag() { return ietfLanguageTag; }
    public void setIETFLanguageTag(String ietfLanguageTag) { this.ietfLanguageTag = ietfLanguageTag; }
    public String getLocaleName() { return localeName; }
    public void setLocaleName(String localeName) { this.localeName = localeName; }
    public Boolean getIsActive() { return isActive; }
    public void setIsActive(Boolean isActive) { this.isActive = isActive; }
    public java.util.List<Locale> getChildLocales() { return childLocales; }
    public void setChildLocales(java.util.List<Locale> childLocales) { this.childLocales = childLocales; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

public class Page {
    private Integer pageId;
    private Integer pageDirectoryId;
    private PageDirectory pageDirectory;
    private Integer localeId;
    private Locale locale;
    private String urlPath;
    private Integer pageTypeId;
    private String customEntityDefinitionCode;
    private String publishStatusCode;
    private java.time.LocalDateTime publishDate;
    private java.time.LocalDateTime lastPublishDate;
    private Integer accessRuleViolationActionId;
    private String userAreaCodeForSignInRedirect;
    private UserArea userAreaForSignInRedirect;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
    private User creator;
    private java.util.List<PageGroupItem> pageGroupItems;
    private java.util.List<PageTag> pageTags;
    private java.util.List<PageVersion> pageVersions;
    private java.util.List<PagePublishStatusQuery> pagePublishStatusQueries;
    private java.util.List<PageAccessRule> accessRules;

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
    public java.time.LocalDateTime getPublishDate() { return publishDate; }
    public void setPublishDate(java.time.LocalDateTime publishDate) { this.publishDate = publishDate; }
    public java.time.LocalDateTime getLastPublishDate() { return lastPublishDate; }
    public void setLastPublishDate(java.time.LocalDateTime lastPublishDate) { this.lastPublishDate = lastPublishDate; }
    public Integer getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(Integer accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public UserArea getUserAreaForSignInRedirect() { return userAreaForSignInRedirect; }
    public void setUserAreaForSignInRedirect(UserArea userAreaForSignInRedirect) { this.userAreaForSignInRedirect = userAreaForSignInRedirect; }
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public java.util.List<PageGroupItem> getPageGroupItems() { return pageGroupItems; }
    public void setPageGroupItems(java.util.List<PageGroupItem> pageGroupItems) { this.pageGroupItems = pageGroupItems; }
    public java.util.List<PageTag> getPageTags() { return pageTags; }
    public void setPageTags(java.util.List<PageTag> pageTags) { this.pageTags = pageTags; }
    public java.util.List<PageVersion> getPageVersions() { return pageVersions; }
    public void setPageVersions(java.util.List<PageVersion> pageVersions) { this.pageVersions = pageVersions; }
    public java.util.List<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; }
    public void setPagePublishStatusQueries(java.util.List<PagePublishStatusQuery> pagePublishStatusQueries) { this.pagePublishStatusQueries = pagePublishStatusQueries; }
    public java.util.List<PageAccessRule> getAccessRules() { return accessRules; }
    public void setAccessRules(java.util.List<PageAccessRule> accessRules) { this.accessRules = accessRules; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

public class PageAccessRule {
    private Integer pageAccessRuleId;
    private Integer pageId;
    private Page page;
    private String userAreaCode;
    private UserArea userArea;
    private Integer roleId;
    private Role role;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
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
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

public class PageBlockType {
    private Integer pageBlockTypeId;
    private String name;
    private String description;
    private String fileName;
    private Boolean isArchived;
    private java.time.LocalDateTime createDate;
    private java.time.LocalDateTime updateDate;
    private java.util.List<PageBlockTypeTemplate> pageBlockTemplates;
    private java.util.List<PageVersionBlock> pageVersionBlocks;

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
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public java.time.LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(java.time.LocalDateTime updateDate) { this.updateDate = updateDate; }
    public java.util.List<PageBlockTypeTemplate> getPageBlockTemplates() { return pageBlockTemplates; }
    public void setPageBlockTemplates(java.util.List<PageBlockTypeTemplate> pageBlockTemplates) { this.pageBlockTemplates = pageBlockTemplates; }
    public java.util.List<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(java.util.List<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

public class PageBlockTypeTemplate {
    private Integer pageBlockTypeTemplateId;
    private Integer pageBlockTypeId;
    private PageBlockType pageBlockType;
    private String name;
    private String description;
    private String fileName;
    private java.time.LocalDateTime createDate;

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
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

public class PageDirectory {
    private Integer pageDirectoryId;
    private Integer parentPageDirectoryId;
    private PageDirectory parentPageDirectory;
    private String name;
    private String urlPath;
    private Integer accessRuleViolationActionId;
    private String userAreaCodeForSignInRedirect;
    private UserArea userAreaForSignInRedirect;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
    private User creator;
    private java.util.List<Page> pages;
    private java.util.List<PageDirectory> childPageDirectories;
    private java.util.List<PageDirectoryLocale> pageDirectoryLocales;
    private java.util.List<PageDirectoryAccessRule> accessRules;
    private java.util.List<PageDirectoryClosure> ancestorPageDirectories;
    private java.util.List<PageDirectoryClosure> descendantPageDirectories;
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
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public java.util.List<Page> getPages() { return pages; }
    public void setPages(java.util.List<Page> pages) { this.pages = pages; }
    public java.util.List<PageDirectory> getChildPageDirectories() { return childPageDirectories; }
    public void setChildPageDirectories(java.util.List<PageDirectory> childPageDirectories) { this.childPageDirectories = childPageDirectories; }
    public java.util.List<PageDirectoryLocale> getPageDirectoryLocales() { return pageDirectoryLocales; }
    public void setPageDirectoryLocales(java.util.List<PageDirectoryLocale> pageDirectoryLocales) { this.pageDirectoryLocales = pageDirectoryLocales; }
    public java.util.List<PageDirectoryAccessRule> getAccessRules() { return accessRules; }
    public void setAccessRules(java.util.List<PageDirectoryAccessRule> accessRules) { this.accessRules = accessRules; }
    public java.util.List<PageDirectoryClosure> getAncestorPageDirectories() { return ancestorPageDirectories; }
    public void setAncestorPageDirectories(java.util.List<PageDirectoryClosure> ancestorPageDirectories) { this.ancestorPageDirectories = ancestorPageDirectories; }
    public java.util.List<PageDirectoryClosure> getDescendantPageDirectories() { return descendantPageDirectories; }
    public void setDescendantPageDirectories(java.util.List<PageDirectoryClosure> descendantPageDirectories) { this.descendantPageDirectories = descendantPageDirectories; }
    public PageDirectoryPath getPageDirectoryPath() { return pageDirectoryPath; }
    public void setPageDirectoryPath(PageDirectoryPath pageDirectoryPath) { this.pageDirectoryPath = pageDirectoryPath; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

public class PageDirectoryAccessRule {
    private Integer pageDirectoryAccessRuleId;
    private Integer pageDirectoryId;
    private PageDirectory pageDirectory;
    private String userAreaCode;
    private UserArea userArea;
    private Integer roleId;
    private Role role;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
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
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

public class PageDirectoryClosure {
    private Integer ancestorPageDirectoryId;
    private PageDirectory ancestorPageDirectory;
    private Integer descendantPageDirectoryId;
    private PageDirectory descendantPageDirectory;
    private Integer distance;

    public Integer getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(Integer ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public PageDirectory getAncestorPageDirectory() { return ancestorPageDirectory; }
    public void setAncestorPageDirectory(PageDirectory ancestorPageDirectory) { this.ancestorPageDirectory = ancestorPageDirectory; }
    public Integer getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(Integer descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    public PageDirectory getDescendantPageDirectory() { return descendantPageDirectory; }
    public void setDescendantPageDirectory(PageDirectory descendantPageDirectory) { this.descendantPageDirectory = descendantPageDirectory; }
    public Integer getDistance() { return distance; }
    public void setDistance(Integer distance) { this.distance = distance; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

public class PageDirectoryLocale {
    private Integer pageDirectoryLocaleId;
    private Integer pageDirectoryId;
    private PageDirectory pageDirectory;
    private Integer localeId;
    private Locale locale;
    private String urlPath;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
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
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

public class PageDirectoryPath {
    private Integer pageDirectoryId;
    private PageDirectory pageDirectory;
    private Integer depth;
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

public class PageGroup {
    private Integer pageGroupId;
    private String groupName;
    private Integer parentGroupId;
    private PageGroup parentPageGroup;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
    private User creator;
    private java.util.List<PageGroupItem> pageGroupItems;
    private java.util.List<PageGroup> childPageGroups;

    public Integer getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(Integer pageGroupId) { this.pageGroupId = pageGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentGroupId() { return parentGroupId; }
    public void setParentGroupId(Integer parentGroupId) { this.parentGroupId = parentGroupId; }
    public PageGroup getParentPageGroup() { return parentPageGroup; }
    public void setParentPageGroup(PageGroup parentPageGroup) { this.parentPageGroup = parentPageGroup; }
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public java.util.List<PageGroupItem> getPageGroupItems() { return pageGroupItems; }
    public void setPageGroupItems(java.util.List<PageGroupItem> pageGroupItems) { this.pageGroupItems = pageGroupItems; }
    public java.util.List<PageGroup> getChildPageGroups() { return childPageGroups; }
    public void setChildPageGroups(java.util.List<PageGroup> childPageGroups) { this.childPageGroups = childPageGroups; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

public class PageGroupItem {
    private Integer pageId;
    private Page page;
    private Integer pageGroupId;
    private PageGroup pageGroup;
    private Integer ordering;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
    private User creator;

    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public Integer getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(Integer pageGroupId) { this.pageGroupId = pageGroupId; }
    public PageGroup getPageGroup() { return pageGroup; }
    public void setPageGroup(PageGroup pageGroup) { this.pageGroup = pageGroup; }
    public Integer getOrdering() { return ordering; }
    public void setOrdering(Integer ordering) { this.ordering = ordering; }
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

public class PageTag {
    private Integer pageId;
    private Page page;
    private Integer tagId;
    private Tag tag;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
    private User creator;

    public Integer getPageId() { return pageId; }
    public void setPageId(Integer pageId) { this.pageId = pageId; }
    public Page getPage() { return page; }
    public void setPage(Page page) { this.page = page; }
    public Integer getTagId() { return tagId; }
    public void setTagId(Integer tagId) { this.tagId = tagId; }
    public Tag getTag() { return tag; }
    public void setTag(Tag tag) { this.tag = tag; }
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

public class PageTemplate {
    private Integer pageTemplateId;
    private Integer pageTypeId;
    private String fileName;
    private String fullPath;
    private String name;
    private String description;
    private String customEntityDefinitionCode;
    private String customEntityModelType;
    private Boolean isArchived;
    private java.time.LocalDateTime createDate;
    private java.time.LocalDateTime updateDate;
    private java.util.List<PageTemplateRegion> pageTemplateRegions;
    private java.util.List<PageVersion> pageVersions;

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
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public java.time.LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(java.time.LocalDateTime updateDate) { this.updateDate = updateDate; }
    public java.util.List<PageTemplateRegion> getPageTemplateRegions() { return pageTemplateRegions; }
    public void setPageTemplateRegions(java.util.List<PageTemplateRegion> pageTemplateRegions) { this.pageTemplateRegions = pageTemplateRegions; }
    public java.util.List<PageVersion> getPageVersions() { return pageVersions; }
    public void setPageVersions(java.util.List<PageVersion> pageVersions) { this.pageVersions = pageVersions; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

public class PageTemplateRegion {
    private Integer pageTemplateRegionId;
    private Integer pageTemplateId;
    private PageTemplate pageTemplate;
    private String name;
    private Boolean isCustomEntityRegion;
    private java.time.LocalDateTime createDate;
    private java.time.LocalDateTime updateDate;
    private java.util.List<PageVersionBlock> pageVersionBlocks;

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
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public java.time.LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(java.time.LocalDateTime updateDate) { this.updateDate = updateDate; }
    public java.util.List<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(java.util.List<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

public class PageVersion {
    private Integer pageVersionId;
    private Integer pageId;
    private Page page;
    private Integer pageTemplateId;
    private PageTemplate pageTemplate;
    private Integer displayVersion;
    private String title;
    private String metaDescription;
    private Integer workFlowStatusId;
    private Boolean excludeFromSitemap;
    private String openGraphTitle;
    private String openGraphDescription;
    private Integer openGraphImageId;
    private ImageAsset openGraphImageAsset;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
    private User creator;
    private java.util.List<PagePublishStatusQuery> pagePublishStatusQueries;
    private java.util.List<PageVersionBlock> pageVersionBlocks;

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
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public java.util.List<PagePublishStatusQuery> getPagePublishStatusQueries() { return pagePublishStatusQueries; }
    public void setPagePublishStatusQueries(java.util.List<PagePublishStatusQuery> pagePublishStatusQueries) { this.pagePublishStatusQueries = pagePublishStatusQueries; }
    public java.util.List<PageVersionBlock> getPageVersionBlocks() { return pageVersionBlocks; }
    public void setPageVersionBlocks(java.util.List<PageVersionBlock> pageVersionBlocks) { this.pageVersionBlocks = pageVersionBlocks; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

public class PageVersionBlock {
    private Integer pageVersionBlockId;
    private Integer pageVersionId;
    private PageVersion pageVersion;
    private Integer pageTemplateRegionId;
    private PageTemplateRegion pageTemplateRegion;
    private Integer pageBlockTypeId;
    private PageBlockType pageBlockType;
    private String serializedData;
    private Integer ordering;
    private Integer pageBlockTypeTemplateId;
    private PageBlockTypeTemplate pageBlockTypeTemplate;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
    private User creator;
    private java.time.LocalDateTime updateDate;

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
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
    public java.time.LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(java.time.LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

public class PagePublishStatusQuery {
    private Integer pageId;
    private Short publishStatusQueryId;
    private Integer pageVersionId;
    private Page page;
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

FILE: Permission.java | JavaEntity
```java
package Shop;

public class Permission {
    private Integer permissionId;
    private String entityDefinitionCode;
    private String permissionCode;
    private java.util.List<RolePermission> rolePermissions;

    public Integer getPermissionId() { return permissionId; }
    public void setPermissionId(Integer permissionId) { this.permissionId = permissionId; }
    public String getEntityDefinitionCode() { return entityDefinitionCode; }
    public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }
    public String getPermissionCode() { return permissionCode; }
    public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }
    public java.util.List<RolePermission> getRolePermissions() { return rolePermissions; }
    public void setRolePermissions(java.util.List<RolePermission> rolePermissions) { this.rolePermissions = rolePermissions; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

public class Role {
    private Integer roleId;
    private String title;
    private String roleCode;
    private String userAreaCode;
    private UserArea userArea;
    private java.util.List<RolePermission> rolePermissions;
    private java.util.List<PageAccessRule> pageAccessRules;
    private java.util.List<PageDirectoryAccessRule> pageDirectoryAccessRules;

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
    public java.util.List<RolePermission> getRolePermissions() { return rolePermissions; }
    public void setRolePermissions(java.util.List<RolePermission> rolePermissions) { this.rolePermissions = rolePermissions; }
    public java.util.List<PageAccessRule> getPageAccessRules() { return pageAccessRules; }
    public void setPageAccessRules(java.util.List<PageAccessRule> pageAccessRules) { this.pageAccessRules = pageAccessRules; }
    public java.util.List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return pageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(java.util.List<PageDirectoryAccessRule> pageDirectoryAccessRules) { this.pageDirectoryAccessRules = pageDirectoryAccessRules; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

public class RolePermission {
    private Integer roleId;
    private Role role;
    private Integer permissionId;
    private Permission permission;

    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public Role getRole() { return role; }
    public void setRole(Role role) { this.role = role; }
    public Integer getPermissionId() { return permissionId; }
    public void setPermissionId(Integer permissionId) { this.permissionId = permissionId; }
    public Permission getPermission() { return permission; }
    public void setPermission(Permission permission) { this.permission = permission; }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

public class Tag {
    private Integer tagId;
    private String tagText;
    private java.time.LocalDateTime createDate;

    public Integer getTagId() { return tagId; }
    public void setTagId(Integer tagId) { this.tagId = tagId; }
    public String getTagText() { return tagText; }
    public void setTagText(String tagText) { this.tagText = tagText; }
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

public class User {
    private Integer userId;
    private String firstName;
    private String lastName;
    private String displayName;
    private String email;
    private String uniqueEmail;
    private String username;
    private String uniqueUsername;
    private Integer emailDomainId;
    private EmailDomain emailDomain;
    private String password;
    private Integer passwordHashVersion;
    private String securityStamp;
    private java.time.LocalDateTime deletedDate;
    private java.time.LocalDateTime deactivatedDate;
    private java.time.LocalDateTime lastPasswordChangeDate;
    private java.time.LocalDateTime lastSignInDate;
    private java.time.LocalDateTime previousSignInDate;
    private Boolean requirePasswordChange;
    private Integer roleId;
    private Role role;
    private String userAreaCode;
    private UserArea userArea;
    private Boolean isSystemAccount;
    private java.time.LocalDateTime accountVerifiedDate;
    private java.time.LocalDateTime createDate;
    private Integer creatorId;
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
    public java.time.LocalDateTime getDeletedDate() { return deletedDate; }
    public void setDeletedDate(java.time.LocalDateTime deletedDate) { this.deletedDate = deletedDate; }
    public java.time.LocalDateTime getDeactivatedDate() { return deactivatedDate; }
    public void setDeactivatedDate(java.time.LocalDateTime deactivatedDate) { this.deactivatedDate = deactivatedDate; }
    public java.time.LocalDateTime getLastPasswordChangeDate() { return lastPasswordChangeDate; }
    public void setLastPasswordChangeDate(java.time.LocalDateTime lastPasswordChangeDate) { this.lastPasswordChangeDate = lastPasswordChangeDate; }
    public java.time.LocalDateTime getLastSignInDate() { return lastSignInDate; }
    public void setLastSignInDate(java.time.LocalDateTime lastSignInDate) { this.lastSignInDate = lastSignInDate; }
    public java.time.LocalDateTime getPreviousSignInDate() { return previousSignInDate; }
    public void setPreviousSignInDate(java.time.LocalDateTime previousSignInDate) { this.previousSignInDate = previousSignInDate; }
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
    public java.time.LocalDateTime getAccountVerifiedDate() { return accountVerifiedDate; }
    public void setAccountVerifiedDate(java.time.LocalDateTime accountVerifiedDate) { this.accountVerifiedDate = accountVerifiedDate; }
    public java.time.LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(java.time.LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
    public User getCreator() { return creator; }
    public void setCreator(User creator) { this.creator = creator; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

public class UserArea {
    private String userAreaCode;
    private String name;
    private java.util.List<User> users;
    private java.util.List<PageAccessRule> pageAccessRules;
    private java.util.List<PageDirectoryAccessRule> pageDirectoryAccessRules;

    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public java.util.List<User> getUsers() { return users; }
    public void setUsers(java.util.List<User> users) { this.users = users; }
    public java.util.List<PageAccessRule> getPageAccessRules() { return pageAccessRules; }
    public void setPageAccessRules(java.util.List<PageAccessRule> pageAccessRules) { this.pageAccessRules = pageAccessRules; }
    public java.util.List<PageDirectoryAccessRule> getPageDirectoryAccessRules() { return pageDirectoryAccessRules; }
    public void setPageDirectoryAccessRules(java.util.List<PageDirectoryAccessRule> pageDirectoryAccessRules) { this.pageDirectoryAccessRules = pageDirectoryAccessRules; }
}
```

FILE: AuthenticateUserCredentialsQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsQuery {
    List<User> GetUserAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: AuthenticateUserCredentialsQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AuthenticateUserCredentialsQuery">
    <select id="GetUserAsync" resultType="Shop.User">
        SELECT u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail, u.Username, u.UniqueUsername,
               u.EmailDomainId, u.Password, u.PasswordHashVersion, u.SecurityStamp, u.DeletedDate, u.DeactivatedDate,
               u.LastPasswordChangeDate, u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
               u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId
        FROM [{{schema}}].[User] u
        WHERE u.UserAreaCode = #{userAreaCode}
        AND u.IsSystemAccount = 0
        AND u.DeletedDate IS NULL
        AND u.DeactivatedDate IS NULL
        AND u.UniqueUsername = #{uniqueUsername}
    </select>
</mapper>
```

FILE: GetAllActiveLocalesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllActiveLocalesQuery {
    List<Locale> GetAllLocales();
}
```

FILE: GetAllActiveLocalesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocalesQuery">
    <select id="GetAllLocales" resultType="Shop.Locale">
        SELECT l.LocaleId, l.ParentLocaleId, l.IETFLanguageTag, l.LocaleName, l.IsActive
        FROM [{{schema}}].[Locale] l
        WHERE l.IsActive = 1
        ORDER BY l.LocaleName
    </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummariesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageBlockTypeSummariesQuery {
    List<PageBlockType> Query();
}
```

FILE: GetAllPageBlockTypeSummariesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypeSummariesQuery">
    <select id="Query" resultType="Shop.PageBlockType">
        SELECT p.PageBlockTypeId, p.Name, p.Description, p.FileName, p.IsArchived, p.CreateDate, p.UpdateDate
        FROM [{{schema}}].[PageBlockType] p
        WHERE p.IsArchived = 0
        ORDER BY p.Name
    </select>
</mapper>
```

FILE: GetAllPageDirectoryRoutesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageDirectoryRoutesQuery {
    List<PageDirectory> ExecuteAsync();
}
```

FILE: GetAllPageDirectoryRoutesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageDirectoryRoutesQuery">
    <select id="ExecuteAsync" resultType="Shop.PageDirectory">
        SELECT d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId,
               d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId
        FROM [{{schema}}].[PageDirectory] d
    </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummariesQuery {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetAllPageGroupMicroSummariesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummariesQuery">
    <select id="ExecuteAsync" resultType="map">
        SELECT g.GroupName AS Name, g.PageGroupId AS PageGroupId, g.ParentPageGroupId AS ParentGroupId
        FROM [{{schema}}].[PageGroup] g
        ORDER BY g.GroupName
    </select>
</mapper>
```

FILE: GetAllPageGroupSummariesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupSummariesQuery {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetAllPageGroupSummariesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupSummariesQuery">
    <select id="ExecuteAsync" resultType="map">
        SELECT g.PageGroupId, g.GroupName, g.ParentPageGroupId, g.CreateDate, g.CreatorId,
               (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] pg0 WHERE pg0.PageGroupId = g.PageGroupId) AS NumPages
        FROM [{{schema}}].[PageGroup] g
        ORDER BY g.GroupName
    </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummariesQuery.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageTemplateMicroSummariesQuery {
    List<PageTemplate> ExecuteAsync();
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplateMicroSummariesQuery">
    <select id="ExecuteAsync" resultType="Shop.PageTemplate">
        SELECT t.PageTemplateId, t.PageTypeId, t.FileName, t.FullPath, t.Name, t.Description,
               t.CustomEntityDefinitionCode, t.CustomEntityModelType, t.IsArchived, t.CreateDate, t.UpdateDate
        FROM [{{schema}}].[PageTemplate] t
        WHERE t.IsArchived = 0
        ORDER BY t.FileName
    </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQuery {
    List<Page> ExecuteAsync(@Param("pageId") Integer pageId);
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageIdQuery">
    <select id="ExecuteAsync" resultType="Shop.Page">
        SELECT p.PageId, p.PageDirectoryId, p.LocaleId, p.UrlPath, p.PageTypeId, p.CustomEntityDefinitionCode,
               p.PublishStatusCode, p.PublishDate, p.LastPublishDate, p.AccessRuleViolationActionId,
               p.UserAreaCodeForSignInRedirect, p.CreateDate, p.CreatorId
        FROM [{{schema}}].[Page] p
        WHERE p.PageId = #{pageId}
    </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules {
    List<PageDirectoryClosure> MapInheritedRules(@Param("pageDirectoryId") Integer pageDirectoryId);
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules">
    <select id="MapInheritedRules" resultType="Shop.PageDirectoryClosure">
        SELECT c.AncestorPageDirectoryId, c.DescendantPageDirectoryId, c.Distance
        FROM [{{schema}}].[PageDirectoryClosure] c
        WHERE c.DescendantPageDirectoryId = #{pageDirectoryId}
        AND EXISTS (
            SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r
            WHERE r.PageDirectoryId = c.AncestorPageDirectoryId
        )
        ORDER BY c.Distance DESC
    </select>
</mapper>
```

FILE: GetPageDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDetailsByIdQuery {
    List<PageVersion> GetPageVersionByIdAsync(@Param("id") Integer id);
}
```

FILE: GetPageDetailsByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDetailsByIdQuery">
    <select id="GetPageVersionByIdAsync" resultType="Shop.PageVersion">
        SELECT v.PageVersionId, v.PageId, v.PageTemplateId, v.DisplayVersion, v.Title, v.MetaDescription,
               v.WorkFlowStatusId, v.ExcludeFromSitemap, v.OpenGraphTitle, v.OpenGraphDescription,
               v.OpenGraphImageId, v.CreateDate, v.CreatorId
        FROM [{{schema}}].[PageVersion] v
        INNER JOIN [{{schema}}].[PageTemplate] pt ON pt.PageTemplateId = v.PageTemplateId
        WHERE pt.IsArchived = 0
        AND v.PageId = #{id}
        ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                 CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                 v.CreateDate DESC
    </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQuery {
    List<PageDirectory> ExecuteAsync(@Param("pageDirectoryId") Integer pageDirectoryId);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryIdQuery">
    <select id="ExecuteAsync" resultType="Shop.PageDirectory">
        SELECT d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId,
               d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId
        FROM [{{schema}}].[PageDirectory] d
        WHERE d.PageDirectoryId = #{pageDirectoryId}
    </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules {
    List<PageDirectoryClosure> MapInheritedRules(@Param("pageDirectoryId") Integer pageDirectoryId);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryIdQuery_MapInheritedRules">
    <select id="MapInheritedRules" resultType="Shop.PageDirectoryClosure">
        SELECT c.AncestorPageDirectoryId, c.DescendantPageDirectoryId, c.Distance
        FROM [{{schema}}].[PageDirectoryClosure] c
        WHERE c.DescendantPageDirectoryId = #{pageDirectoryId}
        AND c.AncestorPageDirectoryId != c.DescendantPageDirectoryId
        AND EXISTS (
            SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r
            WHERE r.PageDirectoryId = c.AncestorPageDirectoryId
        )
        ORDER BY c.Distance DESC
    </select>
</mapper>
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryEntityMicroSummariesByIdRangeQuery {
    List<Map<String, Object>> ExecuteAsync(@Param("pageDirectoryIds") List<Integer> pageDirectoryIds);
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryEntityMicroSummariesByIdRangeQuery">
    <select id="ExecuteAsync" resultType="map">
        SELECT d.PageDirectoryId AS RootEntityId, COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
        FROM [{{schema}}].[PageDirectory] d
        WHERE d.PageDirectoryId IN
        <foreach item="item" collection="pageDirectoryIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: GetPageDirectoryTreeQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTreeQuery {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetPageDirectoryTreeQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryTreeQuery">
    <select id="ExecuteAsync" resultType="map">
        SELECT d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId,
               d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId,
               (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
        FROM [{{schema}}].[PageDirectory] d
    </select>
</mapper>
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionIdQuery {
    List<PageVersionBlock> GetPageVersionBlocksAsync(@Param("pageVersionId") Integer pageVersionId);
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRegionDetailsByPageVersionIdQuery">
    <select id="GetPageVersionBlocksAsync" resultType="Shop.PageVersionBlock">
        SELECT b.PageVersionBlockId, b.PageVersionId, b.PageTemplateRegionId, b.PageBlockTypeId, b.SerializedData,
               b.Ordering, b.PageBlockTypeTemplateId, b.CreateDate, b.CreatorId, b.UpdateDate
        FROM [{{schema}}].[PageVersionBlock] b
        INNER JOIN [{{schema}}].[PageBlockType] pbt ON pbt.PageBlockTypeId = b.PageBlockTypeId
        WHERE pbt.IsArchived = 0
        AND b.PageVersionId = #{pageVersionId}
    </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdQuery_QueryPageAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQuery_QueryPageAsync {
    List<PageVersion> QueryPageAsync(@Param("pageId") Integer pageId, @Param("pageVersionId") Integer pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQuery_QueryPageAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdQuery_QueryPageAsync">
    <select id="QueryPageAsync" resultType="Shop.PageVersion">
        SELECT v.PageVersionId, v.PageId, v.PageTemplateId, v.DisplayVersion, v.Title, v.MetaDescription,
               v.WorkFlowStatusId, v.ExcludeFromSitemap, v.OpenGraphTitle, v.OpenGraphDescription,
               v.OpenGraphImageId, v.CreateDate, v.CreatorId
        FROM [{{schema}}].[PageVersion] v
        INNER JOIN [{{schema}}].[PageTemplate] pt ON pt.PageTemplateId = v.PageTemplateId
        WHERE pt.IsArchived = 0
        AND v.PageId = #{pageId}
        AND v.PageVersionId = #{pageVersionId}
    </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdQuery_GetPageBlocksAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdQuery_GetPageBlocksAsync {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("pageVersionId") Integer pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdQuery_GetPageBlocksAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdQuery_GetPageBlocksAsync">
    <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
        SELECT b.PageVersionBlockId, b.PageVersionId, b.PageTemplateRegionId, b.PageBlockTypeId, b.SerializedData,
               b.Ordering, b.PageBlockTypeTemplateId, b.CreateDate, b.CreatorId, b.UpdateDate
        FROM [{{schema}}].[PageVersionBlock] b
        INNER JOIN [{{schema}}].[PageBlockType] pbt ON pbt.PageBlockTypeId = b.PageBlockTypeId
        WHERE pbt.IsArchived = 0
        AND b.PageVersionId = #{pageVersionId}
    </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdRangeQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRangeQuery {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("versionIds") List<Integer> versionIds);
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdRangeQuery">
    <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
        SELECT b.PageVersionBlockId, b.PageVersionId, b.PageTemplateRegionId, b.PageBlockTypeId, b.SerializedData,
               b.Ordering, b.PageBlockTypeTemplateId, b.CreateDate, b.CreatorId, b.UpdateDate
        FROM [{{schema}}].[PageVersionBlock] b
        INNER JOIN [{{schema}}].[PageBlockType] pbt ON pbt.PageBlockTypeId = b.PageBlockTypeId
        WHERE pbt.IsArchived = 0
        AND b.PageVersionId IN
        <foreach item="item" collection="versionIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: GetPageRenderSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderSummaryByIdQuery {
    List<PageVersion> QueryPageAsync(@Param("pageId") Integer pageId, @Param("pageVersionId") Integer pageVersionId);
}
```

FILE: GetPageRenderSummaryByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderSummaryByIdQuery">
    <select id="QueryPageAsync" resultType="Shop.PageVersion">
        SELECT v.PageVersionId, v.PageId, v.PageTemplateId, v.DisplayVersion, v.Title, v.MetaDescription,
               v.WorkFlowStatusId, v.ExcludeFromSitemap, v.OpenGraphTitle, v.OpenGraphDescription,
               v.OpenGraphImageId, v.CreateDate, v.CreatorId
        FROM [{{schema}}].[PageVersion] v
        INNER JOIN [{{schema}}].[PageTemplate] pt ON pt.PageTemplateId = v.PageTemplateId
        WHERE pt.IsArchived = 0
        AND v.PageId = #{pageId}
        AND v.PageVersionId = #{pageVersionId}
    </select>
</mapper>
```

FILE: GetPageRouteLookupQuery_GetPagesAsync.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookupQuery_GetPagesAsync {
    List<Page> GetPagesAsync();
}
```

FILE: GetPageRouteLookupQuery_GetPagesAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQuery_GetPagesAsync">
    <select id="GetPagesAsync" resultType="Shop.Page">
        SELECT p.PageId, p.PageDirectoryId, p.LocaleId, p.UrlPath, p.PageTypeId, p.CustomEntityDefinitionCode,
               p.PublishStatusCode, p.PublishDate, p.LastPublishDate, p.AccessRuleViolationActionId,
               p.UserAreaCodeForSignInRedirect, p.CreateDate, p.CreatorId
        FROM [{{schema}}].[Page] p
    </select>
</mapper>
```

FILE: GetPageRouteLookupQuery_GetPageVersionsAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupQuery_GetPageVersionsAsync {
    List<Map<String, Object>> GetPageVersionsAsync();
}
```

FILE: GetPageRouteLookupQuery_GetPageVersionsAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQuery_GetPageVersionsAsync">
    <select id="GetPageVersionsAsync" resultType="map">
        SELECT v.PageId, v.PageVersionId, v.Title, v.WorkFlowStatusId, v.CreateDate, v.ExcludeFromSitemap,
               v.PageTemplateId
        FROM [{{schema}}].[PageVersion] v
        INNER JOIN [{{schema}}].[PageTemplate] pt ON pt.PageTemplateId = v.PageTemplateId
        WHERE pt.IsArchived = 0
    </select>
</mapper>
```

FILE: GetPageRouteLookupQuery_GetPageTemplatesAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookupQuery_GetPageTemplatesAsync {
    List<Map<String, Object>> GetPageTemplatesAsync();
}
```

FILE: GetPageRouteLookupQuery_GetPageTemplatesAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQuery_GetPageTemplatesAsync">
    <select id="GetPageTemplatesAsync" resultType="map">
        SELECT t.PageTemplateId,
               CASE WHEN EXISTS (
                   SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r
                   WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 0
               ) THEN 1 ELSE 0 END AS HasPageRegions,
               CASE WHEN EXISTS (
                   SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r
                   WHERE r.PageTemplateId = t.PageTemplateId AND r.IsCustomEntityRegion = 1
               ) THEN 1 ELSE 0 END AS HasCustomEntityRegions
        FROM [{{schema}}].[PageTemplate] t
        WHERE t.IsArchived = 0
    </select>
</mapper>
```

FILE: GetPageRouteLookupQuery_GetAccessRulesAsync.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookupQuery_GetAccessRulesAsync {
    List<PageAccessRule> GetAccessRulesAsync();
}
```

FILE: GetPageRouteLookupQuery_GetAccessRulesAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQuery_GetAccessRulesAsync">
    <select id="GetAccessRulesAsync" resultType="Shop.PageAccessRule">
        SELECT r.PageAccessRuleId, r.PageId, r.UserAreaCode, r.RoleId, r.CreateDate, r.CreatorId
        FROM [{{schema}}].[PageAccessRule] r
        ORDER BY r.UserAreaCode, r.RoleId
    </select>
</mapper>
```

FILE: GetPageSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRangeQuery {
    List<Page> QueryPages(@Param("publishStatusQueryId") Short publishStatusQueryId, @Param("pageIds") List<Integer> pageIds);
}
```

FILE: GetPageSummariesByIdRangeQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRangeQuery">
    <select id="QueryPages" resultType="Shop.Page">
        SELECT p.PageId, p.PageDirectoryId, p.LocaleId, p.UrlPath, p.PageTypeId, p.CustomEntityDefinitionCode,
               p.PublishStatusCode, p.PublishDate, p.LastPublishDate, p.AccessRuleViolationActionId,
               p.UserAreaCodeForSignInRedirect, p.CreateDate, p.CreatorId
        FROM [{{schema}}].[Page] p
        INNER JOIN [{{schema}}].[PagePublishStatusQuery] psq ON psq.PageId = p.PageId
        INNER JOIN [{{schema}}].[PageVersion] pv ON pv.PageVersionId = psq.PageVersionId
        INNER JOIN [{{schema}}].[PageTemplate] pt ON pt.PageTemplateId = pv.PageTemplateId
        WHERE psq.PublishStatusQueryId = #{publishStatusQueryId}
        AND pt.IsArchived = 0
        AND p.PageId IN
        <foreach item="item" collection="pageIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: GetPageTemplateDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsByIdQuery {
    List<PageTemplate> ExecuteAsync(@Param("pageTemplateId") Integer pageTemplateId);
}
```

FILE: GetPageTemplateDetailsByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsByIdQuery">
    <select id="ExecuteAsync" resultType="Shop.PageTemplate">
        SELECT t.PageTemplateId, t.PageTypeId, t.FileName, t.FullPath, t.Name, t.Description,
               t.CustomEntityDefinitionCode, t.CustomEntityModelType, t.IsArchived, t.CreateDate, t.UpdateDate
        FROM [{{schema}}].[PageTemplate] t
        WHERE t.PageTemplateId = #{pageTemplateId}
    </select>
</mapper>
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockEntityMicroSummariesByIdRangeQuery {
    List<Map<String, Object>> ExecuteAsync(@Param("pageVersionBlockIds") List<Integer> pageVersionBlockIds);
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockEntityMicroSummariesByIdRangeQuery">
    <select id="ExecuteAsync" resultType="map">
        SELECT b.PageVersionBlockId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle,
               CASE WHEN (SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] psq
                          WHERE psq.PageVersionId = b.PageVersionId) = 0 THEN 1 ELSE 0 END AS IsPreviousVersion
        FROM [{{schema}}].[PageVersionBlock] b
        INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId
        INNER JOIN [{{schema}}].[PageBlockType] pbt ON pbt.PageBlockTypeId = b.PageBlockTypeId
        WHERE pbt.IsArchived = 0
        AND b.PageVersionBlockId IN
        <foreach item="item" collection="pageVersionBlockIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQuery_ExecuteAsync {
    List<Map<String, Object>> ExecuteAsync(@Param("pageVersionBlockId") Integer pageVersionBlockId);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdQuery_ExecuteAsync">
    <select id="ExecuteAsync" resultType="map">
        SELECT b.PageVersionBlockId, b.PageVersionId, b.PageTemplateRegionId, b.PageBlockTypeId, b.SerializedData,
               b.Ordering, b.PageBlockTypeTemplateId, b.CreateDate, b.CreatorId, b.UpdateDate,
               pbt.FileName AS BlockTypeFileName
        FROM [{{schema}}].[PageVersionBlock] b
        INNER JOIN [{{schema}}].[PageBlockType] pbt ON pbt.PageBlockTypeId = b.PageBlockTypeId
        WHERE pbt.IsArchived = 0
        AND b.PageVersionBlockId = #{pageVersionBlockId}
    </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds {
    List<Map<String, Object>> GetOrderedBlockIds(@Param("pageVersionId") Integer pageVersionId, @Param("pageTemplateRegionId") Integer pageTemplateRegionId);
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsByIdQuery_GetOrderedBlockIds">
    <select id="GetOrderedBlockIds" resultType="map">
        SELECT b.PageVersionBlockId AS PageVersionBlockId
        FROM [{{schema}}].[PageVersionBlock] b
        INNER JOIN [{{schema}}].[PageBlockType] pbt ON pbt.PageBlockTypeId = b.PageBlockTypeId
        WHERE pbt.IsArchived = 0
        AND b.PageVersionId = #{pageVersionId}
        AND b.PageTemplateRegionId = #{pageTemplateRegionId}
        ORDER BY b.Ordering
    </select>
</mapper>
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionEntityMicroSummariesByIdRangeQuery {
    List<Map<String, Object>> ExecuteAsync(@Param("pageVersionIds") List<Integer> pageVersionIds);
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionEntityMicroSummariesByIdRangeQuery">
    <select id="ExecuteAsync" resultType="map">
        SELECT v.PageVersionId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle,
               CASE WHEN (SELECT COUNT(*) FROM [{{schema}}].[PagePublishStatusQuery] psq
                          WHERE psq.PageVersionId = v.PageVersionId) = 0 THEN 1 ELSE 0 END AS IsPreviousVersion
        FROM [{{schema}}].[PageVersion] v
        WHERE v.PageVersionId IN
        <foreach item="item" collection="pageVersionIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: GetPageVersionSummariesByPageIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionSummariesByPageIdQuery {
    List<PageVersion> Query(@Param("id") Integer id);
}
```

FILE: GetPageVersionSummariesByPageIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionSummariesByPageIdQuery">
    <select id="Query" resultType="Shop.PageVersion">
        SELECT v.PageVersionId, v.PageId, v.PageTemplateId, v.DisplayVersion, v.Title, v.MetaDescription,
               v.WorkFlowStatusId, v.ExcludeFromSitemap, v.OpenGraphTitle, v.OpenGraphDescription,
               v.OpenGraphImageId, v.CreateDate, v.CreatorId
        FROM [{{schema}}].[PageVersion] v
        INNER JOIN [{{schema}}].[PageTemplate] pt ON pt.PageTemplateId = v.PageTemplateId
        WHERE pt.IsArchived = 0
        AND v.PageId = #{id}
        ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC, v.CreateDate DESC
    </select>
</mapper>
```

FILE: GetRoleDetailsByRoleCodeQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetRoleDetailsByRoleCodeQuery {
    List<Map<String, Object>> GetRoleCodesAsync();
}
```

FILE: GetRoleDetailsByRoleCodeQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleDetailsByRoleCodeQuery">
    <select id="GetRoleCodesAsync" resultType="map">
        SELECT r.RoleCode, r.RoleId
        FROM [{{schema}}].[Role] r
        WHERE r.RoleCode IS NOT NULL
    </select>
</mapper>
```

FILE: GetUpdateCurrentUserCommandByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateCurrentUserCommandByIdQuery {
    List<Map<String, Object>> ExecuteAsync(@Param("userId") Integer userId);
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateCurrentUserCommandByIdQuery">
    <select id="ExecuteAsync" resultType="map">
        SELECT u.Email, u.FirstName, u.LastName
        FROM [{{schema}}].[User] u
        WHERE u.IsSystemAccount = 0
        AND u.DeletedDate IS NULL
        AND u.DeactivatedDate IS NULL
        AND u.UserId = #{userId}
    </select>
</mapper>
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageAccessRuleSetCommandByIdQuery {
    List<Page> ExecuteAsync(@Param("id") Integer id);
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageAccessRuleSetCommandByIdQuery">
    <select id="ExecuteAsync" resultType="Shop.Page">
        SELECT p.PageId, p.PageDirectoryId, p.LocaleId, p.UrlPath, p.PageTypeId, p.CustomEntityDefinitionCode,
               p.PublishStatusCode, p.PublishDate, p.LastPublishDate, p.AccessRuleViolationActionId,
               p.UserAreaCodeForSignInRedirect, p.CreateDate, p.CreatorId
        FROM [{{schema}}].[Page] p
        WHERE p.PageId = #{id}
    </select>
</mapper>
```

FILE: GetUpdatePageCommandByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageCommandByIdQuery {
    List<Page> ExecuteAsync(@Param("id") Integer id);
}
```

FILE: GetUpdatePageCommandByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageCommandByIdQuery">
    <select id="ExecuteAsync" resultType="Shop.Page">
        SELECT p.PageId, p.PageDirectoryId, p.LocaleId, p.UrlPath, p.PageTypeId, p.CustomEntityDefinitionCode,
               p.PublishStatusCode, p.PublishDate, p.LastPublishDate, p.AccessRuleViolationActionId,
               p.UserAreaCodeForSignInRedirect, p.CreateDate, p.CreatorId
        FROM [{{schema}}].[Page] p
        WHERE p.PageId = #{id}
    </select>
</mapper>
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery {
    List<PageDirectory> ExecuteAsync(@Param("id") Integer id);
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery">
    <select id="ExecuteAsync" resultType="Shop.PageDirectory">
        SELECT d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId,
               d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId
        FROM [{{schema}}].[PageDirectory] d
        WHERE d.PageDirectoryId = #{id}
    </select>
</mapper>
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryCommandByIdQuery {
    List<PageDirectory> ExecuteAsync(@Param("id") Integer id);
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryCommandByIdQuery">
    <select id="ExecuteAsync" resultType="Shop.PageDirectory">
        SELECT d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId,
               d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId
        FROM [{{schema}}].[PageDirectory] d
        WHERE d.PageDirectoryId = #{id}
    </select>
</mapper>
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDraftVersionCommandByIdQuery {
    List<Map<String, Object>> ExecuteAsync(@Param("id") Integer id, @Param("draft") Integer draft);
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDraftVersionCommandByIdQuery">
    <select id="ExecuteAsync" resultType="map">
        SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId,
               CASE WHEN v.ExcludeFromSitemap = 0 THEN 1 ELSE 0 END AS ShowInSiteMap, v.Title
        FROM [{{schema}}].[PageVersion] v
        INNER JOIN [{{schema}}].[PageTemplate] pt ON pt.PageTemplateId = v.PageTemplateId
        WHERE pt.IsArchived = 0
        AND v.PageId = #{id}
        AND v.WorkFlowStatusId = #{draft}
    </select>
</mapper>
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageVersionBlockCommandByIdQuery {
    List<Map<String, Object>> ExecuteAsync(@Param("id") Integer id);
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageVersionBlockCommandByIdQuery">
    <select id="ExecuteAsync" resultType="map">
        SELECT b.PageVersionBlockId, b.PageVersionId, b.PageTemplateRegionId, b.PageBlockTypeId, b.SerializedData,
               b.Ordering, b.PageBlockTypeTemplateId, b.CreateDate, b.CreatorId, b.UpdateDate,
               pbt.FileName AS BlockTypeFileName
        FROM [{{schema}}].[PageVersionBlock] b
        INNER JOIN [{{schema}}].[PageBlockType] pbt ON pbt.PageBlockTypeId = b.PageBlockTypeId
        WHERE b.PageVersionBlockId = #{id}
    </select>
</mapper>
```

FILE: GetUpdateUserCommandByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateUserCommandByIdQuery {
    List<User> ExecuteAsync(@Param("id") Integer id);
}
```

FILE: GetUpdateUserCommandByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateUserCommandByIdQuery">
    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail, u.Username, u.UniqueUsername,
               u.EmailDomainId, u.Password, u.PasswordHashVersion, u.SecurityStamp, u.DeletedDate, u.DeactivatedDate,
               u.LastPasswordChangeDate, u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
               u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId
        FROM [{{schema}}].[User] u
        WHERE u.DeletedDate IS NULL
        AND u.IsSystemAccount = 0
        AND u.UserId = #{id}
    </select>
</mapper>
```

FILE: GetUserDetailsByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserDetailsByIdQuery {
    List<User> ExecuteAsync(@Param("userId") Integer userId);
}
```

FILE: GetUserDetailsByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserDetailsByIdQuery">
    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail, u.Username, u.UniqueUsername,
               u.EmailDomainId, u.Password, u.PasswordHashVersion, u.SecurityStamp, u.DeletedDate, u.DeactivatedDate,
               u.LastPasswordChangeDate, u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
               u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId
        FROM [{{schema}}].[User] u
        WHERE u.UserId = #{userId}
    </select>
</mapper>
```

FILE: GetUserMicroSummaryByEmailQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmailQuery {
    List<User> ExecuteAsync(@Param("userAreaCode") String userAreaCode, @Param("email") String email);
}
```

FILE: GetUserMicroSummaryByEmailQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByEmailQuery">
    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail, u.Username, u.UniqueUsername,
               u.EmailDomainId, u.Password, u.PasswordHashVersion, u.SecurityStamp, u.DeletedDate, u.DeactivatedDate,
               u.LastPasswordChangeDate, u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
               u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId
        FROM [{{schema}}].[User] u
        WHERE u.UserAreaCode = #{userAreaCode}
        AND u.Email = #{email}
    </select>
</mapper>
```

FILE: GetUserMicroSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByIdQuery {
    List<User> Query(@Param("userId") Integer userId);
}
```

FILE: GetUserMicroSummaryByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByIdQuery">
    <select id="Query" resultType="Shop.User">
        SELECT u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail, u.Username, u.UniqueUsername,
               u.EmailDomainId, u.Password, u.PasswordHashVersion, u.SecurityStamp, u.DeletedDate, u.DeactivatedDate,
               u.LastPasswordChangeDate, u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
               u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId
        FROM [{{schema}}].[User] u
        WHERE u.UserId = #{userId}
    </select>
</mapper>
```

FILE: GetUserMicroSummaryByUsernameQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsernameQuery {
    List<User> ExecuteAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetUserMicroSummaryByUsernameQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByUsernameQuery">
    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail, u.Username, u.UniqueUsername,
               u.EmailDomainId, u.Password, u.PasswordHashVersion, u.SecurityStamp, u.DeletedDate, u.DeactivatedDate,
               u.LastPasswordChangeDate, u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
               u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId
        FROM [{{schema}}].[User] u
        WHERE u.UserAreaCode = #{userAreaCode}
        AND u.UniqueUsername = #{uniqueUsername}
    </select>
</mapper>
```

FILE: GetUserSummaryByIdQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserSummaryByIdQuery {
    List<User> ExecuteAsync(@Param("userId") Integer userId);
}
```

FILE: GetUserSummaryByIdQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserSummaryByIdQuery">
    <select id="ExecuteAsync" resultType="Shop.User">
        SELECT u.UserId, u.FirstName, u.LastName, u.DisplayName, u.Email, u.UniqueEmail, u.Username, u.UniqueUsername,
               u.EmailDomainId, u.Password, u.PasswordHashVersion, u.SecurityStamp, u.DeletedDate, u.DeactivatedDate,
               u.LastPasswordChangeDate, u.LastSignInDate, u.PreviousSignInDate, u.RequirePasswordChange, u.RoleId,
               u.UserAreaCode, u.IsSystemAccount, u.AccountVerifiedDate, u.CreateDate, u.CreatorId
        FROM [{{schema}}].[User] u
        WHERE u.UserId = #{userId}
    </select>
</mapper>
```

FILE: ValidateUserAccountVerificationByEmailQuery.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ValidateUserAccountVerificationByEmailQuery {
    List<Map<String, Object>> RunAdditionalValidationAsync(@Param("userId") Integer userId);
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ValidateUserAccountVerificationByEmailQuery">
    <select id="RunAdditionalValidationAsync" resultType="map">
        SELECT u.Email
        FROM [{{schema}}].[User] u
        WHERE u.UserId = #{userId}
    </select>
</mapper>
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as delivered through this interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: every domain class and every mapper interface is in package Shop, as the answer form requires; each mapper document namespace is the fully qualified interface name (Shop.<InterfaceName>), so all names live in one flat package.",
    "Mapper naming: one mapper interface (and one mapper document) per query. Where a handler file contains exactly one live LINQ query, the interface is named after the handler class without its 'Handler' suffix (e.g. GetAllActiveLocalesQuery); where a handler contains more than one live query, the private method name is appended (e.g. GetPageRouteLookupQuery_GetPagesAsync, GetPageAccessRuleSetDetailsByPageIdQuery_MapInheritedRules). All such names are unique inside the package.",
    "Method names and parameter names are kept from the source: the private query method keeps its name including any 'Async' suffix (GetUserAsync, QueryPages, Query, ExecuteAsync); parameters are the source identifiers (query properties, locals, method parameters) written in lower camel case (query.PageId becomes pageId, local uniqueUsername stays uniqueUsername). SingleOrDefault/FirstOrDefault sources still return List<T>, because the answer form fixes every mapper method to return List<TRow>.",
    "Type mapping for the domain classes: int to Integer, long to Long, short to Short, bool to Boolean, DateTime to java.time.LocalDateTime (the IsUtc() columns are read as UTC wall-clock values, no conversion), byte[] to byte[], nullable references and ICollection<T> to the same type (nullable reference becomes the plain type, ICollection<T> becomes List<T>). Only private fields plus one getter and setter per property are written, as the answer form requires.",
    "Navigation properties are declared on the domain classes so the model matches the input, but they are not populated: the form allows only a single resultType per select and no result maps, so no collection or reference navigation can be materialized. Consequently EF Core Include(...) calls, which are eager loading and do not change the root row set, are not translated into joins; the selects return the root entity's own columns only.",
    "Table and column names come from the mapping files: ToTable(nameof(X)) gives the table name, HasDefaultSchema/DbConstants.CofoundrySchema gives the schema, written everywhere as [{{schema}}].[Table]. Column renames are applied: ImageAsset.DefaultAnchorLocation maps to column ImageCropAnchorLocationId and PageGroup.ParentGroupId maps to column ParentPageGroupId. CofoundryDbContext.cs and the *Map.cs configuration files have no MyBatis counterpart (MyBatis has no model-level configuration); their content is reflected in the domain classes and in the SQL text.",
    "Entity behaviour methods from the input (GetId, IsEnabled, CanSignIn, GetUniqueCode, GetRequiredUniqueCode, IsAnonymousRole, IsSuperAdminRole, IsCustomEntityTemplate) are not translated: the required JavaEntity shape is fields plus accessors, and several of them depend on Cofoundry constants (AnonymousRole.Code, SuperAdminRole.Code, CofoundryAdminUserArea.Code) that are not present in the input.",
    "WorkFlowStatus.Draft is taken to be 1 and WorkFlowStatus.Published to be 2, which is what the ordering expressions (v.WorkFlowStatusId == (int)WorkFlowStatus.Draft / Published) need. Boolean ordering is rendered as ORDER BY CASE WHEN ... THEN 1 ELSE 0 END DESC. PublishStatusQuery values are not hard-coded: the publishStatusQueryId and draft values are passed in as parameters, because the numeric values of those enums are not given in the input.",
    "Projections (any LINQ Select of an anonymous type or query-model type, and the scalar projections) use resultType=\"map\" with the projection member names as column aliases; scalar-only projections (PageVersionBlockId, Email) also use map, because the answer form offers only a domain class or map as resultType. Values that the source takes from in-code repositories rather than from the database (EntityDefinitionCode, EntityDefinitionName) are not added to those maps, and navigations projected into query models (Creator, PageGroup, PageDirectory, PageBlock) are flattened or omitted rather than nested.",
    "Code that is commented out, or that depends on Cofoundry extension methods whose SQL is not derivable from the input (FilterActive, FilterByStatus, FilterByPageId, FilterById, FilterByPageVersionId, FilterByDescendantId, FilterNotSelfReferencing, FilterCanSignIn, ToPagedResultAsync, OrderByLatest, WhereNotNull), was not translated. This affects: GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync, the non-SpecificVersion branch of GetPageRenderDetailsByIdQueryHandler.QueryPageAsync and of GetPageRenderSummaryByIdQueryHandler.QueryPageAsync, GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync, the commented page-version count in GetPageTemplateDetailsByIdQueryHandler, GetPageVersionBlockRenderDetailsByIdQueryHandler.GetCustomTemplate, and all of the in-memory mapping/permission logic of the handlers.",
    "Paging from ToPagedResultAsync(query) in GetPageVersionSummariesByPageIdQueryHandler is not rendered as OFFSET/FETCH, because the page size and index come from a query type that is not part of the input; the statement returns the ordered row set.",
    "T-SQL details: '!=' is used instead of '<>' and '= 0' / '= 1' instead of boolean literals so that no character needing XML escaping appears; 'x ?? y' is rendered as COALESCE(x, y); 'Any(...)' existence tests are rendered as EXISTS subqueries; navigation-based filters (e.g. !v.PageTemplate.IsArchived) are rendered as INNER JOINs to the referenced table, which yields the same rows because those relationships are required.",
    "The mapper documents declare the standard MyBatis 3 mapper DOCTYPE; no mybatis-config.xml, type aliases, type handlers, database id or connection settings are provided, and the caller's listed default settings are assumed as given."
  ]
}
```