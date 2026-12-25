FILE: AlertCurrentEntity.cs | CSharpEntity
```csharp
/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements. Licensed under the Apache License,
 * Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 */

// This file was modified from its original: translated from Java to C#.
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// The most recently received alert data for a given instance. It always has an
/// associated <see cref="AlertHistoryEntity"/> that defines the actual data of the alert.
/// </summary>
public class AlertCurrentEntity
{
    // Mapped with field access, so that loading does not run the logic of the setter.
    private AlertHistoryEntity _alertHistory = null!;

    public virtual long alertId { get; set; }

    /// <summary>Read-only copy of the foreign key column history_id.</summary>
    public virtual long historyId { get; set; }

    /// <summary>Read-only copy of the foreign key column definition_id.</summary>
    public virtual long definitionId { get; set; }

    public virtual long latestTimestamp { get; set; }

    public virtual string maintenanceState { get; set; } = "OFF";

    public virtual long originalTimestamp { get; set; }

    public virtual string? latestText { get; set; }

    /// <summary>The number of occurrences of this alert in its current state.</summary>
    public virtual long occurrences { get; set; } = 1;

    public virtual string firmness { get; set; } = "HARD";

    /// <summary>
    /// The associated history entry. Setting it also updates the fields of this
    /// current alert with those of the history entry.
    /// </summary>
    public virtual AlertHistoryEntity alertHistory
    {
        get => _alertHistory;
        set
        {
            _alertHistory = value;
            historyId = value.alertId;
            alertDefinition = value.alertDefinition;
            definitionId = value.alertDefinitionId;
            latestText = value.alertText;
        }
    }

    public virtual AlertDefinitionEntity alertDefinition { get; set; } = null!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not AlertCurrentEntity that)
        {
            return false;
        }

        return alertId == that.alertId && Equals(alertHistory, that.alertHistory);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(alertId, alertHistory);
    }

    public override string ToString()
    {
        string text = "AlertCurrentEntity{alertId=" + alertId;
        if (alertDefinition is not null)
        {
            text += ", name=" + alertDefinition.definitionName;
        }

        if (alertHistory is not null)
        {
            text += ", state=" + alertHistory.alertState;
        }

        return text + ", latestTimestamp=" + latestTimestamp + "}";
    }
}
```

FILE: AlertDefinitionEntity.cs | CSharpEntity
```csharp
/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements. Licensed under the Apache License,
 * Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 */

// This file was modified from its original: translated from Java to C#.
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Classic;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Models an alert that needs to run in the system. Each alert received from an
/// agent is essentially an instance of this template.
/// </summary>
public class AlertDefinitionEntity : ILifecycle
{
    public virtual long definitionId { get; set; }

    /// <summary>The alert source, typically a JSON structure.</summary>
    public virtual string source { get; set; } = null!;

    public virtual long clusterId { get; set; }

    public virtual string? componentName { get; set; }

    public virtual string definitionName { get; set; } = null!;

    public virtual string? label { get; set; }

    public virtual string? helpURL { get; set; }

    public virtual string? description { get; set; }

    public virtual string scope { get; set; } = null!;

    /// <summary>1 if the definition is enabled, 0 otherwise.</summary>
    public virtual int enabled { get; set; } = 1;

    public virtual string hash { get; set; } = null!;

    /// <summary>The alert trigger interval, in seconds.</summary>
    public virtual int scheduleInterval { get; set; }

    public virtual string serviceName { get; set; } = null!;

    public virtual string sourceType { get; set; } = null!;

    /// <summary>1 if the hosts reporting the alert are ignored, 0 otherwise.</summary>
    public virtual int ignoreHost { get; set; }

    /// <summary>
    /// How many sequential alerts must be received for a non-OK state change to
    /// be considered correct.
    /// </summary>
    public virtual int repeatTolerance { get; set; } = 1;

    /// <summary>
    /// If 1, the value of <see cref="repeatTolerance"/> overrides the global
    /// alert tolerance value.
    /// </summary>
    public virtual short repeatToleranceEnabled { get; set; }

    /// <summary>Inverse side of the many-to-many association to the groups.</summary>
    public virtual ISet<AlertGroupEntity> alertGroups { get; set; } = new HashSet<AlertGroupEntity>();

    public virtual bool GetEnabled()
    {
        return enabled != 0;
    }

    public virtual void SetEnabled(bool value)
    {
        enabled = value ? 1 : 0;
    }

    public virtual bool IsHostIgnored()
    {
        return ignoreHost != 0;
    }

    public virtual void SetHostIgnored(bool value)
    {
        ignoreHost = value ? 1 : 0;
    }

    public virtual bool IsRepeatToleranceEnabled()
    {
        return repeatToleranceEnabled != 0;
    }

    public virtual void SetRepeatToleranceEnabled(bool value)
    {
        repeatToleranceEnabled = value ? (short)1 : (short)0;
    }

    /// <summary>Complements the bidirectional association; called by the group.</summary>
    public virtual void AddAlertGroup(AlertGroupEntity alertGroup)
    {
        alertGroups.Add(alertGroup);
    }

    /// <summary>Complements the bidirectional association; called by the group.</summary>
    public virtual void RemoveAlertGroup(AlertGroupEntity alertGroup)
    {
        alertGroups.Remove(alertGroup);
    }

    /// <summary>
    /// Runs before this entity is deleted: removes the relationship between the
    /// definition and its groups.
    /// </summary>
    public virtual void PreRemove()
    {
        foreach (AlertGroupEntity group in alertGroups.ToList())
        {
            alertGroups.Remove(group);
            group.RemoveAlertDefinition(this);
        }
    }

    public virtual LifecycleVeto OnSave(ISession s)
    {
        return LifecycleVeto.NoVeto;
    }

    public virtual LifecycleVeto OnUpdate(ISession s)
    {
        return LifecycleVeto.NoVeto;
    }

    public virtual LifecycleVeto OnDelete(ISession s)
    {
        PreRemove();
        return LifecycleVeto.NoVeto;
    }

    public virtual void OnLoad(ISession s, object id)
    {
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not AlertDefinitionEntity that)
        {
            return false;
        }

        // use the unique ID if it exists
        if (definitionId != 0)
        {
            return definitionId == that.definitionId;
        }

        return definitionId == that.definitionId
            && clusterId == that.clusterId
            && definitionName == that.definitionName;
    }

    public override int GetHashCode()
    {
        // use the unique ID if it exists
        if (definitionId != 0)
        {
            return definitionId.GetHashCode();
        }

        return HashCode.Combine(definitionId, clusterId, definitionName);
    }

    public override string ToString()
    {
        return "AlertDefinitionEntity{id=" + definitionId
            + ", name=" + definitionName
            + ", serviceName=" + serviceName
            + ", componentName=" + componentName
            + ", enabled=" + enabled
            + ", hash=" + hash
            + "}";
    }
}
```

FILE: AlertGroupEntity.cs | CSharpEntity
```csharp
/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements. Licensed under the Apache License,
 * Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 */

// This file was modified from its original: translated from Java to C#.
using System;
using System.Collections.Generic;
using System.Linq;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Manages the logical groupings of <see cref="AlertDefinitionEntity"/>s in order
/// to define what alerts an <see cref="AlertTargetEntity"/> is notified on.
/// </summary>
public class AlertGroupEntity
{
    // Both are mapped with field access, so that loading does not run the logic of the setters.
    private ISet<AlertDefinitionEntity> _alertDefinitions = new HashSet<AlertDefinitionEntity>();
    private ISet<AlertTargetEntity> _alertTargets = new HashSet<AlertTargetEntity>();

    public virtual long groupId { get; set; }

    public virtual long clusterId { get; set; }

    public virtual string groupName { get; set; } = null!;

    /// <summary>1 if this is a default group, 0 otherwise.</summary>
    public virtual int isDefault { get; set; }

    /// <summary>The service that this is the default group for, if any.</summary>
    public virtual string? serviceName { get; set; }

    /// <summary>
    /// The definitions of this group. Setting them updates the other side of the
    /// association; use the Add and Remove methods to change single elements.
    /// </summary>
    public virtual ISet<AlertDefinitionEntity> alertDefinitions
    {
        get => _alertDefinitions;
        set
        {
            foreach (AlertDefinitionEntity definition in _alertDefinitions.ToList())
            {
                definition.RemoveAlertGroup(this);
            }

            _alertDefinitions = value ?? new HashSet<AlertDefinitionEntity>();

            foreach (AlertDefinitionEntity definition in _alertDefinitions.ToList())
            {
                definition.AddAlertGroup(this);
            }
        }
    }

    /// <summary>
    /// The targets that receive notifications for the definitions of this group.
    /// Setting them updates the other side of the association; use the Add and
    /// Remove methods to change single elements.
    /// </summary>
    public virtual ISet<AlertTargetEntity> alertTargets
    {
        get => _alertTargets;
        set
        {
            foreach (AlertTargetEntity target in _alertTargets.ToList())
            {
                target.RemoveAlertGroup(this);
            }

            _alertTargets = value ?? new HashSet<AlertTargetEntity>();

            foreach (AlertTargetEntity target in _alertTargets.ToList())
            {
                target.AddAlertGroup(this);
            }
        }
    }

    public virtual bool IsDefault()
    {
        return isDefault != 0;
    }

    public virtual void SetDefault(bool value)
    {
        isDefault = value ? 1 : 0;
    }

    public virtual void AddAlertDefinition(AlertDefinitionEntity definition)
    {
        _alertDefinitions.Add(definition);
        definition.AddAlertGroup(this);
    }

    public virtual void RemoveAlertDefinition(AlertDefinitionEntity definition)
    {
        _alertDefinitions.Remove(definition);
        definition.RemoveAlertGroup(this);
    }

    public virtual void AddAlertTarget(AlertTargetEntity alertTarget)
    {
        _alertTargets.Add(alertTarget);
        alertTarget.AddAlertGroup(this);
    }

    public virtual void RemoveAlertTarget(AlertTargetEntity alertTarget)
    {
        _alertTargets.Remove(alertTarget);
        alertTarget.RemoveAlertGroup(this);
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not AlertGroupEntity that)
        {
            return false;
        }

        // use the unique ID if it exists
        if (groupId != 0)
        {
            return groupId == that.groupId;
        }

        return groupId == that.groupId
            && clusterId == that.clusterId
            && groupName == that.groupName
            && serviceName == that.serviceName;
    }

    public override int GetHashCode()
    {
        // use the unique ID if it exists
        if (groupId != 0)
        {
            return groupId.GetHashCode();
        }

        return HashCode.Combine(groupId, clusterId, groupName, serviceName);
    }

    public override string ToString()
    {
        return "AlertGroupEntity{id=" + groupId
            + ", name=" + groupName
            + ", default=" + isDefault
            + "}";
    }
}
```

FILE: AlertHistoryEntity.cs | CSharpEntity
```csharp
/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements. Licensed under the Apache License,
 * Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 */

// This file was modified from its original: translated from Java to C#.
using System;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// An instance of an alert state change that was received. Instances are only
/// stored in the history if there is a state change event.
/// </summary>
public class AlertHistoryEntity
{
    // Mapped with field access, so that loading does not run the logic of the setter.
    private AlertDefinitionEntity _alertDefinition = null!;

    public virtual long alertId { get; set; }

    public virtual string? alertInstance { get; set; }

    public virtual string? alertLabel { get; set; }

    public virtual string alertState { get; set; } = null!;

    public virtual string? alertText { get; set; }

    /// <summary>Milliseconds since the UNIX epoch, in UTC.</summary>
    public virtual long alertTimestamp { get; set; }

    public virtual long clusterId { get; set; }

    public virtual string? componentName { get; set; }

    public virtual string? hostName { get; set; }

    public virtual string serviceName { get; set; } = null!;

    /// <summary>
    /// The associated alert definition. Setting it also updates
    /// <see cref="alertDefinitionId"/>.
    /// </summary>
    public virtual AlertDefinitionEntity alertDefinition
    {
        get => _alertDefinition;
        set
        {
            _alertDefinition = value;
            alertDefinitionId = value.definitionId;
        }
    }

    /// <summary>Read-only copy of the foreign key column alert_definition_id.</summary>
    public virtual long alertDefinitionId { get; set; }

    public virtual int GetAlertDefinitionHash()
    {
        return alertDefinition.GetHashCode();
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not AlertHistoryEntity that)
        {
            return false;
        }

        // use the unique ID if it exists
        if (alertId != 0)
        {
            return alertId == that.alertId;
        }

        return alertId == that.alertId
            && clusterId == that.clusterId
            && alertInstance == that.alertInstance
            && alertLabel == that.alertLabel
            && alertState == that.alertState
            && alertText == that.alertText
            && alertTimestamp == that.alertTimestamp
            && serviceName == that.serviceName
            && componentName == that.componentName
            && hostName == that.hostName
            && Equals(alertDefinition, that.alertDefinition);
    }

    public override int GetHashCode()
    {
        // use the unique ID if it exists
        if (alertId != 0)
        {
            return alertId.GetHashCode();
        }

        var result = new HashCode();
        result.Add(alertId);
        result.Add(clusterId);
        result.Add(alertInstance);
        result.Add(alertLabel);
        result.Add(alertState);
        result.Add(alertText);
        result.Add(alertTimestamp);
        result.Add(serviceName);
        result.Add(componentName);
        result.Add(hostName);
        result.Add(alertDefinition);
        return result.ToHashCode();
    }

    public override string ToString()
    {
        return "AlertHistoryEntity{id=" + alertId
            + ", serviceName=" + serviceName
            + ", componentName=" + componentName
            + ", state=" + alertState
            + ", label=" + alertLabel
            + "}";
    }
}
```

FILE: AlertNoticeEntity.cs | CSharpEntity
```csharp
/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements. Licensed under the Apache License,
 * Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 */

// This file was modified from its original: translated from Java to C#.
namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Represents the need to dispatch a notification to an
/// <see cref="AlertTargetEntity"/>.
/// </summary>
public class AlertNoticeEntity
{
    // Both are mapped with field access, so that loading does not run the logic of the setters.
    private AlertHistoryEntity _alertHistory = null!;
    private AlertTargetEntity _alertTarget = null!;

    public virtual long notificationId { get; set; }

    public virtual string notifyState { get; set; } = null!;

    public virtual string uuid { get; set; } = null!;

    /// <summary>
    /// The associated history entry. Setting it also updates <see cref="historyId"/>.
    /// </summary>
    public virtual AlertHistoryEntity alertHistory
    {
        get => _alertHistory;
        set
        {
            _alertHistory = value;
            historyId = value.alertId;
        }
    }

    /// <summary>Read-only copy of the foreign key column history_id.</summary>
    public virtual long historyId { get; set; }

    /// <summary>
    /// The recipient of this notification. Setting it also adds this notice to
    /// the notices of the target.
    /// </summary>
    public virtual AlertTargetEntity alertTarget
    {
        get => _alertTarget;
        set
        {
            _alertTarget = value;
            value.AddAlertNotice(this);
        }
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        return obj is AlertNoticeEntity that && uuid == that.uuid;
    }

    public override int GetHashCode()
    {
        return uuid is null ? 0 : uuid.GetHashCode();
    }
}
```

FILE: AlertTargetEntity.cs | CSharpEntity
```csharp
/*
 * Licensed to the Apache Software Foundation (ASF) under one or more
 * contributor license agreements. Licensed under the Apache License,
 * Version 2.0: http://www.apache.org/licenses/LICENSE-2.0
 */

// This file was modified from its original: translated from Java to C#.
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Classic;

namespace org.apache.ambari.server.orm.entities;

/// <summary>
/// Represents the audience that receives dispatches when an alert is triggered.
/// </summary>
public class AlertTargetEntity : ILifecycle
{
    // Mapped with field access, so that loading does not run the logic of the setter.
    private ISet<AlertGroupEntity> _alertGroups = new HashSet<AlertGroupEntity>();

    public virtual long targetId { get; set; }

    public virtual string? description { get; set; }

    public virtual string notificationType { get; set; } = null!;

    public virtual string? properties { get; set; }

    public virtual string targetName { get; set; } = null!;

    /// <summary>1 if the target is notified for any alert group, 0 otherwise.</summary>
    public virtual short isGlobal { get; set; }

    /// <summary>1 if the target is enabled, 0 otherwise.</summary>
    public virtual short isEnabled { get; set; } = 1;

    /// <summary>
    /// Inverse side of the many-to-many association to the groups. Setting it
    /// updates the groups as well.
    /// </summary>
    public virtual ISet<AlertGroupEntity> alertGroups
    {
        get => _alertGroups;
        set
        {
            foreach (AlertGroupEntity group in _alertGroups.ToList())
            {
                group.RemoveAlertTarget(this);
            }

            _alertGroups = value ?? new HashSet<AlertGroupEntity>();

            foreach (AlertGroupEntity group in _alertGroups.ToList())
            {
                group.AddAlertTarget(this);
            }
        }
    }

    /// <summary>Inverse side of the association to the notices.</summary>
    public virtual IList<AlertNoticeEntity> alertNotices { get; set; } = new List<AlertNoticeEntity>();

    public virtual bool IsGlobal()
    {
        return isGlobal != 0;
    }

    public virtual void SetGlobal(bool value)
    {
        isGlobal = value ? (short)1 : (short)0;
    }

    public virtual bool IsEnabled()
    {
        return isEnabled != 0;
    }

    public virtual void SetEnabled(bool value)
    {
        isEnabled = value ? (short)1 : (short)0;
    }

    /// <summary>Complements the bidirectional association; called by the group.</summary>
    public virtual void AddAlertGroup(AlertGroupEntity alertGroup)
    {
        _alertGroups.Add(alertGroup);
    }

    /// <summary>Complements the bidirectional association; called by the group.</summary>
    public virtual void RemoveAlertGroup(AlertGroupEntity alertGroup)
    {
        _alertGroups.Remove(alertGroup);
    }

    /// <summary>Complements the bidirectional association; called by the notice.</summary>
    public virtual void AddAlertNotice(AlertNoticeEntity notice)
    {
        alertNotices.Add(notice);
    }

    /// <summary>
    /// Runs before this entity is deleted: removes the relationship between the
    /// target and its groups.
    /// </summary>
    public virtual void PreRemove()
    {
        foreach (AlertGroupEntity group in _alertGroups.ToList())
        {
            group.RemoveAlertTarget(this);
        }
    }

    public virtual LifecycleVeto OnSave(ISession s)
    {
        return LifecycleVeto.NoVeto;
    }

    public virtual LifecycleVeto OnUpdate(ISession s)
    {
        return LifecycleVeto.NoVeto;
    }

    public virtual LifecycleVeto OnDelete(ISession s)
    {
        PreRemove();
        return LifecycleVeto.NoVeto;
    }

    public virtual void OnLoad(ISession s, object id)
    {
    }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not AlertTargetEntity that)
        {
            return false;
        }

        // use the unique ID if it exists
        if (targetId != 0)
        {
            return targetId == that.targetId;
        }

        return targetId == that.targetId
            && targetName == that.targetName
            && notificationType == that.notificationType
            && isEnabled == that.isEnabled
            && description == that.description
            && isGlobal == that.isGlobal;
    }

    public override int GetHashCode()
    {
        // use the unique ID if it exists
        if (targetId != 0)
        {
            return targetId.GetHashCode();
        }

        return HashCode.Combine(targetId, targetName, notificationType, isEnabled, description, isGlobal);
    }

    public override string ToString()
    {
        return "AlertTargetEntity{id=" + targetId + ", name=" + targetName + "}";
    }
}
```

FILE: AlertEntities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.apache.ambari.server.orm.entities">

  <class name="AlertCurrentEntity" table="alert_current" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="Int64">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_current_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="historyId" column="history_id" type="Int64" not-null="true" insert="false" update="false" />
    <property name="definitionId" column="definition_id" type="Int64" not-null="true" insert="false" update="false" />
    <property name="latestTimestamp" column="latest_timestamp" type="Int64" not-null="true" />
    <property name="maintenanceState" column="maintenance_state" type="AnsiString" length="255" not-null="true" />
    <property name="originalTimestamp" column="original_timestamp" type="Int64" not-null="true" />
    <property name="latestText" column="latest_text" type="AnsiString" length="2147483647" />
    <property name="occurrences" column="occurrences" type="Int64" not-null="true" />
    <property name="firmness" column="firmness" type="AnsiString" length="255" not-null="true" />
    <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id" not-null="true" unique="true"
                 access="field.camelcase-underscore" lazy="false" fetch="select" cascade="save-update,persist,refresh" />
    <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="definition_id" not-null="true"
                 lazy="false" fetch="select" />
  </class>

  <class name="AlertDefinitionEntity" table="alert_definition" schema="{{schema}}">
    <id name="definitionId" column="definition_id" type="Int64">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_definition_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="source" column="alert_source" type="AnsiString" length="2147483647" not-null="true" />
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true" />
    <property name="componentName" column="component_name" type="AnsiString" length="255" />
    <property name="definitionName" column="definition_name" type="AnsiString" length="255" not-null="true" />
    <property name="label" column="label" type="AnsiString" length="255" />
    <property name="helpURL" column="help_url" type="AnsiString" length="512" />
    <property name="description" column="description" type="AnsiString" length="2147483647" />
    <property name="scope" column="scope" type="AnsiString" length="255" not-null="true" />
    <property name="enabled" column="enabled" type="Int32" not-null="true" />
    <property name="hash" column="hash" type="AnsiString" length="64" not-null="true" />
    <property name="scheduleInterval" column="schedule_interval" type="Int32" not-null="true" />
    <property name="serviceName" column="service_name" type="AnsiString" length="255" not-null="true" />
    <property name="sourceType" column="source_type" type="AnsiString" length="255" not-null="true" />
    <property name="ignoreHost" column="ignore_host" type="Int32" not-null="true" />
    <property name="repeatTolerance" column="repeat_tolerance" type="Int32" not-null="true" />
    <property name="repeatToleranceEnabled" column="repeat_tolerance_enabled" type="Int16" not-null="true" />
    <set name="alertGroups" table="alert_grouping" schema="{{schema}}" inverse="true" lazy="true"
         cascade="save-update,persist,merge,refresh">
      <key column="definition_id" />
      <many-to-many class="AlertGroupEntity" column="group_id" />
    </set>
  </class>

  <class name="AlertGroupEntity" table="alert_group" schema="{{schema}}">
    <id name="groupId" column="group_id" type="Int64">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_group_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true" />
    <property name="groupName" column="group_name" type="AnsiString" length="255" not-null="true" />
    <property name="isDefault" column="is_default" type="Int32" not-null="true" />
    <property name="serviceName" column="service_name" type="AnsiString" length="255" />
    <set name="alertDefinitions" table="alert_grouping" schema="{{schema}}" lazy="true"
         access="field.camelcase-underscore" cascade="merge">
      <key column="group_id" not-null="true" />
      <many-to-many class="AlertDefinitionEntity" column="definition_id" />
    </set>
    <set name="alertTargets" table="alert_group_target" schema="{{schema}}" lazy="false" fetch="select"
         access="field.camelcase-underscore" cascade="merge,refresh">
      <key column="group_id" not-null="true" />
      <many-to-many class="AlertTargetEntity" column="target_id" />
    </set>
  </class>

  <class name="AlertHistoryEntity" table="alert_history" schema="{{schema}}">
    <id name="alertId" column="alert_id" type="Int64">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_history_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="alertInstance" column="alert_instance" type="AnsiString" length="255" />
    <property name="alertLabel" column="alert_label" type="AnsiString" length="1024" />
    <property name="alertState" column="alert_state" type="AnsiString" length="255" not-null="true" />
    <property name="alertText" column="alert_text" type="AnsiString" length="2147483647" />
    <property name="alertTimestamp" column="alert_timestamp" type="Int64" not-null="true" />
    <property name="clusterId" column="cluster_id" type="Int64" not-null="true" />
    <property name="componentName" column="component_name" type="AnsiString" length="255" />
    <property name="hostName" column="host_name" type="AnsiString" length="255" />
    <property name="serviceName" column="service_name" type="AnsiString" length="255" not-null="true" />
    <many-to-one name="alertDefinition" class="AlertDefinitionEntity" column="alert_definition_id" not-null="true"
                 access="field.camelcase-underscore" lazy="false" fetch="select" />
    <property name="alertDefinitionId" column="alert_definition_id" type="Int64" not-null="true" insert="false" update="false" />
  </class>

  <class name="AlertNoticeEntity" table="alert_notice" schema="{{schema}}">
    <id name="notificationId" column="notification_id" type="Int64">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_notice_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="notifyState" column="notify_state" type="AnsiString" length="255" not-null="true" />
    <property name="uuid" column="uuid" type="AnsiString" length="64" not-null="true" unique="true" />
    <many-to-one name="alertHistory" class="AlertHistoryEntity" column="history_id" not-null="true"
                 access="field.camelcase-underscore" lazy="false" fetch="select" />
    <property name="historyId" column="history_id" type="Int64" not-null="true" insert="false" update="false" />
    <many-to-one name="alertTarget" class="AlertTargetEntity" column="target_id" not-null="true"
                 access="field.camelcase-underscore" lazy="false" fetch="select" cascade="merge,refresh" />
  </class>

  <class name="AlertTargetEntity" table="alert_target" schema="{{schema}}">
    <id name="targetId" column="target_id" type="Int64">
      <generator class="enhanced-table">
        <param name="table_name">{{schema}}.ambari_sequences</param>
        <param name="segment_column_name">sequence_name</param>
        <param name="value_column_name">sequence_value</param>
        <param name="segment_value">alert_target_id_seq</param>
        <param name="initial_value">0</param>
        <param name="increment_size">50</param>
        <param name="optimizer">pooled-lo</param>
      </generator>
    </id>
    <property name="description" column="description" type="AnsiString" length="1024" />
    <property name="notificationType" column="notification_type" type="AnsiString" length="64" not-null="true" />
    <property name="properties" column="properties" type="AnsiString" length="2147483647" />
    <property name="targetName" column="target_name" type="AnsiString" length="255" not-null="true" unique="true" />
    <property name="isGlobal" column="is_global" type="Int16" not-null="true" />
    <property name="isEnabled" column="is_enabled" type="Int16" not-null="true" />
    <set name="alertGroups" table="alert_group_target" schema="{{schema}}" inverse="true" lazy="false" fetch="select"
         access="field.camelcase-underscore" cascade="merge,refresh">
      <key column="target_id" />
      <many-to-many class="AlertGroupEntity" column="group_id" />
    </set>
    <bag name="alertNotices" inverse="true" lazy="true" cascade="delete">
      <key column="target_id" />
      <one-to-many class="AlertNoticeEntity" />
    </bag>
  </class>

</hibernate-mapping>
```

FILE: AlertCurrentEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findAllQuery
{
    public static IQuery AlertCurrentEntity_findAll(ISession session)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert";

        return session.CreateQuery(hql);
    }
}
```

FILE: AlertCurrentEntity_findAll.hql | HqlQuery
```sql
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntity_findByCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByClusterQuery
{
    public static IQuery AlertCurrentEntity_findByCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertCurrentEntity_findByCluster.hql | HqlQuery
```sql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntity_findByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByDefinitionIdQuery
{
    public static IQuery AlertCurrentEntity_findByDefinitionId(ISession session, long definitionId)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId";

        return session.CreateQuery(hql)
            .SetInt64("definitionId", definitionId);
    }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.hql | HqlQuery
```sql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntity_findByService.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceQuery
{
    public static IQuery AlertCurrentEntity_findByService(ISession session, long clusterId, string serviceName, IEnumerable<string> inlist)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN (:inlist)";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("serviceName", serviceName)
            .SetParameterList("inlist", inlist, NHibernateUtil.String);
    }
}
```

FILE: AlertCurrentEntity_findByService.hql | HqlQuery
```sql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN (:inlist)
```

FILE: AlertCurrentEntity_findByHostAndName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostAndNameQuery
{
    public static IQuery AlertCurrentEntity_findByHostAndName(ISession session, long clusterId, string definitionName, string hostName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("definitionName", definitionName)
            .SetString("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHostAndName.hql | HqlQuery
```sql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByNameAndNoHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByNameAndNoHostQuery
{
    public static IQuery AlertCurrentEntity_findByNameAndNoHost(ISession session, long clusterId, string definitionName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("definitionName", definitionName);
    }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.hql | HqlQuery
```sql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntity_findByHostComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostComponentQuery
{
    public static IQuery AlertCurrentEntity_findByHostComponent(ISession session, string serviceName, string componentName, string hostName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName";

        return session.CreateQuery(hql)
            .SetString("serviceName", serviceName)
            .SetString("componentName", componentName)
            .SetString("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHostComponent.hql | HqlQuery
```sql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByHost.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByHostQuery
{
    public static IQuery AlertCurrentEntity_findByHost(ISession session, string hostName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName";

        return session.CreateQuery(hql)
            .SetString("hostName", hostName);
    }
}
```

FILE: AlertCurrentEntity_findByHost.hql | HqlQuery
```sql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByServiceName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findByServiceNameQuery
{
    public static IQuery AlertCurrentEntity_findByServiceName(ISession session, string serviceName)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName";

        return session.CreateQuery(hql)
            .SetString("serviceName", serviceName);
    }
}
```

FILE: AlertCurrentEntity_findByServiceName.hql | HqlQuery
```sql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntity_findDisabled.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertCurrentEntity_findDisabledQuery
{
    public static IQuery AlertCurrentEntity_findDisabled(ISession session)
    {
        const string hql = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0";

        return session.CreateQuery(hql);
    }
}
```

FILE: AlertCurrentEntity_findDisabled.hql | HqlQuery
```sql
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllQuery
{
    public static IQuery AlertDefinitionEntity_findAll(ISession session)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad";

        return session.CreateQuery(hql);
    }
}
```

FILE: AlertDefinitionEntity_findAll.hql | HqlQuery
```sql
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllInClusterQuery
{
    public static IQuery AlertDefinitionEntity_findAllInCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.hql | HqlQuery
```sql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findAllEnabledInClusterQuery
{
    public static IQuery AlertDefinitionEntity_findAllEnabledInCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.hql | HqlQuery
```sql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntity_findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByNameQuery
{
    public static IQuery AlertDefinitionEntity_findByName(ISession session, string definitionName, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId";

        return session.CreateQuery(hql)
            .SetString("definitionName", definitionName)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByName.hql | HqlQuery
```sql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByService.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceQuery
{
    public static IQuery AlertDefinitionEntity_findByService(ISession session, string serviceName, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId";

        return session.CreateQuery(hql)
            .SetString("serviceName", serviceName)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByService.hql | HqlQuery
```sql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByServiceAndComponentQuery
{
    public static IQuery AlertDefinitionEntity_findByServiceAndComponent(ISession session, string serviceName, string componentName, long clusterId)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId";

        return session.CreateQuery(hql)
            .SetString("serviceName", serviceName)
            .SetString("componentName", componentName)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.hql | HqlQuery
```sql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findByIdsQuery
{
    public static IQuery AlertDefinitionEntity_findByIds(ISession session, IEnumerable<long> definitionIds)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN (:definitionIds)";

        return session.CreateQuery(hql)
            .SetParameterList("definitionIds", definitionIds, NHibernateUtil.Int64);
    }
}
```

FILE: AlertDefinitionEntity_findByIds.hql | HqlQuery
```sql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN (:definitionIds)
```

FILE: AlertDefinitionEntity_findBySourceType.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertDefinitionEntity_findBySourceTypeQuery
{
    public static IQuery AlertDefinitionEntity_findBySourceType(ISession session, long clusterId, string sourceType)
    {
        const string hql = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("sourceType", sourceType);
    }
}
```

FILE: AlertDefinitionEntity_findBySourceType.hql | HqlQuery
```sql
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```

FILE: AlertGroupEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllQuery
{
    public static IQuery AlertGroupEntity_findAll(ISession session)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup";

        return session.CreateQuery(hql);
    }
}
```

FILE: AlertGroupEntity_findAll.hql | HqlQuery
```sql
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findAllInClusterQuery
{
    public static IQuery AlertGroupEntity_findAllInCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntity_findAllInCluster.hql | HqlQuery
```sql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findByNameInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByNameInClusterQuery
{
    public static IQuery AlertGroupEntity_findByNameInCluster(ISession session, string groupName, long clusterId)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId";

        return session.CreateQuery(hql)
            .SetString("groupName", groupName)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertGroupEntity_findByNameInCluster.hql | HqlQuery
```sql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findServiceDefaultGroup.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findServiceDefaultGroupQuery
{
    public static IQuery AlertGroupEntity_findServiceDefaultGroup(ISession session, long clusterId, string serviceName)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetString("serviceName", serviceName);
    }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.hql | HqlQuery
```sql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```

FILE: AlertGroupEntity_findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertGroupEntity_findByIdsQuery
{
    public static IQuery AlertGroupEntity_findByIds(ISession session, IEnumerable<long> groupIds)
    {
        const string hql = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN (:groupIds)";

        return session.CreateQuery(hql)
            .SetParameterList("groupIds", groupIds, NHibernateUtil.Int64);
    }
}
```

FILE: AlertGroupEntity_findByIds.hql | HqlQuery
```sql
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN (:groupIds)
```

FILE: AlertHistoryEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllQuery
{
    public static IQuery AlertHistoryEntity_findAll(ISession session)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory";

        return session.CreateQuery(hql);
    }
}
```

FILE: AlertHistoryEntity_findAll.hql | HqlQuery
```sql
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntity_findAllInCluster.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterQuery
{
    public static IQuery AlertHistoryEntity_findAllInCluster(ISession session, long clusterId)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId);
    }
}
```

FILE: AlertHistoryEntity_findAllInCluster.hql | HqlQuery
```sql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntity_findAllInClusterWithState.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterWithStateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterWithState(ISession session, long clusterId, IEnumerable<string> alertStates)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN (:alertStates)";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetParameterList("alertStates", alertStates, NHibernateUtil.String);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.hql | HqlQuery
```sql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN (:alertStates)
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBetweenDatesQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterBetweenDates(ISession session, long clusterId, long startDate, long endDate)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetInt64("startDate", startDate)
            .SetInt64("endDate", endDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.hql | HqlQuery
```sql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterBeforeDateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetInt64("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.hql | HqlQuery
```sql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllIdsInClusterBeforeDateQuery
{
    public static IQuery AlertHistoryEntity_findAllIdsInClusterBeforeDate(ISession session, long clusterId, long beforeDate)
    {
        const string hql = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetInt64("beforeDate", beforeDate);
    }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.hql | HqlQuery
```sql
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findAllInClusterAfterDateQuery
{
    public static IQuery AlertHistoryEntity_findAllInClusterAfterDate(ISession session, long clusterId, long afterDate)
    {
        const string hql = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate";

        return session.CreateQuery(hql)
            .SetInt64("clusterId", clusterId)
            .SetInt64("afterDate", afterDate);
    }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.hql | HqlQuery
```sql
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertHistoryEntity_findHistoryIdsByDefinitionIdQuery
{
    public static IQuery AlertHistoryEntity_findHistoryIdsByDefinitionId(ISession session, long definitionId)
    {
        const string hql = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId";

        return session.CreateQuery(hql)
            .SetInt64("definitionId", definitionId);
    }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.hql | HqlQuery
```sql
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```

FILE: AlertNoticeEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findAllQuery
{
    public static IQuery AlertNoticeEntity_findAll(ISession session)
    {
        const string hql = "SELECT notice FROM AlertNoticeEntity notice";

        return session.CreateQuery(hql);
    }
}
```

FILE: AlertNoticeEntity_findAll.hql | HqlQuery
```sql
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntity_findByState.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByStateQuery
{
    public static IQuery AlertNoticeEntity_findByState(ISession session, string notifyState)
    {
        const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId";

        return session.CreateQuery(hql)
            .SetString("notifyState", notifyState);
    }
}
```

FILE: AlertNoticeEntity_findByState.hql | HqlQuery
```sql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
```

FILE: AlertNoticeEntity_findByUuid.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByUuidQuery
{
    public static IQuery AlertNoticeEntity_findByUuid(ISession session, string uuid)
    {
        const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid";

        return session.CreateQuery(hql)
            .SetString("uuid", uuid);
    }
}
```

FILE: AlertNoticeEntity_findByUuid.hql | HqlQuery
```sql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```

FILE: AlertNoticeEntity_findByHistoryIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertNoticeEntity_findByHistoryIdsQuery
{
    public static IQuery AlertNoticeEntity_findByHistoryIds(ISession session, IEnumerable<long> historyIds)
    {
        const string hql = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN (:historyIds)";

        return session.CreateQuery(hql)
            .SetParameterList("historyIds", historyIds, NHibernateUtil.Int64);
    }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.hql | HqlQuery
```sql
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN (:historyIds)
```

FILE: AlertTargetEntity_findAll.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllQuery
{
    public static IQuery AlertTargetEntity_findAll(ISession session)
    {
        const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget";

        return session.CreateQuery(hql);
    }
}
```

FILE: AlertTargetEntity_findAll.hql | HqlQuery
```sql
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntity_findAllGlobal.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findAllGlobalQuery
{
    public static IQuery AlertTargetEntity_findAllGlobal(ISession session)
    {
        const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1";

        return session.CreateQuery(hql);
    }
}
```

FILE: AlertTargetEntity_findAllGlobal.hql | HqlQuery
```sql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntity_findByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByNameQuery
{
    public static IQuery AlertTargetEntity_findByName(ISession session, string targetName)
    {
        const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName";

        return session.CreateQuery(hql)
            .SetString("targetName", targetName);
    }
}
```

FILE: AlertTargetEntity_findByName.hql | HqlQuery
```sql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```

FILE: AlertTargetEntity_findByIds.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using NHibernate;

namespace org.apache.ambari.server.orm.entities;

public static class AlertTargetEntity_findByIdsQuery
{
    public static IQuery AlertTargetEntity_findByIds(ISession session, IEnumerable<long> targetIds)
    {
        const string hql = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN (:targetIds)";

        return session.CreateQuery(hql)
            .SetParameterList("targetIds", targetIds, NHibernateUtil.Int64);
    }
}
```

FILE: AlertTargetEntity_findByIds.hql | HqlQuery
```sql
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN (:targetIds)
```

REPORT:
```json
{
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "A system reminder supplied by the interface with the user's e-mail address; ignored.",
    "A system prompt supplied by the interface with agent instructions (including a note on writing speed and time estimates), the working directory, platform and shell, the model name and the current date; not used for the translation, except the model name for this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from knowledge of NHibernate and EclipseLink alone.",
    "The Java package name is kept as the C# namespace, and the mapped properties keep the exact camelCase names of the Java fields.",
    "A query name such as 'AlertCurrentEntity.findAll' cannot be a C# identifier and 'findAll' alone is not unique, so the dot becomes an underscore: method AlertCurrentEntity_findAll in the static class AlertCurrentEntity_findAllQuery. Parameters stand in the order of their first appearance in the source query.",
    "Java wrapper types on NOT NULL columns become non-nullable C# value types; an identifier of 0 takes the place of null for an entity that is not saved yet.",
    "Numeric parameters are long; collection parameters are IEnumerable<long> or IEnumerable<string>. An empty collection is not supported, as the source query has no valid SQL for it on SQL Server either.",
    "VARCHAR and TEXT columns are mapped as AnsiString. The string parameters of the queries are bound as Unicode strings (SetString, NHibernateUtil.String), because the Microsoft JDBC driver sends strings as Unicode by default; comparisons then follow the same rules as in the source.",
    "The one-to-one associations with a join column are mapped as many-to-one. To-one associations and the collections declared EAGER are mapped with lazy=\"false\" and fetch=\"select\"; the other collections are lazy.",
    "Implicit joins over association paths are kept in HQL, where they are inner joins as in EclipseLink; all the foreign keys concerned are NOT NULL and constrained.",
    "Associations whose Java setter has side effects are mapped with field access, so that the C# setter keeps the side effects and loading does not run them, like the field access of the JPA entities.",
    "JPA cascade PERSIST is mapped as 'save-update,persist', because NHibernate's Save and SaveOrUpdate do not follow 'persist' alone; REMOVE is mapped as 'delete'.",
    "The @PreRemove callbacks are translated through NHibernate.Classic.ILifecycle.OnDelete, since the caller registers no event listener.",
    "The table generators are mapped as enhanced-table with the pooled-lo optimizer and increment 50, the default allocationSize of JPA. EclipseLink stores the last allocated value, whereas NHibernate uses the stored value as the first id of its block: if EclipseLink has already used the stored value as an id, the first insert through NHibernate after EclipseLink has allocated a block can collide with it. Raise the values in ambari_sequences by one before switching writers. The queries are not affected.",
    "The query-results-cache hints of AlertDefinitionEntity.findByName are left out: the query cache is off in the caller's configuration, and the hints do not define which rows match.",
    "The table alert_target_states is not mapped, because the input entities do not map it; ambari_sequences is used only by the id generators.",
    "Collection getters return the live set instead of an unmodifiable copy or view, and a collection that is not set is empty instead of null.",
    "Boolean helper methods of the Java entities are kept as virtual methods in PascalCase beside the mapped numeric properties; methods that are protected in Java are public virtual, so that the other entity classes can call them and NHibernate can proxy them.",
    "Equals tests with 'is' instead of comparing the exact runtime class, so that it also works with NHibernate proxies.",
    "Not-null settings follow the database: maintenance_state and scope are NOT NULL there although the annotations do not say so.",
    "The value that replaces {{schema}} is assumed to be a regular identifier that needs no quoting."
  ]
}
```