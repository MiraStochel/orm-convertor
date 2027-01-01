FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_current", Schema = "{{schema}}")]
public class AlertCurrentEntity
{
    public long alertId { get; set; }
    public long historyId { get; set; }
    public long definitionId { get; set; }
    public long latestTimestamp { get; set; }
    public string maintenanceState { get; set; } = string.Empty;
    public long originalTimestamp { get; set; }
    public string? latestText { get; set; }
    public long occurrences { get; set; }
    public string firmness { get; set; } = string.Empty;
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    private const string sql = @"
SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
FROM [{{schema}}].alert_current ac";

    public static List<AlertCurrentEntity> findAll(IDbConnection connection) =>
        connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    private const string sql = @"
SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
FROM [{{schema}}].alert_current ac
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = ac.history_id
WHERE h.cluster_id = @clusterId";

    public static List<AlertCurrentEntity> findByCluster(IDbConnection connection, long clusterId) =>
        connection.Query<AlertCurrentEntity>(sql, new { clusterId }).ToList();
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    private const string sql = @"
SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
FROM [{{schema}}].alert_current ac
INNER JOIN [{{schema}}].alert_definition cd ON cd.definition_id = ac.definition_id
WHERE cd.definition_id = @definitionId";

    public static List<AlertCurrentEntity> findByDefinitionId(IDbConnection connection, long definitionId) =>
        connection.Query<AlertCurrentEntity>(sql, new { definitionId }).ToList();
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    private const string sql = @"
SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
FROM [{{schema}}].alert_current ac
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = ac.history_id
INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId AND h.service_name = @serviceName AND ad.scope IN @inlist";

    public static List<AlertCurrentEntity> findByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist) =>
        connection.Query<AlertCurrentEntity>(sql, new { clusterId, serviceName, inlist }).ToList();
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    private const string sql = @"
SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
FROM [{{schema}}].alert_current ac
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = ac.history_id
INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId AND ad.definition_name = @definitionName AND h.host_name = @hostName";

    public static List<AlertCurrentEntity> findByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName) =>
        connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName, hostName }).ToList();
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    private const string sql = @"
SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
FROM [{{schema}}].alert_current ac
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = ac.history_id
INNER JOIN [{{schema}}].alert_definition ad ON ad.definition_id = h.alert_definition_id
WHERE h.cluster_id = @clusterId AND ad.definition_name = @definitionName AND h.host_name IS NULL";

    public static List<AlertCurrentEntity> findByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName) =>
        connection.Query<AlertCurrentEntity>(sql, new { clusterId, definitionName }).ToList();
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    private const string sql = @"
SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
FROM [{{schema}}].alert_current ac
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = ac.history_id
WHERE h.service_name = @serviceName AND h.component_name = @componentName AND h.host_name = @hostName";

    public static List<AlertCurrentEntity> findByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName) =>
        connection.Query<AlertCurrentEntity>(sql, new { serviceName, componentName, hostName }).ToList();
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    private const string sql = @"
SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
FROM [{{schema}}].alert_current ac
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = ac.history_id
WHERE h.host_name = @hostName";

    public static List<AlertCurrentEntity> findByHost(IDbConnection connection, string hostName) =>
        connection.Query<AlertCurrentEntity>(sql, new { hostName }).ToList();
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    private const string sql = @"
SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
FROM [{{schema}}].alert_current ac
INNER JOIN [{{schema}}].alert_history h ON h.alert_id = ac.history_id
WHERE h.service_name = @serviceName";

    public static List<AlertCurrentEntity> findByServiceName(IDbConnection connection, string serviceName) =>
        connection.Query<AlertCurrentEntity>(sql, new { serviceName }).ToList();
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    private const string sql = @"
SELECT ac.alert_id AS alertId, ac.history_id AS historyId, ac.definition_id AS definitionId, ac.latest_timestamp AS latestTimestamp, ac.maintenance_state AS maintenanceState, ac.original_timestamp AS originalTimestamp, ac.latest_text AS latestText, ac.occurrences AS occurrences, ac.firmness AS firmness
FROM [{{schema}}].alert_current ac
INNER JOIN [{{schema}}].alert_definition cd ON cd.definition_id = ac.definition_id
WHERE cd.enabled = 0";

    public static List<AlertCurrentEntity> findDisabled(IDbConnection connection) =>
        connection.Query<AlertCurrentEntity>(sql, new { }).ToList();
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_definition", Schema = "{{schema}}")]
public class AlertDefinitionEntity
{
    public long definitionId { get; set; }
    public string source { get; set; } = string.Empty;
    public long clusterId { get; set; }
    public string? componentName { get; set; }
    public string definitionName { get; set; } = string.Empty;
    public string? label { get; set; }
    public string? helpURL { get; set; }
    public string? description { get; set; }
    public string scope { get; set; } = string.Empty;
    public short enabled { get; set; }
    public string hash { get; set; } = string.Empty;
    public int scheduleInterval { get; set; }
    public string serviceName { get; set; } = string.Empty;
    public string sourceType { get; set; } = string.Empty;
    public short ignoreHost { get; set; }
    public int repeatTolerance { get; set; }
    public short repeatToleranceEnabled { get; set; }
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    private const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
FROM [{{schema}}].alert_definition ad";

    public static List<AlertDefinitionEntity> findAll(IDbConnection connection) =>
        connection.Query<AlertDefinitionEntity>(sql, new { }).ToList();
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    private const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
FROM [{{schema}}].alert_definition ad
WHERE ad.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> findAllInCluster(IDbConnection connection, long clusterId) =>
        connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    private const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
FROM [{{schema}}].alert_definition ad
WHERE ad.cluster_id = @clusterId AND ad.enabled = 1";

    public static List<AlertDefinitionEntity> findAllEnabledInCluster(IDbConnection connection, long clusterId) =>
        connection.Query<AlertDefinitionEntity>(sql, new { clusterId }).ToList();
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    private const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
FROM [{{schema}}].alert_definition ad
WHERE ad.definition_name = @definitionName AND ad.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> findByName(IDbConnection connection, string definitionName, long clusterId) =>
        connection.Query<AlertDefinitionEntity>(sql, new { definitionName, clusterId }).ToList();
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    private const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
FROM [{{schema}}].alert_definition ad
WHERE ad.service_name = @serviceName AND ad.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> findByService(IDbConnection connection, string serviceName, long clusterId) =>
        connection.Query<AlertDefinitionEntity>(sql, new { serviceName, clusterId }).ToList();
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    private const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
FROM [{{schema}}].alert_definition ad
WHERE ad.service_name = @serviceName AND ad.component_name = @componentName AND ad.cluster_id = @clusterId";

    public static List<AlertDefinitionEntity> findByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId) =>
        connection.Query<AlertDefinitionEntity>(sql, new { serviceName, componentName, clusterId }).ToList();
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    private const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
FROM [{{schema}}].alert_definition ad
WHERE ad.definition_id IN @definitionIds";

    public static List<AlertDefinitionEntity> findByIds(IDbConnection connection, IEnumerable<long> definitionIds) =>
        connection.Query<AlertDefinitionEntity>(sql, new { definitionIds }).ToList();
}
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    private const string sql = @"
SELECT ad.definition_id AS definitionId, ad.alert_source AS source, ad.cluster_id AS clusterId, ad.component_name AS componentName, ad.definition_name AS definitionName, ad.label AS label, ad.help_url AS helpURL, ad.description AS description, ad.scope AS scope, ad.enabled AS enabled, ad.hash AS hash, ad.schedule_interval AS scheduleInterval, ad.service_name AS serviceName, ad.source_type AS sourceType, ad.ignore_host AS ignoreHost, ad.repeat_tolerance AS repeatTolerance, ad.repeat_tolerance_enabled AS repeatToleranceEnabled
FROM [{{schema}}].alert_definition ad
WHERE ad.cluster_id = @clusterId AND ad.source_type = @sourceType";

    public static List<AlertDefinitionEntity> findBySourceType(IDbConnection connection, long clusterId, string sourceType) =>
        connection.Query<AlertDefinitionEntity>(sql, new { clusterId, sourceType }).ToList();
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group", Schema = "{{schema}}")]
public class AlertGroupEntity
{
    public long groupId { get; set; }
    public long clusterId { get; set; }
    public string groupName { get; set; } = string.Empty;
    public short isDefault { get; set; }
    public string? serviceName { get; set; }
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    private const string sql = @"
SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
FROM [{{schema}}].alert_group ag";

    public static List<AlertGroupEntity> findAll(IDbConnection connection) =>
        connection.Query<AlertGroupEntity>(sql, new { }).ToList();
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    private const string sql = @"
SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
FROM [{{schema}}].alert_group ag
WHERE ag.cluster_id = @clusterId";

    public static List<AlertGroupEntity> findAllInCluster(IDbConnection connection, long clusterId) =>
        connection.Query<AlertGroupEntity>(sql, new { clusterId }).ToList();
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    private const string sql = @"
SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
FROM [{{schema}}].alert_group ag
WHERE ag.group_name = @groupName AND ag.cluster_id = @clusterId";

    public static List<AlertGroupEntity> findByNameInCluster(IDbConnection connection, string groupName, long clusterId) =>
        connection.Query<AlertGroupEntity>(sql, new { groupName, clusterId }).ToList();
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    private const string sql = @"
SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
FROM [{{schema}}].alert_group ag
WHERE ag.cluster_id = @clusterId AND ag.service_name = @serviceName AND ag.is_default = 1";

    public static List<AlertGroupEntity> findServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName) =>
        connection.Query<AlertGroupEntity>(sql, new { clusterId, serviceName }).ToList();
}
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    private const string sql = @"
SELECT ag.group_id AS groupId, ag.cluster_id AS clusterId, ag.group_name AS groupName, ag.is_default AS isDefault, ag.service_name AS serviceName
FROM [{{schema}}].alert_group ag
WHERE ag.group_id IN @groupIds";

    public static List<AlertGroupEntity> findByIds(IDbConnection connection, IEnumerable<long> groupIds) =>
        connection.Query<AlertGroupEntity>(sql, new { groupIds }).ToList();
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_history", Schema = "{{schema}}")]
public class AlertHistoryEntity
{
    public long alertId { get; set; }
    public string? alertInstance { get; set; }
    public string? alertLabel { get; set; }
    public string alertState { get; set; } = string.Empty;
    public string? alertText { get; set; }
    public long alertTimestamp { get; set; }
    public long clusterId { get; set; }
    public string? componentName { get; set; }
    public string? hostName { get; set; }
    public string serviceName { get; set; } = string.Empty;
    public long alertDefinitionId { get; set; }
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    private const string sql = @"
SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel, h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp, h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName, h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
FROM [{{schema}}].alert_history h";

    public static List<AlertHistoryEntity> findAll(IDbConnection connection) =>
        connection.Query<AlertHistoryEntity>(sql, new { }).ToList();
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    private const string sql = @"
SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel, h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp, h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName, h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId";

    public static List<AlertHistoryEntity> findAllInCluster(IDbConnection connection, long clusterId) =>
        connection.Query<AlertHistoryEntity>(sql, new { clusterId }).ToList();
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    private const string sql = @"
SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel, h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp, h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName, h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId AND h.alert_state IN @alertStates";

    public static List<AlertHistoryEntity> findAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates) =>
        connection.Query<AlertHistoryEntity>(sql, new { clusterId, alertStates }).ToList();
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    private const string sql = @"
SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel, h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp, h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName, h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId AND h.alert_timestamp BETWEEN @startDate AND @endDate";

    public static List<AlertHistoryEntity> findAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate) =>
        connection.Query<AlertHistoryEntity>(sql, new { clusterId, startDate, endDate }).ToList();
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    private const string sql = @"
SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel, h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp, h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName, h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId AND h.alert_timestamp <= @beforeDate";

    public static List<AlertHistoryEntity> findAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate) =>
        connection.Query<AlertHistoryEntity>(sql, new { clusterId, beforeDate }).ToList();
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    private const string sql = @"
SELECT h.alert_id AS alertId
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId AND h.alert_timestamp <= @beforeDate";

    public static List<dynamic> findAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate) =>
        connection.Query<dynamic>(sql, new { clusterId, beforeDate }).ToList();
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    private const string sql = @"
SELECT h.alert_id AS alertId, h.alert_instance AS alertInstance, h.alert_label AS alertLabel, h.alert_state AS alertState, h.alert_text AS alertText, h.alert_timestamp AS alertTimestamp, h.cluster_id AS clusterId, h.component_name AS componentName, h.host_name AS hostName, h.service_name AS serviceName, h.alert_definition_id AS alertDefinitionId
FROM [{{schema}}].alert_history h
WHERE h.cluster_id = @clusterId AND h.alert_timestamp >= @afterDate";

    public static List<AlertHistoryEntity> findAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate) =>
        connection.Query<AlertHistoryEntity>(sql, new { clusterId, afterDate }).ToList();
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    private const string sql = @"
SELECT h.alert_id AS alertId
FROM [{{schema}}].alert_history h
WHERE h.alert_definition_id = @definitionId
ORDER BY h.alert_id";

    public static List<dynamic> findHistoryIdsByDefinitionId(IDbConnection connection, long definitionId) =>
        connection.Query<dynamic>(sql, new { definitionId }).ToList();
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_notice", Schema = "{{schema}}")]
public class AlertNoticeEntity
{
    public long notificationId { get; set; }
    public string notifyState { get; set; } = string.Empty;
    public string uuid { get; set; } = string.Empty;
    public long historyId { get; set; }
    public long targetId { get; set; }
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    private const string sql = @"
SELECT notice.notification_id AS notificationId, notice.notify_state AS notifyState, notice.uuid AS uuid, notice.history_id AS historyId, notice.target_id AS targetId
FROM [{{schema}}].alert_notice notice";

    public static List<AlertNoticeEntity> findAll(IDbConnection connection) =>
        connection.Query<AlertNoticeEntity>(sql, new { }).ToList();
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    private const string sql = @"
SELECT notice.notification_id AS notificationId, notice.notify_state AS notifyState, notice.uuid AS uuid, notice.history_id AS historyId, notice.target_id AS targetId
FROM [{{schema}}].alert_notice notice
WHERE notice.notify_state = @notifyState
ORDER BY notice.notification_id";

    public static List<AlertNoticeEntity> findByState(IDbConnection connection, string notifyState) =>
        connection.Query<AlertNoticeEntity>(sql, new { notifyState }).ToList();
}
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    private const string sql = @"
SELECT notice.notification_id AS notificationId, notice.notify_state AS notifyState, notice.uuid AS uuid, notice.history_id AS historyId, notice.target_id AS targetId
FROM [{{schema}}].alert_notice notice
WHERE notice.uuid = @uuid";

    public static List<AlertNoticeEntity> findByUuid(IDbConnection connection, string uuid) =>
        connection.Query<AlertNoticeEntity>(sql, new { uuid }).ToList();
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    private const string sql = @"
SELECT notice.notification_id AS notificationId, notice.notify_state AS notifyState, notice.uuid AS uuid, notice.history_id AS historyId, notice.target_id AS targetId
FROM [{{schema}}].alert_notice notice
WHERE notice.history_id IN @historyIds";

    public static List<AlertNoticeEntity> findByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds) =>
        connection.Query<AlertNoticeEntity>(sql, new { historyIds }).ToList();
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_target", Schema = "{{schema}}")]
public class AlertTargetEntity
{
    public long targetId { get; set; }
    public string? description { get; set; }
    public string notificationType { get; set; } = string.Empty;
    public string? properties { get; set; }
    public string targetName { get; set; } = string.Empty;
    public short isGlobal { get; set; }
    public short isEnabled { get; set; }
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    private const string sql = @"
SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType, t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal, t.is_enabled AS isEnabled
FROM [{{schema}}].alert_target t";

    public static List<AlertTargetEntity> findAll(IDbConnection connection) =>
        connection.Query<AlertTargetEntity>(sql, new { }).ToList();
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    private const string sql = @"
SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType, t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal, t.is_enabled AS isEnabled
FROM [{{schema}}].alert_target t
WHERE t.is_global = 1";

    public static List<AlertTargetEntity> findAllGlobal(IDbConnection connection) =>
        connection.Query<AlertTargetEntity>(sql, new { }).ToList();
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    private const string sql = @"
SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType, t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal, t.is_enabled AS isEnabled
FROM [{{schema}}].alert_target t
WHERE t.target_name = @targetName";

    public static List<AlertTargetEntity> findByName(IDbConnection connection, string targetName) =>
        connection.Query<AlertTargetEntity>(sql, new { targetName }).ToList();
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    private const string sql = @"
SELECT t.target_id AS targetId, t.description AS description, t.notification_type AS notificationType, t.properties AS properties, t.target_name AS targetName, t.is_global AS isGlobal, t.is_enabled AS isEnabled
FROM [{{schema}}].alert_target t
WHERE t.target_id IN @targetIds";

    public static List<AlertTargetEntity> findByIds(IDbConnection connection, IEnumerable<long> targetIds) =>
        connection.Query<AlertTargetEntity>(sql, new { targetIds }).ToList();
}
```

REPORT:

```json
{
  "model": "Claude, made by Anthropic; the exact version is not stated to me by this interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Dapper 2.1.79 is used with default settings: no type handler, no type map, MatchNamesWithUnderscores false. Every SQL column is therefore aliased to the C# property name it fills.",
    "Entity classes are named as in the input. Each has one public property per column that the input entity maps, with the Java property name kept as the C# member name (for example alertId). Properties are typed from the DDL column types: BIGINT NOT NULL as long, SMALLINT as short, INTEGER as int, VARCHAR and TEXT as string, nullable columns as string?.",
    "The Java field Integer enabled and similar Integer or Short fields are typed by the DDL column (SMALLINT as short), not by the Java field type; Dapper reads the SQL Server value into the property.",
    "Navigation associations (alertHistory, alertDefinition, alertGroups, alertDefinitions, alertTargets, alertTarget, alertNotices, alertGroup) are not properties, because they are not columns and Dapper cannot fill them from one query. The joins they stand for are written in the SQL as INNER JOINs, which is EclipseLink's default for implicit path joins.",
    "The join column target_id of alert_notice has no basic field in the input; it is read by the AlertNoticeEntity mapping as a join column, so it is included as property targetId. The join columns history_id and definition_id of alert_current and alert_definition_id of alert_history are included through their basic mapping fields.",
    "Each entity class carries a Table attribute with Schema set to the placeholder, as required; the TableGenerator table ambari_sequences has no entity and no query in the input, so no class is written for it. The join tables alert_grouping and alert_group_target and the table alert_target_states have no entity either.",
    "Query classes are named EntityName_queryName, because the query name contains a dot and each class must be unique in the namespace. The method name is the query name as written in the input.",
    "The namespace is the Java package org.apache.ambari.server.orm.entities, written as it is in the input.",
    "Parameters keep the names given in the JPQL and are passed in the order they appear in the JPQL. Parameters bound to IN lists are IEnumerable of long or string and are used with Dapper list expansion. Date and timestamp parameters are long because the columns are BIGINT. The parameter inlist of findByService is taken as IEnumerable of string because scope is VARCHAR.",
    "Projection queries (findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId) return List of dynamic, as required for projections; their member is named alertId by the alias.",
    "JPQL implicit joins are translated to INNER JOIN on the foreign key columns, with the join conditions from the database schema. The join to alert_definition for findByDefinitionId and findDisabled uses the foreign key definition_id of alert_current; the join through the history uses alert_definition_id of alert_history.",
    "The ORDER BY clauses of findByState and findHistoryIdsByDefinitionId are kept. Queries without ORDER BY in the input have no ordering in the translation.",
    "The query-results-cache hints on findByName are not reproduced; Dapper reads the current rows from the database on every call. Results of EclipseLink's cache could differ from current rows, which the translation does not model.",
    "The EAGER many-to-many fetches of AlertGroupEntity.alertTargets and AlertTargetEntity.alertGroups are not replicated, since they do not change the rows of the queried entity.",
    "Comparisons with a null parameter value are translated as plain SQL comparisons, so they return no rows, as the JPQL does when run against the database.",
    "The database collation is the same for both implementations, so string comparisons behave the same way; no COLLATE clause is added.",
    "The TEXT columns are read as string; SQL Server reads text values into string properties through SqlClient.",
    "The EclipseLink-specific mapping annotations (@Lob, @PreRemove, @GeneratedValue, unique constraints and TableGenerator) do not change which rows are read and are not translated; no insert, update or delete is translated.",
    "Empty IN lists are passed to Dapper as they are; the behaviour of Dapper for empty lists is left to Dapper.",
    "The query methods take the open IDbConnection as their first parameter and run the SQL with connection.Query, returning a List that is built by ToList from System.Linq, which is an implicit using."
  ]
}
```