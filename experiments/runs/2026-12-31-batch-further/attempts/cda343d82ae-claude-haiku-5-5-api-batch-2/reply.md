FILE: AlertEntities.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long AlertId { get; set; }
    public long HistoryId { get; set; }
    public long DefinitionId { get; set; }
    public long LatestTimestamp { get; set; }
    public string MaintenanceState { get; set; }
    public long OriginalTimestamp { get; set; }
    public string? LatestText { get; set; }
    public long Occurrences { get; set; }
    public string Firmness { get; set; }
}

public class AlertDefinitionEntity
{
    public long DefinitionId { get; set; }
    public long ClusterId { get; set; }
    public string DefinitionName { get; set; }
    public string ServiceName { get; set; }
    public string? ComponentName { get; set; }
    public string Scope { get; set; }
    public string? Label { get; set; }
    public string? HelpUrl { get; set; }
    public string? Description { get; set; }
    public short Enabled { get; set; }
    public int ScheduleInterval { get; set; }
    public string SourceType { get; set; }
    public string AlertSource { get; set; }
    public string Hash { get; set; }
    public short IgnoreHost { get; set; }
    public int RepeatTolerance { get; set; }
    public short RepeatToleranceEnabled { get; set; }
}

public class AlertGroupEntity
{
    public long GroupId { get; set; }
    public long ClusterId { get; set; }
    public string GroupName { get; set; }
    public short IsDefault { get; set; }
    public string? ServiceName { get; set; }
}

public class AlertHistoryEntity
{
    public long AlertId { get; set; }
    public string? AlertInstance { get; set; }
    public string? AlertLabel { get; set; }
    public string AlertState { get; set; }
    public string? AlertText { get; set; }
    public long AlertTimestamp { get; set; }
    public long ClusterId { get; set; }
    public string? ComponentName { get; set; }
    public string? HostName { get; set; }
    public string ServiceName { get; set; }
    public long AlertDefinitionId { get; set; }
}

public class AlertNoticeEntity
{
    public long NotificationId { get; set; }
    public string NotifyState { get; set; }
    public string Uuid { get; set; }
    public long HistoryId { get; set; }
    public long TargetId { get; set; }
}

public class AlertTargetEntity
{
    public long TargetId { get; set; }
    public string? Description { get; set; }
    public string NotificationType { get; set; }
    public string? Properties { get; set; }
    public string TargetName { get; set; }
    public short IsGlobal { get; set; }
    public short IsEnabled { get; set; }
}
```

FILE: AlertCurrentEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAllQuery
{
    public static List<AlertCurrentEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac";

        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByClusterQuery
{
    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.cluster_id = @clusterId";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByDefinitionIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionIdQuery
{
    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ac.definition_id
            WHERE ad.definition_id = @definitionId";

        return connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceQuery
{
    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ah.service_name = @serviceName
              AND ad.scope IN @inlist";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostAndNameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndNameQuery
{
    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHostQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHostQuery
{
    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId
              AND ad.definition_name = @definitionName
              AND ah.host_name IS NULL";

        return connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostComponentQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponentQuery
{
    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName
              AND ah.component_name = @componentName
              AND ah.host_name = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByHostQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostQuery
{
    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.host_name = @hostName";

        return connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindByServiceNameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceNameQuery
{
    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName";

        return connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
    }
}
```

FILE: AlertCurrentEntityFindDisabledQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabledQuery
{
    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ac.definition_id
            WHERE ad.enabled = 0";

        return connection.Query<AlertCurrentEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllQuery
{
    public static List<AlertDefinitionEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS AlertSource,
                   ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad";

        return connection.Query<AlertDefinitionEntity>(sql).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInClusterQuery
{
    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS AlertSource,
                   ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInClusterQuery
{
    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS AlertSource,
                   ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.cluster_id = @clusterId
              AND ad.enabled = 1";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByNameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByNameQuery
{
    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS AlertSource,
                   ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.definition_name = @definitionName
              AND ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceQuery
{
    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS AlertSource,
                   ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.service_name = @serviceName
              AND ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponentQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponentQuery
{
    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS AlertSource,
                   ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.service_name = @serviceName
              AND ad.component_name = @componentName
              AND ad.cluster_id = @clusterId";

        return connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIdsQuery
{
    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS AlertSource,
                   ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.definition_id IN @definitionIds";

        return connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
    }
}
```

FILE: AlertDefinitionEntityFindBySourceTypeQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceTypeQuery
{
    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description, ad.enabled AS Enabled,
                   ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType, ad.alert_source AS AlertSource,
                   ad.hash AS Hash, ad.ignore_host AS IgnoreHost, ad.repeat_tolerance AS RepeatTolerance,
                   ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.cluster_id = @clusterId
              AND ad.source_type = @sourceType";

        return connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
    }
}
```

FILE: AlertGroupEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllQuery
{
    public static List<AlertGroupEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag";

        return connection.Query<AlertGroupEntity>(sql).ToList();
    }
}
```

FILE: AlertGroupEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInClusterQuery
{
    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.cluster_id = @clusterId";

        return connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByNameInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInClusterQuery
{
    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = @"
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.group_name = @groupName
              AND ag.cluster_id = @clusterId";

        return connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
    }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroupQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroupQuery
{
    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = @"
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.cluster_id = @clusterId
              AND ag.service_name = @serviceName
              AND ag.is_default = 1";

        return connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
    }
}
```

FILE: AlertGroupEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIdsQuery
{
    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds)
    {
        const string sql = @"
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.group_id IN @groupIds";

        return connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllQuery
{
    public static List<AlertHistoryEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
                   ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history AS ah";

        return connection.Query<AlertHistoryEntity>(sql).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterQuery
{
    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
                   ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithStateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithStateQuery
{
    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
                   ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_state IN @alertStates";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDatesQuery
{
    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
                   ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp BETWEEN @startDate AND @endDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDateQuery
{
    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
                   ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery
{
    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp <= @beforeDate";

        return connection.Query(sql, new { clusterId, beforeDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDateQuery
{
    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId, ah.alert_instance AS AlertInstance, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText, ah.alert_timestamp AS AlertTimestamp,
                   ah.cluster_id AS ClusterId, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.service_name AS ServiceName, ah.alert_definition_id AS AlertDefinitionId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId
              AND ah.alert_timestamp >= @afterDate";

        return connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
    }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery
{
    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.alert_definition_id = @definitionId
            ORDER BY ah.alert_id";

        return connection.Query(sql, new { definitionId }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAllQuery
{
    public static List<AlertNoticeEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid,
                   an.history_id AS HistoryId, an.target_id AS TargetId
            FROM {{schema}}.alert_notice AS an";

        return connection.Query<AlertNoticeEntity>(sql).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByStateQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByStateQuery
{
    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState)
    {
        const string sql = @"
            SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid,
                   an.history_id AS HistoryId, an.target_id AS TargetId
            FROM {{schema}}.alert_notice AS an
            WHERE an.notify_state = @notifyState
            ORDER BY an.notification_id";

        return connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByUuidQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuidQuery
{
    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid)
    {
        const string sql = @"
            SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid,
                   an.history_id AS HistoryId, an.target_id AS TargetId
            FROM {{schema}}.alert_notice AS an
            WHERE an.uuid = @uuid";

        return connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
    }
}
```

FILE: AlertNoticeEntityFindByHistoryIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIdsQuery
{
    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = @"
            SELECT an.notification_id AS NotificationId, an.notify_state AS NotifyState, an.uuid AS Uuid,
                   an.history_id AS HistoryId, an.target_id AS TargetId
            FROM {{schema}}.alert_notice AS an
            WHERE an.history_id IN @historyIds";

        return connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
    }
}
```

FILE: AlertTargetEntityFindAllQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllQuery
{
    public static List<AlertTargetEntity> findAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT tgt.target_id AS TargetId, tgt.description AS Description, tgt.notification_type AS NotificationType,
                   tgt.properties AS Properties, tgt.target_name AS TargetName, tgt.is_global AS IsGlobal,
                   tgt.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target AS tgt";

        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindAllGlobalQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobalQuery
{
    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection)
    {
        const string sql = @"
            SELECT tgt.target_id AS TargetId, tgt.description AS Description, tgt.notification_type AS NotificationType,
                   tgt.properties AS Properties, tgt.target_name AS TargetName, tgt.is_global AS IsGlobal,
                   tgt.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target AS tgt
            WHERE tgt.is_global = 1";

        return connection.Query<AlertTargetEntity>(sql).ToList();
    }
}
```

FILE: AlertTargetEntityFindByNameQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByNameQuery
{
    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName)
    {
        const string sql = @"
            SELECT tgt.target_id AS TargetId, tgt.description AS Description, tgt.notification_type AS NotificationType,
                   tgt.properties AS Properties, tgt.target_name AS TargetName, tgt.is_global AS IsGlobal,
                   tgt.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target AS tgt
            WHERE tgt.target_name = @targetName";

        return connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
    }
}
```

FILE: AlertTargetEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIdsQuery
{
    public static List<AlertTargetEntity> findByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = @"
            SELECT tgt.target_id AS TargetId, tgt.description AS Description, tgt.notification_type AS NotificationType,
                   tgt.properties AS Properties, tgt.target_name AS TargetName, tgt.is_global AS IsGlobal,
                   tgt.is_enabled AS IsEnabled
            FROM {{schema}}.alert_target AS tgt
            WHERE tgt.target_id IN @targetIds";

        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input contains no query files: its queries are the @NamedQuery annotations of the six entity classes. Each of the 39 named queries became one query file and one public static class, named after the entity and the query (for example AlertCurrentEntityFindAllQuery), with the method named after the query's suffix as the source spells it (findAll, findByCluster, ...).",
    "Entity classes keep their Java names and are placed in the namespace org.apache.ambari.server.orm.entities, the Java package of the input, in one file AlertEntities.cs. Each class holds the columns of its table that the JPA entity maps, including columns that exist only as join columns (alert_notice.target_id) and columns mapped twice (alert_history.alert_definition_id, alert_current.history_id and definition_id). Navigation properties (alertHistory, alertDefinition, alertTarget, alertGroups, alertNotices, alertDefinitions, alertTargets) are not columns and are not mapped.",
    "Property names are the column names in PascalCase without underscores (alert_id becomes AlertId, alert_source becomes AlertSource). Dapper does not match underscores by default, so every query lists its columns explicitly with aliases equal to the property names; no SELECT * is used.",
    "Types follow the database DDL, which is taken as authoritative over the JPA annotations: BIGINT maps to long, SMALLINT to short, INTEGER to int, VARCHAR and TEXT to string. Nullable columns map to nullable reference types (string?). The flag columns (enabled, ignore_host, is_default, is_global, is_enabled) are shorts, as the DDL declares them SMALLINT.",
    "Query parameters take the types of the Java parameters: Long becomes long, Integer becomes int, String becomes string, and collections (IN :name) become IEnumerable<T>. Dapper expands IN @name into a list; an empty collection yields no rows.",
    "The JPQL implicit path navigations become explicit INNER JOINs on the foreign key and primary key columns: alert_current to alert_history on history_id, alert_history to alert_definition on alert_definition_id, and alert_current to alert_definition on definition_id. Since these joins are on a primary key or a unique key, they do not duplicate rows.",
    "The JPQL select of a single attribute (alertHistory.alertId) and the query that selects alertId ordered by alertId return a projection, so they return List<dynamic> with the column alias AlertId.",
    "The ORDER BY clauses of the JPQL queries are kept. Queries without ORDER BY return rows in the order SQL Server gives, as the JPQL queries do.",
    "The query-results-cache hints of AlertDefinitionEntity.findByName (eclipselink.query-results-cache and its ignore-null and size options) have no Dapper counterpart and are not reproduced; each call reads the rows from the database.",
    "Schema qualification is written as {{schema}}.table without brackets, as in the example, in every SQL text. The DDL of the input is not translated into code; it defines the tables only. The tables ambari_sequences (used only by the @TableGenerator annotations, not by any query) and alert_target_states (no entity maps it) have no mapping and no generated code.",
    "The @TableGenerator annotations and the id generation strategy are not translated: the translated code inserts nothing, and the identity-like values come from the database rows as they are.",
    "The JPQL comparisons with the literals 0 and 1 on flag columns are kept as numeric comparisons with the SMALLINT columns, and the IS NULL comparison on host_name is kept as is.",
    "The string literal in the DDL default values (for example 'ANY' and 'HARD') and the NOT NULL constraints do not affect the queries and are not reflected in the C# types beyond the nullability of the columns.",
    "The Java entity AlertDefinitionEntity.source maps the column alert_source and is named AlertSource in the C# class, because the column name is the name the entity reads.",
    "No schema, transaction, connection string or configuration is written: the translation supplies only the entity classes and the query methods, as the request asks."
  ]
}
```