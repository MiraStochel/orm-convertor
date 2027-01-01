FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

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
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public long DefinitionId { get; set; }
    public long ClusterId { get; set; }
    public string DefinitionName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string? ComponentName { get; set; }
    public string Scope { get; set; } = string.Empty;
    public string? Label { get; set; }
    public string? HelpUrl { get; set; }
    public string? Description { get; set; }
    public short Enabled { get; set; }
    public int ScheduleInterval { get; set; }
    public string SourceType { get; set; } = string.Empty;
    public string AlertSource { get; set; } = string.Empty;
    public string Hash { get; set; } = string.Empty;
    public short IgnoreHost { get; set; }
    public int RepeatTolerance { get; set; }
    public short RepeatToleranceEnabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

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
namespace org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity
{
    public long AlertId { get; set; }
    public string? AlertInstance { get; set; }
    public string? AlertLabel { get; set; }
    public string AlertState { get; set; } = string.Empty;
    public string? AlertText { get; set; }
    public long AlertTimestamp { get; set; }
    public long ClusterId { get; set; }
    public string? ComponentName { get; set; }
    public string? HostName { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public long AlertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public long NotificationId { get; set; }
    public string NotifyState { get; set; } = string.Empty;
    public string Uuid { get; set; } = string.Empty;
    public long HistoryId { get; set; }
    public long TargetId { get; set; }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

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

FILE: AlertCurrentEntityFindAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAllQuery
{
    public static List<AlertCurrentEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            """;

        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByClusterQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByClusterQuery
{
    public static List<AlertCurrentEntity> FindByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.cluster_id = @clusterId
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByDefinitionIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionIdQuery
{
    public static List<AlertCurrentEntity> FindByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ac.definition_id
            WHERE ad.definition_id = @definitionId
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceQuery
{
    public static List<AlertCurrentEntity> FindByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS had ON had.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ah.service_name = @serviceName
              AND had.scope IN @inlist
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostAndNameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndNameQuery
{
    public static List<AlertCurrentEntity> FindByHostAndName(IDbConnection connection, long clusterId, string definitionName, string? hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS had ON had.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND had.definition_name = @definitionName
              AND ah.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHostQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHostQuery
{
    public static List<AlertCurrentEntity> FindByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS had ON had.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND had.definition_name = @definitionName
              AND ah.host_name IS NULL
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostComponentQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponentQuery
{
    public static List<AlertCurrentEntity> FindByHostComponent(IDbConnection connection, string serviceName, string? componentName, string? hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
              AND ah.component_name = @componentName
              AND ah.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostQuery
{
    public static List<AlertCurrentEntity> FindByHost(IDbConnection connection, string? hostName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.host_name = @hostName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByServiceNameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceNameQuery
{
    public static List<AlertCurrentEntity> FindByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
            """;

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindDisabledQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabledQuery
{
    public static List<AlertCurrentEntity> FindDisabled(IDbConnection connection)
    {
        const string sql = """
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ac.definition_id
            WHERE ad.enabled = 0
            """;

        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllQuery
{
    public static List<AlertDefinitionEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName, ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            """;

        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInClusterQuery
{
    public static List<AlertDefinitionEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName, ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInClusterQuery
{
    public static List<AlertDefinitionEntity> FindAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName, ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.cluster_id = @clusterId
              AND ad.enabled = 1
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByNameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByNameQuery
{
    public static List<AlertDefinitionEntity> FindByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName, ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.definition_name = @definitionName
              AND ad.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceQuery
{
    public static List<AlertDefinitionEntity> FindByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName, ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.service_name = @serviceName
              AND ad.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponentQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponentQuery
{
    public static List<AlertDefinitionEntity> FindByServiceAndComponent(IDbConnection connection, string serviceName, string? componentName, long clusterId)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName, ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.service_name = @serviceName
              AND ad.component_name = @componentName
              AND ad.cluster_id = @clusterId
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIdsQuery
{
    public static List<AlertDefinitionEntity> FindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName, ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.definition_id IN @definitionIds
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindBySourceTypeQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceTypeQuery
{
    public static List<AlertDefinitionEntity> FindBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = """
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId,
                   ad.definition_name AS DefinitionName, ad.service_name AS ServiceName,
                   ad.component_name AS ComponentName, ad.scope AS Scope, ad.label AS Label,
                   ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.cluster_id = @clusterId
              AND ad.source_type = @sourceType
            """;

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntityFindAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllQuery
{
    public static List<AlertGroupEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            """;

        return connection.Query<AlertGroupEntity>(sql).ToList();
    }
}
```

FILE: AlertGroupEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInClusterQuery
{
    public static List<AlertGroupEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.cluster_id = @clusterId
            """;

        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByNameInClusterQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInClusterQuery
{
    public static List<AlertGroupEntity> FindByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.group_name = @groupName
              AND ag.cluster_id = @clusterId
            """;

        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroupQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroupQuery
{
    public static List<AlertGroupEntity> FindServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.cluster_id = @clusterId
              AND ag.service_name = @serviceName
              AND ag.is_default = 1
            """;

        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIdsQuery
{
    public static List<AlertGroupEntity> FindByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = """
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.group_id IN @groupIds
            """;

        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllQuery
{
    public static List<AlertHistoryEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
                   ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history AS ah
            """;

        return connection.Query<AlertHistoryEntity>(sql).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterQuery
{
    public static List<AlertHistoryEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
                   ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithStateQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithStateQuery
{
    public static List<AlertHistoryEntity> FindAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
                   ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_state IN @alertStates
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDatesQuery
{
    public static List<AlertHistoryEntity> FindAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
                   ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp BETWEEN @startDate AND @endDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDateQuery
{
    public static List<AlertHistoryEntity> FindAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
                   ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery
{
    public static List<dynamic> FindAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate
            """;

        return connection.Query(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDateQuery
{
    public static List<AlertHistoryEntity> FindAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
                   ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp >= @afterDate
            """;

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery
{
    public static List<dynamic> FindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = """
            SELECT ah.alert_id AS AlertId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.alert_definition_id = @definitionId
            ORDER BY ah.alert_id
            """;

        return connection.Query(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAllQuery
{
    public static List<AlertNoticeEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid,
                   an.history_id AS HistoryId, an.target_id AS TargetId
            FROM {{schema}}.alert_notice AS an
            """;

        return connection.Query<AlertNoticeEntity>(sql).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByStateQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByStateQuery
{
    public static List<AlertNoticeEntity> FindByState(IDbConnection connection, string notifyState)
    {
        const string sql = """
            SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid,
                   an.history_id AS HistoryId, an.target_id AS TargetId
            FROM {{schema}}.alert_notice AS an
            WHERE an.notify_state = @notifyState
            ORDER BY an.notification_id
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByUuidQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuidQuery
{
    public static List<AlertNoticeEntity> FindByUuid(IDbConnection connection, string uuid)
    {
        const string sql = """
            SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid,
                   an.history_id AS HistoryId, an.target_id AS TargetId
            FROM {{schema}}.alert_notice AS an
            WHERE an.uuid = @uuid
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByHistoryIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIdsQuery
{
    public static List<AlertNoticeEntity> FindByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = """
            SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid,
                   an.history_id AS HistoryId, an.target_id AS TargetId
            FROM {{schema}}.alert_notice AS an
            WHERE an.history_id IN @historyIds
            """;

        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntityFindAllQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllQuery
{
    public static List<AlertTargetEntity> FindAll(IDbConnection connection)
    {
        const string sql = """
            SELECT tg.target_id AS TargetId, tg.description AS Description,
                   tg.notification_type AS NotificationType, tg.properties AS Properties,
                   tg.target_name AS TargetName, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target AS tg
            """;

        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindAllGlobalQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobalQuery
{
    public static List<AlertTargetEntity> FindAllGlobal(IDbConnection connection)
    {
        const string sql = """
            SELECT tg.target_id AS TargetId, tg.description AS Description,
                   tg.notification_type AS NotificationType, tg.properties AS Properties,
                   tg.target_name AS TargetName, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target AS tg
            WHERE tg.is_global = 1
            """;

        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindByNameQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByNameQuery
{
    public static List<AlertTargetEntity> FindByName(IDbConnection connection, string targetName)
    {
        const string sql = """
            SELECT tg.target_id AS TargetId, tg.description AS Description,
                   tg.notification_type AS NotificationType, tg.properties AS Properties,
                   tg.target_name AS TargetName, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target AS tg
            WHERE tg.target_name = @targetName
            """;

        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using Dapper;
using System.Data;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIdsQuery
{
    public static List<AlertTargetEntity> FindByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = """
            SELECT tg.target_id AS TargetId, tg.description AS Description,
                   tg.notification_type AS NotificationType, tg.properties AS Properties,
                   tg.target_name AS TargetName, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target AS tg
            WHERE tg.target_id IN @targetIds
            """;

        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a large language model by Anthropic (exact model version not stated in my context)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input declares no query classes; the 39 named queries on the six entity classes are the queries translated. Each becomes one query file named <Entity><QueryName>Query.cs, with a static class of the same name and a method named after the query in PascalCase (findAll -> FindAll). Query parameters keep their camelCase names.",
    "Entity properties are named after the columns they read, in PascalCase (alert_id -> AlertId, alert_source -> AlertSource, help_url -> HelpUrl), because Dapper matches names case-insensitively but not across underscores; the SQL therefore aliases every column to its property name.",
    "Entity classes carry only the table's columns. Relationship fields (alertHistory, alertDefinition, alertTarget, alertGroups, alertTargets, alertGroups, alertNotices, alertDefinitions) are not columns and are not mapped. The column target_id of alert_notice, which the Java entity reads only through a join column, is mapped as TargetId.",
    "EAGER fetch of the many-to-many associations (alertGroups on AlertTargetEntity, alertTargets on AlertGroupEntity) is not reproduced; Dapper returns the entity's own columns only. The query rows are unaffected.",
    "Navigation paths in the JPQL (for example alert.alertHistory.clusterId, alert.alertHistory.alertDefinition.scope, alert.alertDefinition.enabled) become INNER JOINs on the foreign key, as EclipseLink joins them. The foreign keys are NOT NULL and reference primary keys, so each join matches exactly one row and no row is lost or duplicated.",
    "The eclipselink.query-results-cache hints on AlertDefinitionEntity.findByName are not reproduced. Dapper always reads the table, so the rows returned are the current rows of the database and cannot be stale cached results.",
    "Projections (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return List<dynamic>, as the rules require for projections; the single value is read as the dynamic member AlertId.",
    "Parameter types follow the column types: long for BIGINT identifiers, timestamps and occurrences; string for names and states; nullable string for hostName and componentName, whose columns are nullable. IN parameters are IEnumerable and Dapper expands them into lists; an empty list returns no rows.",
    "ORDER BY is kept where the JPQL has it (findByState, findHistoryIdsByDefinitionId); the other queries are unordered as in the JPQL.",
    "String comparisons, LIKE-free equality and IS NULL keep their meaning because the same database, collation and ANSI settings apply to both versions.",
    "Java types map as follows: Long to long, Integer to int, Short and SMALLINT flags to short, String to string, TEXT and @Lob columns to string. Non-nullable reference properties are initialised to string.Empty to avoid nullable warnings.",
    "The table reference uses the form {{schema}}.table_name without brackets, as in the worked example. The schema placeholder is written in every SQL text.",
    "The tables ambari_sequences (TableGenerator), alert_grouping and alert_group_target (join tables), and alert_target_states have no entity class and are used by no named query, so they are not translated into classes.",
    "Each entity file keeps the namespace org.apache.ambari.server.orm.entities. Java license headers and comments are not carried over. No using directive is needed in the entity files.",
    "Query files carry only the usings Dapper and System.Data; System.Collections.Generic and System.Linq come from the implicit usings supplied by the caller.",
    "Query files use raw string literals for the SQL, which are compile-time constants."
  ]
}
```