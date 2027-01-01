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

    [Column("definition_id")]
    public long DefinitionId { get; set; }

    [ForeignKey(nameof(DefinitionId))]
    public AlertDefinitionEntity AlertDefinition { get; set; } = null!;

    [Column("history_id")]
    public long HistoryId { get; set; }

    [ForeignKey(nameof(HistoryId))]
    public AlertHistoryEntity AlertHistory { get; set; } = null!;

    [Column("maintenance_state", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string MaintenanceState { get; set; } = "OFF";

    [Column("original_timestamp")]
    public long OriginalTimestamp { get; set; }

    [Column("latest_timestamp")]
    public long LatestTimestamp { get; set; }

    [Column("latest_text", TypeName = "text")]
    public string? LatestText { get; set; }

    [Column("occurrences")]
    public long Occurrences { get; set; } = 1;

    [Column("firmness", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string Firmness { get; set; } = "HARD";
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

    [Column("alert_source", TypeName = "text")]
    public string Source { get; set; } = string.Empty;

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Column("component_name", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string? ComponentName { get; set; }

    [Column("definition_name", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string DefinitionName { get; set; } = string.Empty;

    [Column("label", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string? Label { get; set; }

    [Column("help_url", TypeName = "varchar(512)")]
    [MaxLength(512)]
    public string? HelpURL { get; set; }

    [Column("description", TypeName = "text")]
    public string? Description { get; set; }

    [Column("scope", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string Scope { get; set; } = "ANY";

    [Column("enabled")]
    public short Enabled { get; set; } = 1;

    [Column("hash", TypeName = "varchar(64)")]
    [MaxLength(64)]
    public string Hash { get; set; } = string.Empty;

    [Column("schedule_interval")]
    public int ScheduleInterval { get; set; }

    [Column("service_name", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string ServiceName { get; set; } = string.Empty;

    [Column("source_type", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string SourceType { get; set; } = string.Empty;

    [Column("ignore_host")]
    public short IgnoreHost { get; set; } = 0;

    [Column("repeat_tolerance")]
    public int RepeatTolerance { get; set; } = 1;

    [Column("repeat_tolerance_enabled")]
    public short RepeatToleranceEnabled { get; set; } = 0;

    [InverseProperty(nameof(AlertGrouping.Definition))]
    public ICollection<AlertGrouping> AlertGroupings { get; set; } = new List<AlertGrouping>();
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

    [Column("group_name", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string GroupName { get; set; } = string.Empty;

    [Column("is_default")]
    public short IsDefault { get; set; } = 0;

    [Column("service_name", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string? ServiceName { get; set; }

    [InverseProperty(nameof(AlertGrouping.Group))]
    public ICollection<AlertGrouping> AlertGroupings { get; set; } = new List<AlertGrouping>();

    [InverseProperty(nameof(AlertGroupTarget.Group))]
    public ICollection<AlertGroupTarget> AlertGroupTargets { get; set; } = new List<AlertGroupTarget>();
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

    [Column("alert_instance", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string? AlertInstance { get; set; }

    [Column("alert_label", TypeName = "varchar(1024)")]
    [MaxLength(1024)]
    public string? AlertLabel { get; set; }

    [Column("alert_state", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string AlertState { get; set; } = string.Empty;

    [Column("alert_text", TypeName = "text")]
    public string? AlertText { get; set; }

    [Column("alert_timestamp")]
    public long AlertTimestamp { get; set; }

    [Column("cluster_id")]
    public long ClusterId { get; set; }

    [Column("component_name", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string? ComponentName { get; set; }

    [Column("host_name", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string? HostName { get; set; }

    [Column("service_name", TypeName = "varchar(255)")]
    [MaxLength(255)]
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

    [Column("notify_state", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string NotifyState { get; set; } = string.Empty;

    [Column("uuid", TypeName = "varchar(64)")]
    [MaxLength(64)]
    public string Uuid { get; set; } = string.Empty;

    [Column("history_id")]
    public long HistoryId { get; set; }

    [ForeignKey(nameof(HistoryId))]
    public AlertHistoryEntity AlertHistory { get; set; } = null!;

    [Column("target_id")]
    public long TargetId { get; set; }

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

    [Column("description", TypeName = "varchar(1024)")]
    [MaxLength(1024)]
    public string? Description { get; set; }

    [Column("notification_type", TypeName = "varchar(64)")]
    [MaxLength(64)]
    public string NotificationType { get; set; } = string.Empty;

    [Column("properties", TypeName = "text")]
    public string? Properties { get; set; }

    [Column("target_name", TypeName = "varchar(255)")]
    [MaxLength(255)]
    public string TargetName { get; set; } = string.Empty;

    [Column("is_global")]
    public short IsGlobal { get; set; } = 0;

    [Column("is_enabled")]
    public short IsEnabled { get; set; } = 1;

    [InverseProperty(nameof(AlertGroupTarget.Target))]
    public ICollection<AlertGroupTarget> AlertGroupTargets { get; set; } = new List<AlertGroupTarget>();

    [InverseProperty(nameof(AlertNoticeEntity.AlertTarget))]
    public List<AlertNoticeEntity> AlertNotices { get; set; } = new();
}
```

FILE: AlertGrouping.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_grouping", Schema = "{{schema}}")]
[PrimaryKey(nameof(GroupId), nameof(DefinitionId))]
public class AlertGrouping
{
    [Column("group_id")]
    public long GroupId { get; set; }

    [Column("definition_id")]
    public long DefinitionId { get; set; }

    [ForeignKey(nameof(GroupId))]
    public AlertGroupEntity Group { get; set; } = null!;

    [ForeignKey(nameof(DefinitionId))]
    public AlertDefinitionEntity Definition { get; set; } = null!;
}
```

FILE: AlertGroupTarget.cs | CSharpEntity
```csharp
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

[Table("alert_group_target", Schema = "{{schema}}")]
[PrimaryKey(nameof(GroupId), nameof(TargetId))]
public class AlertGroupTarget
{
    [Column("group_id")]
    public long GroupId { get; set; }

    [Column("target_id")]
    public long TargetId { get; set; }

    [ForeignKey(nameof(GroupId))]
    public AlertGroupEntity Group { get; set; } = null!;

    [ForeignKey(nameof(TargetId))]
    public AlertTargetEntity Target { get; set; } = null!;
}
```

FILE: AlertCurrentEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static IQueryable<AlertCurrentEntity> findAll(DbContext ctx)
        => ctx.Set<AlertCurrentEntity>();
}
```

FILE: AlertCurrentEntity.findByCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    public static IQueryable<AlertCurrentEntity> findByCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId);
}
```

FILE: AlertCurrentEntity.findByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    public static IQueryable<AlertCurrentEntity> findByDefinitionId(DbContext ctx, long definitionId)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertDefinition.DefinitionId == definitionId);
}
```

FILE: AlertCurrentEntity.findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static IQueryable<AlertCurrentEntity> findByService(
        DbContext ctx, long clusterId, string serviceName, IEnumerable<string> inlist)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.ServiceName == serviceName
                && inlist.Contains(alert.AlertHistory.AlertDefinition.Scope));
}
```

FILE: AlertCurrentEntity.findByHostAndName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    public static IQueryable<AlertCurrentEntity> findByHostAndName(
        DbContext ctx, long clusterId, string definitionName, string hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && hostName != null
                && alert.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntity.findByNameAndNoHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static IQueryable<AlertCurrentEntity> findByNameAndNoHost(
        DbContext ctx, long clusterId, string definitionName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ClusterId == clusterId
                && alert.AlertHistory.AlertDefinition.DefinitionName == definitionName
                && alert.AlertHistory.HostName == null);
}
```

FILE: AlertCurrentEntity.findByHostComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    public static IQueryable<AlertCurrentEntity> findByHostComponent(
        DbContext ctx, string serviceName, string componentName, string hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ServiceName == serviceName
                && componentName != null
                && alert.AlertHistory.ComponentName == componentName
                && hostName != null
                && alert.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntity.findByHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    public static IQueryable<AlertCurrentEntity> findByHost(DbContext ctx, string hostName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => hostName != null
                && alert.AlertHistory.HostName == hostName);
}
```

FILE: AlertCurrentEntity.findByServiceName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    public static IQueryable<AlertCurrentEntity> findByServiceName(DbContext ctx, string serviceName)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertHistory.ServiceName == serviceName);
}
```

FILE: AlertCurrentEntity.findDisabled.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    public static IQueryable<AlertCurrentEntity> findDisabled(DbContext ctx)
        => ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.AlertDefinition.Enabled == 0);
}
```

FILE: AlertDefinitionEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    public static IQueryable<AlertDefinitionEntity> findAll(DbContext ctx)
        => ctx.Set<AlertDefinitionEntity>();
}
```

FILE: AlertDefinitionEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity.findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllEnabledInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId && ad.Enabled == 1);
}
```

FILE: AlertDefinitionEntity.findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static IQueryable<AlertDefinitionEntity> findByName(
        DbContext ctx, string definitionName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.DefinitionName == definitionName && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity.findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static IQueryable<AlertDefinitionEntity> findByService(
        DbContext ctx, string serviceName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ServiceName == serviceName && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity.findByServiceAndComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static IQueryable<AlertDefinitionEntity> findByServiceAndComponent(
        DbContext ctx, string serviceName, string componentName, long clusterId)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ServiceName == serviceName
                && componentName != null
                && ad.ComponentName == componentName
                && ad.ClusterId == clusterId);
}
```

FILE: AlertDefinitionEntity.findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static IQueryable<AlertDefinitionEntity> findByIds(
        DbContext ctx, IEnumerable<long> definitionIds)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.DefinitionId));
}
```

FILE: AlertDefinitionEntity.findBySourceType.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static IQueryable<AlertDefinitionEntity> findBySourceType(
        DbContext ctx, long clusterId, string sourceType)
        => ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.ClusterId == clusterId && ad.SourceType == sourceType);
}
```

FILE: AlertGroupEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    public static IQueryable<AlertGroupEntity> findAll(DbContext ctx)
        => ctx.Set<AlertGroupEntity>();
}
```

FILE: AlertGroupEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    public static IQueryable<AlertGroupEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.ClusterId == clusterId);
}
```

FILE: AlertGroupEntity.findByNameInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static IQueryable<AlertGroupEntity> findByNameInCluster(
        DbContext ctx, string groupName, long clusterId)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.GroupName == groupName
                && alertGroup.ClusterId == clusterId);
}
```

FILE: AlertGroupEntity.findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static IQueryable<AlertGroupEntity> findServiceDefaultGroup(
        DbContext ctx, long clusterId, string serviceName)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.ClusterId == clusterId
                && serviceName != null
                && alertGroup.ServiceName == serviceName
                && alertGroup.IsDefault == 1);
}
```

FILE: AlertGroupEntity.findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    public static IQueryable<AlertGroupEntity> findByIds(
        DbContext ctx, IEnumerable<long> groupIds)
        => ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupIds.Contains(alertGroup.GroupId));
}
```

FILE: AlertHistoryEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    public static IQueryable<AlertHistoryEntity> findAll(DbContext ctx)
        => ctx.Set<AlertHistoryEntity>();
}
```

FILE: AlertHistoryEntity.findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    public static IQueryable<AlertHistoryEntity> findAllInCluster(DbContext ctx, long clusterId)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId);
}
```

FILE: AlertHistoryEntity.findAllInClusterWithState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterWithState(
        DbContext ctx, long clusterId, IEnumerable<string> alertStates)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertStates.Contains(alertHistory.AlertState));
}
```

FILE: AlertHistoryEntity.findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBetweenDates(
        DbContext ctx, long clusterId, long startDate, long endDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= startDate
                && alertHistory.AlertTimestamp <= endDate);
}
```

FILE: AlertHistoryEntity.findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBeforeDate(
        DbContext ctx, long clusterId, long beforeDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate);
}
```

FILE: AlertHistoryEntity.findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static IQueryable<long> findAllIdsInClusterBeforeDate(
        DbContext ctx, long clusterId, long beforeDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.AlertId);
}
```

FILE: AlertHistoryEntity.findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterAfterDate(
        DbContext ctx, long clusterId, long afterDate)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.ClusterId == clusterId
                && alertHistory.AlertTimestamp >= afterDate);
}
```

FILE: AlertHistoryEntity.findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static IQueryable<long> findHistoryIdsByDefinitionId(DbContext ctx, long definitionId)
        => ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.AlertDefinitionId == definitionId)
            .OrderBy(alertHistory => alertHistory.AlertId)
            .Select(alertHistory => alertHistory.AlertId);
}
```

FILE: AlertNoticeEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static IQueryable<AlertNoticeEntity> findAll(DbContext ctx)
        => ctx.Set<AlertNoticeEntity>();
}
```

FILE: AlertNoticeEntity.findByState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    public static IQueryable<AlertNoticeEntity> findByState(DbContext ctx, string notifyState)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.NotifyState == notifyState)
            .OrderBy(notice => notice.NotificationId);
}
```

FILE: AlertNoticeEntity.findByUuid.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    public static IQueryable<AlertNoticeEntity> findByUuid(DbContext ctx, string uuid)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.Uuid == uuid);
}
```

FILE: AlertNoticeEntity.findByHistoryIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static IQueryable<AlertNoticeEntity> findByHistoryIds(
        DbContext ctx, IEnumerable<long> historyIds)
        => ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.HistoryId));
}
```

FILE: AlertTargetEntity.findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    public static IQueryable<AlertTargetEntity> findAll(DbContext ctx)
        => ctx.Set<AlertTargetEntity>();
}
```

FILE: AlertTargetEntity.findAllGlobal.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    public static IQueryable<AlertTargetEntity> findAllGlobal(DbContext ctx)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.IsGlobal == 1);
}
```

FILE: AlertTargetEntity.findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    public static IQueryable<AlertTargetEntity> findByName(DbContext ctx, string targetName)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.TargetName == targetName);
}
```

FILE: AlertTargetEntity.findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
{
    public static IQueryable<AlertTargetEntity> findByIds(
        DbContext ctx, IEnumerable<long> targetIds)
        => ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => targetIds.Contains(alertTarget.TargetId));
}
```

REPORT:

```json
{
  "model": "Claude, large language model made by Anthropic (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The namespace of the entity and query files is org.apache.ambari.server.orm.entities, the Java package of the input.",
    "Java camelCase field and property names became PascalCase C# properties with the same words (for example alertId to AlertId, helpURL to HelpURL). Query names and query parameter names are kept as the input gives them, in camelCase; the query method names are findAll, findByCluster and so on.",
    "Each query is one file with one static class named <Entity>_<query> and one method named as the query; the method returns IQueryable built from ctx.Set<T>() and does not run the query. Parameters follow the order of their first appearance in the query.",
    "Entity classes are not translated with their Java methods (getters, setters, equals, hashCode, toString, preRemove, getAlertDefinitionHash); only the mapped properties are kept.",
    "Keys: the DDL has no identity and the TableGenerator storage is not mappable with attributes, so every key is declared DatabaseGenerated None and the caller supplies the key values. The ambari_sequences table is not mapped, because no Java entity maps it and it only stores the generator values.",
    "The table alert_target_states is not mapped, because no Java entity maps it (its ElementCollection imports are unused).",
    "Java many-to-many associations with an implicit join table cannot be given a table name with attributes alone. The join tables alert_grouping and alert_group_target are therefore mapped by explicit entity classes AlertGrouping and AlertGroupTarget with composite keys. The Java collections alertDefinitions, alertGroups and alertTargets are renamed to AlertGroupings and AlertGroupTargets, which point to these join classes.",
    "The Java EAGER fetch of AlertGroupEntity.alertTargets is not reproduced; no query includes related data.",
    "EclipseLink specifics are not translated: TableGenerator, cascade types, PreRemove, query hints and the query results cache (including the cache hints of findByName), and the named-query declarations themselves beyond their LINQ equivalents.",
    "The insertable=false and updatable=false foreign-key columns have no attribute equivalent in EF Core; the foreign-key properties are plain and writable. No query writes data.",
    "The unidirectional one-to-one AlertCurrentEntity.alertHistory is mapped as a reference navigation without an inverse navigation, so the model has a many-to-one relationship; the UNIQUE constraint on history_id is not modelled because no schema is created. The same holds for the other associations that have no Java inverse.",
    "Unique constraints of the DDL (alert_definition on cluster_id and definition_name, alert_group on cluster_id and group_name, alert_target on target_name, alert_notice on uuid, alert_current on history_id) are not modelled, because they affect no query.",
    "Column types follow the DDL: VARCHAR(n) maps to varchar(n) with MaxLength(n), TEXT maps to text, SMALLINT maps to short, INTEGER maps to int, BIGINT maps to long. NOT NULL columns map to non-nullable C# members and nullable columns to nullable ones. Java Long values are long, Java Integer values of SMALLINT columns are short.",
    "The DDL column alert_definition.scope is NOT NULL, so it is mapped non-nullable, although the Java field allows null.",
    "The JPQL parameter types are not declared in the input; they are inferred from the attribute they are compared with: identifiers and timestamps are long, names and states are string, and the parameters of IN are IEnumerable of the element type.",
    "JPQL compares a parameter with = so that a null value matches no row, while EF Core with relational null semantics off matches NULL columns to a null parameter. Where a nullable column is compared with a parameter (hostName and componentName in AlertCurrentEntity queries, componentName in findByServiceAndComponent, serviceName in findServiceDefaultGroup), a guard 'parameter != null &&' reproduces the JPQL result for a null parameter.",
    "JPQL IS NULL is translated as == null, which EF Core translates to IS NULL with relational null semantics off.",
    "JPQL BETWEEN is inclusive on both ends and is translated as >= and <=.",
    "ORDER BY clauses are translated as OrderBy; queries without ORDER BY give no order guarantee, as in the source.",
    "The projection queries findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId return IQueryable of long, because they select alertId.",
    "Java @Lob String fields map to text columns as in the DDL. Java field initializers became C# property initializers; the DDL defaults are not reproduced in the C# classes because the translation inserts no rows.",
    "Navigations to the AlertDefinitionEntity and AlertHistoryEntity referenced by AlertHistoryEntity and AlertCurrentEntity have no inverse navigation, as the Java mapping has none.",
    "The C# entity files are one file per class, so the join classes AlertGrouping and AlertGroupTarget are separate files; all eight entity classes and no others are registered by the caller.",
    "No SQL query file is needed, because every query is expressed in LINQ. No tool, source or context beyond this message was used."
  ]
}
```