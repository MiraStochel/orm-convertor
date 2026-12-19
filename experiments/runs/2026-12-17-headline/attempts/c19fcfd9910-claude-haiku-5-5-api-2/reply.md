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
 * Most recently received alert for a given instance.
 * The named queries of the source are in the AlertCurrentEntity_*.java query files.
 */
@Entity
@Table(name = "alert_current", schema = "{{schema}}")
@TableGenerator(name = "alert_current_id_generator", table = "ambari_sequences", schema = "{{schema}}", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_current_id_seq", initialValue = 0)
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

  // Excerpt note: rewritten. The enum MaintenanceState is not part of the excerpt; the column holds the constant's name (EnumType.STRING), so a String reads the same rows. The project wrote:
  //   @Column(name = "maintenance_state", length = 255)
  //   @Enumerated(value = EnumType.STRING)
  //   private MaintenanceState maintenanceState = MaintenanceState.OFF;
  @Column(name = "maintenance_state", length = 255)
  private String maintenanceState = "OFF";

  @Column(name = "original_timestamp", nullable = false)
  private Long originalTimestamp;

  @Lob
  @Column(name = "latest_text")
  private String latestText = null;

  @Column(name = "occurrences", nullable = false)
  private Long occurrences = Long.valueOf(1);

  // Excerpt note: rewritten. The enum AlertFirmness is not part of the excerpt; the column holds the constant's name (EnumType.STRING), so a String reads the same rows. The project wrote:
  //   @Column(name = "firmness", nullable = false)
  //   @Enumerated(value = EnumType.STRING)
  //   private AlertFirmness firmness = AlertFirmness.HARD;
  @Column(name = "firmness", nullable = false)
  private String firmness = "HARD";

  /** Unidirectional one-to-one association to AlertHistoryEntity. */
  @OneToOne(cascade = { CascadeType.PERSIST, CascadeType.REFRESH })
  @JoinColumn(name = "history_id", unique = true, nullable = false)
  private AlertHistoryEntity alertHistory;

  /** Unidirectional one-to-one association to AlertDefinitionEntity. */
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

  // Excerpt note: rewritten with the column; the project typed the accessors MaintenanceState.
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

  // Excerpt note: rewritten with the column; the project typed the accessors AlertFirmness.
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
 * An alert that needs to run in the system.
 * The named queries of the source are in the AlertDefinitionEntity_*.java query files.
 */
@Entity
@Table(name = "alert_definition", schema = "{{schema}}", uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "definition_name" }))
@TableGenerator(name = "alert_definition_id_generator", table = "ambari_sequences", schema = "{{schema}}", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_definition_id_seq", initialValue = 0)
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

  // Excerpt note: the association "clusterEntity" is left out: ClusterEntity is not part of the excerpt, and the column it stands on is already read as clusterId.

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

  // Excerpt note: rewritten. The enum Scope is not part of the excerpt; the column holds the constant's name (EnumType.STRING), so a String reads the same rows. The project wrote:
  //   @Column(name = "scope", length = 255)
  //   @Enumerated(value = EnumType.STRING)
  //   private Scope scope;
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

  // Excerpt note: rewritten. The enum SourceType is not part of the excerpt; the column holds the constant's name (EnumType.STRING), so a String reads the same rows. The project wrote:
  //   @Column(name = "source_type", nullable = false, length = 255)
  //   @Enumerated(value = EnumType.STRING)
  //   private SourceType sourceType;
  @Column(name = "source_type", nullable = false, length = 255)
  private String sourceType;

  @Column(name = "ignore_host", nullable = false)
  private Integer ignoreHost = Integer.valueOf(0);

  @Column(name = "repeat_tolerance", nullable = false)
  private Integer repeatTolerance = Integer.valueOf(1);

  @Column(name = "repeat_tolerance_enabled", nullable = false)
  private Short repeatToleranceEnabled = Short.valueOf((short) 0);

  /** Bi-directional many-to-many association to AlertGroupEntity. */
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

  // Excerpt note: rewritten with the column; the project typed the accessors Scope.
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

  // Excerpt note: rewritten with the column; the project typed the accessors SourceType.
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
    repeatToleranceEnabled = Short.valueOf(enabled ? (short) 1 : (short) 0);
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

  /** Removes the non-owning relationship between definitions and groups before removal. */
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
 * Logical grouping of AlertDefinitionEntity objects.
 * The named queries of the source are in the AlertGroupEntity_*.java query files.
 */
@Entity
@Table(
    name = "alert_group",
    schema = "{{schema}}",
    uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "group_name" }))
@TableGenerator(
    name = "alert_group_id_generator",
    table = "ambari_sequences",
    schema = "{{schema}}",
    pkColumnName = "sequence_name",
    valueColumnName = "sequence_value",
    pkColumnValue = "alert_group_id_seq",
    initialValue = 0)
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

  /** Bi-directional many-to-many association to AlertDefinitionEntity. */
  @ManyToMany(cascade = CascadeType.MERGE)
  @JoinTable(
      name = "alert_grouping",
      schema = "{{schema}}",
      joinColumns = { @JoinColumn(name = "group_id", nullable = false) },
      inverseJoinColumns = { @JoinColumn(name = "definition_id", nullable = false) })
  private Set<AlertDefinitionEntity> alertDefinitions;

  /** Unidirectional many-to-many association to AlertTargetEntity. */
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
    this.isDefault = isDefault ? Integer.valueOf(1) : Integer.valueOf(0);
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
 * The named queries of the source are in the AlertHistoryEntity_*.java query files.
 */
@Entity
@Table(name = "alert_history", schema = "{{schema}}")
@TableGenerator(name = "alert_history_id_generator", table = "ambari_sequences", schema = "{{schema}}", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_history_id_seq", initialValue = 0)
public class AlertHistoryEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_history_id_generator")
  @Column(name = "alert_id", nullable = false, updatable = false)
  private Long alertId;

  @Column(name = "alert_instance", length = 255)
  private String alertInstance;

  @Column(name = "alert_label", length = 1024)
  private String alertLabel;

  // Excerpt note: rewritten. The enum AlertState is not part of the excerpt; the column holds the constant's name (EnumType.STRING), so a String reads the same rows. The project wrote:
  //   @Enumerated(value = EnumType.STRING)
  //   @Column(name = "alert_state", nullable = false, length = 255)
  //   private AlertState alertState;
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

  /** Unidirectional many-to-one association to AlertDefinitionEntity. */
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

  // Excerpt note: rewritten with the column; the project typed the accessors AlertState.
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
 * The need to dispatch a notification to an AlertTargetEntity.
 * The named queries of the source are in the AlertNoticeEntity_*.java query files.
 */
@Entity
@Table(name = "alert_notice", schema = "{{schema}}")
@TableGenerator(name = "alert_notice_id_generator", table = "ambari_sequences", schema = "{{schema}}", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_notice_id_seq", initialValue = 0)
public class AlertNoticeEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_notice_id_generator")
  @Column(name = "notification_id", nullable = false, updatable = false)
  private Long notificationId;

  // Excerpt note: rewritten. The enum NotificationState is not part of the excerpt; the column holds the constant's name (EnumType.STRING), so a String reads the same rows. The project wrote:
  //   @Enumerated(value = EnumType.STRING)
  //   @Column(name = "notify_state", nullable = false, length = 255)
  //   private NotificationState notifyState;
  @Column(name = "notify_state", nullable = false, length = 255)
  private String notifyState;

  @Basic
  @Column(nullable = false, length = 64, unique = true)
  private String uuid;

  /** Many-to-one association to AlertHistoryEntity. */
  @ManyToOne
  @JoinColumn(name = "history_id", nullable = false)
  private AlertHistoryEntity alertHistory;

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false, length = 10)
  private Long historyId;

  /** Many-to-one association to AlertTargetEntity. */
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

  // Excerpt note: rewritten with the column; the project typed the accessors NotificationState.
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
 * Audience that receives dispatches when an alert is triggered.
 * The named queries of the source are in the AlertTargetEntity_*.java query files.
 */
@Entity
@Table(name = "alert_target", schema = "{{schema}}")
@TableGenerator(
    name = "alert_target_id_generator",
    table = "ambari_sequences",
    schema = "{{schema}}",
    pkColumnName = "sequence_name",
    valueColumnName = "sequence_value",
    pkColumnValue = "alert_target_id_seq",
    initialValue = 0)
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

  /** Bi-directional many-to-many association to AlertGroupEntity. */
  @ManyToMany(
      fetch = FetchType.EAGER,
      mappedBy = "alertTargets",
      cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  private Set<AlertGroupEntity> alertGroups;

  // Excerpt note: the element collection "alertStates" (@ElementCollection Set<AlertState> over alert_target_states) is left out: a collection table is not a column of this entity's table, and its element is an enum outside the excerpt. getAlertStates and setAlertStates are left out with it.

  /** Bi-directional one-to-many association to AlertNoticeEntity. */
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
    this.isGlobal = isGlobal ? Short.valueOf((short) 1) : Short.valueOf((short) 0);
  }

  public boolean isEnabled() {
    return isEnabled == 0 ? false : true;
  }

  public void setEnabled(boolean isEnabled) {
    this.isEnabled = isEnabled ? Short.valueOf((short) 1) : Short.valueOf((short) 0);
  }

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

  /** Removes the non-owning relationship between targets and groups before removal. */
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

FILE: AlertCurrentEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findAll {
  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findAll(EntityManager em) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert", AlertCurrentEntity.class);
  }
}
```

FILE: AlertCurrentEntity_findAll.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert
```

FILE: AlertCurrentEntity_findByCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByCluster {
  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByCluster(EntityManager em, Long clusterId) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId", AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertCurrentEntity_findByCluster.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId
```

FILE: AlertCurrentEntity_findByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByDefinitionId {
  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByDefinitionId(EntityManager em, Long definitionId) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId", AlertCurrentEntity.class)
        .setParameter("definitionId", definitionId);
  }
}
```

FILE: AlertCurrentEntity_findByDefinitionId.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId
```

FILE: AlertCurrentEntity_findByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByService {
  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByService(EntityManager em, Long clusterId, String serviceName, Collection<String> inlist) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist", AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("serviceName", serviceName)
        .setParameter("inlist", inlist);
  }
}
```

FILE: AlertCurrentEntity_findByService.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist
```

FILE: AlertCurrentEntity_findByHostAndName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByHostAndName {
  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByHostAndName(EntityManager em, Long clusterId, String definitionName, String hostName) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName", AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("definitionName", definitionName)
        .setParameter("hostName", hostName);
  }
}
```

FILE: AlertCurrentEntity_findByHostAndName.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByNameAndNoHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByNameAndNoHost {
  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByNameAndNoHost(EntityManager em, Long clusterId, String definitionName) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL", AlertCurrentEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("definitionName", definitionName);
  }
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL
```

FILE: AlertCurrentEntity_findByHostComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByHostComponent {
  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByHostComponent(EntityManager em, String serviceName, String componentName, String hostName) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName", AlertCurrentEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("componentName", componentName)
        .setParameter("hostName", hostName);
  }
}
```

FILE: AlertCurrentEntity_findByHostComponent.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByHost {
  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByHost(EntityManager em, String hostName) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName", AlertCurrentEntity.class)
        .setParameter("hostName", hostName);
  }
}
```

FILE: AlertCurrentEntity_findByHost.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName
```

FILE: AlertCurrentEntity_findByServiceName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findByServiceName {
  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findByServiceName(EntityManager em, String serviceName) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName", AlertCurrentEntity.class)
        .setParameter("serviceName", serviceName);
  }
}
```

FILE: AlertCurrentEntity_findByServiceName.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName
```

FILE: AlertCurrentEntity_findDisabled.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertCurrentEntity_findDisabled {
  public static TypedQuery<AlertCurrentEntity> AlertCurrentEntity_findDisabled(EntityManager em) {
    return em.createQuery("SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0", AlertCurrentEntity.class);
  }
}
```

FILE: AlertCurrentEntity_findDisabled.jpql | JpqlQuery
```
SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0
```

FILE: AlertDefinitionEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findAll {
  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findAll(EntityManager em) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad", AlertDefinitionEntity.class);
  }
}
```

FILE: AlertDefinitionEntity_findAll.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad
```

FILE: AlertDefinitionEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findAllInCluster {
  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findAllInCluster(EntityManager em, Long clusterId) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId", AlertDefinitionEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntity_findAllInCluster.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findAllEnabledInCluster {
  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findAllEnabledInCluster(EntityManager em, Long clusterId) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1", AlertDefinitionEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1
```

FILE: AlertDefinitionEntity_findByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

// The EclipseLink query-results-cache hints of the source are not translated: they change no rows.
public class AlertDefinitionEntity_findByName {
  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findByName(EntityManager em, String definitionName, Long clusterId) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId", AlertDefinitionEntity.class)
        .setParameter("definitionName", definitionName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntity_findByName.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findByService {
  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findByService(EntityManager em, String serviceName, Long clusterId) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId", AlertDefinitionEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntity_findByService.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findByServiceAndComponent {
  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findByServiceAndComponent(EntityManager em, String serviceName, String componentName, Long clusterId) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId", AlertDefinitionEntity.class)
        .setParameter("serviceName", serviceName)
        .setParameter("componentName", componentName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId
```

FILE: AlertDefinitionEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findByIds {
  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findByIds(EntityManager em, Collection<Long> definitionIds) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds", AlertDefinitionEntity.class)
        .setParameter("definitionIds", definitionIds);
  }
}
```

FILE: AlertDefinitionEntity_findByIds.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds
```

FILE: AlertDefinitionEntity_findBySourceType.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertDefinitionEntity_findBySourceType {
  public static TypedQuery<AlertDefinitionEntity> AlertDefinitionEntity_findBySourceType(EntityManager em, Long clusterId, String sourceType) {
    return em.createQuery("SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType", AlertDefinitionEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("sourceType", sourceType);
  }
}
```

FILE: AlertDefinitionEntity_findBySourceType.jpql | JpqlQuery
```
SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType
```

FILE: AlertGroupEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findAll {
  public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findAll(EntityManager em) {
    return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup", AlertGroupEntity.class);
  }
}
```

FILE: AlertGroupEntity_findAll.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup
```

FILE: AlertGroupEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findAllInCluster {
  public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findAllInCluster(EntityManager em, Long clusterId) {
    return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId", AlertGroupEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertGroupEntity_findAllInCluster.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findByNameInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findByNameInCluster {
  public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findByNameInCluster(EntityManager em, String groupName, Long clusterId) {
    return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId", AlertGroupEntity.class)
        .setParameter("groupName", groupName)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertGroupEntity_findByNameInCluster.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId
```

FILE: AlertGroupEntity_findServiceDefaultGroup.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findServiceDefaultGroup {
  public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findServiceDefaultGroup(EntityManager em, Long clusterId, String serviceName) {
    return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1", AlertGroupEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("serviceName", serviceName);
  }
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1
```

FILE: AlertGroupEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertGroupEntity_findByIds {
  public static TypedQuery<AlertGroupEntity> AlertGroupEntity_findByIds(EntityManager em, Collection<Long> groupIds) {
    return em.createQuery("SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds", AlertGroupEntity.class)
        .setParameter("groupIds", groupIds);
  }
}
```

FILE: AlertGroupEntity_findByIds.jpql | JpqlQuery
```
SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds
```

FILE: AlertHistoryEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAll {
  public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAll(EntityManager em) {
    return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory", AlertHistoryEntity.class);
  }
}
```

FILE: AlertHistoryEntity_findAll.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory
```

FILE: AlertHistoryEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInCluster {
  public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInCluster(EntityManager em, Long clusterId) {
    return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId", AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId);
  }
}
```

FILE: AlertHistoryEntity_findAllInCluster.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId
```

FILE: AlertHistoryEntity_findAllInClusterWithState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInClusterWithState {
  public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterWithState(EntityManager em, Long clusterId, Collection<String> alertStates) {
    return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates", AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("alertStates", alertStates);
  }
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInClusterBetweenDates {
  public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBetweenDates(EntityManager em, Long clusterId, Long startDate, Long endDate) {
    return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate", AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("startDate", startDate)
        .setParameter("endDate", endDate);
  }
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInClusterBeforeDate {
  public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
    return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate", AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("beforeDate", beforeDate);
  }
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntity_findAllIdsInClusterBeforeDate {
  public static Query AlertHistoryEntity_findAllIdsInClusterBeforeDate(EntityManager em, Long clusterId, Long beforeDate) {
    return em.createQuery("SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate")
        .setParameter("clusterId", clusterId)
        .setParameter("beforeDate", beforeDate);
  }
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.jpql | JpqlQuery
```
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertHistoryEntity_findAllInClusterAfterDate {
  public static TypedQuery<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterAfterDate(EntityManager em, Long clusterId, Long afterDate) {
    return em.createQuery("SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate", AlertHistoryEntity.class)
        .setParameter("clusterId", clusterId)
        .setParameter("afterDate", afterDate);
  }
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.jpql | JpqlQuery
```
SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class AlertHistoryEntity_findHistoryIdsByDefinitionId {
  public static Query AlertHistoryEntity_findHistoryIdsByDefinitionId(EntityManager em, Long definitionId) {
    return em.createQuery("SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId")
        .setParameter("definitionId", definitionId);
  }
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.jpql | JpqlQuery
```
SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId
```

FILE: AlertNoticeEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntity_findAll {
  public static TypedQuery<AlertNoticeEntity> AlertNoticeEntity_findAll(EntityManager em) {
    return em.createQuery("SELECT notice FROM AlertNoticeEntity notice", AlertNoticeEntity.class);
  }
}
```

FILE: AlertNoticeEntity_findAll.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice
```

FILE: AlertNoticeEntity_findByState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntity_findByState {
  public static TypedQuery<AlertNoticeEntity> AlertNoticeEntity_findByState(EntityManager em, String notifyState) {
    return em.createQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState  ORDER BY  notice.notificationId", AlertNoticeEntity.class)
        .setParameter("notifyState", notifyState);
  }
}
```

FILE: AlertNoticeEntity_findByState.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState  ORDER BY  notice.notificationId
```

FILE: AlertNoticeEntity_findByUuid.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntity_findByUuid {
  public static TypedQuery<AlertNoticeEntity> AlertNoticeEntity_findByUuid(EntityManager em, String uuid) {
    return em.createQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid", AlertNoticeEntity.class)
        .setParameter("uuid", uuid);
  }
}
```

FILE: AlertNoticeEntity_findByUuid.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid
```

FILE: AlertNoticeEntity_findByHistoryIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertNoticeEntity_findByHistoryIds {
  public static TypedQuery<AlertNoticeEntity> AlertNoticeEntity_findByHistoryIds(EntityManager em, Collection<Long> historyIds) {
    return em.createQuery("SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds", AlertNoticeEntity.class)
        .setParameter("historyIds", historyIds);
  }
}
```

FILE: AlertNoticeEntity_findByHistoryIds.jpql | JpqlQuery
```
SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds
```

FILE: AlertTargetEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntity_findAll {
  public static TypedQuery<AlertTargetEntity> AlertTargetEntity_findAll(EntityManager em) {
    return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget", AlertTargetEntity.class);
  }
}
```

FILE: AlertTargetEntity_findAll.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget
```

FILE: AlertTargetEntity_findAllGlobal.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntity_findAllGlobal {
  public static TypedQuery<AlertTargetEntity> AlertTargetEntity_findAllGlobal(EntityManager em) {
    return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1", AlertTargetEntity.class);
  }
}
```

FILE: AlertTargetEntity_findAllGlobal.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1
```

FILE: AlertTargetEntity_findByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntity_findByName {
  public static TypedQuery<AlertTargetEntity> AlertTargetEntity_findByName(EntityManager em, String targetName) {
    return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName", AlertTargetEntity.class)
        .setParameter("targetName", targetName);
  }
}
```

FILE: AlertTargetEntity_findByName.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName
```

FILE: AlertTargetEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class AlertTargetEntity_findByIds {
  public static TypedQuery<AlertTargetEntity> AlertTargetEntity_findByIds(EntityManager em, Collection<Long> targetIds) {
    return em.createQuery("SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds", AlertTargetEntity.class)
        .setParameter("targetIds", targetIds);
  }
}
```

FILE: AlertTargetEntity_findByIds.jpql | JpqlQuery
```
SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds
```

REPORT:
```json
{
  "model": "Claude, a large language model by Anthropic (exact version not stated in this conversation)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package kept as org.apache.ambari.server.orm.entities, the namespace of the input; all files in that package.",
    "{{schema}} written as the schema of every table: entity tables, the ambari_sequences generator table and the join tables alert_grouping and alert_group_target.",
    "The @NamedQueries annotations were removed from the entity classes; every kept named query is a JavaQuery file plus a JpqlQuery file, so each JPQL text lives once in a query file. Query names were turned into identifiers by replacing the dot with an underscore (AlertCurrentEntity.findAll -> AlertCurrentEntity_findAll); the class, the method and the .jpql file all carry that name.",
    "Queries not translated: the bulk deletes (AlertCurrentEntity.removeByHistoryId, removeByHistoryIds, removeByDefinitionId; AlertHistoryEntity.removeByDefinitionId, removeInClusterBeforeDate; AlertNoticeEntity.removeByHistoryIds) and AlertDefinitionEntity.findByServiceMaster (it names an enum constant by its Java path), AlertGroupEntity.findByAssociatedDefinition (MEMBER OF with an entity parameter). They are omitted as the input's excerpt notes say.",
    "Projection queries (AlertHistoryEntity.findAllIdsInClusterBeforeDate and findHistoryIdsByDefinitionId) return jakarta.persistence.Query; all others return TypedQuery of their entity.",
    "Parameter types: ids and timestamps are Long, string columns are String, IN-list parameters are Collection<...>; the Java parameter names equal the JPQL parameter names.",
    "EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName are not translated; they do not change the rows returned.",
    "Enum-typed columns (maintenanceState, firmness, scope, sourceType, alertState, notifyState) are kept as String, as the input already rewrote them; the stored constant names are compared as strings in the queries that use them.",
    "Guava ImmutableSet and commons-lang3 EqualsBuilder are replaced by java.util equivalents (Collections.unmodifiableSet, Objects.equals), since only hibernate-core and Jakarta Persistence are on the class path.",
    "The association clusterEntity of AlertDefinitionEntity, which is outside the excerpt, stays out with its accessors; the element collection alertStates of AlertTargetEntity stays out with its accessors.",
    "Javadoc of the input was shortened to brief comments; the excerpt notes that explain rewrites and omissions were kept as comments.",
    "Hibernate ORM 7 uses jakarta.persistence 3.2 annotations; field access is used because @Id is on fields.",
    "Read-only duplicate columns (history_id, definition_id, alert_definition_id) keep insertable=false, updatable=false next to the writable association, so Hibernate accepts the repeated column mapping.",
    "@Lob String columns are mapped as the Hibernate default for @Lob strings on SQL Server (nvarchar(max)); column types are not validated against the database.",
    "The TABLE generators keep initialValue = 0 and the JPA default allocationSize of 50, as the input gave no allocation size; Hibernate's pooled optimizer may hand out different values than EclipseLink did, which the input does not state.",
    "Short and Integer numeric columns with a length attribute keep it; Hibernate ignores length on numeric columns.",
    "Setters that were typed with a primitive in the input (setOccurrences(long), setRepeatTolerance(int), setEnabled(boolean), setGlobal(boolean), setDefault(boolean)) keep their signatures.",
    "Conditional expressions producing Short and Integer values were written with explicit Short.valueOf / Integer.valueOf to make their boxing unambiguous; behaviour is unchanged.",
    "No native SQL is used, so no SqlQuery file exists."
  ]
}
```