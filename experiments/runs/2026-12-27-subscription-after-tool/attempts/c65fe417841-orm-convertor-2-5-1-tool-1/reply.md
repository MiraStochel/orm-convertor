FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity
{
    public long alertId { get; set; }

    public long historyId { get; set; }

    public long definitionId { get; set; }

    public long latestTimestamp { get; set; }

    public string? maintenanceState { get; set; } = "OFF";

    public long originalTimestamp { get; set; }

    public string? latestText { get; set; } = null;

    public long occurrences { get; set; }

    public string firmness { get; set; } = "HARD";

    public AlertHistoryEntity alertHistory { get; set; }

    public AlertDefinitionEntity alertDefinition { get; set; }

}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertDefinitionEntity
{
    public long definitionId { get; set; }

    public string source { get; set; }

    public long clusterId { get; set; }

    public string? componentName { get; set; }

    public string definitionName { get; set; }

    public string? label { get; set; }

    public string? helpURL { get; set; }

    public string? description { get; set; }

    public string? scope { get; set; }

    public int enabled { get; set; }

    public string hash { get; set; }

    public int scheduleInterval { get; set; }

    public string serviceName { get; set; }

    public string sourceType { get; set; }

    public int ignoreHost { get; set; }

    public int repeatTolerance { get; set; }

    public short repeatToleranceEnabled { get; set; }

    public HashSet<alert_grouping>? alertGroups { get; set; }

}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertGroupEntity
{
    public long groupId { get; set; }

    public long clusterId { get; set; }

    public string groupName { get; set; }

    public int isDefault { get; set; }

    public string? serviceName { get; set; }

    public HashSet<alert_grouping>? alertDefinitions { get; set; }

    public HashSet<alert_group_target>? alertTargets { get; set; }

}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity
{
    public long alertId { get; set; }

    public string? alertInstance { get; set; }

    public string? alertLabel { get; set; }

    public string alertState { get; set; }

    public string? alertText { get; set; }

    public long alertTimestamp { get; set; }

    public long clusterId { get; set; }

    public string? componentName { get; set; }

    public string? hostName { get; set; }

    public string serviceName { get; set; }

    public AlertDefinitionEntity alertDefinition { get; set; }

    public long alertDefinitionId { get; set; }

}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity
{
    public long notificationId { get; set; }

    public string notifyState { get; set; }

    public string uuid { get; set; }

    public AlertHistoryEntity alertHistory { get; set; }

    public long historyId { get; set; }

    public AlertTargetEntity alertTarget { get; set; }

}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class AlertTargetEntity
{
    public long targetId { get; set; }

    public string? description { get; set; }

    public string notificationType { get; set; }

    public string? properties { get; set; }

    public string targetName { get; set; }

    public short isGlobal { get; set; }

    public short isEnabled { get; set; }

    public HashSet<alert_group_target>? alertGroups { get; set; }

    public List<AlertNoticeEntity>? alertNotices { get; set; }

}
```

FILE: alert_grouping.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class alert_grouping
{
    public long definition_id { get; set; }

    public long group_id { get; set; }

    public AlertDefinitionEntity AlertDefinitionEntity { get; set; }

    public AlertGroupEntity AlertGroupEntity { get; set; }

}
```

FILE: alert_group_target.cs | CSharpEntity
```csharp
namespace org.apache.ambari.server.orm.entities;

public class alert_group_target
{
    public long group_id { get; set; }

    public long target_id { get; set; }

    public AlertGroupEntity AlertGroupEntity { get; set; }

    public AlertTargetEntity AlertTargetEntity { get; set; }

}
```

FILE: AlertCurrentEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAllQuery
{
public static List<AlertCurrentEntity> AlertCurrentEntityFindAll(IDbConnection connection)
{
    return connection.Query<AlertCurrentEntity>(
        """
        SELECT *
        FROM alert_current AS alert
        """).ToList();
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT *
FROM alert_current AS alert
```

FILE: AlertCurrentEntityFindByClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByClusterQuery
{
public static List<AlertCurrentEntity> AlertCurrentEntityFindByCluster(IDbConnection connection, long clusterId)
{
    return connection.Query<AlertCurrentEntity>(
        """
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
        WHERE alert_alertHistory.cluster_id = @clusterId
        """, new { clusterId }).ToList();
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT alert.*
FROM alert_current AS alert
INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
WHERE alert_alertHistory.cluster_id = @clusterId
```

FILE: AlertCurrentEntityFindByDefinitionIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionIdQuery
{
public static List<AlertCurrentEntity> AlertCurrentEntityFindByDefinitionId(IDbConnection connection, long definitionId)
{
    return connection.Query<AlertCurrentEntity>(
        """
        SELECT *
        FROM alert_current AS alert
        WHERE alert.definition_id = @definitionId
        """, new { definitionId }).ToList();
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT *
FROM alert_current AS alert
WHERE alert.definition_id = @definitionId
```

FILE: AlertCurrentEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceQuery
{
public static List<AlertCurrentEntity> AlertCurrentEntityFindByService(IDbConnection connection, long clusterId, string serviceName, IEnumerable<string> inlist)
{
    return connection.Query<AlertCurrentEntity>(
        """
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
        INNER JOIN alert_definition alert_alertHistory_alertDefinition ON alert_alertHistory.alert_definition_id = alert_alertHistory_alertDefinition.definition_id
        WHERE alert_alertHistory.cluster_id = @clusterId AND alert_alertHistory.service_name = @serviceName AND alert_alertHistory_alertDefinition.scope IN @inlist
        """, new { clusterId, serviceName, inlist }).ToList();
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT alert.*
FROM alert_current AS alert
INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
INNER JOIN alert_definition alert_alertHistory_alertDefinition ON alert_alertHistory.alert_definition_id = alert_alertHistory_alertDefinition.definition_id
WHERE alert_alertHistory.cluster_id = @clusterId AND alert_alertHistory.service_name = @serviceName AND alert_alertHistory_alertDefinition.scope IN @inlist
```

FILE: AlertCurrentEntityFindByHostAndNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndNameQuery
{
public static List<AlertCurrentEntity> AlertCurrentEntityFindByHostAndName(IDbConnection connection, long clusterId, string definitionName, string hostName)
{
    return connection.Query<AlertCurrentEntity>(
        """
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
        INNER JOIN alert_definition alert_alertHistory_alertDefinition ON alert_alertHistory.alert_definition_id = alert_alertHistory_alertDefinition.definition_id
        WHERE alert_alertHistory.cluster_id = @clusterId AND alert_alertHistory_alertDefinition.definition_name = @definitionName AND alert_alertHistory.host_name = @hostName
        """, new { clusterId, definitionName, hostName }).ToList();
}
}
```

FILE: SqlQuery5.sql | SqlQuery
```sql
SELECT alert.*
FROM alert_current AS alert
INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
INNER JOIN alert_definition alert_alertHistory_alertDefinition ON alert_alertHistory.alert_definition_id = alert_alertHistory_alertDefinition.definition_id
WHERE alert_alertHistory.cluster_id = @clusterId AND alert_alertHistory_alertDefinition.definition_name = @definitionName AND alert_alertHistory.host_name = @hostName
```

FILE: AlertCurrentEntityFindByNameAndNoHostQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHostQuery
{
public static List<AlertCurrentEntity> AlertCurrentEntityFindByNameAndNoHost(IDbConnection connection, long clusterId, string definitionName)
{
    return connection.Query<AlertCurrentEntity>(
        """
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
        INNER JOIN alert_definition alert_alertHistory_alertDefinition ON alert_alertHistory.alert_definition_id = alert_alertHistory_alertDefinition.definition_id
        WHERE alert_alertHistory.cluster_id = @clusterId AND alert_alertHistory_alertDefinition.definition_name = @definitionName AND alert_alertHistory.host_name IS NULL
        """, new { clusterId, definitionName }).ToList();
}
}
```

FILE: SqlQuery6.sql | SqlQuery
```sql
SELECT alert.*
FROM alert_current AS alert
INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
INNER JOIN alert_definition alert_alertHistory_alertDefinition ON alert_alertHistory.alert_definition_id = alert_alertHistory_alertDefinition.definition_id
WHERE alert_alertHistory.cluster_id = @clusterId AND alert_alertHistory_alertDefinition.definition_name = @definitionName AND alert_alertHistory.host_name IS NULL
```

FILE: AlertCurrentEntityFindByHostComponentQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponentQuery
{
public static List<AlertCurrentEntity> AlertCurrentEntityFindByHostComponent(IDbConnection connection, string serviceName, string componentName, string hostName)
{
    return connection.Query<AlertCurrentEntity>(
        """
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
        WHERE alert_alertHistory.service_name = @serviceName AND alert_alertHistory.component_name = @componentName AND alert_alertHistory.host_name = @hostName
        """, new { serviceName, componentName, hostName }).ToList();
}
}
```

FILE: SqlQuery7.sql | SqlQuery
```sql
SELECT alert.*
FROM alert_current AS alert
INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
WHERE alert_alertHistory.service_name = @serviceName AND alert_alertHistory.component_name = @componentName AND alert_alertHistory.host_name = @hostName
```

FILE: AlertCurrentEntityFindByHostQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostQuery
{
public static List<AlertCurrentEntity> AlertCurrentEntityFindByHost(IDbConnection connection, string hostName)
{
    return connection.Query<AlertCurrentEntity>(
        """
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
        WHERE alert_alertHistory.host_name = @hostName
        """, new { hostName }).ToList();
}
}
```

FILE: SqlQuery8.sql | SqlQuery
```sql
SELECT alert.*
FROM alert_current AS alert
INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
WHERE alert_alertHistory.host_name = @hostName
```

FILE: AlertCurrentEntityFindByServiceNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceNameQuery
{
public static List<AlertCurrentEntity> AlertCurrentEntityFindByServiceName(IDbConnection connection, string serviceName)
{
    return connection.Query<AlertCurrentEntity>(
        """
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
        WHERE alert_alertHistory.service_name = @serviceName
        """, new { serviceName }).ToList();
}
}
```

FILE: SqlQuery9.sql | SqlQuery
```sql
SELECT alert.*
FROM alert_current AS alert
INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
WHERE alert_alertHistory.service_name = @serviceName
```

FILE: AlertCurrentEntityFindDisabledQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabledQuery
{
public static List<AlertCurrentEntity> AlertCurrentEntityFindDisabled(IDbConnection connection)
{
    return connection.Query<AlertCurrentEntity>(
        """
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_definition alert_alertDefinition ON alert.definition_id = alert_alertDefinition.definition_id
        WHERE alert_alertDefinition.enabled = 0
        """).ToList();
}
}
```

FILE: SqlQuery10.sql | SqlQuery
```sql
SELECT alert.*
FROM alert_current AS alert
INNER JOIN alert_definition alert_alertDefinition ON alert.definition_id = alert_alertDefinition.definition_id
WHERE alert_alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllQuery
{
public static List<AlertDefinitionEntity> AlertDefinitionEntityFindAll(IDbConnection connection)
{
    return connection.Query<AlertDefinitionEntity>(
        """
        SELECT *
        FROM alert_definition AS ad
        """).ToList();
}
}
```

FILE: SqlQuery11.sql | SqlQuery
```sql
SELECT *
FROM alert_definition AS ad
```

FILE: AlertDefinitionEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInClusterQuery
{
public static List<AlertDefinitionEntity> AlertDefinitionEntityFindAllInCluster(IDbConnection connection, long clusterId)
{
    return connection.Query<AlertDefinitionEntity>(
        """
        SELECT *
        FROM alert_definition AS ad
        WHERE ad.cluster_id = @clusterId
        """, new { clusterId }).ToList();
}
}
```

FILE: SqlQuery12.sql | SqlQuery
```sql
SELECT *
FROM alert_definition AS ad
WHERE ad.cluster_id = @clusterId
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInClusterQuery
{
public static List<AlertDefinitionEntity> AlertDefinitionEntityFindAllEnabledInCluster(IDbConnection connection, long clusterId)
{
    return connection.Query<AlertDefinitionEntity>(
        """
        SELECT *
        FROM alert_definition AS ad
        WHERE ad.cluster_id = @clusterId AND ad.enabled = 1
        """, new { clusterId }).ToList();
}
}
```

FILE: SqlQuery13.sql | SqlQuery
```sql
SELECT *
FROM alert_definition AS ad
WHERE ad.cluster_id = @clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntityFindByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByNameQuery
{
public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByName(IDbConnection connection, string definitionName, long clusterId)
{
    return connection.Query<AlertDefinitionEntity>(
        """
        SELECT *
        FROM alert_definition AS ad
        WHERE ad.definition_name = @definitionName AND ad.cluster_id = @clusterId
        """, new { definitionName, clusterId }).ToList();
}
}
```

FILE: SqlQuery14.sql | SqlQuery
```sql
SELECT *
FROM alert_definition AS ad
WHERE ad.definition_name = @definitionName AND ad.cluster_id = @clusterId
```

FILE: AlertDefinitionEntityFindByServiceQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceQuery
{
public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByService(IDbConnection connection, string serviceName, long clusterId)
{
    return connection.Query<AlertDefinitionEntity>(
        """
        SELECT *
        FROM alert_definition AS ad
        WHERE ad.service_name = @serviceName AND ad.cluster_id = @clusterId
        """, new { serviceName, clusterId }).ToList();
}
}
```

FILE: SqlQuery15.sql | SqlQuery
```sql
SELECT *
FROM alert_definition AS ad
WHERE ad.service_name = @serviceName AND ad.cluster_id = @clusterId
```

FILE: AlertDefinitionEntityFindByServiceAndComponentQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponentQuery
{
public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByServiceAndComponent(IDbConnection connection, string serviceName, string componentName, long clusterId)
{
    return connection.Query<AlertDefinitionEntity>(
        """
        SELECT *
        FROM alert_definition AS ad
        WHERE ad.service_name = @serviceName AND ad.component_name = @componentName AND ad.cluster_id = @clusterId
        """, new { serviceName, componentName, clusterId }).ToList();
}
}
```

FILE: SqlQuery16.sql | SqlQuery
```sql
SELECT *
FROM alert_definition AS ad
WHERE ad.service_name = @serviceName AND ad.component_name = @componentName AND ad.cluster_id = @clusterId
```

FILE: AlertDefinitionEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIdsQuery
{
public static List<AlertDefinitionEntity> AlertDefinitionEntityFindByIds(IDbConnection connection, IEnumerable<long> definitionIds)
{
    return connection.Query<AlertDefinitionEntity>(
        """
        SELECT *
        FROM alert_definition AS ad
        WHERE ad.definition_id IN @definitionIds
        """, new { definitionIds }).ToList();
}
}
```

FILE: SqlQuery17.sql | SqlQuery
```sql
SELECT *
FROM alert_definition AS ad
WHERE ad.definition_id IN @definitionIds
```

FILE: AlertDefinitionEntityFindBySourceTypeQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceTypeQuery
{
public static List<AlertDefinitionEntity> AlertDefinitionEntityFindBySourceType(IDbConnection connection, long clusterId, string sourceType)
{
    return connection.Query<AlertDefinitionEntity>(
        """
        SELECT *
        FROM alert_definition AS ad
        WHERE ad.cluster_id = @clusterId AND ad.source_type = @sourceType
        """, new { clusterId, sourceType }).ToList();
}
}
```

FILE: SqlQuery18.sql | SqlQuery
```sql
SELECT *
FROM alert_definition AS ad
WHERE ad.cluster_id = @clusterId AND ad.source_type = @sourceType
```

FILE: AlertGroupEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllQuery
{
public static List<AlertGroupEntity> AlertGroupEntityFindAll(IDbConnection connection)
{
    return connection.Query<AlertGroupEntity>(
        """
        SELECT *
        FROM alert_group AS alertGroup
        """).ToList();
}
}
```

FILE: SqlQuery19.sql | SqlQuery
```sql
SELECT *
FROM alert_group AS alertGroup
```

FILE: AlertGroupEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInClusterQuery
{
public static List<AlertGroupEntity> AlertGroupEntityFindAllInCluster(IDbConnection connection, long clusterId)
{
    return connection.Query<AlertGroupEntity>(
        """
        SELECT *
        FROM alert_group AS alertGroup
        WHERE alertGroup.cluster_id = @clusterId
        """, new { clusterId }).ToList();
}
}
```

FILE: SqlQuery20.sql | SqlQuery
```sql
SELECT *
FROM alert_group AS alertGroup
WHERE alertGroup.cluster_id = @clusterId
```

FILE: AlertGroupEntityFindByNameInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInClusterQuery
{
public static List<AlertGroupEntity> AlertGroupEntityFindByNameInCluster(IDbConnection connection, string groupName, long clusterId)
{
    return connection.Query<AlertGroupEntity>(
        """
        SELECT *
        FROM alert_group AS alertGroup
        WHERE alertGroup.group_name = @groupName AND alertGroup.cluster_id = @clusterId
        """, new { groupName, clusterId }).ToList();
}
}
```

FILE: SqlQuery21.sql | SqlQuery
```sql
SELECT *
FROM alert_group AS alertGroup
WHERE alertGroup.group_name = @groupName AND alertGroup.cluster_id = @clusterId
```

FILE: AlertGroupEntityFindServiceDefaultGroupQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroupQuery
{
public static List<AlertGroupEntity> AlertGroupEntityFindServiceDefaultGroup(IDbConnection connection, long clusterId, string serviceName)
{
    return connection.Query<AlertGroupEntity>(
        """
        SELECT *
        FROM alert_group AS alertGroup
        WHERE alertGroup.cluster_id = @clusterId AND alertGroup.service_name = @serviceName AND alertGroup.is_default = 1
        """, new { clusterId, serviceName }).ToList();
}
}
```

FILE: SqlQuery22.sql | SqlQuery
```sql
SELECT *
FROM alert_group AS alertGroup
WHERE alertGroup.cluster_id = @clusterId AND alertGroup.service_name = @serviceName AND alertGroup.is_default = 1
```

FILE: AlertGroupEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIdsQuery
{
public static List<AlertGroupEntity> AlertGroupEntityFindByIds(IDbConnection connection, IEnumerable<long> groupIds)
{
    return connection.Query<AlertGroupEntity>(
        """
        SELECT *
        FROM alert_group AS alertGroup
        WHERE alertGroup.group_id IN @groupIds
        """, new { groupIds }).ToList();
}
}
```

FILE: SqlQuery23.sql | SqlQuery
```sql
SELECT *
FROM alert_group AS alertGroup
WHERE alertGroup.group_id IN @groupIds
```

FILE: AlertHistoryEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllQuery
{
public static List<AlertHistoryEntity> AlertHistoryEntityFindAll(IDbConnection connection)
{
    return connection.Query<AlertHistoryEntity>(
        """
        SELECT *
        FROM alert_history AS alertHistory
        """).ToList();
}
}
```

FILE: SqlQuery24.sql | SqlQuery
```sql
SELECT *
FROM alert_history AS alertHistory
```

FILE: AlertHistoryEntityFindAllInClusterQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterQuery
{
public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInCluster(IDbConnection connection, long clusterId)
{
    return connection.Query<AlertHistoryEntity>(
        """
        SELECT *
        FROM alert_history AS alertHistory
        WHERE alertHistory.cluster_id = @clusterId
        """, new { clusterId }).ToList();
}
}
```

FILE: SqlQuery25.sql | SqlQuery
```sql
SELECT *
FROM alert_history AS alertHistory
WHERE alertHistory.cluster_id = @clusterId
```

FILE: AlertHistoryEntityFindAllInClusterWithStateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithStateQuery
{
public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterWithState(IDbConnection connection, long clusterId, IEnumerable<string> alertStates)
{
    return connection.Query<AlertHistoryEntity>(
        """
        SELECT *
        FROM alert_history AS alertHistory
        WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_state IN @alertStates
        """, new { clusterId, alertStates }).ToList();
}
}
```

FILE: SqlQuery26.sql | SqlQuery
```sql
SELECT *
FROM alert_history AS alertHistory
WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_state IN @alertStates
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDatesQuery
{
public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterBetweenDates(IDbConnection connection, long clusterId, long startDate, long endDate)
{
    return connection.Query<AlertHistoryEntity>(
        """
        SELECT *
        FROM alert_history AS alertHistory
        WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_timestamp >= @startDate AND alertHistory.alert_timestamp <= @endDate
        """, new { clusterId, startDate, endDate }).ToList();
}
}
```

FILE: SqlQuery27.sql | SqlQuery
```sql
SELECT *
FROM alert_history AS alertHistory
WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_timestamp >= @startDate AND alertHistory.alert_timestamp <= @endDate
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDateQuery
{
public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
{
    return connection.Query<AlertHistoryEntity>(
        """
        SELECT *
        FROM alert_history AS alertHistory
        WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_timestamp <= @beforeDate
        """, new { clusterId, beforeDate }).ToList();
}
}
```

FILE: SqlQuery28.sql | SqlQuery
```sql
SELECT *
FROM alert_history AS alertHistory
WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_timestamp <= @beforeDate
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDateQuery
{
public static List<dynamic> AlertHistoryEntityFindAllIdsInClusterBeforeDate(IDbConnection connection, long clusterId, long beforeDate)
{
    return connection.Query(
        """
        SELECT alertHistory.alert_id
        FROM alert_history AS alertHistory
        WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_timestamp <= @beforeDate
        """, new { clusterId, beforeDate }).ToList();
}
}
```

FILE: SqlQuery29.sql | SqlQuery
```sql
SELECT alertHistory.alert_id
FROM alert_history AS alertHistory
WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_timestamp <= @beforeDate
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDateQuery
{
public static List<AlertHistoryEntity> AlertHistoryEntityFindAllInClusterAfterDate(IDbConnection connection, long clusterId, long afterDate)
{
    return connection.Query<AlertHistoryEntity>(
        """
        SELECT *
        FROM alert_history AS alertHistory
        WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_timestamp >= @afterDate
        """, new { clusterId, afterDate }).ToList();
}
}
```

FILE: SqlQuery30.sql | SqlQuery
```sql
SELECT *
FROM alert_history AS alertHistory
WHERE alertHistory.cluster_id = @clusterId AND alertHistory.alert_timestamp >= @afterDate
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionIdQuery
{
public static List<dynamic> AlertHistoryEntityFindHistoryIdsByDefinitionId(IDbConnection connection, long definitionId)
{
    return connection.Query(
        """
        SELECT alertHistory.alert_id
        FROM alert_history AS alertHistory
        WHERE alertHistory.alert_definition_id = @definitionId
        ORDER BY alertHistory.alert_id ASC
        """, new { definitionId }).ToList();
}
}
```

FILE: SqlQuery31.sql | SqlQuery
```sql
SELECT alertHistory.alert_id
FROM alert_history AS alertHistory
WHERE alertHistory.alert_definition_id = @definitionId
ORDER BY alertHistory.alert_id ASC
```

FILE: AlertNoticeEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAllQuery
{
public static List<AlertNoticeEntity> AlertNoticeEntityFindAll(IDbConnection connection)
{
    return connection.Query<AlertNoticeEntity>(
        """
        SELECT *
        FROM alert_notice AS notice
        """).ToList();
}
}
```

FILE: SqlQuery32.sql | SqlQuery
```sql
SELECT *
FROM alert_notice AS notice
```

FILE: AlertNoticeEntityFindByStateQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByStateQuery
{
public static List<AlertNoticeEntity> AlertNoticeEntityFindByState(IDbConnection connection, string notifyState)
{
    return connection.Query<AlertNoticeEntity>(
        """
        SELECT *
        FROM alert_notice AS notice
        WHERE notice.notify_state = @notifyState
        ORDER BY notice.notification_id ASC
        """, new { notifyState }).ToList();
}
}
```

FILE: SqlQuery33.sql | SqlQuery
```sql
SELECT *
FROM alert_notice AS notice
WHERE notice.notify_state = @notifyState
ORDER BY notice.notification_id ASC
```

FILE: AlertNoticeEntityFindByUuidQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuidQuery
{
public static List<AlertNoticeEntity> AlertNoticeEntityFindByUuid(IDbConnection connection, string uuid)
{
    return connection.Query<AlertNoticeEntity>(
        """
        SELECT *
        FROM alert_notice AS notice
        WHERE notice.uuid = @uuid
        """, new { uuid }).ToList();
}
}
```

FILE: SqlQuery34.sql | SqlQuery
```sql
SELECT *
FROM alert_notice AS notice
WHERE notice.uuid = @uuid
```

FILE: AlertNoticeEntityFindByHistoryIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIdsQuery
{
public static List<AlertNoticeEntity> AlertNoticeEntityFindByHistoryIds(IDbConnection connection, IEnumerable<long> historyIds)
{
    return connection.Query<AlertNoticeEntity>(
        """
        SELECT *
        FROM alert_notice AS notice
        WHERE notice.history_id IN @historyIds
        """, new { historyIds }).ToList();
}
}
```

FILE: SqlQuery35.sql | SqlQuery
```sql
SELECT *
FROM alert_notice AS notice
WHERE notice.history_id IN @historyIds
```

FILE: AlertTargetEntityFindAllQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllQuery
{
public static List<AlertTargetEntity> AlertTargetEntityFindAll(IDbConnection connection)
{
    return connection.Query<AlertTargetEntity>(
        """
        SELECT *
        FROM alert_target AS alertTarget
        """).ToList();
}
}
```

FILE: SqlQuery36.sql | SqlQuery
```sql
SELECT *
FROM alert_target AS alertTarget
```

FILE: AlertTargetEntityFindAllGlobalQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobalQuery
{
public static List<AlertTargetEntity> AlertTargetEntityFindAllGlobal(IDbConnection connection)
{
    return connection.Query<AlertTargetEntity>(
        """
        SELECT *
        FROM alert_target AS alertTarget
        WHERE alertTarget.is_global = 1
        """).ToList();
}
}
```

FILE: SqlQuery37.sql | SqlQuery
```sql
SELECT *
FROM alert_target AS alertTarget
WHERE alertTarget.is_global = 1
```

FILE: AlertTargetEntityFindByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByNameQuery
{
public static List<AlertTargetEntity> AlertTargetEntityFindByName(IDbConnection connection, string targetName)
{
    return connection.Query<AlertTargetEntity>(
        """
        SELECT *
        FROM alert_target AS alertTarget
        WHERE alertTarget.target_name = @targetName
        """, new { targetName }).ToList();
}
}
```

FILE: SqlQuery38.sql | SqlQuery
```sql
SELECT *
FROM alert_target AS alertTarget
WHERE alertTarget.target_name = @targetName
```

FILE: AlertTargetEntityFindByIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using Dapper;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIdsQuery
{
public static List<AlertTargetEntity> AlertTargetEntityFindByIds(IDbConnection connection, IEnumerable<long> targetIds)
{
    return connection.Query<AlertTargetEntity>(
        """
        SELECT *
        FROM alert_target AS alertTarget
        WHERE alertTarget.target_id IN @targetIds
        """, new { targetIds }).ToList();
}
}
```

FILE: SqlQuery39.sql | SqlQuery
```sql
SELECT *
FROM alert_target AS alertTarget
WHERE alertTarget.target_id IN @targetIds
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Unused"
  ],
  "assumptions": [
    "Loss (AlertCurrentEntity.occurrences, unit AlertCurrentEntity.java, artifact JavaEntity): The initializer 'Long.valueOf(1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertCurrentEntity.alertId, unit AlertCurrentEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertCurrentEntity.latestText, unit AlertCurrentEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertCurrentEntity.alertHistory, unit AlertCurrentEntity.java, artifact JavaEntity): The annotation OneToOne(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertDefinitionEntity.enabled, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.ignoreHost, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.repeatTolerance, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.repeatToleranceEnabled, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Short.valueOf((short) 0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.definitionId, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertDefinitionEntity.source, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertDefinitionEntity.description, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertDefinitionEntity.alertGroups, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertGroupEntity.isDefault, unit AlertGroupEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertGroupEntity.groupId, unit AlertGroupEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertGroupEntity.alertDefinitions, unit AlertGroupEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertGroupEntity.alertTargets, unit AlertGroupEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertHistoryEntity.alertId, unit AlertHistoryEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertHistoryEntity.alertText, unit AlertHistoryEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertNoticeEntity.notificationId, unit AlertNoticeEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertNoticeEntity.alertTarget, unit AlertNoticeEntity.java, artifact JavaEntity): The annotation ManyToOne(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertTargetEntity.isGlobal, unit AlertTargetEntity.java, artifact JavaEntity): The initializer 'Short.valueOf((short) 0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertTargetEntity.isEnabled, unit AlertTargetEntity.java, artifact JavaEntity): The initializer 'Short.valueOf((short) 1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertTargetEntity.targetId, unit AlertTargetEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertTargetEntity.properties, unit AlertTargetEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertTargetEntity.alertGroups, unit AlertTargetEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertTargetEntity.alertNotices, unit AlertTargetEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Convention (alert_grouping): The many-to-many between 'AlertDefinitionEntity' and 'AlertGroupEntity' is generated as the explicit junction entity 'alert_grouping' with two many-to-one relations, and both collections now hold it (decision 005). The class name derives from the table 'alert_grouping', which is the tool's convention, not a fact of the source.",
    "Convention (alert_group_target): The many-to-many between 'AlertGroupEntity' and 'AlertTargetEntity' is generated as the explicit junction entity 'alert_group_target' with two many-to-one relations, and both collections now hold it (decision 005). The class name derives from the table 'alert_group_target', which is the tool's convention, not a fact of the source.",
    "Loss (AlertCurrentEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.alertId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.historyId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.definitionId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.latestTimestamp): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.maintenanceState): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.originalTimestamp): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.latestText): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.occurrences): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.firmness): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.historyId): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.definitionId): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.maintenanceState): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.alertId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.historyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.definitionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.latestTimestamp): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.originalTimestamp): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.occurrences): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.firmness): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.alertHistory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.alertDefinition): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.alertId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.alertHistory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.alertDefinition): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.definitionId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.source): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.clusterId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.componentName): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.definitionName): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.label): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.helpURL): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.description): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.scope): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.scheduleInterval): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.serviceName): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.sourceType): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.ignoreHost): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.repeatTolerance): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.repeatToleranceEnabled): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.source): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.componentName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.definitionName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.label): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.helpURL): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.description): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.scope): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.hash): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.serviceName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.sourceType): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.definitionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.source): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.clusterId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.definitionName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.label): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.helpURL): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.description): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.enabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.hash): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.scheduleInterval): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.serviceName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.sourceType): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.ignoreHost): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.repeatTolerance): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.repeatToleranceEnabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.definitionId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.groupId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.clusterId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.groupName): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.isDefault): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.serviceName): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.groupName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.serviceName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.groupId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.clusterId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.groupName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.isDefault): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.serviceName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.groupId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.alertDefinitions): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.alertTargets): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertInstance): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertLabel): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertState): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertText): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertTimestamp): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.clusterId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.componentName): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.hostName): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.serviceName): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertDefinitionId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertInstance): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertLabel): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertState): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.componentName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.hostName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.serviceName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertDefinitionId): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertState): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertTimestamp): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.clusterId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.serviceName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertDefinition): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertDefinitionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertDefinition): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.notificationId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.notifyState): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.historyId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.notifyState): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.uuid): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.historyId): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.notificationId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.notifyState): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.uuid): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.alertHistory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.historyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.alertTarget): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.notificationId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.alertHistory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.alertTarget): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.uuid): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.targetId): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.notificationType): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.targetName): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.isGlobal): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.isEnabled): The source states ColumnName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.description): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.notificationType): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.properties): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.targetName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.isGlobal): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.isEnabled): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.targetId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.notificationType): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.targetName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.isGlobal): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.isEnabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.targetId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.targetName): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_grouping): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_grouping.definition_id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_grouping.group_id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_grouping): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_grouping.definition_id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_grouping.group_id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_grouping.AlertDefinitionEntity): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_grouping.AlertGroupEntity): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target.group_id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target.target_id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target): The source states PrimaryKey and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target.group_id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target.target_id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target.AlertGroupEntity): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target.AlertTargetEntity): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache.ignore-null\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache.size\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Convention (query AlertHistoryEntity.findAllInClusterBetweenDates, unit AlertHistoryEntity.java, artifact JpqlQuery): A between predicate was rewritten as a pair of comparisons (rule Q14)."
  ]
}
```
