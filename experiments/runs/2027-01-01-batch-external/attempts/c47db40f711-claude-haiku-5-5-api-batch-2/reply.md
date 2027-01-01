FILE: EmailDomain.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class EmailDomain {
    private int emailDomainId;
    private String name;
    private byte[] nameHash;
    private LocalDateTime createDate;

    public int getEmailDomainId() { return emailDomainId; }
    public void setEmailDomainId(int emailDomainId) { this.emailDomainId = emailDomainId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public byte[] getNameHash() { return nameHash; }
    public void setNameHash(byte[] nameHash) { this.nameHash = nameHash; }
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
    private String fileName;
    private String fileNameOnDisk;
    private String fileExtension;
    private String verificationToken;
    private int widthInPixels;
    private int heightInPixels;
    private Integer defaultAnchorLocation;
    private String title;
    private long fileSizeInBytes;
    private LocalDateTime fileUpdateDate;
    private LocalDateTime createDate;
    private int creatorId;
    private LocalDateTime updateDate;
    private int updaterId;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public String getFileNameOnDisk() { return fileNameOnDisk; }
    public void setFileNameOnDisk(String fileNameOnDisk) { this.fileNameOnDisk = fileNameOnDisk; }
    public String getFileExtension() { return fileExtension; }
    public void setFileExtension(String fileExtension) { this.fileExtension = fileExtension; }
    public String getVerificationToken() { return verificationToken; }
    public void setVerificationToken(String verificationToken) { this.verificationToken = verificationToken; }
    public int getWidthInPixels() { return widthInPixels; }
    public void setWidthInPixels(int widthInPixels) { this.widthInPixels = widthInPixels; }
    public int getHeightInPixels() { return heightInPixels; }
    public void setHeightInPixels(int heightInPixels) { this.heightInPixels = heightInPixels; }
    public Integer getDefaultAnchorLocation() { return defaultAnchorLocation; }
    public void setDefaultAnchorLocation(Integer defaultAnchorLocation) { this.defaultAnchorLocation = defaultAnchorLocation; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public long getFileSizeInBytes() { return fileSizeInBytes; }
    public void setFileSizeInBytes(long fileSizeInBytes) { this.fileSizeInBytes = fileSizeInBytes; }
    public LocalDateTime getFileUpdateDate() { return fileUpdateDate; }
    public void setFileUpdateDate(LocalDateTime fileUpdateDate) { this.fileUpdateDate = fileUpdateDate; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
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
    private String groupName;
    private Integer parentImageAssetGroupId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentImageAssetGroupId() { return parentImageAssetGroupId; }
    public void setParentImageAssetGroupId(Integer parentImageAssetGroupId) { this.parentImageAssetGroupId = parentImageAssetGroupId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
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
    private int imageAssetGroupId;
    private int ordering;
    private LocalDateTime createDate;
    private int creatorId;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getImageAssetGroupId() { return imageAssetGroupId; }
    public void setImageAssetGroupId(int imageAssetGroupId) { this.imageAssetGroupId = imageAssetGroupId; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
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
    private int tagId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getImageAssetId() { return imageAssetId; }
    public void setImageAssetId(int imageAssetId) { this.imageAssetId = imageAssetId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: Locale.java | JavaEntity
```java
package Shop;

public class Locale {
    private int localeId;
    private Integer parentLocaleId;
    private String ietfLanguageTag;
    private String localeName;
    private boolean isActive;

    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }
    public Integer getParentLocaleId() { return parentLocaleId; }
    public void setParentLocaleId(Integer parentLocaleId) { this.parentLocaleId = parentLocaleId; }
    public String getIetfLanguageTag() { return ietfLanguageTag; }
    public void setIetfLanguageTag(String ietfLanguageTag) { this.ietfLanguageTag = ietfLanguageTag; }
    public String getLocaleName() { return localeName; }
    public void setLocaleName(String localeName) { this.localeName = localeName; }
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
    private int pageDirectoryId;
    private Integer localeId;
    private String urlPath;
    private int pageTypeId;
    private String customEntityDefinitionCode;
    private String publishStatusCode;
    private LocalDateTime publishDate;
    private LocalDateTime lastPublishDate;
    private int accessRuleViolationActionId;
    private String userAreaCodeForSignInRedirect;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public Integer getLocaleId() { return localeId; }
    public void setLocaleId(Integer localeId) { this.localeId = localeId; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
    public String getCustomEntityDefinitionCode() { return customEntityDefinitionCode; }
    public void setCustomEntityDefinitionCode(String customEntityDefinitionCode) { this.customEntityDefinitionCode = customEntityDefinitionCode; }
    public String getPublishStatusCode() { return publishStatusCode; }
    public void setPublishStatusCode(String publishStatusCode) { this.publishStatusCode = publishStatusCode; }
    public LocalDateTime getPublishDate() { return publishDate; }
    public void setPublishDate(LocalDateTime publishDate) { this.publishDate = publishDate; }
    public LocalDateTime getLastPublishDate() { return lastPublishDate; }
    public void setLastPublishDate(LocalDateTime lastPublishDate) { this.lastPublishDate = lastPublishDate; }
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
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
    private int pageId;
    private String userAreaCode;
    private Integer roleId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageAccessRuleId() { return pageAccessRuleId; }
    public void setPageAccessRuleId(int pageAccessRuleId) { this.pageAccessRuleId = pageAccessRuleId; }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageBlockType.java | JavaEntity
```java
package Shop;

import java.time.LocalDateTime;

public class PageBlockType {
    private int pageBlockTypeId;
    private String name;
    private String description;
    private String fileName;
    private boolean isArchived;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }
    public String getFileName() { return fileName; }
    public void setFileName(String fileName) { this.fileName = fileName; }
    public boolean getIsArchived() { return isArchived; }
    public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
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
    private int pageBlockTypeId;
    private String name;
    private String description;
    private String fileName;
    private LocalDateTime createDate;

    public int getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(int pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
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

import java.time.LocalDateTime;

public class PageDirectory {
    private int pageDirectoryId;
    private Integer parentPageDirectoryId;
    private String name;
    private String urlPath;
    private int accessRuleViolationActionId;
    private String userAreaCodeForSignInRedirect;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public Integer getParentPageDirectoryId() { return parentPageDirectoryId; }
    public void setParentPageDirectoryId(Integer parentPageDirectoryId) { this.parentPageDirectoryId = parentPageDirectoryId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public int getAccessRuleViolationActionId() { return accessRuleViolationActionId; }
    public void setAccessRuleViolationActionId(int accessRuleViolationActionId) { this.accessRuleViolationActionId = accessRuleViolationActionId; }
    public String getUserAreaCodeForSignInRedirect() { return userAreaCodeForSignInRedirect; }
    public void setUserAreaCodeForSignInRedirect(String userAreaCodeForSignInRedirect) { this.userAreaCodeForSignInRedirect = userAreaCodeForSignInRedirect; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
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
    private int pageDirectoryId;
    private String userAreaCode;
    private Integer roleId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageDirectoryAccessRuleId() { return pageDirectoryAccessRuleId; }
    public void setPageDirectoryAccessRuleId(int pageDirectoryAccessRuleId) { this.pageDirectoryAccessRuleId = pageDirectoryAccessRuleId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public Integer getRoleId() { return roleId; }
    public void setRoleId(Integer roleId) { this.roleId = roleId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageDirectoryClosure.java | JavaEntity
```java
package Shop;

public class PageDirectoryClosure {
    private int ancestorPageDirectoryId;
    private int descendantPageDirectoryId;
    private int distance;

    public int getAncestorPageDirectoryId() { return ancestorPageDirectoryId; }
    public void setAncestorPageDirectoryId(int ancestorPageDirectoryId) { this.ancestorPageDirectoryId = ancestorPageDirectoryId; }
    public int getDescendantPageDirectoryId() { return descendantPageDirectoryId; }
    public void setDescendantPageDirectoryId(int descendantPageDirectoryId) { this.descendantPageDirectoryId = descendantPageDirectoryId; }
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
    private int pageDirectoryId;
    private int localeId;
    private String urlPath;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageDirectoryLocaleId() { return pageDirectoryLocaleId; }
    public void setPageDirectoryLocaleId(int pageDirectoryLocaleId) { this.pageDirectoryLocaleId = pageDirectoryLocaleId; }
    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public int getLocaleId() { return localeId; }
    public void setLocaleId(int localeId) { this.localeId = localeId; }
    public String getUrlPath() { return urlPath; }
    public void setUrlPath(String urlPath) { this.urlPath = urlPath; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PageDirectoryPath.java | JavaEntity
```java
package Shop;

public class PageDirectoryPath {
    private int pageDirectoryId;
    private int depth;
    private String fullUrlPath;

    public int getPageDirectoryId() { return pageDirectoryId; }
    public void setPageDirectoryId(int pageDirectoryId) { this.pageDirectoryId = pageDirectoryId; }
    public int getDepth() { return depth; }
    public void setDepth(int depth) { this.depth = depth; }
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
    private String groupName;
    private Integer parentGroupId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    public String getGroupName() { return groupName; }
    public void setGroupName(String groupName) { this.groupName = groupName; }
    public Integer getParentGroupId() { return parentGroupId; }
    public void setParentGroupId(Integer parentGroupId) { this.parentGroupId = parentGroupId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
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
    private int pageGroupId;
    private int ordering;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageGroupId() { return pageGroupId; }
    public void setPageGroupId(int pageGroupId) { this.pageGroupId = pageGroupId; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
}
```

FILE: PagePublishStatusQuery.java | JavaEntity
```java
package Shop;

public class PagePublishStatusQuery {
    private int pageId;
    private short publishStatusQueryId;
    private int pageVersionId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public short getPublishStatusQueryId() { return publishStatusQueryId; }
    public void setPublishStatusQueryId(short publishStatusQueryId) { this.publishStatusQueryId = publishStatusQueryId; }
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
    private int tagId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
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
    private int pageTypeId;
    private String fileName;
    private String fullPath;
    private String name;
    private String description;
    private String customEntityDefinitionCode;
    private String customEntityModelType;
    private boolean isArchived;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public int getPageTypeId() { return pageTypeId; }
    public void setPageTypeId(int pageTypeId) { this.pageTypeId = pageTypeId; }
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
    public boolean getIsArchived() { return isArchived; }
    public void setIsArchived(boolean isArchived) { this.isArchived = isArchived; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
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
    private int pageTemplateId;
    private String name;
    private boolean isCustomEntityRegion;
    private LocalDateTime createDate;
    private LocalDateTime updateDate;

    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
    public boolean getIsCustomEntityRegion() { return isCustomEntityRegion; }
    public void setIsCustomEntityRegion(boolean isCustomEntityRegion) { this.isCustomEntityRegion = isCustomEntityRegion; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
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
    private int pageId;
    private int pageTemplateId;
    private int displayVersion;
    private String title;
    private String metaDescription;
    private int workFlowStatusId;
    private boolean excludeFromSitemap;
    private String openGraphTitle;
    private String openGraphDescription;
    private Integer openGraphImageId;
    private LocalDateTime createDate;
    private int creatorId;

    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public int getPageId() { return pageId; }
    public void setPageId(int pageId) { this.pageId = pageId; }
    public int getPageTemplateId() { return pageTemplateId; }
    public void setPageTemplateId(int pageTemplateId) { this.pageTemplateId = pageTemplateId; }
    public int getDisplayVersion() { return displayVersion; }
    public void setDisplayVersion(int displayVersion) { this.displayVersion = displayVersion; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public String getMetaDescription() { return metaDescription; }
    public void setMetaDescription(String metaDescription) { this.metaDescription = metaDescription; }
    public int getWorkFlowStatusId() { return workFlowStatusId; }
    public void setWorkFlowStatusId(int workFlowStatusId) { this.workFlowStatusId = workFlowStatusId; }
    public boolean getExcludeFromSitemap() { return excludeFromSitemap; }
    public void setExcludeFromSitemap(boolean excludeFromSitemap) { this.excludeFromSitemap = excludeFromSitemap; }
    public String getOpenGraphTitle() { return openGraphTitle; }
    public void setOpenGraphTitle(String openGraphTitle) { this.openGraphTitle = openGraphTitle; }
    public String getOpenGraphDescription() { return openGraphDescription; }
    public void setOpenGraphDescription(String openGraphDescription) { this.openGraphDescription = openGraphDescription; }
    public Integer getOpenGraphImageId() { return openGraphImageId; }
    public void setOpenGraphImageId(Integer openGraphImageId) { this.openGraphImageId = openGraphImageId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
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
    private int pageVersionId;
    private int pageTemplateRegionId;
    private int pageBlockTypeId;
    private String serializedData;
    private int ordering;
    private Integer pageBlockTypeTemplateId;
    private LocalDateTime createDate;
    private int creatorId;
    private LocalDateTime updateDate;

    public int getPageVersionBlockId() { return pageVersionBlockId; }
    public void setPageVersionBlockId(int pageVersionBlockId) { this.pageVersionBlockId = pageVersionBlockId; }
    public int getPageVersionId() { return pageVersionId; }
    public void setPageVersionId(int pageVersionId) { this.pageVersionId = pageVersionId; }
    public int getPageTemplateRegionId() { return pageTemplateRegionId; }
    public void setPageTemplateRegionId(int pageTemplateRegionId) { this.pageTemplateRegionId = pageTemplateRegionId; }
    public int getPageBlockTypeId() { return pageBlockTypeId; }
    public void setPageBlockTypeId(int pageBlockTypeId) { this.pageBlockTypeId = pageBlockTypeId; }
    public String getSerializedData() { return serializedData; }
    public void setSerializedData(String serializedData) { this.serializedData = serializedData; }
    public int getOrdering() { return ordering; }
    public void setOrdering(int ordering) { this.ordering = ordering; }
    public Integer getPageBlockTypeTemplateId() { return pageBlockTypeTemplateId; }
    public void setPageBlockTypeTemplateId(Integer pageBlockTypeTemplateId) { this.pageBlockTypeTemplateId = pageBlockTypeTemplateId; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public int getCreatorId() { return creatorId; }
    public void setCreatorId(int creatorId) { this.creatorId = creatorId; }
    public LocalDateTime getUpdateDate() { return updateDate; }
    public void setUpdateDate(LocalDateTime updateDate) { this.updateDate = updateDate; }
}
```

FILE: Permission.java | JavaEntity
```java
package Shop;

public class Permission {
    private int permissionId;
    private String entityDefinitionCode;
    private String permissionCode;

    public int getPermissionId() { return permissionId; }
    public void setPermissionId(int permissionId) { this.permissionId = permissionId; }
    public String getEntityDefinitionCode() { return entityDefinitionCode; }
    public void setEntityDefinitionCode(String entityDefinitionCode) { this.entityDefinitionCode = entityDefinitionCode; }
    public String getPermissionCode() { return permissionCode; }
    public void setPermissionCode(String permissionCode) { this.permissionCode = permissionCode; }
}
```

FILE: Role.java | JavaEntity
```java
package Shop;

public class Role {
    private int roleId;
    private String title;
    private String roleCode;
    private String userAreaCode;

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public String getTitle() { return title; }
    public void setTitle(String title) { this.title = title; }
    public String getRoleCode() { return roleCode; }
    public void setRoleCode(String roleCode) { this.roleCode = roleCode; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
}
```

FILE: RolePermission.java | JavaEntity
```java
package Shop;

public class RolePermission {
    private int roleId;
    private int permissionId;

    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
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
    private String tagText;
    private LocalDateTime createDate;

    public int getTagId() { return tagId; }
    public void setTagId(int tagId) { this.tagId = tagId; }
    public String getTagText() { return tagText; }
    public void setTagText(String tagText) { this.tagText = tagText; }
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
    private String firstName;
    private String lastName;
    private String displayName;
    private String email;
    private String uniqueEmail;
    private String username;
    private String uniqueUsername;
    private Integer emailDomainId;
    private String password;
    private Integer passwordHashVersion;
    private String securityStamp;
    private LocalDateTime deletedDate;
    private LocalDateTime deactivatedDate;
    private LocalDateTime lastPasswordChangeDate;
    private LocalDateTime lastSignInDate;
    private LocalDateTime previousSignInDate;
    private boolean requirePasswordChange;
    private int roleId;
    private String userAreaCode;
    private boolean isSystemAccount;
    private LocalDateTime accountVerifiedDate;
    private LocalDateTime createDate;
    private Integer creatorId;

    public int getUserId() { return userId; }
    public void setUserId(int userId) { this.userId = userId; }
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
    public boolean getRequirePasswordChange() { return requirePasswordChange; }
    public void setRequirePasswordChange(boolean requirePasswordChange) { this.requirePasswordChange = requirePasswordChange; }
    public int getRoleId() { return roleId; }
    public void setRoleId(int roleId) { this.roleId = roleId; }
    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public boolean getIsSystemAccount() { return isSystemAccount; }
    public void setIsSystemAccount(boolean isSystemAccount) { this.isSystemAccount = isSystemAccount; }
    public LocalDateTime getAccountVerifiedDate() { return accountVerifiedDate; }
    public void setAccountVerifiedDate(LocalDateTime accountVerifiedDate) { this.accountVerifiedDate = accountVerifiedDate; }
    public LocalDateTime getCreateDate() { return createDate; }
    public void setCreateDate(LocalDateTime createDate) { this.createDate = createDate; }
    public Integer getCreatorId() { return creatorId; }
    public void setCreatorId(Integer creatorId) { this.creatorId = creatorId; }
}
```

FILE: UserArea.java | JavaEntity
```java
package Shop;

public class UserArea {
    private String userAreaCode;
    private String name;

    public String getUserAreaCode() { return userAreaCode; }
    public void setUserAreaCode(String userAreaCode) { this.userAreaCode = userAreaCode; }
    public String getName() { return name; }
    public void setName(String name) { this.name = name; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AuthenticateUserCredentialsQueryHandler">
  <select id="GetUserAsync" resultType="Shop.User">
    SELECT u.*
    FROM [{{schema}}].[User] u
    WHERE u.[UserAreaCode] = #{userAreaCode}
      AND u.[IsSystemAccount] = 0
      AND u.[DeletedDate] IS NULL
      AND u.[DeactivatedDate] IS NULL
      AND u.[UniqueUsername] = #{uniqueUsername}
  </select>
</mapper>
```

FILE: AuthenticateUserCredentialsQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AuthenticateUserCredentialsQueryHandler {
    List<User> GetUserAsync(@Param("userAreaCode") String userAreaCode, @Param("uniqueUsername") String uniqueUsername);
}
```

FILE: GetAllActiveLocalesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllActiveLocalesQueryHandler">
  <select id="GetAllLocales" resultType="Shop.Locale">
    SELECT l.*
    FROM [{{schema}}].[Locale] l
    WHERE l.[IsActive] = 1
    ORDER BY l.[LocaleName]
  </select>
</mapper>
```

FILE: GetAllActiveLocalesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllActiveLocalesQueryHandler {
    List<Locale> GetAllLocales();
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageBlockTypeSummariesQueryHandler">
  <select id="Query" resultType="Shop.PageBlockType">
    SELECT t.*
    FROM [{{schema}}].[PageBlockType] t
    WHERE t.[IsArchived] = 0
    ORDER BY t.[Name]
  </select>
</mapper>
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageBlockTypeSummariesQueryHandler {
    List<PageBlockType> Query();
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageTemplateMicroSummariesQueryHandler">
  <select id="GetAllPageTemplateMicroSummaries" resultType="Shop.PageTemplate">
    SELECT t.*
    FROM [{{schema}}].[PageTemplate] t
    WHERE t.[IsArchived] = 0
    ORDER BY t.[FileName]
  </select>
</mapper>
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetAllPageTemplateMicroSummariesQueryHandler {
    List<PageTemplate> GetAllPageTemplateMicroSummaries();
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAllPageGroupMicroSummariesQueryHandler">
  <select id="GetAllPageGroupMicroSummaries" resultType="map">
    SELECT g.[GroupName] AS [Name],
           g.[PageGroupId] AS [PageGroupId],
           g.[ParentPageGroupId] AS [ParentGroupId]
    FROM [{{schema}}].[PageGroup] g
    ORDER BY g.[GroupName]
  </select>
</mapper>
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetAllPageGroupMicroSummariesQueryHandler {
    List<Map<String, Object>> GetAllPageGroupMicroSummaries();
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler">
  <select id="GetPageDirectoryEntityMicroSummariesByIdRange" resultType="map">
    SELECT d.[PageDirectoryId] AS [RootEntityId],
           COALESCE(d.[Name], d.[UrlPath]) AS [RootEntityTitle]
    FROM [{{schema}}].[PageDirectory] d
    WHERE 1 = 1
    <choose>
      <when test="pageDirectoryIds == null or pageDirectoryIds.isEmpty()">
        AND 1 = 0
      </when>
      <otherwise>
        AND d.[PageDirectoryId] IN
        <foreach collection="pageDirectoryIds" item="id" open="(" separator="," close=")">
          #{id}
        </foreach>
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler {
    List<Map<String, Object>> GetPageDirectoryEntityMicroSummariesByIdRange(@Param("pageDirectoryIds") List<Integer> pageDirectoryIds);
}
```

FILE: GetPageDirectoryTreeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageDirectoryTreeQueryHandler">
  <select id="GetPageDirectoryTree" resultType="map">
    SELECT d.*,
           (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.[PageDirectoryId] = d.[PageDirectoryId]) AS [NumPages]
    FROM [{{schema}}].[PageDirectory] d
    INNER JOIN [{{schema}}].[User] c ON c.[UserId] = d.[CreatorId]
  </select>
</mapper>
```

FILE: GetPageDirectoryTreeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetPageDirectoryTreeQueryHandler {
    List<Map<String, Object>> GetPageDirectoryTree();
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRegionDetailsByPageVersionIdQueryHandler">
  <select id="GetPageVersionBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.*
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
      AND b.[PageVersionId] = #{pageVersionId}
  </select>
</mapper>
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRegionDetailsByPageVersionIdQueryHandler {
    List<PageVersionBlock> GetPageVersionBlocksAsync(@Param("pageVersionId") int pageVersionId);
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRenderDetailsByIdRangeQueryHandler">
  <select id="GetPageBlocksAsync" resultType="Shop.PageVersionBlock">
    SELECT b.*
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
    <choose>
      <when test="versionIds == null or versionIds.isEmpty()">
        AND 1 = 0
      </when>
      <otherwise>
        AND b.[PageVersionId] IN
        <foreach collection="versionIds" item="id" open="(" separator="," close=")">
          #{id}
        </foreach>
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageRenderDetailsByIdRangeQueryHandler {
    List<PageVersionBlock> GetPageBlocksAsync(@Param("versionIds") List<Integer> versionIds);
}
```

FILE: GetPageRouteLookupQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageRouteLookupQueryHandler">
  <select id="GetPagesAsync" resultType="Shop.Page">
    SELECT p.*
    FROM [{{schema}}].[Page] p
  </select>
</mapper>
```

FILE: GetPageRouteLookupQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface GetPageRouteLookupQueryHandler {
    List<Page> GetPagesAsync();
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageSummariesByIdRangeQueryHandler">
  <select id="QueryPages" resultType="Shop.Page">
    SELECT p.*
    FROM [{{schema}}].[PagePublishStatusQuery] q
    INNER JOIN [{{schema}}].[PageVersion] v ON v.[PageVersionId] = q.[PageVersionId]
    INNER JOIN [{{schema}}].[PageTemplate] t ON t.[PageTemplateId] = v.[PageTemplateId]
    INNER JOIN [{{schema}}].[Page] p ON p.[PageId] = q.[PageId]
    WHERE q.[PublishStatusQueryId] = 1
      AND t.[IsArchived] = 0
    <choose>
      <when test="pageIds == null or pageIds.isEmpty()">
        AND 1 = 0
      </when>
      <otherwise>
        AND q.[PageId] IN
        <foreach collection="pageIds" item="id" open="(" separator="," close=")">
          #{id}
        </foreach>
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageSummariesByIdRangeQueryHandler {
    List<Page> QueryPages(@Param("pageIds") List<Integer> pageIds);
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageTemplateDetailsByIdQueryHandler">
  <select id="GetPageTemplateDetailsById" resultType="Shop.PageTemplate">
    SELECT t.*
    FROM [{{schema}}].[PageTemplate] t
    WHERE t.[PageTemplateId] = #{pageTemplateId}
  </select>
</mapper>
```

FILE: GetPageTemplateDetailsByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetPageTemplateDetailsByIdQueryHandler {
    List<PageTemplate> GetPageTemplateDetailsById(@Param("pageTemplateId") int pageTemplateId);
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler">
  <select id="GetPageVersionBlockEntityMicroSummariesByIdRange" resultType="map">
    SELECT b.[PageVersionBlockId] AS [ChildEntityId],
           v.[PageId] AS [RootEntityId],
           v.[Title] AS [RootEntityTitle],
           CAST(CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.[PageVersionId] = v.[PageVersionId]) THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
    FROM [{{schema}}].[PageVersionBlock] b
    INNER JOIN [{{schema}}].[PageVersion] v ON v.[PageVersionId] = b.[PageVersionId]
    INNER JOIN [{{schema}}].[PageBlockType] t ON t.[PageBlockTypeId] = b.[PageBlockTypeId]
    WHERE t.[IsArchived] = 0
    <choose>
      <when test="pageVersionBlockIds == null or pageVersionBlockIds.isEmpty()">
        AND 1 = 0
      </when>
      <otherwise>
        AND b.[PageVersionBlockId] IN
        <foreach collection="pageVersionBlockIds" item="id" open="(" separator="," close=")">
          #{id}
        </foreach>
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler {
    List<Map<String, Object>> GetPageVersionBlockEntityMicroSummariesByIdRange(@Param("pageVersionBlockIds") List<Integer> pageVersionBlockIds);
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetPageVersionEntityMicroSummariesByIdRangeQueryHandler">
  <select id="GetPageVersionEntityMicroSummariesByIdRange" resultType="map">
    SELECT v.[PageVersionId] AS [ChildEntityId],
           v.[PageId] AS [RootEntityId],
           v.[Title] AS [RootEntityTitle],
           CAST(CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.[PageVersionId] = v.[PageVersionId]) THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
    FROM [{{schema}}].[PageVersion] v
    WHERE 1 = 1
    <choose>
      <when test="pageVersionIds == null or pageVersionIds.isEmpty()">
        AND 1 = 0
      </when>
      <otherwise>
        AND v.[PageVersionId] IN
        <foreach collection="pageVersionIds" item="id" open="(" separator="," close=")">
          #{id}
        </foreach>
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetPageVersionEntityMicroSummariesByIdRangeQueryHandler {
    List<Map<String, Object>> GetPageVersionEntityMicroSummariesByIdRange(@Param("pageVersionIds") List<Integer> pageVersionIds);
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleDetailsByRoleCodeQueryHandler">
  <select id="GetRoleCodes" resultType="map">
    SELECT r.[RoleCode] AS [RoleCode],
           r.[RoleId] AS [RoleId]
    FROM [{{schema}}].[Role] r
    WHERE r.[RoleCode] IS NOT NULL
  </select>
</mapper>
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

public interface GetRoleDetailsByRoleCodeQueryHandler {
    List<Map<String, Object>> GetRoleCodes();
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetUpdateCurrentUserCommandByIdQueryHandler">
  <select id="GetUpdateCurrentUserCommand" resultType="map">
    SELECT u.[Email] AS [Email],
           u.[FirstName] AS [FirstName],
           u.[LastName] AS [LastName]
    FROM [{{schema}}].[User] u
    WHERE u.[IsSystemAccount] = 0
      AND u.[DeletedDate] IS NULL
      AND u.[DeactivatedDate] IS NULL
      AND u.[UserId] = #{userId}
  </select>
</mapper>
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetUpdateCurrentUserCommandByIdQueryHandler {
    List<Map<String, Object>> GetUpdateCurrentUserCommand(@Param("userId") int userId);
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic (exact model version not reliably known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The translation is partial: it covers all 28 entity classes and 16 data-access queries. Not translated: GetAllPageDirectoryRoutesQueryHandler, GetAllPageGroupSummariesQueryHandler, GetPageAccessRuleSetDetailsByPageIdQueryHandler (page and inherited-rule queries), GetPageDetailsByIdQueryHandler, GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler, GetPageRenderDetailsByIdQueryHandler, GetPageRenderSummaryByIdQueryHandler, the versions, templates and access-rule queries of GetPageRouteLookupQueryHandler, GetPageVersionBlockRenderDetailsByIdQueryHandler, GetPageVersionSummariesByPageIdQueryHandler, the remaining GetUpdate*CommandByIdQueryHandler files, GetUserDetailsByIdQueryHandler, GetUserMicroSummaryByEmailQueryHandler, GetUserMicroSummaryByIdQueryHandler, GetUserMicroSummaryByUsernameQueryHandler, GetUserSummaryByIdQueryHandler and ValidateUserAccountVerificationByEmailQueryHandler. Files that only call other services (caches, mappers, repositories, permission checks) contain no data access and were not translated.",
    "CofoundryDbContext.cs and the *Map.cs configuration files produce no output: the DbContext is not mapped to MyBatis, and the Map files were used only as the source of table names, column names and the column overrides.",
    "Every table is written as [{{schema}}].[TableName] with square brackets, so the placeholder is replaced by the schema name inside brackets.",
    "Table names equal the class names. The column overrides from the maps are used: ImageAsset.DefaultAnchorLocation is column ImageCropAnchorLocationId, and PageGroup.ParentGroupId is column ParentPageGroupId (written as an alias in GetAllPageGroupMicroSummaries).",
    "Audit and other columns are assumed to have the names of their properties (CreateDate, CreatorId, UpdateDate, UpdaterId), since the audit mapping helpers are not in the input.",
    "DateTime properties are mapped to java.time.LocalDateTime, which assumes datetime2 columns. byte[] maps to varbinary, bool to bit, short to smallint, long to bigint, and nullable value types to Integer or Boolean-compatible types.",
    "Java getters of boolean properties are named getIsX (for example getIsActive) to keep the names of the input properties; MyBatis maps them through the setters, which match the column names case-insensitively.",
    "Entity classes contain only scalar properties. Navigation properties and collections are omitted because the queries return flat rows, and Include statements are not represented. Queries with Include return only the rows of the principal entity; the included rows are not returned.",
    "The SELECT x.* queries rely on the column names matching the property names. Columns without a property are ignored by MyBatis auto-mapping.",
    "Each mapper interface is named after its handler class, and each mapper method keeps the name of the source method or query (for example Query, GetUserAsync, QueryPages, GetRoleCodes). Where the source has no named method, a name was chosen (for example GetAllPageTemplateMicroSummaries, GetAllLocales).",
    "The publish status 'Latest' is assumed to have the numeric value 1 in PublishStatusQuery (used in GetPageSummariesByIdRange). This value is not in the input and must be verified; it is hard-coded because the source query has no parameter for it.",
    "FirstOrDefault and SingleOrDefault are translated as lists. The caller takes the first row. Where EF had no ordering (GetUserAsync), the row order is not defined; the unique username is assumed unique.",
    "Empty id lists produce no rows (AND 1 = 0), matching EF Contains on an empty collection; this avoids an invalid empty IN clause.",
    "Dictionary results are translated as row lists: the key is the id column, and the caller builds the dictionary. Values that the EF handler takes from C# code (EntityDefinitionName and EntityDefinitionCode from IEntityDefinitionRepository) are not in the database and are omitted from the rows.",
    "GetPageDirectoryTree keeps the extra NumPages key. The inner join to the creator user is kept to preserve the EF semantics.",
    "GetPageVersionBlockEntityMicroSummariesByIdRange and GetPageVersionEntityMicroSummariesByIdRange compute IsPreviousVersion as NOT EXISTS over PagePublishStatusQuery rows for the version, as EF's Count() == 0 does, and cast the result to bit.",
    "GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync and GetPageRenderDetailsByIdQueryHandler have unfinished code in the input (commented-out queries and undefined variables), so those parts were not translated.",
    "Paging of GetPageVersionSummariesByPageIdQuery (ToPagedResultAsync) is not in the input and was not translated.",
    "The PageBlockType, PageTemplate, PageVersionBlock and Page result types are reused for the row sets of queries that use Include, with the included rows left out.",
    "The interfaces use the package Shop and the mapper namespaces Shop.<MapperName>. Imports are limited to the ones each file uses (java.util.List, java.util.Map, org.apache.ibatis.annotations.Param).",
    "The mapper documents use the MyBatis 3.0 DTD declaration, which is resolved locally by MyBatis."
  ]
}
```