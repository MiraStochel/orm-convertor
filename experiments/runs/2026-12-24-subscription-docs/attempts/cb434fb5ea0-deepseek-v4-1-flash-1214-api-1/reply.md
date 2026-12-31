FILE: User.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class User
{
    public int UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Password { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime LastPasswordChangeDate { get; set; }
    public DateTime? PreviousSignInDate { get; set; }
    public DateTime? LastSignInDate { get; set; }
    public bool RequirePasswordChange { get; set; }
    public int? CreatorId { get; set; }
    public int RoleId { get; set; }
    public string UserAreaCode { get; set; } = string.Empty;
    public int? PasswordHashVersion { get; set; }
    public bool? IsSystemAccount { get; set; }
    public int? EmailDomainId { get; set; }
    public string? UniqueEmail { get; set; }
    public string UniqueUsername { get; set; } = string.Empty;
    public string SecurityStamp { get; set; } = string.Empty;
    public DateTime? AccountVerifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public DateTime? DeactivatedDate { get; set; }
    public string? DisplayName { get; set; }
}
```

FILE: UserArea.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;
    public string? Name { get; set; }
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

FILE: RolePermission.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class RolePermission
{
    public int RoleId { get; set; }
    public int PermissionId { get; set; }
}
```

FILE: EmailDomain.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class EmailDomain
{
    public int EmailDomainId { get; set; }
    public string Name { get; set; } = string.Empty;
    public byte[] NameHash { get; set; } = [];
    public DateTime CreateDate { get; set; }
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

FILE: ImageAsset.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class ImageAsset
{
    public int ImageAssetId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public int WidthInPixels { get; set; }
    public int HeightInPixels { get; set; }
    public string FileExtension { get; set; } = string.Empty;
    public long FileSizeInBytes { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public DateTime UpdateDate { get; set; }
    public int? ImageCropAnchorLocationId { get; set; }
    public int UpdaterId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime FileUpdateDate { get; set; }
    public string FileNameOnDisk { get; set; } = string.Empty;
    public string VerificationToken { get; set; } = string.Empty;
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

FILE: ImageAssetGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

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

public class ImageAssetGroupItem
{
    public int ImageAssetId { get; set; }
    public int ImageAssetGroupId { get; set; }
    public int CreatorId { get; set; }
    public DateTime CreateDate { get; set; }
    public int Ordering { get; set; }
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
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public int? AccessRuleViolationActionId { get; set; }
    public string? UserAreaCodeForSignInRedirect { get; set; }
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

FILE: PageDirectoryPath.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryPath
{
    public int PageDirectoryId { get; set; }
    public string FullUrlPath { get; set; } = string.Empty;
    public int Depth { get; set; }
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

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageDirectoryAccessRule
{
    public int PageDirectoryAccessRuleId { get; set; }
    public int PageDirectoryId { get; set; }
    public string UserAreaCode { get; set; } = string.Empty;
    public int? RoleId { get; set; }
    public int CreatorId { get; set; }
    public DateTime CreateDate { get; set; }
}
```

FILE: PageTemplate.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageTemplate
{
    public int PageTemplateId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreateDate { get; set; }
    public string FullPath { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? CustomEntityDefinitionCode { get; set; }
    public string? CustomEntityModelType { get; set; }
    public int PageTypeId { get; set; }
    public bool IsArchived { get; set; }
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
    public DateTime CreateDate { get; set; }
    public bool IsCustomEntityRegion { get; set; }
    public DateTime UpdateDate { get; set; }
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
    public DateTime CreateDate { get; set; }
    public bool IsArchived { get; set; }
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
    public string FileName { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; }
    public string? Description { get; set; }
}
```

FILE: Page.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Page
{
    public int PageId { get; set; }
    public int PageDirectoryId { get; set; }
    public int? LocaleId { get; set; }
    public string UrlPath { get; set; } = string.Empty;
    public int PageTypeId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public string? CustomEntityDefinitionCode { get; set; }
    public string PublishStatusCode { get; set; } = string.Empty;
    public DateTime? PublishDate { get; set; }
    public int AccessRuleViolationActionId { get; set; }
    public string? UserAreaCodeForSignInRedirect { get; set; }
    public DateTime? LastPublishDate { get; set; }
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

FILE: PageGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageGroup
{
    public int PageGroupId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public int? ParentPageGroupId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageGroupItem
{
    public int PageId { get; set; }
    public int PageGroupId { get; set; }
    public int Ordering { get; set; }
    public int CreatorId { get; set; }
    public DateTime CreateDate { get; set; }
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
    public int CreatorId { get; set; }
    public DateTime CreateDate { get; set; }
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
    public string Title { get; set; } = string.Empty;
    public string? MetaDescription { get; set; }
    public int WorkFlowStatusId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public bool ExcludeFromSitemap { get; set; }
    public string? OpenGraphTitle { get; set; }
    public string? OpenGraphDescription { get; set; }
    public int? OpenGraphImageId { get; set; }
    public int DisplayVersion { get; set; }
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
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public DateTime UpdateDate { get; set; }
    public int? PageBlockTypeTemplateId { get; set; }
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

FILE: AuthenticateUserCredentialsQueryHandler.AuthenticateUserCredentialsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> AuthenticateUserCredentialsQuery(IDbConnection connection, string UserAreaCode, string Username)
    {
        const string sql = @"
SELECT TOP (1) u.*
FROM [{{schema}}].[User] u
WHERE u.UserAreaCode = @UserAreaCode
  AND u.UniqueUsername = @Username
  AND u.IsSystemAccount = 0
  AND u.DeletedDate IS NULL
  AND u.DeactivatedDate IS NULL;";

        return connection.Query<User>(sql, new { UserAreaCode, Username }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.GetAllActiveLocalesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler
{
    public static List<Locale> GetAllActiveLocalesQuery(IDbConnection connection)
    {
        const string sql = @"
SELECT l.*
FROM [{{schema}}].[Locale] l
WHERE l.IsActive = 1
ORDER BY l.LocaleName;";

        return connection.Query<Locale>(sql, new { }).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.GetAllPageBlockTypeSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler
{
    public static List<PageBlockType> GetAllPageBlockTypeSummariesQuery(IDbConnection connection)
    {
        const string sql = @"
SELECT t.*
FROM [{{schema}}].[PageBlockType] t
WHERE t.IsArchived = 0
ORDER BY t.Name;";

        return connection.Query<PageBlockType>(sql, new { }).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.GetAllPageDirectoryRoutesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static List<PageDirectory> GetAllPageDirectoryRoutesQuery(IDbConnection connection)
    {
        const string sql = @"
SELECT d.*
FROM [{{schema}}].[PageDirectory] d;";

        return connection.Query<PageDirectory>(sql, new { }).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.GetAllPageGroupMicroSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static List<dynamic> GetAllPageGroupMicroSummariesQuery(IDbConnection connection)
    {
        const string sql = @"
SELECT g.GroupName AS [Name],
       g.PageGroupId,
       g.ParentPageGroupId AS [ParentGroupId]
FROM [{{schema}}].[PageGroup] g
ORDER BY g.GroupName;";

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.GetAllPageGroupSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    public static List<dynamic> GetAllPageGroupSummariesQuery(IDbConnection connection)
    {
        const string sql = @"
SELECT g.*,
       u.UserId AS [Creator_UserId],
       u.FirstName AS [Creator_FirstName],
       u.LastName AS [Creator_LastName],
       u.Email AS [Creator_Email],
       u.Username AS [Creator_Username],
       u.Password AS [Creator_Password],
       u.CreateDate AS [Creator_CreateDate],
       u.LastPasswordChangeDate AS [Creator_LastPasswordChangeDate],
       u.PreviousSignInDate AS [Creator_PreviousSignInDate],
       u.LastSignInDate AS [Creator_LastSignInDate],
       u.RequirePasswordChange AS [Creator_RequirePasswordChange],
       u.CreatorId AS [Creator_CreatorId],
       u.RoleId AS [Creator_RoleId],
       u.UserAreaCode AS [Creator_UserAreaCode],
       u.PasswordHashVersion AS [Creator_PasswordHashVersion],
       u.IsSystemAccount AS [Creator_IsSystemAccount],
       u.EmailDomainId AS [Creator_EmailDomainId],
       u.UniqueEmail AS [Creator_UniqueEmail],
       u.UniqueUsername AS [Creator_UniqueUsername],
       u.SecurityStamp AS [Creator_SecurityStamp],
       u.AccountVerifiedDate AS [Creator_AccountVerifiedDate],
       u.DeletedDate AS [Creator_DeletedDate],
       u.DeactivatedDate AS [Creator_DeactivatedDate],
       u.DisplayName AS [Creator_DisplayName],
       (SELECT COUNT(*)
        FROM [{{schema}}].[PageGroupItem] pgi
        WHERE pgi.PageGroupId = g.PageGroupId) AS [NumPages]
FROM [{{schema}}].[PageGroup] g
LEFT JOIN [{{schema}}].[User] u ON u.UserId = g.CreatorId
ORDER BY g.GroupName;";

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.GetAllPageTemplateMicroSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    public static List<PageTemplate> GetAllPageTemplateMicroSummariesQuery(IDbConnection connection)
    {
        const string sql = @"
SELECT t.*
FROM [{{schema}}].[PageTemplate] t
WHERE t.IsArchived = 0
ORDER BY t.FileName;";

        return connection.Query<PageTemplate>(sql, new { }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.GetPageAccessRuleSetDetailsByPageIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageAccessRuleSetDetailsByPageIdQueryHandler
{
    public static List<Page> GetPageAccessRuleSetDetailsByPageIdQuery(IDbConnection connection, int PageId)
    {
        const string sql = @"
SELECT TOP (2) p.*
FROM [{{schema}}].[Page] p
WHERE p.PageId = @PageId;";

        return connection.Query<Page>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.MapInheritedRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageAccessRuleSetDetailsByPageIdQueryHandler
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int PageId)
    {
        const string sql = @"
SELECT c.*
FROM [{{schema}}].[PageDirectoryClosure] c
INNER JOIN [{{schema}}].[Page] p ON p.PageDirectoryId = c.DescendantPageDirectoryId
WHERE p.PageId = @PageId
  AND EXISTS (
      SELECT 1
      FROM [{{schema}}].[PageDirectoryAccessRule] r
      WHERE r.PageDirectoryId = c.AncestorPageDirectoryId
  )
ORDER BY c.Distance DESC;";

        return connection.Query<PageDirectoryClosure>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.GetPageDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    public static List<PageVersion> GetPageDetailsByIdQuery(IDbConnection connection, int PageId)
    {
        const string sql = @"
SELECT TOP (1) v.*
FROM [{{schema}}].[PageVersion] v
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
WHERE t.IsArchived = 0
  AND v.PageId = @PageId
ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
         CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
         v.CreateDate DESC;";

        return connection.Query<PageVersion>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
{
    public static List<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryIdQuery(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = @"
SELECT TOP (2) d.*
FROM [{{schema}}].[PageDirectory] d
WHERE d.PageDirectoryId = @PageDirectoryId;";

        return connection.Query<PageDirectory>(sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.MapInheritedRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
{
    public static List<PageDirectoryClosure> MapInheritedRules(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = @"
SELECT c.*
FROM [{{schema}}].[PageDirectoryClosure] c
WHERE c.DescendantPageDirectoryId = @PageDirectoryId
  AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
  AND EXISTS (
      SELECT 1
      FROM [{{schema}}].[PageDirectoryAccessRule] r
      WHERE r.PageDirectoryId = c.AncestorPageDirectoryId
  )
ORDER BY c.Distance DESC;";

        return connection.Query<PageDirectoryClosure>(sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.GetPageDirectoryEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageDirectoryIds)
    {
        const string sql = @"
SELECT d.PageDirectoryId AS [RootEntityId],
       COALESCE(d.Name, d.UrlPath) AS [RootEntityTitle],
       CAST(NULL AS nvarchar(max)) AS [EntityDefinitionName],
       CAST(NULL AS char(6)) AS [EntityDefinitionCode]
FROM [{{schema}}].[PageDirectory] d
WHERE d.PageDirectoryId IN @PageDirectoryIds;";

        return connection.Query<dynamic>(sql, new { PageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.GetPageDirectoryTreeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    public static List<dynamic> GetPageDirectoryTreeQuery(IDbConnection connection)
    {
        const string sql = @"
SELECT d.*,
       u.UserId AS [Creator_UserId],
       u.FirstName AS [Creator_FirstName],
       u.LastName AS [Creator_LastName],
       u.Email AS [Creator_Email],
       u.Username AS [Creator_Username],
       u.Password AS [Creator_Password],
       u.CreateDate AS [Creator_CreateDate],
       u.LastPasswordChangeDate AS [Creator_LastPasswordChangeDate],
       u.PreviousSignInDate AS [Creator_PreviousSignInDate],
       u.LastSignInDate AS [Creator_LastSignInDate],
       u.RequirePasswordChange AS [Creator_RequirePasswordChange],
       u.CreatorId AS [Creator_CreatorId],
       u.RoleId AS [Creator_RoleId],
       u.UserAreaCode AS [Creator_UserAreaCode],
       u.PasswordHashVersion AS [Creator_PasswordHashVersion],
       u.IsSystemAccount AS [Creator_IsSystemAccount],
       u.EmailDomainId AS [Creator_EmailDomainId],
       u.UniqueEmail AS [Creator_UniqueEmail],
       u.UniqueUsername AS [Creator_UniqueUsername],
       u.SecurityStamp AS [Creator_SecurityStamp],
       u.AccountVerifiedDate AS [Creator_AccountVerifiedDate],
       u.DeletedDate AS [Creator_DeletedDate],
       u.DeactivatedDate AS [Creator_DeactivatedDate],
       u.DisplayName AS [Creator_DisplayName],
       (SELECT COUNT(*)
        FROM [{{schema}}].[Page] p
        WHERE p.PageDirectoryId = d.PageDirectoryId) AS [NumPages]
FROM [{{schema}}].[PageDirectory] d
LEFT JOIN [{{schema}}].[User] u ON u.UserId = d.CreatorId;";

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.GetPageRegionDetailsByPageVersionIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static List<dynamic> GetPageRegionDetailsByPageVersionIdQuery(IDbConnection connection, int PageVersionId)
    {
        const string sql = @"
SELECT r.PageTemplateRegionId,
       r.Name
FROM [{{schema}}].[PageVersion] v
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
INNER JOIN [{{schema}}].[PageTemplateRegion] r ON r.PageTemplateId = t.PageTemplateId
WHERE v.PageVersionId = @PageVersionId
  AND t.IsArchived = 0
  AND r.IsCustomEntityRegion = 0
ORDER BY r.UpdateDate;";

        return connection.Query<dynamic>(sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.GetPageVersionBlocksAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static List<PageVersionBlock> GetPageVersionBlocksAsync(IDbConnection connection, int PageVersionId)
    {
        const string sql = @"
SELECT b.*
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
WHERE bt.IsArchived = 0
  AND b.PageVersionId = @PageVersionId;";

        return connection.Query<PageVersionBlock>(sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.GetPageRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRenderDetailsByIdQueryHandler
{
    public static List<PageVersion> GetPageRenderDetailsByIdQuery(IDbConnection connection, int PageId, int PublishStatus, int? PageVersionId)
    {
        const string sql = @"
SELECT TOP (1) v.*
FROM [{{schema}}].[PageVersion] v
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
WHERE t.IsArchived = 0
  AND v.PageId = @PageId
  AND (
      (@PublishStatus = 3 AND v.PageVersionId = @PageVersionId)
      OR
      (@PublishStatus <> 3 AND EXISTS (
          SELECT 1
          FROM [{{schema}}].[PagePublishStatusQuery] q
          WHERE q.PageId = v.PageId
            AND q.PageVersionId = v.PageVersionId
            AND q.PublishStatusQueryId = @PublishStatus
      ))
  );";

        return connection.Query<PageVersion>(sql, new { PageId, PublishStatus, PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.GetPageBlocksAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRenderDetailsByIdQueryHandler
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, int PageVersionId)
    {
        const string sql = @"
SELECT b.*
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
WHERE bt.IsArchived = 0
  AND b.PageVersionId = @PageVersionId;";

        return connection.Query<PageVersionBlock>(sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.GetPageRenderDetailsByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static List<PageVersion> GetPageRenderDetailsByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageIds, int PublishStatus)
    {
        const string sql = @"
SELECT v.*
FROM [{{schema}}].[PagePublishStatusQuery] q
INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
WHERE q.PublishStatusQueryId = @PublishStatus
  AND t.IsArchived = 0
  AND q.PageId IN @PageIds;";

        return connection.Query<PageVersion>(sql, new { PageIds, PublishStatus }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.GetPageBlocksAsync.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static List<PageVersionBlock> GetPageBlocksAsync(IDbConnection connection, IEnumerable<int> PageVersionIds)
    {
        const string sql = @"
SELECT b.*
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
WHERE bt.IsArchived = 0
  AND b.PageVersionId IN @PageVersionIds;";

        return connection.Query<PageVersionBlock>(sql, new { PageVersionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.GetPageRenderSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    public static List<PageVersion> GetPageRenderSummaryByIdQuery(IDbConnection connection, int PageId, int PublishStatus, int? PageVersionId)
    {
        const string sql = @"
SELECT TOP (1) v.*
FROM [{{schema}}].[PageVersion] v
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
WHERE t.IsArchived = 0
  AND v.PageId = @PageId
  AND (
      (@PublishStatus = 3 AND v.PageVersionId = @PageVersionId)
      OR
      (@PublishStatus <> 3 AND EXISTS (
          SELECT 1
          FROM [{{schema}}].[PagePublishStatusQuery] q
          WHERE q.PageId = v.PageId
            AND q.PageVersionId = v.PageVersionId
            AND q.PublishStatusQueryId = @PublishStatus
      ))
  );";

        return connection.Query<PageVersion>(sql, new { PageId, PublishStatus, PageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.GetPages.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRouteLookupQueryHandler
{
    public static List<Page> GetPages(IDbConnection connection)
    {
        const string sql = @"
SELECT p.*
FROM [{{schema}}].[Page] p;";

        return connection.Query<Page>(sql, new { }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.GetPageVersions.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRouteLookupQueryHandler
{
    public static List<dynamic> GetPageVersions(IDbConnection connection)
    {
        const string sql = @"
SELECT v.PageId,
       v.PageVersionId,
       v.Title,
       v.WorkFlowStatusId,
       v.CreateDate,
       v.ExcludeFromSitemap,
       v.PageTemplateId
FROM [{{schema}}].[PageVersion] v
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
WHERE t.IsArchived = 0;";

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.GetPageTemplates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRouteLookupQueryHandler
{
    public static List<dynamic> GetPageTemplates(IDbConnection connection)
    {
        const string sql = @"
SELECT t.PageTemplateId,
       CAST(CASE WHEN EXISTS (
           SELECT 1
           FROM [{{schema}}].[PageTemplateRegion] r
           WHERE r.PageTemplateId = t.PageTemplateId
             AND r.IsCustomEntityRegion = 0
       ) THEN 1 ELSE 0 END AS bit) AS [HasPageRegions],
       CAST(CASE WHEN EXISTS (
           SELECT 1
           FROM [{{schema}}].[PageTemplateRegion] r
           WHERE r.PageTemplateId = t.PageTemplateId
             AND r.IsCustomEntityRegion = 1
       ) THEN 1 ELSE 0 END AS bit) AS [HasCustomEntityRegions]
FROM [{{schema}}].[PageTemplate] t
WHERE t.IsArchived = 0;";

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.GetAccessRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageRouteLookupQueryHandler
{
    public static List<PageAccessRule> GetAccessRules(IDbConnection connection)
    {
        const string sql = @"
SELECT r.*
FROM [{{schema}}].[PageAccessRule] r
ORDER BY r.UserAreaCode, r.RoleId;";

        return connection.Query<PageAccessRule>(sql, new { }).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.GetPageSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    public static List<Page> GetPageSummariesByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageIds)
    {
        const string sql = @"
SELECT p.*
FROM [{{schema}}].[PagePublishStatusQuery] q
INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
INNER JOIN [{{schema}}].[Page] p ON p.PageId = q.PageId
WHERE q.PublishStatusQueryId = 1
  AND t.IsArchived = 0
  AND q.PageId IN @PageIds;";

        return connection.Query<Page>(sql, new { PageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.GetPageTemplateDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<PageTemplate> GetPageTemplateDetailsByIdQuery(IDbConnection connection, int PageTemplateId)
    {
        const string sql = @"
SELECT TOP (2) t.*
FROM [{{schema}}].[PageTemplate] t
WHERE t.PageTemplateId = @PageTemplateId;";

        return connection.Query<PageTemplate>(sql, new { PageTemplateId }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.CountPageVersions.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<dynamic> CountPageVersions(IDbConnection connection, int PageTemplateId)
    {
        const string sql = @"
SELECT COUNT(DISTINCT v.PageId) AS [Count]
FROM [{{schema}}].[PageVersion] v
WHERE v.PageTemplateId = @PageTemplateId;";

        return connection.Query<dynamic>(sql, new { PageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageVersionBlockEntityMicroSummariesByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageVersionBlockIds)
    {
        const string sql = @"
SELECT b.PageVersionBlockId AS [ChildEntityId],
       v.PageId AS [RootEntityId],
       v.Title AS [RootEntityTitle],
       CAST(NULL AS char(6)) AS [EntityDefinitionCode],
       CAST(NULL AS nvarchar(max)) AS [EntityDefinitionName],
       CAST(CASE WHEN (
           SELECT COUNT(*)
           FROM [{{schema}}].[PagePublishStatusQuery] q
           WHERE q.PageVersionId = v.PageVersionId
       ) = 0 THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId
INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
WHERE bt.IsArchived = 0
  AND b.PageVersionBlockId IN @PageVersionBlockIds;";

        return connection.Query<dynamic>(sql, new { PageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.GetPageVersionBlockRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageVersionBlockRenderDetailsByIdQueryHandler
{
    public static List<dynamic> GetPageVersionBlockRenderDetailsByIdQuery(IDbConnection connection, int PageVersionBlockId)
    {
        const string sql = @"
SELECT TOP (2) b.*,
       bt.FileName AS [BlockTypeFileName]
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
WHERE bt.IsArchived = 0
  AND b.PageVersionBlockId = @PageVersionBlockId;";

        return connection.Query<dynamic>(sql, new { PageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.GetOrderedBlockIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static partial class GetPageVersionBlockRenderDetailsByIdQueryHandler
{
    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int PageVersionId, int PageTemplateRegionId)
    {
        const string sql = @"
SELECT b.PageVersionBlockId
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
WHERE bt.IsArchived = 0
  AND b.PageVersionId = @PageVersionId
  AND b.PageTemplateRegionId = @PageTemplateRegionId
ORDER BY b.Ordering;";

        return connection.Query<dynamic>(sql, new { PageVersionId, PageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.GetPageVersionEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageVersionEntityMicroSummariesByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageVersionIds)
    {
        const string sql = @"
SELECT v.PageVersionId AS [ChildEntityId],
       v.PageId AS [RootEntityId],
       v.Title AS [RootEntityTitle],
       CAST(NULL AS char(6)) AS [EntityDefinitionCode],
       CAST(NULL AS nvarchar(max)) AS [EntityDefinitionName],
       CAST(CASE WHEN (
           SELECT COUNT(*)
           FROM [{{schema}}].[PagePublishStatusQuery] q
           WHERE q.PageVersionId = v.PageVersionId
       ) = 0 THEN 1 ELSE 0 END AS bit) AS [IsPreviousVersion]
FROM [{{schema}}].[PageVersion] v
WHERE v.PageVersionId IN @PageVersionIds;";

        return connection.Query<dynamic>(sql, new { PageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.GetPageVersionSummariesByPageIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    public static List<PageVersion> GetPageVersionSummariesByPageIdQuery(IDbConnection connection, int PageId, int PageNumber, int PageSize)
    {
        const string sql = @"
SELECT v.*
FROM [{{schema}}].[PageVersion] v
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
WHERE t.IsArchived = 0
  AND v.PageId = @PageId
ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
         v.CreateDate DESC
OFFSET ((@PageNumber - 1) * @PageSize) ROWS
FETCH NEXT @PageSize ROWS ONLY;";

        return connection.Query<PageVersion>(sql, new { PageId, PageNumber, PageSize }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.GetRoleDetailsByRoleCodeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static List<dynamic> GetRoleDetailsByRoleCodeQuery(IDbConnection connection)
    {
        const string sql = @"
SELECT r.RoleCode,
       r.RoleId
FROM [{{schema}}].[Role] r
WHERE r.RoleCode IS NOT NULL;";

        return connection.Query<dynamic>(sql, new { }).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.GetUpdateCurrentUserCommandById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdateCurrentUserCommandById(IDbConnection connection, int UserId)
    {
        const string sql = @"
SELECT TOP (2) u.Email,
       u.FirstName,
       u.LastName
FROM [{{schema}}].[User] u
WHERE u.UserId = @UserId
  AND u.IsSystemAccount = 0
  AND u.DeletedDate IS NULL
  AND u.DeactivatedDate IS NULL;";

        return connection.Query<dynamic>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.GetUpdatePageAccessRuleSetCommandById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    public static List<Page> GetUpdatePageAccessRuleSetCommandById(IDbConnection connection, int Id)
    {
        const string sql = @"
SELECT TOP (2) p.*
FROM [{{schema}}].[Page] p
WHERE p.PageId = @Id;";

        return connection.Query<Page>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.GetUpdatePageCommandById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler
{
    public static List<Page> GetUpdatePageCommandById(IDbConnection connection, int Id)
    {
        const string sql = @"
SELECT TOP (2) p.*
FROM [{{schema}}].[Page] p
WHERE p.PageId = @Id;";

        return connection.Query<Page>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.GetUpdatePageDirectoryAccessRuleSetCommandById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    public static List<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandById(IDbConnection connection, int Id)
    {
        const string sql = @"
SELECT TOP (2) d.*
FROM [{{schema}}].[PageDirectory] d
WHERE d.PageDirectoryId = @Id;";

        return connection.Query<PageDirectory>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.GetUpdatePageDirectoryCommandById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    public static List<PageDirectory> GetUpdatePageDirectoryCommandById(IDbConnection connection, int Id)
    {
        const string sql = @"
SELECT TOP (2) d.*
FROM [{{schema}}].[PageDirectory] d
WHERE d.PageDirectoryId = @Id;";

        return connection.Query<PageDirectory>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.GetUpdatePageDraftVersionCommandById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageDraftVersionCommandById(IDbConnection connection, int Id)
    {
        const string sql = @"
SELECT TOP (2)
       v.MetaDescription,
       v.OpenGraphDescription,
       v.OpenGraphImageId,
       v.OpenGraphTitle,
       v.PageId,
       CAST(CASE WHEN v.ExcludeFromSitemap = 0 THEN 1 ELSE 0 END AS bit) AS [ShowInSiteMap],
       v.Title
FROM [{{schema}}].[PageVersion] v
INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
WHERE t.IsArchived = 0
  AND v.PageId = @Id
  AND v.WorkFlowStatusId = 1;";

        return connection.Query<dynamic>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.GetUpdatePageVersionBlockCommandById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageVersionBlockCommandById(IDbConnection connection, int Id)
    {
        const string sql = @"
SELECT TOP (2) b.*,
       bt.FileName AS [BlockTypeFileName]
FROM [{{schema}}].[PageVersionBlock] b
INNER JOIN [{{schema}}].[PageBlockType] bt ON bt.PageBlockTypeId = b.PageBlockTypeId
WHERE b.PageVersionBlockId = @Id;";

        return connection.Query<dynamic>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.GetUpdateUserCommandById.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler
{
    public static List<User> GetUpdateUserCommandById(IDbConnection connection, int Id)
    {
        const string sql = @"
SELECT TOP (2) u.*
FROM [{{schema}}].[User] u
WHERE u.DeletedDate IS NULL
  AND u.IsSystemAccount = 0
  AND u.UserId = @Id;";

        return connection.Query<User>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.GetUserDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler
{
    public static List<User> GetUserDetailsByIdQuery(IDbConnection connection, int UserId)
    {
        const string sql = @"
SELECT TOP (2) u.*
FROM [{{schema}}].[User] u
WHERE u.UserId = @UserId;";

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.GetUserMicroSummaryByEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    public static List<User> GetUserMicroSummaryByEmailQuery(IDbConnection connection, string UserAreaCode, string Email)
    {
        const string sql = @"
SELECT TOP (2) u.*
FROM [{{schema}}].[User] u
WHERE u.UserAreaCode = @UserAreaCode
  AND u.Email = @Email;";

        return connection.Query<User>(sql, new { UserAreaCode, Email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.GetUserMicroSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    public static List<User> GetUserMicroSummaryByIdQuery(IDbConnection connection, int UserId)
    {
        const string sql = @"
SELECT TOP (2) u.*
FROM [{{schema}}].[User] u
WHERE u.UserId = @UserId;";

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.GetUserMicroSummaryByUsernameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    public static List<User> GetUserMicroSummaryByUsernameQuery(IDbConnection connection, string UserAreaCode, string Username)
    {
        const string sql = @"
SELECT TOP (2) u.*
FROM [{{schema}}].[User] u
WHERE u.UserAreaCode = @UserAreaCode
  AND u.UniqueUsername = @Username;";

        return connection.Query<User>(sql, new { UserAreaCode, Username }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.GetUserSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    public static List<User> GetUserSummaryByIdQuery(IDbConnection connection, int UserId)
    {
        const string sql = @"
SELECT TOP (2) u.*
FROM [{{schema}}].[User] u
WHERE u.UserId = @UserId;";

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.ValidateUserAccountVerificationByEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    public static List<dynamic> ValidateUserAccountVerificationByEmailQuery(IDbConnection connection, int UserId)
    {
        const string sql = @"
SELECT TOP (2) u.Email
FROM [{{schema}}].[User] u
WHERE u.UserId = @UserId;";

        return connection.Query<dynamic>(sql, new { UserId }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (GPT-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "EF Core map/configuration and DbContext files have no direct Dapper equivalent; their table, key, column, nullability and foreign-key information is represented by the generated entity classes and by the SQL in the query files.",
    "Navigation properties, collection properties and entity methods were omitted from the Dapper entity classes because the required role is a plain class containing only column-backed public properties with getters and setters.",
    "The two EF column aliases were applied to property names required by Dapper's default column-to-property matching: ImageAsset.ImageCropAnchorLocationId and PageGroup.ParentPageGroupId.",
    "Dapper projections are returned as List<dynamic>; complex EF projections that contained nested entities were flattened into columns, with joined entity columns prefixed where necessary.",
    "EF Include calls do not change the root-row result of the Dapper queries; related collections are not materialized because the required Dapper entity classes contain no navigation properties.",
    "Enum numeric values not defined in the supplied files were assumed as follows: WorkFlowStatus Draft=1 and Published=2; PublishStatusQuery Published=0, Latest=1, PreferPublished=2 and SpecificVersion=3. These values are used in SQL literals/comparisons.",
    "Normalization performed outside the database by IUserDataFormatter could not be reproduced in SQL; the query methods take the source query properties (Username or Email) directly and compare them with UniqueUsername or Email respectively.",
    "Entity-definition name and code values supplied by repositories rather than database tables in the original handlers are represented as NULL projection columns because those constants were not supplied in the message.",
    "Paging for GetPageVersionSummariesByPageId was translated using PageNumber and PageSize parameters and SQL Server OFFSET/FETCH, assuming positive values.",
    "SingleOrDefault queries use TOP (2) and FirstOrDefault queries use TOP (1) to preserve the original row-limiting behavior; Dapper returns the rows as a list rather than throwing on multiple rows.",
    "The placeholder {{schema}} is written literally in every SQL table reference as required."
  ]
}
```