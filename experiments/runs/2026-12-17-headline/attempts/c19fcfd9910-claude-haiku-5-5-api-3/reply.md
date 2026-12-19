FILE: AlertCurrentEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.Lob;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * Represents the most recently received alert data for a given instance.
 */
@Entity
@Table(name = "alert_current", schema = "{{schema}}")
@TableGenerator(name = "alert_current_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_current_id_seq", initialValue = 0)
public class AlertCurrentEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_current_id_generator")
  @Column(name = "alert_id", nullable = false, updatable = false)
  private Long alertId;

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false, length = 10)
  private Long historyId;

  @Column(name = "definition_id", nullable = false, insertable = false, updatable = false, length = 10)
  private Long definitionId;

  @Column(name = "latest_timestamp", nullable = false)
  private Long latestTimestamp;

  // Rewritten: the enum MaintenanceState is not available; the column holds the constant's name, so a String reads the same rows.
  // Original: @Enumerated(value = EnumType.STRING) private MaintenanceState maintenanceState = MaintenanceState.OFF;
  @Column(name = "maintenance_state", length = 255)
  private String maintenanceState = "OFF";

  @Column(name = "original_timestamp", nullable = false)
  private Long originalTimestamp;

  @Lob
  @Column(name = "latest_text")
  private String latestText = null;

  @Column(name = "occurrences", nullable = false)
  private Long occurrences = Long.valueOf(1);

  // Rewritten: the enum AlertFirmness is not available; the column holds the constant's name, so a String reads the same rows.
  // Original: @Enumerated(value = EnumType.STRING) private AlertFirmness firmness = AlertFirmness.HARD;
  @Column(name = "firmness", nullable = false)
  private String firmness = "HARD";

  @OneToOne(cascade = { CascadeType.PERSIST, CascadeType.REFRESH })
  @JoinColumn(name = "history_id", unique = true, nullable = false)
  private AlertHistoryEntity alertHistory;

  @OneToOne
  @JoinColumn(name = "definition_id", unique = false, nullable = false)
  private AlertDefinitionEntity alertDefinition;

  public AlertCurrentEntity() {
  }

  public Long getAlertId() {
    return alertId;
  }

  public void setAlertId(Long alertId) {
    this.alertId = alertId;
  }

  public Long getHistoryId() {
    return historyId;
  }

  public void setHistoryId(Long historyId) {
    this.historyId = historyId;
  }

  public Long getDefinitionId() {
    return definitionId;
  }

  public void setDefinitionId(Long definitionId) {
    this.definitionId = definitionId;
  }

  public Long getLatestTimestamp() {
    return latestTimestamp;
  }

  public void setLatestTimestamp(Long latestTimestamp) {
    this.latestTimestamp = latestTimestamp;
  }

  // Original accessors typed MaintenanceState; the column is read as String.
  public String getMaintenanceState() {
    return maintenanceState;
  }

  public void setMaintenanceState(String maintenanceState) {
    this.maintenanceState = maintenanceState;
  }

  public Long getOriginalTimestamp() {
    return originalTimestamp;
  }

  public void setOriginalTimestamp(Long originalTimestamp) {
    this.originalTimestamp = originalTimestamp;
  }

  public String getLatestText() {
    return latestText;
  }

  public void setLatestText(String text) {
    latestText = text;
  }

  public Long getOccurrences() {
    return occurrences;
  }

  public void setOccurrences(long occurrences) {
    this.occurrences = occurrences;
  }

  // Original accessors typed AlertFirmness; the column is read as String.
  public String getFirmness() {
    return firmness;
  }

  public void setFirmness(String firmness) {
    this.firmness = firmness;
  }

  public AlertHistoryEntity getAlertHistory() {
    return alertHistory;
  }

  public void setAlertHistory(AlertHistoryEntity alertHistory) {
    this.alertHistory = alertHistory;
    historyId = alertHistory.getAlertId();
    alertDefinition = alertHistory.getAlertDefinition();
    definitionId = alertHistory.getAlertDefinitionId();
    latestText = alertHistory.getAlertText();
  }

  public AlertDefinitionEntity getAlertDefinition() {
    return alertDefinition;
  }

  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
    this.alertDefinition = alertDefinition;
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertCurrentEntity that = (AlertCurrentEntity) object;
    return Objects.equals(alertId, that.alertId)
        && Objects.equals(alertHistory, that.alertHistory);
  }

  @Override
  public int hashCode() {
    return Objects.hash(alertId, alertHistory);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder("AlertCurrentEntity{");
    buffer.append("alertId=").append(alertId);
    if (null != alertDefinition) {
      buffer.append(", name=").append(alertDefinition.getDefinitionName());
    }

    if (null != alertHistory) {
      buffer.append(", state=").append(alertHistory.getAlertState());
    }

    buffer.append(", latestTimestamp=").append(latestTimestamp);

    buffer.append("}");
    return buffer.toString();
  }
}
```

FILE: AlertDefinitionEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collections;
import java.util.HashSet;
import java.util.Iterator;
import java.util.Objects;
import java.util.Set;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Lob;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.PreRemove;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

/**
 * An alert definition: the template of every alert received from an agent.
 */
@Entity
@Table(name = "alert_definition", schema = "{{schema}}", uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "definition_name" }))
@TableGenerator(name = "alert_definition_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_definition_id_seq", initialValue = 0)
public class AlertDefinitionEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_definition_id_generator")
  @Column(name = "definition_id", nullable = false, updatable = false)
  private Long definitionId;

  @Lob
  @Basic
  @Column(name = "alert_source", nullable = false, length = 32672)
  private String source;

  @Column(name = "cluster_id", nullable = false)
  private Long clusterId;

  // Excerpt note: the association "clusterEntity" is left out: ClusterEntity is outside the excerpt, and the column it stands on is already read as clusterId.

  @Column(name = "component_name", length = 255)
  private String componentName;

  @Column(name = "definition_name", nullable = false, length = 255)
  private String definitionName;

  @Column(name = "label", nullable = true, length = 255)
  private String label;

  @Column(name = "help_url", nullable = true, length = 512)
  private String helpURL;

  @Lob
  @Basic
  @Column(name = "description", nullable = true, length = 32672)
  private String description;

  // Rewritten: the enum Scope is not available; the column holds the constant's name, so a String reads the same rows.
  // Original: @Enumerated(value = EnumType.STRING) private Scope scope;
  @Column(name = "scope", length = 255)
  private String scope;

  @Column(nullable = false)
  private Integer enabled = Integer.valueOf(1);

  @Column(nullable = false, length = 64)
  private String hash;

  @Column(name = "schedule_interval", nullable = false)
  private Integer scheduleInterval;

  @Column(name = "service_name", nullable = false, length = 255)
  private String serviceName;

  // Rewritten: the enum SourceType is not available; the column holds the constant's name, so a String reads the same rows.
  // Original: @Enumerated(value = EnumType.STRING) private SourceType sourceType;
  @Column(name = "source_type", nullable = false, length = 255)
  private String sourceType;

  @Column(name = "ignore_host", nullable = false)
  private Integer ignoreHost = Integer.valueOf(0);

  @Column(name = "repeat_tolerance", nullable = false)
  private Integer repeatTolerance = Integer.valueOf(1);

  @Column(name = "repeat_tolerance_enabled", nullable = false)
  private Short repeatToleranceEnabled = Short.valueOf((short) 0);

  @ManyToMany(mappedBy = "alertDefinitions", cascade = { CascadeType.PERSIST, CascadeType.MERGE, CascadeType.REFRESH })
  private Set<AlertGroupEntity> alertGroups;

  public AlertDefinitionEntity() {
  }

  public Long getDefinitionId() {
    return definitionId;
  }

  public void setDefinitionId(Long definitionId) {
    this.definitionId = definitionId;
  }

  public String getSource() {
    return source;
  }

  public void setSource(String alertSource) {
    source = alertSource;
  }

  public Long getClusterId() {
    return clusterId;
  }

  public void setClusterId(Long clusterId) {
    this.clusterId = clusterId;
  }

  public String getComponentName() {
    return componentName;
  }

  public void setComponentName(String componentName) {
    this.componentName = componentName;
  }

  // Original accessors typed Scope; the column is read as String.
  public String getScope() {
    return scope;
  }

  public void setScope(String scope) {
    this.scope = scope;
  }

  public String getDefinitionName() {
    return definitionName;
  }

  public void setDefinitionName(String definitionName) {
    this.definitionName = definitionName;
  }

  public boolean getEnabled() {
    return !Objects.equals(enabled, 0);
  }

  public void setEnabled(boolean enabled) {
    this.enabled = enabled ? Integer.valueOf(1) : Integer.valueOf(0);
  }

  public boolean isHostIgnored() {
    return !Objects.equals(ignoreHost, 0);
  }

  public void setHostIgnored(boolean ignoreHost) {
    this.ignoreHost = ignoreHost ? Integer.valueOf(1) : Integer.valueOf(0);
  }

  public String getHash() {
    return hash;
  }

  public void setHash(String hash) {
    this.hash = hash;
  }

  public Integer getScheduleInterval() {
    return scheduleInterval;
  }

  public void setScheduleInterval(Integer scheduleInterval) {
    this.scheduleInterval = scheduleInterval;
  }

  public String getServiceName() {
    return serviceName;
  }

  public void setServiceName(String serviceName) {
    this.serviceName = serviceName;
  }

  // Original accessors typed SourceType; the column is read as String.
  public String getSourceType() {
    return sourceType;
  }

  public void setSourceType(String sourceType) {
    this.sourceType = sourceType;
  }

  public Set<AlertGroupEntity> getAlertGroups() {
    return Collections.unmodifiableSet(alertGroups);
  }

  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
    this.alertGroups = alertGroups;
  }

  public void setLabel(String label) {
    this.label = label;
  }

  public String getLabel() {
    return label;
  }

  public String getHelpURL() {
    return helpURL;
  }

  public void setHelpURL(String helpURL) {
    this.helpURL = helpURL;
  }

  public String getDescription() {
    return description;
  }

  public void setDescription(String description) {
    this.description = description;
  }

  public int getRepeatTolerance() {
    return repeatTolerance;
  }

  public void setRepeatTolerance(int repeatTolerance) {
    this.repeatTolerance = repeatTolerance;
  }

  public boolean isRepeatToleranceEnabled() {
    return !Objects.equals(repeatToleranceEnabled, (short) 0);
  }

  public void setRepeatToleranceEnabled(boolean enabled) {
    repeatToleranceEnabled = enabled ? Short.valueOf((short) 1) : Short.valueOf((short) 0);
  }

  protected void addAlertGroup(AlertGroupEntity alertGroup) {
    if (null == alertGroups) {
      alertGroups = new HashSet<>();
    }

    alertGroups.add(alertGroup);
  }

  protected void removeAlertGroup(AlertGroupEntity alertGroup) {
    if (null != alertGroups && alertGroups.contains(alertGroup)) {
      alertGroups.remove(alertGroup);
    }
  }

  /**
   * Called before removal of this entity; removes the non-owning relationship between definitions and groups.
   */
  @PreRemove
  public void preRemove() {
    if (null == alertGroups || alertGroups.size() == 0) {
      return;
    }

    Iterator<AlertGroupEntity> iterator = alertGroups.iterator();
    while (iterator.hasNext()) {
      AlertGroupEntity group = iterator.next();
      iterator.remove();

      group.removeAlertDefinition(this);
    }
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertDefinitionEntity that = (AlertDefinitionEntity) object;

    if (null != definitionId) {
      return Objects.equals(definitionId, that.definitionId);
    }

    return Objects.equals(definitionId, that.definitionId)
        && Objects.equals(clusterId, that.clusterId)
        && Objects.equals(definitionName, that.definitionName);
  }

  @Override
  public int hashCode() {
    if (null != definitionId) {
      return definitionId.hashCode();
    }

    return Objects.hash(definitionId, clusterId, definitionName);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(definitionId);
    buffer.append(", name=").append(definitionName);
    buffer.append(", serviceName=").append(serviceName);
    buffer.append(", componentName=").append(componentName);
    buffer.append(", enabled=").append(enabled);
    buffer.append(", hash=").append(hash);
    buffer.append("}");
    return buffer.toString();
  }
}
```

FILE: AlertGroupEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collections;
import java.util.HashSet;
import java.util.Objects;
import java.util.Set;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.JoinTable;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

/**
 * Logical grouping of alert definitions.
 */
@Entity
@Table(name = "alert_group", schema = "{{schema}}", uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "group_name" }))
@TableGenerator(name = "alert_group_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_group_id_seq", initialValue = 0)
public class AlertGroupEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_group_id_generator")
  @Column(name = "group_id", nullable = false, updatable = false)
  private Long groupId;

  @Column(name = "cluster_id", nullable = false)
  private Long clusterId;

  @Column(name = "group_name", nullable = false, length = 255)
  private String groupName;

  @Column(name = "is_default", nullable = false)
  private Integer isDefault = Integer.valueOf(0);

  @Column(name = "service_name", nullable = true, length = 255)
  private String serviceName;

  @ManyToMany(cascade = CascadeType.MERGE)
  @JoinTable(
      name = "alert_grouping",
      schema = "{{schema}}",
      joinColumns = { @JoinColumn(name = "group_id", nullable = false) },
      inverseJoinColumns = { @JoinColumn(name = "definition_id", nullable = false) })
  private Set<AlertDefinitionEntity> alertDefinitions;

  @ManyToMany(fetch = FetchType.EAGER, cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  @JoinTable(
      name = "alert_group_target",
      schema = "{{schema}}",
      joinColumns = { @JoinColumn(name = "group_id", nullable = false) },
      inverseJoinColumns = { @JoinColumn(name = "target_id", nullable = false) })
  private Set<AlertTargetEntity> alertTargets;

  public Long getGroupId() {
    return groupId;
  }

  public void setGroupId(Long groupId) {
    this.groupId = groupId;
  }

  public Long getClusterId() {
    return clusterId;
  }

  public void setClusterId(Long clusterId) {
    this.clusterId = clusterId;
  }

  public String getGroupName() {
    return groupName;
  }

  public void setGroupName(String groupName) {
    this.groupName = groupName;
  }

  public boolean isDefault() {
    return isDefault == 0 ? false : true;
  }

  public void setDefault(boolean isDefault) {
    this.isDefault = isDefault == false ? 0 : 1;
  }

  public String getServiceName() {
    return serviceName;
  }

  public void setServiceName(String serviceName) {
    this.serviceName = serviceName;
  }

  public Set<AlertDefinitionEntity> getAlertDefinitions() {
    if (null == alertDefinitions) {
      alertDefinitions = new HashSet<>();
    }

    return Collections.unmodifiableSet(alertDefinitions);
  }

  public void setAlertDefinitions(Set<AlertDefinitionEntity> alertDefinitions) {
    if (null != this.alertDefinitions) {
      for (AlertDefinitionEntity definition : this.alertDefinitions) {
        definition.removeAlertGroup(this);
      }
    }

    this.alertDefinitions = alertDefinitions;

    if (null != alertDefinitions) {
      for (AlertDefinitionEntity definition : alertDefinitions) {
        definition.addAlertGroup(this);
      }
    }
  }

  public void addAlertDefinition(AlertDefinitionEntity definition) {
    if (null == alertDefinitions) {
      alertDefinitions = new HashSet<>();
    }

    alertDefinitions.add(definition);
    definition.addAlertGroup(this);
  }

  public void removeAlertDefinition(AlertDefinitionEntity definition) {
    if (null != alertDefinitions) {
      alertDefinitions.remove(definition);
    }

    definition.removeAlertGroup(this);
  }

  public Set<AlertTargetEntity> getAlertTargets() {
    if (null == alertTargets) {
      return Collections.emptySet();
    }

    return Collections.unmodifiableSet(alertTargets);
  }

  public void addAlertTarget(AlertTargetEntity alertTarget) {
    if (null == alertTargets) {
      alertTargets = new HashSet<>();
    }

    alertTargets.add(alertTarget);
    alertTarget.addAlertGroup(this);
  }

  public void removeAlertTarget(AlertTargetEntity alertTarget) {
    if (null != alertTargets) {
      alertTargets.remove(alertTarget);
    }

    alertTarget.removeAlertGroup(this);
  }

  public void setAlertTargets(Set<AlertTargetEntity> alertTargets) {
    if (null != this.alertTargets) {
      Set<AlertTargetEntity> copyOfAssociatedTargets = new HashSet<>(this.alertTargets);
      for (AlertTargetEntity target : copyOfAssociatedTargets) {
        target.removeAlertGroup(this);
      }
    }

    if (null != alertTargets) {
      for (AlertTargetEntity target : alertTargets) {
        target.addAlertGroup(this);
      }
    }

    this.alertTargets = alertTargets;
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertGroupEntity that = (AlertGroupEntity) object;

    if (null != groupId) {
      return Objects.equals(groupId, that.groupId);
    }

    return Objects.equals(groupId, that.groupId)
        && Objects.equals(clusterId, that.clusterId)
        && Objects.equals(groupName, that.groupName)
        && Objects.equals(serviceName, that.serviceName);
  }

  @Override
  public int hashCode() {
    if (null != groupId) {
      return groupId.hashCode();
    }

    return Objects.hash(groupId, clusterId, groupName, serviceName);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(groupId);
    buffer.append(", name=").append(groupName);
    buffer.append(", default=").append(isDefault);
    buffer.append("}");
    return buffer.toString();
  }
}
```

FILE: AlertHistoryEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.Lob;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * An instance of an alert state change that was received.
 */
@Entity
@Table(name = "alert_history", schema = "{{schema}}")
@TableGenerator(name = "alert_history_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_history_id_seq", initialValue = 0)
public class AlertHistoryEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_history_id_generator")
  @Column(name = "alert_id", nullable = false, updatable = false)
  private Long alertId;

  @Column(name = "alert_instance", length = 255)
  private String alertInstance;

  @Column(name = "alert_label", length = 1024)
  private String alertLabel;

  // Rewritten: the enum AlertState is not available; the column holds the constant's name, so a String reads the same rows.
  // Original: @Enumerated(value = EnumType.STRING) @Column(name = "alert_state", nullable = false, length = 255) private AlertState alertState;
  @Column(name = "alert_state", nullable = false, length = 255)
  private String alertState;

  @Lob
  @Column(name = "alert_text")
  private String alertText;

  @Column(name = "alert_timestamp", nullable = false)
  private Long alertTimestamp;

  @Column(name = "cluster_id", nullable = false)
  private Long clusterId;

  @Column(name = "component_name", length = 255)
  private String componentName;

  @Column(name = "host_name", length = 255)
  private String hostName;

  @Column(name = "service_name", nullable = false, length = 255)
  private String serviceName;

  @ManyToOne
  @JoinColumn(name = "alert_definition_id", nullable = false)
  private AlertDefinitionEntity alertDefinition;

  @Column(name = "alert_definition_id", nullable = false, insertable = false, updatable = false, length = 10)
  private Long alertDefinitionId;

  public AlertHistoryEntity() {
  }

  public Long getAlertId() {
    return alertId;
  }

  public void setAlertId(Long alertId) {
    this.alertId = alertId;
  }

  public String getAlertInstance() {
    return alertInstance;
  }

  public void setAlertInstance(String alertInstance) {
    this.alertInstance = alertInstance;
  }

  public String getAlertLabel() {
    return alertLabel;
  }

  public void setAlertLabel(String alertLabel) {
    this.alertLabel = alertLabel;
  }

  // Original accessors typed AlertState; the column is read as String.
  public String getAlertState() {
    return alertState;
  }

  public void setAlertState(String alertState) {
    this.alertState = alertState;
  }

  public String getAlertText() {
    return alertText;
  }

  public void setAlertText(String alertText) {
    this.alertText = alertText;
  }

  public Long getAlertTimestamp() {
    return alertTimestamp;
  }

  public void setAlertTimestamp(Long alertTimestamp) {
    this.alertTimestamp = alertTimestamp;
  }

  public Long getClusterId() {
    return clusterId;
  }

  public void setClusterId(Long clusterId) {
    this.clusterId = clusterId;
  }

  public String getComponentName() {
    return componentName;
  }

  public void setComponentName(String componentName) {
    this.componentName = componentName;
  }

  public String getHostName() {
    return hostName;
  }

  public void setHostName(String hostName) {
    this.hostName = hostName;
  }

  public String getServiceName() {
    return serviceName;
  }

  public void setServiceName(String serviceName) {
    this.serviceName = serviceName;
  }

  public AlertDefinitionEntity getAlertDefinition() {
    return alertDefinition;
  }

  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
    this.alertDefinition = alertDefinition;
    alertDefinitionId = alertDefinition.getDefinitionId();
  }

  public Long getAlertDefinitionId() {
    return alertDefinitionId;
  }

  public void setAlertDefinitionId(Long alertDefinitionId) {
    this.alertDefinitionId = alertDefinitionId;
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertHistoryEntity that = (AlertHistoryEntity) object;

    if (null != alertId) {
      return Objects.equals(alertId, that.alertId);
    }

    return Objects.equals(alertId, that.alertId)
        && Objects.equals(clusterId, that.clusterId)
        && Objects.equals(alertInstance, that.alertInstance)
        && Objects.equals(alertLabel, that.alertLabel)
        && Objects.equals(alertState, that.alertState)
        && Objects.equals(alertText, that.alertText)
        && Objects.equals(alertTimestamp, that.alertTimestamp)
        && Objects.equals(serviceName, that.serviceName)
        && Objects.equals(componentName, that.componentName)
        && Objects.equals(hostName, that.hostName)
        && Objects.equals(alertDefinition, that.alertDefinition);
  }

  @Override
  public int hashCode() {
    if (null != alertId) {
      return alertId.hashCode();
    }

    return Objects.hash(alertId, clusterId, alertInstance, alertLabel, alertState, alertText,
        alertTimestamp, serviceName, componentName, hostName, alertDefinition);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(alertId);
    buffer.append(", serviceName=").append(serviceName);
    buffer.append(", componentName=").append(componentName);
    buffer.append(", state=").append(alertState);
    buffer.append(", label=").append(alertLabel);
    buffer.append("}");
    return buffer.toString();
  }

  public int getAlertDefinitionHash() {
    return this.getAlertDefinition().hashCode();
  }
}
```

FILE: AlertNoticeEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * The need to dispatch a notification to an alert target.
 */
@Entity
@Table(name = "alert_notice", schema = "{{schema}}")
@TableGenerator(name = "alert_notice_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_notice_id_seq", initialValue = 0)
public class AlertNoticeEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_notice_id_generator")
  @Column(name = "notification_id", nullable = false, updatable = false)
  private Long notificationId;

  // Rewritten: the enum NotificationState is not available; the column holds the constant's name, so a String reads the same rows.
  // Original: @Enumerated(value = EnumType.STRING) @Column(name = "notify_state", nullable = false, length = 255) private NotificationState notifyState;
  @Column(name = "notify_state", nullable = false, length = 255)
  private String notifyState;

  @Basic
  @Column(nullable = false, length = 64, unique = true)
  private String uuid;

  @ManyToOne
  @JoinColumn(name = "history_id", nullable = false)
  private AlertHistoryEntity alertHistory;

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false, length = 10)
  private Long historyId;

  @ManyToOne(cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  @JoinColumn(name = "target_id", nullable = false)
  private AlertTargetEntity alertTarget;

  public AlertNoticeEntity() {
  }

  public Long getNotificationId() {
    return notificationId;
  }

  public void setNotificationId(Long notificationId) {
    this.notificationId = notificationId;
  }

  // Original accessors typed NotificationState; the column is read as String.
  public String getNotifyState() {
    return notifyState;
  }

  public void setNotifyState(String notifyState) {
    this.notifyState = notifyState;
  }

  public String getUuid() {
    return uuid;
  }

  public void setUuid(String uuid) {
    this.uuid = uuid;
  }

  public AlertHistoryEntity getAlertHistory() {
    return alertHistory;
  }

  public void setAlertHistory(AlertHistoryEntity alertHistory) {
    this.alertHistory = alertHistory;
    historyId = alertHistory.getAlertId();
  }

  public Long getHistoryId() {
    return historyId;
  }

  public void setHistoryId(Long historyId) {
    this.historyId = historyId;
  }

  public AlertTargetEntity getAlertTarget() {
    return alertTarget;
  }

  public void setAlertTarget(AlertTargetEntity alertTarget) {
    this.alertTarget = alertTarget;
    alertTarget.addAlertNotice(this);
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertNoticeEntity that = (AlertNoticeEntity) object;
    return Objects.equals(uuid, that.uuid);
  }

  @Override
  public int hashCode() {
    return null != uuid ? uuid.hashCode() : 0;
  }
}
```

FILE: AlertTargetEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.ArrayList;
import java.util.Collections;
import java.util.HashSet;
import java.util.List;
import java.util.Objects;
import java.util.Set;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Lob;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.OneToMany;
import jakarta.persistence.PreRemove;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

/**
 * An audience that receives dispatches when an alert is triggered.
 */
@Entity
@Table(name = "alert_target", schema = "{{schema}}")
@TableGenerator(name = "alert_target_id_generator", schema = "{{schema}}", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_target_id_seq", initialValue = 0)
public class AlertTargetEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_target_id_generator")
  @Column(name = "target_id", nullable = false, updatable = false)
  private Long targetId;

  @Column(length = 1024)
  private String description;

  @Column(name = "notification_type", nullable = false, length = 64)
  private String notificationType;

  @Lob
  @Basic
  @Column(length = 32672)
  private String properties;

  @Column(name = "target_name", unique = true, nullable = false, length = 255)
  private String targetName;

  @Column(name = "is_global", nullable = false, length = 1)
  private Short isGlobal = Short.valueOf((short) 0);

  @Column(name = "is_enabled", nullable = false, length = 1)
  private Short isEnabled = Short.valueOf((short) 1);

  @ManyToMany(
      fetch = FetchType.EAGER,
      mappedBy = "alertTargets",
      cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  private Set<AlertGroupEntity> alertGroups;

  // Excerpt note: the element collection "alertStates" (@ElementCollection Set<AlertState> over alert_target_states) is left out: its collection table is not a column of this entity's table, and its element is an enum outside the excerpt.

  @OneToMany(cascade = CascadeType.REMOVE, mappedBy = "alertTarget")
  private List<AlertNoticeEntity> alertNotices;

  public Long getTargetId() {
    return targetId;
  }

  public void setTargetId(Long targetId) {
    this.targetId = targetId;
  }

  public String getDescription() {
    return description;
  }

  public void setDescription(String description) {
    this.description = description;
  }

  public String getNotificationType() {
    return notificationType;
  }

  public void setNotificationType(String notificationType) {
    this.notificationType = notificationType;
  }

  public String getProperties() {
    return properties;
  }

  public void setProperties(String properties) {
    this.properties = properties;
  }

  public String getTargetName() {
    return targetName;
  }

  public void setTargetName(String targetName) {
    this.targetName = targetName;
  }

  public boolean isGlobal() {
    return isGlobal == 0 ? false : true;
  }

  public void setGlobal(boolean isGlobal) {
    this.isGlobal = isGlobal ? (short) 1 : (short) 0;
  }

  public boolean isEnabled() {
    return isEnabled == 0 ? false : true;
  }

  public void setEnabled(boolean isEnabled) {
    this.isEnabled = isEnabled ? (short) 1 : (short) 0;
  }

  // Excerpt note: getAlertStates and setAlertStates are left out with the element collection they access.

  public Set<AlertGroupEntity> getAlertGroups() {
    if (null == alertGroups) {
      return Collections.emptySet();
    }

    return Collections.unmodifiableSet(new HashSet<>(alertGroups));
  }

  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
    Set<AlertGroupEntity> groups = getAlertGroups();
    for (AlertGroupEntity group : groups) {
      group.removeAlertTarget(this);
    }

    this.alertGroups = alertGroups;

    if (null != alertGroups) {
      for (AlertGroupEntity group : alertGroups) {
        group.addAlertTarget(this);
      }
    }
  }

  protected void addAlertGroup(AlertGroupEntity alertGroup) {
    if (null == alertGroups) {
      alertGroups = new HashSet<>();
    }

    alertGroups.add(alertGroup);
  }

  protected void removeAlertGroup(AlertGroupEntity alertGroup) {
    if (null != alertGroups) {
      alertGroups.remove(alertGroup);
    }
  }

  protected void addAlertNotice(AlertNoticeEntity notice) {
    if (null == alertNotices) {
      alertNotices = new ArrayList<>();
    }

    alertNotices.add(notice);
  }

  public List<AlertNoticeEntity> getAlertNotices() {
    return alertNotices;
  }

  public void setAlertNotices(List<AlertNoticeEntity> alertNotices) {
    this.alertNotices = alertNotices;
  }

  /**
   * Called before removal of this entity; removes the non-owning relationship between targets and groups.
   */
  @PreRemove
  public void preRemove() {
    Set<AlertGroupEntity> groups = getAlertGroups();
    if (!groups.isEmpty()) {
      for (AlertGroupEntity group : groups) {
        group.removeAlertTarget(this);
      }
    }
  }

  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertTargetEntity that = (AlertTargetEntity) object;

    if (null != targetId) {
      return Objects.equals(targetId, that.targetId);
    }

    return Objects.equals(targetId, that.targetId)
        && Objects.equals(targetName, that.targetName)
        && Objects.equals(notificationType, that.notificationType)
        && Objects.equals(isEnabled, that.isEnabled)
        && Objects.equals(description, that.description)
        && Objects.equals(isGlobal, that.isGlobal);
  }

  @Override
  public int hashCode() {
    if (null != targetId) {
      return targetId.hashCode();
    }

    return Objects.hash(targetId, targetName, notificationType, isEnabled, description, isGlobal);
  }

  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(targetId);
    buffer.append(", name=").append(targetName);
    buffer.append("}");
    return buffer.toString();
  }
}
```

FILE: AlertCurrentEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindAll {
  public static TypedQuery<AlertCurrentEntity> findAll(EntityManager em) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert", AlertCurrentEntity.class);
  }
}
```

FILE: AlertCurrentEntityFindAll.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntityFindByCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByCluster {
  public static TypedQuery<AlertCurrentEntity> findByCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId",
        AlertCurrentEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByCluster.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntityFindByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByDefinitionId {
  public static TypedQuery<AlertCurrentEntity> findByDefinitionId(EntityManager em, Long definitionId) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId",
        AlertCurrentEntity.class);
    query.setParameter("definitionId", definitionId);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByDefinitionId.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntityFindByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByService {
  public static TypedQuery<AlertCurrentEntity> findByService(EntityManager em, Long clusterId, String serviceName, Collection<String> inlist) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist",
        AlertCurrentEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("serviceName", serviceName);
    query.setParameter("inlist", inlist);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByService.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist
```

FILE: AlertCurrentEntityFindByHostAndName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHostAndName {
  public static TypedQuery<AlertCurrentEntity> findByHostAndName(EntityManager em, Long clusterId, String definitionName, String hostName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName",
        AlertCurrentEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("definitionName", definitionName);
    query.setParameter("hostName", hostName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByHostAndName.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByNameAndNoHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByNameAndNoHost {
  public static TypedQuery<AlertCurrentEntity> findByNameAndNoHost(EntityManager em, Long clusterId, String definitionName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL",
        AlertCurrentEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("definitionName", definitionName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntityFindByHostComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHostComponent {
  public static TypedQuery<AlertCurrentEntity> findByHostComponent(EntityManager em, String serviceName, String componentName, String hostName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName",
        AlertCurrentEntity.class);
    query.setParameter("serviceName", serviceName);
    query.setParameter("componentName", componentName);
    query.setParameter("hostName", hostName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByHostComponent.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByHost {
  public static TypedQuery<AlertCurrentEntity> findByHost(EntityManager em, String hostName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName",
        AlertCurrentEntity.class);
    query.setParameter("hostName", hostName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByHost.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntityFindByServiceName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindByServiceName {
  public static TypedQuery<AlertCurrentEntity> findByServiceName(EntityManager em, String serviceName) {
    TypedQuery<AlertCurrentEntity> query = em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName",
        AlertCurrentEntity.class);
    query.setParameter("serviceName", serviceName);
    return query;
  }
}
```

FILE: AlertCurrentEntityFindByServiceName.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntityFindDisabled.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntityFindDisabled {
  public static TypedQuery<AlertCurrentEntity> findDisabled(EntityManager em) {
    return em.createQuery(
        "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0",
        AlertCurrentEntity.class);
  }
}
```

FILE: AlertCurrentEntityFindDisabled.jpql | JpqlQuery
```text
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAll {
  public static TypedQuery<AlertDefinitionEntity> findAll(EntityManager em) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad", AlertDefinitionEntity.class);
  }
}
```

FILE: AlertDefinitionEntityFindAll.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAllInCluster {
  public static TypedQuery<AlertDefinitionEntity> findAllInCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId",
        AlertDefinitionEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindAllInCluster.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindAllEnabledInCluster {
  public static TypedQuery<AlertDefinitionEntity> findAllEnabledInCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1",
        AlertDefinitionEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntityFindByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByName {
  public static TypedQuery<AlertDefinitionEntity> findByName(EntityManager em, String definitionName, Long clusterId) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId",
        AlertDefinitionEntity.class);
    query.setParameter("definitionName", definitionName);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindByName.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByService {
  public static TypedQuery<AlertDefinitionEntity> findByService(EntityManager em, String serviceName, Long clusterId) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId",
        AlertDefinitionEntity.class);
    query.setParameter("serviceName", serviceName);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindByService.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByServiceAndComponent {
  public static TypedQuery<AlertDefinitionEntity> findByServiceAndComponent(EntityManager em, String serviceName, String componentName, Long clusterId) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId",
        AlertDefinitionEntity.class);
    query.setParameter("serviceName", serviceName);
    query.setParameter("componentName", componentName);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindByIds {
  public static TypedQuery<AlertDefinitionEntity> findByIds(EntityManager em, Collection<Long> definitionIds) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds",
        AlertDefinitionEntity.class);
    query.setParameter("definitionIds", definitionIds);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindByIds.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
```

FILE: AlertDefinitionEntityFindBySourceType.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntityFindBySourceType {
  public static TypedQuery<AlertDefinitionEntity> findBySourceType(EntityManager em, Long clusterId, String sourceType) {
    TypedQuery<AlertDefinitionEntity> query = em.createQuery(
        "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType",
        AlertDefinitionEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("sourceType", sourceType);
    return query;
  }
}
```

FILE: AlertDefinitionEntityFindBySourceType.jpql | JpqlQuery
```text
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```

FILE: AlertGroupEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindAll {
  public static TypedQuery<AlertGroupEntity> findAll(EntityManager em) {
    return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup", AlertGroupEntity.class);
  }
}
```

FILE: AlertGroupEntityFindAll.jpql | JpqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindAllInCluster {
  public static TypedQuery<AlertGroupEntity> findAllInCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertGroupEntity> query = em.createQuery(
        "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId",
        AlertGroupEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertGroupEntityFindAllInCluster.jpql | JpqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindByNameInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindByNameInCluster {
  public static TypedQuery<AlertGroupEntity> findByNameInCluster(EntityManager em, String groupName, Long clusterId) {
    TypedQuery<AlertGroupEntity> query = em.createQuery(
        "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId",
        AlertGroupEntity.class);
    query.setParameter("groupName", groupName);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertGroupEntityFindByNameInCluster.jpql | JpqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntityFindServiceDefaultGroup.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindServiceDefaultGroup {
  public static TypedQuery<AlertGroupEntity> findServiceDefaultGroup(EntityManager em, Long clusterId, String serviceName) {
    TypedQuery<AlertGroupEntity> query = em.createQuery(
        "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1",
        AlertGroupEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("serviceName", serviceName);
    return query;
  }
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.jpql | JpqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```

FILE: AlertGroupEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntityFindByIds {
  public static TypedQuery<AlertGroupEntity> findByIds(EntityManager em, Collection<Long> groupIds) {
    TypedQuery<AlertGroupEntity> query = em.createQuery(
        "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds",
        AlertGroupEntity.class);
    query.setParameter("groupIds", groupIds);
    return query;
  }
}
```

FILE: AlertGroupEntityFindByIds.jpql | JpqlQuery
```text
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
```

FILE: AlertHistoryEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAll {
  public static TypedQuery<AlertHistoryEntity> findAll(EntityManager em) {
    return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory", AlertHistoryEntity.class);
  }
}
```

FILE: AlertHistoryEntityFindAll.jpql | JpqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntityFindAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInCluster {
  public static TypedQuery<AlertHistoryEntity> findAllInCluster(EntityManager em, Long clusterId) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInCluster.jpql | JpqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntityFindAllInClusterWithState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterWithState {
  public static TypedQuery<AlertHistoryEntity> findAllInClusterWithState(EntityManager em, Long clusterId, Collection<String> alertStates) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("alertStates", alertStates);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.jpql | JpqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterBetweenDates {
  public static TypedQuery<AlertHistoryEntity> findAllInClusterBetweenDates(EntityManager em, Long clusterId, Long startDate, Long endDate) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("startDate", startDate);
    query.setParameter("endDate", endDate);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.jpql | JpqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterBeforeDate {
  public static TypedQuery<AlertHistoryEntity> findAllInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("beforeDate", beforeDate);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.jpql | JpqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntityFindAllIdsInClusterBeforeDate {
  public static Query findAllIdsInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
    Query query = em.createQuery(
        "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate");
    query.setParameter("clusterId", clusterId);
    query.setParameter("beforeDate", beforeDate);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.jpql | JpqlQuery
```text
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntityFindAllInClusterAfterDate {
  public static TypedQuery<AlertHistoryEntity> findAllInClusterAfterDate(EntityManager em, Long clusterId, Long afterDate) {
    TypedQuery<AlertHistoryEntity> query = em.createQuery(
        "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate",
        AlertHistoryEntity.class);
    query.setParameter("clusterId", clusterId);
    query.setParameter("afterDate", afterDate);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.jpql | JpqlQuery
```text
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntityFindHistoryIdsByDefinitionId {
  public static Query findHistoryIdsByDefinitionId(EntityManager em, Long definitionId) {
    Query query = em.createQuery(
        "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId");
    query.setParameter("definitionId", definitionId);
    return query;
  }
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.jpql | JpqlQuery
```text
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```

FILE: AlertNoticeEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindAll {
  public static TypedQuery<AlertNoticeEntity> findAll(EntityManager em) {
    return em.createQuery("SELECT notice FROM AlertNoticeEntity notice", AlertNoticeEntity.class);
  }
}
```

FILE: AlertNoticeEntityFindAll.jpql | JpqlQuery
```text
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntityFindByState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindByState {
  public static TypedQuery<AlertNoticeEntity> findByState(EntityManager em, String notifyState) {
    TypedQuery<AlertNoticeEntity> query = em.createQuery(
        "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId",
        AlertNoticeEntity.class);
    query.setParameter("notifyState", notifyState);
    return query;
  }
}
```

FILE: AlertNoticeEntityFindByState.jpql | JpqlQuery
```text
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState ORDER BY notice.notificationId
```

FILE: AlertNoticeEntityFindByUuid.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindByUuid {
  public static TypedQuery<AlertNoticeEntity> findByUuid(EntityManager em, String uuid) {
    TypedQuery<AlertNoticeEntity> query = em.createQuery(
        "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid",
        AlertNoticeEntity.class);
    query.setParameter("uuid", uuid);
    return query;
  }
}
```

FILE: AlertNoticeEntityFindByUuid.jpql | JpqlQuery
```text
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```

FILE: AlertNoticeEntityFindByHistoryIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntityFindByHistoryIds {
  public static TypedQuery<AlertNoticeEntity> findByHistoryIds(EntityManager em, Collection<Long> historyIds) {
    TypedQuery<AlertNoticeEntity> query = em.createQuery(
        "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds",
        AlertNoticeEntity.class);
    query.setParameter("historyIds", historyIds);
    return query;
  }
}
```

FILE: AlertNoticeEntityFindByHistoryIds.jpql | JpqlQuery
```text
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
```

FILE: AlertTargetEntityFindAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindAll {
  public static TypedQuery<AlertTargetEntity> findAll(EntityManager em) {
    return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget", AlertTargetEntity.class);
  }
}
```

FILE: AlertTargetEntityFindAll.jpql | JpqlQuery
```text
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntityFindAllGlobal.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindAllGlobal {
  public static TypedQuery<AlertTargetEntity> findAllGlobal(EntityManager em) {
    return em.createQuery(
        "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1",
        AlertTargetEntity.class);
  }
}
```

FILE: AlertTargetEntityFindAllGlobal.jpql | JpqlQuery
```text
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntityFindByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindByName {
  public static TypedQuery<AlertTargetEntity> findByName(EntityManager em, String targetName) {
    TypedQuery<AlertTargetEntity> query = em.createQuery(
        "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName",
        AlertTargetEntity.class);
    query.setParameter("targetName", targetName);
    return query;
  }
}
```

FILE: AlertTargetEntityFindByName.jpql | JpqlQuery
```text
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```

FILE: AlertTargetEntityFindByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntityFindByIds {
  public static TypedQuery<AlertTargetEntity> findByIds(EntityManager em, Collection<Long> targetIds) {
    TypedQuery<AlertTargetEntity> query = em.createQuery(
        "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds",
        AlertTargetEntity.class);
    query.setParameter("targetIds", targetIds);
    return query;
  }
}
```

FILE: AlertTargetEntityFindByIds.jpql | JpqlQuery
```text
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
```

REPORT:
```json
{
  "model": "Claude (Anthropic); exact model version not stated",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The entity package is org.apache.ambari.server.orm.entities, the namespace of the input; the query classes live in the same package.",
    "Every @Table, @TableGenerator and @JoinTable carries schema = \"{{schema}}\"; no JoinColumn or Column carries a schema.",
    "The entity-level @NamedQueries annotations are dropped; each named query is delivered as a query class (method named after the query suffix) plus a .jpql file, so the names are kept in the method and file names. The EclipseLink hints (query-results-cache, ignore-null, size) on AlertDefinitionEntity.findByName have no Hibernate counterpart and are not carried over.",
    "Six named queries that write (bulk delete) are not translated, as the input's notes say: AlertCurrentEntity.removeByHistoryId, removeByHistoryIds, removeByDefinitionId; AlertHistoryEntity.removeByDefinitionId, removeInClusterBeforeDate; AlertNoticeEntity.removeByHistoryIds. Two read queries the input also leaves out (AlertDefinitionEntity.findByServiceMaster, AlertGroupEntity.findByAssociatedDefinition) are not translated either.",
    "Thirty-nine read queries are translated: 10 in AlertCurrentEntity, 8 in AlertDefinitionEntity, 5 in AlertGroupEntity, 8 in AlertHistoryEntity, 4 in AlertNoticeEntity, 4 in AlertTargetEntity.",
    "Query class names are the entity name plus the query name suffix (for example AlertCurrentEntityFindByCluster); the JPQL file carries the same base name, because the method names repeat across entities and the Java class must be named after its file. Method names are the query name suffixes with a lower-case first letter.",
    "Projection queries (AlertHistoryEntity.findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId) return jakarta.persistence.Query, as the rule for projections requires.",
    "Parameter types: ids, timestamps and enabled/definition ids are Long; names, states, scopes and source types are String; IN-list parameters are Collection of the element type. The scope column is String, so the inlist of findByService is Collection<String>.",
    "Column-typed enum fields (maintenanceState, firmness, alertState, notifyState, scope, sourceType) stay String with String accessors, as the input rewrote them.",
    "The commons-lang3 EqualsBuilder is replaced with java.util.Objects; the Guava ImmutableSet in AlertTargetEntity.getAlertGroups is replaced with Collections.unmodifiableSet over a copy. Imports of the Apache enum types are removed, since those types are not on the class path.",
    "AlertCurrentEntity had a mapped field alertDefinition without accessors; a getter and setter were added so that every mapped field has them.",
    "The alertStates element collection of AlertTargetEntity and its accessors remain out, as in the input; they are not translated.",
    "The Java 'occurrences' setter keeps its primitive long parameter, as in the input.",
    "Entity names, field names and column names are unchanged; the id generators keep EclipseLink's table-generator settings (ambari_sequences, pkColumnValue, initialValue 0), with Hibernate's default allocation size.",
    "No native SQL is used, so no SqlQuery file is produced.",
    "Named-query JPQL whitespace is normalised to single spaces; the text is otherwise identical to the input."
  ]
}
```