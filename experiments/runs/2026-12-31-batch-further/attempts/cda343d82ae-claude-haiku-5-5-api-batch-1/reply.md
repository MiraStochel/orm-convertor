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
namespace org.apache.ambari.server.orm.entities;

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
namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public long TargetId { get; set; }
    public string NotificationType { get; set; } = string.Empty;
    public string? Properties { get; set; }
    public string? Description { get; set; }
    public short IsGlobal { get; set; }
    public short IsEnabled { get; set; }
    public string TargetName { get; set; } = string.Empty;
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
    public static List<AlertCurrentEntity> FindAll(IDbConnection connection)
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
    public static List<AlertCurrentEntity> FindByCluster(IDbConnection connection, long clusterId)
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
    public static List<AlertCurrentEntity> FindByDefinitionId(IDbConnection connection, long definitionId)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            WHERE ac.definition_id = @definitionId";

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
    public static List<AlertCurrentEntity> FindByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId AND ah.service_name = @serviceName AND ad.scope IN @inlist";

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
    public static List<AlertCurrentEntity> FindByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId AND ad.definition_name = @definitionName AND ah.host_name = @hostName";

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
    public static List<AlertCurrentEntity> FindByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            INNER JOIN {{schema}}.alert_definition AS ad ON ad.definition_id = ah.alert_definition_id
            WHERE ah.cluster_id = @clusterId AND ad.definition_name = @definitionName AND ah.host_name IS NULL";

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
    public static List<AlertCurrentEntity> FindByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
    {
        const string sql = @"
            SELECT ac.alert_id AS AlertId, ac.history_id AS HistoryId, ac.definition_id AS DefinitionId,
                   ac.latest_timestamp AS LatestTimestamp, ac.maintenance_state AS MaintenanceState,
                   ac.original_timestamp AS OriginalTimestamp, ac.latest_text AS LatestText,
                   ac.occurrences AS Occurrences, ac.firmness AS Firmness
            FROM {{schema}}.alert_current AS ac
            INNER JOIN {{schema}}.alert_history AS ah ON ah.alert_id = ac.history_id
            WHERE ah.service_name = @serviceName AND ah.component_name = @componentName AND ah.host_name = @hostName";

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
    public static List<AlertCurrentEntity> FindByHost(IDbConnection connection, string hostName)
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
    public static List<AlertCurrentEntity> FindByServiceName(IDbConnection connection, string serviceName)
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
    public static List<AlertCurrentEntity> FindDisabled(IDbConnection connection)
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
    public static List<AlertDefinitionEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description,
                   ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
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
    public static List<AlertDefinitionEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description,
                   ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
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
    public static List<AlertDefinitionEntity> FindAllEnabledInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description,
                   ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.cluster_id = @clusterId AND ad.enabled = 1";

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
    public static List<AlertDefinitionEntity> FindByName(IDbConnection connection, string definitionName, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description,
                   ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.definition_name = @definitionName AND ad.cluster_id = @clusterId";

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
    public static List<AlertDefinitionEntity> FindByService(IDbConnection connection, string serviceName, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description,
                   ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.service_name = @serviceName AND ad.cluster_id = @clusterId";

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
    public static List<AlertDefinitionEntity> FindByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description,
                   ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.service_name = @serviceName AND ad.component_name = @componentName AND ad.cluster_id = @clusterId";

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
    public static List<AlertDefinitionEntity> FindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description,
                   ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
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
    public static List<AlertDefinitionEntity> FindBySourceType(IDbConnection connection, long clusterId, string sourceType)
    {
        const string sql = @"
            SELECT ad.definition_id AS DefinitionId, ad.cluster_id AS ClusterId, ad.definition_name AS DefinitionName,
                   ad.service_name AS ServiceName, ad.component_name AS ComponentName, ad.scope AS Scope,
                   ad.label AS Label, ad.help_url AS HelpUrl, ad.description AS Description,
                   ad.enabled AS Enabled, ad.schedule_interval AS ScheduleInterval, ad.source_type AS SourceType,
                   ad.alert_source AS AlertSource, ad.hash AS Hash, ad.ignore_host AS IgnoreHost,
                   ad.repeat_tolerance AS RepeatTolerance, ad.repeat_tolerance_enabled AS RepeatToleranceEnabled
            FROM {{schema}}.alert_definition AS ad
            WHERE ad.cluster_id = @clusterId AND ad.source_type = @sourceType";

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
    public static List<AlertGroupEntity> FindAll(IDbConnection connection)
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
    public static List<AlertGroupEntity> FindAllInCluster(IDbConnection connection, long clusterId)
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
    public static List<AlertGroupEntity> FindByNameInCluster(IDbConnection connection, string groupName, long clusterId)
    {
        const string sql = @"
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.group_name = @groupName AND ag.cluster_id = @clusterId";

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
    public static List<AlertGroupEntity> FindServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
    {
        const string sql = @"
            SELECT ag.group_id AS GroupId, ag.cluster_id AS ClusterId, ag.group_name AS GroupName,
                   ag.is_default AS IsDefault, ag.service_name AS ServiceName
            FROM {{schema}}.alert_group AS ag
            WHERE ag.cluster_id = @clusterId AND ag.service_name = @serviceName AND ag.is_default = 1";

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
    public static List<AlertGroupEntity> FindByIds(IDbConnection connection, IEnumerable<long> groupIds)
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
    public static List<AlertHistoryEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId, ah.cluster_id AS ClusterId, ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance, ah.alert_timestamp AS AlertTimestamp, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText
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
    public static List<AlertHistoryEntity> FindAllInCluster(IDbConnection connection, long clusterId)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId, ah.cluster_id AS ClusterId, ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance, ah.alert_timestamp AS AlertTimestamp, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText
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
    public static List<AlertHistoryEntity> FindAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId, ah.cluster_id AS ClusterId, ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance, ah.alert_timestamp AS AlertTimestamp, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_state IN @alertStates";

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
    public static List<AlertHistoryEntity> FindAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId, ah.cluster_id AS ClusterId, ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance, ah.alert_timestamp AS AlertTimestamp, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp BETWEEN @startDate AND @endDate";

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
    public static List<AlertHistoryEntity> FindAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId, ah.cluster_id AS ClusterId, ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance, ah.alert_timestamp AS AlertTimestamp, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp <= @beforeDate";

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
    public static List<dynamic> FindAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp <= @beforeDate";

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
    public static List<AlertHistoryEntity> FindAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
    {
        const string sql = @"
            SELECT ah.alert_id AS AlertId, ah.cluster_id AS ClusterId, ah.alert_definition_id AS AlertDefinitionId,
                   ah.service_name AS ServiceName, ah.component_name AS ComponentName, ah.host_name AS HostName,
                   ah.alert_instance AS AlertInstance, ah.alert_timestamp AS AlertTimestamp, ah.alert_label AS AlertLabel,
                   ah.alert_state AS AlertState, ah.alert_text AS AlertText
            FROM {{schema}}.alert_history AS ah
            WHERE ah.cluster_id = @clusterId AND ah.alert_timestamp >= @afterDate";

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
    public static List<dynamic> FindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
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
    public static List<AlertNoticeEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT an.notification_id AS NotificationId, an.target_id AS TargetId, an.history_id AS HistoryId,
                   an.notify_state AS NotifyState, an.uuid AS Uuid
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
    public static List<AlertNoticeEntity> FindByState(IDbConnection connection, string notifyState)
    {
        const string sql = @"
            SELECT an.notification_id AS NotificationId, an.target_id AS TargetId, an.history_id AS HistoryId,
                   an.notify_state AS NotifyState, an.uuid AS Uuid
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
    public static List<AlertNoticeEntity> FindByUuid(IDbConnection connection, string uuid)
    {
        const string sql = @"
            SELECT an.notification_id AS NotificationId, an.target_id AS TargetId, an.history_id AS HistoryId,
                   an.notify_state AS NotifyState, an.uuid AS Uuid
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
    public static List<AlertNoticeEntity> FindByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
    {
        const string sql = @"
            SELECT an.notification_id AS NotificationId, an.target_id AS TargetId, an.history_id AS HistoryId,
                   an.notify_state AS NotifyState, an.uuid AS Uuid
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
    public static List<AlertTargetEntity> FindAll(IDbConnection connection)
    {
        const string sql = @"
            SELECT tg.target_id AS TargetId, tg.notification_type AS NotificationType, tg.properties AS Properties,
                   tg.description AS Description, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled,
                   tg.target_name AS TargetName
            FROM {{schema}}.alert_target AS tg";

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
    public static List<AlertTargetEntity> FindAllGlobal(IDbConnection connection)
    {
        const string sql = @"
            SELECT tg.target_id AS TargetId, tg.notification_type AS NotificationType, tg.properties AS Properties,
                   tg.description AS Description, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled,
                   tg.target_name AS TargetName
            FROM {{schema}}.alert_target AS tg
            WHERE tg.is_global = 1";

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
    public static List<AlertTargetEntity> FindByName(IDbConnection connection, string targetName)
    {
        const string sql = @"
            SELECT tg.target_id AS TargetId, tg.notification_type AS NotificationType, tg.properties AS Properties,
                   tg.description AS Description, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled,
                   tg.target_name AS TargetName
            FROM {{schema}}.alert_target AS tg
            WHERE tg.target_name = @targetName";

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
    public static List<AlertTargetEntity> FindByIds(IDbConnection connection, IEnumerable<long> targetIds)
    {
        const string sql = @"
            SELECT tg.target_id AS TargetId, tg.notification_type AS NotificationType, tg.properties AS Properties,
                   tg.description AS Description, tg.is_global AS IsGlobal, tg.is_enabled AS IsEnabled,
                   tg.target_name AS TargetName
            FROM {{schema}}.alert_target AS tg
            WHERE tg.target_id IN @targetIds";

        return connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
    }
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input holds no query files: its 39 named queries sit in the @NamedQueries annotations of the six entity classes. Each becomes one CSharpQuery file named <Entity><QueryName>Query.cs, with a public static class of that name and a method named after the query in PascalCase (findAll becomes FindAll).",
    "Each Java entity becomes one CSharpEntity file (AlertCurrentEntity.cs, AlertDefinitionEntity.cs, AlertGroupEntity.cs, AlertHistoryEntity.cs, AlertNoticeEntity.cs, AlertTargetEntity.cs) in the file-scoped namespace org.apache.ambari.server.orm.entities, the package of the input. The entity files need no using directives, because they use no type outside System.Runtime.",
    "The entity classes hold only the columns of their tables. Relationship properties (alertHistory, alertDefinition, alertTarget, alertGroups, alertTargets, alertDefinitions, alertNotices) are not columns and are left out. The join column target_id of alert_notice, which the Java class maps only through the alertTarget relationship, is kept as TargetId so that the rows carry every column of the table.",
    "Property names are the column names in PascalCase without underscores (alert_id becomes AlertId). Every SQL statement lists its columns explicitly with AS aliases equal to those names, because Dapper does not match underscores to PascalCase (MatchNamesWithUnderscores is false).",
    "Types follow the DDL, not the Java field types: BIGINT becomes long, INTEGER becomes int, SMALLINT becomes short (the Java Integer and Short fields of the same columns are replaced by these), VARCHAR and TEXT columns declared NOT NULL become string initialised to string.Empty, and nullable VARCHAR and TEXT columns become string?.",
    "Each JPQL path through a relationship becomes an INNER JOIN on the join column, with the table names of the DDL. Every such join is one-to-one or many-to-one on a NOT NULL foreign key, so no row is lost or duplicated by the join.",
    "The equality alert.alertDefinition.definitionId = :definitionId of AlertCurrentEntity.findByDefinitionId is written as ac.definition_id = @definitionId without a join, because definition_id is itself the foreign key to alert_definition and is NOT NULL, so the two forms return the same rows.",
    "The EclipseLink hints of AlertDefinitionEntity.findByName (query-results-cache and its options) are not translated: Dapper has no result cache. The rows returned are the rows the database holds at call time; the cache of the source could have returned older rows.",
    "The parameters startDate, endDate, beforeDate and afterDate are typed long, as epoch milliseconds, because the input declares no parameter types and they are compared with alert_timestamp, a BIGINT column. The input does not say the timezone or unit; the caller must pass the same unit that the rows store.",
    "The IN parameters are IEnumerable<T> and the SQL writes them as IN @name, which Dapper expands into a list of parameters. Dapper sends an empty list as a condition that matches no row, which equals JPQL IN with an empty collection; the caller should still avoid null collections.",
    "The parameters hostName, componentName, serviceName, notifyState and the others are not nullable. A null passed for hostName gives no row for the = comparison, which is the same as in JPQL; the IS NULL forms are written in SQL and take no parameter.",
    "Queries that return a projection (AlertHistoryEntity.findAllIdsInClusterBeforeDate and AlertHistoryEntity.findHistoryIdsByDefinitionId, which select alertId) return List<dynamic> with the column AlertId, as the rule for projections requires; the projection is a single column, not a named class.",
    "Result ordering is the order the source specifies: findByState and findHistoryIdsByDefinitionId keep their ORDER BY; the others have none, as in the source.",
    "Every SQL text names its tables as {{schema}}.table_name, with the placeholder written as is and replaced before compilation. The entity classes carry no table attribute, because Dapper does not need one and the rule for plain classes forbids decoration.",
    "Column collation (SQL_Latin1_General_CP1_CI_AS) and string comparison follow the database, as the source queries do, so equality on names and states is case-insensitive in both forms.",
    "The input is only entity mappings, so no insert, update, remove or ID generation is translated; the TableGenerator annotations and the ambari_sequences table are not used by any translated code.",
    "The default of the Java fields (for example maintenanceState = \"OFF\", occurrences = 1, firmness = \"HARD\", enabled = 1) is a Java object default, not a database default, and it is not carried into the C# classes; the DDL defaults are applied only by the database on insert, which the translation does not perform.",
    "No tool, search, file access or external source was used. No context beyond this message (no memory, saved facts, custom instructions, project or attachment) was used."
  ]
}
```