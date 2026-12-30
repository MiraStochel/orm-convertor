FILE: EmailDomain.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class EmailDomain
{
    public int EmailDomainId { get; set; }
    public string Name { get; set; }
    public byte[] NameHash { get; set; }
    public DateTime CreateDate { get; set; }
}
```

FILE: ImageAsset.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class ImageAsset
{
    public int ImageAssetId { get; set; }
    public string FileName { get; set; }
    public int WidthInPixels { get; set; }
    public int HeightInPixels { get; set; }
    public string FileExtension { get; set; }
    public long FileSizeInBytes { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public DateTime UpdateDate { get; set; }
    public int? ImageCropAnchorLocationId { get; set; }
    public int UpdaterId { get; set; }
    public string Title { get; set; }
    public DateTime FileUpdateDate { get; set; }
    public string FileNameOnDisk { get; set; }
    public string VerificationToken { get; set; }
}
```

FILE: ImageAssetGroup.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class ImageAssetGroup
{
    public int ImageAssetGroupId { get; set; }
    public string GroupName { get; set; }
    public int? ParentImageAssetGroupId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: ImageAssetGroupItem.cs | CSharpEntity
```csharp
using System;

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

FILE: ImageAssetTag.cs | CSharpEntity
```csharp
using System;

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
    public string IETFLanguageTag { get; set; }
    public string LocaleName { get; set; }
    public bool IsActive { get; set; }
}
```

FILE: Page.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class Page
{
    public int PageId { get; set; }
    public int PageDirectoryId { get; set; }
    public int? LocaleId { get; set; }
    public string UrlPath { get; set; }
    public int PageTypeId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public string? CustomEntityDefinitionCode { get; set; }
    public string PublishStatusCode { get; set; }
    public DateTime? PublishDate { get; set; }
    public int AccessRuleViolationActionId { get; set; }
    public string? UserAreaCodeForSignInRedirect { get; set; }
    public DateTime? LastPublishDate { get; set; }
}
```

FILE: PageAccessRule.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageAccessRule
{
    public int PageAccessRuleId { get; set; }
    public int PageId { get; set; }
    public string UserAreaCode { get; set; }
    public int? RoleId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: PageBlockType.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageBlockType
{
    public int PageBlockTypeId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public string FileName { get; set; }
    public DateTime CreateDate { get; set; }
    public bool IsArchived { get; set; }
    public DateTime UpdateDate { get; set; }
}
```

FILE: PageBlockTypeTemplate.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageBlockTypeTemplate
{
    public int PageBlockTypeTemplateId { get; set; }
    public int PageBlockTypeId { get; set; }
    public string Name { get; set; }
    public string FileName { get; set; }
    public DateTime CreateDate { get; set; }
    public string? Description { get; set; }
}
```

FILE: PageDirectory.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageDirectory
{
    public int PageDirectoryId { get; set; }
    public int? ParentPageDirectoryId { get; set; }
    public string? Name { get; set; }
    public string UrlPath { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
    public int? AccessRuleViolationActionId { get; set; }
    public string? UserAreaCodeForSignInRedirect { get; set; }
}
```

FILE: PageDirectoryAccessRule.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageDirectoryAccessRule
{
    public int PageDirectoryAccessRuleId { get; set; }
    public int PageDirectoryId { get; set; }
    public string UserAreaCode { get; set; }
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
using System;

namespace Cofoundry.Domain.Data;

public class PageDirectoryLocale
{
    public int PageDirectoryLocaleId { get; set; }
    public int PageDirectoryId { get; set; }
    public int LocaleId { get; set; }
    public string UrlPath { get; set; }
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
    public string FullUrlPath { get; set; }
    public int Depth { get; set; }
}
```

FILE: PageGroup.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageGroup
{
    public int PageGroupId { get; set; }
    public string GroupName { get; set; }
    public int? ParentPageGroupId { get; set; }
    public DateTime CreateDate { get; set; }
    public int CreatorId { get; set; }
}
```

FILE: PageGroupItem.cs | CSharpEntity
```csharp
using System;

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
using System;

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
using System;

namespace Cofoundry.Domain.Data;

public class PageTemplate
{
    public int PageTemplateId { get; set; }
    public string FileName { get; set; }
    public string? Description { get; set; }
    public DateTime CreateDate { get; set; }
    public string FullPath { get; set; }
    public string Name { get; set; }
    public string? CustomEntityDefinitionCode { get; set; }
    public string? CustomEntityModelType { get; set; }
    public int PageTypeId { get; set; }
    public bool IsArchived { get; set; }
    public DateTime UpdateDate { get; set; }
}
```

FILE: PageTemplateRegion.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageTemplateRegion
{
    public int PageTemplateRegionId { get; set; }
    public int PageTemplateId { get; set; }
    public string Name { get; set; }
    public DateTime CreateDate { get; set; }
    public bool IsCustomEntityRegion { get; set; }
    public DateTime UpdateDate { get; set; }
}
```

FILE: PageVersion.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class PageVersion
{
    public int PageVersionId { get; set; }
    public int PageId { get; set; }
    public int PageTemplateId { get; set; }
    public string Title { get; set; }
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
using System;

namespace Cofoundry.Domain.Data;

public class PageVersionBlock
{
    public int PageVersionBlockId { get; set; }
    public int PageVersionId { get; set; }
    public int PageTemplateRegionId { get; set; }
    public int PageBlockTypeId { get; set; }
    public string SerializedData { get; set; }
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
    public string PermissionCode { get; set; }
}
```

FILE: Role.cs | CSharpEntity
```csharp
namespace Cofoundry.Domain.Data;

public class Role
{
    public int RoleId { get; set; }
    public string Title { get; set; }
    public string? RoleCode { get; set; }
    public string UserAreaCode { get; set; }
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
using System;

namespace Cofoundry.Domain.Data;

public class Tag
{
    public int TagId { get; set; }
    public string TagText { get; set; }
    public DateTime CreateDate { get; set; }
}
```

FILE: User.cs | CSharpEntity
```csharp
using System;

namespace Cofoundry.Domain.Data;

public class User
{
    public int UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string Username { get; set; }
    public string? Password { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime LastPasswordChangeDate { get; set; }
    public DateTime? PreviousSignInDate { get; set; }
    public DateTime? LastSignInDate { get; set; }
    public bool RequirePasswordChange { get; set; }
    public int? CreatorId { get; set; }
    public int RoleId { get; set; }
    public string UserAreaCode { get; set; }
    public int? PasswordHashVersion { get; set; }
    public bool? IsSystemAccount { get; set; }
    public int? EmailDomainId { get; set; }
    public string? UniqueEmail { get; set; }
    public string UniqueUsername { get; set; }
    public string SecurityStamp { get; set; }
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
    public string UserAreaCode { get; set; }
    public string? Name { get; set; }
}
```

FILE: AuthenticateUserCredentialsQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class AuthenticateUserCredentialsQueryHandler
{
    public static List<User> ExecuteAsync(IDbConnection connection, string UserAreaCode, string Username)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode
              AND u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UniqueUsername = @Username";

        return connection.Query<User>(sql, new { UserAreaCode, Username }).ToList();
    }
}
```

FILE: GetAllActiveLocalesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllActiveLocalesQueryHandler
{
    public static List<Locale> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT l.*
            FROM {{schema}}.[Locale] AS l
            WHERE l.IsActive = 1
            ORDER BY l.LocaleName";

        return connection.Query<Locale>(sql).ToList();
    }
}
```

FILE: GetAllPageBlockTypeSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageBlockTypeSummariesQueryHandler
{
    public static List<PageBlockType> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT pbt.*
            FROM {{schema}}.[PageBlockType] AS pbt
            WHERE pbt.IsArchived = 0
            ORDER BY pbt.Name";

        return connection.Query<PageBlockType>(sql).ToList();
    }
}
```

FILE: GetAllPageDirectoryRoutesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageDirectoryRoutesQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT d.*
            FROM {{schema}}.[PageDirectory] AS d";

        return connection.Query<PageDirectory>(sql).ToList();
    }
}
```

FILE: GetAllPageGroupMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupMicroSummariesQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT
                g.GroupName AS Name,
                g.PageGroupId AS PageGroupId,
                g.ParentPageGroupId AS ParentGroupId
            FROM {{schema}}.[PageGroup] AS g
            ORDER BY g.GroupName";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageGroupSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageGroupSummariesQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT
                g.*,
                (
                    SELECT COUNT(*)
                    FROM {{schema}}.[PageGroupItem] AS i
                    WHERE i.PageGroupId = g.PageGroupId
                ) AS NumPages
            FROM {{schema}}.[PageGroup] AS g
            ORDER BY g.GroupName";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetAllPageTemplateMicroSummariesQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetAllPageTemplateMicroSummariesQueryHandler
{
    public static List<PageTemplate> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT t.*
            FROM {{schema}}.[PageTemplate] AS t
            WHERE t.IsArchived = 0
            ORDER BY t.FileName";

        return connection.Query<PageTemplate>(sql).ToList();
    }
}
```

FILE: GetPageAccessRuleSetDetailsByPageIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageAccessRuleSetDetailsByPageIdQueryHandler
{
    public static List<Page> ExecuteAsync(IDbConnection connection, int PageId)
    {
        const string sql = @"
            SELECT p.*
            FROM {{schema}}.[Page] AS p
            WHERE p.PageId = @PageId";

        return connection.Query<Page>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDetailsByIdQueryHandler
{
    public static List<PageVersion> ExecuteAsync(IDbConnection connection, int PageId)
    {
        const string sql = @"
            SELECT v.*
            FROM {{schema}}.[PageVersion] AS v
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
            ORDER BY
                CASE WHEN v.WorkFlowStatusId = 0 THEN 1 ELSE 0 END DESC,
                CASE WHEN v.WorkFlowStatusId = 1 THEN 1 ELSE 0 END DESC,
                v.CreateDate DESC
            OFFSET 0 ROWS FETCH NEXT 1 ROWS ONLY";

        return connection.Query<PageVersion>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryAccessDetailsByPageDirectoryIdQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(IDbConnection connection, int PageDirectoryId)
    {
        const string sql = @"
            SELECT d.*
            FROM {{schema}}.[PageDirectory] AS d
            WHERE d.PageDirectoryId = @PageDirectoryId";

        return connection.Query<PageDirectory>(sql, new { PageDirectoryId }).ToList();
    }
}
```

FILE: GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, IEnumerable<int> PageDirectoryIds)
    {
        const string sql = @"
            SELECT
                d.PageDirectoryId AS RootEntityId,
                COALESCE(d.Name, d.UrlPath) AS RootEntityTitle
            FROM {{schema}}.[PageDirectory] AS d
            WHERE d.PageDirectoryId IN @PageDirectoryIds";

        return connection.Query(sql, new { PageDirectoryIds }).ToList();
    }
}
```

FILE: GetPageDirectoryTreeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageDirectoryTreeQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT
                d.*,
                (
                    SELECT COUNT(*)
                    FROM {{schema}}.[Page] AS p
                    WHERE p.PageDirectoryId = d.PageDirectoryId
                ) AS NumPages
            FROM {{schema}}.[PageDirectory] AS d";

        return connection.Query(sql).ToList();
    }
}
```

FILE: GetPageRegionDetailsByPageVersionIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRegionDetailsByPageVersionIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(IDbConnection connection, int PageVersionId)
    {
        const string sql = @"
            SELECT
                r.PageTemplateRegionId AS PageTemplateRegionId,
                r.Name AS Name
            FROM {{schema}}.[PageVersion] AS v
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            INNER JOIN {{schema}}.[PageTemplateRegion] AS r
                ON r.PageTemplateId = t.PageTemplateId
            WHERE v.PageVersionId = @PageVersionId
              AND t.IsArchived = 0
              AND r.IsCustomEntityRegion = 0
            ORDER BY r.UpdateDate";

        return connection.Query(sql, new { PageVersionId }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdQueryHandler
{
    public static List<PageVersion> ExecuteAsync(
        IDbConnection connection,
        int PageId,
        int? PageVersionId,
        short PublishStatus)
    {
        const string sql = @"
            SELECT TOP (1) v.*
            FROM {{schema}}.[PageVersion] AS v
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            LEFT JOIN {{schema}}.[PagePublishStatusQuery] AS q
                ON q.PageId = v.PageId
               AND q.PageVersionId = v.PageVersionId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
              AND (
                    (@PageVersionId IS NOT NULL AND v.PageVersionId = @PageVersionId)
                    OR
                    (@PageVersionId IS NULL AND q.PublishStatusQueryId = @PublishStatus)
                  )";

        return connection.Query<PageVersion>(
            sql,
            new { PageId, PageVersionId, PublishStatus }).ToList();
    }
}
```

FILE: GetPageRenderDetailsByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderDetailsByIdRangeQueryHandler
{
    public static List<PageVersion> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> PageIds,
        short PublishStatus)
    {
        const string sql = @"
            SELECT v.*
            FROM {{schema}}.[PagePublishStatusQuery] AS q
            INNER JOIN {{schema}}.[PageVersion] AS v
                ON v.PageVersionId = q.PageVersionId
               AND v.PageId = q.PageId
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PublishStatusQueryId = @PublishStatus
              AND t.IsArchived = 0
              AND q.PageId IN @PageIds";

        return connection.Query<PageVersion>(
            sql,
            new { PageIds, PublishStatus }).ToList();
    }
}
```

FILE: GetPageRenderSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRenderSummaryByIdQueryHandler
{
    public static List<PageVersion> ExecuteAsync(
        IDbConnection connection,
        int PageId,
        int? PageVersionId,
        short PublishStatus)
    {
        const string sql = @"
            SELECT TOP (1) v.*
            FROM {{schema}}.[PageVersion] AS v
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            LEFT JOIN {{schema}}.[PagePublishStatusQuery] AS q
                ON q.PageId = v.PageId
               AND q.PageVersionId = v.PageVersionId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
              AND (
                    (@PageVersionId IS NOT NULL AND v.PageVersionId = @PageVersionId)
                    OR
                    (@PageVersionId IS NULL AND q.PublishStatusQueryId = @PublishStatus)
                  )";

        return connection.Query<PageVersion>(
            sql,
            new { PageId, PageVersionId, PublishStatus }).ToList();
    }
}
```

FILE: GetPageRouteLookupQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageRouteLookupQueryHandler
{
    public static List<Page> ExecuteAsync(IDbConnection connection)
    {
        const string sql = @"
            SELECT p.*
            FROM {{schema}}.[Page] AS p";

        return connection.Query<Page>(sql).ToList();
    }
}
```

FILE: GetPageSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageSummariesByIdRangeQueryHandler
{
    public static List<Page> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> PageIds)
    {
        const string sql = @"
            SELECT p.*
            FROM {{schema}}.[PagePublishStatusQuery] AS q
            INNER JOIN {{schema}}.[Page] AS p
                ON p.PageId = q.PageId
            INNER JOIN {{schema}}.[PageVersion] AS v
                ON v.PageVersionId = q.PageVersionId
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            WHERE q.PublishStatusQueryId = 0
              AND t.IsArchived = 0
              AND q.PageId IN @PageIds";

        return connection.Query<Page>(sql, new { PageIds }).ToList();
    }
}
```

FILE: GetPageTemplateDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageTemplateDetailsByIdQueryHandler
{
    public static List<PageTemplate> ExecuteAsync(
        IDbConnection connection,
        int PageTemplateId)
    {
        const string sql = @"
            SELECT t.*
            FROM {{schema}}.[PageTemplate] AS t
            WHERE t.PageTemplateId = @PageTemplateId";

        return connection.Query<PageTemplate>(sql, new { PageTemplateId }).ToList();
    }
}
```

FILE: GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> PageVersionBlockIds)
    {
        const string sql = @"
            SELECT
                b.PageVersionBlockId AS ChildEntityId,
                v.PageId AS RootEntityId,
                v.Title AS RootEntityTitle,
                CAST(
                    CASE
                        WHEN EXISTS (
                            SELECT 1
                            FROM {{schema}}.[PagePublishStatusQuery] AS q
                            WHERE q.PageVersionId = v.PageVersionId
                        ) THEN 0
                        ELSE 1
                    END AS bit
                ) AS IsPreviousVersion
            FROM {{schema}}.[PageVersionBlock] AS b
            INNER JOIN {{schema}}.[PageVersion] AS v
                ON v.PageVersionId = b.PageVersionId
            INNER JOIN {{schema}}.[PageBlockType] AS bt
                ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionBlockId IN @PageVersionBlockIds";

        return connection.Query(sql, new { PageVersionBlockIds }).ToList();
    }
}
```

FILE: GetPageVersionBlockRenderDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionBlockRenderDetailsByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        int PageVersionBlockId)
    {
        const string sql = @"
            SELECT
                b.*,
                bt.FileName AS BlockTypeFileName
            FROM {{schema}}.[PageVersionBlock] AS b
            INNER JOIN {{schema}}.[PageBlockType] AS bt
                ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE bt.IsArchived = 0
              AND b.PageVersionBlockId = @PageVersionBlockId";

        return connection.Query(sql, new { PageVersionBlockId }).ToList();
    }
}
```

FILE: GetPageVersionEntityMicroSummariesByIdRangeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionEntityMicroSummariesByIdRangeQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        IEnumerable<int> PageVersionIds)
    {
        const string sql = @"
            SELECT
                v.PageVersionId AS ChildEntityId,
                v.PageId AS RootEntityId,
                v.Title AS RootEntityTitle,
                CAST(
                    CASE
                        WHEN EXISTS (
                            SELECT 1
                            FROM {{schema}}.[PagePublishStatusQuery] AS q
                            WHERE q.PageVersionId = v.PageVersionId
                        ) THEN 0
                        ELSE 1
                    END AS bit
                ) AS IsPreviousVersion
            FROM {{schema}}.[PageVersion] AS v
            WHERE v.PageVersionId IN @PageVersionIds";

        return connection.Query(sql, new { PageVersionIds }).ToList();
    }
}
```

FILE: GetPageVersionSummariesByPageIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetPageVersionSummariesByPageIdQueryHandler
{
    public static List<PageVersion> ExecuteAsync(
        IDbConnection connection,
        int PageId)
    {
        const string sql = @"
            SELECT v.*
            FROM {{schema}}.[PageVersion] AS v
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @PageId
            ORDER BY
                CASE WHEN v.WorkFlowStatusId = 0 THEN 1 ELSE 0 END DESC,
                v.CreateDate DESC";

        return connection.Query<PageVersion>(sql, new { PageId }).ToList();
    }
}
```

FILE: GetRoleDetailsByRoleCodeQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetRoleDetailsByRoleCodeQueryHandler
{
    public static List<Role> ExecuteAsync(
        IDbConnection connection,
        string RoleCode)
    {
        const string sql = @"
            SELECT r.*
            FROM {{schema}}.[Role] AS r
            WHERE r.RoleCode = @RoleCode";

        return connection.Query<Role>(sql, new { RoleCode }).ToList();
    }
}
```

FILE: GetUpdateCurrentUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateCurrentUserCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        int UserId)
    {
        const string sql = @"
            SELECT
                u.Email AS Email,
                u.FirstName AS FirstName,
                u.LastName AS LastName
            FROM {{schema}}.[User] AS u
            WHERE u.IsSystemAccount = 0
              AND u.DeletedDate IS NULL
              AND u.DeactivatedDate IS NULL
              AND u.UserId = @UserId";

        return connection.Query(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUpdatePageAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageAccessRuleSetCommandByIdQueryHandler
{
    public static List<Page> ExecuteAsync(
        IDbConnection connection,
        int Id)
    {
        const string sql = @"
            SELECT p.*
            FROM {{schema}}.[Page] AS p
            WHERE p.PageId = @Id";

        return connection.Query<Page>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageCommandByIdQueryHandler
{
    public static List<Page> ExecuteAsync(
        IDbConnection connection,
        int Id)
    {
        const string sql = @"
            SELECT p.*
            FROM {{schema}}.[Page] AS p
            WHERE p.PageId = @Id";

        return connection.Query<Page>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryAccessRuleSetCommandByIdQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(
        IDbConnection connection,
        int Id)
    {
        const string sql = @"
            SELECT d.*
            FROM {{schema}}.[PageDirectory] AS d
            WHERE d.PageDirectoryId = @Id";

        return connection.Query<PageDirectory>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDirectoryCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDirectoryCommandByIdQueryHandler
{
    public static List<PageDirectory> ExecuteAsync(
        IDbConnection connection,
        int Id)
    {
        const string sql = @"
            SELECT d.*
            FROM {{schema}}.[PageDirectory] AS d
            WHERE d.PageDirectoryId = @Id";

        return connection.Query<PageDirectory>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageDraftVersionCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageDraftVersionCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        int Id)
    {
        const string sql = @"
            SELECT
                v.MetaDescription AS MetaDescription,
                v.OpenGraphDescription AS OpenGraphDescription,
                v.OpenGraphImageId AS OpenGraphImageId,
                v.OpenGraphTitle AS OpenGraphTitle,
                v.PageId AS PageId,
                CAST(
                    CASE WHEN v.ExcludeFromSitemap = 1 THEN 0 ELSE 1 END
                    AS bit
                ) AS ShowInSiteMap,
                v.Title AS Title
            FROM {{schema}}.[PageVersion] AS v
            INNER JOIN {{schema}}.[PageTemplate] AS t
                ON t.PageTemplateId = v.PageTemplateId
            WHERE t.IsArchived = 0
              AND v.PageId = @Id
              AND v.WorkFlowStatusId = 0";

        return connection.Query(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdatePageVersionBlockCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdatePageVersionBlockCommandByIdQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        int Id)
    {
        const string sql = @"
            SELECT
                b.*,
                bt.FileName AS BlockTypeFileName
            FROM {{schema}}.[PageVersionBlock] AS b
            INNER JOIN {{schema}}.[PageBlockType] AS bt
                ON bt.PageBlockTypeId = b.PageBlockTypeId
            WHERE b.PageVersionBlockId = @Id";

        return connection.Query(sql, new { Id }).ToList();
    }
}
```

FILE: GetUpdateUserCommandByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUpdateUserCommandByIdQueryHandler
{
    public static List<User> ExecuteAsync(
        IDbConnection connection,
        int Id)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.DeletedDate IS NULL
              AND u.IsSystemAccount = 0
              AND u.UserId = @Id";

        return connection.Query<User>(sql, new { Id }).ToList();
    }
}
```

FILE: GetUserDetailsByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserDetailsByIdQueryHandler
{
    public static List<User> ExecuteAsync(
        IDbConnection connection,
        int UserId)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserId = @UserId";

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByEmailQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByEmailQueryHandler
{
    public static List<User> ExecuteAsync(
        IDbConnection connection,
        string UserAreaCode,
        string Email)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode
              AND u.Email = @Email";

        return connection.Query<User>(
            sql,
            new { UserAreaCode, Email }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByIdQueryHandler
{
    public static List<User> ExecuteAsync(
        IDbConnection connection,
        int UserId)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserId = @UserId";

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: GetUserMicroSummaryByUsernameQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserMicroSummaryByUsernameQueryHandler
{
    public static List<User> ExecuteAsync(
        IDbConnection connection,
        string UserAreaCode,
        string Username)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserAreaCode = @UserAreaCode
              AND u.UniqueUsername = @Username";

        return connection.Query<User>(
            sql,
            new { UserAreaCode, Username }).ToList();
    }
}
```

FILE: GetUserSummaryByIdQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class GetUserSummaryByIdQueryHandler
{
    public static List<User> ExecuteAsync(
        IDbConnection connection,
        int UserId)
    {
        const string sql = @"
            SELECT u.*
            FROM {{schema}}.[User] AS u
            WHERE u.UserId = @UserId";

        return connection.Query<User>(sql, new { UserId }).ToList();
    }
}
```

FILE: ValidateUserAccountVerificationByEmailQueryHandler.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Cofoundry.Domain.Data;

public static class ValidateUserAccountVerificationByEmailQueryHandler
{
    public static List<dynamic> ExecuteAsync(
        IDbConnection connection,
        int UserId)
    {
        const string sql = @"
            SELECT u.Email AS Email
            FROM {{schema}}.[User] AS u
            WHERE u.UserId = @UserId";

        return connection.Query(sql, new { UserId }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "GPT-5",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "EF Core DbContext and IEntityTypeConfiguration map files contain no Dapper query surface and were translated only into the resulting entity column names and types; they were not emitted as separate files.",
    "Navigation properties, collection properties and domain helper methods were omitted from entity classes because Dapper maps scalar query columns only.",
    "Where an EF entity property was mapped to a differently named database column, the entity property uses the database column name so that SELECT * maps without custom type maps: ImageCropAnchorLocationId for DefaultAnchorLocation and ParentPageGroupId for ParentGroupId. Projection aliases retain the source projection names where relevant.",
    "When a handler issued several EF queries, the query file translates the principal database query that determines the handler's row set; Include/ThenInclude and subsequent in-memory mapper calls were not represented as extra result sets.",
    "Only query parameters needed by the translated SQL were emitted; query-object properties consumed by external repositories, caches, permission services or mappers were omitted. UserId for the current-user and account-verification queries is treated as an input parameter because it comes from execution context or token validation outside the supplied database schema.",
    "Username/email normalization performed by IUserDataFormatter cannot be reproduced from the supplied code, so the SQL compares the supplied Username/Email value directly with UniqueUsername/Email.",
    "Cofoundry WorkFlowStatus values Draft=0 and Published=1, and PublishStatusQuery.Latest=0, were assumed when emitting numeric comparisons.",
    "Pagination parameters for GetPageVersionSummariesByPageIdQueryHandler were not available in the supplied code and are not applied; ordering and filtering are preserved.",
    "Non-database constants obtained from entity-definition repositories (EntityDefinitionName and EntityDefinitionCode) and nested DTO/object graph projections cannot be represented by a single flat Dapper row and were omitted from dynamic projections."
  ]
}
```