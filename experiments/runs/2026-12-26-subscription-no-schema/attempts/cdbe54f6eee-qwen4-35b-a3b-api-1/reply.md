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
    public int EmailDomainId { get; set; }

    public string Name { get; set; } = string.Empty;

    public byte[] NameHash { get; set; } = [];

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
    public int ImageAssetId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FileNameOnDisk { get; set; } = string.Empty;

    public string FileExtension { get; set; } = string.Empty;

    public string VerificationToken { get; set; } = string.Empty;

    public int WidthInPixels { get; set; }

    public int HeightInPixels { get; set; }

    /// <summary>
    /// Maps to the column ImageCropAnchorLocationId.
    /// </summary>
    public int? DefaultAnchorLocation { get; set; }

    public string Title { get; set; } = string.Empty;

    public long FileSizeInBytes { get; set; }

    public DateTime FileUpdateDate { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public DateTime UpdateDate { get; set; }

    public int UpdaterId { get; set; }
}
```

FILE: ImageAssetGroup.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

[Obsolete("The image asset grouping system will be revised in an upcomming release.")]
public class ImageAssetGroup
{
    public int ImageAssetGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public int? ParentImageAssetGroupId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: ImageAssetGroupItem.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

[Obsolete("The image asset grouping system will be revised in an upcomming release.")]
public class ImageAssetGroupItem
{
    public int ImageAssetId { get; set; }

    public int ImageAssetGroupId { get; set; }

    public int Ordering { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: ImageAssetTag.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class ImageAssetTag
{
    public int ImageAssetId { get; set; }

    public int TagId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: Locale.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class Locale
{
    public int LocaleId { get; set; }

    public int? ParentLocaleId { get; set; }

    public string IETFLanguageTag { get; set; } = string.Empty;

    public string LocaleName { get; set; } = string.Empty;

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
    public int PageId { get; set; }

    public int PageDirectoryId { get; set; }

    public int? LocaleId { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public int PageTypeId { get; set; }

    public string? CustomEntityDefinitionCode { get; set; }

    public string PublishStatusCode { get; set; } = string.Empty;

    public DateTime? PublishDate { get; set; }

    public DateTime? LastPublishDate { get; set; }

    public int AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageAccessRule.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageAccessRule
{
    public int PageAccessRuleId { get; set; }

    public int PageId { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public int? RoleId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageBlockType.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageBlockType
{
    public int PageBlockTypeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string FileName { get; set; } = string.Empty;

    public bool IsArchived { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: PageBlockTypeTemplate.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageBlockTypeTemplate
{
    public int PageBlockTypeTemplateId { get; set; }

    public int PageBlockTypeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string FileName { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }
}
```

FILE: PageDirectory.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectory
{
    public int PageDirectoryId { get; set; }

    public int? ParentPageDirectoryId { get; set; }

    public string? Name { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public int AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryAccessRule
{
    public int PageDirectoryAccessRuleId { get; set; }

    public int PageDirectoryId { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public int? RoleId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryClosure.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryClosure
{
    public int AncestorPageDirectoryId { get; set; }

    public int DescendantPageDirectoryId { get; set; }

    public int Distance { get; set; }
}
```

FILE: PageDirectoryLocale.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryLocale
{
    public int PageDirectoryLocaleId { get; set; }

    public int PageDirectoryId { get; set; }

    public int LocaleId { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageDirectoryPath.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryPath
{
    public int PageDirectoryId { get; set; }

    public int Depth { get; set; }

    public string FullUrlPath { get; set; } = string.Empty;
}
```

FILE: PageGroup.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

[Obsolete("The page grouping system will be revised in an upcomming release.")]
public class PageGroup
{
    public int PageGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    /// <summary>
    /// Maps to the column ParentPageGroupId.
    /// </summary>
    public int? ParentGroupId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageGroupItem.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

[Obsolete("The page grouping system will be revised in an upcomming release.")]
public class PageGroupItem
{
    public int PageId { get; set; }

    public int PageGroupId { get; set; }

    public int Ordering { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PagePublishStatusQuery.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PagePublishStatusQuery
{
    public int PageId { get; set; }

    public short PublishStatusQueryId { get; set; }

    public int PageVersionId { get; set; }
}
```

FILE: PageTag.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageTag
{
    public int PageId { get; set; }

    public int TagId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageTemplate.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageTemplate
{
    public int PageTemplateId { get; set; }

    public int PageTypeId { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FullPath { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? CustomEntityDefinitionCode { get; set; }

    public string? CustomEntityModelType { get; set; }

    public bool IsArchived { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: PageTemplateRegion.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageTemplateRegion
{
    public int PageTemplateRegionId { get; set; }

    public int PageTemplateId { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool IsCustomEntityRegion { get; set; }

    public DateTime CreateDate { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: PageVersion.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageVersion
{
    public int PageVersionId { get; set; }

    public int PageId { get; set; }

    public int PageTemplateId { get; set; }

    public int DisplayVersion { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? MetaDescription { get; set; }

    public int WorkFlowStatusId { get; set; }

    public bool ExcludeFromSitemap { get; set; }

    public string? OpenGraphTitle { get; set; }

    public string? OpenGraphDescription { get; set; }

    public int? OpenGraphImageId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}
```

FILE: PageVersionBlock.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class PageVersionBlock
{
    public int PageVersionBlockId { get; set; }

    public int PageVersionId { get; set; }

    public int PageTemplateRegionId { get; set; }

    public int PageBlockTypeId { get; set; }

    public string SerializedData { get; set; } = string.Empty;

    public int Ordering { get; set; }

    public int? PageBlockTypeTemplateId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }

    public DateTime UpdateDate { get; set; }
}
```

FILE: Permission.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class Permission
{
    public int PermissionId { get; set; }

    public string? EntityDefinitionCode { get; set; }

    public string PermissionCode { get; set; } = string.Empty;
}
```

FILE: Role.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class Role
{
    public int RoleId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? RoleCode { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;
}
```

FILE: RolePermission.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class RolePermission
{
    public int RoleId { get; set; }

    public int PermissionId { get; set; }
}
```

FILE: Tag.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class Tag
{
    public int TagId { get; set; }

    public string TagText { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }
}
```

FILE: User.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class User
{
    public int UserId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? DisplayName { get; set; }

    public string? Email { get; set; }

    public string? UniqueEmail { get; set; }

    public string Username { get; set; } = string.Empty;

    public string UniqueUsername { get; set; } = string.Empty;

    public int? EmailDomainId { get; set; }

    public string? Password { get; set; }

    public int? PasswordHashVersion { get; set; }

    public string SecurityStamp { get; set; } = string.Empty;

    public DateTime? DeletedDate { get; set; }

    public DateTime? DeactivatedDate { get; set; }

    public DateTime LastPasswordChangeDate { get; set; }

    public DateTime? LastSignInDate { get; set; }

    public DateTime? PreviousSignInDate { get; set; }

    public bool RequirePasswordChange { get; set; }

    public int RoleId { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public bool IsSystemAccount { get; set; }

    public DateTime? AccountVerifiedDate { get; set; }

    public DateTime CreateDate { get; set; }

    public int? CreatorId { get; set; }
}
```

FILE: UserArea.cs | CSharpEntity

```csharp
namespace Cofoundry.Domain.Data;

public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
}
```

FILE: AuthenticateUserCredentialsQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// Translates the user lookup performed by
/// AuthenticateUserCredentialsQueryHandler.GetUserAsync.
/// </summary>
public static class AuthenticateUserCredentialsQuery
{
    public static List<User> GetUser(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
SELECT [u].[UserId],
       [u].[FirstName],
       [u].[LastName],
       [u].[DisplayName],
       [u].[Email],
       [u].[UniqueEmail],
       [u].[Username],
       [u].[UniqueUsername],
       [u].[EmailDomainId],
       [u].[Password],
       [u].[PasswordHashVersion],
       [u].[SecurityStamp],
       [u].[DeletedDate],
       [u].[DeactivatedDate],
       [u].[LastPasswordChangeDate],
       [u].[LastSignInDate],
       [u].[PreviousSignInDate],
       [u].[RequirePasswordChange],
       [u].[RoleId],
       [u].[UserAreaCode],
       [u].[IsSystemAccount],
       [u].[AccountVerifiedDate],
       [u].[CreateDate],
       [u].[CreatorId]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[UserAreaCode] = @userAreaCode
  AND [u].[IsSystemAccount] = 0
  AND [u].[DeletedDate] IS NULL
  AND [u].[DeactivatedDate] IS NULL
  AND [u].[UniqueUsername] = @uniqueUsername";

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    public static List<Locale> GetAllLocales(IDbConnection connection)
    {
        const string sql = @"
SELECT [l].[LocaleId],
       [l].[ParentLocaleId],
       [l].[IETFLanguageTag],
       [l].[LocaleName],
       [l].[IsActive]
FROM [{{schema}}].[Locale] AS [l]
WHERE [l].[IsActive] = 1
ORDER BY [l].[LocaleName]";

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    public static List<PageBlockType> Query(IDbConnection connection)
    {
        const string sql = @"
SELECT [p].[PageBlockTypeId],
       [p].[Name],
       [p].[Description],
       [p].[FileName],
       [p].[IsArchived],
       [p].[CreateDate],
       [p].[UpdateDate]
FROM [{{schema}}].[PageBlockType] AS [p]
WHERE [p].[IsArchived] = 0
ORDER BY [p].[Name]";

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQuery
{
    public static List<PageDirectory> Execute(IDbConnection connection)
    {
        const string sql = @"
SELECT [d].[PageDirectoryId],
       [d].[ParentPageDirectoryId],
       [d].[Name],
       [d].[UrlPath],
       [d].[AccessRuleViolationActionId],
       [d].[UserAreaCodeForSignInRedirect],
       [d].[CreateDate],
       [d].[CreatorId]
FROM [{{schema}}].[PageDirectory] AS [d]";

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = @"
SELECT [g].[GroupName] AS [Name],
       [g].[PageGroupId],
       [g].[ParentPageGroupId] AS [ParentGroupId]
FROM [{{schema}}].[PageGroup] AS [g]
ORDER BY [g].[GroupName]";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = @"
SELECT [g].[PageGroupId],
       [g].[GroupName],
       [g].[ParentPageGroupId] AS [ParentGroupId],
       [g].[CreateDate],
       [g].[CreatorId],
       (SELECT COUNT(*)
        FROM [{{schema}}].[PageGroupItem] AS [i]
        WHERE [i].[PageGroupId] = [g].[PageGroupId]) AS [NumPages]
FROM [{{schema}}].[PageGroup] AS [g]
ORDER BY [g].[GroupName]";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    public static List<PageTemplate> Execute(IDbConnection connection)
    {
        const string sql = @"
SELECT [p].[PageTemplateId],
       [p].[PageTypeId],
       [p].[FileName],
       [p].[FullPath],
       [p].[Name],
       [p].[Description],
       [p].[CustomEntityDefinitionCode],
       [p].[CustomEntityModelType],
       [p].[IsArchived],
       [p].[CreateDate],
       [p].[UpdateDate]
FROM [{{schema}}].[PageTemplate] AS [p]
WHERE [p].[IsArchived] = 0
ORDER BY [p].[FileName]";

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQuery
{
    public static List<Page> Execute(IDbConnection connection, int PageId)
    {
        const string sql = @"
SELECT [p].[PageId],
       [p].[PageDirectoryId],
       [p].[LocaleId],
       [p].[UrlPath],
       [p].[PageTypeId],
       [p].[CustomEntityDefinitionCode],
       [p].[PublishStatusCode],
       [p].[PublishDate],
       [p].[LastPublishDate],
       [p].[AccessRuleViolationActionId],
       [p].[UserAreaCodeForSignInRedirect],
       [p].[CreateDate],
       [p].[CreatorId]
FROM [{{schema}}].[Page] AS [p]
WHERE [p].[PageId] = @PageId";

        return connection.Query<Page>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.MapInheritedRules.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The page-directory closure query performed inside
/// GetPageAccessRuleSetDetailsByPageIdQueryHandler.MapInheritedRules.
/// </summary>
public static class GetPageAccessRuleSetDetailsByPageIdQueryMapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = @"
SELECT [c].[AncestorPageDirectoryId],
       [c].[DescendantPageDirectoryId],
       [c].[Distance]
FROM [{{schema}}].[PageDirectoryClosure] AS [c]
WHERE [c].[DescendantPageDirectoryId] = @PageDirectoryId
  AND [c].[DescendantPageDirectoryId] = @PageDirectoryId
  AND EXISTS (SELECT 1
              FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
              WHERE [r].[PageDirectoryId] = [c].[AncestorPageDirectoryId])
ORDER BY [c].[Distance] DESC";

        return connection.Query<PageDirectoryClosure>(sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery
{
    public static List<PageDirectory> Execute(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = @"
SELECT [d].[PageDirectoryId],
       [d].[ParentPageDirectoryId],
       [d].[Name],
       [d].[UrlPath],
       [d].[AccessRuleViolationActionId],
       [d].[UserAreaCodeForSignInRedirect],
       [d].[CreateDate],
       [d].[CreatorId]
FROM [{{schema}}].[PageDirectory] AS [d]
WHERE [d].[PageDirectoryId] = @PageDirectoryId";

        return connection.Query<PageDirectory>(sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.MapInheritedRules.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryMapInheritedRules
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = @"
SELECT [c].[AncestorPageDirectoryId],
       [c].[DescendantPageDirectoryId],
       [c].[Distance]
FROM [{{schema}}].[PageDirectoryClosure] AS [c]
WHERE [c].[DescendantPageDirectoryId] = @PageDirectoryId
  AND [c].[AncestorPageDirectoryId] <> [c].[DescendantPageDirectoryId]
  AND EXISTS (SELECT 1
              FROM [{{schema}}].[PageDirectoryAccessRule] AS [r]
              WHERE [r].[PageDirectoryId] = [c].[AncestorPageDirectoryId])
ORDER BY [c].[Distance] DESC";

        return connection.Query<PageDirectoryClosure>(sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> PageDirectoryIds)
    {
        const string sql = @"
SELECT [d].[PageDirectoryId] AS [RootEntityId],
       COALESCE([d].[Name], [d].[UrlPath]) AS [RootEntityTitle]
FROM [{{schema}}].[PageDirectory] AS [d]
WHERE [d].[PageDirectoryId] IN @PageDirectoryIds";

        return connection.Query<dynamic>(sql, new { PageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    public static List<dynamic> Execute(IDbConnection connection)
    {
        const string sql = @"
SELECT [d].[PageDirectoryId],
       [d].[ParentPageDirectoryId],
       [d].[Name],
       [d].[UrlPath],
       [d].[AccessRuleViolationActionId],
       [d].[UserAreaCodeForSignInRedirect],
       [d].[CreateDate],
       [d].[CreatorId],
       (SELECT COUNT(*)
        FROM [{{schema}}].[Page] AS [p]
        WHERE [p].[PageDirectoryId] = [d].[PageDirectoryId]) AS [NumPages]
FROM [{{schema}}].[PageDirectory] AS [d]";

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
/// The region query of GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync.
/// The source only contains this query as commented-out code, it has been
/// translated as written.
/// </summary>
public static class GetPageRegionDetailsByPageVersionIdQuery
{
    public static List<dynamic> GetRegions(IDbConnection connection, int PageVersionId)
    {
        const string sql = @"
SELECT [r].[PageTemplateRegionId],
       [r].[Name]
FROM [{{schema}}].[PageVersion] AS [v]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
INNER JOIN [{{schema}}].[PageTemplateRegion] AS [r] ON [t].[PageTemplateId] = [r].[PageTemplateId]
WHERE [v].[PageVersionId] = @PageVersionId
  AND [r].[IsCustomEntityRegion] = 0
ORDER BY [r].[UpdateDate]";

        return connection.Query<dynamic>(sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.GetPageVersionBlocks.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryGetPageVersionBlocks
{
    public static List<PageVersionBlock> GetPageVersionBlocks(IDbConnection connection, int PageVersionId)
    {
        const string sql = @"
SELECT [m].[PageVersionBlockId],
       [m].[PageVersionId],
       [m].[PageTemplateRegionId],
       [m].[PageBlockTypeId],
       [m].[SerializedData],
       [m].[Ordering],
       [m].[PageBlockTypeTemplateId],
       [m].[CreateDate],
       [m].[CreatorId],
       [m].[UpdateDate]
FROM [{{schema}}].[PageVersionBlock] AS [m]
INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [m].[PageBlockTypeId] = [t].[PageBlockTypeId]
WHERE [t].[IsArchived] = 0
  AND [m].[PageVersionId] = @PageVersionId";

        return connection.Query<PageVersionBlock>(sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The specific-version branch of
/// GetPageRenderDetailsByIdQueryHandler.QueryPageAsync.
/// </summary>
public static class GetPageRenderDetailsByIdQuery
{
    public static List<PageVersion> QueryPage(IDbConnection connection, int PageId, int PageVersionId)
    {
        const string sql = @"
SELECT [v].[PageVersionId],
       [v].[PageId],
       [v].[PageTemplateId],
       [v].[DisplayVersion],
       [v].[Title],
       [v].[MetaDescription],
       [v].[WorkFlowStatusId],
       [v].[ExcludeFromSitemap],
       [v].[OpenGraphTitle],
       [v].[OpenGraphDescription],
       [v].[OpenGraphImageId],
       [v].[CreateDate],
       [v].[CreatorId]
FROM [{{schema}}].[PageVersion] AS [v]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
WHERE [t].[IsArchived] = 0
  AND [v].[PageId] = @PageId
  AND [v].[PageVersionId] = @PageVersionId";

        return connection.Query<PageVersion>(sql, new { PageId, PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.PublishStatusLookup.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The publish-status branch of GetPageRenderDetailsByIdQueryHandler.QueryPageAsync,
/// which reads the PagePublishStatusQuery lookup cache. FilterByStatus is translated
/// as an equality on PublishStatusQueryId (see the report).
/// </summary>
public static class GetPageRenderDetailsByIdQueryPublishStatusLookup
{
    public static List<PageVersion> QueryPage(IDbConnection connection, short PublishStatus, int PageId)
    {
        const string sql = @"
SELECT [v].[PageVersionId],
       [v].[PageId],
       [v].[PageTemplateId],
       [v].[DisplayVersion],
       [v].[Title],
       [v].[MetaDescription],
       [v].[WorkFlowStatusId],
       [v].[ExcludeFromSitemap],
       [v].[OpenGraphTitle],
       [v].[OpenGraphDescription],
       [v].[OpenGraphImageId],
       [v].[CreateDate],
       [v].[CreatorId]
FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [q].[PageVersionId] = [v].[PageVersionId]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
WHERE [q].[PublishStatusQueryId] = @PublishStatus
  AND [q].[PageId] = @PageId
  AND [t].[IsArchived] = 0";

        return connection.Query<PageVersion>(sql, new { PublishStatus, PageId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.GetPageBlocks.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryGetPageBlocks
{
    public static List<PageVersionBlock> GetPageBlocks(IDbConnection connection, int PageVersionId)
    {
        const string sql = @"
SELECT [m].[PageVersionBlockId],
       [m].[PageVersionId],
       [m].[PageTemplateRegionId],
       [m].[PageBlockTypeId],
       [m].[SerializedData],
       [m].[Ordering],
       [m].[PageBlockTypeTemplateId],
       [m].[CreateDate],
       [m].[CreatorId],
       [m].[UpdateDate]
FROM [{{schema}}].[PageVersionBlock] AS [m]
INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [m].[PageBlockTypeId] = [t].[PageBlockTypeId]
WHERE [t].[IsArchived] = 0
  AND [m].[PageVersionId] = @PageVersionId";

        return connection.Query<PageVersionBlock>(sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync, which reads the
/// PagePublishStatusQuery lookup cache. FilterByStatus is translated as an
/// equality on PublishStatusQueryId (see the report).
/// </summary>
public static class GetPageRenderDetailsByIdRangeQuery
{
    public static List<PageVersion> GetPages(IDbConnection connection, short PublishStatus, IEnumerable<int> PageIds)
    {
        const string sql = @"
SELECT [v].[PageVersionId],
       [v].[PageId],
       [v].[PageTemplateId],
       [v].[DisplayVersion],
       [v].[Title],
       [v].[MetaDescription],
       [v].[WorkFlowStatusId],
       [v].[ExcludeFromSitemap],
       [v].[OpenGraphTitle],
       [v].[OpenGraphDescription],
       [v].[OpenGraphImageId],
       [v].[CreateDate],
       [v].[CreatorId]
FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [q].[PageVersionId] = [v].[PageVersionId]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
WHERE [q].[PublishStatusQueryId] = @PublishStatus
  AND [v].[PageId] IN @PageIds
  AND [t].[IsArchived] = 0";

        return connection.Query<PageVersion>(sql, new { PublishStatus, PageIds }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.GetPageBlocks.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryGetPageBlocks
{
    public static List<PageVersionBlock> GetPageBlocks(IDbConnection connection, IEnumerable<int> PageVersionIds)
    {
        const string sql = @"
SELECT [m].[PageVersionBlockId],
       [m].[PageVersionId],
       [m].[PageTemplateRegionId],
       [m].[PageBlockTypeId],
       [m].[SerializedData],
       [m].[Ordering],
       [m].[PageBlockTypeTemplateId],
       [m].[CreateDate],
       [m].[CreatorId],
       [m].[UpdateDate]
FROM [{{schema}}].[PageVersionBlock] AS [m]
INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [m].[PageBlockTypeId] = [t].[PageBlockTypeId]
WHERE [t].[IsArchived] = 0
  AND [m].[PageVersionId] IN @PageVersionIds";

        return connection.Query<PageVersionBlock>(sql, new { PageVersionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The specific-version branch of
/// GetPageRenderSummaryByIdQueryHandler.QueryPageAsync.
/// </summary>
public static class GetPageRenderSummaryByIdQuery
{
    public static List<PageVersion> QueryPage(IDbConnection connection, int PageId, int PageVersionId)
    {
        const string sql = @"
SELECT [v].[PageVersionId],
       [v].[PageId],
       [v].[PageTemplateId],
       [v].[DisplayVersion],
       [v].[Title],
       [v].[MetaDescription],
       [v].[WorkFlowStatusId],
       [v].[ExcludeFromSitemap],
       [v].[OpenGraphTitle],
       [v].[OpenGraphDescription],
       [v].[OpenGraphImageId],
       [v].[CreateDate],
       [v].[CreatorId]
FROM [{{schema}}].[PageVersion] AS [v]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
WHERE [t].[IsArchived] = 0
  AND [v].[PageId] = @PageId
  AND [v].[PageVersionId] = @PageVersionId";

        return connection.Query<PageVersion>(sql, new { PageId, PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.PublishStatusLookup.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// The publish-status branch of GetPageRenderSummaryByIdQueryHandler.QueryPageAsync.
/// In the source this query only exists as commented-out code.
/// </summary>
public static class GetPageRenderSummaryByIdQueryPublishStatusLookup
{
    public static List<PageVersion> QueryPage(IDbConnection connection, short PublishStatus, int PageId)
    {
        const string sql = @"
SELECT [v].[PageVersionId],
       [v].[PageId],
       [v].[PageTemplateId],
       [v].[DisplayVersion],
       [v].[Title],
       [v].[MetaDescription],
       [v].[WorkFlowStatusId],
       [v].[ExcludeFromSitemap],
       [v].[OpenGraphTitle],
       [v].[OpenGraphDescription],
       [v].[OpenGraphImageId],
       [v].[CreateDate],
       [v].[CreatorId]
FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [q].[PageVersionId] = [v].[PageVersionId]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
WHERE [q].[PublishStatusQueryId] = @PublishStatus
  AND [q].[PageId] = @PageId
  AND [t].[IsArchived] = 0";

        return connection.Query<PageVersion>(sql, new { PublishStatus, PageId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

/// <summary>
/// GetPageRouteLookupQueryHandler.GetPagesAsync.
/// </summary>
public static class GetPageRouteLookupQuery
{
    public static List<Page> GetPages(IDbConnection connection)
    {
        const string sql = @"
SELECT [p].[PageId],
       [p].[PageDirectoryId],
       [p].[LocaleId],
       [p].[UrlPath],
       [p].[PageTypeId],
       [p].[CustomEntityDefinitionCode],
       [p].[PublishStatusCode],
       [p].[PublishDate],
       [p].[LastPublishDate],
       [p].[AccessRuleViolationActionId],
       [p].[UserAreaCodeForSignInRedirect],
       [p].[CreateDate],
       [p].[CreatorId]
FROM [{{schema}}].[Page] AS [p]";

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQuery.GetPageVersions.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryGetPageVersions
{
    public static List<dynamic> GetPageVersions(IDbConnection connection)
    {
        const string sql = @"
SELECT [v].[PageId],
       [v].[PageVersionId],
       [v].[Title],
       [v].[WorkFlowStatusId],
       [v].[CreateDate],
       [v].[ExcludeFromSitemap],
       [v].[PageTemplateId]
FROM [{{schema}}].[PageVersion] AS [v]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
WHERE [t].[IsArchived] = 0";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQuery.GetPageTemplates.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryGetPageTemplates
{
    public static List<dynamic> GetPageTemplates(IDbConnection connection)
    {
        const string sql = @"
SELECT [t].[PageTemplateId],
       CASE WHEN EXISTS (SELECT 1
                         FROM [{{schema}}].[PageTemplateRegion] AS [r]
                         WHERE [r].[PageTemplateId] = [t].[PageTemplateId]
                           AND [r].[IsCustomEntityRegion] = 0)
            THEN 1 ELSE 0 END AS [HasPageRegions],
       CASE WHEN EXISTS (SELECT 1
                         FROM [{{schema}}].[PageTemplateRegion] AS [r]
                         WHERE [r].[PageTemplateId] = [t].[PageTemplateId]
                           AND [r].[IsCustomEntityRegion] = 1)
            THEN 1 ELSE 0 END AS [HasCustomEntityRegions]
FROM [{{schema}}].[PageTemplate] AS [t]
WHERE [t].[IsArchived] = 0";

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQuery.GetAccessRules.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryGetAccessRules
{
    public static List<PageAccessRule> GetAccessRules(IDbConnection connection)
    {
        const string sql = @"
SELECT [r].[PageAccessRuleId],
       [r].[PageId],
       [r].[UserAreaCode],
       [r].[RoleId],
       [r].[CreateDate],
       [r].[CreatorId]
FROM [{{schema}}].[PageAccessRule] AS [r]
ORDER BY [r].[UserAreaCode], [r].[RoleId]";

        return connection.Query<PageAccessRule>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQuery
{
    public static List<Page> QueryPages(IDbConnection connection, short publishStatusQueryId, IEnumerable<int> PageIds)
    {
        const string sql = @"
SELECT [p].[PageId],
       [p].[PageDirectoryId],
       [p].[LocaleId],
       [p].[UrlPath],
       [p].[PageTypeId],
       [p].[CustomEntityDefinitionCode],
       [p].[PublishStatusCode],
       [p].[PublishDate],
       [p].[LastPublishDate],
       [p].[AccessRuleViolationActionId],
       [p].[UserAreaCodeForSignInRedirect],
       [p].[CreateDate],
       [p].[CreatorId]
FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [q].[PageVersionId] = [v].[PageVersionId]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
INNER JOIN [{{schema}}].[Page] AS [p] ON [q].[PageId] = [p].[PageId]
WHERE [q].[PublishStatusQueryId] = @publishStatusQueryId
  AND [t].[IsArchived] = 0
  AND [p].[PageId] IN @PageIds";

        return connection.Query<Page>(sql, new { publishStatusQueryId, PageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQuery
{
    public static List<PageTemplate> Execute(IDbConnection connection, int PageTemplateId)
    {
        const string sql = @"
SELECT [l].[PageTemplateId],
       [l].[PageTypeId],
       [l].[FileName],
       [l].[FullPath],
       [l].[Name],
       [l].[Description],
       [l].[CustomEntityDefinitionCode],
       [l].[CustomEntityModelType],
       [l].[IsArchived],
       [l].[CreateDate],
       [l].[UpdateDate]
FROM [{{schema}}].[PageTemplate] AS [l]
WHERE [l].[PageTemplateId] = @PageTemplateId";

        return connection.Query<PageTemplate>(sql, new { PageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> PageVersionBlockIds)
    {
        const string sql = @"
SELECT [m].[PageVersionBlockId] AS [ChildEntityId],
       [v].[PageId] AS [RootEntityId],
       [v].[Title] AS [RootEntityTitle],
       CASE WHEN (SELECT COUNT(*)
                  FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                  WHERE [q].[PageVersionId] = [v].[PageVersionId]) = 0
            THEN 1 ELSE 0 END AS [IsPreviousVersion]
FROM [{{schema}}].[PageVersionBlock] AS [m]
INNER JOIN [{{schema}}].[PageVersion] AS [v] ON [m].[PageVersionId] = [v].[PageVersionId]
INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [m].[PageBlockTypeId] = [t].[PageBlockTypeId]
WHERE [t].[IsArchived] = 0
  AND [m].[PageVersionBlockId] IN @PageVersionBlockIds";

        return connection.Query<dynamic>(sql, new { PageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQuery
{
    public static List<dynamic> QueryBlock(IDbConnection connection, int PageVersionBlockId)
    {
        const string sql = @"
SELECT [m].[PageVersionBlockId],
       [m].[PageVersionId],
       [m].[PageTemplateRegionId],
       [m].[PageBlockTypeId],
       [m].[SerializedData],
       [m].[Ordering],
       [m].[PageBlockTypeTemplateId],
       [m].[CreateDate],
       [m].[CreatorId],
       [m].[UpdateDate],
       [t].[FileName] AS [BlockTypeFileName]
FROM [{{schema}}].[PageVersionBlock] AS [m]
INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [m].[PageBlockTypeId] = [t].[PageBlockTypeId]
WHERE [t].[IsArchived] = 0
  AND [m].[PageVersionBlockId] = @PageVersionBlockId";

        return connection.Query<dynamic>(sql, new { PageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.GetOrderedBlockIds.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryGetOrderedBlockIds
{
    public static List<int> GetOrderedBlockIds(IDbConnection connection, int PageVersionId, int PageTemplateRegionId)
    {
        const string sql = @"
SELECT [m].[PageVersionBlockId]
FROM [{{schema}}].[PageVersionBlock] AS [m]
INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [m].[PageBlockTypeId] = [t].[PageBlockTypeId]
WHERE [t].[IsArchived] = 0
  AND [m].[PageVersionId] = @PageVersionId
  AND [m].[PageTemplateRegionId] = @PageTemplateRegionId
ORDER BY [m].[Ordering]";

        return connection.Query<int>(sql, new { PageVersionId, PageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> Execute(IDbConnection connection, IEnumerable<int> PageVersionIds)
    {
        const string sql = @"
SELECT [v].[PageVersionId] AS [ChildEntityId],
       [v].[PageId] AS [RootEntityId],
       [v].[Title] AS [RootEntityTitle],
       CASE WHEN (SELECT COUNT(*)
                  FROM [{{schema}}].[PagePublishStatusQuery] AS [q]
                  WHERE [q].[PageVersionId] = [v].[PageVersionId]) = 0
            THEN 1 ELSE 0 END AS [IsPreviousVersion]
FROM [{{schema}}].[PageVersion] AS [v]
WHERE [v].[PageVersionId] IN @PageVersionIds";

        return connection.Query<dynamic>(sql, new { PageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQuery
{
    public static List<PageVersion> Query(IDbConnection connection, int id)
    {
        const string sql = @"
SELECT [v].[PageVersionId],
       [v].[PageId],
       [v].[PageTemplateId],
       [v].[DisplayVersion],
       [v].[Title],
       [v].[MetaDescription],
       [v].[WorkFlowStatusId],
       [v].[ExcludeFromSitemap],
       [v].[OpenGraphTitle],
       [v].[OpenGraphDescription],
       [v].[OpenGraphImageId],
       [v].[CreateDate],
       [v].[CreatorId]
FROM [{{schema}}].[PageVersion] AS [v]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
WHERE [t].[IsArchived] = 0
  AND [v].[PageId] = @id
ORDER BY CASE WHEN [v].[WorkFlowStatusId] = 1 THEN 1 ELSE 0 END DESC, [v].[CreateDate] DESC";

        return connection.Query<PageVersion>(sql, new { id }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQuery
{
    public static List<Role> GetRoleCodes(IDbConnection connection)
    {
        const string sql = @"
SELECT [r].[RoleId],
       [r].[Title],
       [r].[RoleCode],
       [r].[UserAreaCode]
FROM [{{schema}}].[Role] AS [r]
WHERE [r].[RoleCode] IS NOT NULL";

        return connection.Query<Role>(sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int UserId)
    {
        const string sql = @"
SELECT [u].[Email],
       [u].[FirstName],
       [u].[LastName]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[IsSystemAccount] = 0
  AND [u].[DeletedDate] IS NULL
  AND [u].[DeactivatedDate] IS NULL
  AND [u].[UserId] = @UserId";

        return connection.Query<dynamic>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQuery
{
    public static List<Page> Execute(IDbConnection connection, int Id)
    {
        const string sql = @"
SELECT [p].[PageId],
       [p].[PageDirectoryId],
       [p].[LocaleId],
       [p].[UrlPath],
       [p].[PageTypeId],
       [p].[CustomEntityDefinitionCode],
       [p].[PublishStatusCode],
       [p].[PublishDate],
       [p].[LastPublishDate],
       [p].[AccessRuleViolationActionId],
       [p].[UserAreaCodeForSignInRedirect],
       [p].[CreateDate],
       [p].[CreatorId]
FROM [{{schema}}].[Page] AS [p]
WHERE [p].[PageId] = @Id";

        return connection.Query<Page>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQuery
{
    public static List<Page> Execute(IDbConnection connection, int Id)
    {
        const string sql = @"
SELECT [p].[PageId],
       [p].[PageDirectoryId],
       [p].[LocaleId],
       [p].[UrlPath],
       [p].[PageTypeId],
       [p].[CustomEntityDefinitionCode],
       [p].[PublishStatusCode],
       [p].[PublishDate],
       [p].[LastPublishDate],
       [p].[AccessRuleViolationActionId],
       [p].[UserAreaCodeForSignInRedirect],
       [p].[CreateDate],
       [p].[CreatorId]
FROM [{{schema}}].[Page] AS [p]
WHERE [p].[PageId] = @Id";

        return connection.Query<Page>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery
{
    public static List<PageDirectory> Execute(IDbConnection connection, int Id)
    {
        const string sql = @"
SELECT [d].[PageDirectoryId],
       [d].[ParentPageDirectoryId],
       [d].[Name],
       [d].[UrlPath],
       [d].[AccessRuleViolationActionId],
       [d].[UserAreaCodeForSignInRedirect],
       [d].[CreateDate],
       [d].[CreatorId]
FROM [{{schema}}].[PageDirectory] AS [d]
WHERE [d].[PageDirectoryId] = @Id";

        return connection.Query<PageDirectory>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQuery
{
    public static List<PageDirectory> Execute(IDbConnection connection, int Id)
    {
        const string sql = @"
SELECT [d].[PageDirectoryId],
       [d].[ParentPageDirectoryId],
       [d].[Name],
       [d].[UrlPath],
       [d].[AccessRuleViolationActionId],
       [d].[UserAreaCodeForSignInRedirect],
       [d].[CreateDate],
       [d].[CreatorId]
FROM [{{schema}}].[PageDirectory] AS [d]
WHERE [d].[PageDirectoryId] = @Id";

        return connection.Query<PageDirectory>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int Id)
    {
        const string sql = @"
SELECT [v].[MetaDescription],
       [v].[OpenGraphDescription],
       [v].[OpenGraphImageId],
       [v].[OpenGraphTitle],
       [v].[PageId],
       CASE WHEN [v].[ExcludeFromSitemap] = 0 THEN 1 ELSE 0 END AS [ShowInSiteMap],
       [v].[Title]
FROM [{{schema}}].[PageVersion] AS [v]
INNER JOIN [{{schema}}].[PageTemplate] AS [t] ON [v].[PageTemplateId] = [t].[PageTemplateId]
WHERE [t].[IsArchived] = 0
  AND [v].[PageId] = @Id
  AND [v].[WorkFlowStatusId] = 1";

        return connection.Query<dynamic>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQuery
{
    public static List<dynamic> Execute(IDbConnection connection, int Id)
    {
        const string sql = @"
SELECT [b].[PageVersionBlockId],
       [b].[PageVersionId],
       [b].[PageTemplateRegionId],
       [b].[PageBlockTypeId],
       [b].[SerializedData],
       [b].[Ordering],
       [b].[PageBlockTypeTemplateId],
       [b].[CreateDate],
       [b].[CreatorId],
       [b].[UpdateDate],
       [t].[FileName] AS [BlockTypeFileName]
FROM [{{schema}}].[PageVersionBlock] AS [b]
INNER JOIN [{{schema}}].[PageBlockType] AS [t] ON [b].[PageBlockTypeId] = [t].[PageBlockTypeId]
WHERE [b].[PageVersionBlockId] = @Id";

        return connection.Query<dynamic>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQuery
{
    public static List<User> Execute(IDbConnection connection, int Id)
    {
        const string sql = @"
SELECT [u].[UserId],
       [u].[FirstName],
       [u].[LastName],
       [u].[DisplayName],
       [u].[Email],
       [u].[UniqueEmail],
       [u].[Username],
       [u].[UniqueUsername],
       [u].[EmailDomainId],
       [u].[Password],
       [u].[PasswordHashVersion],
       [u].[SecurityStamp],
       [u].[DeletedDate],
       [u].[DeactivatedDate],
       [u].[LastPasswordChangeDate],
       [u].[LastSignInDate],
       [u].[PreviousSignInDate],
       [u].[RequirePasswordChange],
       [u].[RoleId],
       [u].[UserAreaCode],
       [u].[IsSystemAccount],
       [u].[AccountVerifiedDate],
       [u].[CreateDate],
       [u].[CreatorId]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[DeletedDate] IS NULL
  AND [u].[IsSystemAccount] = 0
  AND [u].[UserId] = @Id";

        return connection.Query<User>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQuery
{
    public static List<User> Execute(IDbConnection connection, int UserId)
    {
        const string sql = @"
SELECT [u].[UserId],
       [u].[FirstName],
       [u].[LastName],
       [u].[DisplayName],
       [u].[Email],
       [u].[UniqueEmail],
       [u].[Username],
       [u].[UniqueUsername],
       [u].[EmailDomainId],
       [u].[Password],
       [u].[PasswordHashVersion],
       [u].[SecurityStamp],
       [u].[DeletedDate],
       [u].[DeactivatedDate],
       [u].[LastPasswordChangeDate],
       [u].[LastSignInDate],
       [u].[PreviousSignInDate],
       [u].[RequirePasswordChange],
       [u].[RoleId],
       [u].[UserAreaCode],
       [u].[IsSystemAccount],
       [u].[AccountVerifiedDate],
       [u].[CreateDate],
       [u].[CreatorId]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[UserId] = @UserId";

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQuery
{
    public static List<User> Execute(IDbConnection connection, string UserAreaCode, string email)
    {
        const string sql = @"
SELECT [u].[UserId],
       [u].[FirstName],
       [u].[LastName],
       [u].[DisplayName],
       [u].[Email],
       [u].[UniqueEmail],
       [u].[Username],
       [u].[UniqueUsername],
       [u].[EmailDomainId],
       [u].[Password],
       [u].[PasswordHashVersion],
       [u].[SecurityStamp],
       [u].[DeletedDate],
       [u].[DeactivatedDate],
       [u].[LastPasswordChangeDate],
       [u].[LastSignInDate],
       [u].[PreviousSignInDate],
       [u].[RequirePasswordChange],
       [u].[RoleId],
       [u].[UserAreaCode],
       [u].[IsSystemAccount],
       [u].[AccountVerifiedDate],
       [u].[CreateDate],
       [u].[CreatorId]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[UserAreaCode] = @UserAreaCode
  AND [u].[Email] = @email";

        return connection.Query<User>(sql, new { UserAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQuery
{
    public static List<User> Query(IDbConnection connection, int UserId)
    {
        const string sql = @"
SELECT [u].[UserId],
       [u].[FirstName],
       [u].[LastName],
       [u].[DisplayName],
       [u].[Email],
       [u].[UniqueEmail],
       [u].[Username],
       [u].[UniqueUsername],
       [u].[EmailDomainId],
       [u].[Password],
       [u].[PasswordHashVersion],
       [u].[SecurityStamp],
       [u].[DeletedDate],
       [u].[DeactivatedDate],
       [u].[LastPasswordChangeDate],
       [u].[LastSignInDate],
       [u].[PreviousSignInDate],
       [u].[RequirePasswordChange],
       [u].[RoleId],
       [u].[UserAreaCode],
       [u].[IsSystemAccount],
       [u].[AccountVerifiedDate],
       [u].[CreateDate],
       [u].[CreatorId]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[UserId] = @UserId";

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQuery
{
    public static List<User> Execute(IDbConnection connection, string UserAreaCode, string uniqueUsername)
    {
        const string sql = @"
SELECT [u].[UserId],
       [u].[FirstName],
       [u].[LastName],
       [u].[DisplayName],
       [u].[Email],
       [u].[UniqueEmail],
       [u].[Username],
       [u].[UniqueUsername],
       [u].[EmailDomainId],
       [u].[Password],
       [u].[PasswordHashVersion],
       [u].[SecurityStamp],
       [u].[DeletedDate],
       [u].[DeactivatedDate],
       [u].[LastPasswordChangeDate],
       [u].[LastSignInDate],
       [u].[PreviousSignInDate],
       [u].[RequirePasswordChange],
       [u].[RoleId],
       [u].[UserAreaCode],
       [u].[IsSystemAccount],
       [u].[AccountVerifiedDate],
       [u].[CreateDate],
       [u].[CreatorId]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[UserAreaCode] = @UserAreaCode
  AND [u].[UniqueUsername] = @uniqueUsername";

        return connection.Query<User>(sql, new { UserAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQuery
{
    public static List<User> Execute(IDbConnection connection, int UserId)
    {
        const string sql = @"
SELECT [u].[UserId],
       [u].[FirstName],
       [u].[LastName],
       [u].[DisplayName],
       [u].[Email],
       [u].[UniqueEmail],
       [u].[Username],
       [u].[UniqueUsername],
       [u].[EmailDomainId],
       [u].[Password],
       [u].[PasswordHashVersion],
       [u].[SecurityStamp],
       [u].[DeletedDate],
       [u].[DeactivatedDate],
       [u].[LastPasswordChangeDate],
       [u].[LastSignInDate],
       [u].[PreviousSignInDate],
       [u].[RequirePasswordChange],
       [u].[RoleId],
       [u].[UserAreaCode],
       [u].[IsSystemAccount],
       [u].[AccountVerifiedDate],
       [u].[CreateDate],
       [u].[CreatorId]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[UserId] = @UserId";

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.cs | CSharpQuery

```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQuery
{
    public static List<string?> Execute(IDbConnection connection, int UserId)
    {
        const string sql = @"
SELECT [u].[Email]
FROM [{{schema}}].[User] AS [u]
WHERE [u].[UserId] = @UserId";

        return connection.Query<string?>(sql, new { UserId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as deployed in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Schema: every table is written as [{{schema}}].[<Table>]; DbConstants.CofoundrySchema is not resolved to a literal because the rules require the placeholder. Table names come from ToTable(nameof(X)) in each *Map.cs file.",
    "Column names follow EF Core conventions (property name = column name) except the two explicit HasColumnName mappings: ImageAsset.DefaultAnchorLocation -> ImageCropAnchorLocationId and PageGroup.ParentGroupId -> ParentPageGroupId. Because the entity property names had to be kept, these two columns are aliased back to the property name in SQL (AS [DefaultAnchorLocation], AS [ParentGroupId]) so Dapper's default name matching works. MatchNamesWithUnderscores stays false.",
    "Entity classes contain only scalar column properties. Navigation properties, collection properties and helper methods (GetId, IsCustomEntityTemplate, IsAnonymousRole, GetUniqueCode, IsEnabled, CanSignIn, ...) are dropped because Dapper cannot hydrate them from a single SELECT and they are not columns.",
    "Dapper cannot materialise navigation collections, so Include(...)/ThenInclude(...) are not translated into extra result columns. Only the rows of the query's own result set are returned; the Include'd navigations (e.g. Page.AccessRules, PageDirectory.AccessRules, PageVersion.Creator, PageBlockType.PageBlockTemplates) are omitted. In EF Core those Includes are separate statements anyway and do not change the rows of the primary query. Filters/orderings that reference a navigation (e.g. !p.PageTemplate.IsArchived, !p.PageBlockType.IsArchived) are translated as INNER JOIN + WHERE on the principal table, which yields the same rows because these relationships are required.",
    "Projections (Select(x => new ...)) return List<dynamic> with each projected member aliased to its name. Where a projection also carried a whole entity or a navigation (PageGroupSummaryQueryModel.PageGroup/Creator, PageDirectoryTreeNodeQueryModel.Creator), the root entity's columns plus the computed members are returned and the navigation entity columns are omitted, since Dapper has no way to reassemble a nested object from one row.",
    "Single-scalar projections return the scalar list type instead of List<dynamic>: List<int> for GetOrderedBlockIds and List<string?> for the User.Email projection in ValidateUserAccountVerificationByEmailQuery.",
    "Method/class naming: each source query gets its own file and its own static class. The class is named after the Cofoundry query class the handler executes (e.g. GetAllActiveLocalesQuery); when one handler contains several distinct queries the additional classes are suffixed with the source method name (e.g. GetPageAccessRuleSetDetailsByPageIdQueryMapInheritedRules). Method names are the source method names with the Async suffix removed (GetUser, GetAllLocales, Query, Execute, MapInheritedRules, QueryPage, QueryBlock, GetOrderedBlockIds, GetPages, GetPageVersions, ...).",
    "Parameter names are taken verbatim from the source, including PascalCase for query-object members (PageId, Id, UserId, PageIds) and camelCase for locals (userAreaCode, uniqueUsername, email, id, publishStatusQueryId).",
    "Collection parameters (Contains) use Dapper's list expansion written as 'IN @ParamName' (for example 'WHERE [p].[PageId] IN @PageIds'), relying on Dapper expanding the IEnumerable into the parenthesised parameter list. An empty collection is not special-cased.",
    "Cofoundry's custom query extensions are not in the input: FilterActive(), FilterByDescendantId(), FilterNotSelfReferencing(), FilterByPageId(), FilterByPageVersionId() and FilterByStatus(). FilterByPageId/FilterByPageVersionId were translated as equality on PageId/PageVersionId because their meaning is unambiguous. FilterByStatus(publishStatus, executionDate) was translated as an equality on PagePublishStatusQuery.PublishStatusQueryId (the lookup cache key) and the executionDate component was dropped. FilterActive(), FilterByDescendantId() and FilterNotSelfReferencing() have no visible body and were dropped; the only equivalent explicit predicate present in the source was kept.",
    "Enum literals used inside LINQ were translated to their numeric values: (int)WorkFlowStatus.Draft is written as 1 in GetPageVersionSummariesByPageIdQuery and GetUpdatePageDraftVersionCommandByIdQuery. Where the source computed the value in C# ((short)PublishStatusQuery.Latest, query.PublishStatus) it became a parameter instead: publishStatusQueryId (short) in GetPageSummariesByIdRangeQuery and PublishStatus (short) in the two publish-status lookup queries. The Cofoundry enums themselves are not part of the input so they could not be kept as types.",
    "Queries that only exist as commented-out code in the input (GetPageRegionDetailsByPageVersionIdQueryHandler.GetRegionsAsync, the publish-status branches of GetPageRenderDetailsByIdQueryHandler / GetPageRenderSummaryByIdQueryHandler, GetPageRenderDetailsByIdRangeQueryHandler.GetPagesAsync) were translated as written, because the surrounding source in those handlers does not compile. Commented-out blocks that merely duplicate an active query (the older versions in the two *AccessRule* handlers and in GetPageRenderDetailsByIdQueryHandler.QueryPageAsync) were not duplicated. The commented-out PageVersion count in GetPageTemplateDetailsByIdQueryHandler was dropped: its result is never used and the source contains no SQL shape for it.",
    "FirstOrDefault/SingleOrDefault queries are returned as List<T> as required by the query-file shape; the caller takes the first element. Rows are ordered exactly as the source orders them; where the source has no OrderBy no ORDER BY is emitted.",
    "Boolean columns are compared with = 1 / = 0 and null-checks with IS NULL; negations of booleans in projections are written as CASE WHEN col = 0 THEN 1 ELSE 0 END (ShowInSiteMap) and Count == 0 checks as (SELECT COUNT(*)) = 0 wrapped in CASE (IsPreviousVersion).",
    "Dapper's Query<T> is always materialised with ToList(); the connection is used as given, no transaction, command timeout or type map is configured.",
    "The [Obsolete] attributes on ImageAssetGroup, ImageAssetGroupItem, PageGroup and PageGroupItem were kept; no other file references those types, so no obsolete warnings are introduced."
  ]
}
```