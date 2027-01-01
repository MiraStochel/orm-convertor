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

    public string FileNameOnDisk { get; set; } = string.Empty;

    public string FileExtension { get; set; } = string.Empty;

    public string VerificationToken { get; set; } = string.Empty;

    public int WidthInPixels { get; set; }

    public int HeightInPixels { get; set; }

    public int? ImageCropAnchorLocationId { get; set; }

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

    public bool? IsSystemAccount { get; set; }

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

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> AuthenticateUserCredentialsQuery(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = """
            SELECT TOP (1) *
            FROM [{{schema}}].[User]
            WHERE UserAreaCode = @userAreaCode
              AND IsSystemAccount = 0
              AND DeletedDate IS NULL
              AND DeactivatedDate IS NULL
              AND UniqueUsername = @uniqueUsername
            """;

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler
{
    public static List<Locale> GetAllActiveLocalesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Locale]
            WHERE IsActive = 1
            ORDER BY LocaleName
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

public static class GetAllPageBlockTypeSummariesQueryHandler
{
    public static List<PageBlockType> GetAllPageBlockTypeSummariesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageBlockType]
            WHERE IsArchived = 0
            ORDER BY Name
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

public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static List<PageDirectory> GetAllPageDirectoryRoutesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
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

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static List<dynamic> GetAllPageGroupMicroSummariesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT GroupName AS Name, PageGroupId, ParentPageGroupId AS ParentGroupId
            FROM [{{schema}}].[PageGroup]
            ORDER BY GroupName
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    public static List<dynamic> GetAllPageGroupSummariesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT g.PageGroupId, g.GroupName, g.ParentPageGroupId, g.CreateDate, g.CreatorId,
                   (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] gi WHERE gi.PageGroupId = g.PageGroupId) AS NumPages
            FROM [{{schema}}].[PageGroup] g
            ORDER BY g.GroupName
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

public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    public static List<PageTemplate> GetAllPageTemplateMicroSummariesQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageTemplate]
            WHERE IsArchived = 0
            ORDER BY FileName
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

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler
{
    public static List<Page> GetPageAccessRuleSetDetailsByPageIdQuery(IDbConnection connection, int PageId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            WHERE PageId = @PageId
            """;

        return connection.Query<Page>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    public static List<PageVersion> GetPageDetailsByIdQuery(IDbConnection connection, int PageId)
    {
        const string sql = """
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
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

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
{
    public static List<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryIdQuery(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            WHERE PageDirectoryId = @PageDirectoryId
            """;

        return connection.Query<PageDirectory>(sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageDirectoryIds)
    {
        const string sql = """
            SELECT PageDirectoryId AS RootEntityId,
                   COALESCE(Name, UrlPath) AS RootEntityTitle
            FROM [{{schema}}].[PageDirectory]
            WHERE PageDirectoryId IN @PageDirectoryIds
            """;

        return connection.Query<dynamic>(sql, new { PageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    public static List<dynamic> GetPageDirectoryTreeQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT d.*,
                   (SELECT COUNT(*) FROM [{{schema}}].[Page] p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM [{{schema}}].[PageDirectory] d
            """;

        return connection.Query<dynamic>(sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static List<dynamic> GetPageRegionDetailsByPageVersionIdQuery(IDbConnection connection, int PageVersionId)
    {
        const string sql = """
            SELECT r.PageTemplateRegionId, r.Name
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[PageTemplateRegion] r ON r.PageTemplateId = t.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageVersionId = @PageVersionId
              AND r.IsCustomEntityRegion = 0
            ORDER BY r.UpdateDate
            """;

        return connection.Query<dynamic>(sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler
{
    public static List<PageVersion> GetPageRenderDetailsByIdQuery(IDbConnection connection, int PageId, int PublishStatus, int? PageVersionId)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
              AND (
                    (@PublishStatus = 4 AND v.PageVersionId = @PageVersionId)
                 OR (@PublishStatus <> 4 AND EXISTS (
                        SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q
                        WHERE q.PageId = v.PageId
                          AND q.PageVersionId = v.PageVersionId
                          AND q.PublishStatusQueryId = @PublishStatus))
              )
            """;

        return connection.Query<PageVersion>(sql, new { PageId, PublishStatus, PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static List<PageVersion> GetPageRenderDetailsByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageIds, int PublishStatus)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PagePublishStatusQuery] q
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND q.PublishStatusQueryId = @PublishStatus
              AND q.PageId IN @PageIds
            """;

        return connection.Query<PageVersion>(sql, new { PageIds, PublishStatus }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    public static List<PageVersion> GetPageRenderSummaryByIdQuery(IDbConnection connection, int PageId, int PublishStatus, int? PageVersionId)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
              AND (
                    (@PublishStatus = 4 AND v.PageVersionId = @PageVersionId)
                 OR (@PublishStatus <> 4 AND EXISTS (
                        SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q
                        WHERE q.PageId = v.PageId
                          AND q.PageVersionId = v.PageVersionId
                          AND q.PublishStatusQueryId = @PublishStatus))
              )
            """;

        return connection.Query<PageVersion>(sql, new { PageId, PublishStatus, PageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler
{
    public static List<Page> GetPageRouteLookupQuery(IDbConnection connection)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            """;

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    public static List<Page> GetPageSummariesByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageIds)
    {
        const string sql = """
            SELECT p.*
            FROM [{{schema}}].[PagePublishStatusQuery] q
            INNER JOIN [{{schema}}].[Page] p ON p.PageId = q.PageId
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PublishStatusQueryId = 1
              AND t.IsArchived = 0
              AND q.PageId IN @PageIds
            """;

        return connection.Query<Page>(sql, new { PageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<PageTemplate> GetPageTemplateDetailsByIdQuery(IDbConnection connection, int PageTemplateId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageTemplate]
            WHERE PageTemplateId = @PageTemplateId
            """;

        return connection.Query<PageTemplate>(sql, new { PageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageVersionBlockEntityMicroSummariesByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageVersionBlockIds)
    {
        const string sql = """
            SELECT b.PageVersionBlockId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId)
                             THEN 0 ELSE 1 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            INNER JOIN [{{schema}}].[PageVersion] v ON v.PageVersionId = b.PageVersionId
            WHERE t.IsArchived = 0
              AND b.PageVersionBlockId IN @PageVersionBlockIds
            """;

        return connection.Query<dynamic>(sql, new { PageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler
{
    public static List<dynamic> GetPageVersionBlockRenderDetailsByIdQuery(IDbConnection connection, int PageVersionBlockId, int PublishStatus)
    {
        const string sql = """
            SELECT b.*, t.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionBlockId = @PageVersionBlockId
            """;

        return connection.Query<dynamic>(sql, new { PageVersionBlockId, PublishStatus }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> GetPageVersionEntityMicroSummariesByIdRangeQuery(IDbConnection connection, IEnumerable<int> PageVersionIds)
    {
        const string sql = """
            SELECT v.PageVersionId AS ChildEntityId,
                   v.PageId AS RootEntityId,
                   v.Title AS RootEntityTitle,
                   CAST(CASE WHEN EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] q WHERE q.PageVersionId = v.PageVersionId)
                             THEN 0 ELSE 1 END AS bit) AS IsPreviousVersion
            FROM [{{schema}}].[PageVersion] v
            WHERE v.PageVersionId IN @PageVersionIds
            """;

        return connection.Query<dynamic>(sql, new { PageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    public static List<PageVersion> GetPageVersionSummariesByPageIdQuery(IDbConnection connection, int PageId)
    {
        const string sql = """
            SELECT v.*
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC
            """;

        return connection.Query<PageVersion>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static List<Role> GetRoleDetailsByRoleCodeQuery(IDbConnection connection, string RoleCode)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Role]
            WHERE RoleCode IS NOT NULL
              AND RoleCode = @RoleCode
            """;

        return connection.Query<Role>(sql, new { RoleCode }).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdateCurrentUserCommandByIdQuery(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT Email, FirstName, LastName
            FROM [{{schema}}].[User]
            WHERE IsSystemAccount = 0
              AND DeletedDate IS NULL
              AND DeactivatedDate IS NULL
              AND UserId = @UserId
            """;

        return connection.Query<dynamic>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    public static List<Page> GetUpdatePageAccessRuleSetCommandByIdQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            WHERE PageId = @Id
            """;

        return connection.Query<Page>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler
{
    public static List<Page> GetUpdatePageCommandByIdQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[Page]
            WHERE PageId = @Id
            """;

        return connection.Query<Page>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    public static List<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            WHERE PageDirectoryId = @Id
            """;

        return connection.Query<PageDirectory>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    public static List<PageDirectory> GetUpdatePageDirectoryCommandByIdQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[PageDirectory]
            WHERE PageDirectoryId = @Id
            """;

        return connection.Query<PageDirectory>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageDraftVersionCommandByIdQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT v.MetaDescription,
                   v.OpenGraphDescription,
                   v.OpenGraphImageId,
                   v.OpenGraphTitle,
                   v.PageId,
                   CAST(CASE WHEN v.ExcludeFromSitemap = 1 THEN 0 ELSE 1 END AS bit) AS ShowInSiteMap,
                   v.Title
            FROM [{{schema}}].[PageVersion] v
            INNER JOIN [{{schema}}].[PageTemplate] t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @Id
              AND v.WorkFlowStatusId = 1
            """;

        return connection.Query<dynamic>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> GetUpdatePageVersionBlockCommandByIdQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT b.*, t.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] b
            INNER JOIN [{{schema}}].[PageBlockType] t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @Id
            """;

        return connection.Query<dynamic>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler
{
    public static List<User> GetUpdateUserCommandByIdQuery(IDbConnection connection, int Id)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE DeletedDate IS NULL
              AND IsSystemAccount = 0
              AND UserId = @Id
            """;

        return connection.Query<User>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler
{
    public static List<User> GetUserDetailsByIdQuery(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE UserId = @UserId
            """;

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    public static List<User> GetUserMicroSummaryByEmailQuery(IDbConnection connection, string UserAreaCode, string Email)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE UserAreaCode = @UserAreaCode
              AND Email = @Email
            """;

        return connection.Query<User>(sql, new { UserAreaCode, Email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    public static List<User> GetUserMicroSummaryByIdQuery(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE UserId = @UserId
            """;

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    public static List<User> GetUserMicroSummaryByUsernameQuery(IDbConnection connection, string UserAreaCode, string Username)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE UserAreaCode = @UserAreaCode
              AND UniqueUsername = @Username
            """;

        return connection.Query<User>(sql, new { UserAreaCode, Username }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    public static List<User> GetUserSummaryByIdQuery(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT *
            FROM [{{schema}}].[User]
            WHERE UserId = @UserId
            """;

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    public static List<dynamic> ValidateUserAccountVerificationByEmailQuery(IDbConnection connection, int UserId)
    {
        const string sql = """
            SELECT Email
            FROM [{{schema}}].[User]
            WHERE UserId = @UserId
            """;

        return connection.Query<dynamic>(sql, new { UserId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in my context",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace of every file is Cofoundry.Domain.Data, the namespace of the input entities; entity and query files use file-scoped namespaces.",
    "Only the entity classes (role CSharpEntity) and the query handlers that run database reads (role CSharpQuery) are translated. The DbContext, the Map classes, the enums and the non-data methods of the entities (GetUniqueCode, IsEnabled, CanSignIn and similar) are not translated, because the roles and the form give no place for them; the table mapping they hold is carried by the table names written in the SQL.",
    "Entity classes carry only the scalar columns of their table. Navigation properties, collections and Obsolete attributes are dropped. Nullable columns are typed as nullable C# types; User.IsSystemAccount is typed bool? because its column is bit NULL.",
    "Two entity properties are named after the column they read instead of the input's EF property name, because Dapper maps by column name: ImageAsset.DefaultAnchorLocation became ImageCropAnchorLocationId and PageGroup.ParentGroupId became ParentPageGroupId.",
    "One query file per input handler. A handler with several database reads gets the read that is executed in the input or the one that carries the query's output; the chosen read is named here: GetPageAccessRuleSetDetailsByPageId returns the page only (inherited rules not translated); GetPageRegionDetailsByPageVersionId uses the commented-out regions read (the live blocks read is not translated because the regions read is what the query returns); GetPageRenderDetailsById and GetPageRenderSummaryById merge the SpecificVersion branch and the status branch into one SQL text selected by the PublishStatus value; GetPageRenderDetailsByIdRange uses the status-filtered version read keyed by PageIds; AuthenticateUserCredentialsQuery translates the GetUserAsync read.",
    "Include() navigations are not loaded: Dapper has no navigation loading in this translation. Where a projection of a navigation is needed (creator names, role, tags, template regions, block type templates, access rules), only the columns of the main table are returned, and the navigation rows are not returned. This changes the rows of handlers such as GetAllPageBlockTypeSummaries, GetPageDirectoryTree, GetUserDetailsById and GetUpdatePageCommandById.",
    "Parameter names: a parameter named after a property of the source query (for example query.PageId) keeps the input's spelling (PageId); a parameter of a private method of the handler keeps that method's spelling (userAreaCode, uniqueUsername). Every parameter read by the handler's database code is in the method, including PublishStatus where the SQL does not need it.",
    "Enum values not present in the input were assumed: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2; PublishStatusQuery.Latest = 1 and PublishStatusQuery.SpecificVersion = 4. The same values are written as literals in the SQL.",
    "FilterActive() of the input, which is not defined in the input, was taken as the template not being archived (PageTemplate.IsArchived = 0), as the other handlers filter.",
    "The paging of GetPageVersionSummariesByPageId (ToPagedResultAsync) is not translated, because the paging query type is not in the input; the query returns all non-archived versions of the page in the order of the input.",
    "The handler GetUserMicroSummaryByEmail normalises the email and GetUserMicroSummaryByUsername uniquifies the username in C# before the query; the SQL compares the given value as it is, so the caller must pass the already normalised email or uniquified username.",
    "GetRoleDetailsByRoleCode filters the roles by the RoleCode parameter; the input read loads all role codes and resolves the one wanted in C#. The SQL comparison is case-insensitive, as the database collation is.",
    "Projections (Dapper dynamic results): GetAllPageGroupMicroSummaries, GetAllPageGroupSummaries (NumPages is the count of PageGroupItem rows), GetPageDirectoryEntityMicroSummariesByIdRange (title is Name or UrlPath), GetPageDirectoryTree (NumPages is the count of pages), GetPageRegionDetailsByPageVersionId, GetPageVersionBlockEntityMicroSummariesByIdRange, GetPageVersionBlockRenderDetailsById (BlockTypeFileName alias), GetPageVersionEntityMicroSummariesByIdRange, GetUpdateCurrentUserCommandById, GetUpdatePageDraftVersionCommandById (ShowInSiteMap is the negation of ExcludeFromSitemap), GetUpdatePageVersionBlockCommandById, ValidateUserAccountVerificationByEmail (Email only).",
    "Single-result handlers (FirstOrDefault or SingleOrDefault) return the list of their rows as the form requires; the FirstOrDefault reads use TOP (1) like EF does; no QuerySingle is used.",
    "The ORDER BY of the EF queries is kept; where the EF query has no ordering, none is written.",
    "Dapper settings are the defaults; IN lists use the Dapper expansion of an IEnumerable<int> parameter, which Dapper turns into an empty list condition when the list is empty.",
    "The string and date types of the columns follow the table definitions (char and nvarchar to string, datetime2 to DateTime, bit to bool, binary(32) to byte[]).",
    "The check tool was not called; the answer was not compiled or run by me."
  ]
}
```