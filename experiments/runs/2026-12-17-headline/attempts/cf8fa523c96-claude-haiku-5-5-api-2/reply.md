FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class EmailDomain {
    private int emailDomainId;
    public int getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(int emailDomainId) { this.emailDomainId = emailDomainId; }
    private String name;
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    private byte[] nameHash;
    public byte[] getNameHash() { return nameHash; }
    public void setNameHash(byte[] nameHash) { this.nameHash = nameHash; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: ImageAsset.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAsset {
    private int imageAssetId;
    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    private String fileName;
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    private String fileNameOnDisk;
    public String getFileNameOnDisk() { return fileNameOnDisk; }
    public void setFileNameOnDisk(String fileNameOnDisk) { this.fileNameOnDisk = fileNameOnDisk; }
    private String fileExtension;
    public String getFileExtension() { return fileExtension; }
    public void setFileExtension(String fileExtension) { this.fileExtension = fileExtension; }
    private String verificationToken;
    public String getVerificationToken() { return verificationToken; }
    public void setVerificationToken(String verificationToken) { this.verificationToken = verificationToken; }
    private int widthInPixels;
    public int getWidthInPixels() { return widthInPixels; }
    public void setWidthInPixels(int widthInPixels) { this.widthInPixels = widthInPixels; }
    private int heightInPixels;
    public int getHeightInPixels() { return heightInPixels; }
    public void setHeightInPixels(int heightInPixels) { this.heightInPixels = heightInPixels; }
    private Integer defaultAnchorLocation;
    public Integer getDefaultAnchorLocation() { return defaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { this.defaultAnchorLocation = defaultAnchorLocation; }
    private String title;
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    private long fileSizeInBytes;
    public long getFileSizeInBytes() { return fileSizeInBytes; }
    public void setFileSizeInBytes(long fileSizeInBytes) { this.fileSizeInBytes = fileSizeInBytes; }
    private LocalDateTime fileUpdateDate;
    public LocalDateTime getFileUpdateDate() { return fileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime fileUpdateDate) { this.fileUpdateDate = fileUpdateDate; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    private LocalDateTime updateDate;
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
    private int updaterId;
    public int getUpdaterId() { return updaterId; }
    public void setUpdaterId(int updaterId) { this.updaterId = updaterId; }
}
```

FILE: ImageAssetGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroup {
    private int imageAssetGroupId;
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    private String groupName;
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    private Integer parentImageAssetGroupId;
    public Integer getParentImageAssetGroupId() { return parentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { this.parentImageAssetGroupId = parentImageAssetGroupId; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: ImageAssetGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetGroupItem {
    private int imageAssetId;
    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    private int imageAssetGroupId;
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    private int ordering;
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: ImageAssetTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class ImageAssetTag {
    private int imageAssetId;
    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    private int tagId;
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

public class Locale {
    private int localeId;
    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }
    private Integer parentLocaleId;
    public Integer getParentLocaleId() { return parentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }
    private String IETFLanguageTag;
    public String getIETFLanguageTag() { return IETFLanguageTag; }
    public void setIETFLanguageTag(String IETFLanguageTag) { this.IETFLanguageTag = IETFLanguageTag; }
    private String localeName;
    public String getLocaleName() { return localeName; }
    public void setLocaleName(String localeName) { this.localeName = localeName; }
    private boolean isActive;
    public boolean getIsActive() { return isActive; }
    public void setIsActive(boolean isActive) { this.isActive = isActive; }
}
```

FILE: Page.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Page {
    private int pageId;
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    private int pageDirectoryId;
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    private Integer localeId;
    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    private String urlPath;
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    private int pageTypeId;
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    private String customEntityDefinitionCode;
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    private String publishStatusCode;
    public String getPublishStatusCode() { return publishStatusCode; }
    public void setPublishStatusCode(String publishStatusCode) { this.publishStatusCode = publishStatusCode; }
    private LocalDateTime publishDate;
    public LocalDateTime getPublishDate() { return publishDate; }
    public void setPublishDate(LocalDateTime publishDate) { this.publishDate = publishDate; }
    private LocalDateTime lastPublishDate;
    public LocalDateTime getLastPublishDate() { return lastPublishDate; }
    public void setLastPublishDate(LocalDateTime lastPublishDate) { this.lastPublishDate = lastPublishDate; }
    private int accessRuleViolationActionId;
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    private String userAreaCodeForSignInRedirect;
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageAccessRule {
    private int pageAccessRuleId;
    public int getPageAccessRuleId() { return pageAccessRuleId; }
    public void setPageAccessRuleId(int pageAccessRuleId) { this.pageAccessRuleId = pageAccessRuleId; }
    private int pageId;
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    private String userAreaCode;
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    private Integer roleId;
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockType {
    private int pageBlockTypeId;
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    private String name;
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    private String description;
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    private String fileName;
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    private boolean isArchived;
    public boolean getIsArchived() { return isArchived; }
    public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private LocalDateTime updateDate;
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageBlockTypeTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockTypeTemplate {
    private int pageBlockTypeTemplateId;
    public int getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    private int pageBlockTypeId;
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    private String name;
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    private String description;
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    private String fileName;
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: PageDirectory.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectory {
    private int pageDirectoryId;
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    private Integer parentPageDirectoryId;
    public Integer getParentPageDirectoryId() { return parentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer parentPageDirectoryId) { this.parentPageDirectoryId = parentPageDirectoryId; }
    private String name;
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    private String urlPath;
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    private int accessRuleViolationActionId;
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    private String userAreaCodeForSignInRedirect;
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageDirectoryAccessRule.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryAccessRule {
    private int pageDirectoryAccessRuleId;
    public int getPageDirectoryAccessRuleId() { return pageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int pageDirectoryAccessRuleId) { this.pageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }
    private int pageDirectoryId;
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    private String userAreaCode;
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    private Integer roleId;
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

public class PageDirectoryClosure {
    private int ancestorPageDirectoryId;
    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    private int descendantPageDirectoryId;
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
    private int distance;
    public int getDistance() { return distance; }
    public void setDistance(int distance) { this.distance = distance; }
}
```

FILE: PageDirectoryLocale.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageDirectoryLocale {
    private int pageDirectoryLocaleId;
    public int getPageDirectoryLocaleId() { return pageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int pageDirectoryLocaleId) { this.pageDirectoryLocaleId = pageDirectoryLocaleId; }
    private int pageDirectoryId;
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    private int localeId;
    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }
    private String urlPath;
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

public class PageDirectoryPath {
    private int pageDirectoryId;
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    private int depth;
    public int getDepth() { return depth; }
    public void setDepth(int depth) { this.depth = depth; }
    private String fullUrlPath;
    public String getFullUrlPath() { return fullUrlPath; }
    public void setFullUrlPath(String fullUrlPath) { this.fullUrlPath = fullUrlPath; }
}
```

FILE: PageGroup.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageGroup {
    private int pageGroupId;
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    private String groupName;
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    private Integer parentGroupId;
    public Integer getParentGroupId() { return parentGroupId; }
    public void setParentGroupId(Integer parentGroupId) { this.parentGroupId = parentGroupId; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageGroupItem.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageGroupItem {
    private int pageId;
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    private int pageGroupId;
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    private int ordering;
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

public class PagePublishStatusQuery {
    private int pageId;
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    private short publishStatusQueryId;
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
    private int pageVersionId;
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
}
```

FILE: PageTag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTag {
    private int pageId;
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    private int tagId;
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageTemplate.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplate {
    private int pageTemplateId;
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    private int pageTypeId;
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    private String fileName;
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    private String fullPath;
    public String getFullPath() { return fullPath; }
    public void setFullPath(String fullPath) { this.fullPath = fullPath; }
    private String name;
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    private String description;
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    private String customEntityDefinitionCode;
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    private String customEntityModelType;
    public String getCustomEntityModelType() { return customEntityModelType; }
    public void setCustomEntityModelType(String customEntityModelType) { this.customEntityModelType = customEntityModelType; }
    private boolean isArchived;
    public boolean getIsArchived() { return isArchived; }
    public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private LocalDateTime updateDate;
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageTemplateRegion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageTemplateRegion {
    private int pageTemplateRegionId;
    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    private int pageTemplateId;
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    private String name;
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    private boolean isCustomEntityRegion;
    public boolean getIsCustomEntityRegion() { return isCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private LocalDateTime updateDate;
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: PageVersion.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageVersion {
    private int pageVersionId;
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    private int pageId;
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    private int pageTemplateId;
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    private int displayVersion;
    public int getDisplayVersion() { return displayVersion; }
    public void setDisplayVersion(int displayVersion) { this.displayVersion = displayVersion; }
    private String title;
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    private String metaDescription;
    public String getMetaDescription() { return metaDescription; }
    public void setMetaDescription(String metaDescription) { this.metaDescription = metaDescription; }
    private int workFlowStatusId;
    public int getWorkFlowStatusId() { return workFlowStatusId; }
    public void setWorkFlowStatusId(int workFlowStatusId) { this.workFlowStatusId = workFlowStatusId; }
    private boolean excludeFromSitemap;
    public boolean getExcludeFromSitemap() { return excludeFromSitemap; }
    public void setExcludeFromSitemap(boolean excludeFromSitemap) { this.excludeFromSitemap = excludeFromSitemap; }
    private String openGraphTitle;
    public String getOpenGraphTitle() { return openGraphTitle; }
    public void setOpenGraphTitle(String openGraphTitle) { this.openGraphTitle = openGraphTitle; }
    private String openGraphDescription;
    public String getOpenGraphDescription() { return openGraphDescription; }
    public void setOpenGraphDescription(String openGraphDescription) { this.openGraphDescription = openGraphDescription; }
    private Integer openGraphImageId;
    public Integer getOpenGraphImageId() { return openGraphImageId; }
    public void setOpenGraphImageId(Integer openGraphImageId) { this.openGraphImageId = openGraphImageId; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageVersionBlock.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageVersionBlock {
    private int pageVersionBlockId;
    public int getPageVersionBlockId() { return pageVersionBlockId; }
    public void setPageVersionBlockId(int pageVersionBlockId) { this.pageVersionBlockId = pageVersionBlockId; }
    private int pageVersionId;
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    private int pageTemplateRegionId;
    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    private int pageBlockTypeId;
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    private String serializedData;
    public String getSerializedData() { return serializedData; }
    public void setSerializedData(String serializedData) { this.serializedData = serializedData; }
    private int ordering;
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    private Integer pageBlockTypeTemplateId;
    public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private int creatorId;
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    private LocalDateTime updateDate;
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

public class Permission {
    private int permissionId;
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
    private String entityDefinitionCode;
    public String getEntityDefinitionCode() { return entityDefinitionCode; }
    public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }
    private String permissionCode;
    public String getPermissionCode() { return permissionCode; }
    public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

public class Role {
    private int roleId;
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    private String title;
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    private String roleCode;
    public String getRoleCode() { return roleCode; }
    public void setRoleCode(String roleCode) { this.roleCode = roleCode; }
    private String userAreaCode;
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

public class RolePermission {
    private int roleId;
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    private int permissionId;
    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
}
```

FILE: Tag.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class Tag {
    private int tagId;
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    private String tagText;
    public String getTagText() { return tagText; }
    public void setTagText(String tagText) { this.tagText = tagText; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
}
```

FILE: User.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class User {
    private int userId;
    public int getUserId() { return userId; }
    public void setUserId(int userId) { this.userId = userId; }
    private String firstName;
    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }
    private String lastName;
    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }
    private String displayName;
    public String getDisplayName() { return displayName; }
    public void setDisplayName(String displayName) { this.displayName = displayName; }
    private String email;
    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }
    private String uniqueEmail;
    public String getUniqueEmail() { return uniqueEmail; }
    public void setUniqueEmail(String uniqueEmail) { this.uniqueEmail = uniqueEmail; }
    private String username;
    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }
    private String uniqueUsername;
    public String getUniqueUsername() { return uniqueUsername; }
    public void setUniqueUsername(String uniqueUsername) { this.uniqueUsername = uniqueUsername; }
    private Integer emailDomainId;
    public Integer getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(Integer emailDomainId) { this.emailDomainId = emailDomainId; }
    private String password;
    public String getPassword() { return password; }
    public void setPassword(String password) { this.password = password; }
    private Integer passwordHashVersion;
    public Integer getPasswordHashVersion() { return passwordHashVersion; }
    public void setPasswordHashVersion(Integer passwordHashVersion) { this.passwordHashVersion = passwordHashVersion; }
    private String securityStamp;
    public String getSecurityStamp() { return securityStamp; }
    public void setSecurityStamp(String securityStamp) { this.securityStamp = securityStamp; }
    private LocalDateTime deletedDate;
    public LocalDateTime getDeletedDate() { return deletedDate; }
    public void setDeletedDate(LocalDateTime deletedDate) { this.deletedDate = deletedDate; }
    private LocalDateTime deactivatedDate;
    public LocalDateTime getDeactivatedDate() { return deactivatedDate; }
    public void setDeactivatedDate(LocalDateTime deactivatedDate) { this.deactivatedDate = deactivatedDate; }
    private LocalDateTime lastPasswordChangeDate;
    public LocalDateTime getLastPasswordChangeDate() { return lastPasswordChangeDate; }
    public void setLastPasswordChangeDate(LocalDateTime lastPasswordChangeDate) { this.lastPasswordChangeDate = lastPasswordChangeDate; }
    private LocalDateTime lastSignInDate;
    public LocalDateTime getLastSignInDate() { return lastSignInDate; }
    public void setLastSignInDate(LocalDateTime lastSignInDate) { this.lastSignInDate = lastSignInDate; }
    private LocalDateTime previousSignInDate;
    public LocalDateTime getPreviousSignInDate() { return previousSignInDate; }
    public void setPreviousSignInDate(LocalDateTime previousSignInDate) { this.previousSignInDate = previousSignInDate; }
    private boolean requirePasswordChange;
    public boolean getRequirePasswordChange() { return requirePasswordChange; }
    public void setRequirePasswordChange(boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }
    private int roleId;
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    private String userAreaCode;
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    private boolean isSystemAccount;
    public boolean getIsSystemAccount() { return isSystemAccount; }
    public void setIsSystemAccount(boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }
    private LocalDateTime accountVerifiedDate;
    public LocalDateTime getAccountVerifiedDate() { return accountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime accountVerifiedDate) { this.accountVerifiedDate = accountVerifiedDate; }
    private LocalDateTime createDate;
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    private Integer creatorId;
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

public class UserArea {
    private String userAreaCode;
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    private String name;
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: AuthenticateUserCredentials_GetUserAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AuthenticateUserCredentials_GetUserAsync">
  <select id="GetUserAsync" resultType="Shop.User">
    SELECT TOP (1) u.*
    FROM [{{schema}}].[User] u
    WHERE u.[UserAreaCode] = #{userAreaCode}
      AND u.[IsSystemAccount] = 0
      AND u.[DeletedDate] IS NULL
      AND u.[DeactivatedDate] IS NULL
      AND u.[UniqueUsername] = #{uniqueUsername}
  </select>
</mapper>
```

FILE: AuthenticateUserCredentials_GetUserAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentials_GetUserAsync {
    List<User> GetUserAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetAllActiveLocales_GetAllLocales.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocales_GetAllLocales">
  <select id="GetAllLocales" resultType="Shop.Locale">
    SELECT l.*
    FROM [{{schema}}].[Locale] l
    WHERE l.[IsActive] = 1
    ORDER BY l.[LocaleName]
  </select>
</mapper>
```

FILE: GetAllActiveLocales_GetAllLocales.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllActiveLocales_GetAllLocales {
    List<Locale> GetAllLocales();
}
```

FILE: GetAllPageBlockTypeSummaries_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypeSummaries_Query">
  <select id="Query" resultType="Shop.PageBlockType">
    SELECT b.*
    FROM [{{schema}}].[PageBlockType] b
    WHERE b.[IsArchived] = 0
    ORDER BY b.[Name]
  </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummaries_Query.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageBlockTypeSummaries_Query {
    List<PageBlockType> Query();
}
```

FILE: GetAllPageDirectoryRoutes_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageDirectoryRoutes_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Shop.PageDirectory">
    SELECT d.*
    FROM [{{schema}}].[PageDirectory] d
  </select>
</mapper>
```

FILE: GetAllPageDirectoryRoutes_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageDirectoryRoutes_ExecuteAsync {
    List<PageDirectory> ExecuteAsync();
}
```

FILE: GetAllPageGroupMicroSummaries_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummaries_ExecuteAsync">
  <select id="ExecuteAsync" resultType="map">
    SELECT g.[GroupName] AS [Name], g.[PageGroupId] AS [PageGroupId], g.[ParentPageGroupId] AS [ParentGroupId]
    FROM [{{schema}}].[PageGroup] g
    ORDER BY g.[GroupName]
  </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummaries_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummaries_ExecuteAsync {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetAllPageGroupSummaries_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupSummaries_ExecuteAsync">
  <select id="ExecuteAsync" resultType="map">
    SELECT g.[PageGroupId], g.[GroupName], g.[ParentPageGroupId], g.[CreateDate], g.[CreatorId],
      (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] i WHERE i.[PageGroupId] = g.[PageGroupId]) AS [NumPages]
    FROM [{{schema}}].[PageGroup] g
    ORDER BY g.[GroupName]
  </select>
</mapper>
```

FILE: GetAllPageGroupSummaries_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupSummaries_ExecuteAsync {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetAllPageTemplateMicroSummaries_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplateMicroSummaries_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Shop.PageTemplate">
    SELECT t.*
    FROM [{{schema}}].[PageTemplate] t
    WHERE t.[IsArchived] = 0
    ORDER BY t.[FileName]
  </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummaries_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageTemplateMicroSummaries_ExecuteAsync {
    List<PageTemplate> ExecuteAsync();
}
```

FILE: GetPageAccessRuleSetDetailsByPageId_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageId_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Shop.Page">
    SELECT p.*
    FROM [{{schema}}].[Page] p
    WHERE p.[PageId] = #{pageId}
  </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageId_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageId_ExecuteAsync {
    List<Page> ExecuteAsync(@Param("pageId") int pageId);
}
```

FILE: GetPageAccessRuleSetDetailsByPageId_MapInheritedRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageAccessRuleSetDetailsByPageId_MapInheritedRules">
  <select id="MapInheritedRules" resultType="Shop.PageDirectoryClosure">
    SELECT c.*
    FROM [{{schema}}].[PageDirectoryClosure] c
    WHERE c.[DescendantPageDirectoryId] = #{pageDirectoryId}
      AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
    ORDER BY c.[Distance] DESC
  </select>
</mapper>
```

FILE: GetPageAccessRuleSetDetailsByPageId_MapInheritedRules.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageAccessRuleSetDetailsByPageId_MapInheritedRules {
    List<PageDirectoryClosure> MapInheritedRules(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDetailsById_GetPageVersionByIdAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDetailsById_GetPageVersionByIdAsync">
  <select id="GetPageVersionByIdAsync" resultType="Shop.PageVersion">
    SELECT TOP (1) v.*
    FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
    WHERE t.[IsArchived] = 0
      AND v.[PageId] = #{id}
    ORDER BY CASE WHEN v.[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
      CASE WHEN v.[WorkFlowStatusId] = 2 THEN 1 ELSE 0 END DESC,
      v.[CreateDate] DESC
  </select>
</mapper>
```

FILE: GetPageDetailsById_GetPageVersionByIdAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDetailsById_GetPageVersionByIdAsync {
    List<PageVersion> GetPageVersionByIdAsync(@Param("id") int id);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryId_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Shop.PageDirectory">
    SELECT d.*
    FROM [{{schema}}].[PageDirectory] d
    WHERE d.[PageDirectoryId] = #{pageDirectoryId}
  </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryId_ExecuteAsync {
    List<PageDirectory> ExecuteAsync(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules">
  <select id="MapInheritedRules" resultType="Shop.PageDirectoryClosure">
    SELECT c.*
    FROM [{{schema}}].[PageDirectoryClosure] c
    WHERE c.[DescendantPageDirectoryId] = #{pageDirectoryId}
      AND c.[AncestorPageDirectoryId] != c.[DescendantPageDirectoryId]
      AND EXISTS (SELECT 1 FROM [{{schema}}].[PageDirectoryAccessRule] r WHERE r.[PageDirectoryId] = c.[AncestorPageDirectoryId])
    ORDER BY c.[Distance] DESC
  </select>
</mapper>
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryAccessDetailsByPageDirectoryId_MapInheritedRules {
    List<PageDirectoryClosure> MapInheritedRules(@Param("pageDirectoryId") int pageDirectoryId);
}
```

FILE: GetPageDirectoryTree_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryTree_ExecuteAsync">
  <select id="ExecuteAsync" resultType="map">
    SELECT d.*,
      (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.[PageDirectoryId] = d.[PageDirectoryId]) AS [NumPages]
    FROM [{{schema}}].[PageDirectory] d
  </select>
</mapper>
```

FILE: GetPageDirectoryTree_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTree_ExecuteAsync {
    List<Map<String, Object>> ExecuteAsync();
}
```

FILE: GetPageRegionDetailsByPageVersionId_GetPageVersionBlocksAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRegionDetailsByPageVersionId_GetPageVersionBlocksAsync">
  <select id="GetPageVersionBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.*
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND b.[PageVersionId] = #{pageVersionId}
  </select>
</mapper>
```

FILE: GetPageRegionDetailsByPageVersionId_GetPageVersionBlocksAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionId_GetPageVersionBlocksAsync {
    List<PageVersionBlock> GetPageVersionBlocksAsync(@Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsById_QueryPageAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsById_QueryPageAsync">
  <select id="QueryPageAsync" resultType="Shop.PageVersion">
    SELECT v.*
    FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
    WHERE t.[IsArchived] = 0
      AND v.[PageId] = #{pageId}
      AND v.[PageVersionId] = #{pageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderDetailsById_QueryPageAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsById_QueryPageAsync {
    List<PageVersion> QueryPageAsync(@Param("pageId") int pageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsById_GetPageBlocksAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsById_GetPageBlocksAsync">
  <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.*
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND b.[PageVersionId] = #{pageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderDetailsById_GetPageBlocksAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsById_GetPageBlocksAsync {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdRange_GetPageBlocksAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdRange_GetPageBlocksAsync">
  <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.*
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND <choose>
        <when test="versionIds.isEmpty()">1 = 0</when>
        <otherwise>b.[PageVersionId] IN <foreach collection="versionIds" item="versionId" open="(" separator="," close=")">#{versionId}</foreach></otherwise>
      </choose>
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdRange_GetPageBlocksAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRange_GetPageBlocksAsync {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("versionIds") List<Integer> versionIds);
}
```

FILE: GetPageRenderSummaryById_QueryPageAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderSummaryById_QueryPageAsync">
  <select id="QueryPageAsync" resultType="Shop.PageVersion">
    SELECT v.*
    FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
    WHERE t.[IsArchived] = 0
      AND v.[PageId] = #{pageId}
      AND v.[PageVersionId] = #{pageVersionId}
  </select>
</mapper>
```

FILE: GetPageRenderSummaryById_QueryPageAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderSummaryById_QueryPageAsync {
    List<PageVersion> QueryPageAsync(@Param("pageId") int pageId, @Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRouteLookup_GetPagesAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookup_GetPagesAsync">
  <select id="GetPagesAsync" resultType="Shop.Page">
    SELECT p.*
    FROM [{{schema}}].[Page] p
  </select>
</mapper>
```

FILE: GetPageRouteLookup_GetPagesAsync.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookup_GetPagesAsync {
    List<Page> GetPagesAsync();
}
```

FILE: GetPageRouteLookup_GetPageVersionsAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookup_GetPageVersionsAsync">
  <select id="GetPageVersionsAsync" resultType="map">
    SELECT v.[PageId], v.[PageVersionId], v.[Title], v.[WorkFlowStatusId], v.[CreateDate], v.[ExcludeFromSitemap], v.[PageTemplateId]
    FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
    WHERE t.[IsArchived] = 0
  </select>
</mapper>
```

FILE: GetPageRouteLookup_GetPageVersionsAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookup_GetPageVersionsAsync {
    List<Map<String, Object>> GetPageVersionsAsync();
}
```

FILE: GetPageRouteLookup_GetPageTemplatesAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookup_GetPageTemplatesAsync">
  <select id="GetPageTemplatesAsync" resultType="map">
    SELECT t.[PageTemplateId],
      CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = 0) THEN 1 ELSE 0 END AS [HasPageRegions],
      CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PageTemplateRegion] r WHERE r.[PageTemplateId] = t.[PageTemplateId] AND r.[IsCustomEntityRegion] = 1) THEN 1 ELSE 0 END AS [HasCustomEntityRegions]
    FROM [{{schema}}].[PageTemplate] t
    WHERE t.[IsArchived] = 0
  </select>
</mapper>
```

FILE: GetPageRouteLookup_GetPageTemplatesAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageRouteLookup_GetPageTemplatesAsync {
    List<Map<String, Object>> GetPageTemplatesAsync();
}
```

FILE: GetPageRouteLookup_GetAccessRulesAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookup_GetAccessRulesAsync">
  <select id="GetAccessRulesAsync" resultType="Shop.PageAccessRule">
    SELECT r.*
    FROM [{{schema}}].[PageAccessRule] r
    ORDER BY r.[UserAreaCode], r.[RoleId]
  </select>
</mapper>
```

FILE: GetPageRouteLookup_GetAccessRulesAsync.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookup_GetAccessRulesAsync {
    List<PageAccessRule> GetAccessRulesAsync();
}
```

FILE: GetPageSummariesByIdRange_QueryPages.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRange_QueryPages">
  <select id="QueryPages" resultType="Shop.Page">
    SELECT p.*
    FROM [{{schema}}].[PagePublishStatusQuery] q
    INNER JOIN [{{schema}}].[Page] p ON p.[PageId] = q.[PageId]
    INNER JOIN [{{schema}}].[PageVersion] v ON v.[PageVersionId] = q.[PageVersionId]
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
    WHERE q.[PublishStatusQueryId] = 1
      AND t.[IsArchived] = 0
      AND <choose>
        <when test="pageIds.isEmpty()">1 = 0</when>
        <otherwise>q.[PageId] IN <foreach collection="pageIds" item="pid" open="(" separator="," close=")">#{pid}</foreach></otherwise>
      </choose>
  </select>
</mapper>
```

FILE: GetPageSummariesByIdRange_QueryPages.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRange_QueryPages {
    List<Page> QueryPages(@Param("pageIds") List<Integer> pageIds);
}
```

FILE: GetPageTemplateDetailsById_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsById_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Shop.PageTemplate">
    SELECT t.*
    FROM [{{schema}}].[PageTemplate] t
    WHERE t.[PageTemplateId] = #{pageTemplateId}
  </select>
</mapper>
```

FILE: GetPageTemplateDetailsById_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsById_ExecuteAsync {
    List<PageTemplate> ExecuteAsync(@Param("pageTemplateId") int pageTemplateId);
}
```

FILE: GetPageTemplateDetailsById_NumPages.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsById_NumPages">
  <select id="NumPages" resultType="java.lang.Integer">
    SELECT COUNT(*)
    FROM (SELECT DISTINCT v.[PageId] FROM [{{schema}}].[PageVersion] v WHERE v.[PageTemplateId] = #{pageTemplateId}) AS pages
  </select>
</mapper>
```

FILE: GetPageTemplateDetailsById_NumPages.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsById_NumPages {
    List<Integer> NumPages(@Param("pageTemplateId") int pageTemplateId);
}
```

FILE: GetPageVersionBlockRenderDetailsById_QueryBlock.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsById_QueryBlock">
  <select id="QueryBlock" resultType="map">
    SELECT b.*, t.[FileName] AS [BlockTypeFileName]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND b.[PageVersionBlockId] = #{pageVersionBlockId}
  </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsById_QueryBlock.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsById_QueryBlock {
    List<Map<String, Object>> QueryBlock(@Param("pageVersionBlockId") int pageVersionBlockId);
}
```

FILE: GetPageVersionBlockRenderDetailsById_GetOrderedBlockIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockRenderDetailsById_GetOrderedBlockIds">
  <select id="GetOrderedBlockIds" resultType="java.lang.Integer">
    SELECT b.[PageVersionBlockId]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND b.[PageVersionId] = #{pageVersionId}
      AND b.[PageTemplateRegionId] = #{pageTemplateRegionId}
    ORDER BY b.[Ordering]
  </select>
</mapper>
```

FILE: GetPageVersionBlockRenderDetailsById_GetOrderedBlockIds.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockRenderDetailsById_GetOrderedBlockIds {
    List<Integer> GetOrderedBlockIds(@Param("pageVersionId") int pageVersionId, @Param("pageTemplateRegionId") int pageTemplateRegionId);
}
```

FILE: GetRoleDetailsByRoleCode_GetRoleCodesAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleDetailsByRoleCode_GetRoleCodesAsync">
  <select id="GetRoleCodesAsync" resultType="map">
    SELECT r.[RoleCode], r.[RoleId]
    FROM [{{schema}}].[Role] r
    WHERE r.[RoleCode] IS NOT NULL
  </select>
</mapper>
```

FILE: GetRoleDetailsByRoleCode_GetRoleCodesAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetRoleDetailsByRoleCode_GetRoleCodesAsync {
    List<Map<String, Object>> GetRoleCodesAsync();
}
```

FILE: GetUpdateCurrentUserCommandById_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateCurrentUserCommandById_ExecuteAsync">
  <select id="ExecuteAsync" resultType="map">
    SELECT u.[Email], u.[FirstName], u.[LastName]
    FROM [{{schema}}].[User] u
    WHERE u.[IsSystemAccount] = 0
      AND u.[DeletedDate] IS NULL
      AND u.[DeactivatedDate] IS NULL
      AND u.[UserId] = #{userId}
  </select>
</mapper>
```

FILE: GetUpdateCurrentUserCommandById_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateCurrentUserCommandById_ExecuteAsync {
    List<Map<String, Object>> ExecuteAsync(@Param("userId") int userId);
}
```

FILE: GetUpdatePageAccessRuleSetCommandById_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageAccessRuleSetCommandById_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Shop.Page">
    SELECT p.*
    FROM [{{schema}}].[Page] p
    WHERE p.[PageId] = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageAccessRuleSetCommandById_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageAccessRuleSetCommandById_ExecuteAsync {
    List<Page> ExecuteAsync(@Param("id") int id);
}
```

FILE: GetUpdatePageCommandById_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageCommandById_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Shop.Page">
    SELECT p.*
    FROM [{{schema}}].[Page] p
    WHERE p.[PageId] = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageCommandById_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageCommandById_ExecuteAsync {
    List<Page> ExecuteAsync(@Param("id") int id);
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryAccessRuleSetCommandById_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Shop.PageDirectory">
    SELECT d.*
    FROM [{{schema}}].[PageDirectory] d
    WHERE d.[PageDirectoryId] = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryAccessRuleSetCommandById_ExecuteAsync {
    List<PageDirectory> ExecuteAsync(@Param("id") int id);
}
```

FILE: GetUpdatePageDirectoryCommandById_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDirectoryCommandById_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Shop.PageDirectory">
    SELECT d.*
    FROM [{{schema}}].[PageDirectory] d
    WHERE d.[PageDirectoryId] = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageDirectoryCommandById_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDirectoryCommandById_ExecuteAsync {
    List<PageDirectory> ExecuteAsync(@Param("id") int id);
}
```

FILE: GetUpdatePageDraftVersionCommandById_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageDraftVersionCommandById_ExecuteAsync">
  <select id="ExecuteAsync" resultType="map">
    SELECT v.[MetaDescription], v.[OpenGraphDescription], v.[OpenGraphImageId], v.[OpenGraphTitle], v.[PageId],
      CASE WHEN v.[ExcludeFromSitemap] = 1 THEN 0 ELSE 1 END AS [ShowInSiteMap], v.[Title]
    FROM [{{schema}}].[PageVersion] v
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
    WHERE t.[IsArchived] = 0
      AND v.[PageId] = #{id}
      AND v.[WorkFlowStatusId] = 1
  </select>
</mapper>
```

FILE: GetUpdatePageDraftVersionCommandById_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageDraftVersionCommandById_ExecuteAsync {
    List<Map<String, Object>> ExecuteAsync(@Param("id") int id);
}
```

FILE: GetUpdatePageVersionBlockCommandById_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdatePageVersionBlockCommandById_ExecuteAsync">
  <select id="ExecuteAsync" resultType="map">
    SELECT b.*, t.[FileName] AS [BlockTypeFileName]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE b.[PageVersionBlockId] = #{id}
  </select>
</mapper>
```

FILE: GetUpdatePageVersionBlockCommandById_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdatePageVersionBlockCommandById_ExecuteAsync {
    List<Map<String, Object>> ExecuteAsync(@Param("id") int id);
}
```

FILE: GetUpdateUserCommandById_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateUserCommandById_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT u.*
    FROM [{{schema}}].[User] u
    WHERE u.[DeletedDate] IS NULL
      AND u.[IsSystemAccount] = 0
      AND u.[UserId] = #{id}
  </select>
</mapper>
```

FILE: GetUpdateUserCommandById_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateUserCommandById_ExecuteAsync {
    List<User> ExecuteAsync(@Param("id") int id);
}
```

FILE: GetUserDetailsById_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserDetailsById_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT u.*
    FROM [{{schema}}].[User] u
    WHERE u.[UserId] = #{userId}
  </select>
</mapper>
```

FILE: GetUserDetailsById_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserDetailsById_ExecuteAsync {
    List<User> ExecuteAsync(@Param("userId") int userId);
}
```

FILE: GetUserMicroSummaryByEmail_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByEmail_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT u.*
    FROM [{{schema}}].[User] u
    WHERE u.[UserAreaCode] = #{userAreaCode}
      AND u.[Email] = #{email}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByEmail_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByEmail_ExecuteAsync {
    List<User> ExecuteAsync(@Param("userAreaCode") String userAreaCode, @Param("email") String email);
}
```

FILE: GetUserMicroSummaryById_Query.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryById_Query">
  <select id="Query" resultType="Shop.User">
    SELECT u.*
    FROM [{{schema}}].[User] u
    WHERE u.[UserId] = #{userId}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryById_Query.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryById_Query {
    List<User> Query(@Param("userId") int userId);
}
```

FILE: GetUserMicroSummaryByUsername_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserMicroSummaryByUsername_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT u.*
    FROM [{{schema}}].[User] u
    WHERE u.[UserAreaCode] = #{userAreaCode}
      AND u.[UniqueUsername] = #{uniqueUsername}
  </select>
</mapper>
```

FILE: GetUserMicroSummaryByUsername_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserMicroSummaryByUsername_ExecuteAsync {
    List<User> ExecuteAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetUserSummaryById_ExecuteAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUserSummaryById_ExecuteAsync">
  <select id="ExecuteAsync" resultType="Shop.User">
    SELECT u.*
    FROM [{{schema}}].[User] u
    WHERE u.[UserId] = #{userId}
  </select>
</mapper>
```

FILE: GetUserSummaryById_ExecuteAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetUserSummaryById_ExecuteAsync {
    List<User> ExecuteAsync(@Param("userId") int userId);
}
```

FILE: ValidateUserAccountVerificationByEmail_RunAdditionalValidationAsync.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ValidateUserAccountVerificationByEmail_RunAdditionalValidationAsync">
  <select id="RunAdditionalValidationAsync" resultType="java.lang.String">
    SELECT u.[Email]
    FROM [{{schema}}].[User] u
    WHERE u.[UserId] = #{userId}
  </select>
</mapper>
```

FILE: ValidateUserAccountVerificationByEmail_RunAdditionalValidationAsync.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface ValidateUserAccountVerificationByEmail_RunAdditionalValidationAsync {
    List<String> RunAdditionalValidationAsync(@Param("userId") int userId);
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact version is not known to me",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Files with no query and no entity - CofoundryDbContext.cs and all *Map.cs configuration files - produce no output file; their table, column and length facts are carried into the SQL text, which conflicts with the instruction to translate every input file, and this is the reason for the omission.",
    "Each domain class keeps the scalar properties of its C# class under their C# names (accessors) with bean-style Java fields; navigation references, collection navigations, implemented interfaces and attributes are not carried, because the mapper returns the root rows of each query.",
    "Queries with Include() return only the root rows; child rows loaded by Include are not populated, so collection navigations are not reproduced in this translation.",
    "Every mapper method returns List of the row type, including the translations of FirstOrDefault and SingleOrDefault; FirstOrDefault without ordering is translated as SELECT TOP (1) where the source has one of its own, and PK-filtered queries are left without TOP.",
    "Boolean predicates: !x is translated as column = 0 and x as column = 1; for User.IsSystemAccount, a NULL in the nullable bit column is excluded in the same way as EF's translation.",
    "WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2 are assumed (the enum is not in the excerpt); they appear as literals in the ordering and in the draft filter of the page version queries.",
    "PublishStatusQuery.Latest = 1 is assumed (not in the excerpt) and appears as a literal in the page summary query.",
    "An empty collection parameter yields the predicate 1 = 0, matching EF's translation of Contains over an empty list.",
    "Parameters are named after the values the source query uses (for example pageId, userId, id, pageDirectoryId); where the source passes an object, the value read from it is the parameter.",
    "Mapper names are the handler class name without the QueryHandler suffix, an underscore, and the name of the method holding the query; each mapper namespace equals its interface name in package Shop.",
    "Projections into classes outside the excerpt are returned as resultType map; the keys are the SQL column aliases. Bit expressions in those maps come back as 0 or 1 numbers.",
    "Scalar results use resultType java.lang.Integer or java.lang.String, and the Java interface returns List of Integer or String.",
    "Paging extensions and count-only queries are not mapped unless the count is a plain SQL query: GetPageTemplateDetailsById NumPages is translated as a COUNT over distinct page ids, equal to EF's Distinct over Page rows.",
    "Date columns map to java.time.LocalDateTime; the datetime2 values are read as stored, since the excerpt's IsUtc conversions do not change stored values.",
    "All queries are read-only and run without change tracking, as in the input (AsNoTracking) or as plain selects; the commands and the password rehash of the handlers are not translated.",
    "Not translated, because the input does not contain the query as code or the query depends on material outside the input: GetPageDirectoryEntityMicroSummariesByIdRange, GetPageVersionBlockEntityMicroSummariesByIdRange and GetPageVersionEntityMicroSummariesByIdRange (definition values come from IEntityDefinitionRepository); GetPageVersionSummariesByPageId (the page is taken through ToPagedResultAsync, an extension outside the excerpt, so no row set can be fixed without its parameters); GetRegionsAsync in GetPageRegionDetailsByPageVersionIdQueryHandler (only commented out in the input); the else branches of GetPageRenderDetailsByIdQueryHandler.QueryPageAsync, GetPageRenderSummaryByIdQueryHandler.QueryPageAsync and GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync (their filter is chosen at run time by FilterByStatus); GetCustomTemplate in GetPageVersionBlockRenderDetailsByIdQueryHandler (in-memory lookup over a type outside the excerpt).",
    "Inherited access rules: the rewritten Any clause of the input is translated as EXISTS over PageDirectoryAccessRule with the ancestor id as correlation, and the self-referencing exclusion of the directory handler is kept as a predicate.",
    "The renamed column of PageGroup.ParentGroupId is read as ParentPageGroupId in the map queries; no entity-typed query returns PageGroup or ImageAsset, so no resultMap is written for their renamed columns.",
    "Mapper documents use the MyBatis public DTD identifier; the DTD is resolved from the MyBatis jar, and the caller supplies the mappers and the classes on the class path."
  ]
}
```