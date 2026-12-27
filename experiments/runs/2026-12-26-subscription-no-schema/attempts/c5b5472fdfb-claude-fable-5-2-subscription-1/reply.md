FILE: AlertCurrentEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity {

  private Long alertId;
  private Long historyId;
  private Long definitionId;
  private Long latestTimestamp;
  private String maintenanceState;
  private Long originalTimestamp;
  private String latestText;
  private Long occurrences;
  private String firmness;
  private AlertHistoryEntity alertHistory;
  private AlertDefinitionEntity alertDefinition;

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

  public void setLatestText(String latestText) {
    this.latestText = latestText;
  }

  public Long getOccurrences() {
    return occurrences;
  }

  public void setOccurrences(Long occurrences) {
    this.occurrences = occurrences;
  }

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
  }

  public AlertDefinitionEntity getAlertDefinition() {
    return alertDefinition;
  }

  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
    this.alertDefinition = alertDefinition;
  }
}
```

FILE: AlertDefinitionEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Set;

public class AlertDefinitionEntity {

  private Long definitionId;
  private String source;
  private Long clusterId;
  private String componentName;
  private String definitionName;
  private String label;
  private String helpURL;
  private String description;
  private String scope;
  private Integer enabled;
  private String hash;
  private Integer scheduleInterval;
  private String serviceName;
  private String sourceType;
  private Integer ignoreHost;
  private Integer repeatTolerance;
  private Short repeatToleranceEnabled;
  private Set<AlertGroupEntity> alertGroups;

  public Long getDefinitionId() {
    return definitionId;
  }

  public void setDefinitionId(Long definitionId) {
    this.definitionId = definitionId;
  }

  public String getSource() {
    return source;
  }

  public void setSource(String source) {
    this.source = source;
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

  public String getDefinitionName() {
    return definitionName;
  }

  public void setDefinitionName(String definitionName) {
    this.definitionName = definitionName;
  }

  public String getLabel() {
    return label;
  }

  public void setLabel(String label) {
    this.label = label;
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

  public String getScope() {
    return scope;
  }

  public void setScope(String scope) {
    this.scope = scope;
  }

  public Integer getEnabled() {
    return enabled;
  }

  public void setEnabled(Integer enabled) {
    this.enabled = enabled;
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

  public String getSourceType() {
    return sourceType;
  }

  public void setSourceType(String sourceType) {
    this.sourceType = sourceType;
  }

  public Integer getIgnoreHost() {
    return ignoreHost;
  }

  public void setIgnoreHost(Integer ignoreHost) {
    this.ignoreHost = ignoreHost;
  }

  public Integer getRepeatTolerance() {
    return repeatTolerance;
  }

  public void setRepeatTolerance(Integer repeatTolerance) {
    this.repeatTolerance = repeatTolerance;
  }

  public Short getRepeatToleranceEnabled() {
    return repeatToleranceEnabled;
  }

  public void setRepeatToleranceEnabled(Short repeatToleranceEnabled) {
    this.repeatToleranceEnabled = repeatToleranceEnabled;
  }

  public Set<AlertGroupEntity> getAlertGroups() {
    return alertGroups;
  }

  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
    this.alertGroups = alertGroups;
  }
}
```

FILE: AlertGroupEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.Set;

public class AlertGroupEntity {

  private Long groupId;
  private Long clusterId;
  private String groupName;
  private Integer isDefault;
  private String serviceName;
  private Set<AlertDefinitionEntity> alertDefinitions;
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

  public Integer getIsDefault() {
    return isDefault;
  }

  public void setIsDefault(Integer isDefault) {
    this.isDefault = isDefault;
  }

  public String getServiceName() {
    return serviceName;
  }

  public void setServiceName(String serviceName) {
    this.serviceName = serviceName;
  }

  public Set<AlertDefinitionEntity> getAlertDefinitions() {
    return alertDefinitions;
  }

  public void setAlertDefinitions(Set<AlertDefinitionEntity> alertDefinitions) {
    this.alertDefinitions = alertDefinitions;
  }

  public Set<AlertTargetEntity> getAlertTargets() {
    return alertTargets;
  }

  public void setAlertTargets(Set<AlertTargetEntity> alertTargets) {
    this.alertTargets = alertTargets;
  }
}
```

FILE: AlertHistoryEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertHistoryEntity {

  private Long alertId;
  private String alertInstance;
  private String alertLabel;
  private String alertState;
  private String alertText;
  private Long alertTimestamp;
  private Long clusterId;
  private String componentName;
  private String hostName;
  private String serviceName;
  private AlertDefinitionEntity alertDefinition;
  private Long alertDefinitionId;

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
  }

  public Long getAlertDefinitionId() {
    return alertDefinitionId;
  }

  public void setAlertDefinitionId(Long alertDefinitionId) {
    this.alertDefinitionId = alertDefinitionId;
  }
}
```

FILE: AlertNoticeEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity {

  private Long notificationId;
  private String notifyState;
  private String uuid;
  private AlertHistoryEntity alertHistory;
  private Long historyId;
  private AlertTargetEntity alertTarget;

  public Long getNotificationId() {
    return notificationId;
  }

  public void setNotificationId(Long notificationId) {
    this.notificationId = notificationId;
  }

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
  }
}
```

FILE: AlertTargetEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Set;

public class AlertTargetEntity {

  private Long targetId;
  private String description;
  private String notificationType;
  private String properties;
  private String targetName;
  private Short isGlobal;
  private Short isEnabled;
  private Set<AlertGroupEntity> alertGroups;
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

  public Short getIsGlobal() {
    return isGlobal;
  }

  public void setIsGlobal(Short isGlobal) {
    this.isGlobal = isGlobal;
  }

  public Short getIsEnabled() {
    return isEnabled;
  }

  public void setIsEnabled(Short isEnabled) {
    this.isEnabled = isEnabled;
  }

  public Set<AlertGroupEntity> getAlertGroups() {
    return alertGroups;
  }

  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
    this.alertGroups = alertGroups;
  }

  public List<AlertNoticeEntity> getAlertNotices() {
    return alertNotices;
  }

  public void setAlertNotices(List<AlertNoticeEntity> alertNotices) {
    this.alertNotices = alertNotices;
  }
}
```

FILE: AlertCurrentEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findAll">
  <select id="AlertCurrentEntity_findAll" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT t0.alert_id AS [alertId], t0.history_id AS [historyId], t0.definition_id AS [definitionId],
           t0.latest_timestamp AS [latestTimestamp], t0.maintenance_state AS [maintenanceState],
           t0.original_timestamp AS [originalTimestamp], t0.latest_text AS [latestText],
           t0.occurrences AS [occurrences], t0.firmness AS [firmness]
    FROM {{schema}}.alert_current t0
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentEntity_findAll {
  List<AlertCurrentEntity> AlertCurrentEntity_findAll();
}
```

FILE: AlertCurrentEntity_findByCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByCluster">
  <select id="AlertCurrentEntity_findByCluster" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT t0.alert_id AS [alertId], t0.history_id AS [historyId], t0.definition_id AS [definitionId],
           t0.latest_timestamp AS [latestTimestamp], t0.maintenance_state AS [maintenanceState],
           t0.original_timestamp AS [originalTimestamp], t0.latest_text AS [latestText],
           t0.occurrences AS [occurrences], t0.firmness AS [firmness]
    FROM {{schema}}.alert_current t0
    INNER JOIN {{schema}}.alert_history t1 ON t1.alert_id = t0.history_id
    WHERE t1.cluster_id = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByCluster {
  List<AlertCurrentEntity> AlertCurrentEntity_findByCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertCurrentEntity_findByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByDefinitionId">
  <select id="AlertCurrentEntity_findByDefinitionId" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT t0.alert_id AS [alertId], t0.history_id AS [historyId], t0.definition_id AS [definitionId],
           t0.latest_timestamp AS [latestTimestamp], t0.maintenance_state AS [maintenanceState],
           t0.original_timestamp AS [originalTimestamp], t0.latest_text AS [latestText],
           t0.occurrences AS [occurrences], t0.firmness AS [firmness]
    FROM {{schema}}.alert_current t0
    WHERE t0.definition_id = #{definitionId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByDefinitionId {
  List<AlertCurrentEntity> AlertCurrentEntity_findByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertCurrentEntity_findByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByService">
  <select id="AlertCurrentEntity_findByService" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT t0.alert_id AS [alertId], t0.history_id AS [historyId], t0.definition_id AS [definitionId],
           t0.latest_timestamp AS [latestTimestamp], t0.maintenance_state AS [maintenanceState],
           t0.original_timestamp AS [originalTimestamp], t0.latest_text AS [latestText],
           t0.occurrences AS [occurrences], t0.firmness AS [firmness]
    FROM {{schema}}.alert_current t0
    INNER JOIN {{schema}}.alert_history t1 ON t1.alert_id = t0.history_id
    INNER JOIN {{schema}}.alert_definition t2 ON t2.definition_id = t1.alert_definition_id
    WHERE t1.cluster_id = #{clusterId,jdbcType=BIGINT}
      AND t1.service_name = #{serviceName,jdbcType=VARCHAR}
      AND t2.[scope] IN
      <foreach collection="inlist" item="item" open="(" separator="," close=")">#{item,jdbcType=VARCHAR}</foreach>
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;
import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByService {
  List<AlertCurrentEntity> AlertCurrentEntity_findByService(
      @Param("clusterId") Long clusterId,
      @Param("serviceName") String serviceName,
      @Param("inlist") Collection<String> inlist);
}
```

FILE: AlertCurrentEntity_findByHostAndName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByHostAndName">
  <select id="AlertCurrentEntity_findByHostAndName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT t0.alert_id AS [alertId], t0.history_id AS [historyId], t0.definition_id AS [definitionId],
           t0.latest_timestamp AS [latestTimestamp], t0.maintenance_state AS [maintenanceState],
           t0.original_timestamp AS [originalTimestamp], t0.latest_text AS [latestText],
           t0.occurrences AS [occurrences], t0.firmness AS [firmness]
    FROM {{schema}}.alert_current t0
    INNER JOIN {{schema}}.alert_history t1 ON t1.alert_id = t0.history_id
    INNER JOIN {{schema}}.alert_definition t2 ON t2.definition_id = t1.alert_definition_id
    WHERE t1.cluster_id = #{clusterId,jdbcType=BIGINT}
      AND t2.definition_name = #{definitionName,jdbcType=VARCHAR}
      AND t1.host_name = #{hostName,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByHostAndName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByHostAndName {
  List<AlertCurrentEntity> AlertCurrentEntity_findByHostAndName(
      @Param("clusterId") Long clusterId,
      @Param("definitionName") String definitionName,
      @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByNameAndNoHost">
  <select id="AlertCurrentEntity_findByNameAndNoHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT t0.alert_id AS [alertId], t0.history_id AS [historyId], t0.definition_id AS [definitionId],
           t0.latest_timestamp AS [latestTimestamp], t0.maintenance_state AS [maintenanceState],
           t0.original_timestamp AS [originalTimestamp], t0.latest_text AS [latestText],
           t0.occurrences AS [occurrences], t0.firmness AS [firmness]
    FROM {{schema}}.alert_current t0
    INNER JOIN {{schema}}.alert_history t1 ON t1.alert_id = t0.history_id
    INNER JOIN {{schema}}.alert_definition t2 ON t2.definition_id = t1.alert_definition_id
    WHERE t1.cluster_id = #{clusterId,jdbcType=BIGINT}
      AND t2.definition_name = #{definitionName,jdbcType=VARCHAR}
      AND t1.host_name IS NULL
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByNameAndNoHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByNameAndNoHost {
  List<AlertCurrentEntity> AlertCurrentEntity_findByNameAndNoHost(
      @Param("clusterId") Long clusterId,
      @Param("definitionName") String definitionName);
}
```

FILE: AlertCurrentEntity_findByHostComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByHostComponent">
  <select id="AlertCurrentEntity_findByHostComponent" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT t0.alert_id AS [alertId], t0.history_id AS [historyId], t0.definition_id AS [definitionId],
           t0.latest_timestamp AS [latestTimestamp], t0.maintenance_state AS [maintenanceState],
           t0.original_timestamp AS [originalTimestamp], t0.latest_text AS [latestText],
           t0.occurrences AS [occurrences], t0.firmness AS [firmness]
    FROM {{schema}}.alert_current t0
    INNER JOIN {{schema}}.alert_history t1 ON t1.alert_id = t0.history_id
    WHERE t1.service_name = #{serviceName,jdbcType=VARCHAR}
      AND t1.component_name = #{componentName,jdbcType=VARCHAR}
      AND t1.host_name = #{hostName,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByHostComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByHostComponent {
  List<AlertCurrentEntity> AlertCurrentEntity_findByHostComponent(
      @Param("serviceName") String serviceName,
      @Param("componentName") String componentName,
      @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntity_findByHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByHost">
  <select id="AlertCurrentEntity_findByHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT t0.alert_id AS [alertId], t0.history_id AS [historyId], t0.definition_id AS [definitionId],
           t0.latest_timestamp AS [latestTimestamp], t0.maintenance_state AS [maintenanceState],
           t0.original_timestamp AS [originalTimestamp], t0.latest_text AS [latestText],
           t0.occurrences AS [occurrences], t0.firmness AS [firmness]
    FROM {{schema}}.alert_current t0
    INNER JOIN {{schema}}.alert_history t1 ON t1.alert_id = t0.history_id
    WHERE t1.host_name = #{hostName,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByHost {
  List<AlertCurrentEntity> AlertCurrentEntity_findByHost(@Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntity_findByServiceName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByServiceName">
  <select id="AlertCurrentEntity_findByServiceName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT t0.alert_id AS [alertId], t0.history_id AS [historyId], t0.definition_id AS [definitionId],
           t0.latest_timestamp AS [latestTimestamp], t0.maintenance_state AS [maintenanceState],
           t0.original_timestamp AS [originalTimestamp], t0.latest_text AS [latestText],
           t0.occurrences AS [occurrences], t0.firmness AS [firmness]
    FROM {{schema}}.alert_current t0
    INNER JOIN {{schema}}.alert_history t1 ON t1.alert_id = t0.history_id
    WHERE t1.service_name = #{serviceName,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByServiceName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByServiceName {
  List<AlertCurrentEntity> AlertCurrentEntity_findByServiceName(@Param("serviceName") String serviceName);
}
```

FILE: AlertCurrentEntity_findDisabled.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findDisabled">
  <select id="AlertCurrentEntity_findDisabled" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT t0.alert_id AS [alertId], t0.history_id AS [historyId], t0.definition_id AS [definitionId],
           t0.latest_timestamp AS [latestTimestamp], t0.maintenance_state AS [maintenanceState],
           t0.original_timestamp AS [originalTimestamp], t0.latest_text AS [latestText],
           t0.occurrences AS [occurrences], t0.firmness AS [firmness]
    FROM {{schema}}.alert_current t0
    INNER JOIN {{schema}}.alert_definition t1 ON t1.definition_id = t0.definition_id
    WHERE t1.[enabled] = 0
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findDisabled.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentEntity_findDisabled {
  List<AlertCurrentEntity> AlertCurrentEntity_findDisabled();
}
```

FILE: AlertDefinitionEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findAll">
  <select id="AlertDefinitionEntity_findAll" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT t0.definition_id AS [definitionId], t0.alert_source AS [source], t0.cluster_id AS [clusterId],
           t0.component_name AS [componentName], t0.definition_name AS [definitionName], t0.[label] AS [label],
           t0.help_url AS [helpURL], t0.[description] AS [description], t0.[scope] AS [scope],
           t0.[enabled] AS [enabled], t0.[hash] AS [hash], t0.schedule_interval AS [scheduleInterval],
           t0.service_name AS [serviceName], t0.source_type AS [sourceType], t0.ignore_host AS [ignoreHost],
           t0.repeat_tolerance AS [repeatTolerance], t0.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM {{schema}}.alert_definition t0
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertDefinitionEntity_findAll {
  List<AlertDefinitionEntity> AlertDefinitionEntity_findAll();
}
```

FILE: AlertDefinitionEntity_findAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findAllInCluster">
  <select id="AlertDefinitionEntity_findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT t0.definition_id AS [definitionId], t0.alert_source AS [source], t0.cluster_id AS [clusterId],
           t0.component_name AS [componentName], t0.definition_name AS [definitionName], t0.[label] AS [label],
           t0.help_url AS [helpURL], t0.[description] AS [description], t0.[scope] AS [scope],
           t0.[enabled] AS [enabled], t0.[hash] AS [hash], t0.schedule_interval AS [scheduleInterval],
           t0.service_name AS [serviceName], t0.source_type AS [sourceType], t0.ignore_host AS [ignoreHost],
           t0.repeat_tolerance AS [repeatTolerance], t0.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM {{schema}}.alert_definition t0
    WHERE t0.cluster_id = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findAllInCluster {
  List<AlertDefinitionEntity> AlertDefinitionEntity_findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findAllEnabledInCluster">
  <select id="AlertDefinitionEntity_findAllEnabledInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT t0.definition_id AS [definitionId], t0.alert_source AS [source], t0.cluster_id AS [clusterId],
           t0.component_name AS [componentName], t0.definition_name AS [definitionName], t0.[label] AS [label],
           t0.help_url AS [helpURL], t0.[description] AS [description], t0.[scope] AS [scope],
           t0.[enabled] AS [enabled], t0.[hash] AS [hash], t0.schedule_interval AS [scheduleInterval],
           t0.service_name AS [serviceName], t0.source_type AS [sourceType], t0.ignore_host AS [ignoreHost],
           t0.repeat_tolerance AS [repeatTolerance], t0.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM {{schema}}.alert_definition t0
    WHERE t0.cluster_id = #{clusterId,jdbcType=BIGINT}
      AND t0.[enabled] = 1
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findAllEnabledInCluster {
  List<AlertDefinitionEntity> AlertDefinitionEntity_findAllEnabledInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findByName">
  <select id="AlertDefinitionEntity_findByName" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT t0.definition_id AS [definitionId], t0.alert_source AS [source], t0.cluster_id AS [clusterId],
           t0.component_name AS [componentName], t0.definition_name AS [definitionName], t0.[label] AS [label],
           t0.help_url AS [helpURL], t0.[description] AS [description], t0.[scope] AS [scope],
           t0.[enabled] AS [enabled], t0.[hash] AS [hash], t0.schedule_interval AS [scheduleInterval],
           t0.service_name AS [serviceName], t0.source_type AS [sourceType], t0.ignore_host AS [ignoreHost],
           t0.repeat_tolerance AS [repeatTolerance], t0.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM {{schema}}.alert_definition t0
    WHERE t0.definition_name = #{definitionName,jdbcType=VARCHAR}
      AND t0.cluster_id = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findByName {
  List<AlertDefinitionEntity> AlertDefinitionEntity_findByName(
      @Param("definitionName") String definitionName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findByService">
  <select id="AlertDefinitionEntity_findByService" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT t0.definition_id AS [definitionId], t0.alert_source AS [source], t0.cluster_id AS [clusterId],
           t0.component_name AS [componentName], t0.definition_name AS [definitionName], t0.[label] AS [label],
           t0.help_url AS [helpURL], t0.[description] AS [description], t0.[scope] AS [scope],
           t0.[enabled] AS [enabled], t0.[hash] AS [hash], t0.schedule_interval AS [scheduleInterval],
           t0.service_name AS [serviceName], t0.source_type AS [sourceType], t0.ignore_host AS [ignoreHost],
           t0.repeat_tolerance AS [repeatTolerance], t0.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM {{schema}}.alert_definition t0
    WHERE t0.service_name = #{serviceName,jdbcType=VARCHAR}
      AND t0.cluster_id = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findByService {
  List<AlertDefinitionEntity> AlertDefinitionEntity_findByService(
      @Param("serviceName") String serviceName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findByServiceAndComponent">
  <select id="AlertDefinitionEntity_findByServiceAndComponent" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT t0.definition_id AS [definitionId], t0.alert_source AS [source], t0.cluster_id AS [clusterId],
           t0.component_name AS [componentName], t0.definition_name AS [definitionName], t0.[label] AS [label],
           t0.help_url AS [helpURL], t0.[description] AS [description], t0.[scope] AS [scope],
           t0.[enabled] AS [enabled], t0.[hash] AS [hash], t0.schedule_interval AS [scheduleInterval],
           t0.service_name AS [serviceName], t0.source_type AS [sourceType], t0.ignore_host AS [ignoreHost],
           t0.repeat_tolerance AS [repeatTolerance], t0.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM {{schema}}.alert_definition t0
    WHERE t0.service_name = #{serviceName,jdbcType=VARCHAR}
      AND t0.component_name = #{componentName,jdbcType=VARCHAR}
      AND t0.cluster_id = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findByServiceAndComponent {
  List<AlertDefinitionEntity> AlertDefinitionEntity_findByServiceAndComponent(
      @Param("serviceName") String serviceName,
      @Param("componentName") String componentName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findByIds">
  <select id="AlertDefinitionEntity_findByIds" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT t0.definition_id AS [definitionId], t0.alert_source AS [source], t0.cluster_id AS [clusterId],
           t0.component_name AS [componentName], t0.definition_name AS [definitionName], t0.[label] AS [label],
           t0.help_url AS [helpURL], t0.[description] AS [description], t0.[scope] AS [scope],
           t0.[enabled] AS [enabled], t0.[hash] AS [hash], t0.schedule_interval AS [scheduleInterval],
           t0.service_name AS [serviceName], t0.source_type AS [sourceType], t0.ignore_host AS [ignoreHost],
           t0.repeat_tolerance AS [repeatTolerance], t0.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM {{schema}}.alert_definition t0
    WHERE t0.definition_id IN
      <foreach collection="definitionIds" item="item" open="(" separator="," close=")">#{item,jdbcType=BIGINT}</foreach>
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;
import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findByIds {
  List<AlertDefinitionEntity> AlertDefinitionEntity_findByIds(
      @Param("definitionIds") Collection<Long> definitionIds);
}
```

FILE: AlertDefinitionEntity_findBySourceType.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findBySourceType">
  <select id="AlertDefinitionEntity_findBySourceType" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT t0.definition_id AS [definitionId], t0.alert_source AS [source], t0.cluster_id AS [clusterId],
           t0.component_name AS [componentName], t0.definition_name AS [definitionName], t0.[label] AS [label],
           t0.help_url AS [helpURL], t0.[description] AS [description], t0.[scope] AS [scope],
           t0.[enabled] AS [enabled], t0.[hash] AS [hash], t0.schedule_interval AS [scheduleInterval],
           t0.service_name AS [serviceName], t0.source_type AS [sourceType], t0.ignore_host AS [ignoreHost],
           t0.repeat_tolerance AS [repeatTolerance], t0.repeat_tolerance_enabled AS [repeatToleranceEnabled]
    FROM {{schema}}.alert_definition t0
    WHERE t0.cluster_id = #{clusterId,jdbcType=BIGINT}
      AND t0.source_type = #{sourceType,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findBySourceType.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findBySourceType {
  List<AlertDefinitionEntity> AlertDefinitionEntity_findBySourceType(
      @Param("clusterId") Long clusterId,
      @Param("sourceType") String sourceType);
}
```

FILE: AlertGroupEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findAll">
  <select id="AlertGroupEntity_findAll" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT t0.group_id AS [groupId], t0.cluster_id AS [clusterId], t0.group_name AS [groupName],
           t0.is_default AS [isDefault], t0.service_name AS [serviceName]
    FROM {{schema}}.alert_group t0
  </select>
</mapper>
```

FILE: AlertGroupEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertGroupEntity_findAll {
  List<AlertGroupEntity> AlertGroupEntity_findAll();
}
```

FILE: AlertGroupEntity_findAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findAllInCluster">
  <select id="AlertGroupEntity_findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT t0.group_id AS [groupId], t0.cluster_id AS [clusterId], t0.group_name AS [groupName],
           t0.is_default AS [isDefault], t0.service_name AS [serviceName]
    FROM {{schema}}.alert_group t0
    WHERE t0.cluster_id = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertGroupEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntity_findAllInCluster {
  List<AlertGroupEntity> AlertGroupEntity_findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntity_findByNameInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findByNameInCluster">
  <select id="AlertGroupEntity_findByNameInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT t0.group_id AS [groupId], t0.cluster_id AS [clusterId], t0.group_name AS [groupName],
           t0.is_default AS [isDefault], t0.service_name AS [serviceName]
    FROM {{schema}}.alert_group t0
    WHERE t0.group_name = #{groupName,jdbcType=VARCHAR}
      AND t0.cluster_id = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertGroupEntity_findByNameInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntity_findByNameInCluster {
  List<AlertGroupEntity> AlertGroupEntity_findByNameInCluster(
      @Param("groupName") String groupName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findServiceDefaultGroup">
  <select id="AlertGroupEntity_findServiceDefaultGroup" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT t0.group_id AS [groupId], t0.cluster_id AS [clusterId], t0.group_name AS [groupName],
           t0.is_default AS [isDefault], t0.service_name AS [serviceName]
    FROM {{schema}}.alert_group t0
    WHERE t0.cluster_id = #{clusterId,jdbcType=BIGINT}
      AND t0.service_name = #{serviceName,jdbcType=VARCHAR}
      AND t0.is_default = 1
  </select>
</mapper>
```

FILE: AlertGroupEntity_findServiceDefaultGroup.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntity_findServiceDefaultGroup {
  List<AlertGroupEntity> AlertGroupEntity_findServiceDefaultGroup(
      @Param("clusterId") Long clusterId,
      @Param("serviceName") String serviceName);
}
```

FILE: AlertGroupEntity_findByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findByIds">
  <select id="AlertGroupEntity_findByIds" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT t0.group_id AS [groupId], t0.cluster_id AS [clusterId], t0.group_name AS [groupName],
           t0.is_default AS [isDefault], t0.service_name AS [serviceName]
    FROM {{schema}}.alert_group t0
    WHERE t0.group_id IN
      <foreach collection="groupIds" item="item" open="(" separator="," close=")">#{item,jdbcType=BIGINT}</foreach>
  </select>
</mapper>
```

FILE: AlertGroupEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;
import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntity_findByIds {
  List<AlertGroupEntity> AlertGroupEntity_findByIds(@Param("groupIds") Collection<Long> groupIds);
}
```

FILE: AlertHistoryEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAll">
  <select id="AlertHistoryEntity_findAll" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT t0.alert_id AS [alertId], t0.alert_instance AS [alertInstance], t0.alert_label AS [alertLabel],
           t0.alert_state AS [alertState], t0.alert_text AS [alertText], t0.alert_timestamp AS [alertTimestamp],
           t0.cluster_id AS [clusterId], t0.component_name AS [componentName], t0.host_name AS [hostName],
           t0.service_name AS [serviceName], t0.alert_definition_id AS [alertDefinitionId]
    FROM {{schema}}.alert_history t0
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertHistoryEntity_findAll {
  List<AlertHistoryEntity> AlertHistoryEntity_findAll();
}
```

FILE: AlertHistoryEntity_findAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInCluster">
  <select id="AlertHistoryEntity_findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT t0.alert_id AS [alertId], t0.alert_instance AS [alertInstance], t0.alert_label AS [alertLabel],
           t0.alert_state AS [alertState], t0.alert_text AS [alertText], t0.alert_timestamp AS [alertTimestamp],
           t0.cluster_id AS [clusterId], t0.component_name AS [componentName], t0.host_name AS [hostName],
           t0.service_name AS [serviceName], t0.alert_definition_id AS [alertDefinitionId]
    FROM {{schema}}.alert_history t0
    WHERE t0.cluster_id = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInCluster {
  List<AlertHistoryEntity> AlertHistoryEntity_findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInClusterWithState">
  <select id="AlertHistoryEntity_findAllInClusterWithState" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT t0.alert_id AS [alertId], t0.alert_instance AS [alertInstance], t0.alert_label AS [alertLabel],
           t0.alert_state AS [alertState], t0.alert_text AS [alertText], t0.alert_timestamp AS [alertTimestamp],
           t0.cluster_id AS [clusterId], t0.component_name AS [componentName], t0.host_name AS [hostName],
           t0.service_name AS [serviceName], t0.alert_definition_id AS [alertDefinitionId]
    FROM {{schema}}.alert_history t0
    WHERE t0.cluster_id = #{clusterId,jdbcType=BIGINT}
      AND t0.alert_state IN
      <foreach collection="alertStates" item="item" open="(" separator="," close=")">#{item,jdbcType=VARCHAR}</foreach>
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInClusterWithState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;
import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInClusterWithState {
  List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterWithState(
      @Param("clusterId") Long clusterId,
      @Param("alertStates") Collection<String> alertStates);
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInClusterBetweenDates">
  <select id="AlertHistoryEntity_findAllInClusterBetweenDates" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT t0.alert_id AS [alertId], t0.alert_instance AS [alertInstance], t0.alert_label AS [alertLabel],
           t0.alert_state AS [alertState], t0.alert_text AS [alertText], t0.alert_timestamp AS [alertTimestamp],
           t0.cluster_id AS [clusterId], t0.component_name AS [componentName], t0.host_name AS [hostName],
           t0.service_name AS [serviceName], t0.alert_definition_id AS [alertDefinitionId]
    FROM {{schema}}.alert_history t0
    WHERE t0.cluster_id = #{clusterId,jdbcType=BIGINT}
      AND t0.alert_timestamp BETWEEN #{startDate,jdbcType=BIGINT} AND #{endDate,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInClusterBetweenDates {
  List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBetweenDates(
      @Param("clusterId") Long clusterId,
      @Param("startDate") Long startDate,
      @Param("endDate") Long endDate);
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInClusterBeforeDate">
  <select id="AlertHistoryEntity_findAllInClusterBeforeDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT t0.alert_id AS [alertId], t0.alert_instance AS [alertInstance], t0.alert_label AS [alertLabel],
           t0.alert_state AS [alertState], t0.alert_text AS [alertText], t0.alert_timestamp AS [alertTimestamp],
           t0.cluster_id AS [clusterId], t0.component_name AS [componentName], t0.host_name AS [hostName],
           t0.service_name AS [serviceName], t0.alert_definition_id AS [alertDefinitionId]
    FROM {{schema}}.alert_history t0
    WHERE t0.cluster_id = #{clusterId,jdbcType=BIGINT}
      AND t0.alert_timestamp &lt;= #{beforeDate,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInClusterBeforeDate {
  List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterBeforeDate(
      @Param("clusterId") Long clusterId,
      @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllIdsInClusterBeforeDate">
  <select id="AlertHistoryEntity_findAllIdsInClusterBeforeDate" resultType="map">
    SELECT t0.alert_id AS [alertId]
    FROM {{schema}}.alert_history t0
    WHERE t0.cluster_id = #{clusterId,jdbcType=BIGINT}
      AND t0.alert_timestamp &lt;= #{beforeDate,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllIdsInClusterBeforeDate {
  List<Map<String, Object>> AlertHistoryEntity_findAllIdsInClusterBeforeDate(
      @Param("clusterId") Long clusterId,
      @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInClusterAfterDate">
  <select id="AlertHistoryEntity_findAllInClusterAfterDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT t0.alert_id AS [alertId], t0.alert_instance AS [alertInstance], t0.alert_label AS [alertLabel],
           t0.alert_state AS [alertState], t0.alert_text AS [alertText], t0.alert_timestamp AS [alertTimestamp],
           t0.cluster_id AS [clusterId], t0.component_name AS [componentName], t0.host_name AS [hostName],
           t0.service_name AS [serviceName], t0.alert_definition_id AS [alertDefinitionId]
    FROM {{schema}}.alert_history t0
    WHERE t0.cluster_id = #{clusterId,jdbcType=BIGINT}
      AND t0.alert_timestamp &gt;= #{afterDate,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInClusterAfterDate {
  List<AlertHistoryEntity> AlertHistoryEntity_findAllInClusterAfterDate(
      @Param("clusterId") Long clusterId,
      @Param("afterDate") Long afterDate);
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findHistoryIdsByDefinitionId">
  <select id="AlertHistoryEntity_findHistoryIdsByDefinitionId" resultType="map">
    SELECT t0.alert_id AS [alertId]
    FROM {{schema}}.alert_history t0
    WHERE t0.alert_definition_id = #{definitionId,jdbcType=BIGINT}
    ORDER BY t0.alert_id
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findHistoryIdsByDefinitionId {
  List<Map<String, Object>> AlertHistoryEntity_findHistoryIdsByDefinitionId(
      @Param("definitionId") Long definitionId);
}
```

FILE: AlertNoticeEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntity_findAll">
  <select id="AlertNoticeEntity_findAll" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT t0.notification_id AS [notificationId], t0.notify_state AS [notifyState], t0.[uuid] AS [uuid],
           t0.history_id AS [historyId]
    FROM {{schema}}.alert_notice t0
  </select>
</mapper>
```

FILE: AlertNoticeEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertNoticeEntity_findAll {
  List<AlertNoticeEntity> AlertNoticeEntity_findAll();
}
```

FILE: AlertNoticeEntity_findByState.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntity_findByState">
  <select id="AlertNoticeEntity_findByState" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT t0.notification_id AS [notificationId], t0.notify_state AS [notifyState], t0.[uuid] AS [uuid],
           t0.history_id AS [historyId]
    FROM {{schema}}.alert_notice t0
    WHERE t0.notify_state = #{notifyState,jdbcType=VARCHAR}
    ORDER BY t0.notification_id
  </select>
</mapper>
```

FILE: AlertNoticeEntity_findByState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntity_findByState {
  List<AlertNoticeEntity> AlertNoticeEntity_findByState(@Param("notifyState") String notifyState);
}
```

FILE: AlertNoticeEntity_findByUuid.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntity_findByUuid">
  <select id="AlertNoticeEntity_findByUuid" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT t0.notification_id AS [notificationId], t0.notify_state AS [notifyState], t0.[uuid] AS [uuid],
           t0.history_id AS [historyId]
    FROM {{schema}}.alert_notice t0
    WHERE t0.[uuid] = #{uuid,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: AlertNoticeEntity_findByUuid.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntity_findByUuid {
  List<AlertNoticeEntity> AlertNoticeEntity_findByUuid(@Param("uuid") String uuid);
}
```

FILE: AlertNoticeEntity_findByHistoryIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntity_findByHistoryIds">
  <select id="AlertNoticeEntity_findByHistoryIds" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT t0.notification_id AS [notificationId], t0.notify_state AS [notifyState], t0.[uuid] AS [uuid],
           t0.history_id AS [historyId]
    FROM {{schema}}.alert_notice t0
    WHERE t0.history_id IN
      <foreach collection="historyIds" item="item" open="(" separator="," close=")">#{item,jdbcType=BIGINT}</foreach>
  </select>
</mapper>
```

FILE: AlertNoticeEntity_findByHistoryIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;
import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntity_findByHistoryIds {
  List<AlertNoticeEntity> AlertNoticeEntity_findByHistoryIds(
      @Param("historyIds") Collection<Long> historyIds);
}
```

FILE: AlertTargetEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntity_findAll">
  <select id="AlertTargetEntity_findAll" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t0.target_id AS [targetId], t0.[description] AS [description],
           t0.notification_type AS [notificationType], t0.[properties] AS [properties],
           t0.target_name AS [targetName], t0.is_global AS [isGlobal], t0.is_enabled AS [isEnabled]
    FROM {{schema}}.alert_target t0
  </select>
</mapper>
```

FILE: AlertTargetEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetEntity_findAll {
  List<AlertTargetEntity> AlertTargetEntity_findAll();
}
```

FILE: AlertTargetEntity_findAllGlobal.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntity_findAllGlobal">
  <select id="AlertTargetEntity_findAllGlobal" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t0.target_id AS [targetId], t0.[description] AS [description],
           t0.notification_type AS [notificationType], t0.[properties] AS [properties],
           t0.target_name AS [targetName], t0.is_global AS [isGlobal], t0.is_enabled AS [isEnabled]
    FROM {{schema}}.alert_target t0
    WHERE t0.is_global = 1
  </select>
</mapper>
```

FILE: AlertTargetEntity_findAllGlobal.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetEntity_findAllGlobal {
  List<AlertTargetEntity> AlertTargetEntity_findAllGlobal();
}
```

FILE: AlertTargetEntity_findByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntity_findByName">
  <select id="AlertTargetEntity_findByName" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t0.target_id AS [targetId], t0.[description] AS [description],
           t0.notification_type AS [notificationType], t0.[properties] AS [properties],
           t0.target_name AS [targetName], t0.is_global AS [isGlobal], t0.is_enabled AS [isEnabled]
    FROM {{schema}}.alert_target t0
    WHERE t0.target_name = #{targetName,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: AlertTargetEntity_findByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntity_findByName {
  List<AlertTargetEntity> AlertTargetEntity_findByName(@Param("targetName") String targetName);
}
```

FILE: AlertTargetEntity_findByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntity_findByIds">
  <select id="AlertTargetEntity_findByIds" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT t0.target_id AS [targetId], t0.[description] AS [description],
           t0.notification_type AS [notificationType], t0.[properties] AS [properties],
           t0.target_name AS [targetName], t0.is_global AS [isGlobal], t0.is_enabled AS [isEnabled]
    FROM {{schema}}.alert_target t0
    WHERE t0.target_id IN
      <foreach collection="targetIds" item="item" open="(" separator="," close=")">#{item,jdbcType=BIGINT}</foreach>
  </select>
</mapper>
```

FILE: AlertTargetEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;
import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntity_findByIds {
  List<AlertTargetEntity> AlertTargetEntity_findByIds(@Param("targetIds") Collection<Long> targetIds);
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached userEmail context block from the interface - ignored, not used anywhere in the translation.",
    "An environment block from the agent interface (working directory, platform, shell, OS version, current date, model name) - ignored, except that the model name is reported in the model field."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the input and from knowledge of EclipseLink, MyBatis and T-SQL only.",
    "Package: the input has the package org.apache.ambari.server.orm.entities, so all domain classes and mapper interfaces use it instead of Shop.",
    "Naming: a named query such as AlertCurrentEntity.findAll cannot keep its dot in a Java identifier or in a MyBatis statement id, so the dot is replaced by an underscore. The mapper interface, its file, its XML namespace and its single method and select id all carry that name, for example AlertCurrentEntity_findAll.",
    "Domain classes are plain result carriers: private fields with the JPA attribute names and types, one plain getter and setter per field (for example getIsDefault/setIsDefault, getEnabled/setEnabled with Integer), no annotations. The source's boolean convenience accessors, side effects in setters, helper methods, equals, hashCode and toString are omitted.",
    "Field initializers of the source (for example maintenanceState = \"OFF\", firmness = \"HARD\", enabled = 1) are dropped, because with callSettersOnNulls = false a NULL column would otherwise keep the Java default instead of becoming null as in EclipseLink.",
    "Association properties (alertHistory, alertDefinition, alertTarget, alertGroups, alertDefinitions, alertTargets, alertNotices) are kept as fields with getter and setter but are not populated: a single select with resultType maps only the columns of the entity's own table. Eager loading of associations is not reproduced, and the join tables alert_grouping and alert_group_target are therefore not read.",
    "alert_notice.target_id is mapped in the source only through the alertTarget association, so it is not selected.",
    "Columns whose @Column has no name (enabled, hash, uuid, description, properties) are assumed to be named after the field; EclipseLink would upper-case them, which is equivalent under the case-insensitive collation.",
    "JPQL path navigation over to-one associations is translated to INNER JOINs on the key of the referenced table, as EclipseLink does. alert_history.alert_id and alert_definition.definition_id are assumed to be unique (primary keys), so the joins do not multiply rows.",
    "AlertCurrentEntity.findByDefinitionId compares the foreign-key column alert_current.definition_id directly, without a join to alert_definition, on the assumption that EclipseLink optimizes navigation to the target primary key this way. With an enforced foreign key both forms return the same rows.",
    "Collection parameters (inlist, definitionIds, groupIds, alertStates, historyIds, targetIds) are declared as java.util.Collection and expanded with <foreach> into IN (?, ?, ...). They are assumed non-null, non-empty and below the SQL Server limit of 2100 parameters; an empty collection gives invalid SQL, and it is assumed the source fails as well.",
    "Parameter types follow the attribute types: Long for ids, cluster ids and timestamps, String for names and states. Every parameter carries a jdbcType (BIGINT or VARCHAR) so that a null argument is bound with a concrete type; a null argument in an equality yields no rows.",
    "String parameters are bound with setString (sent as Unicode by the driver default), the same as EclipseLink.",
    "The two projection queries (AlertHistoryEntity.findAllIdsInClusterBeforeDate and AlertHistoryEntity.findHistoryIdsByDefinitionId) return resultType map with the single key alertId.",
    "@Lob columns (alert_source, description, latest_text, alert_text, properties) are read as String through the default String type handler.",
    "No ORDER BY is added where the source has none; the row order of those queries is undefined in both versions.",
    "The EclipseLink query-results-cache hints on AlertDefinitionEntity.findByName have no MyBatis counterpart and are dropped.",
    "The @TableGenerator table ambari_sequences is only used for inserts and is not referenced, since only queries are translated.",
    "All column aliases are written in square brackets and equal the property names, because mapUnderscoreToCamelCase is false and auto-mapping matches by column label.",
    "{{schema}} is written unquoted before every table name, on the assumption that the replacement is a regular identifier or already carries its own quoting."
  ]
}
```