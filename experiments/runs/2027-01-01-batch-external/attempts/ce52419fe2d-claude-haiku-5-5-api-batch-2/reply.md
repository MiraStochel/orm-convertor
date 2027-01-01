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

    public string Name { get; set; } = string.Empty;
}
```

FILE: AuthenticateUserCredentialsQueryHandler_GetUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler_GetUser
{
    private const string Sql = """
        SELECT TOP (1) u.*
        FROM [{{schema}}].[User] AS u
        WHERE u.UserAreaCode = @userAreaCode
          AND u.IsSystemAccount = 0
          AND u.DeletedDate IS NULL
          AND u.DeactivatedDate IS NULL
          AND u.UniqueUsername = @uniqueUsername
        """;

    public static List<User> Query(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        return connection.Query<User>(Sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler_GetAllLocales.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler_GetAllLocales
{
    private const string Sql = """
        SELECT l.*
        FROM [{{schema}}].[Locale] AS l
        WHERE l.IsActive = 1
        ORDER BY l.LocaleName
        """;

    public static List<Locale> Query(IDbConnection connection)
    {
        return connection.Query<Locale>(Sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler_Query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler_Query
{
    private const string Sql = """
        SELECT b.*
        FROM [{{schema}}].[PageBlockType] AS b
        WHERE b.IsArchived = 0
        ORDER BY b.Name
        """;

    public static List<PageBlockType> Query(IDbConnection connection)
    {
        return connection.Query<PageBlockType>(Sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler_PageBlockTemplates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler_PageBlockTemplates
{
    private const string Sql = """
        SELECT t.*
        FROM [{{schema}}].[PageBlockTypeTemplate] AS t
        INNER JOIN [{{schema}}].[PageBlockType] AS b ON b.PageBlockTypeId = t.PageBlockTypeId
        WHERE b.IsArchived = 0
        """;

    public static List<PageBlockTypeTemplate> Query(IDbConnection connection)
    {
        return connection.Query<PageBlockTypeTemplate>(Sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler_PageDirectories.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler_PageDirectories
{
    private const string Sql = """
        SELECT d.*
        FROM [{{schema}}].[PageDirectory] AS d
        """;

    public static List<PageDirectory> Query(IDbConnection connection)
    {
        return connection.Query<PageDirectory>(Sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler_AccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler_AccessRules
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageDirectoryAccessRule] AS r
        """;

    public static List<PageDirectoryAccessRule> Query(IDbConnection connection)
    {
        return connection.Query<PageDirectoryAccessRule>(Sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler_PageDirectoryLocales.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler_PageDirectoryLocales
{
    private const string Sql = """
        SELECT l.*
        FROM [{{schema}}].[PageDirectoryLocale] AS l
        """;

    public static List<PageDirectoryLocale> Query(IDbConnection connection)
    {
        return connection.Query<PageDirectoryLocale>(Sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler_Query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler_Query
{
    private const string Sql = """
        SELECT g.GroupName AS Name,
               g.PageGroupId,
               g.ParentPageGroupId AS ParentGroupId
        FROM [{{schema}}].[PageGroup] AS g
        ORDER BY g.GroupName
        """;

    public static List<dynamic> Query(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler_Query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler_Query
{
    private const string Sql = """
        SELECT g.PageGroupId,
               g.GroupName,
               g.ParentPageGroupId AS ParentGroupId,
               g.CreateDate,
               g.CreatorId,
               (SELECT COUNT(*)
                FROM [{{schema}}].[PageGroupItem] AS i
                WHERE i.PageGroupId = g.PageGroupId) AS NumPages
        FROM [{{schema}}].[PageGroup] AS g
        ORDER BY g.GroupName
        """;

    public static List<dynamic> Query(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler_Query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler_Query
{
    private const string Sql = """
        SELECT t.*
        FROM [{{schema}}].[PageTemplate] AS t
        WHERE t.IsArchived = 0
        ORDER BY t.FileName
        """;

    public static List<PageTemplate> Query(IDbConnection connection)
    {
        return connection.Query<PageTemplate>(Sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_GetPage.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_GetPage
{
    private const string Sql = """
        SELECT p.*
        FROM [{{schema}}].[Page] AS p
        WHERE p.PageId = @pageId
        """;

    public static List<Page> Query(IDbConnection connection, int pageId)
    {
        return connection.Query<Page>(Sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_AccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_AccessRules
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageAccessRule] AS r
        WHERE r.PageId = @pageId
        """;

    public static List<PageAccessRule> Query(IDbConnection connection, int pageId)
    {
        return connection.Query<PageAccessRule>(Sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_InheritedRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_InheritedRules
{
    private const string Sql = """
        SELECT c.*
        FROM [{{schema}}].[PageDirectoryClosure] AS c
        WHERE c.DescendantPageDirectoryId = (
                SELECT p.PageDirectoryId
                FROM [{{schema}}].[Page] AS p
                WHERE p.PageId = @pageId)
          AND EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
        ORDER BY c.Distance DESC
        """;

    public static List<PageDirectoryClosure> Query(IDbConnection connection, int pageId)
    {
        return connection.Query<PageDirectoryClosure>(Sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler_AncestorAccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler_AncestorAccessRules
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageDirectoryAccessRule] AS r
        WHERE r.PageDirectoryId IN (
                SELECT c.AncestorPageDirectoryId
                FROM [{{schema}}].[PageDirectoryClosure] AS c
                WHERE c.DescendantPageDirectoryId = (
                        SELECT p.PageDirectoryId
                        FROM [{{schema}}].[Page] AS p
                        WHERE p.PageId = @pageId))
        """;

    public static List<PageDirectoryAccessRule> Query(IDbConnection connection, int pageId)
    {
        return connection.Query<PageDirectoryAccessRule>(Sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler_GetPageVersion.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler_GetPageVersion
{
    private const int WorkFlowStatusDraft = 1;
    private const int WorkFlowStatusPublished = 2;

    private const string Sql = """
        SELECT TOP (1) v.*
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = @pageId
        ORDER BY CASE WHEN v.WorkFlowStatusId = @draft THEN 1 ELSE 0 END DESC,
                 CASE WHEN v.WorkFlowStatusId = @published THEN 1 ELSE 0 END DESC,
                 v.CreateDate DESC
        """;

    public static List<PageVersion> Query(IDbConnection connection, int pageId)
    {
        return connection.Query<PageVersion>(Sql, new
        {
            pageId,
            draft = WorkFlowStatusDraft,
            published = WorkFlowStatusPublished
        }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler_PageTags.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler_PageTags
{
    private const string Sql = """
        SELECT pt.PageId,
               pt.TagId,
               pt.CreateDate,
               pt.CreatorId,
               t.TagText
        FROM [{{schema}}].[PageTag] AS pt
        INNER JOIN [{{schema}}].[Tag] AS t ON t.TagId = pt.TagId
        WHERE pt.PageId = @pageId
        """;

    public static List<dynamic> Query(IDbConnection connection, int pageId)
    {
        return connection.Query(Sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_GetPageDirectory.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_GetPageDirectory
{
    private const string Sql = """
        SELECT d.*
        FROM [{{schema}}].[PageDirectory] AS d
        WHERE d.PageDirectoryId = @pageDirectoryId
        """;

    public static List<PageDirectory> Query(IDbConnection connection, int pageDirectoryId)
    {
        return connection.Query<PageDirectory>(Sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_AccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_AccessRules
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageDirectoryAccessRule] AS r
        WHERE r.PageDirectoryId = @pageDirectoryId
        """;

    public static List<PageDirectoryAccessRule> Query(IDbConnection connection, int pageDirectoryId)
    {
        return connection.Query<PageDirectoryAccessRule>(Sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_InheritedRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_InheritedRules
{
    private const string Sql = """
        SELECT c.*
        FROM [{{schema}}].[PageDirectoryClosure] AS c
        WHERE c.DescendantPageDirectoryId = @pageDirectoryId
          AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
          AND EXISTS (
                SELECT 1
                FROM [{{schema}}].[PageDirectoryAccessRule] AS r
                WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
        ORDER BY c.Distance DESC
        """;

    public static List<PageDirectoryClosure> Query(IDbConnection connection, int pageDirectoryId)
    {
        return connection.Query<PageDirectoryClosure>(Sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_AncestorAccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler_AncestorAccessRules
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageDirectoryAccessRule] AS r
        WHERE r.PageDirectoryId IN (
                SELECT c.AncestorPageDirectoryId
                FROM [{{schema}}].[PageDirectoryClosure] AS c
                WHERE c.DescendantPageDirectoryId = @pageDirectoryId
                  AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId)
        """;

    public static List<PageDirectoryAccessRule> Query(IDbConnection connection, int pageDirectoryId)
    {
        return connection.Query<PageDirectoryAccessRule>(Sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_Query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler_Query
{
    private const string Sql = """
        SELECT d.PageDirectoryId AS RootEntityId,
               COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
        FROM [{{schema}}].[PageDirectory] AS d
        WHERE d.PageDirectoryId IN @pageDirectoryIds
        """;

    public static List<dynamic> Query(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        return connection.Query(Sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler_Query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler_Query
{
    private const string Sql = """
        SELECT d.*,
               (SELECT COUNT(*)
                FROM [{{schema}}].[Page] AS p
                WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
        FROM [{{schema}}].[PageDirectory] AS d
        """;

    public static List<dynamic> Query(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler_GetRegions.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler_GetRegions
{
    private const string Sql = """
        SELECT r.PageTemplateRegionId,
               r.Name,
               r.UpdateDate
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
        INNER JOIN [{{schema}}].[PageTemplateRegion] AS r ON r.PageTemplateId = t.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageVersionId = @pageVersionId
          AND r.IsCustomEntityRegion = 0
        ORDER BY r.UpdateDate
        """;

    public static List<dynamic> Query(IDbConnection connection, int pageVersionId)
    {
        return connection.Query(Sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocks.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler_GetPageVersionBlocks
{
    private const string Sql = """
        SELECT b.*
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
        WHERE t.IsArchived = 0
          AND b.PageVersionId = @pageVersionId
        """;

    public static List<PageVersionBlock> Query(IDbConnection connection, int pageVersionId)
    {
        return connection.Query<PageVersionBlock>(Sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageSpecificVersion.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_QueryPageSpecificVersion
{
    private const string Sql = """
        SELECT TOP (1) v.*
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = @pageId
          AND v.PageVersionId = @pageVersionId
        """;

    public static List<PageVersion> Query(IDbConnection connection, int pageId, int pageVersionId)
    {
        return connection.Query<PageVersion>(Sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_QueryPageByStatus.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_QueryPageByStatus
{
    private const string Sql = """
        SELECT TOP (1) v.*
        FROM [{{schema}}].[PagePublishStatusQuery] AS q
        INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND q.PageId = @pageId
          AND q.PublishStatusQueryId = @publishStatus
        """;

    public static List<PageVersion> Query(IDbConnection connection, int pageId, short publishStatus)
    {
        return connection.Query<PageVersion>(Sql, new { pageId, publishStatus }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler_GetPageBlocks.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler_GetPageBlocks
{
    private const string Sql = """
        SELECT b.*
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
        WHERE t.IsArchived = 0
          AND b.PageVersionId = @pageVersionId
        """;

    public static List<PageVersionBlock> Query(IDbConnection connection, int pageVersionId)
    {
        return connection.Query<PageVersionBlock>(Sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler_GetPages.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler_GetPages
{
    private const string Sql = """
        SELECT v.*
        FROM [{{schema}}].[PagePublishStatusQuery] AS q
        INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND q.PublishStatusQueryId = @publishStatus
          AND q.PageId IN @pageIds
        """;

    public static List<PageVersion> Query(IDbConnection connection, short publishStatus, IEnumerable<int> pageIds)
    {
        return connection.Query<PageVersion>(Sql, new { publishStatus, pageIds }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocks.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler_GetPageBlocks
{
    private const string Sql = """
        SELECT b.*
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
        WHERE t.IsArchived = 0
          AND b.PageVersionId IN @pageVersionIds
        """;

    public static List<PageVersionBlock> Query(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        return connection.Query<PageVersionBlock>(Sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler_QueryPageSpecificVersion.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler_QueryPageSpecificVersion
{
    private const string Sql = """
        SELECT TOP (1) v.*
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = @pageId
          AND v.PageVersionId = @pageVersionId
        """;

    public static List<PageVersion> Query(IDbConnection connection, int pageId, int pageVersionId)
    {
        return connection.Query<PageVersion>(Sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler_QueryPageByStatus.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler_QueryPageByStatus
{
    private const string Sql = """
        SELECT TOP (1) v.*
        FROM [{{schema}}].[PagePublishStatusQuery] AS q
        INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND q.PageId = @pageId
          AND q.PublishStatusQueryId = @publishStatus
        """;

    public static List<PageVersion> Query(IDbConnection connection, int pageId, short publishStatus)
    {
        return connection.Query<PageVersion>(Sql, new { pageId, publishStatus }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPages.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPages
{
    private const string Sql = """
        SELECT p.*
        FROM [{{schema}}].[Page] AS p
        """;

    public static List<Page> Query(IDbConnection connection)
    {
        return connection.Query<Page>(Sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageVersions.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageVersions
{
    private const string Sql = """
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
        """;

    public static List<dynamic> Query(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetPageTemplates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetPageTemplates
{
    private const string Sql = """
        SELECT t.PageTemplateId,
               CASE WHEN EXISTS (
                        SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                        WHERE r.PageTemplateId = t.PageTemplateId
                          AND r.IsCustomEntityRegion = 0)
                    THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasPageRegions,
               CASE WHEN EXISTS (
                        SELECT 1 FROM [{{schema}}].[PageTemplateRegion] AS r
                        WHERE r.PageTemplateId = t.PageTemplateId
                          AND r.IsCustomEntityRegion = 1)
                    THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS HasCustomEntityRegions
        FROM [{{schema}}].[PageTemplate] AS t
        WHERE t.IsArchived = 0
        """;

    public static List<dynamic> Query(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler_GetAccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler_GetAccessRules
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageAccessRule] AS r
        ORDER BY r.UserAreaCode, r.RoleId
        """;

    public static List<PageAccessRule> Query(IDbConnection connection)
    {
        return connection.Query<PageAccessRule>(Sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler_QueryPages.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler_QueryPages
{
    private const short LatestPublishStatusQueryId = 1;

    private const string Sql = """
        SELECT p.*
        FROM [{{schema}}].[PagePublishStatusQuery] AS q
        INNER JOIN [{{schema}}].[Page] AS p ON p.PageId = q.PageId
        INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
        WHERE q.PublishStatusQueryId = @latest
          AND t.IsArchived = 0
          AND q.PageId IN @pageIds
        """;

    public static List<Page> Query(IDbConnection connection, IEnumerable<int> pageIds)
    {
        return connection.Query<Page>(Sql, new { pageIds, latest = LatestPublishStatusQueryId }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler_GetPageTemplate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler_GetPageTemplate
{
    private const string Sql = """
        SELECT t.*
        FROM [{{schema}}].[PageTemplate] AS t
        WHERE t.PageTemplateId = @pageTemplateId
        """;

    public static List<PageTemplate> Query(IDbConnection connection, int pageTemplateId)
    {
        return connection.Query<PageTemplate>(Sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler_PageTemplateRegions.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler_PageTemplateRegions
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageTemplateRegion] AS r
        WHERE r.PageTemplateId = @pageTemplateId
        """;

    public static List<PageTemplateRegion> Query(IDbConnection connection, int pageTemplateId)
    {
        return connection.Query<PageTemplateRegion>(Sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_Query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler_Query
{
    private const string Sql = """
        SELECT b.PageVersionBlockId AS ChildEntityId,
               v.PageId AS RootEntityId,
               v.Title AS RootEntityTitle,
               CASE WHEN NOT EXISTS (
                        SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                        WHERE q.PageVersionId = v.PageVersionId)
                    THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
        INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = b.PageVersionId
        WHERE t.IsArchived = 0
          AND b.PageVersionBlockId IN @pageVersionBlockIds
        """;

    public static List<dynamic> Query(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        return connection.Query(Sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_QueryBlock
{
    private const string Sql = """
        SELECT b.*,
               t.FileName AS BlockTypeFileName
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
        WHERE t.IsArchived = 0
          AND b.PageVersionBlockId = @pageVersionBlockId
        """;

    public static List<dynamic> Query(IDbConnection connection, int pageVersionBlockId)
    {
        return connection.Query(Sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler_GetOrderedBlockIds
{
    private const string Sql = """
        SELECT m.PageVersionBlockId
        FROM [{{schema}}].[PageVersionBlock] AS m
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = m.PageBlockTypeId
        WHERE t.IsArchived = 0
          AND m.PageVersionId = (
                SELECT b.PageVersionId
                FROM [{{schema}}].[PageVersionBlock] AS b
                WHERE b.PageVersionBlockId = @pageVersionBlockId)
          AND m.PageTemplateRegionId = (
                SELECT b.PageTemplateRegionId
                FROM [{{schema}}].[PageVersionBlock] AS b
                WHERE b.PageVersionBlockId = @pageVersionBlockId)
        ORDER BY m.Ordering
        """;

    public static List<dynamic> Query(IDbConnection connection, int pageVersionBlockId)
    {
        return connection.Query(Sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_Query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler_Query
{
    private const string Sql = """
        SELECT v.PageVersionId AS ChildEntityId,
               v.PageId AS RootEntityId,
               v.Title AS RootEntityTitle,
               CASE WHEN NOT EXISTS (
                        SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                        WHERE q.PageVersionId = v.PageVersionId)
                    THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion
        FROM [{{schema}}].[PageVersion] AS v
        WHERE v.PageVersionId IN @pageVersionIds
        """;

    public static List<dynamic> Query(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        return connection.Query(Sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler_Query.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler_Query
{
    private const int WorkFlowStatusDraft = 1;

    private const string Sql = """
        SELECT v.*
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = @pageId
        ORDER BY CASE WHEN v.WorkFlowStatusId = @draft THEN 1 ELSE 0 END DESC,
                 v.CreateDate DESC
        """;

    public static List<PageVersion> Query(IDbConnection connection, int pageId)
    {
        return connection.Query<PageVersion>(Sql, new { pageId, draft = WorkFlowStatusDraft }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodes.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler_GetRoleCodes
{
    private const string Sql = """
        SELECT r.RoleCode,
               r.RoleId
        FROM [{{schema}}].[Role] AS r
        WHERE r.RoleCode IS NOT NULL
        """;

    public static List<dynamic> Query(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler_GetCurrentUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler_GetCurrentUser
{
    private const string Sql = """
        SELECT u.Email,
               u.FirstName,
               u.LastName
        FROM [{{schema}}].[User] AS u
        WHERE u.IsSystemAccount = 0
          AND u.DeletedDate IS NULL
          AND u.DeactivatedDate IS NULL
          AND u.UserId = @userId
        """;

    public static List<dynamic> Query(IDbConnection connection, int userId)
    {
        return connection.Query(Sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler_GetPage.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler_GetPage
{
    private const string Sql = """
        SELECT p.*
        FROM [{{schema}}].[Page] AS p
        WHERE p.PageId = @id
        """;

    public static List<Page> Query(IDbConnection connection, int id)
    {
        return connection.Query<Page>(Sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler_AccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler_AccessRules
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageAccessRule] AS r
        WHERE r.PageId = @id
        """;

    public static List<PageAccessRule> Query(IDbConnection connection, int id)
    {
        return connection.Query<PageAccessRule>(Sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler_GetPage.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler_GetPage
{
    private const string Sql = """
        SELECT p.*
        FROM [{{schema}}].[Page] AS p
        WHERE p.PageId = @id
        """;

    public static List<Page> Query(IDbConnection connection, int id)
    {
        return connection.Query<Page>(Sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler_PageTags.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler_PageTags
{
    private const string Sql = """
        SELECT pt.PageId,
               pt.TagId,
               pt.CreateDate,
               pt.CreatorId,
               t.TagText
        FROM [{{schema}}].[PageTag] AS pt
        INNER JOIN [{{schema}}].[Tag] AS t ON t.TagId = pt.TagId
        WHERE pt.PageId = @id
        """;

    public static List<dynamic> Query(IDbConnection connection, int id)
    {
        return connection.Query(Sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_GetPageDirectory.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_GetPageDirectory
{
    private const string Sql = """
        SELECT d.*
        FROM [{{schema}}].[PageDirectory] AS d
        WHERE d.PageDirectoryId = @id
        """;

    public static List<PageDirectory> Query(IDbConnection connection, int id)
    {
        return connection.Query<PageDirectory>(Sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_AccessRules.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler_AccessRules
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageDirectoryAccessRule] AS r
        WHERE r.PageDirectoryId = @id
        """;

    public static List<PageDirectoryAccessRule> Query(IDbConnection connection, int id)
    {
        return connection.Query<PageDirectoryAccessRule>(Sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler_GetPageDirectory.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler_GetPageDirectory
{
    private const string Sql = """
        SELECT d.*
        FROM [{{schema}}].[PageDirectory] AS d
        WHERE d.PageDirectoryId = @id
        """;

    public static List<PageDirectory> Query(IDbConnection connection, int id)
    {
        return connection.Query<PageDirectory>(Sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler_GetDraftVersion.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler_GetDraftVersion
{
    private const int WorkFlowStatusDraft = 1;

    private const string Sql = """
        SELECT v.MetaDescription,
               v.OpenGraphDescription,
               v.OpenGraphImageId,
               v.OpenGraphTitle,
               v.PageId,
               CASE WHEN v.ExcludeFromSitemap = 1 THEN CAST(0 AS bit) ELSE CAST(1 AS bit) END AS ShowInSiteMap,
               v.Title
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = @id
          AND v.WorkFlowStatusId = @draft
        """;

    public static List<dynamic> Query(IDbConnection connection, int id)
    {
        return connection.Query(Sql, new { id, draft = WorkFlowStatusDraft }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler_GetBlock.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler_GetBlock
{
    private const string Sql = """
        SELECT b.*,
               t.FileName AS BlockTypeFileName
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
        WHERE b.PageVersionBlockId = @id
        """;

    public static List<dynamic> Query(IDbConnection connection, int id)
    {
        return connection.Query(Sql, new { id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler_GetUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler_GetUser
{
    private const string Sql = """
        SELECT u.*
        FROM [{{schema}}].[User] AS u
        WHERE u.DeletedDate IS NULL
          AND u.IsSystemAccount = 0
          AND u.UserId = @id
        """;

    public static List<User> Query(IDbConnection connection, int id)
    {
        return connection.Query<User>(Sql, new { id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler_GetUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler_GetUser
{
    private const string Sql = """
        SELECT u.*
        FROM [{{schema}}].[User] AS u
        WHERE u.UserId = @userId
        """;

    public static List<User> Query(IDbConnection connection, int userId)
    {
        return connection.Query<User>(Sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler_GetUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler_GetUser
{
    private const string Sql = """
        SELECT u.*
        FROM [{{schema}}].[User] AS u
        WHERE u.UserAreaCode = @userAreaCode
          AND u.Email = @email
        """;

    public static List<User> Query(IDbConnection connection, string userAreaCode, string email)
    {
        return connection.Query<User>(Sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler_GetUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler_GetUser
{
    private const string Sql = """
        SELECT u.*
        FROM [{{schema}}].[User] AS u
        WHERE u.UserId = @userId
        """;

    public static List<User> Query(IDbConnection connection, int userId)
    {
        return connection.Query<User>(Sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler_GetUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler_GetUser
{
    private const string Sql = """
        SELECT u.*
        FROM [{{schema}}].[User] AS u
        WHERE u.UserAreaCode = @userAreaCode
          AND u.UniqueUsername = @uniqueUsername
        """;

    public static List<User> Query(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        return connection.Query<User>(Sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler_GetUser.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler_GetUser
{
    private const string Sql = """
        SELECT u.*
        FROM [{{schema}}].[User] AS u
        WHERE u.UserId = @userId
        """;

    public static List<User> Query(IDbConnection connection, int userId)
    {
        return connection.Query<User>(Sql, new { userId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler_GetUserEmail.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler_GetUserEmail
{
    private const string Sql = """
        SELECT u.Email
        FROM [{{schema}}].[User] AS u
        WHERE u.UserId = @userId
        """;

    public static List<dynamic> Query(IDbConnection connection, int userId)
    {
        return connection.Query(Sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); the exact model version is not stated in this conversation",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity and query files use the input namespace Cofoundry.Domain.Data. The entity classes are named after the input entity classes and the query classes are named HandlerName_Step, one per EF database query; each query class has one method named Query.",
    "Entity classes list the columns of their table only. Navigation properties, collections and computed members are dropped. Nullable columns map to nullable CLR types (bit NULL to bool?, int NULL to int?, nvarchar NULL to string?). Non-nullable nvarchar/char/varchar map to string with = string.Empty; binary(32) maps to byte[] with = [].",
    "Property names follow the input, not the column, where they differ. ImageAsset.DefaultAnchorLocation reads column ImageCropAnchorLocationId; PageGroup.ParentGroupId reads column ParentPageGroupId. The two PageGroup queries alias the column as ParentGroupId. No query returns ImageAsset rows, so any future SELECT of ImageAsset must alias ImageCropAnchorLocationId AS DefaultAnchorLocation.",
    "Dapper maps columns to properties by name, case-insensitively, without underscore matching. Entity queries use SELECT alias.* so that the column names equal the property names. Dynamic projections use explicit aliases.",
    "Method parameters are the values the SQL needs, named as in the input query or in the private helper that ran the EF query. Where the handler derived a value (uniqueUsername, normalized email, user id from the execution context, collection of ids), that derived value is the parameter. Source query parameters that the SQL does not use are not added.",
    "FirstOrDefault was translated as TOP (1). SingleOrDefault was translated without TOP; the primary key makes at most one row match, and the caller picks the row.",
    "Query filters FilterActive (an extension not in the input) was assumed to mean PageTemplate.IsArchived = 0, as the explicit IsArchived filters in other handlers suggest. FilterByStatus was assumed to mean PagePublishStatusQuery.PublishStatusQueryId equals the status. The date argument (executionContext.ExecutionDate) was assumed to have no effect on the SQL.",
    "Numeric values not given in the input are assumed: WorkFlowStatus.Draft = 1, WorkFlowStatus.Published = 2, PublishStatusQuery.Latest = 1. They are held in private constants in the query files that use them and must be checked against the enums.",
    "The publish status parameter of the status queries is a short (smallint) carrying the numeric PublishStatusQuery value, because the enum is not in the input.",
    "IsSystemAccount is a bit NULL column; the filter 'not a system account' is written as IsSystemAccount = 0, assuming that no row has NULL there.",
    "Dapper sends .NET string parameters as nvarchar. Comparisons with char(3) user area codes and nvarchar columns give the same rows as EF, because SQL Server ignores trailing spaces in equality.",
    "Dapper expands IN @name for IEnumerable<int> parameters. An empty collection yields no rows, as EF Contains does.",
    "Include and ThenInclude of reference navigations (Creator, Role, Page, PageTemplate, PageBlockType, OpenGraphImageAsset, UserArea, Tag in some handlers, and PageDirectory of closure rows) are not loaded. The root rows of the query are returned; the related rows must come from additional queries that are not part of this translation.",
    "Include of collections was translated as separate query files: PageBlockTemplates, the PageDirectory and Page access rules and directory locales, the ancestor access rules for page and for directory, PageTags with Tag text, and PageTemplateRegions for GetPageTemplateDetailsById. The PageTemplateRegions included by the render queries are not translated; GetPageRegionDetailsByPageVersionIdQueryHandler_GetRegions returns only the non-custom-entity regions and is not the same set.",
    "GetAllPageDirectoryRoutesQueryHandler_AccessRules and _PageDirectoryLocales select the whole table, and GetPageRouteLookupQueryHandler_GetAccessRules serves the page-route access rules. Each covers the root set exactly, because the root of each is the whole table and the foreign keys guarantee that every row has a parent.",
    "GetPageRouteLookupQueryHandler.GetPages does not load AccessRules; the rules used by the mapper come from GetPageRouteLookupQueryHandler_GetAccessRules, which the caller groups by PageId.",
    "GetPageVersionSummariesByPageIdQueryHandler uses ToPagedResultAsync, whose paging extension and parameters are not in the input. The query returns all matching rows in the ordering, and the caller must apply the paging.",
    "Values that come from other services (IEntityDefinitionRepository definition name and code, caches, mappers, IQueryExecutor results, IInternalRoleRepository) are not produced by SQL. The dynamic micro-summary queries return only the database columns and the caller adds the rest.",
    "GetPageRegionDetailsByPageVersionIdQueryHandler: the EF GetRegions body is commented out and the handler returns an undefined variable. The translation follows the commented EF code (PageVersion, PageTemplate, PageTemplateRegion, non-custom regions, ordered by UpdateDate).",
    "GetPageRenderDetailsByIdQueryHandler.QueryPageAsync: the else branch is commented out and refers to an undefined queryResult. The translation follows the commented EF code through PagePublishStatusQuery. The SpecificVersion branch is translated directly.",
    "GetPageRenderSummaryByIdQueryHandler.QueryPageAsync: the else branch is commented out and result is never assigned. The translation follows the commented EF code in the same way.",
    "GetPageTemplateDetailsByIdQueryHandler: the commented PageVersions count query is not translated because it never runs.",
    "GetPageVersionBlockRenderDetailsByIdQueryHandler.GetCustomTemplate has no database access (the template lookup is commented out and always yields null), so no query is translated for it.",
    "GetPageDetailsByIdQueryHandler.GetPageVersionById: the WorkFlowStatus ordering was translated as CASE expressions in the SQL, with DESC, as EF orders booleans with OrderByDescending.",
    "Bool and null handling: bit NOT NULL columns map to bool; bit NULL columns map to bool?. Dapper reads NULL into bool? without error.",
    "DateTime values are read as returned by SQL Server (Kind Unspecified). The IsUtc value converters in EF only change the DateTime Kind on the EF side, so the stored values are identical.",
    "Triggers named in the mapping (Cofoundry.*_CascadeDelete) are not in the DDL and are not used by any read query.",
    "DbContext and the *Map.cs configuration files produce no output. Their facts are carried by the table names with {{schema}}, the column names, the nullability and the column types of the entity classes, and the column-name aliases. Their ValueGeneratedNever and key configurations have no effect on reads.",
    "The ordering that EF does not guarantee (for example the handler queries with no OrderBy) is left unordered, as in EF.",
    "SingleOrDefault on EF queries throws when more than one row matches. The Dapper queries return all rows and the caller must check the count to keep the same error behaviour.",
    "The query classes are static, so the method receives the open IDbConnection from the caller. No transaction, no command timeout and no connection handling are added, as the caller supplies them.",
    "Parameter names in anonymous objects are the same as the names in the SQL (@name) and the method parameters."
  ]
}
```