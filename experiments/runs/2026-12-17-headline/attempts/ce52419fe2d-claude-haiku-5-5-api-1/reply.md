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
    public string FileNameOnDisk { get; set; } = string.Empty;
    public string FileExtension { get; set; } = string.Empty;
    public string VerificationToken { get; set; } = string.Empty;
    public int WidthInPixels { get; set; }
    public int HeightInPixels { get; set; }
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
    public int Ordering { get; set; }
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

FILE: AuthenticateUserCredentials_User.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentials_User
{
    private const string Sql = """
        SELECT u.*
        FROM [{{schema}}].[User] AS u
        WHERE u.UserAreaCode = @UserAreaCode
          AND u.IsSystemAccount = 0
          AND u.DeletedDate IS NULL
          AND u.DeactivatedDate IS NULL
          AND u.UniqueUsername = @UniqueUsername;
        """;

    public static List<User> GetUserByUniqueUsername(IDbConnection connection, string UserAreaCode, string UniqueUsername)
    {
        return connection.Query<User>(Sql, new { UserAreaCode, UniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocales_Locale.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocales_Locale
{
    private const string Sql = """
        SELECT l.*
        FROM [{{schema}}].[Locale] AS l
        WHERE l.IsActive = 1
        ORDER BY l.LocaleName;
        """;

    public static List<Locale> GetActiveLocales(IDbConnection connection)
    {
        return connection.Query<Locale>(Sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummaries_Types.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummaries_Types
{
    private const string Sql = """
        SELECT t.*
        FROM [{{schema}}].[PageBlockType] AS t
        WHERE t.IsArchived = 0
        ORDER BY t.Name;
        """;

    public static List<PageBlockType> GetActivePageBlockTypes(IDbConnection connection)
    {
        return connection.Query<PageBlockType>(Sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummaries_Templates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummaries_Templates
{
    private const string Sql = """
        SELECT t.*
        FROM [{{schema}}].[PageBlockTypeTemplate] AS t
        WHERE t.PageBlockTypeId IN (
            SELECT b.PageBlockTypeId
            FROM [{{schema}}].[PageBlockType] AS b
            WHERE b.IsArchived = 0);
        """;

    public static List<PageBlockTypeTemplate> GetPageBlockTypeTemplates(IDbConnection connection)
    {
        return connection.Query<PageBlockTypeTemplate>(Sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutes_Directories.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutes_Directories
{
    private const string Sql = """
        SELECT d.*
        FROM [{{schema}}].[PageDirectory] AS d;
        """;

    public static List<PageDirectory> GetAllPageDirectories(IDbConnection connection)
    {
        return connection.Query<PageDirectory>(Sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutes_AccessRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutes_AccessRules
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageDirectoryAccessRule] AS r;
        """;

    public static List<PageDirectoryAccessRule> GetAllPageDirectoryAccessRules(IDbConnection connection)
    {
        return connection.Query<PageDirectoryAccessRule>(Sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutes_Locales.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutes_Locales
{
    private const string Sql = """
        SELECT l.*
        FROM [{{schema}}].[PageDirectoryLocale] AS l;
        """;

    public static List<PageDirectoryLocale> GetAllPageDirectoryLocales(IDbConnection connection)
    {
        return connection.Query<PageDirectoryLocale>(Sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummaries_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummaries_Query
{
    private const string Sql = """
        SELECT g.GroupName AS Name,
               g.PageGroupId,
               g.ParentPageGroupId AS ParentGroupId
        FROM [{{schema}}].[PageGroup] AS g
        ORDER BY g.GroupName;
        """;

    public static List<dynamic> GetPageGroupMicroSummaries(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummaries_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummaries_Query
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
        ORDER BY g.GroupName;
        """;

    public static List<dynamic> GetPageGroupSummaries(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummaries_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummaries_Query
{
    private const string Sql = """
        SELECT t.*
        FROM [{{schema}}].[PageTemplate] AS t
        WHERE t.IsArchived = 0
        ORDER BY t.FileName;
        """;

    public static List<PageTemplate> GetActivePageTemplates(IDbConnection connection)
    {
        return connection.Query<PageTemplate>(Sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId_Page.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageId_Page
{
    private const string Sql = """
        SELECT p.*
        FROM [{{schema}}].[Page] AS p
        WHERE p.PageId = @PageId;
        """;

    public static List<Page> GetPage(IDbConnection connection, int PageId)
    {
        return connection.Query<Page>(Sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId_AccessRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageId_AccessRules
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageAccessRule] AS r
        WHERE r.PageId = @PageId;
        """;

    public static List<PageAccessRule> GetAccessRules(IDbConnection connection, int PageId)
    {
        return connection.Query<PageAccessRule>(Sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageId_Inherited.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageId_Inherited
{
    private const string Sql = """
        SELECT c.*
        FROM [{{schema}}].[Page] AS p
        INNER JOIN [{{schema}}].[PageDirectoryClosure] AS c
            ON c.DescendantPageDirectoryId = p.PageDirectoryId
        WHERE p.PageId = @PageId
          AND EXISTS (
              SELECT 1
              FROM [{{schema}}].[PageDirectoryAccessRule] AS r
              WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
        ORDER BY c.Distance DESC;
        """;

    public static List<PageDirectoryClosure> GetInheritedAccessRules(IDbConnection connection, int PageId)
    {
        return connection.Query<PageDirectoryClosure>(Sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageDetailsById_Version.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsById_Version
{
    private const string Sql = """
        SELECT v.*
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t
            ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = @PageId
        ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                 CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                 v.CreateDate DESC,
                 v.PageVersionId DESC;
        """;

    public static List<PageVersion> GetPageVersion(IDbConnection connection, int PageId)
    {
        return connection.Query<PageVersion>(Sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageDetailsById_Tags.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsById_Tags
{
    private const string Sql = """
        SELECT t.TagText
        FROM [{{schema}}].[PageTag] AS pt
        INNER JOIN [{{schema}}].[Tag] AS t
            ON t.TagId = pt.TagId
        WHERE pt.PageId = @PageId
        ORDER BY t.TagText;
        """;

    public static List<dynamic> GetPageTagTexts(IDbConnection connection, int PageId)
    {
        return connection.Query(Sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_Directory.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryId_Directory
{
    private const string Sql = """
        SELECT d.*
        FROM [{{schema}}].[PageDirectory] AS d
        WHERE d.PageDirectoryId = @PageDirectoryId;
        """;

    public static List<PageDirectory> GetPageDirectory(IDbConnection connection, int PageDirectoryId)
    {
        return connection.Query<PageDirectory>(Sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_AccessRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryId_AccessRules
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageDirectoryAccessRule] AS r
        WHERE r.PageDirectoryId = @PageDirectoryId;
        """;

    public static List<PageDirectoryAccessRule> GetPageDirectoryAccessRules(IDbConnection connection, int PageDirectoryId)
    {
        return connection.Query<PageDirectoryAccessRule>(Sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryId_Inherited.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryId_Inherited
{
    private const string Sql = """
        SELECT c.*
        FROM [{{schema}}].[PageDirectoryClosure] AS c
        WHERE c.DescendantPageDirectoryId = @PageDirectoryId
          AND c.AncestorPageDirectoryId <> c.DescendantPageDirectoryId
          AND EXISTS (
              SELECT 1
              FROM [{{schema}}].[PageDirectoryAccessRule] AS r
              WHERE r.PageDirectoryId = c.AncestorPageDirectoryId)
        ORDER BY c.Distance DESC;
        """;

    public static List<PageDirectoryClosure> GetInheritedPageDirectoryAccessRules(IDbConnection connection, int PageDirectoryId)
    {
        return connection.Query<PageDirectoryClosure>(Sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRange_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRange_Query
{
    private const string Sql = """
        SELECT d.PageDirectoryId AS RootEntityId,
               COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
        FROM [{{schema}}].[PageDirectory] AS d
        WHERE d.PageDirectoryId IN @PageDirectoryIds;
        """;

    public static List<dynamic> GetPageDirectorySummaries(IDbConnection connection, IEnumerable<int> PageDirectoryIds)
    {
        return connection.Query(Sql, new { PageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTree_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTree_Query
{
    private const string Sql = """
        SELECT d.*,
               (SELECT COUNT(*)
                FROM [{{schema}}].[Page] AS p
                WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
        FROM [{{schema}}].[PageDirectory] AS d;
        """;

    public static List<dynamic> GetPageDirectoryTreeRows(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionId_Blocks.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionId_Blocks
{
    private const string Sql = """
        SELECT b.*
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t
            ON t.PageBlockTypeId = b.PageBlockTypeId
        WHERE t.IsArchived = 0
          AND b.PageVersionId = @PageVersionId;
        """;

    public static List<PageVersionBlock> GetPageVersionBlocks(IDbConnection connection, int PageVersionId)
    {
        return connection.Query<PageVersionBlock>(Sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionId_Regions.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionId_Regions
{
    private const string Sql = """
        SELECT r.PageTemplateRegionId,
               r.Name
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t
            ON t.PageTemplateId = v.PageTemplateId
        INNER JOIN [{{schema}}].[PageTemplateRegion] AS r
            ON r.PageTemplateId = t.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageVersionId = @PageVersionId
          AND r.IsCustomEntityRegion = 0
        ORDER BY r.UpdateDate;
        """;

    public static List<dynamic> GetPageRegions(IDbConnection connection, int PageVersionId)
    {
        return connection.Query(Sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsById_Specific.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsById_Specific
{
    private const string Sql = """
        SELECT v.*
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t
            ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = @PageId
          AND v.PageVersionId = @PageVersionId;
        """;

    public static List<PageVersion> GetSpecificPageVersion(IDbConnection connection, int PageId, int PageVersionId)
    {
        return connection.Query<PageVersion>(Sql, new { PageId, PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsById_Status.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsById_Status
{
    private const string Sql = """
        SELECT v.*
        FROM [{{schema}}].[PagePublishStatusQuery] AS q
        INNER JOIN [{{schema}}].[PageVersion] AS v
            ON v.PageVersionId = q.PageVersionId
        INNER JOIN [{{schema}}].[PageTemplate] AS t
            ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND q.PageId = @PageId
          AND q.PublishStatusQueryId = @PublishStatus;
        """;

    public static List<PageVersion> GetPageVersionByPublishStatus(IDbConnection connection, short PublishStatus, int PageId)
    {
        return connection.Query<PageVersion>(Sql, new { PublishStatus, PageId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRange_Versions.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRange_Versions
{
    private const string Sql = """
        SELECT v.*
        FROM [{{schema}}].[PagePublishStatusQuery] AS q
        INNER JOIN [{{schema}}].[PageVersion] AS v
            ON v.PageVersionId = q.PageVersionId
        INNER JOIN [{{schema}}].[PageTemplate] AS t
            ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND q.PublishStatusQueryId = @PublishStatus
          AND q.PageId IN @PageIds;
        """;

    public static List<PageVersion> GetPageVersionsByPublishStatus(IDbConnection connection, short PublishStatus, IEnumerable<int> PageIds)
    {
        return connection.Query<PageVersion>(Sql, new { PublishStatus, PageIds }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRange_Blocks.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRange_Blocks
{
    private const string Sql = """
        SELECT b.*
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t
            ON t.PageBlockTypeId = b.PageBlockTypeId
        WHERE t.IsArchived = 0
          AND b.PageVersionId IN @PageVersionIds;
        """;

    public static List<PageVersionBlock> GetPageVersionBlocksForVersions(IDbConnection connection, IEnumerable<int> PageVersionIds)
    {
        return connection.Query<PageVersionBlock>(Sql, new { PageVersionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryById_Specific.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryById_Specific
{
    private const string Sql = """
        SELECT v.*
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t
            ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = @PageId
          AND v.PageVersionId = @PageVersionId;
        """;

    public static List<PageVersion> GetSpecificPageVersion(IDbConnection connection, int PageId, int PageVersionId)
    {
        return connection.Query<PageVersion>(Sql, new { PageId, PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderSummaryById_Status.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryById_Status
{
    private const string Sql = """
        SELECT v.*
        FROM [{{schema}}].[PagePublishStatusQuery] AS q
        INNER JOIN [{{schema}}].[PageVersion] AS v
            ON v.PageVersionId = q.PageVersionId
        INNER JOIN [{{schema}}].[PageTemplate] AS t
            ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND q.PageId = @PageId
          AND q.PublishStatusQueryId = @PublishStatus;
        """;

    public static List<PageVersion> GetPageVersionByPublishStatus(IDbConnection connection, short PublishStatus, int PageId)
    {
        return connection.Query<PageVersion>(Sql, new { PublishStatus, PageId }).ToList();
    }
}
```

FILE: GetPageRouteLookup_Pages.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_Pages
{
    private const string Sql = """
        SELECT p.*
        FROM [{{schema}}].[Page] AS p;
        """;

    public static List<Page> GetAllPages(IDbConnection connection)
    {
        return connection.Query<Page>(Sql).ToList();
    }
}
```

FILE: GetPageRouteLookup_Versions.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_Versions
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
        INNER JOIN [{{schema}}].[PageTemplate] AS t
            ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0;
        """;

    public static List<dynamic> GetAllPageVersionRows(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetPageRouteLookup_Templates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_Templates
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
        WHERE t.IsArchived = 0;
        """;

    public static List<dynamic> GetPageTemplateRegionFlags(IDbConnection connection)
    {
        return connection.Query(Sql).ToList();
    }
}
```

FILE: GetPageRouteLookup_AccessRules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookup_AccessRules
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageAccessRule] AS r
        ORDER BY r.UserAreaCode, r.RoleId;
        """;

    public static List<PageAccessRule> GetAllPageAccessRules(IDbConnection connection)
    {
        return connection.Query<PageAccessRule>(Sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRange_Latest.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRange_Latest
{
    private const string Sql = """
        SELECT pg.*
        FROM [{{schema}}].[PagePublishStatusQuery] AS q
        INNER JOIN [{{schema}}].[Page] AS pg
            ON pg.PageId = q.PageId
        INNER JOIN [{{schema}}].[PageVersion] AS v
            ON v.PageVersionId = q.PageVersionId
        INNER JOIN [{{schema}}].[PageTemplate] AS t
            ON t.PageTemplateId = v.PageTemplateId
        WHERE q.PublishStatusQueryId = 1
          AND t.IsArchived = 0
          AND q.PageId IN @PageIds;
        """;

    public static List<Page> GetLatestPages(IDbConnection connection, IEnumerable<int> PageIds)
    {
        return connection.Query<Page>(Sql, new { PageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsById_Template.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsById_Template
{
    private const string Sql = """
        SELECT t.*
        FROM [{{schema}}].[PageTemplate] AS t
        WHERE t.PageTemplateId = @PageTemplateId;
        """;

    public static List<PageTemplate> GetPageTemplate(IDbConnection connection, int PageTemplateId)
    {
        return connection.Query<PageTemplate>(Sql, new { PageTemplateId }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsById_Regions.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsById_Regions
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageTemplateRegion] AS r
        WHERE r.PageTemplateId = @PageTemplateId;
        """;

    public static List<PageTemplateRegion> GetPageTemplateRegions(IDbConnection connection, int PageTemplateId)
    {
        return connection.Query<PageTemplateRegion>(Sql, new { PageTemplateId }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsById_Count.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsById_Count
{
    private const string Sql = """
        SELECT COUNT(DISTINCT v.PageId) AS NumPages
        FROM [{{schema}}].[PageVersion] AS v
        WHERE v.PageTemplateId = @PageTemplateId;
        """;

    public static List<dynamic> GetPageCount(IDbConnection connection, int PageTemplateId)
    {
        return connection.Query(Sql, new { PageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRange_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRange_Query
{
    private const string Sql = """
        SELECT b.PageVersionBlockId AS ChildEntityId,
               v.PageId AS RootEntityId,
               v.Title AS RootEntityTitle,
               CASE WHEN EXISTS (
                   SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                   WHERE q.PageVersionId = v.PageVersionId)
                   THEN CAST(0 AS bit) ELSE CAST(1 AS bit) END AS IsPreviousVersion
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageVersion] AS v
            ON v.PageVersionId = b.PageVersionId
        INNER JOIN [{{schema}}].[PageBlockType] AS t
            ON t.PageBlockTypeId = b.PageBlockTypeId
        WHERE t.IsArchived = 0
          AND b.PageVersionBlockId IN @PageVersionBlockIds;
        """;

    public static List<dynamic> GetPageVersionBlockSummaries(IDbConnection connection, IEnumerable<int> PageVersionBlockIds)
    {
        return connection.Query(Sql, new { PageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById_Block.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsById_Block
{
    private const string Sql = """
        SELECT b.*,
               t.FileName AS BlockTypeFileName
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t
            ON t.PageBlockTypeId = b.PageBlockTypeId
        WHERE t.IsArchived = 0
          AND b.PageVersionBlockId = @PageVersionBlockId;
        """;

    public static List<dynamic> GetBlockWithFileName(IDbConnection connection, int PageVersionBlockId)
    {
        return connection.Query(Sql, new { PageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsById_Ordered.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsById_Ordered
{
    private const string Sql = """
        SELECT b.PageVersionBlockId
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t
            ON t.PageBlockTypeId = b.PageBlockTypeId
        WHERE t.IsArchived = 0
          AND b.PageVersionId = @PageVersionId
          AND b.PageTemplateRegionId = @PageTemplateRegionId
        ORDER BY b.Ordering;
        """;

    public static List<dynamic> GetOrderedBlockIds(IDbConnection connection, int PageVersionId, int PageTemplateRegionId)
    {
        return connection.Query(Sql, new { PageVersionId, PageTemplateRegionId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRange_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRange_Query
{
    private const string Sql = """
        SELECT v.PageVersionId AS ChildEntityId,
               v.PageId AS RootEntityId,
               v.Title AS RootEntityTitle,
               CASE WHEN EXISTS (
                   SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q
                   WHERE q.PageVersionId = v.PageVersionId)
                   THEN CAST(0 AS bit) ELSE CAST(1 AS bit) END AS IsPreviousVersion
        FROM [{{schema}}].[PageVersion] AS v
        WHERE v.PageVersionId IN @PageVersionIds;
        """;

    public static List<dynamic> GetPageVersionSummaries(IDbConnection connection, IEnumerable<int> PageVersionIds)
    {
        return connection.Query(Sql, new { PageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageId_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageId_Query
{
    private const string Sql = """
        SELECT v.*
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t
            ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = @PageId
        ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                 v.CreateDate DESC,
                 v.PageVersionId DESC
        OFFSET (@PageNumber - 1) * @PageSize ROWS FETCH NEXT @PageSize ROWS ONLY;
        """;

    public static List<PageVersion> GetPageVersions(IDbConnection connection, int PageId, int PageNumber, int PageSize)
    {
        return connection.Query<PageVersion>(Sql, new { PageId, PageNumber, PageSize }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCode_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCode_Query
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[Role] AS r
        WHERE r.RoleCode IS NOT NULL;
        """;

    public static List<Role> GetRolesWithRoleCode(IDbConnection connection)
    {
        return connection.Query<Role>(Sql).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandById_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandById_Query
{
    private const string Sql = """
        SELECT u.Email,
               u.FirstName,
               u.LastName
        FROM [{{schema}}].[User] AS u
        WHERE u.IsSystemAccount = 0
          AND u.DeletedDate IS NULL
          AND u.DeactivatedDate IS NULL
          AND u.UserId = @UserId;
        """;

    public static List<dynamic> GetCurrentUserForUpdate(IDbConnection connection, int UserId)
    {
        return connection.Query(Sql, new { UserId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById_Page.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandById_Page
{
    private const string Sql = """
        SELECT p.*
        FROM [{{schema}}].[Page] AS p
        WHERE p.PageId = @PageId;
        """;

    public static List<Page> GetPageForUpdate(IDbConnection connection, int PageId)
    {
        return connection.Query<Page>(Sql, new { PageId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandById_Rules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandById_Rules
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageAccessRule] AS r
        WHERE r.PageId = @PageId;
        """;

    public static List<PageAccessRule> GetPageAccessRulesForUpdate(IDbConnection connection, int PageId)
    {
        return connection.Query<PageAccessRule>(Sql, new { PageId }).ToList();
    }
}
```

FILE: GetUpdatePageCommandById_Page.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandById_Page
{
    private const string Sql = """
        SELECT p.*
        FROM [{{schema}}].[Page] AS p
        WHERE p.PageId = @PageId;
        """;

    public static List<Page> GetPageForUpdate(IDbConnection connection, int PageId)
    {
        return connection.Query<Page>(Sql, new { PageId }).ToList();
    }
}
```

FILE: GetUpdatePageCommandById_Tags.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandById_Tags
{
    private const string Sql = """
        SELECT t.TagText
        FROM [{{schema}}].[PageTag] AS pt
        INNER JOIN [{{schema}}].[Tag] AS t
            ON t.TagId = pt.TagId
        WHERE pt.PageId = @PageId
        ORDER BY t.TagText;
        """;

    public static List<dynamic> GetPageTagTextsForUpdate(IDbConnection connection, int PageId)
    {
        return connection.Query(Sql, new { PageId }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById_Directory.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandById_Directory
{
    private const string Sql = """
        SELECT d.*
        FROM [{{schema}}].[PageDirectory] AS d
        WHERE d.PageDirectoryId = @PageDirectoryId;
        """;

    public static List<PageDirectory> GetPageDirectoryForUpdate(IDbConnection connection, int PageDirectoryId)
    {
        return connection.Query<PageDirectory>(Sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandById_Rules.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandById_Rules
{
    private const string Sql = """
        SELECT r.*
        FROM [{{schema}}].[PageDirectoryAccessRule] AS r
        WHERE r.PageDirectoryId = @PageDirectoryId;
        """;

    public static List<PageDirectoryAccessRule> GetPageDirectoryAccessRulesForUpdate(IDbConnection connection, int PageDirectoryId)
    {
        return connection.Query<PageDirectoryAccessRule>(Sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandById_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandById_Query
{
    private const string Sql = """
        SELECT d.*
        FROM [{{schema}}].[PageDirectory] AS d
        WHERE d.PageDirectoryId = @PageDirectoryId;
        """;

    public static List<PageDirectory> GetPageDirectoryRow(IDbConnection connection, int PageDirectoryId)
    {
        return connection.Query<PageDirectory>(Sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandById_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandById_Query
{
    private const string Sql = """
        SELECT v.MetaDescription,
               v.OpenGraphDescription,
               v.OpenGraphImageId,
               v.OpenGraphTitle,
               v.PageId,
               CAST(CASE WHEN v.ExcludeFromSitemap = 1 THEN 0 ELSE 1 END AS bit) AS ShowInSiteMap,
               v.Title
        FROM [{{schema}}].[PageVersion] AS v
        INNER JOIN [{{schema}}].[PageTemplate] AS t
            ON t.PageTemplateId = v.PageTemplateId
        WHERE t.IsArchived = 0
          AND v.PageId = @PageId
          AND v.WorkFlowStatusId = 1;
        """;

    public static List<dynamic> GetDraftVersionForUpdate(IDbConnection connection, int PageId)
    {
        return connection.Query(Sql, new { PageId }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandById_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandById_Query
{
    private const string Sql = """
        SELECT b.*,
               t.FileName AS BlockTypeFileName
        FROM [{{schema}}].[PageVersionBlock] AS b
        INNER JOIN [{{schema}}].[PageBlockType] AS t
            ON t.PageBlockTypeId = b.PageBlockTypeId
        WHERE b.PageVersionBlockId = @PageVersionBlockId;
        """;

    public static List<dynamic> GetBlockForUpdate(IDbConnection connection, int PageVersionBlockId)
    {
        return connection.Query(Sql, new { PageVersionBlockId }).ToList();
    }
}
```

FILE: GetUpdateUserCommandById_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandById_Query
{
    private const string Sql = """
        SELECT u.*
        FROM [{{schema}}].[User] AS u
        WHERE u.DeletedDate IS NULL
          AND u.IsSystemAccount = 0
          AND u.UserId = @UserId;
        """;

    public static List<User> GetUserForUpdate(IDbConnection connection, int UserId)
    {
        return connection.Query<User>(Sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserDetailsById_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsById_Query
{
    private const string Sql = """
        SELECT u.*
        FROM [{{schema}}].[User] AS u
        WHERE u.UserId = @UserId;
        """;

    public static List<User> GetUserDetails(IDbConnection connection, int UserId)
    {
        return connection.Query<User>(Sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmail_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmail_Query
{
    private const string Sql = """
        SELECT u.*
        FROM [{{schema}}].[User] AS u
        WHERE u.UserAreaCode = @UserAreaCode
          AND u.Email = @Email;
        """;

    public static List<User> GetUserByEmail(IDbConnection connection, string UserAreaCode, string Email)
    {
        return connection.Query<User>(Sql, new { UserAreaCode, Email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryById_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryById_Query
{
    private const string Sql = """
        SELECT u.*
        FROM [{{schema}}].[User] AS u
        WHERE u.UserId = @UserId;
        """;

    public static List<User> GetUserById(IDbConnection connection, int UserId)
    {
        return connection.Query<User>(Sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsername_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsername_Query
{
    private const string Sql = """
        SELECT u.*
        FROM [{{schema}}].[User] AS u
        WHERE u.UserAreaCode = @UserAreaCode
          AND u.UniqueUsername = @UniqueUsername;
        """;

    public static List<User> GetUserByUniqueUsername(IDbConnection connection, string UserAreaCode, string UniqueUsername)
    {
        return connection.Query<User>(Sql, new { UserAreaCode, UniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryById_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryById_Query
{
    private const string Sql = """
        SELECT u.*
        FROM [{{schema}}].[User] AS u
        WHERE u.UserId = @UserId;
        """;

    public static List<User> GetUserSummaryRow(IDbConnection connection, int UserId)
    {
        return connection.Query<User>(Sql, new { UserId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmail_Query.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmail_Query
{
    private const string Sql = """
        SELECT u.Email
        FROM [{{schema}}].[User] AS u
        WHERE u.UserId = @UserId;
        """;

    public static List<dynamic> GetUserEmail(IDbConnection connection, int UserId)
    {
        return connection.Query(Sql, new { UserId }).ToList();
    }
}
```

REPORT:
```json
{
  "model": "Claude (Anthropic)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity files carry the scalar columns of each mapped class only; navigation properties, collections, interfaces and the Obsolete attributes are not carried over. Each entity is in namespace Cofoundry.Domain.Data, the input's namespace.",
    "The DbContext and the Map files (*Map.cs, CofoundryDbContext.cs) produce no file: their content is configuration (table names, keys, lengths, triggers, relationships) which Dapper does not read; the table, column and key facts are carried by the SQL text, and the table names are written as [{{schema}}].[Table].",
    "Each query method takes the connection first, then one parameter per parameter the handler reads from its query (named as the source property, e.g. PageId), or per value the private helper takes from the entity (e.g. PageVersionId in the block-ordering query). The methods return List<TRow>: List of the entity class when the query returns entity rows, List<dynamic> for projections. The caller takes the first or single row where the handler uses FirstOrDefault or SingleOrDefault.",
    "Navigation includes whose data is not a collection (Creator, Role, Tag of a single row, PageTemplate, Page of a version, Block type, Creator of a summary) are not fetched: the rows of the main query are the same, the navigation data is not returned. Collection includes are translated as separate query files (AccessRules, PageDirectoryLocales, PageTemplateRegions, PageTags, PageVersionBlocks, PageBlockTemplates); the handler's own mapping services are outside the input and not translated.",
    "Filters through navigations are translated as joins: !PageTemplate.IsArchived becomes a join to PageTemplate with IsArchived = 0; !PageBlockType.IsArchived a join to PageBlockType with IsArchived = 0; for PagePublishStatusQuery rows the template-archived filter is applied through the version. Filters by a FilterActive/FilterByX extension are translated as the Where each one wraps, as the handler's comments state; FilterActive on Page is a no-op in the input.",
    "FilterByStatus is not in the input, so its body is unknown. The translation filters PagePublishStatusQuery by PublishStatusQueryId equal to the status value only; no publish-date clause is reproduced for the Published status. The status is passed as short, and the caller passes the numeric value of its PublishStatusQuery enum, which the input does not show.",
    "Numeric values assumed, not shown in the input: WorkFlowStatus.Draft = 1 and WorkFlowStatus.Published = 2 (used as literals in ORDER BY and filters); PublishStatusQuery.Latest = 1 (used as a literal in the latest-pages query).",
    "The ORDER BY of the version queries adds PageVersionId DESC as a tie-breaker after the source ordering, so the first row is deterministic. The ordering of the source is otherwise kept.",
    "Paged query GetPageVersionSummariesByPageId: the paging of ToPagedResultAsync is not in the input; the translation assumes the source query carries PageNumber (1-based) and PageSize parameters and applies OFFSET/FETCH with them. The total count is not returned.",
    "Queries the input leaves out and comments as text (region query, render-by-status and summary-by-status queries, the status-based range query, the count in template details) are translated from the commented original text, which is what the project's code says.",
    "Values from repositories and services outside the input are not translated: entity definition code and name (EntityDefinitionRepository), the role fetch by id (GetByIdAsync), the user area repository, the domain queries executed through IQueryExecutor or IDomainRepository, the access rule set and page directory route mappers, the in-memory grouping and OrderByLatest ordering, and the block type summary templates.",
    "The IsSystemAccount column is nullable in the table but bool in the entity, as in the input; the filters use IsSystemAccount = 0. A NULL value would fail materialisation, as it does in the input's entity mapping.",
    "Column aliases map to the entity or projection property names used by the handlers: ImageCropAnchorLocationId is named DefaultAnchorLocation in the ImageAsset entity, and ParentPageGroupId is named ParentGroupId in the PageGroup entity and in the projections.",
    "Datetime values are read as stored. The IsUtc configuration of the Map files (conversion of datetime2 values to UTC on read) is not reproduced.",
    "Dapper list parameters are written as IN @Name with IEnumerable<int> arguments; Dapper expands them, and an empty list is handled by Dapper's own expansion.",
    "The caller's Dapper package is version 2.1.79; query methods use the non-generic Query(sql, param) for projections, returning List<dynamic>, and Query<T> for entity rows.",
    "Class names are <handler base name>_<step>, method names are unique within their class, and no method name equals a class or entity name, so each file compiles on its own with the entity files."
  ]
}
```