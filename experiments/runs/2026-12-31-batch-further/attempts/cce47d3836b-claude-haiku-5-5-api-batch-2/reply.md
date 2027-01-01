FILE: Cofoundry.Domain.Data.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class EmailDomain
{
    public int EmailDomainId { get; set; }

    public string Name { get; set; } = string.Empty;

    public byte[] NameHash { get; set; } = [];

    public DateTime CreateDate { get; set; }
}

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

public class ImageAssetGroup
{
    public int ImageAssetGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public int? ParentImageAssetGroupId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}

public class ImageAssetGroupItem
{
    public int ImageAssetId { get; set; }

    public int ImageAssetGroupId { get; set; }

    public int CreatorId { get; set; }

    public DateTime CreateDate { get; set; }

    public int Ordering { get; set; }
}

public class ImageAssetTag
{
    public int ImageAssetId { get; set; }

    public int TagId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}

public class Locale
{
    public int LocaleId { get; set; }

    public int? ParentLocaleId { get; set; }

    public string IETFLanguageTag { get; set; } = string.Empty;

    public string LocaleName { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}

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

public class PageAccessRule
{
    public int PageAccessRuleId { get; set; }

    public int PageId { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public int? RoleId { get; set; }

    public int CreatorId { get; set; }

    public DateTime CreateDate { get; set; }
}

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

public class PageBlockTypeTemplate
{
    public int PageBlockTypeTemplateId { get; set; }

    public int PageBlockTypeId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string FileName { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }

    public string? Description { get; set; }
}

public class PageDirectory
{
    public int PageDirectoryId { get; set; }

    public int? ParentPageDirectoryId { get; set; }

    public string? Name { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public int? AccessRuleViolationActionId { get; set; }

    public string? UserAreaCodeForSignInRedirect { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}

public class PageDirectoryAccessRule
{
    public int PageDirectoryAccessRuleId { get; set; }

    public int PageDirectoryId { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;

    public int? RoleId { get; set; }

    public int CreatorId { get; set; }

    public DateTime CreateDate { get; set; }
}

public class PageDirectoryClosure
{
    public int AncestorPageDirectoryId { get; set; }

    public int DescendantPageDirectoryId { get; set; }

    public int Distance { get; set; }
}

public class PageDirectoryLocale
{
    public int PageDirectoryLocaleId { get; set; }

    public int PageDirectoryId { get; set; }

    public int LocaleId { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}

public class PageDirectoryPath
{
    public int PageDirectoryId { get; set; }

    public string FullUrlPath { get; set; } = string.Empty;

    public int Depth { get; set; }
}

public class PageGroup
{
    public int PageGroupId { get; set; }

    public string GroupName { get; set; } = string.Empty;

    public int? ParentGroupId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}

public class PageGroupItem
{
    public int PageId { get; set; }

    public int PageGroupId { get; set; }

    public int Ordering { get; set; }

    public int CreatorId { get; set; }

    public DateTime CreateDate { get; set; }
}

public class PageTag
{
    public int PageId { get; set; }

    public int TagId { get; set; }

    public DateTime CreateDate { get; set; }

    public int CreatorId { get; set; }
}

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

public class PageTemplateRegion
{
    public int PageTemplateRegionId { get; set; }

    public int PageTemplateId { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }

    public bool IsCustomEntityRegion { get; set; }

    public DateTime UpdateDate { get; set; }
}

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

public class PagePublishStatusQuery
{
    public int PageId { get; set; }

    public short PublishStatusQueryId { get; set; }

    public int PageVersionId { get; set; }
}

public class Permission
{
    public int PermissionId { get; set; }

    public string? EntityDefinitionCode { get; set; }

    public string PermissionCode { get; set; } = string.Empty;
}

public class Role
{
    public int RoleId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? RoleCode { get; set; }

    public string UserAreaCode { get; set; } = string.Empty;
}

public class RolePermission
{
    public int RoleId { get; set; }

    public int PermissionId { get; set; }
}

public class Tag
{
    public int TagId { get; set; }

    public string TagText { get; set; } = string.Empty;

    public DateTime CreateDate { get; set; }
}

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

public class UserArea
{
    public string UserAreaCode { get; set; } = string.Empty;

    public string? Name { get; set; }
}
```

FILE: AuthenticateUserCredentialsQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQuery
{
    public static List<User> GetUser(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
            SELECT TOP (1) u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UniqueUsername = @uniqueUsername";

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQuery
{
    public static List<Locale> GetAllActiveLocales(IDbConnection connection)
    {
        const string sql = @"
            SELECT l.*
            FROM [{{schema}}].[Locale] AS l
            WHERE l.IsActive = 1
            ORDER BY l.LocaleName";

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQuery
{
    public static List<PageBlockType> GetAllPageBlockTypeSummaries(IDbConnection connection)
    {
        const string sql = @"
            SELECT t.*
            FROM [{{schema}}].[PageBlockType] AS t
            WHERE t.IsArchived = 0
            ORDER BY t.Name";

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQuery
{
    public static List<PageDirectory> GetAllPageDirectoryRoutes(IDbConnection connection)
    {
        const string sql = @"
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d";

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQuery
{
    public static List<dynamic> GetAllPageGroupMicroSummaries(IDbConnection connection)
    {
        const string sql = @"
            SELECT g.GroupName AS Name, g.PageGroupId, g.ParentPageGroupId AS ParentGroupId
            FROM [{{schema}}].[PageGroup] AS g
            ORDER BY g.GroupName";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQuery
{
    public static List<dynamic> GetAllPageGroupSummaries(IDbConnection connection)
    {
        const string sql = @"
            SELECT g.PageGroupId, g.GroupName, g.ParentPageGroupId AS ParentGroupId, g.CreateDate, g.CreatorId,
                   c.UserId AS CreatorUserId, c.Username AS CreatorUsername,
                   (SELECT COUNT(*) FROM [{{schema}}].[PageGroupItem] AS i WHERE i.PageGroupId = g.PageGroupId) AS NumPages
            FROM [{{schema}}].[PageGroup] AS g
            INNER JOIN [{{schema}}].[User] AS c ON c.UserId = g.CreatorId
            ORDER BY g.GroupName";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQuery
{
    public static List<PageTemplate> GetAllPageTemplateMicroSummaries(IDbConnection connection)
    {
        const string sql = @"
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.IsArchived = 0
            ORDER BY t.FileName";

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQuery
{
    public static List<Page> GetPageAccessRuleSetDetailsByPageId(IDbConnection connection, int pageId)
    {
        const string sql = @"
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @pageId";

        return connection.Query<Page>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQuery
{
    public static List<PageVersion> GetPageDetailsById(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT TOP (1) v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @id
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     CASE WHEN v.WorkFlowStatusId = 2 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC";

        return connection.Query<PageVersion>(sql, new { id }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQuery
{
    public static List<PageDirectory> GetPageDirectoryAccessDetailsByPageDirectoryId(IDbConnection connection, int pageDirectoryId)
    {
        const string sql = @"
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @pageDirectoryId";

        return connection.Query<PageDirectory>(sql, new { pageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageDirectoryEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageDirectoryIds)
    {
        const string sql = @"
            SELECT d.PageDirectoryId AS RootEntityId, COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId IN @pageDirectoryIds";

        return connection.Query(sql, new { pageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQuery
{
    public static List<dynamic> GetPageDirectoryTree(IDbConnection connection)
    {
        const string sql = @"
            SELECT d.PageDirectoryId, d.ParentPageDirectoryId, d.Name, d.UrlPath, d.AccessRuleViolationActionId,
                   d.UserAreaCodeForSignInRedirect, d.CreateDate, d.CreatorId,
                   c.UserId AS CreatorUserId, c.Username AS CreatorUsername,
                   (SELECT COUNT(*) FROM [{{schema}}].[Page] AS p WHERE p.PageDirectoryId = d.PageDirectoryId) AS NumPages
            FROM [{{schema}}].[PageDirectory] AS d
            INNER JOIN [{{schema}}].[User] AS c ON c.UserId = d.CreatorId";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQuery
{
    public static List<PageVersionBlock> GetPageRegionDetailsByPageVersionId(IDbConnection connection, int pageVersionId)
    {
        const string sql = @"
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId = @pageVersionId";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQuery
{
    public static List<PageVersion> GetPageRenderDetailsById(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = @"
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
              AND v.PageVersionId = @pageVersionId";

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQuery
{
    public static List<PageVersionBlock> GetPageRenderDetailsByIdRange(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = @"
            SELECT b.*
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionId IN @pageVersionIds";

        return connection.Query<PageVersionBlock>(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQuery
{
    public static List<PageVersion> GetPageRenderSummaryById(IDbConnection connection, int pageId, int pageVersionId)
    {
        const string sql = @"
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
              AND v.PageVersionId = @pageVersionId";

        return connection.Query<PageVersion>(sql, new { pageId, pageVersionId }).ToList();
    }
}
```

FILE: GetPageRouteLookupQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQuery
{
    public static List<Page> GetPageRouteLookup(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.*
            FROM [{{schema}}].[Page] AS p";

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQuery
{
    public static List<Page> GetPageSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageIds)
    {
        const string sql = @"
            SELECT p.*
            FROM [{{schema}}].[PagePublishStatusQuery] AS q
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = q.PageVersionId
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN [{{schema}}].[Page] AS p ON p.PageId = q.PageId
            WHERE q.PublishStatusQueryId = 1
              AND t.IsArchived = 0
              AND q.PageId IN @pageIds";

        return connection.Query<Page>(sql, new { pageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQuery
{
    public static List<PageTemplate> GetPageTemplateDetailsById(IDbConnection connection, int pageTemplateId)
    {
        const string sql = @"
            SELECT t.*
            FROM [{{schema}}].[PageTemplate] AS t
            WHERE t.PageTemplateId = @pageTemplateId";

        return connection.Query<PageTemplate>(sql, new { pageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageVersionBlockEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageVersionBlockIds)
    {
        const string sql = @"
            SELECT b.PageVersionBlockId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle,
                   CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q WHERE q.PageVersionId = v.PageVersionId)
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
            INNER JOIN [{{schema}}].[PageVersion] AS v ON v.PageVersionId = b.PageVersionId
            WHERE t.IsArchived = 0
              AND b.PageVersionBlockId IN @pageVersionBlockIds";

        return connection.Query(sql, new { pageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQuery
{
    public static List<dynamic> GetPageVersionBlockRenderDetailsById(IDbConnection connection, int pageVersionBlockId)
    {
        const string sql = @"
            SELECT b.*, t.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE t.IsArchived = 0
              AND b.PageVersionBlockId = @pageVersionBlockId";

        return connection.Query(sql, new { pageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQuery
{
    public static List<dynamic> GetPageVersionEntityMicroSummariesByIdRange(IDbConnection connection, IEnumerable<int> pageVersionIds)
    {
        const string sql = @"
            SELECT v.PageVersionId AS ChildEntityId, v.PageId AS RootEntityId, v.Title AS RootEntityTitle,
                   CASE WHEN NOT EXISTS (SELECT 1 FROM [{{schema}}].[PagePublishStatusQuery] AS q WHERE q.PageVersionId = v.PageVersionId)
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) END AS IsPreviousVersion
            FROM [{{schema}}].[PageVersion] AS v
            WHERE v.PageVersionId IN @pageVersionIds";

        return connection.Query(sql, new { pageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQuery
{
    public static List<PageVersion> GetPageVersionSummariesByPageId(IDbConnection connection, int pageId)
    {
        const string sql = @"
            SELECT v.*
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @pageId
            ORDER BY CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                     v.CreateDate DESC";

        return connection.Query<PageVersion>(sql, new { pageId }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQuery
{
    public static List<Role> GetRoleDetailsByRoleCode(IDbConnection connection, string roleCode)
    {
        const string sql = @"
            SELECT r.*
            FROM [{{schema}}].[Role] AS r
            WHERE r.RoleCode IS NOT NULL
              AND r.RoleCode COLLATE Latin1_General_BIN2 = @roleCode COLLATE Latin1_General_BIN2";

        return connection.Query<Role>(sql, new { roleCode }).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQuery
{
    public static List<dynamic> GetUpdateCurrentUserCommandById(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.Email, u.FirstName, u.LastName
            FROM [{{schema}}].[User] AS u
            WHERE u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UserId = @userId";

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQuery
{
    public static List<Page> GetUpdatePageAccessRuleSetCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @id";

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQuery
{
    public static List<Page> GetUpdatePageCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT p.*
            FROM [{{schema}}].[Page] AS p
            WHERE p.PageId = @id";

        return connection.Query<Page>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQuery
{
    public static List<PageDirectory> GetUpdatePageDirectoryAccessRuleSetCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @id";

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQuery
{
    public static List<PageDirectory> GetUpdatePageDirectoryCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT d.*
            FROM [{{schema}}].[PageDirectory] AS d
            WHERE d.PageDirectoryId = @id";

        return connection.Query<PageDirectory>(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQuery
{
    public static List<dynamic> GetUpdatePageDraftVersionCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT v.MetaDescription, v.OpenGraphDescription, v.OpenGraphImageId, v.OpenGraphTitle, v.PageId,
                   CAST(CASE WHEN v.ExcludeFromSitemap = 1 THEN 0 ELSE 1 END AS bit) AS ShowInSiteMap,
                   v.Title
            FROM [{{schema}}].[PageVersion] AS v
            INNER JOIN [{{schema}}].[PageTemplate] AS t ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @id
              AND v.WorkFlowStatusId = 1";

        return connection.Query(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQuery
{
    public static List<dynamic> GetUpdatePageVersionBlockCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT b.*, t.FileName AS BlockTypeFileName
            FROM [{{schema}}].[PageVersionBlock] AS b
            INNER JOIN [{{schema}}].[PageBlockType] AS t ON t.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @id";

        return connection.Query(sql, new { id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQuery
{
    public static List<User> GetUpdateUserCommandById(IDbConnection connection, int id)
    {
        const string sql = @"
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.DeletedDate IS NULL
              AND u.IsSystemAccount = 0
              AND u.UserId = @id";

        return connection.Query<User>(sql, new { id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQuery
{
    public static List<User> GetUserDetailsById(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId";

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQuery
{
    public static List<User> GetUserMicroSummaryByEmail(IDbConnection connection, string userAreaCode, string email)
    {
        const string sql = @"
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.Email = @email";

        return connection.Query<User>(sql, new { userAreaCode, email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQuery
{
    public static List<User> GetUserMicroSummaryById(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId";

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQuery
{
    public static List<User> GetUserMicroSummaryByUsername(IDbConnection connection, string userAreaCode, string uniqueUsername)
    {
        const string sql = @"
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserAreaCode = @userAreaCode
              AND u.UniqueUsername = @uniqueUsername";

        return connection.Query<User>(sql, new { userAreaCode, uniqueUsername }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQuery
{
    public static List<User> GetUserSummaryById(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.*
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId";

        return connection.Query<User>(sql, new { userId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQuery.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQuery
{
    public static List<dynamic> ValidateUserAccountVerificationByEmail(IDbConnection connection, int userId)
    {
        const string sql = @"
            SELECT u.Email
            FROM [{{schema}}].[User] AS u
            WHERE u.UserId = @userId";

        return connection.Query(sql, new { userId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic), exact version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Entity classes: one file holds every input entity class that maps a table (EmailDomain, ImageAsset, ImageAssetGroup, ImageAssetGroupItem, ImageAssetTag, Locale, Page, PageAccessRule, PageBlockType, PageBlockTypeTemplate, PageDirectory, PageDirectoryAccessRule, PageDirectoryClosure, PageDirectoryLocale, PageDirectoryPath, PageGroup, PageGroupItem, PageTag, PageTemplate, PageTemplateRegion, PageVersion, PageVersionBlock, PagePublishStatusQuery, Permission, Role, RolePermission, Tag, User, UserArea). Navigation properties and collections are dropped; they are not columns.",
    "Property types follow the nullability of the database columns, not of the input classes: for example User.IsSystemAccount is bool? (bit NULL), PageDirectory.AccessRuleViolationActionId is int? (int NULL), UserArea.Name is string? (nvarchar NULL). Non-nullable string properties are initialised to string.Empty to avoid nullable warnings.",
    "Namespace Cofoundry.Domain.Data (the input namespace) is used for the entity classes and for all query classes, as the spec requires the query namespace to equal the entity namespace. The Obsolete attributes of the input are not carried over.",
    "Mapping attributes of the input (Table, Key, PrimaryKey, the EF maps in the *Map.cs files, IsUtc, IsCharType, HasMaxLength, HasTrigger) are not code in Dapper; the table names and schema are written into the SQL as [{{schema}}].[Table]. The IsUtc conversion is not reproduced: Dapper returns DateTime values as stored, with Kind Unspecified.",
    "The DbContext and its DbSet properties are not translated: they have no SQL of their own and Dapper has no context. The EF configuration classes are not translated as code for the same reason.",
    "The table named User is bracketed in all SQL because USER is a reserved word in T-SQL.",
    "Column-to-property mapping: Dapper matches columns to properties by name. The only renamed column in the input is ImageCropAnchorLocationId, which is mapped to ImageAsset.DefaultAnchorLocation; no query reads ImageAsset, so no alias was needed. PageGroup.ParentPageGroupId is read through the alias ParentGroupId in the SQL of the two PageGroup queries.",
    "One query file per handler that has live database code. Each file holds the principal rows of the handler's main EF query. The class name is the handler name without 'Handler'; the method name is the query name without 'Query', except AuthenticateUserCredentialsQuery, which exposes its only database read, GetUser.",
    "Include() collections are not loaded (PageBlockTemplates, AccessRules, PageDirectoryLocales, PageTags, PageVersionBlocks, Creator and Role navigations, and so on). The rows of the principal entity are the same; the navigation data is not returned. Where a handler needs it, a separate query would be required.",
    "Not translated, because they are not database reads or are not present in the input: repository and domain calls (HasExceededMaxAuthenticationAttemptsQuery, LogResultAsync commands, GetByIdAsync, IPermissionValidationService, mappers, entity definition repositories, caches, GetPageRouteByIdQuery and similar query executor calls); the commented-out EF code in GetPageAccessRuleSetDetails (inherited rules), GetPageDirectoryAccessDetails (inherited rules), GetPageRegionDetailsByPageVersionId (GetRegionsAsync), GetPageRenderDetailsById and GetPageRenderSummaryById (the non-SpecificVersion branch, which uses the unseen FilterByStatus extension), GetPageRenderDetailsByIdRange (GetPagesAsync), GetPageVersionBlockRenderDetailsById (GetOrderedBlockIds), GetPageTemplateDetailsById (page count), and ValidateUserAccountVerificationByEmail's Users query for Email only where it is a projection.",
    "The input does not compile in places (GetRegionsAsync returns an undefined dbRegions; GetPageRenderDetailsByIdQueryHandler returns an undefined queryResult in its non-SpecificVersion branch; GetPageVersionBlockRenderDetailsById's GetCustomTemplate always returns null). These parts were not reconstructed.",
    "Method parameters follow the names used in the input where the input has them; where the EF code took a value from an object or from an unseen helper, the caller supplies the value: userId from executionContext.UserContext.UserId; email already normalised by the input's user data formatter; uniqueUsername already uniquified; pageVersionIds and pageVersionBlockIds and pageIds already derived by the caller.",
    "WorkFlowStatus values are assumed: Draft = 1 and Published = 2. These literals appear in GetPageDetailsById, GetPageVersionSummariesByPageId, and GetUpdatePageDraftVersionCommandById.",
    "PublishStatusQuery.Latest is assumed to be 1 (the literal in GetPageSummariesByIdRange).",
    "The EF FirstOrDefault queries are translated with TOP (1): GetUser and GetPageDetailsById. The EF SingleOrDefault queries return all matching rows, and the caller applies Single or SingleOrDefault as the input does.",
    "Paging of GetPageVersionSummariesByPageId (ToPagedResultAsync and the paging properties of its query) is not visible in the input and is not applied: the query returns all non-archived versions of the page, in the input's order.",
    "Boolean filters: !bool in EF is written as = 0 or = 1 in SQL. For User.IsSystemAccount, which is a nullable bit column, rows with NULL are excluded, as in the EF translation of !u.IsSystemAccount.",
    "Role lookup by code: the input builds a dictionary with the default ordinal comparer, so matching is case-sensitive; SQL Server's column collation is case-insensitive. The query therefore compares with COLLATE Latin1_General_BIN2 on both sides. The RoleCode IS NOT NULL test mirrors the input's Where(r => r.RoleCode != null). The repository call that loads the role by id is not translated.",
    "The EF ordering of GetPageDetailsById (draft first, then published, then CreateDate descending) is written as CASE expressions with DESC; ties are not further ordered, as in the input.",
    "PageGroup-related queries use the obsolete PageGroup and PageGroupItem tables; they are kept because the tables exist in the database.",
    "Dynamic results: the column aliases of the SQL become the dynamic member names (for example RootEntityId, ChildEntityId, IsPreviousVersion, BlockTypeFileName). IsPreviousVersion and ShowInSiteMap are cast to bit, so Dapper returns them as bool.",
    "Dapper's IN expansion is used for the IEnumerable<int> parameters; an empty list yields no rows, because Dapper expands an empty list to a NULL list.",
    "Every query runs against a caller-supplied open connection; no transaction, no command timeout and no default Dapper setting is changed. Queries use the connection's default command timeout."
  ]
}
```