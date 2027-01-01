FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_current", Schema = "{{schema}}")]
public class AlertCurrentEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("alert_id")]
    public long AlertId { get; set; }

    [Column("history_id")]
    public long HistoryId { get; set; }

    [Column("definition_id")]
    public long DefinitionId { get; set; }

    [Column("latest_timestamp")]
    public long LatestTimestamp { get; set; }

    [Required]
    [Column("maintenance_state")]
    public string MaintenanceState { get; set; } = string.Empty;

    [Column("original_timestamp")]
    public long OriginalTimestamp { get; set; }

    [Column("latest_text", TypeName = "text")]
    public string? LatestText { get; set; }

    [Column("occurrences")]
    public long Occurrences { get; set; }

    [Required]
    [Column("firmness")]
    public string Firmness { get; set; } = string.Empty;

    [ForeignKey(nameof(HistoryId))]
    public AlertHistoryEntity AlertHistory { get; set; } = null!;

    [ForeignKey(nameof(DefinitionId))]
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_definition", Schema = "{{schema}}")]
public class AlertDefinitionEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("definition_id")]
    public long DefinitionId { get; set; }

    [Required]
    [Column("alert_source", TypeName = "text")]
    public string Source { get; set; } = string.Empty;

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Column("component_name")]
    public string? ComponentName { get; set; }

    [Required]
    [Column("definition_name")]
    public string DefinitionName { get; set; } = string.Empty;

    [Column("label")]
    public string? Label { get; set; }

    [Column("help_url")]
    public string? HelpURL { get; set; }

    [Column("description", TypeName = "text")]
    public string? Description { get; set; }

    [Required]
    [Column("scope")]
    public string Scope { get; set; } = string.Empty;

    [Column("enabled", TypeName = "smallint")]
    public int Enabled { get; set; }

    [Required]
    [Column("hash")]
    public string Hash { get; set; } = string.Empty;

    [Column("schedule_interval")]
    public int ScheduleInterval { get; set; }

    [Required]
    [Column("service_name")]
    public string ServiceName { get; set; } = string.Empty;

    [Required]
    [Column("source_type")]
    public string SourceType { get; set; } = string.Empty;

    [Column("ignore_host", TypeName = "smallint")]
    public int IgnoreHost { get; set; }

    [Column("repeat_tolerance")]
    public int RepeatTolerance { get; set; }

    [Column("repeat_tolerance_enabled")]
    public short RepeatToleranceEnabled { get; set; }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group", Schema = "{{schema}}")]
public class AlertGroupEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("group_id")]
    public long GroupId { get; set; }

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Required]
    [Column("group_name")]
    public string GroupName { get; set; } = string.Empty;

    [Column("is_default", TypeName = "smallint")]
    public int IsDefault { get; set; }

    [Column("service_name")]
    public string? ServiceName { get; set; }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_history", Schema = "{{schema}}")]
public class AlertHistoryEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("alert_id")]
    public long AlertId { get; set; }

    [Column("alert_instance")]
    public string? AlertInstance { get; set; }

    [Column("alert_label")]
    public string? AlertLabel { get; set; }

    [Required]
    [Column("alert_state")]
    public string AlertState { get; set; } = string.Empty;

    [Column("alert_text", TypeName = "text")]
    public string? AlertText { get; set; }

    [Column("alert_timestamp")]
    public long AlertTimestamp { get; set; }

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Column("component_name")]
    public string? ComponentName { get; set; }

    [Column("host_name")]
    public string? HostName { get; set; }

    [Required]
    [Column("service_name")]
    public string ServiceName { get; set; } = string.Empty;

    [Column("alert_definition_id")]
    public long AlertDefinitionId { get; set; }

    [ForeignKey(nameof(AlertDefinitionId))]
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_notice", Schema = "{{schema}}")]
public class AlertNoticeEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("notification_id")]
    public long NotificationId { get; set; }

    [Column("target_id")]
    public long TargetId { get; set; }

    [Column("history_id")]
    public long HistoryId { get; set; }

    [Required]
    [Column("notify_state")]
    public string NotifyState { get; set; } = string.Empty;

    [Required]
    [Column("uuid")]
    public string Uuid { get; set; } = string.Empty;

    [ForeignKey(nameof(HistoryId))]
    public AlertHistoryEntity AlertHistory { get; set; } = null!;

    [ForeignKey(nameof(TargetId))]
    public AlertTargetEntity AlertTarget { get; set; } = null!;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_target", Schema = "{{schema}}")]
public class AlertTargetEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("target_id")]
    public long TargetId { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Required]
    [Column("notification_type")]
    public string NotificationType { get; set; } = string.Empty;

    [Column("properties", TypeName = "text")]
    public string? Properties { get; set; }

    [Required]
    [Column("target_name")]
    public string TargetName { get; set; } = string.Empty;

    [Column("is_global", TypeName = "smallint")]
    public short IsGlobal { get; set; }

    [Column("is_enabled", TypeName = "smallint")]
    public short IsEnabled { get; set; }
}
```

FILE: AlertGroupingEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_grouping", Schema = "{{schema}}")]
[PrimaryKey(nameof(GroupId), nameof(DefinitionId))]
public class AlertGroupingEntity
{
    [Column("group_id")]
    public long GroupId { get; set; }

    [Column("definition_id")]
    public long DefinitionId { get; set; }

    [ForeignKey(nameof(GroupId))]
    public AlertGroupEntity AlertGroup { get; set; } = null!;

    [ForeignKey(nameof(DefinitionId))]
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;
}
```

FILE: AlertGroupTargetEntity.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group_target", Schema = "{{schema}}")]
[PrimaryKey(nameof(GroupId), nameof(TargetId))]
public class AlertGroupTargetEntity
{
    [Column("group_id")]
    public long GroupId { get; set; }

    [Column("target_id")]
    public long TargetId { get; set; }

    [ForeignKey(nameof(GroupId))]
    public AlertGroupEntity AlertGroup { get; set; } = null!;

    [ForeignKey(nameof(TargetId))]
    public AlertTargetEntity AlertTarget { get; set; } = null!;
}
```

FILE: AmbariSequence.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("ambari_sequences", Schema = "{{schema}}")]
public class AmbariSequence
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Required]
    [Column("sequence_name")]
    public string SequenceName { get; set; } = string.Empty;

    [Column("sequence_value")]
    public long SequenceValue { get; set; }
}
```

FILE: AlertCurrentEntityFindAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAll
{
    public static IQueryable<AlertCurrentEntity> FindAll(DbContext ctx)
        => ctx.Set<AlertCurrentEntity>();
}
```

FILE: AlertCurrentEntityFindByCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByCluster
{
    public static IQueryable<AlertCurrentEntity> FindByCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => a.AlertHistory.ClusterId == clusterId);
}
```

FILE: AlertCurrentEntityFindByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionId
{
    public static IQueryable<AlertCurrentEntity> FindByDefinitionId(DbContext ctx, long definitionId)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => a.AlertDefinition.DefinitionId == definitionId);
}
```

FILE: AlertCurrentEntityFindByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByService
{
    public static IQueryable<AlertCurrentEntity> FindByService(DbContext ctx, long clusterId, string serviceName, IEnumerable<string> inlist)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => a.AlertHistory.ClusterId == clusterId
                && a.AlertHistory.ServiceName == serviceName
                && inlist.Contains(a.AlertHistory.AlertDefinition.Scope));
}
```

FILE: AlertCurrentEntityFindByHostAndName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndName
{
    // Relational null semantics are off: a null parameter would match NULL columns,
    // so a null hostName must yield no rows, as "= :hostName" does in JPQL.
    public static IQueryable<AlertCurrentEntity> FindByHostAndName(DbContext ctx, long clusterId, string definitionName, string? hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => hostName != null
                && a.AlertHistory.ClusterId == clusterId
                && a.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && a.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHost
{
    public static IQueryable<AlertCurrentEntity> FindByNameAndNoHost(DbContext ctx, long clusterId, string definitionName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => a.AlertHistory.ClusterId == clusterId
                && a.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && a.AlertHistory.HostName == null);
}
```

FILE: AlertCurrentEntityFindByHostComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponent
{
    // Relational null semantics are off: null parameters must yield no rows, as in JPQL.
    public static IQueryable<AlertCurrentEntity> FindByHostComponent(DbContext ctx, string serviceName, string? componentName, string? hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => componentName != null
                && hostName != null
                && a.AlertHistory.ServiceName == serviceName
                && a.AlertHistory.ComponentName == componentName
                && a.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntityFindByHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHost
{
    // Relational null semantics are off: a null parameter must yield no rows, as in JPQL.
    public static IQueryable<AlertCurrentEntity> FindByHost(DbContext ctx, string? hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => hostName != null
                && a.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntityFindByServiceName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceName
{
    public static IQueryable<AlertCurrentEntity> FindByServiceName(DbContext ctx, string serviceName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => a.AlertHistory.ServiceName == serviceName);
}
```

FILE: AlertCurrentEntityFindDisabled.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabled
{
    public static IQueryable<AlertCurrentEntity> FindDisabled(DbContext ctx)
        => ctx.Set<AlertCurrentEntity>()
            .Where(a => a.AlertDefinition.Enabled == 0);
}
```

FILE: AlertDefinitionEntityFindAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAll
{
    public static IQueryable<AlertDefinitionEntity> FindAll(DbContext ctx)
        => ctx.Set<AlertDefinitionEntity>();
}
```

FILE: AlertDefinitionEntityFindAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInCluster
{
    public static IQueryable<AlertDefinitionEntity> FindAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInCluster
{
    public static IQueryable<AlertDefinitionEntity> FindAllEnabledInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId && ad.Enabled == 1);
}
```

FILE: AlertDefinitionEntityFindByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByName
{
    public static IQueryable<AlertDefinitionEntity> FindByName(DbContext ctx, string definitionName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.DefinitionName == definitionName && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntityFindByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByService
{
    public static IQueryable<AlertDefinitionEntity> FindByService(DbContext ctx, string serviceName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ServiceName == serviceName && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponent
{
    // Relational null semantics are off: a null parameter must yield no rows, as in JPQL.
    public static IQueryable<AlertDefinitionEntity> FindByServiceAndComponent(DbContext ctx, string serviceName, string? componentName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => componentName != null
                && ad.ServiceName == serviceName
                && ad.ComponentName == componentName
                && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntityFindByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIds
{
    public static IQueryable<AlertDefinitionEntity> FindByIds(DbContext ctx, IEnumerable<long> definitionIds)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.DefinitionId));
}
```

FILE: AlertDefinitionEntityFindBySourceType.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceType
{
    public static IQueryable<AlertDefinitionEntity> FindBySourceType(DbContext ctx, long clusterId, string sourceType)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId && ad.SourceType == sourceType);
}
```

FILE: AlertGroupEntityFindAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAll
{
    public static IQueryable<AlertGroupEntity> FindAll(DbContext ctx)
        => ctx.Set<AlertGroupEntity>();
}
```

FILE: AlertGroupEntityFindAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInCluster
{
    public static IQueryable<AlertGroupEntity> FindAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.ClusterId == clusterId);
}
```

FILE: AlertGroupEntityFindByNameInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInCluster
{
    public static IQueryable<AlertGroupEntity> FindByNameInCluster(DbContext ctx, string groupName, long clusterId)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.GroupName == groupName && alertGroup.ClusterId == clusterId);
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroup
{
    // Relational null semantics are off: a null parameter must yield no rows, as in JPQL.
    public static IQueryable<AlertGroupEntity> FindServiceDefaultGroup(DbContext ctx, long clusterId, string? serviceName)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => serviceName != null
                && alertGroup.ClusterId == clusterId
                && alertGroup.ServiceName == serviceName
                && alertGroup.IsDefault == 1);
}
```

FILE: AlertGroupEntityFindByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIds
{
    public static IQueryable<AlertGroupEntity> FindByIds(DbContext ctx, IEnumerable<long> groupIds)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupIds.Contains(alertGroup.GroupId));
}
```

FILE: AlertHistoryEntityFindAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAll
{
    public static IQueryable<AlertHistoryEntity> FindAll(DbContext ctx)
        => ctx.Set<AlertHistoryEntity>();
}
```

FILE: AlertHistoryEntityFindAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInCluster
{
    public static IQueryable<AlertHistoryEntity> FindAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId);
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithState
{
    public static IQueryable<AlertHistoryEntity> FindAllInClusterWithState(DbContext ctx, long clusterId, IEnumerable<string> alertStates)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertStates.Contains(alertHistory.AlertState));
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDates
{
    public static IQueryable<AlertHistoryEntity> FindAllInClusterBetweenDates(DbContext ctx, long clusterId, long startDate, long endDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= startDate
                && alertHistory.AlertTimestamp <= endDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDate
{
    public static IQueryable<AlertHistoryEntity> FindAllInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate);
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDate
{
    public static IQueryable FindAllIdsInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.AlertId);
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDate
{
    public static IQueryable<AlertHistoryEntity> FindAllInClusterAfterDate(DbContext ctx, long clusterId, long afterDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= afterDate);
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionId
{
    public static IQueryable FindHistoryIdsByDefinitionId(DbContext ctx, long definitionId)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.AlertDefinitionId == definitionId)
            .OrderBy(alertHistory => alertHistory.AlertId)
            .Select(alertHistory => alertHistory.AlertId);
}
```

FILE: AlertNoticeEntityFindAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAll
{
    public static IQueryable<AlertNoticeEntity> FindAll(DbContext ctx)
        => ctx.Set<AlertNoticeEntity>();
}
```

FILE: AlertNoticeEntityFindByState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByState
{
    public static IQueryable<AlertNoticeEntity> FindByState(DbContext ctx, string notifyState)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.NotifyState == notifyState)
            .OrderBy(notice => notice.NotificationId);
}
```

FILE: AlertNoticeEntityFindByUuid.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuid
{
    public static IQueryable<AlertNoticeEntity> FindByUuid(DbContext ctx, string uuid)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.Uuid == uuid);
}
```

FILE: AlertNoticeEntityFindByHistoryIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIds
{
    public static IQueryable<AlertNoticeEntity> FindByHistoryIds(DbContext ctx, IEnumerable<long> historyIds)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.HistoryId));
}
```

FILE: AlertTargetEntityFindAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAll
{
    public static IQueryable<AlertTargetEntity> FindAll(DbContext ctx)
        => ctx.Set<AlertTargetEntity>();
}
```

FILE: AlertTargetEntityFindAllGlobal.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobal
{
    public static IQueryable<AlertTargetEntity> FindAllGlobal(DbContext ctx)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.IsGlobal == 1);
}
```

FILE: AlertTargetEntityFindByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByName
{
    public static IQueryable<AlertTargetEntity> FindByName(DbContext ctx, string targetName)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.TargetName == targetName);
}
```

FILE: AlertTargetEntityFindByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIds
{
    public static IQueryable<AlertTargetEntity> FindByIds(DbContext ctx, IEnumerable<long> targetIds)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetIds.Contains(alertTarget.TargetId));
}
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by my interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.apache.ambari.server.orm.entities is used as the C# file-scoped namespace for all entity and query files.",
    "Every Table attribute carries Schema = \"{{schema}}\".",
    "Columns keep the names of the DDL; the Java property names are kept in PascalCase (HelpURL, Uuid, etc.). Java business methods (getters with logic, setters with side effects, equals, hashCode, toString, preRemove, add/remove helpers) are not translated; only the mapped properties are.",
    "Key generation: the EclipseLink TableGenerator (ambari_sequences) is not reproduced. Primary keys are DatabaseGenerated None, so the caller assigns them. Reads are unaffected.",
    "ambari_sequences is mapped to the AmbariSequence entity; alert_target_states has no entity in the input and is not mapped, since it is used by no query and has no primary key in the DDL.",
    "Many-to-many associations (alert_grouping, alert_group_target) cannot name their join table with attributes in EF Core; they are mapped as the join entities AlertGroupingEntity and AlertGroupTargetEntity with composite keys via [PrimaryKey]. The collection navigations of AlertGroupEntity, AlertDefinitionEntity, AlertTargetEntity and the List of AlertNoticeEntity in AlertTargetEntity are not reproduced; no query uses them.",
    "Every Java association with a JoinColumn is mapped as a reference navigation with [ForeignKey] on the scalar foreign key property (HistoryId, DefinitionId, AlertDefinitionId, TargetId), because the input maps the same column twice (once as a scalar, once as a relation). The foreign keys are non-nullable, so the navigations are required and joins are inner joins, as in JPQL path expressions.",
    "alert_current.history_id is UNIQUE in the DDL, but without an inverse navigation it is modelled as a many-to-one reference; this does not change any query result.",
    "Nullability follows the DDL: alert_definition.scope is NOT NULL in the DDL although the Java getter says it may be null, so it is a non-nullable string. Nullable DDL columns are nullable C# types.",
    "Integer fields mapped to SMALLINT are int properties with TypeName smallint; Short fields are short properties (default smallint); Long fields are long (bigint); TEXT columns are string with TypeName text.",
    "VARCHAR columns carry no MaxLength and no varchar TypeName: a varchar parameter could be truncated or code-page converted, while the input's driver binds Java strings as nvarchar. Non-null strings carry [Required].",
    "Null semantics: relational null semantics are off, so a null parameter compared with a nullable column would match NULL rows (EF Core null-compensation), whereas JPQL '= :param' with a null value matches nothing. Queries comparing a nullable column with a parameter that may be null (FindByHostAndName, FindByHostComponent, FindByHost, FindByServiceAndComponent, FindServiceDefaultGroup) guard the parameter with '!= null' so that a null parameter yields no rows. '= null' comparisons written as literal null (FindByNameAndNoHost) translate to IS NULL, as in JPQL.",
    "Parameter types are inferred from the columns: Long ids and timestamps are long; the collection parameters (inlist, definitionIds, groupIds, historyIds, targetIds, alertStates) are IEnumerable and are used with Contains; an empty collection yields no rows in EF Core, whereas JPQL with an empty IN list may fail.",
    "Projection queries (FindAllIdsInClusterBeforeDate, FindHistoryIdsByDefinitionId) return non-generic IQueryable, as the specification names for projections, and the ordering of FindHistoryIdsByDefinitionId is applied before the projection.",
    "The ORDER BY of the named queries are kept (FindByState on NotificationId, FindHistoryIdsByDefinitionId on AlertId).",
    "Not reproduced: EclipseLink query-results-cache hints of findByName (AlertDefinitionEntity), EAGER fetch of AlertGroupEntity.alertTargets and AlertTargetEntity.alertGroups, and cascade settings. These affect caching and fetch behaviour, not the rows returned by the queries.",
    "Each query is a LINQ query with DbContext as the first parameter, built from ctx.Set<TEntity>(); no FromSqlRaw or SqlQueryRaw was needed, so no SqlQuery file is present.",
    "Query class names are the entity name plus the query name (for example AlertCurrentEntityFindAll); the method names are the query names in PascalCase.",
    "The Java parameter names are kept as C# parameter names; the parameter types of the timestamps (startDate, endDate, beforeDate, afterDate) are long, since the entity columns are BIGINT."
  ]
}
```