FILE: AlertCurrentEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity {

  private Long alertId;
  private Long historyId;
  private Long definitionId;
  private Long latestTimestamp;
  private String maintenanceState = "OFF";
  private Long originalTimestamp;
  private String latestText = null;
  private Long occurrences = Long.valueOf(1);
  private String firmness = "HARD";
  private AlertHistoryEntity alertHistory;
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
  private Integer enabled = Integer.valueOf(1);
  private String hash;
  private Integer scheduleInterval;
  private String serviceName;
  private String sourceType;
  private Integer ignoreHost = Integer.valueOf(0);
  private Integer repeatTolerance = Integer.valueOf(1);
  private Short repeatToleranceEnabled = Short.valueOf((short) 0);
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
  private Integer isDefault = Integer.valueOf(0);
  private String serviceName;
  private Set<AlertDefinitionEntity> alertDefinitions;
  private Set<AlertTargetEntity> alertTargets;

  public AlertGroupEntity() {
  }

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

  public AlertNoticeEntity() {
  }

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
  private Short isGlobal = Short.valueOf((short) 0);
  private Short isEnabled = Short.valueOf((short) 1);
  private Set<AlertGroupEntity> alertGroups;
  private List<AlertNoticeEntity> alertNotices;

  public AlertTargetEntity() {
  }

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
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      ac.[alert_id] AS [alertId],
      ac.[history_id] AS [historyId],
      ac.[definition_id] AS [definitionId],
      ac.[latest_timestamp] AS [latestTimestamp],
      ac.[maintenance_state] AS [maintenanceState],
      ac.[original_timestamp] AS [originalTimestamp],
      ac.[latest_text] AS [latestText],
      ac.[occurrences] AS [occurrences],
      ac.[firmness] AS [firmness]
    FROM [{{schema}}].[alert_current] ac
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentEntity_findAll {

  List<AlertCurrentEntity> findAll();
}
```

FILE: AlertCurrentEntity_findByCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByCluster">
  <select id="findByCluster" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      ac.[alert_id] AS [alertId],
      ac.[history_id] AS [historyId],
      ac.[definition_id] AS [definitionId],
      ac.[latest_timestamp] AS [latestTimestamp],
      ac.[maintenance_state] AS [maintenanceState],
      ac.[original_timestamp] AS [originalTimestamp],
      ac.[latest_text] AS [latestText],
      ac.[occurrences] AS [occurrences],
      ac.[firmness] AS [firmness]
    FROM [{{schema}}].[alert_current] ac
    INNER JOIN [{{schema}}].[alert_history] ah ON ah.[alert_id] = ac.[history_id]
    WHERE ah.[cluster_id] = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByCluster {

  List<AlertCurrentEntity> findByCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertCurrentEntity_findByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByDefinitionId">
  <select id="findByDefinitionId" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      ac.[alert_id] AS [alertId],
      ac.[history_id] AS [historyId],
      ac.[definition_id] AS [definitionId],
      ac.[latest_timestamp] AS [latestTimestamp],
      ac.[maintenance_state] AS [maintenanceState],
      ac.[original_timestamp] AS [originalTimestamp],
      ac.[latest_text] AS [latestText],
      ac.[occurrences] AS [occurrences],
      ac.[firmness] AS [firmness]
    FROM [{{schema}}].[alert_current] ac
    WHERE ac.[definition_id] = #{definitionId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByDefinitionId.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByDefinitionId {

  List<AlertCurrentEntity> findByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertCurrentEntity_findByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByService">
  <select id="findByService" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      ac.[alert_id] AS [alertId],
      ac.[history_id] AS [historyId],
      ac.[definition_id] AS [definitionId],
      ac.[latest_timestamp] AS [latestTimestamp],
      ac.[maintenance_state] AS [maintenanceState],
      ac.[original_timestamp] AS [originalTimestamp],
      ac.[latest_text] AS [latestText],
      ac.[occurrences] AS [occurrences],
      ac.[firmness] AS [firmness]
    FROM [{{schema}}].[alert_current] ac
    INNER JOIN [{{schema}}].[alert_history] ah ON ah.[alert_id] = ac.[history_id]
    INNER JOIN [{{schema}}].[alert_definition] ad ON ad.[definition_id] = ah.[alert_definition_id]
    WHERE ah.[cluster_id] = #{clusterId,jdbcType=BIGINT}
      AND ah.[service_name] = #{serviceName,jdbcType=VARCHAR}
    <choose>
      <when test="inlist != null and inlist.size() != 0">
        AND ad.[scope] IN
        <foreach collection="inlist" item="item" open="(" separator="," close=")">
          #{item,jdbcType=VARCHAR}
        </foreach>
      </when>
      <otherwise>
        AND 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByService {

  List<AlertCurrentEntity> findByService(@Param("clusterId") Long clusterId,
      @Param("serviceName") String serviceName,
      @Param("inlist") List<String> inlist);
}
```

FILE: AlertCurrentEntity_findByHostAndName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByHostAndName">
  <select id="findByHostAndName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      ac.[alert_id] AS [alertId],
      ac.[history_id] AS [historyId],
      ac.[definition_id] AS [definitionId],
      ac.[latest_timestamp] AS [latestTimestamp],
      ac.[maintenance_state] AS [maintenanceState],
      ac.[original_timestamp] AS [originalTimestamp],
      ac.[latest_text] AS [latestText],
      ac.[occurrences] AS [occurrences],
      ac.[firmness] AS [firmness]
    FROM [{{schema}}].[alert_current] ac
    INNER JOIN [{{schema}}].[alert_history] ah ON ah.[alert_id] = ac.[history_id]
    INNER JOIN [{{schema}}].[alert_definition] ad ON ad.[definition_id] = ah.[alert_definition_id]
    WHERE ah.[cluster_id] = #{clusterId,jdbcType=BIGINT}
      AND ad.[definition_name] = #{definitionName,jdbcType=VARCHAR}
      AND ah.[host_name] = #{hostName,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByHostAndName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByHostAndName {

  List<AlertCurrentEntity> findByHostAndName(@Param("clusterId") Long clusterId,
      @Param("definitionName") String definitionName,
      @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntity_findByNameAndNoHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByNameAndNoHost">
  <select id="findByNameAndNoHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      ac.[alert_id] AS [alertId],
      ac.[history_id] AS [historyId],
      ac.[definition_id] AS [definitionId],
      ac.[latest_timestamp] AS [latestTimestamp],
      ac.[maintenance_state] AS [maintenanceState],
      ac.[original_timestamp] AS [originalTimestamp],
      ac.[latest_text] AS [latestText],
      ac.[occurrences] AS [occurrences],
      ac.[firmness] AS [firmness]
    FROM [{{schema}}].[alert_current] ac
    INNER JOIN [{{schema}}].[alert_history] ah ON ah.[alert_id] = ac.[history_id]
    INNER JOIN [{{schema}}].[alert_definition] ad ON ad.[definition_id] = ah.[alert_definition_id]
    WHERE ah.[cluster_id] = #{clusterId,jdbcType=BIGINT}
      AND ad.[definition_name] = #{definitionName,jdbcType=VARCHAR}
      AND ah.[host_name] IS NULL
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByNameAndNoHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByNameAndNoHost {

  List<AlertCurrentEntity> findByNameAndNoHost(@Param("clusterId") Long clusterId,
      @Param("definitionName") String definitionName);
}
```

FILE: AlertCurrentEntity_findByHostComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByHostComponent">
  <select id="findByHostComponent" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      ac.[alert_id] AS [alertId],
      ac.[history_id] AS [historyId],
      ac.[definition_id] AS [definitionId],
      ac.[latest_timestamp] AS [latestTimestamp],
      ac.[maintenance_state] AS [maintenanceState],
      ac.[original_timestamp] AS [originalTimestamp],
      ac.[latest_text] AS [latestText],
      ac.[occurrences] AS [occurrences],
      ac.[firmness] AS [firmness]
    FROM [{{schema}}].[alert_current] ac
    INNER JOIN [{{schema}}].[alert_history] ah ON ah.[alert_id] = ac.[history_id]
    WHERE ah.[service_name] = #{serviceName,jdbcType=VARCHAR}
      AND ah.[component_name] = #{componentName,jdbcType=VARCHAR}
      AND ah.[host_name] = #{hostName,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByHostComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByHostComponent {

  List<AlertCurrentEntity> findByHostComponent(@Param("serviceName") String serviceName,
      @Param("componentName") String componentName,
      @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntity_findByHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByHost">
  <select id="findByHost" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      ac.[alert_id] AS [alertId],
      ac.[history_id] AS [historyId],
      ac.[definition_id] AS [definitionId],
      ac.[latest_timestamp] AS [latestTimestamp],
      ac.[maintenance_state] AS [maintenanceState],
      ac.[original_timestamp] AS [originalTimestamp],
      ac.[latest_text] AS [latestText],
      ac.[occurrences] AS [occurrences],
      ac.[firmness] AS [firmness]
    FROM [{{schema}}].[alert_current] ac
    INNER JOIN [{{schema}}].[alert_history] ah ON ah.[alert_id] = ac.[history_id]
    WHERE ah.[host_name] = #{hostName,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByHost.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByHost {

  List<AlertCurrentEntity> findByHost(@Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntity_findByServiceName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findByServiceName">
  <select id="findByServiceName" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      ac.[alert_id] AS [alertId],
      ac.[history_id] AS [historyId],
      ac.[definition_id] AS [definitionId],
      ac.[latest_timestamp] AS [latestTimestamp],
      ac.[maintenance_state] AS [maintenanceState],
      ac.[original_timestamp] AS [originalTimestamp],
      ac.[latest_text] AS [latestText],
      ac.[occurrences] AS [occurrences],
      ac.[firmness] AS [firmness]
    FROM [{{schema}}].[alert_current] ac
    INNER JOIN [{{schema}}].[alert_history] ah ON ah.[alert_id] = ac.[history_id]
    WHERE ah.[service_name] = #{serviceName,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findByServiceName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntity_findByServiceName {

  List<AlertCurrentEntity> findByServiceName(@Param("serviceName") String serviceName);
}
```

FILE: AlertCurrentEntity_findDisabled.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntity_findDisabled">
  <select id="findDisabled" resultType="org.apache.ambari.server.orm.entities.AlertCurrentEntity">
    SELECT
      ac.[alert_id] AS [alertId],
      ac.[history_id] AS [historyId],
      ac.[definition_id] AS [definitionId],
      ac.[latest_timestamp] AS [latestTimestamp],
      ac.[maintenance_state] AS [maintenanceState],
      ac.[original_timestamp] AS [originalTimestamp],
      ac.[latest_text] AS [latestText],
      ac.[occurrences] AS [occurrences],
      ac.[firmness] AS [firmness]
    FROM [{{schema}}].[alert_current] ac
    INNER JOIN [{{schema}}].[alert_definition] ad ON ad.[definition_id] = ac.[definition_id]
    WHERE ad.[enabled] = 0
  </select>
</mapper>
```

FILE: AlertCurrentEntity_findDisabled.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentEntity_findDisabled {

  List<AlertCurrentEntity> findDisabled();
}
```

FILE: AlertDefinitionEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      ad.[definition_id] AS [definitionId],
      ad.[alert_source] AS [source],
      ad.[cluster_id] AS [clusterId],
      ad.[component_name] AS [componentName],
      ad.[definition_name] AS [definitionName],
      ad.[label] AS [label],
      ad.[help_url] AS [helpURL],
      ad.[description] AS [description],
      ad.[scope] AS [scope],
      ad.[enabled] AS [enabled],
      ad.[hash] AS [hash],
      ad.[schedule_interval] AS [scheduleInterval],
      ad.[service_name] AS [serviceName],
      ad.[source_type] AS [sourceType],
      ad.[ignore_host] AS [ignoreHost],
      ad.[repeat_tolerance] AS [repeatTolerance],
      ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] ad
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertDefinitionEntity_findAll {

  List<AlertDefinitionEntity> findAll();
}
```

FILE: AlertDefinitionEntity_findAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      ad.[definition_id] AS [definitionId],
      ad.[alert_source] AS [source],
      ad.[cluster_id] AS [clusterId],
      ad.[component_name] AS [componentName],
      ad.[definition_name] AS [definitionName],
      ad.[label] AS [label],
      ad.[help_url] AS [helpURL],
      ad.[description] AS [description],
      ad.[scope] AS [scope],
      ad.[enabled] AS [enabled],
      ad.[hash] AS [hash],
      ad.[schedule_interval] AS [scheduleInterval],
      ad.[service_name] AS [serviceName],
      ad.[source_type] AS [sourceType],
      ad.[ignore_host] AS [ignoreHost],
      ad.[repeat_tolerance] AS [repeatTolerance],
      ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] ad
    WHERE ad.[cluster_id] = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findAllInCluster {

  List<AlertDefinitionEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findAllEnabledInCluster">
  <select id="findAllEnabledInCluster" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      ad.[definition_id] AS [definitionId],
      ad.[alert_source] AS [source],
      ad.[cluster_id] AS [clusterId],
      ad.[component_name] AS [componentName],
      ad.[definition_name] AS [definitionName],
      ad.[label] AS [label],
      ad.[help_url] AS [helpURL],
      ad.[description] AS [description],
      ad.[scope] AS [scope],
      ad.[enabled] AS [enabled],
      ad.[hash] AS [hash],
      ad.[schedule_interval] AS [scheduleInterval],
      ad.[service_name] AS [serviceName],
      ad.[source_type] AS [sourceType],
      ad.[ignore_host] AS [ignoreHost],
      ad.[repeat_tolerance] AS [repeatTolerance],
      ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] ad
    WHERE ad.[cluster_id] = #{clusterId,jdbcType=BIGINT}
      AND ad.[enabled] = 1
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findAllEnabledInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findAllEnabledInCluster {

  List<AlertDefinitionEntity> findAllEnabledInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findByName">
  <select id="findByName" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      ad.[definition_id] AS [definitionId],
      ad.[alert_source] AS [source],
      ad.[cluster_id] AS [clusterId],
      ad.[component_name] AS [componentName],
      ad.[definition_name] AS [definitionName],
      ad.[label] AS [label],
      ad.[help_url] AS [helpURL],
      ad.[description] AS [description],
      ad.[scope] AS [scope],
      ad.[enabled] AS [enabled],
      ad.[hash] AS [hash],
      ad.[schedule_interval] AS [scheduleInterval],
      ad.[service_name] AS [serviceName],
      ad.[source_type] AS [sourceType],
      ad.[ignore_host] AS [ignoreHost],
      ad.[repeat_tolerance] AS [repeatTolerance],
      ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] ad
    WHERE ad.[definition_name] = #{definitionName,jdbcType=VARCHAR}
      AND ad.[cluster_id] = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findByName {

  List<AlertDefinitionEntity> findByName(@Param("definitionName") String definitionName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findByService">
  <select id="findByService" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      ad.[definition_id] AS [definitionId],
      ad.[alert_source] AS [source],
      ad.[cluster_id] AS [clusterId],
      ad.[component_name] AS [componentName],
      ad.[definition_name] AS [definitionName],
      ad.[label] AS [label],
      ad.[help_url] AS [helpURL],
      ad.[description] AS [description],
      ad.[scope] AS [scope],
      ad.[enabled] AS [enabled],
      ad.[hash] AS [hash],
      ad.[schedule_interval] AS [scheduleInterval],
      ad.[service_name] AS [serviceName],
      ad.[source_type] AS [sourceType],
      ad.[ignore_host] AS [ignoreHost],
      ad.[repeat_tolerance] AS [repeatTolerance],
      ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] ad
    WHERE ad.[service_name] = #{serviceName,jdbcType=VARCHAR}
      AND ad.[cluster_id] = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findByService.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findByService {

  List<AlertDefinitionEntity> findByService(@Param("serviceName") String serviceName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findByServiceAndComponent">
  <select id="findByServiceAndComponent" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      ad.[definition_id] AS [definitionId],
      ad.[alert_source] AS [source],
      ad.[cluster_id] AS [clusterId],
      ad.[component_name] AS [componentName],
      ad.[definition_name] AS [definitionName],
      ad.[label] AS [label],
      ad.[help_url] AS [helpURL],
      ad.[description] AS [description],
      ad.[scope] AS [scope],
      ad.[enabled] AS [enabled],
      ad.[hash] AS [hash],
      ad.[schedule_interval] AS [scheduleInterval],
      ad.[service_name] AS [serviceName],
      ad.[source_type] AS [sourceType],
      ad.[ignore_host] AS [ignoreHost],
      ad.[repeat_tolerance] AS [repeatTolerance],
      ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] ad
    WHERE ad.[service_name] = #{serviceName,jdbcType=VARCHAR}
      AND ad.[component_name] = #{componentName,jdbcType=VARCHAR}
      AND ad.[cluster_id] = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findByServiceAndComponent.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findByServiceAndComponent {

  List<AlertDefinitionEntity> findByServiceAndComponent(@Param("serviceName") String serviceName,
      @Param("componentName") String componentName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntity_findByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      ad.[definition_id] AS [definitionId],
      ad.[alert_source] AS [source],
      ad.[cluster_id] AS [clusterId],
      ad.[component_name] AS [componentName],
      ad.[definition_name] AS [definitionName],
      ad.[label] AS [label],
      ad.[help_url] AS [helpURL],
      ad.[description] AS [description],
      ad.[scope] AS [scope],
      ad.[enabled] AS [enabled],
      ad.[hash] AS [hash],
      ad.[schedule_interval] AS [scheduleInterval],
      ad.[service_name] AS [serviceName],
      ad.[source_type] AS [sourceType],
      ad.[ignore_host] AS [ignoreHost],
      ad.[repeat_tolerance] AS [repeatTolerance],
      ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] ad
    WHERE
    <choose>
      <when test="definitionIds != null and definitionIds.size() != 0">
        ad.[definition_id] IN
        <foreach collection="definitionIds" item="item" open="(" separator="," close=")">
          #{item,jdbcType=BIGINT}
        </foreach>
      </when>
      <otherwise>
        1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findByIds {

  List<AlertDefinitionEntity> findByIds(@Param("definitionIds") List<Long> definitionIds);
}
```

FILE: AlertDefinitionEntity_findBySourceType.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntity_findBySourceType">
  <select id="findBySourceType" resultType="org.apache.ambari.server.orm.entities.AlertDefinitionEntity">
    SELECT
      ad.[definition_id] AS [definitionId],
      ad.[alert_source] AS [source],
      ad.[cluster_id] AS [clusterId],
      ad.[component_name] AS [componentName],
      ad.[definition_name] AS [definitionName],
      ad.[label] AS [label],
      ad.[help_url] AS [helpURL],
      ad.[description] AS [description],
      ad.[scope] AS [scope],
      ad.[enabled] AS [enabled],
      ad.[hash] AS [hash],
      ad.[schedule_interval] AS [scheduleInterval],
      ad.[service_name] AS [serviceName],
      ad.[source_type] AS [sourceType],
      ad.[ignore_host] AS [ignoreHost],
      ad.[repeat_tolerance] AS [repeatTolerance],
      ad.[repeat_tolerance_enabled] AS [repeatToleranceEnabled]
    FROM [{{schema}}].[alert_definition] ad
    WHERE ad.[cluster_id] = #{clusterId,jdbcType=BIGINT}
      AND ad.[source_type] = #{sourceType,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: AlertDefinitionEntity_findBySourceType.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntity_findBySourceType {

  List<AlertDefinitionEntity> findBySourceType(@Param("clusterId") Long clusterId,
      @Param("sourceType") String sourceType);
}
```

FILE: AlertGroupEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT
      ag.[group_id] AS [groupId],
      ag.[cluster_id] AS [clusterId],
      ag.[group_name] AS [groupName],
      ag.[is_default] AS [isDefault],
      ag.[service_name] AS [serviceName]
    FROM [{{schema}}].[alert_group] ag
  </select>
</mapper>
```

FILE: AlertGroupEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertGroupEntity_findAll {

  List<AlertGroupEntity> findAll();
}
```

FILE: AlertGroupEntity_findAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT
      ag.[group_id] AS [groupId],
      ag.[cluster_id] AS [clusterId],
      ag.[group_name] AS [groupName],
      ag.[is_default] AS [isDefault],
      ag.[service_name] AS [serviceName]
    FROM [{{schema}}].[alert_group] ag
    WHERE ag.[cluster_id] = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertGroupEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntity_findAllInCluster {

  List<AlertGroupEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntity_findByNameInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findByNameInCluster">
  <select id="findByNameInCluster" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT
      ag.[group_id] AS [groupId],
      ag.[cluster_id] AS [clusterId],
      ag.[group_name] AS [groupName],
      ag.[is_default] AS [isDefault],
      ag.[service_name] AS [serviceName]
    FROM [{{schema}}].[alert_group] ag
    WHERE ag.[group_name] = #{groupName,jdbcType=VARCHAR}
      AND ag.[cluster_id] = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertGroupEntity_findByNameInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntity_findByNameInCluster {

  List<AlertGroupEntity> findByNameInCluster(@Param("groupName") String groupName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntity_findServiceDefaultGroup.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findServiceDefaultGroup">
  <select id="findServiceDefaultGroup" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT
      ag.[group_id] AS [groupId],
      ag.[cluster_id] AS [clusterId],
      ag.[group_name] AS [groupName],
      ag.[is_default] AS [isDefault],
      ag.[service_name] AS [serviceName]
    FROM [{{schema}}].[alert_group] ag
    WHERE ag.[cluster_id] = #{clusterId,jdbcType=BIGINT}
      AND ag.[service_name] = #{serviceName,jdbcType=VARCHAR}
      AND ag.[is_default] = 1
  </select>
</mapper>
```

FILE: AlertGroupEntity_findServiceDefaultGroup.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntity_findServiceDefaultGroup {

  List<AlertGroupEntity> findServiceDefaultGroup(@Param("clusterId") Long clusterId,
      @Param("serviceName") String serviceName);
}
```

FILE: AlertGroupEntity_findByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntity_findByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertGroupEntity">
    SELECT
      ag.[group_id] AS [groupId],
      ag.[cluster_id] AS [clusterId],
      ag.[group_name] AS [groupName],
      ag.[is_default] AS [isDefault],
      ag.[service_name] AS [serviceName]
    FROM [{{schema}}].[alert_group] ag
    WHERE
    <choose>
      <when test="groupIds != null and groupIds.size() != 0">
        ag.[group_id] IN
        <foreach collection="groupIds" item="item" open="(" separator="," close=")">
          #{item,jdbcType=BIGINT}
        </foreach>
      </when>
      <otherwise>
        1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: AlertGroupEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntity_findByIds {

  List<AlertGroupEntity> findByIds(@Param("groupIds") List<Long> groupIds);
}
```

FILE: AlertHistoryEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT
      ah.[alert_id] AS [alertId],
      ah.[alert_instance] AS [alertInstance],
      ah.[alert_label] AS [alertLabel],
      ah.[alert_state] AS [alertState],
      ah.[alert_text] AS [alertText],
      ah.[alert_timestamp] AS [alertTimestamp],
      ah.[cluster_id] AS [clusterId],
      ah.[component_name] AS [componentName],
      ah.[host_name] AS [hostName],
      ah.[service_name] AS [serviceName],
      ah.[alert_definition_id] AS [alertDefinitionId]
    FROM [{{schema}}].[alert_history] ah
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertHistoryEntity_findAll {

  List<AlertHistoryEntity> findAll();
}
```

FILE: AlertHistoryEntity_findAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInCluster">
  <select id="findAllInCluster" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT
      ah.[alert_id] AS [alertId],
      ah.[alert_instance] AS [alertInstance],
      ah.[alert_label] AS [alertLabel],
      ah.[alert_state] AS [alertState],
      ah.[alert_text] AS [alertText],
      ah.[alert_timestamp] AS [alertTimestamp],
      ah.[cluster_id] AS [clusterId],
      ah.[component_name] AS [componentName],
      ah.[host_name] AS [hostName],
      ah.[service_name] AS [serviceName],
      ah.[alert_definition_id] AS [alertDefinitionId]
    FROM [{{schema}}].[alert_history] ah
    WHERE ah.[cluster_id] = #{clusterId,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInCluster.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInCluster {

  List<AlertHistoryEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertHistoryEntity_findAllInClusterWithState.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInClusterWithState">
  <select id="findAllInClusterWithState" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT
      ah.[alert_id] AS [alertId],
      ah.[alert_instance] AS [alertInstance],
      ah.[alert_label] AS [alertLabel],
      ah.[alert_state] AS [alertState],
      ah.[alert_text] AS [alertText],
      ah.[alert_timestamp] AS [alertTimestamp],
      ah.[cluster_id] AS [clusterId],
      ah.[component_name] AS [componentName],
      ah.[host_name] AS [hostName],
      ah.[service_name] AS [serviceName],
      ah.[alert_definition_id] AS [alertDefinitionId]
    FROM [{{schema}}].[alert_history] ah
    WHERE ah.[cluster_id] = #{clusterId,jdbcType=BIGINT}
    <choose>
      <when test="alertStates != null and alertStates.size() != 0">
        AND ah.[alert_state] IN
        <foreach collection="alertStates" item="item" open="(" separator="," close=")">
          #{item,jdbcType=VARCHAR}
        </foreach>
      </when>
      <otherwise>
        AND 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInClusterWithState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInClusterWithState {

  List<AlertHistoryEntity> findAllInClusterWithState(@Param("clusterId") Long clusterId,
      @Param("alertStates") List<String> alertStates);
}
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInClusterBetweenDates">
  <select id="findAllInClusterBetweenDates" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT
      ah.[alert_id] AS [alertId],
      ah.[alert_instance] AS [alertInstance],
      ah.[alert_label] AS [alertLabel],
      ah.[alert_state] AS [alertState],
      ah.[alert_text] AS [alertText],
      ah.[alert_timestamp] AS [alertTimestamp],
      ah.[cluster_id] AS [clusterId],
      ah.[component_name] AS [componentName],
      ah.[host_name] AS [hostName],
      ah.[service_name] AS [serviceName],
      ah.[alert_definition_id] AS [alertDefinitionId]
    FROM [{{schema}}].[alert_history] ah
    WHERE ah.[cluster_id] = #{clusterId,jdbcType=BIGINT}
      AND ah.[alert_timestamp] BETWEEN #{startDate,jdbcType=BIGINT} AND #{endDate,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInClusterBetweenDates.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInClusterBetweenDates {

  List<AlertHistoryEntity> findAllInClusterBetweenDates(@Param("clusterId") Long clusterId,
      @Param("startDate") Long startDate,
      @Param("endDate") Long endDate);
}
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInClusterBeforeDate">
  <select id="findAllInClusterBeforeDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT
      ah.[alert_id] AS [alertId],
      ah.[alert_instance] AS [alertInstance],
      ah.[alert_label] AS [alertLabel],
      ah.[alert_state] AS [alertState],
      ah.[alert_text] AS [alertText],
      ah.[alert_timestamp] AS [alertTimestamp],
      ah.[cluster_id] AS [clusterId],
      ah.[component_name] AS [componentName],
      ah.[host_name] AS [hostName],
      ah.[service_name] AS [serviceName],
      ah.[alert_definition_id] AS [alertDefinitionId]
    FROM [{{schema}}].[alert_history] ah
    WHERE ah.[cluster_id] = #{clusterId,jdbcType=BIGINT}
      AND ah.[alert_timestamp] &lt;= #{beforeDate,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInClusterBeforeDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInClusterBeforeDate {

  List<AlertHistoryEntity> findAllInClusterBeforeDate(@Param("clusterId") Long clusterId,
      @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntity_findAllIdsInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllIdsInClusterBeforeDate">
  <select id="findAllIdsInClusterBeforeDate" resultType="map">
    SELECT
      ah.[alert_id] AS [alertId]
    FROM [{{schema}}].[alert_history] ah
    WHERE ah.[cluster_id] = #{clusterId,jdbcType=BIGINT}
      AND ah.[alert_timestamp] &lt;= #{beforeDate,jdbcType=BIGINT}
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

  List<Map<String, Object>> findAllIdsInClusterBeforeDate(@Param("clusterId") Long clusterId,
      @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findAllInClusterAfterDate">
  <select id="findAllInClusterAfterDate" resultType="org.apache.ambari.server.orm.entities.AlertHistoryEntity">
    SELECT
      ah.[alert_id] AS [alertId],
      ah.[alert_instance] AS [alertInstance],
      ah.[alert_label] AS [alertLabel],
      ah.[alert_state] AS [alertState],
      ah.[alert_text] AS [alertText],
      ah.[alert_timestamp] AS [alertTimestamp],
      ah.[cluster_id] AS [clusterId],
      ah.[component_name] AS [componentName],
      ah.[host_name] AS [hostName],
      ah.[service_name] AS [serviceName],
      ah.[alert_definition_id] AS [alertDefinitionId]
    FROM [{{schema}}].[alert_history] ah
    WHERE ah.[cluster_id] = #{clusterId,jdbcType=BIGINT}
      AND ah.[alert_timestamp] &gt;= #{afterDate,jdbcType=BIGINT}
  </select>
</mapper>
```

FILE: AlertHistoryEntity_findAllInClusterAfterDate.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntity_findAllInClusterAfterDate {

  List<AlertHistoryEntity> findAllInClusterAfterDate(@Param("clusterId") Long clusterId,
      @Param("afterDate") Long afterDate);
}
```

FILE: AlertHistoryEntity_findHistoryIdsByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntity_findHistoryIdsByDefinitionId">
  <select id="findHistoryIdsByDefinitionId" resultType="map">
    SELECT
      ah.[alert_id] AS [alertId]
    FROM [{{schema}}].[alert_history] ah
    WHERE ah.[alert_definition_id] = #{definitionId,jdbcType=BIGINT}
    ORDER BY ah.[alert_id]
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

  List<Map<String, Object>> findHistoryIdsByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertNoticeEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntity_findAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT
      an.[notification_id] AS [notificationId],
      an.[notify_state] AS [notifyState],
      an.[uuid] AS [uuid],
      an.[history_id] AS [historyId]
    FROM [{{schema}}].[alert_notice] an
  </select>
</mapper>
```

FILE: AlertNoticeEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertNoticeEntity_findAll {

  List<AlertNoticeEntity> findAll();
}
```

FILE: AlertNoticeEntity_findByState.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntity_findByState">
  <select id="findByState" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT
      an.[notification_id] AS [notificationId],
      an.[notify_state] AS [notifyState],
      an.[uuid] AS [uuid],
      an.[history_id] AS [historyId]
    FROM [{{schema}}].[alert_notice] an
    WHERE an.[notify_state] = #{notifyState,jdbcType=VARCHAR}
    ORDER BY an.[notification_id]
  </select>
</mapper>
```

FILE: AlertNoticeEntity_findByState.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntity_findByState {

  List<AlertNoticeEntity> findByState(@Param("notifyState") String notifyState);
}
```

FILE: AlertNoticeEntity_findByUuid.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntity_findByUuid">
  <select id="findByUuid" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT
      an.[notification_id] AS [notificationId],
      an.[notify_state] AS [notifyState],
      an.[uuid] AS [uuid],
      an.[history_id] AS [historyId]
    FROM [{{schema}}].[alert_notice] an
    WHERE an.[uuid] = #{uuid,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: AlertNoticeEntity_findByUuid.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntity_findByUuid {

  List<AlertNoticeEntity> findByUuid(@Param("uuid") String uuid);
}
```

FILE: AlertNoticeEntity_findByHistoryIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntity_findByHistoryIds">
  <select id="findByHistoryIds" resultType="org.apache.ambari.server.orm.entities.AlertNoticeEntity">
    SELECT
      an.[notification_id] AS [notificationId],
      an.[notify_state] AS [notifyState],
      an.[uuid] AS [uuid],
      an.[history_id] AS [historyId]
    FROM [{{schema}}].[alert_notice] an
    WHERE
    <choose>
      <when test="historyIds != null and historyIds.size() != 0">
        an.[history_id] IN
        <foreach collection="historyIds" item="item" open="(" separator="," close=")">
          #{item,jdbcType=BIGINT}
        </foreach>
      </when>
      <otherwise>
        1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: AlertNoticeEntity_findByHistoryIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntity_findByHistoryIds {

  List<AlertNoticeEntity> findByHistoryIds(@Param("historyIds") List<Long> historyIds);
}
```

FILE: AlertTargetEntity_findAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntity_findAll">
  <select id="findAll" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT
      tgt.[target_id] AS [targetId],
      tgt.[description] AS [description],
      tgt.[notification_type] AS [notificationType],
      tgt.[properties] AS [properties],
      tgt.[target_name] AS [targetName],
      tgt.[is_global] AS [isGlobal],
      tgt.[is_enabled] AS [isEnabled]
    FROM [{{schema}}].[alert_target] tgt
  </select>
</mapper>
```

FILE: AlertTargetEntity_findAll.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetEntity_findAll {

  List<AlertTargetEntity> findAll();
}
```

FILE: AlertTargetEntity_findAllGlobal.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntity_findAllGlobal">
  <select id="findAllGlobal" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT
      tgt.[target_id] AS [targetId],
      tgt.[description] AS [description],
      tgt.[notification_type] AS [notificationType],
      tgt.[properties] AS [properties],
      tgt.[target_name] AS [targetName],
      tgt.[is_global] AS [isGlobal],
      tgt.[is_enabled] AS [isEnabled]
    FROM [{{schema}}].[alert_target] tgt
    WHERE tgt.[is_global] = 1
  </select>
</mapper>
```

FILE: AlertTargetEntity_findAllGlobal.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetEntity_findAllGlobal {

  List<AlertTargetEntity> findAllGlobal();
}
```

FILE: AlertTargetEntity_findByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntity_findByName">
  <select id="findByName" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT
      tgt.[target_id] AS [targetId],
      tgt.[description] AS [description],
      tgt.[notification_type] AS [notificationType],
      tgt.[properties] AS [properties],
      tgt.[target_name] AS [targetName],
      tgt.[is_global] AS [isGlobal],
      tgt.[is_enabled] AS [isEnabled]
    FROM [{{schema}}].[alert_target] tgt
    WHERE tgt.[target_name] = #{targetName,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: AlertTargetEntity_findByName.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntity_findByName {

  List<AlertTargetEntity> findByName(@Param("targetName") String targetName);
}
```

FILE: AlertTargetEntity_findByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntity_findByIds">
  <select id="findByIds" resultType="org.apache.ambari.server.orm.entities.AlertTargetEntity">
    SELECT
      tgt.[target_id] AS [targetId],
      tgt.[description] AS [description],
      tgt.[notification_type] AS [notificationType],
      tgt.[properties] AS [properties],
      tgt.[target_name] AS [targetName],
      tgt.[is_global] AS [isGlobal],
      tgt.[is_enabled] AS [isEnabled]
    FROM [{{schema}}].[alert_target] tgt
    WHERE
    <choose>
      <when test="targetIds != null and targetIds.size() != 0">
        tgt.[target_id] IN
        <foreach collection="targetIds" item="item" open="(" separator="," close=")">
          #{item,jdbcType=BIGINT}
        </foreach>
      </when>
      <otherwise>
        1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: AlertTargetEntity_findByIds.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntity_findByIds {

  List<AlertTargetEntity> findByIds(@Param("targetIds") List<Long> targetIds);
}
```

REPORT:
```json
{
  "model": "Fable 5.2 (claude-fable-5-2), running as a Claude agent built on Anthropic's Claude Agent SDK",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "An automatically attached system reminder carrying the user's e-mail address: ignored, not used in the translation and not reproduced here.",
    "A system/environment block from the agent interface (agent identity, working directory, platform, shell, OS version, today's date, model name, guidance on untrusted files): ignored, except for the model name reported above."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation is written from the message and from prior knowledge of EclipseLink, MyBatis and T-SQL only.",
    "The package of all domain classes and mapper interfaces is the package of the input, org.apache.ambari.server.orm.entities.",
    "A JPA query name such as AlertCurrentEntity.findAll cannot be a Java identifier or a MyBatis statement id (dots are not allowed), so each query became the mapper interface <Entity>_<query> (e.g. AlertCurrentEntity_findAll) holding the single method <query> (e.g. findAll); the mapper namespace is the full name of that interface.",
    "The input uses field access, so the persistent properties are the annotated fields; they keep their names and types (e.g. source, helpURL, enabled, ignoreHost, isDefault, isGlobal, isEnabled, repeatToleranceEnabled). Each has a plain getter and setter (getEnabled returns Integer, getIsDefault, getIsGlobal, getIsEnabled and so on). The boolean convenience accessors, setters with side effects, equals/hashCode/toString, getAlertDefinitionHash, collection helpers and @PreRemove callbacks of the input were dropped.",
    "Relationship properties (alertHistory, alertDefinition, alertTarget, alertGroups, alertDefinitions, alertTargets, alertNotices) are kept as plain fields with getter and setter but are not populated, because the prescribed shape (one select with resultType and auto-mapping) has no place for association loading. Each query returns the rows of the entity's own table with every column-backed property filled. alert_notice.target_id is not exposed, because the input has no scalar property for it.",
    "Columns are aliased to the property names because mapUnderscoreToCamelCase is false; identifiers are bracket-quoted and the schema is written as [{{schema}}].",
    "JPQL path navigation (alert.alertHistory..., alert.alertHistory.alertDefinition..., alert.alertDefinition.enabled) is translated to INNER JOINs, which is what EclipseLink generates. alert.alertDefinition.definitionId is compared on the foreign key column alert_current.definition_id without a join; this gives the same rows as long as the declared foreign keys are enforced.",
    "EclipseLink loads the eager relationships with secondary selects, not with joins in the main query, so they do not change the rows returned by the main query.",
    "Collection-valued parameters (inlist, alertStates, definitionIds, groupIds, historyIds, targetIds) are declared as java.util.List and expanded with <foreach> into one bound parameter per element. A null or empty list yields no rows (predicate 1 = 0) instead of invalid SQL.",
    "Scalar parameters are Long for bigint columns and String for varchar columns. A null parameter value gives no rows for '= ?' comparisons, as in the source; jdbcType is given on every parameter so that nulls are bound with a concrete type instead of OTHER.",
    "The two projection queries (AlertHistoryEntity.findAllIdsInClusterBeforeDate and AlertHistoryEntity.findHistoryIdsByDefinitionId) use resultType=\"map\" and return List<Map<String, Object>> with the single key alertId (a Long).",
    "No ORDER BY was added where the source has none, so the order of those rows is unspecified, as in the source; the two ORDER BY clauses of the source are kept.",
    "The EclipseLink query-results-cache hints, the @TableGenerator definitions (the ambari_sequences table is used only for id generation and is read by no query) and the cascade settings have no counterpart in the read-only MyBatis translation and were not translated.",
    "The DOCTYPE uses the https system id of the MyBatis mapper DTD, which MyBatis resolves offline."
  ]
}
```