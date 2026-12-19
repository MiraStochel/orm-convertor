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

    public int? DefaultAnchorLocation { get; set; }

    public int UpdaterId { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime FileUpdateDate { get; set; }

    public string FileNameOnDisk { get; set; } = string.Empty;

    public string VerificationToken { get; set; } = string.Empty;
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

    public string FullUrlPath { get; set; } = string.Empty;

    public int Depth { get; set; }
}
```

FILE: PageGroup.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class PageGroup
{
    public int PageGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public int? ParentGroupId { get; set; }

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

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQuery
{
    public static List<User> GetUser(IDbConnection connection, string UserAreaCode, string UniqueUsername)
    {
        const string sql = """
            SELECT TOP (1) u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode
              AND u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UniqueUsername = @UniqueUsername;
            """;

        return connection.Query<User>(sql, new { UserAreaCode, UniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    public static List<Locale> GetAllActiveLocales(IDbConnection connection)
    {
        const string sql = """
            SELECT l.*
            FROM [{{schema}}].[Locale] AS l
            WHERE l.IsActive = 1
            ORDER BY l.LocaleName;
            """;

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    public static List<PageBlockType> GetAllPageBlockTypes(IDbConnection connection)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageBlockType] AS t
            WHERE t.IsArchived = 0
            ORDER BY t.Name;
            """;

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQuery
{
    public static List<PageDirectory> GetAllPageDirectories(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d;
            """;

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    public static List<dynamic> GetAllPageGroupMicroSummaries(IDbConnection connection)
    {
        const string sql = """
            SELECT g.GroupName AS Name,
                   g.PageGroupId,
                   g.ParentPageGroupId AS ParentGroupId
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.GroupName;
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    public static List<PageTemplate> GetAllPageTemplates(IDbConnection connection)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.IsArchived = 0
            ORDER BY t.FileName;
            """;

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQuery
{
    public static List<PageAccessRule> GetPageAccessRules(IDbConnection connection, int PageId)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageAccessRule] AS r
            WHERE r.PageId = @PageId;
            """;

        return connection.Query<PageAccessRule>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQuery
{
    public static List<PageVersion> GetPageVersionById(IDbConnection connection, int PageId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
            ORDER BY
                CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                v.CreateDate DESC;
            """;

        return connection.Query<PageVersion>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery
{
    public static List<PageDirectoryAccessRule> GetPageDirectoryAccessRules(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = """
            SELECT r.*
            FROM [{{schema}}].[PageDirectoryAccessRule] AS r
            WHERE r.PageDirectoryId = @PageDirectoryId;
            """;

        return connection.Query<PageDirectoryAccessRule>(sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> PageDirectoryIds)
    {
        const string sql = """
            SELECT d.PageDirectoryId AS RootEntityId,
                   COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId IN @PageDirectoryIds;
            """;

        return connection.Query<dynamic>(sql, new { PageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQuery
{
    public static List<PageVersion> GetSpecificPageVersion(IDbConnection connection, int PageId, int PageVersionId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
              AND v.PageVersionId = @PageVersionId;
            """;

        return connection.Query<PageVersion>(sql, new { PageId, PageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQuery
{
    public static List<dynamic> GetPageVersionRouteRows(IDbConnection connection)
    {
        const string sql = """
            SELECT v.PageId,
                   v.PageVersionId,
                   v.Title,
                   v.WorkFlowStatusId,
                   v.CreateDate,
                   v.ExcludeFromSitemap,
                   v.PageTemplateId
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
            ORDER BY
                v.PageId,
                CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                v.CreateDate DESC;
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQuery
{
    public static List<Page> GetLatestPagesByIdRange(IDbConnection connection, IEnumerable<int> PageIds)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[Page] AS p ON p.PageId = q.PageId
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PublishStatusQueryId = 1
              AND t.IsArchived = 0
              AND q.PageId IN @PageIds;
            """;

        return connection.Query<Page>(sql, new { PageIds }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageVersionMicroSummaries(IDbConnection connection, IEnumerable<int> PageVersionIds)
    {
        const string sql = """
            SELECT v.PageVersionId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CASE WHEN EXISTS (
                       SELECT 1
                       FROM [{{schema}}].[PagePublishStatusQuery] AS q
                       WHERE q.PageVersionId = v.PageVersionId)
                       THEN CAST(0 AS bit) ELSE CAST(1 AS bit) END AS IsPreviousVersion
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.PageVersionId IN @PageVersionIds;
            """;

        return connection.Query<dynamic>(sql, new { PageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageVersionBlockMicroSummaries(IDbConnection connection, IEnumerable<int> PageVersionBlockIds)
    {
        const string sql = """
            SELECT b.PageVersionBlockId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CASE WHEN EXISTS (
                       SELECT 1
                       FROM [{{schema}}].[PagePublishStatusQuery] AS q
                       WHERE q.PageVersionId = v.PageVersionId)
                       THEN CAST(0 AS bit) ELSE CAST(1 AS bit) END AS IsPreviousVersion
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = b.PageVersionId
            INNER JOIN [{{schema}}].[PageBlockType] AS bt ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionBlockId IN @PageVersionBlockIds;
            """;

        return connection.Query<dynamic>(sql, new { PageVersionBlockIds }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQuery
{
    public static List<Role> GetRoleCodes(IDbConnection connection)
    {
        const string sql = """
            SELECT r.RoleId, r.RoleCode
            FROM [{{schema}}].[Role] AS r
            WHERE r.RoleCode IS NOT NULL;
            """;

        return connection.Query<Role>(sql).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQuery
{
    public static List<PageVersion> GetDraftVersion(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @Id
              AND v.WorkFlowStatusId = 1;
            """;

        return connection.Query<PageVersion>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQuery
{
    public static List<User> GetUser(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.DeletedDate IS NULL
              AND u.IsSystemAccount = 0
              AND u.UserId = @Id;
            """;

        return connection.Query<User>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQuery
{
    public static List<User> GetUserByEmail(IDbConnection connection, string UserAreaCode, string Email)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode
              AND u.Email = @Email;
            """;

        return connection.Query<User>(sql, new { UserAreaCode, Email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQuery
{
    public static List<User> GetUserByUsername(IDbConnection connection, string UserAreaCode, string Username)
    {
        const string sql = """
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode
              AND u.UniqueUsername = @Username;
            """;

        return connection.Query<User>(sql, new { UserAreaCode, Username }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQuery
{
    public static List<PageTemplate> GetPageTemplate(IDbConnection connection, int PageTemplateId)
    {
        const string sql = """
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.PageTemplateId = @PageTemplateId;
            """;

        return connection.Query<PageTemplate>(sql, new { PageTemplateId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, an Anthropic model; the exact version was not given to me by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Scope: the 29 entity classes are translated completely (all columns of each table, navigations removed). Of the query handlers, 21 are translated, one file each, by the Dapper SQL of their main read. The remaining handlers and parts are not translated, as listed below; the reply therefore does not translate every input file.",
    "The DbContext and the EntityTypeConfiguration maps are not written as files (the output rules allow no configuration); their content is used for the table names, schema, column names, lengths and the PageGroup column rename (ParentGroupId maps to ParentPageGroupId, which the SQL aliases).",
    "Namespace of entities and queries: Cofoundry.Domain.Data, the namespace of the input entity classes. Entity files have no using directives; query files have using Dapper and using System.Data.",
    "Entity property types follow the database column where the input type differs: User.IsSystemAccount is bool? (bit NULL), PageDirectory.AccessRuleViolationActionId is int? (int NULL), UserArea.Name is string? (nvarchar NULL). ImageAsset keeps the property name DefaultAnchorLocation for column ImageCropAnchorLocationId, which no translated query reads.",
    "Obsolete attributes of the input classes are not carried over; they would only produce warnings.",
    "Parameter names are the names the source query gives its properties (PageId, PageDirectoryId, PageIds, PageVersionIds, PageVersionBlockIds, PageTemplateId, UserAreaCode, Email, Username, Id, UserId), passed to Dapper as anonymous-object members of the same name. The connection parameter comes first.",
    "Methods return List<T>; a query that returns a single row in the source is translated with TOP (1) where the source takes the first row by ordering or by its filter, and otherwise returns all matching rows, leaving SingleOrDefault's exception on several rows to the caller.",
    "WorkFlowStatus values are not given in the input; Draft is assumed to be 1 and Published 2 (used in the SQL ordering and in the draft filter).",
    "PublishStatusQuery.Latest is not given in the input; it is assumed to be 1 (the PublishStatusQueryId filter of GetPageSummariesByIdRange).",
    "FilterActive for PageVersion, PageBlockType, Page-template joins is read as the template not being archived (PageTemplate.IsArchived = 0) for versions and the block type not archived for blocks, and as no filter for Page, as the excerpt notes say.",
    "The version ordering used by the route lookup (OrderByLatest, not shown in the input) is assumed to equal the draft-then-published-then-newest ordering of the other version queries.",
    "IN lists use Dapper's list expansion (IN @Name with an IEnumerable); an empty list produces no rows, as EF's Contains does.",
    "Email normalisation (NormalizeEmail) and username uniquification (UniquifyUsername) stay in C#: the caller passes their results as the Email and Username arguments of GetUserByEmail and GetUserByUsername. The Username argument of GetUserByUsername is therefore the uniquified username, not the raw one.",
    "Caller-side work not translated: the password verification and the rehash-and-save write, the logging commands, the HasExceededMaxAuthenticationAttempts query, and the entity-definition, user-area, role and locale-cache lookups.",
    "Not translated, partly: GetAllPageBlockTypeSummaries (template collection), GetAllPageDirectoryRoutes (AccessRules and PageDirectoryLocales), GetPageAccessRuleSetDetailsByPageId (inherited rules), GetPageDirectoryAccessDetailsByPageDirectoryId (inherited rules), GetPageDetailsById (route, tags, regions), GetPageRenderDetailsById (specific-version path only), GetPageRouteLookup (version projection only), GetPageSummariesByIdRange (page rows only), GetPageTemplateDetailsById (template row only; regions, definition and page count not), GetPageDirectoryEntityMicroSummariesByIdRange (names from the repository), GetRoleDetailsByRoleCode (role code lookup only), the two entity micro summary ranges (dictionary built by the caller), GetPageVersionBlockEntityMicroSummariesByIdRange (block row joined to the block type).",
    "Not translated at all: GetAllPageGroupSummaries, GetPageDirectoryTree, GetPageRegionDetailsByPageVersionId (left out in the input), GetPageRenderDetailsByIdRange, the non-specific-version paths of GetPageRenderDetailsById and GetPageRenderSummaryById (the publish-status filter is chosen at run time), GetPageVersionSummariesByPageId (paging parameters not visible), GetPageVersionBlockRenderDetailsById, GetUpdatePageVersionBlockCommandById, GetUpdateCurrentUserCommandById, GetUpdatePageAccessRuleSetCommandById, GetUpdatePageCommandById, GetUpdatePageDirectoryAccessRuleSetCommandById, GetUpdatePageDirectoryCommandById, GetUserDetailsById, GetUserSummaryById, ValidateUserAccountVerificationByEmail.",
    "Dapper maps columns to properties by name, case-insensitively; the SQL selects the table's own columns with the names of the entities, and aliases where a name differs (ChildEntityId, RootEntityId, RootEntityTitle, IsPreviousVersion, Name, ParentGroupId, BlockTypeFileName where used).",
    "char(n) columns are read as strings and keep SQL Server padding, as EF does. bit values read as bool; CAST(... AS bit) in the projections gives the bool the mappers expect.",
    "The placeholder {{schema}} is written literally in every SQL text and every table annotation-free entity, and is replaced before compilation.",
    "The input was used only as given in the message; no tool, web access, file access or code execution was used by the interface, and no memory, saved fact, custom instruction, project or attached file was supplied or used."
  ]
}
```