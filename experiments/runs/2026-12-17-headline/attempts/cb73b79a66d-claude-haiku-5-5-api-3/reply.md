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
    public long alertId { get; set; }

    [Column("history_id")]
    public long historyId { get; set; }

    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    [Column("definition_id")]
    public long definitionId { get; set; }

    [ForeignKey(nameof(definitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;

    [Column("latest_timestamp")]
    public long latestTimestamp { get; set; }

    // Excerpt note: rewritten as String (EnumType.STRING column), see the excerpt.
    [Column("maintenance_state")]
    [MaxLength(255)]
    public string? maintenanceState { get; set; } = "OFF";

    [Column("original_timestamp")]
    public long originalTimestamp { get; set; }

    [Column("latest_text")]
    public string? latestText { get; set; }

    [Column("occurrences")]
    public long occurrences { get; set; } = 1;

    // Excerpt note: rewritten as String (EnumType.STRING column), see the excerpt.
    [Column("firmness")]
    [Required]
    public string firmness { get; set; } = "HARD";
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
    public long definitionId { get; set; }

    [Column("alert_source")]
    [Required]
    public string source { get; set; } = string.Empty;

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Column("component_name")]
    [MaxLength(255)]
    public string? componentName { get; set; }

    [Column("definition_name")]
    [Required]
    [MaxLength(255)]
    public string definitionName { get; set; } = string.Empty;

    [Column("label")]
    [MaxLength(255)]
    public string? label { get; set; }

    [Column("help_url")]
    [MaxLength(512)]
    public string? helpURL { get; set; }

    [Column("description")]
    public string? description { get; set; }

    // Excerpt note: rewritten as String (EnumType.STRING column), see the excerpt.
    [Column("scope")]
    [MaxLength(255)]
    public string? scope { get; set; }

    [Column("enabled")]
    public int enabled { get; set; } = 1;

    [Column("hash")]
    [Required]
    [MaxLength(64)]
    public string hash { get; set; } = string.Empty;

    [Column("schedule_interval")]
    public int scheduleInterval { get; set; }

    [Column("service_name")]
    [Required]
    [MaxLength(255)]
    public string serviceName { get; set; } = string.Empty;

    // Excerpt note: rewritten as String (EnumType.STRING column), see the excerpt.
    [Column("source_type")]
    [Required]
    [MaxLength(255)]
    public string sourceType { get; set; } = string.Empty;

    [Column("ignore_host")]
    public int ignoreHost { get; set; } = 0;

    [Column("repeat_tolerance")]
    public int repeatTolerance { get; set; } = 1;

    [Column("repeat_tolerance_enabled")]
    public short repeatToleranceEnabled { get; set; } = 0;

    // The many-to-many association alertGroups (join table alert_grouping) is mapped by the
    // join entity AlertGroupingEntity; it is not a navigation here (see the report).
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
    public long groupId { get; set; }

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Column("group_name")]
    [Required]
    [MaxLength(255)]
    public string groupName { get; set; } = string.Empty;

    [Column("is_default")]
    public int isDefault { get; set; } = 0;

    [Column("service_name")]
    [MaxLength(255)]
    public string? serviceName { get; set; }

    // The many-to-many associations alertDefinitions (join table alert_grouping) and
    // alertTargets (join table alert_group_target) are mapped by the join entities
    // AlertGroupingEntity and AlertGroupTargetEntity; they are not navigations here.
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
    public long alertId { get; set; }

    [Column("alert_instance")]
    [MaxLength(255)]
    public string? alertInstance { get; set; }

    [Column("alert_label")]
    [MaxLength(1024)]
    public string? alertLabel { get; set; }

    // Excerpt note: rewritten as String (EnumType.STRING column), see the excerpt.
    [Column("alert_state")]
    [Required]
    [MaxLength(255)]
    public string alertState { get; set; } = string.Empty;

    [Column("alert_text")]
    public string? alertText { get; set; }

    [Column("alert_timestamp")]
    public long alertTimestamp { get; set; }

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Column("component_name")]
    [MaxLength(255)]
    public string? componentName { get; set; }

    [Column("host_name")]
    [MaxLength(255)]
    public string? hostName { get; set; }

    [Column("service_name")]
    [Required]
    [MaxLength(255)]
    public string serviceName { get; set; } = string.Empty;

    [Column("alert_definition_id")]
    public long alertDefinitionId { get; set; }

    [ForeignKey(nameof(alertDefinitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;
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
    public long notificationId { get; set; }

    // Excerpt note: rewritten as String (EnumType.STRING column), see the excerpt.
    [Column("notify_state")]
    [Required]
    [MaxLength(255)]
    public string notifyState { get; set; } = string.Empty;

    [Required]
    [MaxLength(64)]
    public string uuid { get; set; } = string.Empty;

    [Column("history_id")]
    public long historyId { get; set; }

    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    // Scalar foreign key column of the association alertTarget (added so that the
    // association can be mapped with attributes alone).
    [Column("target_id")]
    public long targetId { get; set; }

    [ForeignKey(nameof(targetId))]
    public AlertTargetEntity alertTarget { get; set; } = null!;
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
    public long targetId { get; set; }

    [MaxLength(1024)]
    public string? description { get; set; }

    [Column("notification_type")]
    [Required]
    [MaxLength(64)]
    public string notificationType { get; set; } = string.Empty;

    public string? properties { get; set; }

    [Column("target_name")]
    [Required]
    [MaxLength(255)]
    public string targetName { get; set; } = string.Empty;

    [Column("is_global")]
    public short isGlobal { get; set; } = 0;

    [Column("is_enabled")]
    public short isEnabled { get; set; } = 1;

    [InverseProperty(nameof(AlertNoticeEntity.alertTarget))]
    public List<AlertNoticeEntity> alertNotices { get; set; } = new();

    // The many-to-many association alertGroups is mapped by the join entity
    // AlertGroupTargetEntity; the element collection alertStates is left out, as in the excerpt.
}
```

FILE: AlertGroupingEntity.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_grouping", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(definitionId))]
public class AlertGroupingEntity
{
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("definition_id")]
    public long definitionId { get; set; }
}
```

FILE: AlertGroupTargetEntity.cs | CSharpEntity
```csharp
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group_target", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(targetId))]
public class AlertGroupTargetEntity
{
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("target_id")]
    public long targetId { get; set; }
}
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindAll
{
    public static IQueryable<AlertCurrentEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>();
    }
}
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByCluster
{
    public static IQueryable<AlertCurrentEntity> findByCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId);
    }
}
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByDefinitionId
{
    public static IQueryable<AlertCurrentEntity> findByDefinitionId(DbContext ctx, long definitionId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertDefinition.definitionId == definitionId);
    }
}
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByService
{
    public static IQueryable<AlertCurrentEntity> findByService(DbContext ctx, long clusterId, string serviceName, IEnumerable<string?> inlist)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                         && alert.alertHistory.serviceName == serviceName
                         && inlist.Contains(alert.alertHistory.alertDefinition.scope));
    }
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostAndName
{
    public static IQueryable<AlertCurrentEntity> findByHostAndName(DbContext ctx, long clusterId, string definitionName, string hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                         && alert.alertHistory.alertDefinition.definitionName == definitionName
                         && alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByNameAndNoHost
{
    public static IQueryable<AlertCurrentEntity> findByNameAndNoHost(DbContext ctx, long clusterId, string definitionName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                         && alert.alertHistory.alertDefinition.definitionName == definitionName
                         && alert.alertHistory.hostName == null);
    }
}
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHostComponent
{
    public static IQueryable<AlertCurrentEntity> findByHostComponent(DbContext ctx, string serviceName, string componentName, string hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.serviceName == serviceName
                         && alert.alertHistory.componentName == componentName
                         && alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByHost
{
    public static IQueryable<AlertCurrentEntity> findByHost(DbContext ctx, string hostName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindByServiceName
{
    public static IQueryable<AlertCurrentEntity> findByServiceName(DbContext ctx, string serviceName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.serviceName == serviceName);
    }
}
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntityFindDisabled
{
    public static IQueryable<AlertCurrentEntity> findDisabled(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertDefinition.enabled == 0);
    }
}
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAll
{
    public static IQueryable<AlertDefinitionEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertDefinitionEntity>();
    }
}
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindAllEnabledInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllEnabledInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.enabled == 1);
    }
}
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByName
{
    public static IQueryable<AlertDefinitionEntity> findByName(DbContext ctx, string definitionName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.definitionName == definitionName && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByService
{
    public static IQueryable<AlertDefinitionEntity> findByService(DbContext ctx, string serviceName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.serviceName == serviceName && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByServiceAndComponent
{
    public static IQueryable<AlertDefinitionEntity> findByServiceAndComponent(DbContext ctx, string serviceName, string componentName, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.serviceName == serviceName
                      && ad.componentName == componentName
                      && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindByIds
{
    public static IQueryable<AlertDefinitionEntity> findByIds(DbContext ctx, IEnumerable<long> definitionIds)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.definitionId));
    }
}
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntityFindBySourceType
{
    public static IQueryable<AlertDefinitionEntity> findBySourceType(DbContext ctx, long clusterId, string sourceType)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.sourceType == sourceType);
    }
}
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAll
{
    public static IQueryable<AlertGroupEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertGroupEntity>();
    }
}
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindAllInCluster
{
    public static IQueryable<AlertGroupEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.clusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByNameInCluster
{
    public static IQueryable<AlertGroupEntity> findByNameInCluster(DbContext ctx, string groupName, long clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.groupName == groupName && alertGroup.clusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindServiceDefaultGroup
{
    public static IQueryable<AlertGroupEntity> findServiceDefaultGroup(DbContext ctx, long clusterId, string serviceName)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.clusterId == clusterId
                              && alertGroup.serviceName == serviceName
                              && alertGroup.isDefault == 1);
    }
}
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntityFindByIds
{
    public static IQueryable<AlertGroupEntity> findByIds(DbContext ctx, IEnumerable<long> groupIds)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupIds.Contains(alertGroup.groupId));
    }
}
```

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAll
{
    public static IQueryable<AlertHistoryEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertHistoryEntity>();
    }
}
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInCluster
{
    public static IQueryable<AlertHistoryEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterWithState
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterWithState(DbContext ctx, long clusterId, IEnumerable<string> alertStates)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                                && alertStates.Contains(alertHistory.alertState));
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBetweenDates
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBetweenDates(DbContext ctx, long clusterId, long startDate, long endDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                                && alertHistory.alertTimestamp >= startDate
                                && alertHistory.alertTimestamp <= endDate);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterBeforeDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                                && alertHistory.alertTimestamp <= beforeDate);
    }
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllIdsInClusterBeforeDate
{
    public static IQueryable<long> findAllIdsInClusterBeforeDate(DbContext ctx, long clusterId, long beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                                && alertHistory.alertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.alertId);
    }
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindAllInClusterAfterDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterAfterDate(DbContext ctx, long clusterId, long afterDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                                && alertHistory.alertTimestamp >= afterDate);
    }
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntityFindHistoryIdsByDefinitionId
{
    public static IQueryable<long> findHistoryIdsByDefinitionId(DbContext ctx, long definitionId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.alertDefinitionId == definitionId)
            .OrderBy(alertHistory => alertHistory.alertId)
            .Select(alertHistory => alertHistory.alertId);
    }
}
```

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindAll
{
    public static IQueryable<AlertNoticeEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertNoticeEntity>();
    }
}
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByState
{
    public static IQueryable<AlertNoticeEntity> findByState(DbContext ctx, string notifyState)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.notifyState == notifyState)
            .OrderBy(notice => notice.notificationId);
    }
}
```

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByUuid
{
    public static IQueryable<AlertNoticeEntity> findByUuid(DbContext ctx, string uuid)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.uuid == uuid);
    }
}
```

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntityFindByHistoryIds
{
    public static IQueryable<AlertNoticeEntity> findByHistoryIds(DbContext ctx, IEnumerable<long> historyIds)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.historyId));
    }
}
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAll
{
    public static IQueryable<AlertTargetEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>();
    }
}
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindAllGlobal
{
    public static IQueryable<AlertTargetEntity> findAllGlobal(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.isGlobal == 1);
    }
}
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByName
{
    public static IQueryable<AlertTargetEntity> findByName(DbContext ctx, string targetName)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.targetName == targetName);
    }
}
```

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntityFindByIds
{
    public static IQueryable<AlertTargetEntity> findByIds(DbContext ctx, IEnumerable<long> targetIds)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetIds.Contains(alertTarget.targetId));
    }
}
```

REPORT:

```json
{
  "model": "Claude, by Anthropic (exact model version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "No SqlQuery files: every read query is written in LINQ, so no query is an EF Core raw SQL query.",
    "Read queries only: the three bulk-delete queries (AlertCurrentEntity.removeByHistoryId, removeByHistoryIds, removeByDefinitionId), AlertHistoryEntity.removeByDefinitionId and removeInClusterBeforeDate, AlertNoticeEntity.removeByHistoryIds were left out, as the input's excerpt notes say. The three non-read queries of the excerpt were left out with it; AlertDefinitionEntity.findByServiceMaster and AlertGroupEntity.findByAssociatedDefinition are left out as the input says.",
    "Namespace: the Java package org.apache.ambari.server.orm.entities is kept literally as the namespace.",
    "Names: Java field names are kept as C# property names (camelCase), per the rule on keeping names. Query names are kept as method names; each query class is named after its entity and query.",
    "Keys: the TableGenerator sequences (table ambari_sequences) are not translated, since the input leaves writes out; the generated keys are mapped with DatabaseGeneratedOption.None.",
    "Types: Java Long and Integer columns that are not nullable map to long and int; nullable Java columns map to nullable C# types. Short columns map to short. Enum-typed columns are String, as the input rewrites them, and the query comparisons use the constant names stored in those columns.",
    "Lob columns are mapped without MaxLength; other declared lengths are kept as MaxLength.",
    "Foreign keys: each association is mapped by a scalar foreign key property plus a navigation with ForeignKey. AlertNoticeEntity gained a scalar targetId property for the target_id column, because attributes alone cannot map the foreign key otherwise.",
    "Many-to-many associations: EF Core attributes cannot name a custom join table, so the join tables alert_grouping (AlertGroupingEntity) and alert_group_target (AlertGroupTargetEntity) are mapped as join entity classes with composite keys (assumed to be the primary keys of those tables). The skip navigations alertGroups, alertDefinitions and alertTargets are not in the entities; no query uses them.",
    "The element collection alertStates of AlertTargetEntity (table alert_target_states) is left out, as the input's excerpt leaves it out.",
    "AlertTargetEntity.alertNotices is a one-to-many collection, mapped with InverseProperty to AlertNoticeEntity.alertTarget. Cascade settings are not translated.",
    "EclipseLink-specific items are dropped: the TableGenerator annotations, the query-results-cache hints of AlertDefinitionEntity.findByName, and the cascade and fetch settings.",
    "Java accessors, equals, hashCode, toString, lifecycle callbacks (preRemove) and helper methods are not translated; they carry no mapping.",
    "Ordering: AlertNoticeEntity.findByState orders by notificationId and AlertHistoryEntity.findHistoryIdsByDefinitionId orders by alertId, as the input's ORDER BY clauses do.",
    "Projection queries (findAllIdsInClusterBeforeDate, findHistoryIdsByDefinitionId) return IQueryable<long>, a generic form of the IQueryable return type named in the form.",
    "Query parameters: Java Long becomes long, String becomes string, and each IN parameter becomes IEnumerable of its element type. In findByService the parameter inlist is IEnumerable of nullable string, since the scope column is nullable.",
    "JPQL IS NULL becomes comparison with null; BETWEEN becomes an inclusive pair of comparisons.",
    "The enabled, isDefault, isGlobal comparisons with integer literals compare the numeric columns with the same constants as the JPQL.",
    "The schema placeholder {{schema}} is written as the schema of every table annotation.",
    "Keys and relationships are not verified against the live database, since no tools were used."
  ]
}
```