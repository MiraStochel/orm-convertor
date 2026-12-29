FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under one or more contributor license agreements.
// Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The most recently received alert data for a given instance. The associated
/// <see cref="AlertHistoryEntity"/> defines the actual data of the alert.
/// </summary>
[Table("alert_current", Schema = "{{schema}}")]
public class AlertCurrentEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("alert_id")]
    public long alertId { get; set; }

    [Column("history_id")]
    public long historyId { get; set; }

    [Column("definition_id")]
    public long definitionId { get; set; }

    [Column("latest_timestamp")]
    public long latestTimestamp { get; set; }

    [Column("maintenance_state")]
    [MaxLength(255)]
    public string? maintenanceState { get; set; } = "OFF";

    [Column("original_timestamp")]
    public long originalTimestamp { get; set; }

    [Column("latest_text")]
    public string? latestText { get; set; }

    /// <summary>The number of occurrences of this alert in its current state.</summary>
    [Column("occurrences")]
    public long occurrences { get; set; } = 1;

    [Column("firmness")]
    [MaxLength(255)]
    public string firmness { get; set; } = "HARD";

    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    [ForeignKey(nameof(definitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under one or more contributor license agreements.
// Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Models an alert that needs to run in the system. Each received alert is
/// essentially an instance of this template.
/// </summary>
[Table("alert_definition", Schema = "{{schema}}")]
public class AlertDefinitionEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("definition_id")]
    public long definitionId { get; set; }

    [Column("alert_source")]
    public string source { get; set; } = null!;

    [Column("cluster_id")]
    public long clusterId { get; set; }

    [Column("component_name")]
    [MaxLength(255)]
    public string? componentName { get; set; }

    [Column("definition_name")]
    [MaxLength(255)]
    public string definitionName { get; set; } = null!;

    [Column("label")]
    [MaxLength(255)]
    public string? label { get; set; }

    [Column("help_url")]
    [MaxLength(512)]
    public string? helpURL { get; set; }

    [Column("description")]
    public string? description { get; set; }

    [Column("scope")]
    [MaxLength(255)]
    public string? scope { get; set; }

    [Column("enabled")]
    public int enabled { get; set; } = 1;

    [Column("hash")]
    [MaxLength(64)]
    public string hash { get; set; } = null!;

    [Column("schedule_interval")]
    public int scheduleInterval { get; set; }

    [Column("service_name")]
    [MaxLength(255)]
    public string serviceName { get; set; } = null!;

    [Column("source_type")]
    [MaxLength(255)]
    public string sourceType { get; set; } = null!;

    [Column("ignore_host")]
    public int ignoreHost { get; set; }

    /// <summary>
    /// How many sequential alerts must be received for a non-OK state change to
    /// be considered correct.
    /// </summary>
    [Column("repeat_tolerance")]
    public int repeatTolerance { get; set; } = 1;

    /// <summary>
    /// If 1, <see cref="repeatTolerance"/> overrides the global tolerance value.
    /// </summary>
    [Column("repeat_tolerance_enabled")]
    public short repeatToleranceEnabled { get; set; }

    /// <summary>The rows of alert_grouping that belong to this definition.</summary>
    [InverseProperty(nameof(AlertGroupingEntity.alertDefinition))]
    public ICollection<AlertGroupingEntity> alertGroupings { get; set; } = new List<AlertGroupingEntity>();

    /// <summary>The associated groups, read through <see cref="alertGroupings"/>.</summary>
    [NotMapped]
    public IReadOnlyCollection<AlertGroupEntity> alertGroups =>
        alertGroupings.Select(grouping => grouping.alertGroup).ToList();
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under one or more contributor license agreements.
// Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// A logical grouping of <see cref="AlertDefinitionEntity"/> instances that
/// defines what alerts an <see cref="AlertTargetEntity"/> is notified on.
/// </summary>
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
    [MaxLength(255)]
    public string groupName { get; set; } = null!;

    [Column("is_default")]
    public int isDefault { get; set; }

    [Column("service_name")]
    [MaxLength(255)]
    public string? serviceName { get; set; }

    /// <summary>The rows of alert_grouping that belong to this group.</summary>
    [InverseProperty(nameof(AlertGroupingEntity.alertGroup))]
    public ICollection<AlertGroupingEntity> alertGroupings { get; set; } = new List<AlertGroupingEntity>();

    /// <summary>The rows of alert_group_target that belong to this group.</summary>
    [InverseProperty(nameof(AlertGroupTargetEntity.alertGroup))]
    public ICollection<AlertGroupTargetEntity> alertGroupTargets { get; set; } = new List<AlertGroupTargetEntity>();

    /// <summary>The associated definitions, read through <see cref="alertGroupings"/>.</summary>
    [NotMapped]
    public IReadOnlyCollection<AlertDefinitionEntity> alertDefinitions =>
        alertGroupings.Select(grouping => grouping.alertDefinition).ToList();

    /// <summary>The associated targets, read through <see cref="alertGroupTargets"/>.</summary>
    [NotMapped]
    public IReadOnlyCollection<AlertTargetEntity> alertTargets =>
        alertGroupTargets.Select(groupTarget => groupTarget.alertTarget).ToList();
}
```

FILE: AlertGroupingEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under one or more contributor license agreements.
// Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original.
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The join table between <see cref="AlertGroupEntity"/> and
/// <see cref="AlertDefinitionEntity"/>.
/// </summary>
[Table("alert_grouping", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(definitionId))]
public class AlertGroupingEntity
{
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("definition_id")]
    public long definitionId { get; set; }

    [ForeignKey(nameof(groupId))]
    [InverseProperty(nameof(AlertGroupEntity.alertGroupings))]
    public AlertGroupEntity alertGroup { get; set; } = null!;

    [ForeignKey(nameof(definitionId))]
    [InverseProperty(nameof(AlertDefinitionEntity.alertGroupings))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;
}
```

FILE: AlertGroupTargetEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under one or more contributor license agreements.
// Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original.
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The join table between <see cref="AlertGroupEntity"/> and
/// <see cref="AlertTargetEntity"/>.
/// </summary>
[Table("alert_group_target", Schema = "{{schema}}")]
[PrimaryKey(nameof(groupId), nameof(targetId))]
public class AlertGroupTargetEntity
{
    [Column("group_id")]
    public long groupId { get; set; }

    [Column("target_id")]
    public long targetId { get; set; }

    [ForeignKey(nameof(groupId))]
    [InverseProperty(nameof(AlertGroupEntity.alertGroupTargets))]
    public AlertGroupEntity alertGroup { get; set; } = null!;

    [ForeignKey(nameof(targetId))]
    [InverseProperty(nameof(AlertTargetEntity.alertGroupTargets))]
    public AlertTargetEntity alertTarget { get; set; } = null!;
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under one or more contributor license agreements.
// Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// An alert state change that was received. Instances are only stored in the
/// history if there is a state change event.
/// </summary>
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

    [Column("alert_state")]
    [MaxLength(255)]
    public string alertState { get; set; } = null!;

    [Column("alert_text")]
    public string? alertText { get; set; }

    /// <summary>Milliseconds since the UNIX epoch, in UTC.</summary>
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
    [MaxLength(255)]
    public string serviceName { get; set; } = null!;

    [ForeignKey(nameof(alertDefinitionId))]
    public AlertDefinitionEntity alertDefinition { get; set; } = null!;

    [Column("alert_definition_id")]
    public long alertDefinitionId { get; set; }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under one or more contributor license agreements.
// Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The need to dispatch a notification to an <see cref="AlertTargetEntity"/>.
/// </summary>
[Table("alert_notice", Schema = "{{schema}}")]
public class AlertNoticeEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("notification_id")]
    public long notificationId { get; set; }

    [Column("notify_state")]
    [MaxLength(255)]
    public string notifyState { get; set; } = null!;

    [Column("uuid")]
    [MaxLength(64)]
    public string uuid { get; set; } = null!;

    [ForeignKey(nameof(historyId))]
    public AlertHistoryEntity alertHistory { get; set; } = null!;

    [Column("history_id")]
    public long historyId { get; set; }

    /// <summary>The foreign key behind <see cref="alertTarget"/>.</summary>
    [Column("target_id")]
    public long targetId { get; set; }

    [ForeignKey(nameof(targetId))]
    [InverseProperty(nameof(AlertTargetEntity.alertNotices))]
    public AlertTargetEntity alertTarget { get; set; } = null!;
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
// Licensed to the Apache Software Foundation (ASF) under one or more contributor license agreements.
// Licensed under the Apache License, Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
// This file was modified from its original.
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The audience that will receive dispatches when an alert is triggered.
/// </summary>
[Table("alert_target", Schema = "{{schema}}")]
public class AlertTargetEntity
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Column("target_id")]
    public long targetId { get; set; }

    [Column("description")]
    [MaxLength(1024)]
    public string? description { get; set; }

    [Column("notification_type")]
    [MaxLength(64)]
    public string notificationType { get; set; } = null!;

    [Column("properties")]
    public string? properties { get; set; }

    [Column("target_name")]
    [MaxLength(255)]
    public string targetName { get; set; } = null!;

    [Column("is_global")]
    public short isGlobal { get; set; }

    [Column("is_enabled")]
    public short isEnabled { get; set; } = 1;

    /// <summary>The rows of alert_group_target that belong to this target.</summary>
    [InverseProperty(nameof(AlertGroupTargetEntity.alertTarget))]
    public ICollection<AlertGroupTargetEntity> alertGroupTargets { get; set; } = new List<AlertGroupTargetEntity>();

    /// <summary>The associated groups, read through <see cref="alertGroupTargets"/>.</summary>
    [NotMapped]
    public IReadOnlyCollection<AlertGroupEntity> alertGroups =>
        alertGroupTargets.Select(groupTarget => groupTarget.alertGroup).ToList();

    [InverseProperty(nameof(AlertNoticeEntity.alertTarget))]
    public ICollection<AlertNoticeEntity> alertNotices { get; set; } = new List<AlertNoticeEntity>();
}
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAll
{
    public static IQueryable<AlertCurrentEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>();
    }
}
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByCluster
{
    public static IQueryable<AlertCurrentEntity> findByCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId);
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionId
{
    public static IQueryable<AlertCurrentEntity> findByDefinitionId(DbContext ctx, long definitionId)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertDefinition.definitionId == definitionId);
    }
}
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByService
{
    public static IQueryable<AlertCurrentEntity> findByService(
        DbContext ctx,
        long clusterId,
        string serviceName,
        IEnumerable<string> inlist)
    {
        // The null check keeps the SQL meaning of IN: a NULL scope never matches.
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                && alert.alertHistory.serviceName == serviceName
                && alert.alertHistory.alertDefinition.scope != null
                && inlist.Contains(alert.alertHistory.alertDefinition.scope));
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndName
{
    public static IQueryable<AlertCurrentEntity> findByHostAndName(
        DbContext ctx,
        long clusterId,
        string definitionName,
        string hostName)
    {
        // The null check keeps the SQL meaning of "=": a NULL host never matches.
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                && alert.alertHistory.alertDefinition.definitionName == definitionName
                && alert.alertHistory.hostName != null
                && alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHost
{
    public static IQueryable<AlertCurrentEntity> findByNameAndNoHost(
        DbContext ctx,
        long clusterId,
        string definitionName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.clusterId == clusterId
                && alert.alertHistory.alertDefinition.definitionName == definitionName
                && alert.alertHistory.hostName == null);
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponent
{
    public static IQueryable<AlertCurrentEntity> findByHostComponent(
        DbContext ctx,
        string serviceName,
        string componentName,
        string hostName)
    {
        // The null checks keep the SQL meaning of "=": a NULL column never matches.
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.serviceName == serviceName
                && alert.alertHistory.componentName != null
                && alert.alertHistory.componentName == componentName
                && alert.alertHistory.hostName != null
                && alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHost
{
    public static IQueryable<AlertCurrentEntity> findByHost(DbContext ctx, string hostName)
    {
        // The null check keeps the SQL meaning of "=": a NULL host never matches.
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.hostName != null
                && alert.alertHistory.hostName == hostName);
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceName
{
    public static IQueryable<AlertCurrentEntity> findByServiceName(DbContext ctx, string serviceName)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertHistory.serviceName == serviceName);
    }
}
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabled
{
    public static IQueryable<AlertCurrentEntity> findDisabled(DbContext ctx)
    {
        return ctx.Set<AlertCurrentEntity>()
            .Where(alert => alert.alertDefinition.enabled == 0);
    }
}
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAll
{
    public static IQueryable<AlertDefinitionEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertDefinitionEntity>();
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInCluster
{
    public static IQueryable<AlertDefinitionEntity> findAllEnabledInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.enabled == 1);
    }
}
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByName
{
    public static IQueryable<AlertDefinitionEntity> findByName(
        DbContext ctx,
        string definitionName,
        long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.definitionName == definitionName && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByService
{
    public static IQueryable<AlertDefinitionEntity> findByService(
        DbContext ctx,
        string serviceName,
        long clusterId)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.serviceName == serviceName && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponent
{
    public static IQueryable<AlertDefinitionEntity> findByServiceAndComponent(
        DbContext ctx,
        string serviceName,
        string componentName,
        long clusterId)
    {
        // The null check keeps the SQL meaning of "=": a NULL component never matches.
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.serviceName == serviceName
                && ad.componentName != null
                && ad.componentName == componentName
                && ad.clusterId == clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIds
{
    public static IQueryable<AlertDefinitionEntity> findByIds(DbContext ctx, IEnumerable<long> definitionIds)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => definitionIds.Contains(ad.definitionId));
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceType
{
    public static IQueryable<AlertDefinitionEntity> findBySourceType(
        DbContext ctx,
        long clusterId,
        string sourceType)
    {
        return ctx.Set<AlertDefinitionEntity>()
            .Where(ad => ad.clusterId == clusterId && ad.sourceType == sourceType);
    }
}
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAll
{
    public static IQueryable<AlertGroupEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertGroupEntity>();
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInCluster
{
    public static IQueryable<AlertGroupEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.clusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInCluster
{
    public static IQueryable<AlertGroupEntity> findByNameInCluster(
        DbContext ctx,
        string groupName,
        long clusterId)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.groupName == groupName && alertGroup.clusterId == clusterId);
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroup
{
    public static IQueryable<AlertGroupEntity> findServiceDefaultGroup(
        DbContext ctx,
        long clusterId,
        string serviceName)
    {
        // The null check keeps the SQL meaning of "=": a NULL service never matches.
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => alertGroup.clusterId == clusterId
                && alertGroup.serviceName != null
                && alertGroup.serviceName == serviceName
                && alertGroup.isDefault == 1);
    }
}
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIds
{
    public static IQueryable<AlertGroupEntity> findByIds(DbContext ctx, IEnumerable<long> groupIds)
    {
        return ctx.Set<AlertGroupEntity>()
            .Where(alertGroup => groupIds.Contains(alertGroup.groupId));
    }
}
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAll
{
    public static IQueryable<AlertHistoryEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertHistoryEntity>();
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInCluster
{
    public static IQueryable<AlertHistoryEntity> findAllInCluster(DbContext ctx, long clusterId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithState
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterWithState(
        DbContext ctx,
        long clusterId,
        IEnumerable<string> alertStates)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertStates.Contains(alertHistory.alertState));
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDates
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBetweenDates(
        DbContext ctx,
        long clusterId,
        long startDate,
        long endDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp >= startDate
                && alertHistory.alertTimestamp <= endDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterBeforeDate(
        DbContext ctx,
        long clusterId,
        long beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp <= beforeDate);
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDate
{
    public static IQueryable findAllIdsInClusterBeforeDate(
        DbContext ctx,
        long clusterId,
        long beforeDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp <= beforeDate)
            .Select(alertHistory => alertHistory.alertId);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDate
{
    public static IQueryable<AlertHistoryEntity> findAllInClusterAfterDate(
        DbContext ctx,
        long clusterId,
        long afterDate)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.clusterId == clusterId
                && alertHistory.alertTimestamp >= afterDate);
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionId
{
    public static IQueryable findHistoryIdsByDefinitionId(DbContext ctx, long definitionId)
    {
        return ctx.Set<AlertHistoryEntity>()
            .Where(alertHistory => alertHistory.alertDefinitionId == definitionId)
            .OrderBy(alertHistory => alertHistory.alertId)
            .Select(alertHistory => alertHistory.alertId);
    }
}
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAll
{
    public static IQueryable<AlertNoticeEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertNoticeEntity>();
    }
}
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByState
{
    public static IQueryable<AlertNoticeEntity> findByState(DbContext ctx, string notifyState)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.notifyState == notifyState)
            .OrderBy(notice => notice.notificationId);
    }
}
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuid
{
    public static IQueryable<AlertNoticeEntity> findByUuid(DbContext ctx, string uuid)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => notice.uuid == uuid);
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIds
{
    public static IQueryable<AlertNoticeEntity> findByHistoryIds(DbContext ctx, IEnumerable<long> historyIds)
    {
        return ctx.Set<AlertNoticeEntity>()
            .Where(notice => historyIds.Contains(notice.historyId));
    }
}
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAll
{
    public static IQueryable<AlertTargetEntity> findAll(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>();
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobal
{
    public static IQueryable<AlertTargetEntity> findAllGlobal(DbContext ctx)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.isGlobal == 1);
    }
}
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByName
{
    public static IQueryable<AlertTargetEntity> findByName(DbContext ctx, string targetName)
    {
        return ctx.Set<AlertTargetEntity>()
            .Where(alertTarget => alertTarget.targetName == targetName);
    }
}
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using Microsoft.EntityFrameworkCore;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIds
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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the e-mail address of the user's account; it was not used.",
    "The interface supplied a system prompt with environment details (working directory, operating system, shell, current date, model name), general handling instructions and a note on output speed; none of it was used for the translation, apart from the model name in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from the message and prior knowledge only.",
    "The column types are not in the input, so they are assumed to match the Java types: Long = bigint, Integer = int, Short = smallint, String = a character type. SqlClient reads strictly by type: if enabled, ignore_host or is_default is smallint in the database, the matching int property must become short (or get TypeName = \"smallint\"), otherwise reading the entity fails.",
    "Property, query and parameter names keep the exact camelCase spelling of the input, because Entity Framework Core requires no other. A query named Entity.query becomes the method 'query' in the static class 'Entity_query'.",
    "The join tables of the many-to-many associations cannot be named with attributes on skip navigations. alert_grouping and alert_group_target are therefore mapped as the additional entity classes AlertGroupingEntity and AlertGroupTargetEntity, each with a composite key over its two columns.",
    "alertDefinitions, alertTargets and alertGroups remain as read-only [NotMapped] properties computed from the join entities. They cannot be used inside LINQ to Entities queries and are filled only when the join entities and their targets are loaded.",
    "AlertNoticeEntity gets an additional property targetId for the column target_id, so that the foreign key of alertTarget has the right column name.",
    "The eager associations of the source (default EAGER of @OneToOne and @ManyToOne, explicit EAGER between groups and targets) are not reproduced with Include. The queries return the same root rows, but navigations stay unloaded until the caller includes them. Reasons: an Include over a required reference becomes an inner join that could drop rows without a partner, and the eager graph between groups and targets is cyclic.",
    "The unidirectional @OneToOne associations of AlertCurrentEntity are mapped by convention as many-to-one references; the columns and the joins are the same.",
    "Entity Framework Core has no counterpart to GenerationType.TABLE. The keys are marked DatabaseGeneratedOption.None, the table ambari_sequences is not mapped, and a caller that inserts rows must assign the keys itself.",
    "Columns declared nullable = false are mapped to non-nullable properties, all others to nullable ones.",
    "Comparisons of nullable columns with a parameter carry an additional null check, so that a null argument returns no rows as in the SQL of the source, instead of being turned into IS NULL by Entity Framework Core.",
    "Collection parameters are typed IEnumerable<T>. An empty collection returns no rows, whereas the source would probably produce invalid SQL for it.",
    "The timestamps and the date parameters are long values in milliseconds, as the Java type Long of alertTimestamp implies.",
    "The query result cache hints of AlertDefinitionEntity.findByName have no counterpart in Entity Framework Core and are omitted; the query always reads the database.",
    "Unique constraints, insertable/updatable = false and cascade settings are not carried over, as they do not affect the queries. Delete behaviour follows the conventions of Entity Framework Core (cascade for required relationships), which differs from the source when entities are removed.",
    "The accessor helpers with logic, equals, hashCode, toString and the @PreRemove callbacks of the Java classes are not translated, because they are not part of the mapping or the queries. Default values of fields are kept as property initialisers.",
    "All queries are written in LINQ, so there is no file of role SqlQuery."
  ]
}
```