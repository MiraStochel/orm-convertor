FILE: EmailDomain.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A domain used as part of an email address i.e. the part after
/// the '@'. These are stored as "unique" email domains, whereby
/// multiple domains that resolve to the same mailboxes will only have
/// a single EmailDomain entry in the database.
/// </summary>
public class EmailDomain
{
    /// <summary>
    /// Database id of the record. Column [EmailDomainId].
    /// </summary>
    public int EmailDomainId { get; set; }

    /// <summary>
    /// The name of the domain. Column [Name].
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// An unsalted SHA256 hash representing the unique name of the domain.
    /// Column [NameHash].
    /// </summary>
    public byte[] NameHash { get; set; } = [];

    /// <summary>
    /// Date and time at which the email domain record was added
    /// to the system. Column [CreateDate].
    /// </summary>
    public DateTime CreateDate { get; set; }
}
```

FILE: ImageAsset.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Represents an image file that has been uploaded to the CMS.
/// </summary>
public class ImageAsset
{
    /// <summary>Column [ImageAssetId].</summary>
    public int ImageAssetId { get; set; }

    /// <summary>Original filename without an extension. Column [FileName].</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>File name used internally for storing the file on disk. Column [FileNameOnDisk].</summary>
    public string FileNameOnDisk { get; set; } = string.Empty;

    /// <summary>Original file extension without the leading dot. Column [FileExtension].</summary>
    public string FileExtension { get; set; } = string.Empty;

    /// <summary>Random token used to verify a file request. Column [VerificationToken].</summary>
    public string VerificationToken { get; set; } = string.Empty;

    /// <summary>The width of the image file in pixels. Column [WidthInPixels].</summary>
    public int WidthInPixels { get; set; }

    /// <summary>The height of the image file in pixels. Column [HeightInPixels].</summary>
    public int HeightInPixels { get; set; }

    /// <summary>
    /// The focal point to use when using dynamic cropping by default.
    /// Named after the column it reads ([ImageCropAnchorLocationId]); in the
    /// Entity Framework model this was the property DefaultAnchorLocation.
    /// </summary>
    public int? ImageCropAnchorLocationId { get; set; }

    /// <summary>The title or alt text for an image. Column [Title].</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Size of the image file on disk. Column [FileSizeInBytes].</summary>
    public long FileSizeInBytes { get; set; }

    /// <summary>The date the file was last updated. Column [FileUpdateDate].</summary>
    public DateTime FileUpdateDate { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int CreatorId { get; set; }

    /// <summary>Column [UpdateDate].</summary>
    public DateTime UpdateDate { get; set; }

    /// <summary>Column [UpdaterId].</summary>
    public int UpdaterId { get; set; }
}
```

FILE: ImageAssetGroup.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

[Obsolete("The image asset grouping system will be revised in an upcomming release.")]
public class ImageAssetGroup
{
    /// <summary>Column [ImageAssetGroupId].</summary>
    public int ImageAssetGroupId { get; set; }

    /// <summary>Column [GroupName].</summary>
    public string GroupName { get; set; } = string.Empty;

    /// <summary>Column [ParentImageAssetGroupId].</summary>
    public int? ParentImageAssetGroupId { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int CreatorId { get; set; }
}
```

FILE: ImageAssetGroupItem.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

[Obsolete("The image asset grouping system will be revised in an upcomming release.")]
public class ImageAssetGroupItem
{
    /// <summary>Column [ImageAssetId].</summary>
    public int ImageAssetId { get; set; }

    /// <summary>Column [ImageAssetGroupId].</summary>
    public int ImageAssetGroupId { get; set; }

    /// <summary>Column [Ordering].</summary>
    public int Ordering { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int CreatorId { get; set; }
}
```

FILE: ImageAssetTag.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetTag
{
    /// <summary>Column [ImageAssetId].</summary>
    public int ImageAssetId { get; set; }

    /// <summary>Column [TagId].</summary>
    public int TagId { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int CreatorId { get; set; }
}
```

FILE: Locale.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class Locale
{
    /// <summary>Column [LocaleId].</summary>
    public int LocaleId { get; set; }

    /// <summary>Column [ParentLocaleId].</summary>
    public int? ParentLocaleId { get; set; }

    /// <summary>Column [IETFLanguageTag].</summary>
    public string IETFLanguageTag { get; set; } = string.Empty;

    /// <summary>Column [LocaleName].</summary>
    public string LocaleName { get; set; } = string.Empty;

    /// <summary>Column [IsActive].</summary>
    public bool IsActive { get; set; }
}
```

FILE: Page.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Pages represent the dynamically navigable pages of your website.
/// </summary>
public class Page
{
    /// <summary>Column [PageId].</summary>
    public int PageId { get; set; }

    /// <summary>Column [PageDirectoryId].</summary>
    public int PageDirectoryId { get; set; }

    /// <summary>Column [LocaleId].</summary>
    public int? LocaleId { get; set; }

    /// <summary>Column [UrlPath].</summary>
    public string UrlPath { get; set; } = string.Empty;

    /// <summary>Column [PageTypeId].</summary>
    public int PageTypeId { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int CreatorId { get; set; }

    /// <summary>Column [CustomEntityDefinitionCode].</summary>
    public string? CustomEntityDefinitionCode { get; set; }

    /// <summary>Column [PublishStatusCode].</summary>
    public string PublishStatusCode { get; set; } = string.Empty;

    /// <summary>Column [PublishDate].</summary>
    public DateTime? PublishDate { get; set; }

    /// <summary>Column [AccessRuleViolationActionId].</summary>
    public int AccessRuleViolationActionId { get; set; }

    /// <summary>Column [UserAreaCodeForSignInRedirect].</summary>
    public string? UserAreaCodeForSignInRedirect { get; set; }

    /// <summary>Column [LastPublishDate].</summary>
    public DateTime? LastPublishDate { get; set; }
}
```

FILE: PageAccessRule.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Access rules used to restrict access to a website page.
/// </summary>
public class PageAccessRule
{
    /// <summary>Column [PageAccessRuleId].</summary>
    public int PageAccessRuleId { get; set; }

    /// <summary>Column [PageId].</summary>
    public int PageId { get; set; }

    /// <summary>Column [UserAreaCode].</summary>
    public string UserAreaCode { get; set; } = string.Empty;

    /// <summary>Column [RoleId].</summary>
    public int? RoleId { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int CreatorId { get; set; }
}
```

FILE: PageBlockType.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Page block types represent a type of content that can be inserted into
/// a content region of a page.
/// </summary>
public class PageBlockType
{
    /// <summary>Column [PageBlockTypeId].</summary>
    public int PageBlockTypeId { get; set; }

    /// <summary>Column [Name].</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Column [Description].</summary>
    public string? Description { get; set; }

    /// <summary>Column [FileName].</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Column [IsArchived].</summary>
    public bool IsArchived { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [UpdateDate].</summary>
    public DateTime UpdateDate { get; set; }
}
```

FILE: PageBlockTypeTemplate.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A block can optionally have display templates associated with it.
/// </summary>
public class PageBlockTypeTemplate
{
    /// <summary>Column [PageBlockTypeTemplateId].</summary>
    public int PageBlockTypeTemplateId { get; set; }

    /// <summary>Column [PageBlockTypeId].</summary>
    public int PageBlockTypeId { get; set; }

    /// <summary>Column [Name].</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Column [Description].</summary>
    public string? Description { get; set; }

    /// <summary>Column [FileName].</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }
}
```

FILE: PageDirectory.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Represents a folder in the dynamic web page heirarchy.
/// </summary>
public class PageDirectory
{
    /// <summary>Column [PageDirectoryId].</summary>
    public int PageDirectoryId { get; set; }

    /// <summary>Column [ParentPageDirectoryId].</summary>
    public int? ParentPageDirectoryId { get; set; }

    /// <summary>Column [Name].</summary>
    public string? Name { get; set; }

    /// <summary>Column [UrlPath].</summary>
    public string UrlPath { get; set; } = string.Empty;

    /// <summary>Column [AccessRuleViolationActionId].</summary>
    public int AccessRuleViolationActionId { get; set; }

    /// <summary>Column [UserAreaCodeForSignInRedirect].</summary>
    public string? UserAreaCodeForSignInRedirect { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Access rules used to restrict access to a website resource at page
/// directory level.
/// </summary>
public class PageDirectoryAccessRule
{
    /// <summary>Column [PageDirectoryAccessRuleId].</summary>
    public int PageDirectoryAccessRuleId { get; set; }

    /// <summary>Column [PageDirectoryId].</summary>
    public int PageDirectoryId { get; set; }

    /// <summary>Column [UserAreaCode].</summary>
    public string UserAreaCode { get; set; } = string.Empty;

    /// <summary>Column [RoleId].</summary>
    public int? RoleId { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryClosure.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A "closure table" for the page directory heirarchy structure.
/// </summary>
public class PageDirectoryClosure
{
    /// <summary>Column [AncestorPageDirectoryId].</summary>
    public int AncestorPageDirectoryId { get; set; }

    /// <summary>Column [DescendantPageDirectoryId].</summary>
    public int DescendantPageDirectoryId { get; set; }

    /// <summary>Column [Distance].</summary>
    public int Distance { get; set; }
}
```

FILE: PageDirectoryLocale.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryLocale
{
    /// <summary>Column [PageDirectoryLocaleId].</summary>
    public int PageDirectoryLocaleId { get; set; }

    /// <summary>Column [PageDirectoryId].</summary>
    public int PageDirectoryId { get; set; }

    /// <summary>Column [LocaleId].</summary>
    public int LocaleId { get; set; }

    /// <summary>Column [UrlPath].</summary>
    public string UrlPath { get; set; } = string.Empty;

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryPath.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Information about the full directory path and it's position in the
/// directory heirachy.
/// </summary>
public class PageDirectoryPath
{
    /// <summary>Column [PageDirectoryId].</summary>
    public int PageDirectoryId { get; set; }

    /// <summary>Column [Depth].</summary>
    public int Depth { get; set; }

    /// <summary>Column [FullUrlPath].</summary>
    public string FullUrlPath { get; set; } = string.Empty;
}
```

FILE: PageGroup.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

[Obsolete("The page grouping system will be revised in an upcomming release.")]
public class PageGroup
{
    /// <summary>Column [PageGroupId].</summary>
    public int PageGroupId { get; set; }

    /// <summary>Column [GroupName].</summary>
    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Named after the column it reads ([ParentPageGroupId]); in the Entity
    /// Framework model this was the property ParentGroupId.
    /// </summary>
    public int? ParentPageGroupId { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int CreatorId { get; set; }
}
```

FILE: PageGroupItem.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

[Obsolete("The page grouping system will be revised in an upcomming release.")]
public class PageGroupItem
{
    /// <summary>Column [PageId].</summary>
    public int PageId { get; set; }

    /// <summary>Column [PageGroupId].</summary>
    public int PageGroupId { get; set; }

    /// <summary>Column [Ordering].</summary>
    public int Ordering { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int CreatorId { get; set; }
}
```

FILE: PagePublishStatusQuery.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Lookup cache used for quickly finding the correct version for a
/// specific publish status query.
/// </summary>
public class PagePublishStatusQuery
{
    /// <summary>Column [PageId].</summary>
    public int PageId { get; set; }

    /// <summary>Column [PublishStatusQueryId].</summary>
    public short PublishStatusQueryId { get; set; }

    /// <summary>Column [PageVersionId].</summary>
    public int PageVersionId { get; set; }
}
```

FILE: PageTag.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageTag
{
    /// <summary>Column [PageId].</summary>
    public int PageId { get; set; }

    /// <summary>Column [TagId].</summary>
    public int TagId { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int CreatorId { get; set; }
}
```

FILE: PageTemplate.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A Page Template represents a physical view template file and is used
/// by a Page to render out content.
/// </summary>
public class PageTemplate
{
    /// <summary>Column [PageTemplateId].</summary>
    public int PageTemplateId { get; set; }

    /// <summary>Column [PageTypeId].</summary>
    public int PageTypeId { get; set; }

    /// <summary>Column [FileName].</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Column [FullPath].</summary>
    public string FullPath { get; set; } = string.Empty;

    /// <summary>Column [Name].</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Column [Description].</summary>
    public string? Description { get; set; }

    /// <summary>Column [CustomEntityDefinitionCode].</summary>
    public string? CustomEntityDefinitionCode { get; set; }

    /// <summary>Column [CustomEntityModelType].</summary>
    public string? CustomEntityModelType { get; set; }

    /// <summary>Column [IsArchived].</summary>
    public bool IsArchived { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [UpdateDate].</summary>
    public DateTime UpdateDate { get; set; }
}
```

FILE: PageTemplateRegion.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Regions of a page template where page blocks can be placed.
/// </summary>
public class PageTemplateRegion
{
    /// <summary>Column [PageTemplateRegionId].</summary>
    public int PageTemplateRegionId { get; set; }

    /// <summary>Column [PageTemplateId].</summary>
    public int PageTemplateId { get; set; }

    /// <summary>Column [Name].</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Column [IsCustomEntityRegion].</summary>
    public bool IsCustomEntityRegion { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [UpdateDate].</summary>
    public DateTime UpdateDate { get; set; }
}
```

FILE: PageVersion.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Pages are a versioned entity and therefore have many page version records.
/// </summary>
public class PageVersion
{
    /// <summary>Column [PageVersionId].</summary>
    public int PageVersionId { get; set; }

    /// <summary>Column [PageId].</summary>
    public int PageId { get; set; }

    /// <summary>Column [PageTemplateId].</summary>
    public int PageTemplateId { get; set; }

    /// <summary>Column [Title].</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Column [MetaDescription].</summary>
    public string? MetaDescription { get; set; }

    /// <summary>Column [WorkFlowStatusId].</summary>
    public int WorkFlowStatusId { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int CreatorId { get; set; }

    /// <summary>Column [ExcludeFromSitemap].</summary>
    public bool ExcludeFromSitemap { get; set; }

    /// <summary>Column [OpenGraphTitle].</summary>
    public string? OpenGraphTitle { get; set; }

    /// <summary>Column [OpenGraphDescription].</summary>
    public string? OpenGraphDescription { get; set; }

    /// <summary>Column [OpenGraphImageId].</summary>
    public int? OpenGraphImageId { get; set; }

    /// <summary>Column [DisplayVersion].</summary>
    public int DisplayVersion { get; set; }
}
```

FILE: PageVersionBlock.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Page block data for a specific page version.
/// </summary>
public class PageVersionBlock
{
    /// <summary>Column [PageVersionBlockId].</summary>
    public int PageVersionBlockId { get; set; }

    /// <summary>Column [PageVersionId].</summary>
    public int PageVersionId { get; set; }

    /// <summary>Column [PageTemplateRegionId].</summary>
    public int PageTemplateRegionId { get; set; }

    /// <summary>Column [PageBlockTypeId].</summary>
    public int PageBlockTypeId { get; set; }

    /// <summary>Column [SerializedData].</summary>
    public string SerializedData { get; set; } = string.Empty;

    /// <summary>Column [Ordering].</summary>
    public int Ordering { get; set; }

    /// <summary>Column [PageBlockTypeTemplateId].</summary>
    public int? PageBlockTypeTemplateId { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int CreatorId { get; set; }

    /// <summary>Column [UpdateDate].</summary>
    public DateTime UpdateDate { get; set; }
}
```

FILE: Permission.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// A permission represents an type action a user can be permitted to perform.
/// </summary>
public class Permission
{
    /// <summary>Column [PermissionId].</summary>
    public int PermissionId { get; set; }

    /// <summary>Column [EntityDefinitionCode].</summary>
    public string? EntityDefinitionCode { get; set; }

    /// <summary>Column [PermissionCode].</summary>
    public string PermissionCode { get; set; } = string.Empty;
}
```

FILE: Role.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Roles are an assignable collection of permissions.
/// </summary>
public class Role
{
    /// <summary>Column [RoleId].</summary>
    public int RoleId { get; set; }

    /// <summary>Column [Title].</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Column [RoleCode].</summary>
    public string? RoleCode { get; set; }

    /// <summary>Column [UserAreaCode].</summary>
    public string UserAreaCode { get; set; } = string.Empty;
}
```

FILE: RolePermission.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class RolePermission
{
    /// <summary>Column [RoleId].</summary>
    public int RoleId { get; set; }

    /// <summary>Column [PermissionId].</summary>
    public int PermissionId { get; set; }
}
```

FILE: Tag.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class Tag
{
    /// <summary>Column [TagId].</summary>
    public int TagId { get; set; }

    /// <summary>Column [TagText].</summary>
    public string TagText { get; set; } = string.Empty;

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }
}
```

FILE: User.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Represents a user in the Cofoundry custom identity system.
/// </summary>
public class User
{
    /// <summary>Column [UserId].</summary>
    public int UserId { get; set; }

    /// <summary>Column [FirstName].</summary>
    public string? FirstName { get; set; }

    /// <summary>Column [LastName].</summary>
    public string? LastName { get; set; }

    /// <summary>Column [DisplayName].</summary>
    public string? DisplayName { get; set; }

    /// <summary>Column [Email].</summary>
    public string? Email { get; set; }

    /// <summary>Column [UniqueEmail].</summary>
    public string? UniqueEmail { get; set; }

    /// <summary>Column [Username].</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>Column [UniqueUsername].</summary>
    public string UniqueUsername { get; set; } = string.Empty;

    /// <summary>Column [EmailDomainId].</summary>
    public int? EmailDomainId { get; set; }

    /// <summary>Column [Password].</summary>
    public string? Password { get; set; }

    /// <summary>Column [PasswordHashVersion].</summary>
    public int? PasswordHashVersion { get; set; }

    /// <summary>Column [SecurityStamp].</summary>
    public string SecurityStamp { get; set; } = string.Empty;

    /// <summary>Column [DeletedDate].</summary>
    public DateTime? DeletedDate { get; set; }

    /// <summary>Column [DeactivatedDate].</summary>
    public DateTime? DeactivatedDate { get; set; }

    /// <summary>Column [LastPasswordChangeDate].</summary>
    public DateTime LastPasswordChangeDate { get; set; }

    /// <summary>Column [LastSignInDate].</summary>
    public DateTime? LastSignInDate { get; set; }

    /// <summary>Column [PreviousSignInDate].</summary>
    public DateTime? PreviousSignInDate { get; set; }

    /// <summary>Column [RequirePasswordChange].</summary>
    public bool RequirePasswordChange { get; set; }

    /// <summary>Column [RoleId].</summary>
    public int RoleId { get; set; }

    /// <summary>Column [UserAreaCode].</summary>
    public string UserAreaCode { get; set; } = string.Empty;

    /// <summary>Column [IsSystemAccount].</summary>
    public bool IsSystemAccount { get; set; }

    /// <summary>Column [AccountVerifiedDate].</summary>
    public DateTime? AccountVerifiedDate { get; set; }

    /// <summary>Column [CreateDate].</summary>
    public DateTime CreateDate { get; set; }

    /// <summary>Column [CreatorId].</summary>
    public int? CreatorId { get; set; }
}
```

FILE: UserArea.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

/// <summary>
/// Users can be partitioned into different 'User Areas'.
/// </summary>
public class UserArea
{
    /// <summary>Column [UserAreaCode].</summary>
    public string UserAreaCode { get; set; } = string.Empty;

    /// <summary>Column [Name].</summary>
    public string Name { get; set; } = string.Empty;
}
```

FILE: AuthenticateUserCredentialsQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Finds the user row used to validate sign-in credentials in a user area:
/// only accounts that are not the system account and are neither deleted nor
/// deactivated are returned.
/// </summary>
public static class AuthenticateUserCredentialsQuery
{
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
SELECT
    [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email],
    [u].[UniqueEmail], [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId],
    [u].[Password], [u].[PasswordHashVersion], [u].[SecurityStamp], [u].[DeletedDate],
    [u].[DeactivatedDate], [u].[LastPasswordChangeDate], [u].[LastSignInDate],
    [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId], [u].[UserAreaCode],
    [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
FROM {{schema}}.[User] AS [u]
WHERE [u].[UserAreaCode] = @userAreaCode
    AND [u].[IsSystemAccount] = 0
    AND [u].[DeletedDate] IS NULL
    AND [u].[DeactivatedDate] IS NULL
    AND [u].[UniqueUsername] = @uniqueUsername;";

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// All active locales ordered by locale name.
/// </summary>
public static class GetAllActiveLocalesQuery
{
    public static List<Locale> Execute(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [l].[LocaleId], [l].[ParentLocaleId], [l].[IETFLanguageTag], [l].[LocaleName], [l].[IsActive]
FROM {{schema}}.[Locale] AS [l]
WHERE [l].[IsActive] = 1
ORDER BY [l].[LocaleName];";

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// All page block types that are not archived, ordered by name.
/// </summary>
public static class GetAllPageBlockTypeSummariesQuery
{
    public static List<PageBlockType> Execute(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [p].[PageBlockTypeId], [p].[Name], [p].[Description], [p].[FileName],
    [p].[IsArchived], [p].[CreateDate], [p].[UpdateDate]
FROM {{schema}}.[PageBlockType] AS [p]
WHERE [p].[IsArchived] = 0
ORDER BY [p].[Name];";

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// All page directories.
/// </summary>
public static class GetAllPageDirectoryRoutesQuery
{
    public static List<PageDirectory> Execute(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
    [d].[CreateDate], [d].[CreatorId], [d].[AccessRuleViolationActionId],
    [d].[UserAreaCodeForSignInRedirect]
FROM {{schema}}.[PageDirectory] AS [d];";

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Page groups projected as micro summaries (Name, PageGroupId, ParentGroupId),
/// ordered by group name.
/// </summary>
public static class GetAllPageGroupMicroSummariesQuery
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [g].[GroupName] AS [Name],
    [g].[PageGroupId] AS [PageGroupId],
    [g].[ParentPageGroupId] AS [ParentGroupId]
FROM {{schema}}.[PageGroup] AS [g]
ORDER BY [g].[GroupName];";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Page groups with the number of pages in each group, ordered by group name.
/// </summary>
public static class GetAllPageGroupSummariesQuery
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [g].[PageGroupId], [g].[GroupName], [g].[ParentPageGroupId],
    [g].[CreateDate], [g].[CreatorId],
    (SELECT COUNT(1)
        FROM {{schema}}.[PageGroupItem] AS [i]
        WHERE [i].[PageGroupId] = [g].[PageGroupId]) AS [NumPages]
FROM {{schema}}.[PageGroup] AS [g]
ORDER BY [g].[GroupName];";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// All page templates that are not archived, ordered by file name.
/// </summary>
public static class GetAllPageTemplateMicroSummariesQuery
{
    public static List<PageTemplate> Execute(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [p].[PageTemplateId], [p].[PageTypeId], [p].[FileName], [p].[FullPath], [p].[Name],
    [p].[Description], [p].[CustomEntityDefinitionCode], [p].[CustomEntityModelType],
    [p].[IsArchived], [p].[CreateDate], [p].[UpdateDate]
FROM {{schema}}.[PageTemplate] AS [p]
WHERE [p].[IsArchived] = 0
ORDER BY [p].[FileName];";

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The page identified by the id; the access rules configured on it are read
/// from {{schema}}.[PageAccessRule] by the caller.
/// </summary>
public static class GetPageAccessRuleSetDetailsByPageIdQuery
{
    public static List<Page> Execute(IDbConnection connection, int pageId)
    {
        const string sql = @"
SELECT
    [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
    [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
    [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
    [p].[LastPublishDate]
FROM {{schema}}.[Page] AS [p]
WHERE [p].[PageId] = @pageId;";

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The versions of a page whose template is not archived, ordered with the
/// draft version first, then the published version, then by create date.
/// </summary>
public static class GetPageDetailsByIdQuery
{
    public static List<PageVersion> Execute(IDbConnection connection, int pageId)
    {
        const string sql = @"
SELECT
    [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title], [v].[MetaDescription],
    [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId], [v].[ExcludeFromSitemap],
    [v].[OpenGraphTitle], [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
FROM {{schema}}.[PageVersion] AS [v]
INNER JOIN {{schema}}.[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
WHERE [t].[IsArchived] = 0
    AND [v].[PageId] = @pageId
ORDER BY
    CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
    CASE WHEN [v].[WorkFlowStatusId] = 2 THEN 1 ELSE 0 END DESC,
    [v].[CreateDate] DESC;";

        return connection.Query<PageVersion>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The page directory identified by the id; its access rules are read from
/// {{schema}}.[PageDirectoryAccessRule] by the caller.
/// </summary>
public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery
{
    public static List<PageDirectory> Execute(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
SELECT
    [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
    [d].[CreateDate], [d].[CreatorId], [d].[AccessRuleViolationActionId],
    [d].[UserAreaCodeForSignInRedirect]
FROM {{schema}}.[PageDirectory] AS [d]
WHERE [d].[PageDirectoryId] = @pageDirectoryId;";

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Page directories in an id range projected as root entity micro summaries.
/// The entity definition name and code are supplied by the caller from the
/// entity definition repository and are not columns.
/// </summary>
public static class GetPageDirectoryEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        const string sql = @"
SELECT
    [d].[PageDirectoryId] AS [RootEntityId],
    ISNULL([d].[Name], [d].[UrlPath]) AS [RootEntityTitle]
FROM {{schema}}.[PageDirectory] AS [d]
WHERE [d].[PageDirectoryId] IN @pageDirectoryIds;";

        return connection.Query<dynamic>(sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// All page directories with their creator and the number of pages in each
/// directory.
/// </summary>
public static class GetPageDirectoryTreeQuery
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
    [d].[CreateDate], [d].[CreatorId], [d].[AccessRuleViolationActionId],
    [d].[UserAreaCodeForSignInRedirect],
    [c].[UserId] AS [CreatorUserId],
    [c].[FirstName] AS [CreatorFirstName],
    [c].[LastName] AS [CreatorLastName],
    [c].[Email] AS [CreatorEmail],
    [c].[Username] AS [CreatorUsername],
    [c].[DisplayName] AS [CreatorDisplayName],
    (SELECT COUNT(1)
        FROM {{schema}}.[Page] AS [p]
        WHERE [p].[PageDirectoryId] = [d].[PageDirectoryId]) AS [NumPages]
FROM {{schema}}.[PageDirectory] AS [d]
LEFT JOIN {{schema}}.[User] AS [c] ON [c].[UserId] = [d].[CreatorId];";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// All page version blocks of a specific page version whose block type is not
/// archived.
/// </summary>
public static class GetPageRegionDetailsByPageVersionIdQuery
{
    public static List<PageVersionBlock> Execute(IDbConnection connection, int pageVersionId)
    {
        const string sql = @"
SELECT
    [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
    [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate],
    [b].[CreatorId], [b].[UpdateDate]
FROM {{schema}}.[PageVersionBlock] AS [b]
INNER JOIN {{schema}}.[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
WHERE [t].[IsArchived] = 0
    AND [b].[PageVersionId] = @pageVersionId;";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A specific page version whose page template is not archived.
/// </summary>
public static class GetPageRenderDetailsByIdQuery
{
    public static List<PageVersion> Execute(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = @"
SELECT
    [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title], [v].[MetaDescription],
    [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId], [v].[ExcludeFromSitemap],
    [v].[OpenGraphTitle], [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
FROM {{schema}}.[PageVersion] AS [v]
INNER JOIN {{schema}}.[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
WHERE [t].[IsArchived] = 0
    AND [v].[PageId] = @pageId
    AND [v].[PageVersionId] = @pageVersionId;";

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// All page version blocks of a range of page versions whose block type is not
/// archived.
/// </summary>
public static class GetPageRenderDetailsByIdRangeQuery
{
    public static List<PageVersionBlock> Execute(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = @"
SELECT
    [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
    [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate],
    [b].[CreatorId], [b].[UpdateDate]
FROM {{schema}}.[PageVersionBlock] AS [b]
INNER JOIN {{schema}}.[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
WHERE [t].[IsArchived] = 0
    AND [b].[PageVersionId] IN @pageVersionIds;";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A specific page version whose page template is not archived.
/// </summary>
public static class GetPageRenderSummaryByIdQuery
{
    public static List<PageVersion> Execute(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = @"
SELECT
    [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title], [v].[MetaDescription],
    [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId], [v].[ExcludeFromSitemap],
    [v].[OpenGraphTitle], [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
FROM {{schema}}.[PageVersion] AS [v]
INNER JOIN {{schema}}.[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
WHERE [t].[IsArchived] = 0
    AND [v].[PageId] = @pageId
    AND [v].[PageVersionId] = @pageVersionId;";

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// All pages. The page access rules of each page are read from
/// {{schema}}.[PageAccessRule] by the caller.
/// </summary>
public static class GetPageRouteLookupQuery
{
    public static List<Page> Execute(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
    [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
    [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
    [p].[LastPublishDate]
FROM {{schema}}.[Page] AS [p];";

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The pages referenced by the 'Latest' publish status query lookup rows
/// (PublishStatusQueryId = 0) whose page version template is not archived and
/// whose id is in the given range.
/// </summary>
public static class GetPageSummariesByIdRangeQuery
{
    public static List<Page> Execute(IDbConnection connection, IEnumerable<int> pageIds)
    {
        const string sql = @"
SELECT
    [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
    [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
    [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
    [p].[LastPublishDate]
FROM {{schema}}.[PagePublishStatusQuery] AS [s]
INNER JOIN {{schema}}.[Page] AS [p] ON [p].[PageId] = [s].[PageId]
INNER JOIN {{schema}}.[PageVersion] AS [v] ON [v].[PageVersionId] = [s].[PageVersionId]
INNER JOIN {{schema}}.[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
WHERE [s].[PublishStatusQueryId] = 0
    AND [t].[IsArchived] = 0
    AND [p].[PageId] IN @pageIds;";

        return connection.Query<Page>(sql, new { pageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A page template by id. Its regions are read from
/// {{schema}}.[PageTemplateRegion] by the caller.
/// </summary>
public static class GetPageTemplateDetailsByIdQuery
{
    public static List<PageTemplate> Execute(IDbConnection connection, int pageTemplateId)
    {
        const string sql = @"
SELECT
    [p].[PageTemplateId], [p].[PageTypeId], [p].[FileName], [p].[FullPath], [p].[Name],
    [p].[Description], [p].[CustomEntityDefinitionCode], [p].[CustomEntityModelType],
    [p].[IsArchived], [p].[CreateDate], [p].[UpdateDate]
FROM {{schema}}.[PageTemplate] AS [p]
WHERE [p].[PageTemplateId] = @pageTemplateId;";

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Page version blocks in an id range whose block type is not archived,
/// projected as child entity micro summaries.
/// </summary>
public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = @"
SELECT
    [b].[PageVersionBlockId] AS [ChildEntityId],
    [v].[PageId] AS [RootEntityId],
    [v].[Title] AS [RootEntityTitle],
    CASE WHEN NOT EXISTS (
        SELECT 1 FROM {{schema}}.[PagePublishStatusQuery] AS [q]
        WHERE [q].[PageVersionId] = [v].[PageVersionId])
        THEN 1 ELSE 0 END AS [IsPreviousVersion]
FROM {{schema}}.[PageVersionBlock] AS [b]
INNER JOIN {{schema}}.[PageVersion] AS [v] ON [v].[PageVersionId] = [b].[PageVersionId]
INNER JOIN {{schema}}.[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
WHERE [t].[IsArchived] = 0
    AND [b].[PageVersionBlockId] IN @pageVersionBlockIds;";

        return connection.Query<dynamic>(sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A single page version block whose block type is not archived, together with
/// the file name of its block type.
/// </summary>
public static class GetPageVersionBlockRenderDetailsByIdQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = @"
SELECT
    [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
    [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate],
    [b].[CreatorId], [b].[UpdateDate],
    [t].[FileName] AS [BlockTypeFileName]
FROM {{schema}}.[PageVersionBlock] AS [b]
INNER JOIN {{schema}}.[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
WHERE [t].[IsArchived] = 0
    AND [b].[PageVersionBlockId] = @pageVersionBlockId;";

        return connection.Query<dynamic>(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Page versions in an id range projected as child entity micro summaries.
/// </summary>
public static class GetPageVersionEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = @"
SELECT
    [v].[PageVersionId] AS [ChildEntityId],
    [v].[PageId] AS [RootEntityId],
    [v].[Title] AS [RootEntityTitle],
    CASE WHEN NOT EXISTS (
        SELECT 1 FROM {{schema}}.[PagePublishStatusQuery] AS [q]
        WHERE [q].[PageVersionId] = [v].[PageVersionId])
        THEN 1 ELSE 0 END AS [IsPreviousVersion]
FROM {{schema}}.[PageVersion] AS [v]
WHERE [v].[PageVersionId] IN @pageVersionIds;";

        return connection.Query<dynamic>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The versions of a page whose template is not archived, ordered historically
/// with the draft version first.
/// </summary>
public static class GetPageVersionSummariesByPageIdQuery
{
    public static List<PageVersion> Execute(IDbConnection connection, int pageId)
    {
        const string sql = @"
SELECT
    [v].[PageVersionId], [v].[PageId], [v].[PageTemplateId], [v].[Title], [v].[MetaDescription],
    [v].[WorkFlowStatusId], [v].[CreateDate], [v].[CreatorId], [v].[ExcludeFromSitemap],
    [v].[OpenGraphTitle], [v].[OpenGraphDescription], [v].[OpenGraphImageId], [v].[DisplayVersion]
FROM {{schema}}.[PageVersion] AS [v]
INNER JOIN {{schema}}.[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
WHERE [t].[IsArchived] = 0
    AND [v].[PageId] = @pageId
ORDER BY
    CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC,
    [v].[CreateDate] DESC;";

        return connection.Query<PageVersion>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The role code to role id lookup for all roles that have a role code.
/// </summary>
public static class GetRoleDetailsByRoleCodeQuery
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = @"
SELECT
    [r].[RoleCode],
    [r].[RoleId]
FROM {{schema}}.[Role] AS [r]
WHERE [r].[RoleCode] IS NOT NULL;";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The e-mail, first name and last name of the signed-in user, which must not
/// be the system account, deleted or deactivated.
/// </summary>
public static class GetUpdateCurrentUserCommandByIdQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT
    [u].[Email],
    [u].[FirstName],
    [u].[LastName]
FROM {{schema}}.[User] AS [u]
WHERE [u].[IsSystemAccount] = 0
    AND [u].[DeletedDate] IS NULL
    AND [u].[DeactivatedDate] IS NULL
    AND [u].[UserId] = @userId;";

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A page by id. Its access rules are read from {{schema}}.[PageAccessRule] by
/// the caller.
/// </summary>
public static class GetUpdatePageAccessRuleSetCommandByIdQuery
{
    public static List<Page> Execute(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT
    [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
    [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
    [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
    [p].[LastPublishDate]
FROM {{schema}}.[Page] AS [p]
WHERE [p].[PageId] = @id;";

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A page by id. The tag texts of the page are read from
/// {{schema}}.[PageTag] joined to {{schema}}.[Tag] by the caller.
/// </summary>
public static class GetUpdatePageCommandByIdQuery
{
    public static List<Page> Execute(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT
    [p].[PageId], [p].[PageDirectoryId], [p].[LocaleId], [p].[UrlPath], [p].[PageTypeId],
    [p].[CreateDate], [p].[CreatorId], [p].[CustomEntityDefinitionCode], [p].[PublishStatusCode],
    [p].[PublishDate], [p].[AccessRuleViolationActionId], [p].[UserAreaCodeForSignInRedirect],
    [p].[LastPublishDate]
FROM {{schema}}.[Page] AS [p]
WHERE [p].[PageId] = @id;";

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A page directory by id. Its access rules are read from
/// {{schema}}.[PageDirectoryAccessRule] by the caller.
/// </summary>
public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery
{
    public static List<PageDirectory> Execute(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT
    [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
    [d].[CreateDate], [d].[CreatorId], [d].[AccessRuleViolationActionId],
    [d].[UserAreaCodeForSignInRedirect]
FROM {{schema}}.[PageDirectory] AS [d]
WHERE [d].[PageDirectoryId] = @id;";

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A page directory by id.
/// </summary>
public static class GetUpdatePageDirectoryCommandByIdQuery
{
    public static List<PageDirectory> Execute(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT
    [d].[PageDirectoryId], [d].[ParentPageDirectoryId], [d].[Name], [d].[UrlPath],
    [d].[CreateDate], [d].[CreatorId], [d].[AccessRuleViolationActionId],
    [d].[UserAreaCodeForSignInRedirect]
FROM {{schema}}.[PageDirectory] AS [d]
WHERE [d].[PageDirectoryId] = @id;";

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The draft version (WorkFlowStatusId = 1) of a page whose template is not
/// archived, projected as the patchable command values.
/// </summary>
public static class GetUpdatePageDraftVersionCommandByIdQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT
    [v].[MetaDescription],
    [v].[OpenGraphDescription],
    [v].[OpenGraphImageId],
    [v].[OpenGraphTitle],
    [v].[PageId],
    CASE WHEN [v].[ExcludeFromSitemap] = 1 THEN 0 ELSE 1 END AS [ShowInSiteMap],
    [v].[Title]
FROM {{schema}}.[PageVersion] AS [v]
INNER JOIN {{schema}}.[PageTemplate] AS [t] ON [t].[PageTemplateId] = [v].[PageTemplateId]
WHERE [t].[IsArchived] = 0
    AND [v].[PageId] = @id
    AND [v].[WorkFlowStatusId] = 1;";

        return connection.Query<dynamic>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A single page version block whose block type is not archived, together with
/// the file name of its block type.
/// </summary>
public static class GetUpdatePageVersionBlockCommandByIdQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT
    [b].[PageVersionBlockId], [b].[PageVersionId], [b].[PageTemplateRegionId], [b].[PageBlockTypeId],
    [b].[SerializedData], [b].[Ordering], [b].[PageBlockTypeTemplateId], [b].[CreateDate],
    [b].[CreatorId], [b].[UpdateDate],
    [t].[FileName] AS [BlockTypeFileName]
FROM {{schema}}.[PageVersionBlock] AS [b]
INNER JOIN {{schema}}.[PageBlockType] AS [t] ON [t].[PageBlockTypeId] = [b].[PageBlockTypeId]
WHERE [t].[IsArchived] = 0
    AND [b].[PageVersionBlockId] = @id;";

        return connection.Query<dynamic>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A user by id that is not deleted and not the system account.
/// </summary>
public static class GetUpdateUserCommandByIdQuery
{
    public static List<User> Execute(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT
    [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email],
    [u].[UniqueEmail], [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId],
    [u].[Password], [u].[PasswordHashVersion], [u].[SecurityStamp], [u].[DeletedDate],
    [u].[DeactivatedDate], [u].[LastPasswordChangeDate], [u].[LastSignInDate],
    [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId], [u].[UserAreaCode],
    [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
FROM {{schema}}.[User] AS [u]
WHERE [u].[DeletedDate] IS NULL
    AND [u].[IsSystemAccount] = 0
    AND [u].[UserId] = @id;";

        return connection.Query<User>(sql, new { id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A user by database id.
/// </summary>
public static class GetUserDetailsByIdQuery
{
    public static List<User> Execute(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT
    [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email],
    [u].[UniqueEmail], [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId],
    [u].[Password], [u].[PasswordHashVersion], [u].[SecurityStamp], [u].[DeletedDate],
    [u].[DeactivatedDate], [u].[LastPasswordChangeDate], [u].[LastSignInDate],
    [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId], [u].[UserAreaCode],
    [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
FROM {{schema}}.[User] AS [u]
WHERE [u].[UserId] = @userId;";

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A user in a user area with a specific e-mail address.
/// </summary>
public static class GetUserMicroSummaryByEmailQuery
{
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = @"
SELECT
    [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email],
    [u].[UniqueEmail], [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId],
    [u].[Password], [u].[PasswordHashVersion], [u].[SecurityStamp], [u].[DeletedDate],
    [u].[DeactivatedDate], [u].[LastPasswordChangeDate], [u].[LastSignInDate],
    [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId], [u].[UserAreaCode],
    [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
FROM {{schema}}.[User] AS [u]
WHERE [u].[UserAreaCode] = @userAreaCode
    AND [u].[Email] = @email;";

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A user by database id.
/// </summary>
public static class GetUserMicroSummaryByIdQuery
{
    public static List<User> Execute(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT
    [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email],
    [u].[UniqueEmail], [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId],
    [u].[Password], [u].[PasswordHashVersion], [u].[SecurityStamp], [u].[DeletedDate],
    [u].[DeactivatedDate], [u].[LastPasswordChangeDate], [u].[LastSignInDate],
    [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId], [u].[UserAreaCode],
    [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
FROM {{schema}}.[User] AS [u]
WHERE [u].[UserId] = @userId;";

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A user in a user area with a specific (uniquified) username.
/// </summary>
public static class GetUserMicroSummaryByUsernameQuery
{
    public static List<User> Execute(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
SELECT
    [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email],
    [u].[UniqueEmail], [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId],
    [u].[Password], [u].[PasswordHashVersion], [u].[SecurityStamp], [u].[DeletedDate],
    [u].[DeactivatedDate], [u].[LastPasswordChangeDate], [u].[LastSignInDate],
    [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId], [u].[UserAreaCode],
    [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
FROM {{schema}}.[User] AS [u]
WHERE [u].[UserAreaCode] = @userAreaCode
    AND [u].[UniqueUsername] = @uniqueUsername;";

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// A user by database id.
/// </summary>
public static class GetUserSummaryByIdQuery
{
    public static List<User> Execute(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT
    [u].[UserId], [u].[FirstName], [u].[LastName], [u].[DisplayName], [u].[Email],
    [u].[UniqueEmail], [u].[Username], [u].[UniqueUsername], [u].[EmailDomainId],
    [u].[Password], [u].[PasswordHashVersion], [u].[SecurityStamp], [u].[DeletedDate],
    [u].[DeactivatedDate], [u].[LastPasswordChangeDate], [u].[LastSignInDate],
    [u].[PreviousSignInDate], [u].[RequirePasswordChange], [u].[RoleId], [u].[UserAreaCode],
    [u].[IsSystemAccount], [u].[AccountVerifiedDate], [u].[CreateDate], [u].[CreatorId]
FROM {{schema}}.[User] AS [u]
WHERE [u].[UserId] = @userId;";

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The e-mail address of a user by id, used to validate an e-mail based
/// account verification request.
/// </summary>
public static class ValidateUserAccountVerificationByEmailQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int userId)
    {
        const string sql = @"
SELECT
    [u].[Email]
FROM {{schema}}.[User] AS [u]
WHERE [u].[UserId] = @userId;";

        return connection.Query<dynamic>(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), as running through this interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "CofoundryDbContext.cs and every *Map.cs file are Entity Framework model configuration (default schema, table names, column names/lengths, keys, relationships, triggers, value generation). The required answer form has only the roles CSharpEntity and CSharpQuery and explicitly forbids configuration, so these files produce no file; their information is expressed instead by the {{schema}} qualifier on every table in the SQL and by the property names/types of the entity classes. No file was silently dropped otherwise: every entity file and every query handler file has a counterpart.",
    "Entity classes hold only the scalar columns of their table (named and typed after the column, as the entity rule requires). Navigation properties/collections (Creator, Role, UserArea, Pages, AccessRules, ChildPageDirectories, Users, etc.) and helper methods (GetId, GetVersionBlockId, IsEnabled, CanSignIn, IsAnonymousRole, IsSuperAdminRole, IsCustomEntityTemplate, GetUniqueCode, GetRequiredUniqueCode) were removed because they are not columns and Dapper does not materialize them; the corresponding data is read from the related tables by the SQL where a query needs it.",
    "Two properties were renamed to the column they read, per the entity rule: ImageAsset.DefaultAnchorLocation -> ImageCropAnchorLocationId and PageGroup.ParentGroupId -> ParentPageGroupId. Projections that keep the original EF property spelling alias the column instead (e.g. g.ParentPageGroupId AS ParentGroupId).",
    "Each query handler file yields exactly one query file with one public static method named Execute, because the required form allows only one public static method per query class. The class is named after the query type implied by the handler name (AuthenticateUserCredentialsQueryHandler -> AuthenticateUserCredentialsQuery) and lives in the entity namespace Cofoundry.Domain.Data.",
    "Where a handler performs more than one data access, only the first/primary access was translated; the omitted ones are: the PageDirectoryClosure inherited-rules query in GetPageAccessRuleSetDetailsByPageIdQueryHandler and GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler; the PageVersionBlock query in GetPageRenderDetailsByIdQueryHandler; the commented-out PagePublishStatusQuery page lookup in GetPageRenderDetailsByIdQueryHandler and GetPageRenderSummaryByIdQueryHandler; the page version, page template and page access rule lookups in GetPageRouteLookupQueryHandler; the GetOrderedBlockIds query in GetPageVersionBlockRenderDetailsByIdQueryHandler. In GetPageRegionDetailsByPageVersionIdQueryHandler the regions query is commented out in the source, so the page version block query (the only executable access) was translated, as in GetPageRenderDetailsByIdRangeQueryHandler.",
    "Entity Framework .Include() navigations are not materialized by Dapper (no type map/type handler is registered), so queries with includes return the rows of the primary entity; the joined tables are only used for filters. Where the source built a new projection object (Select(...)) the method returns List<dynamic> with the projected column aliases.",
    "FirstOrDefault/SingleOrDefault/Single sources are translated as an ordered result set without TOP, so the method returns every matching row in the EF ordering; the caller is expected to take the first element. Filters and ORDER BY are otherwise reproduced exactly.",
    "Enum comparisons from the source are hard-coded as their numeric values because the enums are outside this input: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2 (used in ORDER BY / WHERE), and PublishStatusQuery.Latest = 0 (used in GetPageSummariesByIdRangeQuery).",
    "Values that came from injected services rather than the database are not parameters or columns: entity definition name/code (GetPageDirectoryEntityMicroSummariesByIdRangeQuery, GetPageVersionBlockEntityMicroSummariesByIdRangeQuery), the execution-context user id (GetUpdateCurrentUserCommandByIdQuery takes it as the userId parameter) and the uniquified username/email (passed in as parameters by the caller).",
    "char(3)/char(6)/char(1) columns are compared with ordinary nvarchar parameters (no DbString), relying on SQL Server's implicit conversion; equality semantics are unaffected.",
    "List parameters use Dapper's IN-list expansion (IN @pageIds and similar), with the parameter typed IEnumerable<int> so the collection is expanded rather than sent as a table-valued parameter.",
    "The command timeout, isolation level and session settings are left to the caller; the connection is used exactly as given and no transaction is started."
  ]
}
```