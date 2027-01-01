FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Apache.Ambari.Server.Orm.Entities;

[Table("alert_current", Schema = "{{schema}}")]
public class AlertCurrentEntity
{
    public long AlertId { get; set; }
    public long HistoryId { get; set; }
    public long DefinitionId { get; set; }
    public long LatestTimestamp { get; set; }
    public string MaintenanceState { get; set; } = string.Empty;
    public long OriginalTimestamp { get; set; }
    public string? LatestText { get; set; }
    public long Occurrences { get; set; }
    public string Firmness { get; set; } = string.Empty;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Apache.Ambari.Server.Orm.Entities;

[Table("alert_definition", Schema = "{{schema}}")]
public class AlertDefinitionEntity
{
    public long DefinitionId { get; set; }
    public string AlertSource { get; set; } = string.Empty;
    public long ClusterId { get; set; }
    public string? ComponentName { get; set; }
    public string DefinitionName { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? HelpUrl { get; set; }
    public string? Description { get; set; }
    public string Scope { get; set; } = string.Empty;
    public short Enabled { get; set; }
    public string Hash { get; set; } = string.Empty;
    public int ScheduleInterval { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty;
    public short IgnoreHost { get; set; }
    public int RepeatTolerance { get; set; }
    public short RepeatToleranceEnabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Apache.Ambari.Server.Orm.Entities;

[Table("alert_group", Schema = "{{schema}}")]
public class AlertGroupEntity
{
    public long GroupId { get; set; }
    public long ClusterId { get; set; }
    public string GroupName { get; set; } = string.Empty;
    public short IsDefault { get; set; }
    public string? ServiceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Apache.Ambari.Server.Orm.Entities;

[Table("alert_history", Schema = "{{schema}}")]
public class AlertHistoryEntity
{
    public long AlertId { get; set; }
    public long ClusterId { get; set; }
    public long AlertDefinitionId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string? ComponentName { get; set; }
    public string? HostName { get; set; }
    public string? AlertInstance { get; set; }
    public long AlertTimestamp { get; set; }
    public string? AlertLabel { get; set; }
    public string AlertState { get; set; } = string.Empty;
    public string? AlertText { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Apache.Ambari.Server.Orm.Entities;

[Table("alert_notice", Schema = "{{schema}}")]
public class AlertNoticeEntity
{
    public long NotificationId { get; set; }
    public long TargetId { get; set; }
    public long HistoryId { get; set; }
    public string NotifyState { get; set; } = string.Empty;
    public string Uuid { get; set; } = string.Empty;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace Org.Apache.Ambari.Server.Orm.Entities;

[Table("alert_target", Schema = "{{schema}}")]
public class AlertTargetEntity
{
    public long TargetId { get; set; }
    public string? Description { get; set; }
    public string NotificationType { get; set; } = string.Empty;
    public string? Properties { get; set; }
    public string TargetName { get; set; } = string.Empty;
    public short IsGlobal { get; set; }
    public short IsEnabled { get; set; }
}
```

FILE: AlertCurrentEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindAll
{
    public static List<AlertCurrentEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current ac
            """;
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByCluster
{
    public static List<AlertCurrentEntity> FindByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current ac
                INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.cluster_id = @clusterId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByDefinitionId
{
    public static List<AlertCurrentEntity> FindByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current ac
                INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ac.definition_id
            WHERE ad.definition_id = @definitionId
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByService
{
    public static List<AlertCurrentEntity> FindByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current ac
                INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
                INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ah.service_name = @serviceName
              AND ad.scope IN @inlist
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostAndName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByHostAndName
{
    public static List<AlertCurrentEntity> FindByHostAndName(IDbConnection connection, long clusterId, string definitionName, string? hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current ac
                INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
                INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByNameAndNoHost
{
    public static List<AlertCurrentEntity> FindByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current ac
                INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
                INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name IS NULL
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByHostComponent
{
    public static List<AlertCurrentEntity> FindByHostComponent(IDbConnection connection, string serviceName, string? componentName, string? hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current ac
                INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
              AND ah.component_name = @componentName
              AND ah.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHost.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByHost
{
    public static List<AlertCurrentEntity> FindByHost(IDbConnection connection, string? hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current ac
                INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.host_name = @hostName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByServiceName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindByServiceName
{
    public static List<AlertCurrentEntity> FindByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current ac
                INNER JOIN [{{schema}}].alert_history ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
            """;
        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindDisabled.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertCurrentEntityFindDisabled
{
    public static List<AlertCurrentEntity> FindDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM [{{schema}}].alert_current ac
                INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = ac.definition_id
            WHERE ad.enabled = 0
            """;
        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindAll
{
    public static List<AlertDefinitionEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            """;
        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindAllInCluster
{
    public static List<AlertDefinitionEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindAllEnabledInCluster
{
    public static List<AlertDefinitionEntity> FindAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
              AND ad.enabled = 1
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindByName
{
    public static List<AlertDefinitionEntity> FindByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.definition_name = @definitionName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByService.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindByService
{
    public static List<AlertDefinitionEntity> FindByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.service_name = @serviceName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindByServiceAndComponent
{
    public static List<AlertDefinitionEntity> FindByServiceAndComponent(IDbConnection connection, string serviceName, string? componentName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.service_name = @serviceName
              AND ad.component_name = @componentName
              AND ad.cluster_id = @clusterId
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindByIds
{
    public static List<AlertDefinitionEntity> FindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.definition_id IN @definitionIds
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindBySourceType.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertDefinitionEntityFindBySourceType
{
    public static List<AlertDefinitionEntity> FindBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.alert_source AS AlertSource, ad.cluster_id AS ClusterId,
                   ad.component_name AS ComponentName, ad.definition_name AS DefinitionName, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.scope AS Scope, ad.enabled AS Enabled,
                   ad.hash AS Hash, ad.schedule_interval AS ScheduleInterval, ad.service_name AS ServiceName,
                   ad.source_type AS SourceType, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM [{{schema}}].alert_definition ad
            WHERE ad.cluster_id = @clusterId
              AND ad.source_type = @sourceType
            """;
        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertGroupEntityFindAll
{
    public static List<AlertGroupEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group ag
            """;
        return connection.Query<AlertGroupEntity>(sql).ToList();
    }
}
```

FILE: AlertGroupEntityFindAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertGroupEntityFindAllInCluster
{
    public static List<AlertGroupEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group ag
            WHERE ag.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByNameInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertGroupEntityFindByNameInCluster
{
    public static List<AlertGroupEntity> FindByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group ag
            WHERE ag.group_name = @groupName
              AND ag.cluster_id = @clusterId
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertGroupEntityFindServiceDefaultGroup
{
    public static List<AlertGroupEntity> FindServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group ag
            WHERE ag.cluster_id = @clusterId
              AND ag.service_name = @serviceName
              AND ag.is_default = 1
            """;
        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertGroupEntityFindByIds
{
    public static List<AlertGroupEntity> FindByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM [{{schema}}].alert_group ag
            WHERE ag.group_id IN @groupIds
            """;
        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindAll
{
    public static List<AlertHistoryEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId, ah.cluster_id AS ClusterId, ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance, ah.alert_timestamp AS AlertTimestamp, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText
            FROM [{{schema}}].alert_history ah
            """;
        return connection.Query<AlertHistoryEntity>(sql).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInCluster.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindAllInCluster
{
    public static List<AlertHistoryEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId, ah.cluster_id AS ClusterId, ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance, ah.alert_timestamp AS AlertTimestamp, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindAllInClusterWithState
{
    public static List<AlertHistoryEntity> FindAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId, ah.cluster_id AS ClusterId, ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance, ah.alert_timestamp AS AlertTimestamp, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_state IN @alertStates
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDates
{
    public static List<AlertHistoryEntity> FindAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId, ah.cluster_id AS ClusterId, ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance, ah.alert_timestamp AS AlertTimestamp, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp BETWEEN @startDate AND @endDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDate
{
    public static List<AlertHistoryEntity> FindAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId, ah.cluster_id AS ClusterId, ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance, ah.alert_timestamp AS AlertTimestamp, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDate
{
    public static List<dynamic> FindAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
            """;
        return connection.Query(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindAllInClusterAfterDate
{
    public static List<AlertHistoryEntity> FindAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId, ah.cluster_id AS ClusterId, ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance, ah.alert_timestamp AS AlertTimestamp, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText
            FROM [{{schema}}].alert_history ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp >= @afterDate
            """;
        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionId
{
    public static List<dynamic> FindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId
            FROM [{{schema}}].alert_history ah
            WHERE ah.alert_definition_id = @definitionId
            ORDER BY ah.alert_id
            """;
        return connection.Query(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertNoticeEntityFindAll
{
    public static List<AlertNoticeEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT an.notification_id AS NotificationId, an.target_id AS TargetId, an.history_id AS HistoryId,
                   an.notify_state AS NotifyState, an.uuid AS Uuid
            FROM [{{schema}}].alert_notice an
            """;
        return connection.Query<AlertNoticeEntity>(sql).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByState.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertNoticeEntityFindByState
{
    public static List<AlertNoticeEntity> FindByState(IDbConnection connection, string notifyState)
    {
        const string sql = """
            SELECT an.notification_id AS NotificationId, an.target_id AS TargetId, an.history_id AS HistoryId,
                   an.notify_state AS NotifyState, an.uuid AS Uuid
            FROM [{{schema}}].alert_notice an
            WHERE an.notify_state = @notifyState
            ORDER BY an.notification_id
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByUuid.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertNoticeEntityFindByUuid
{
    public static List<AlertNoticeEntity> FindByUuid(IDbConnection connection, string uuid)
    {
        const string sql = """
            SELECT an.notification_id AS NotificationId, an.target_id AS TargetId, an.history_id AS HistoryId,
                   an.notify_state AS NotifyState, an.uuid AS Uuid
            FROM [{{schema}}].alert_notice an
            WHERE an.uuid = @uuid
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByHistoryIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertNoticeEntityFindByHistoryIds
{
    public static List<AlertNoticeEntity> FindByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT an.notification_id AS NotificationId, an.target_id AS TargetId, an.history_id AS HistoryId,
                   an.notify_state AS NotifyState, an.uuid AS Uuid
            FROM [{{schema}}].alert_notice an
            WHERE an.history_id IN @historyIds
            """;
        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntityFindAll.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertTargetEntityFindAll
{
    public static List<AlertTargetEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT tg.target_id AS TargetId, tg.description AS Description, tg.notification_type AS NotificationType,
                   tg.properties AS Properties, tg.target_name AS TargetName, tg.is_global AS IsGlobal,
                   tg.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target tg
            """;
        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindAllGlobal.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertTargetEntityFindAllGlobal
{
    public static List<AlertTargetEntity> FindAllGlobal(IDbConnection connection)
    {
        const string sql = """
            SELECT tg.target_id AS TargetId, tg.description AS Description, tg.notification_type AS NotificationType,
                   tg.properties AS Properties, tg.target_name AS TargetName, tg.is_global AS IsGlobal,
                   tg.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target tg
            WHERE tg.is_global = 1
            """;
        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindByName.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertTargetEntityFindByName
{
    public static List<AlertTargetEntity> FindByName(IDbConnection connection, string targetName)
    {
        const string sql = """
            SELECT tg.target_id AS TargetId, tg.description AS Description, tg.notification_type AS NotificationType,
                   tg.properties AS Properties, tg.target_name AS TargetName, tg.is_global AS IsGlobal,
                   tg.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target tg
            WHERE tg.target_name = @targetName
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntityFindByIds.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace Org.Apache.Ambari.Server.Orm.Entities;

public static class AlertTargetEntityFindByIds
{
    public static List<AlertTargetEntity> FindByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = """
            SELECT tg.target_id AS TargetId, tg.description AS Description, tg.notification_type AS NotificationType,
                   tg.properties AS Properties, tg.target_name AS TargetName, tg.is_global AS IsGlobal,
                   tg.is_enabled AS IsEnabled
            FROM [{{schema}}].alert_target tg
            WHERE tg.target_id IN @targetIds
            """;
        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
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
    "The C# namespace is the Java package org.apache.ambari.server.orm.entities written in PascalCase: Org.Apache.Ambari.Server.Orm.Entities. Entity and query files share it.",
    "Entity property names are the PascalCase form of the column names (help_url becomes HelpUrl, alert_source becomes AlertSource), not of the Java field names; this follows the rule that entities are named after the columns they read.",
    "Query method names are the PascalCase form of the JPQL named-query names (findAll becomes FindAll). Each query file's class is the entity name plus the query name, e.g. AlertCurrentEntityFindAll. Query parameter names are kept as in the JPQL.",
    "Dapper matches columns to properties by exact name without underscore matching, so every column in every SQL text is aliased to its property name (for example ac.alert_id AS AlertId).",
    "Column types map as BIGINT to long, INTEGER to int, SMALLINT to short, VARCHAR and TEXT to string; NOT NULL columns map to non-nullable properties and nullable columns to string?. Java boxed types and the Java boolean helper methods are not translated, since they are not columns.",
    "Query parameter types follow the column they are compared with: long for BIGINT, string for VARCHAR/TEXT, string? where the column is nullable and may be passed as null, and IEnumerable<T> for IN lists.",
    "The JPQL navigation paths (alert.alertHistory.clusterId, alertDefinition.scope and so on) are written as explicit INNER JOINs on the join columns of the @OneToOne and @ManyToOne mappings (history_id, definition_id, alert_definition_id). EclipseLink uses inner joins for such paths in WHERE clauses, and the foreign keys keep the join from dropping rows that the JPQL would keep.",
    "Each JPQL IN :param becomes SQL IN @param, which Dapper expands into one parameter per item. An empty collection yields no rows with Dapper; EclipseLink may fail on an empty IN list instead.",
    "The @QueryHint values of AlertDefinitionEntity.findByName (eclipselink.query-results-cache and its ignore-null and size options) are dropped: Dapper has no result cache, so each call reads the table. The hinted results may differ from EclipseLink's cached results.",
    "Queries that project a single column (findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId) return List<dynamic> through the non-generic Query method, which yields one row object per record with the property AlertId.",
    "The ORDER BY clauses are kept where the JPQL has them: notification_id for findByState and alert_id for findHistoryIdsByDefinitionId. The other queries have no ordering, as in the input.",
    "BETWEEN in findAllInClusterBetweenDates is inclusive at both ends, as in JPQL. The literal comparisons (enabled = 1, enabled = 0, is_default = 1, is_global = 1) are kept as literals.",
    "String parameters are sent by Dapper as NVARCHAR while the columns are VARCHAR. Under the collation SQL_Latin1_General_CP1_CI_AS the comparison results are the same; DbString with IsAnsi was not used.",
    "A null string parameter in an equality (hostName, componentName) matches no row, as in the JPQL; the IS NULL variant is written explicitly in findByNameAndNoHost.",
    "TEXT columns are read as string. None of them is used in a comparison, a join or an ORDER BY.",
    "The table annotation [Table(name, Schema = \"{{schema}}\")] from System.ComponentModel.DataAnnotations.Schema is added to each entity as documentation of the mapping; Dapper does not read it. Every SQL table reference is written as [{{schema}}].table.",
    "The TableGenerator and the ambari_sequences table are not translated: the input has no insert or ID generation, and no query reads ambari_sequences.",
    "The join tables alert_grouping and alert_group_target, which the input maps through @JoinTable, are not translated as entities. The table alert_target_states has no entity in the input and is not translated either. The relationship properties (alertHistory, alertDefinition, alertGroups, alertTargets, alertNotices, and so on) are not translated, since they are not columns and no query needs them as properties.",
    "The Java @PreRemove methods, equals, hashCode and toString are not translated, because they are not data access."
  ]
}
```