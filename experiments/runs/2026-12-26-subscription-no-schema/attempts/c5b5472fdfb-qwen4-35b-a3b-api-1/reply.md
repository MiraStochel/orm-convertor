FILE: AlertCurrentEntity.java | JavaEntity
```java
package Shop;

/**
 * The most recently received alert data for a given instance.
 */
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
}
```

FILE: AlertDefinitionEntity.java | JavaEntity
```java
package Shop;

/**
 * An alert that needs to run in the system. Each received alert from an agent
 * is an instance of this template.
 */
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
}
```

FILE: AlertGroupEntity.java | JavaEntity
```java
package Shop;

/**
 * The logical groupings of alert definitions, used to define what alerts an
 * alert target should be notified on.
 */
public class AlertGroupEntity {

  private Long groupId;

  private Long clusterId;

  private String groupName;

  private Integer isDefault;

  private String serviceName;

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
}
```

FILE: AlertHistoryEntity.java | JavaEntity
```java
package Shop;

/**
 * An instance of an alert state change that was received.
 */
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
package Shop;

/**
 * The need to dispatch a notification to an alert target.
 */
public class AlertNoticeEntity {

  private Long notificationId;

  private String notifyState;

  private String uuid;

  private Long historyId;

  private Long targetId;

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

  public Long getHistoryId() {
    return historyId;
  }

  public void setHistoryId(Long historyId) {
    this.historyId = historyId;
  }

  public Long getTargetId() {
    return targetId;
  }

  public void setTargetId(Long targetId) {
    this.targetId = targetId;
  }
}
```

FILE: AlertTargetEntity.java | JavaEntity
```java
package Shop;

/**
 * The audience that will receive dispatches when an alert is triggered.
 */
public class AlertTargetEntity {

  private Long targetId;

  private String description;

  private String notificationType;

  private String properties;

  private String targetName;

  private Short isGlobal;

  private Short isEnabled;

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
}
```

FILE: AlertCurrentEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindAll">
  <select id="findAll" resultType="Shop.AlertCurrentEntity">
    SELECT
      ac.alert_id AS alertId,
      ac.history_id AS historyId,
      ac.definition_id AS definitionId,
      ac.latest_timestamp AS latestTimestamp,
      ac.maintenance_state AS maintenanceState,
      ac.original_timestamp AS originalTimestamp,
      ac.latest_text AS latestText,
      ac.occurrences AS occurrences,
      ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertCurrentEntityFindAll {
  List<AlertCurrentEntity> findAll();
}
```

FILE: AlertCurrentEntityFindByCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByCluster">
  <select id="findByCluster" resultType="Shop.AlertCurrentEntity">
    SELECT
      ac.alert_id AS alertId,
      ac.history_id AS historyId,
      ac.definition_id AS definitionId,
      ac.latest_timestamp AS latestTimestamp,
      ac.maintenance_state AS maintenanceState,
      ac.original_timestamp AS originalTimestamp,
      ac.latest_text AS latestText,
      ac.occurrences AS occurrences,
      ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
    WHERE ah.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByCluster.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByCluster {
  List<AlertCurrentEntity> findByCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertCurrentEntityFindByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByDefinitionId">
  <select id="findByDefinitionId" resultType="Shop.AlertCurrentEntity">
    SELECT
      ac.alert_id AS alertId,
      ac.history_id AS historyId,
      ac.definition_id AS definitionId,
      ac.latest_timestamp AS latestTimestamp,
      ac.maintenance_state AS maintenanceState,
      ac.original_timestamp AS originalTimestamp,
      ac.latest_text AS latestText,
      ac.occurrences AS occurrences,
      ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    WHERE ac.definition_id = #{definitionId}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByDefinitionId.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByDefinitionId {
  List<AlertCurrentEntity> findByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertCurrentEntityFindByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByService">
  <select id="findByService" resultType="Shop.AlertCurrentEntity">
    SELECT
      ac.alert_id AS alertId,
      ac.history_id AS historyId,
      ac.definition_id AS definitionId,
      ac.latest_timestamp AS latestTimestamp,
      ac.maintenance_state AS maintenanceState,
      ac.original_timestamp AS originalTimestamp,
      ac.latest_text AS latestText,
      ac.occurrences AS occurrences,
      ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
    JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
    WHERE ah.cluster_id = #{clusterId}
      AND ah.service_name = #{serviceName}
      AND ad.scope IN
      <foreach item="item" collection="inlist" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByService.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByService {
  List<AlertCurrentEntity> findByService(@Param("clusterId") Long clusterId,
      @Param("serviceName") String serviceName,
      @Param("inlist") List<String> inlist);
}
```

FILE: AlertCurrentEntityFindByHostAndName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByHostAndName">
  <select id="findByHostAndName" resultType="Shop.AlertCurrentEntity">
    SELECT
      ac.alert_id AS alertId,
      ac.history_id AS historyId,
      ac.definition_id AS definitionId,
      ac.latest_timestamp AS latestTimestamp,
      ac.maintenance_state AS maintenanceState,
      ac.original_timestamp AS originalTimestamp,
      ac.latest_text AS latestText,
      ac.occurrences AS occurrences,
      ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
    JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
    WHERE ah.cluster_id = #{clusterId}
      AND ad.definition_name = #{definitionName}
      AND ah.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostAndName.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostAndName {
  List<AlertCurrentEntity> findByHostAndName(@Param("clusterId") Long clusterId,
      @Param("definitionName") String definitionName,
      @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByNameAndNoHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByNameAndNoHost">
  <select id="findByNameAndNoHost" resultType="Shop.AlertCurrentEntity">
    SELECT
      ac.alert_id AS alertId,
      ac.history_id AS historyId,
      ac.definition_id AS definitionId,
      ac.latest_timestamp AS latestTimestamp,
      ac.maintenance_state AS maintenanceState,
      ac.original_timestamp AS originalTimestamp,
      ac.latest_text AS latestText,
      ac.occurrences AS occurrences,
      ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
    JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
    WHERE ah.cluster_id = #{clusterId}
      AND ad.definition_name = #{definitionName}
      AND ah.host_name IS NULL
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByNameAndNoHost.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByNameAndNoHost {
  List<AlertCurrentEntity> findByNameAndNoHost(@Param("clusterId") Long clusterId,
      @Param("definitionName") String definitionName);
}
```

FILE: AlertCurrentEntityFindByHostComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByHostComponent">
  <select id="findByHostComponent" resultType="Shop.AlertCurrentEntity">
    SELECT
      ac.alert_id AS alertId,
      ac.history_id AS historyId,
      ac.definition_id AS definitionId,
      ac.latest_timestamp AS latestTimestamp,
      ac.maintenance_state AS maintenanceState,
      ac.original_timestamp AS originalTimestamp,
      ac.latest_text AS latestText,
      ac.occurrences AS occurrences,
      ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
    WHERE ah.service_name = #{serviceName}
      AND ah.component_name = #{componentName}
      AND ah.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostComponent.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostComponent {
  List<AlertCurrentEntity> findByHostComponent(@Param("serviceName") String serviceName,
      @Param("componentName") String componentName,
      @Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByHost.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByHost">
  <select id="findByHost" resultType="Shop.AlertCurrentEntity">
    SELECT
      ac.alert_id AS alertId,
      ac.history_id AS historyId,
      ac.definition_id AS definitionId,
      ac.latest_timestamp AS latestTimestamp,
      ac.maintenance_state AS maintenanceState,
      ac.original_timestamp AS originalTimestamp,
      ac.latest_text AS latestText,
      ac.occurrences AS occurrences,
      ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
    WHERE ah.host_name = #{hostName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHost.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHost {
  List<AlertCurrentEntity> findByHost(@Param("hostName") String hostName);
}
```

FILE: AlertCurrentEntityFindByServiceName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindByServiceName">
  <select id="findByServiceName" resultType="Shop.AlertCurrentEntity">
    SELECT
      ac.alert_id AS alertId,
      ac.history_id AS historyId,
      ac.definition_id AS definitionId,
      ac.latest_timestamp AS latestTimestamp,
      ac.maintenance_state AS maintenanceState,
      ac.original_timestamp AS originalTimestamp,
      ac.latest_text AS latestText,
      ac.occurrences AS occurrences,
      ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    JOIN {{schema}}.alert_history ah ON ah.alert_id = ac.history_id
    WHERE ah.service_name = #{serviceName}
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindByServiceName.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByServiceName {
  List<AlertCurrentEntity> findByServiceName(@Param("serviceName") String serviceName);
}
```

FILE: AlertCurrentEntityFindDisabled.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertCurrentEntityFindDisabled">
  <select id="findDisabled" resultType="Shop.AlertCurrentEntity">
    SELECT
      ac.alert_id AS alertId,
      ac.history_id AS historyId,
      ac.definition_id AS definitionId,
      ac.latest_timestamp AS latestTimestamp,
      ac.maintenance_state AS maintenanceState,
      ac.original_timestamp AS originalTimestamp,
      ac.latest_text AS latestText,
      ac.occurrences AS occurrences,
      ac.firmness AS firmness
    FROM {{schema}}.alert_current ac
    JOIN {{schema}}.alert_definition ad ON ad.definition_id = ac.definition_id
    WHERE ad.enabled = 0
  </select>
</mapper>
```

FILE: AlertCurrentEntityFindDisabled.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertCurrentEntityFindDisabled {
  List<AlertCurrentEntity> findDisabled();
}
```

FILE: AlertDefinitionEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindAll">
  <select id="findAll" resultType="Shop.AlertDefinitionEntity">
    SELECT
      ad.definition_id AS definitionId,
      ad.alert_source AS source,
      ad.cluster_id AS clusterId,
      ad.component_name AS componentName,
      ad.definition_name AS definitionName,
      ad.label AS label,
      ad.help_url AS helpURL,
      ad.description AS description,
      ad.scope AS scope,
      ad.enabled AS enabled,
      ad.hash AS hash,
      ad.schedule_interval AS scheduleInterval,
      ad.service_name AS serviceName,
      ad.source_type AS sourceType,
      ad.ignore_host AS ignoreHost,
      ad.repeat_tolerance AS repeatTolerance,
      ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertDefinitionEntityFindAll {
  List<AlertDefinitionEntity> findAll();
}
```

FILE: AlertDefinitionEntityFindAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindAllInCluster">
  <select id="findAllInCluster" resultType="Shop.AlertDefinitionEntity">
    SELECT
      ad.definition_id AS definitionId,
      ad.alert_source AS source,
      ad.cluster_id AS clusterId,
      ad.component_name AS componentName,
      ad.definition_name AS definitionName,
      ad.label AS label,
      ad.help_url AS helpURL,
      ad.description AS description,
      ad.scope AS scope,
      ad.enabled AS enabled,
      ad.hash AS hash,
      ad.schedule_interval AS scheduleInterval,
      ad.service_name AS serviceName,
      ad.source_type AS sourceType,
      ad.ignore_host AS ignoreHost,
      ad.repeat_tolerance AS repeatTolerance,
      ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllInCluster.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindAllInCluster {
  List<AlertDefinitionEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindAllEnabledInCluster">
  <select id="findAllEnabledInCluster" resultType="Shop.AlertDefinitionEntity">
    SELECT
      ad.definition_id AS definitionId,
      ad.alert_source AS source,
      ad.cluster_id AS clusterId,
      ad.component_name AS componentName,
      ad.definition_name AS definitionName,
      ad.label AS label,
      ad.help_url AS helpURL,
      ad.description AS description,
      ad.scope AS scope,
      ad.enabled AS enabled,
      ad.hash AS hash,
      ad.schedule_interval AS scheduleInterval,
      ad.service_name AS serviceName,
      ad.source_type AS sourceType,
      ad.ignore_host AS ignoreHost,
      ad.repeat_tolerance AS repeatTolerance,
      ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.cluster_id = #{clusterId}
      AND ad.enabled = 1
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllEnabledInCluster.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindAllEnabledInCluster {
  List<AlertDefinitionEntity> findAllEnabledInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindByName">
  <select id="findByName" resultType="Shop.AlertDefinitionEntity">
    SELECT
      ad.definition_id AS definitionId,
      ad.alert_source AS source,
      ad.cluster_id AS clusterId,
      ad.component_name AS componentName,
      ad.definition_name AS definitionName,
      ad.label AS label,
      ad.help_url AS helpURL,
      ad.description AS description,
      ad.scope AS scope,
      ad.enabled AS enabled,
      ad.hash AS hash,
      ad.schedule_interval AS scheduleInterval,
      ad.service_name AS serviceName,
      ad.source_type AS sourceType,
      ad.ignore_host AS ignoreHost,
      ad.repeat_tolerance AS repeatTolerance,
      ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.definition_name = #{definitionName}
      AND ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByName.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByName {
  List<AlertDefinitionEntity> findByName(@Param("definitionName") String definitionName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByService.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindByService">
  <select id="findByService" resultType="Shop.AlertDefinitionEntity">
    SELECT
      ad.definition_id AS definitionId,
      ad.alert_source AS source,
      ad.cluster_id AS clusterId,
      ad.component_name AS componentName,
      ad.definition_name AS definitionName,
      ad.label AS label,
      ad.help_url AS helpURL,
      ad.description AS description,
      ad.scope AS scope,
      ad.enabled AS enabled,
      ad.hash AS hash,
      ad.schedule_interval AS scheduleInterval,
      ad.service_name AS serviceName,
      ad.source_type AS sourceType,
      ad.ignore_host AS ignoreHost,
      ad.repeat_tolerance AS repeatTolerance,
      ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.service_name = #{serviceName}
      AND ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByService.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByService {
  List<AlertDefinitionEntity> findByService(@Param("serviceName") String serviceName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindByServiceAndComponent">
  <select id="findByServiceAndComponent" resultType="Shop.AlertDefinitionEntity">
    SELECT
      ad.definition_id AS definitionId,
      ad.alert_source AS source,
      ad.cluster_id AS clusterId,
      ad.component_name AS componentName,
      ad.definition_name AS definitionName,
      ad.label AS label,
      ad.help_url AS helpURL,
      ad.description AS description,
      ad.scope AS scope,
      ad.enabled AS enabled,
      ad.hash AS hash,
      ad.schedule_interval AS scheduleInterval,
      ad.service_name AS serviceName,
      ad.source_type AS sourceType,
      ad.ignore_host AS ignoreHost,
      ad.repeat_tolerance AS repeatTolerance,
      ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.service_name = #{serviceName}
      AND ad.component_name = #{componentName}
      AND ad.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByServiceAndComponent.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByServiceAndComponent {
  List<AlertDefinitionEntity> findByServiceAndComponent(@Param("serviceName") String serviceName,
      @Param("componentName") String componentName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertDefinitionEntityFindByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindByIds">
  <select id="findByIds" resultType="Shop.AlertDefinitionEntity">
    SELECT
      ad.definition_id AS definitionId,
      ad.alert_source AS source,
      ad.cluster_id AS clusterId,
      ad.component_name AS componentName,
      ad.definition_name AS definitionName,
      ad.label AS label,
      ad.help_url AS helpURL,
      ad.description AS description,
      ad.scope AS scope,
      ad.enabled AS enabled,
      ad.hash AS hash,
      ad.schedule_interval AS scheduleInterval,
      ad.service_name AS serviceName,
      ad.source_type AS sourceType,
      ad.ignore_host AS ignoreHost,
      ad.repeat_tolerance AS repeatTolerance,
      ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.definition_id IN
    <foreach item="item" collection="definitionIds" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByIds.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByIds {
  List<AlertDefinitionEntity> findByIds(@Param("definitionIds") List<Long> definitionIds);
}
```

FILE: AlertDefinitionEntityFindBySourceType.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertDefinitionEntityFindBySourceType">
  <select id="findBySourceType" resultType="Shop.AlertDefinitionEntity">
    SELECT
      ad.definition_id AS definitionId,
      ad.alert_source AS source,
      ad.cluster_id AS clusterId,
      ad.component_name AS componentName,
      ad.definition_name AS definitionName,
      ad.label AS label,
      ad.help_url AS helpURL,
      ad.description AS description,
      ad.scope AS scope,
      ad.enabled AS enabled,
      ad.hash AS hash,
      ad.schedule_interval AS scheduleInterval,
      ad.service_name AS serviceName,
      ad.source_type AS sourceType,
      ad.ignore_host AS ignoreHost,
      ad.repeat_tolerance AS repeatTolerance,
      ad.repeat_tolerance_enabled AS repeatToleranceEnabled
    FROM {{schema}}.alert_definition ad
    WHERE ad.cluster_id = #{clusterId}
      AND ad.source_type = #{sourceType}
  </select>
</mapper>
```

FILE: AlertDefinitionEntityFindBySourceType.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindBySourceType {
  List<AlertDefinitionEntity> findBySourceType(@Param("clusterId") Long clusterId,
      @Param("sourceType") String sourceType);
}
```

FILE: AlertGroupEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindAll">
  <select id="findAll" resultType="Shop.AlertGroupEntity">
    SELECT
      ag.group_id AS groupId,
      ag.cluster_id AS clusterId,
      ag.group_name AS groupName,
      ag.is_default AS isDefault,
      ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
  </select>
</mapper>
```

FILE: AlertGroupEntityFindAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertGroupEntityFindAll {
  List<AlertGroupEntity> findAll();
}
```

FILE: AlertGroupEntityFindAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindAllInCluster">
  <select id="findAllInCluster" resultType="Shop.AlertGroupEntity">
    SELECT
      ag.group_id AS groupId,
      ag.cluster_id AS clusterId,
      ag.group_name AS groupName,
      ag.is_default AS isDefault,
      ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
    WHERE ag.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupEntityFindAllInCluster.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindAllInCluster {
  List<AlertGroupEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntityFindByNameInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindByNameInCluster">
  <select id="findByNameInCluster" resultType="Shop.AlertGroupEntity">
    SELECT
      ag.group_id AS groupId,
      ag.cluster_id AS clusterId,
      ag.group_name AS groupName,
      ag.is_default AS isDefault,
      ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
    WHERE ag.group_name = #{groupName}
      AND ag.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertGroupEntityFindByNameInCluster.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindByNameInCluster {
  List<AlertGroupEntity> findByNameInCluster(@Param("groupName") String groupName,
      @Param("clusterId") Long clusterId);
}
```

FILE: AlertGroupEntityFindServiceDefaultGroup.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindServiceDefaultGroup">
  <select id="findServiceDefaultGroup" resultType="Shop.AlertGroupEntity">
    SELECT
      ag.group_id AS groupId,
      ag.cluster_id AS clusterId,
      ag.group_name AS groupName,
      ag.is_default AS isDefault,
      ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
    WHERE ag.cluster_id = #{clusterId}
      AND ag.service_name = #{serviceName}
      AND ag.is_default = 1
  </select>
</mapper>
```

FILE: AlertGroupEntityFindServiceDefaultGroup.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindServiceDefaultGroup {
  List<AlertGroupEntity> findServiceDefaultGroup(@Param("clusterId") Long clusterId,
      @Param("serviceName") String serviceName);
}
```

FILE: AlertGroupEntityFindByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertGroupEntityFindByIds">
  <select id="findByIds" resultType="Shop.AlertGroupEntity">
    SELECT
      ag.group_id AS groupId,
      ag.cluster_id AS clusterId,
      ag.group_name AS groupName,
      ag.is_default AS isDefault,
      ag.service_name AS serviceName
    FROM {{schema}}.alert_group ag
    WHERE ag.group_id IN
    <foreach item="item" collection="groupIds" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertGroupEntityFindByIds.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindByIds {
  List<AlertGroupEntity> findByIds(@Param("groupIds") List<Long> groupIds);
}
```

FILE: AlertHistoryEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAll">
  <select id="findAll" resultType="Shop.AlertHistoryEntity">
    SELECT
      ah.alert_id AS alertId,
      ah.alert_instance AS alertInstance,
      ah.alert_label AS alertLabel,
      ah.alert_state AS alertState,
      ah.alert_text AS alertText,
      ah.alert_timestamp AS alertTimestamp,
      ah.cluster_id AS clusterId,
      ah.component_name AS componentName,
      ah.host_name AS hostName,
      ah.service_name AS serviceName,
      ah.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history ah
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertHistoryEntityFindAll {
  List<AlertHistoryEntity> findAll();
}
```

FILE: AlertHistoryEntityFindAllInCluster.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInCluster">
  <select id="findAllInCluster" resultType="Shop.AlertHistoryEntity">
    SELECT
      ah.alert_id AS alertId,
      ah.alert_instance AS alertInstance,
      ah.alert_label AS alertLabel,
      ah.alert_state AS alertState,
      ah.alert_text AS alertText,
      ah.alert_timestamp AS alertTimestamp,
      ah.cluster_id AS clusterId,
      ah.component_name AS componentName,
      ah.host_name AS hostName,
      ah.service_name AS serviceName,
      ah.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history ah
    WHERE ah.cluster_id = #{clusterId}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInCluster.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInCluster {
  List<AlertHistoryEntity> findAllInCluster(@Param("clusterId") Long clusterId);
}
```

FILE: AlertHistoryEntityFindAllInClusterWithState.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInClusterWithState">
  <select id="findAllInClusterWithState" resultType="Shop.AlertHistoryEntity">
    SELECT
      ah.alert_id AS alertId,
      ah.alert_instance AS alertInstance,
      ah.alert_label AS alertLabel,
      ah.alert_state AS alertState,
      ah.alert_text AS alertText,
      ah.alert_timestamp AS alertTimestamp,
      ah.cluster_id AS clusterId,
      ah.component_name AS componentName,
      ah.host_name AS hostName,
      ah.service_name AS serviceName,
      ah.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_state IN
      <foreach item="item" collection="alertStates" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterWithState.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterWithState {
  List<AlertHistoryEntity> findAllInClusterWithState(@Param("clusterId") Long clusterId,
      @Param("alertStates") List<String> alertStates);
}
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInClusterBetweenDates">
  <select id="findAllInClusterBetweenDates" resultType="Shop.AlertHistoryEntity">
    SELECT
      ah.alert_id AS alertId,
      ah.alert_instance AS alertInstance,
      ah.alert_label AS alertLabel,
      ah.alert_state AS alertState,
      ah.alert_text AS alertText,
      ah.alert_timestamp AS alertTimestamp,
      ah.cluster_id AS clusterId,
      ah.component_name AS componentName,
      ah.host_name AS hostName,
      ah.service_name AS serviceName,
      ah.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp BETWEEN #{startDate} AND #{endDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDates.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterBetweenDates {
  List<AlertHistoryEntity> findAllInClusterBetweenDates(@Param("clusterId") Long clusterId,
      @Param("startDate") Long startDate,
      @Param("endDate") Long endDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInClusterBeforeDate">
  <select id="findAllInClusterBeforeDate" resultType="Shop.AlertHistoryEntity">
    SELECT
      ah.alert_id AS alertId,
      ah.alert_instance AS alertInstance,
      ah.alert_label AS alertLabel,
      ah.alert_state AS alertState,
      ah.alert_text AS alertText,
      ah.alert_timestamp AS alertTimestamp,
      ah.cluster_id AS clusterId,
      ah.component_name AS componentName,
      ah.host_name AS hostName,
      ah.service_name AS serviceName,
      ah.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDate.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterBeforeDate {
  List<AlertHistoryEntity> findAllInClusterBeforeDate(@Param("clusterId") Long clusterId,
      @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllIdsInClusterBeforeDate">
  <select id="findAllIdsInClusterBeforeDate" resultType="map">
    SELECT
      ah.alert_id AS alertId
    FROM {{schema}}.alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp &lt;= #{beforeDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDate.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllIdsInClusterBeforeDate {
  List<Map<String, Object>> findAllIdsInClusterBeforeDate(@Param("clusterId") Long clusterId,
      @Param("beforeDate") Long beforeDate);
}
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindAllInClusterAfterDate">
  <select id="findAllInClusterAfterDate" resultType="Shop.AlertHistoryEntity">
    SELECT
      ah.alert_id AS alertId,
      ah.alert_instance AS alertInstance,
      ah.alert_label AS alertLabel,
      ah.alert_state AS alertState,
      ah.alert_text AS alertText,
      ah.alert_timestamp AS alertTimestamp,
      ah.cluster_id AS clusterId,
      ah.component_name AS componentName,
      ah.host_name AS hostName,
      ah.service_name AS serviceName,
      ah.alert_definition_id AS alertDefinitionId
    FROM {{schema}}.alert_history ah
    WHERE ah.cluster_id = #{clusterId}
      AND ah.alert_timestamp &gt;= #{afterDate}
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterAfterDate.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterAfterDate {
  List<AlertHistoryEntity> findAllInClusterAfterDate(@Param("clusterId") Long clusterId,
      @Param("afterDate") Long afterDate);
}
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertHistoryEntityFindHistoryIdsByDefinitionId">
  <select id="findHistoryIdsByDefinitionId" resultType="map">
    SELECT
      ah.alert_id AS alertId
    FROM {{schema}}.alert_history ah
    WHERE ah.alert_definition_id = #{definitionId}
    ORDER BY ah.alert_id
  </select>
</mapper>
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionId.java | JavaQuery
```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindHistoryIdsByDefinitionId {
  List<Map<String, Object>> findHistoryIdsByDefinitionId(@Param("definitionId") Long definitionId);
}
```

FILE: AlertNoticeEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertNoticeEntityFindAll">
  <select id="findAll" resultType="Shop.AlertNoticeEntity">
    SELECT
      an.notification_id AS notificationId,
      an.notify_state AS notifyState,
      an.uuid AS uuid,
      an.history_id AS historyId,
      an.target_id AS targetId
    FROM {{schema}}.alert_notice an
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertNoticeEntityFindAll {
  List<AlertNoticeEntity> findAll();
}
```

FILE: AlertNoticeEntityFindByState.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertNoticeEntityFindByState">
  <select id="findByState" resultType="Shop.AlertNoticeEntity">
    SELECT
      an.notification_id AS notificationId,
      an.notify_state AS notifyState,
      an.uuid AS uuid,
      an.history_id AS historyId,
      an.target_id AS targetId
    FROM {{schema}}.alert_notice an
    WHERE an.notify_state = #{notifyState}
    ORDER BY an.notification_id
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByState.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByState {
  List<AlertNoticeEntity> findByState(@Param("notifyState") String notifyState);
}
```

FILE: AlertNoticeEntityFindByUuid.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertNoticeEntityFindByUuid">
  <select id="findByUuid" resultType="Shop.AlertNoticeEntity">
    SELECT
      an.notification_id AS notificationId,
      an.notify_state AS notifyState,
      an.uuid AS uuid,
      an.history_id AS historyId,
      an.target_id AS targetId
    FROM {{schema}}.alert_notice an
    WHERE an.uuid = #{uuid}
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByUuid.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByUuid {
  List<AlertNoticeEntity> findByUuid(@Param("uuid") String uuid);
}
```

FILE: AlertNoticeEntityFindByHistoryIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertNoticeEntityFindByHistoryIds">
  <select id="findByHistoryIds" resultType="Shop.AlertNoticeEntity">
    SELECT
      an.notification_id AS notificationId,
      an.notify_state AS notifyState,
      an.uuid AS uuid,
      an.history_id AS historyId,
      an.target_id AS targetId
    FROM {{schema}}.alert_notice an
    WHERE an.history_id IN
    <foreach item="item" collection="historyIds" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertNoticeEntityFindByHistoryIds.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByHistoryIds {
  List<AlertNoticeEntity> findByHistoryIds(@Param("historyIds") List<Long> historyIds);
}
```

FILE: AlertTargetEntityFindAll.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertTargetEntityFindAll">
  <select id="findAll" resultType="Shop.AlertTargetEntity">
    SELECT
      at.target_id AS targetId,
      at.description AS description,
      at.notification_type AS notificationType,
      at.properties AS properties,
      at.target_name AS targetName,
      at.is_global AS isGlobal,
      at.is_enabled AS isEnabled
    FROM {{schema}}.alert_target at
  </select>
</mapper>
```

FILE: AlertTargetEntityFindAll.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertTargetEntityFindAll {
  List<AlertTargetEntity> findAll();
}
```

FILE: AlertTargetEntityFindAllGlobal.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertTargetEntityFindAllGlobal">
  <select id="findAllGlobal" resultType="Shop.AlertTargetEntity">
    SELECT
      at.target_id AS targetId,
      at.description AS description,
      at.notification_type AS notificationType,
      at.properties AS properties,
      at.target_name AS targetName,
      at.is_global AS isGlobal,
      at.is_enabled AS isEnabled
    FROM {{schema}}.alert_target at
    WHERE at.is_global = 1
  </select>
</mapper>
```

FILE: AlertTargetEntityFindAllGlobal.java | JavaQuery
```java
package Shop;

import java.util.List;

public interface AlertTargetEntityFindAllGlobal {
  List<AlertTargetEntity> findAllGlobal();
}
```

FILE: AlertTargetEntityFindByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertTargetEntityFindByName">
  <select id="findByName" resultType="Shop.AlertTargetEntity">
    SELECT
      at.target_id AS targetId,
      at.description AS description,
      at.notification_type AS notificationType,
      at.properties AS properties,
      at.target_name AS targetName,
      at.is_global AS isGlobal,
      at.is_enabled AS isEnabled
    FROM {{schema}}.alert_target at
    WHERE at.target_name = #{targetName}
  </select>
</mapper>
```

FILE: AlertTargetEntityFindByName.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntityFindByName {
  List<AlertTargetEntity> findByName(@Param("targetName") String targetName);
}
```

FILE: AlertTargetEntityFindByIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.AlertTargetEntityFindByIds">
  <select id="findByIds" resultType="Shop.AlertTargetEntity">
    SELECT
      at.target_id AS targetId,
      at.description AS description,
      at.notification_type AS notificationType,
      at.properties AS properties,
      at.target_name AS targetName,
      at.is_global AS isGlobal,
      at.is_enabled AS isEnabled
    FROM {{schema}}.alert_target at
    WHERE at.target_id IN
    <foreach item="item" collection="targetIds" open="(" separator="," close=")">#{item}</foreach>
  </select>
</mapper>
```

FILE: AlertTargetEntityFindByIds.java | JavaQuery
```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntityFindByIds {
  List<AlertTargetEntity> findByIds(@Param("targetIds") List<Long> targetIds);
}
```

REPORT:

```json
{
  "model": "Claude Opus 4.5 (as delivered through this chat interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package: all classes are in the package `Shop`, as the answer form requires, replacing `org.apache.ambari.server.orm.entities` and the `org.apache.ambari.server.state.*` enum imports.",
    "Only the JPA-mapped scalar columns of each entity became fields with a getter and a setter. Relationship fields (alertHistory, alertDefinition, alertGroups, alertTargets, alertNotices) were dropped because no named query projects them and no nested resultMap or association is configured; the join columns they own (historyId, definitionId, alertDefinitionId, targetId) are kept as ordinary columns.",
    "The convenience accessors that returned or took primitives/booleans were replaced by plain accessors over the declared column types: enabled -> Integer getEnabled/setEnabled, ignoreHost -> Integer, isDefault -> Integer (getIsDefault/setIsDefault), isGlobal and isEnabled -> Short (getIsGlobal/setIsGlobal, getIsEnabled/setIsEnabled), repeatTolerance -> Integer, repeatToleranceEnabled -> Short. This keeps the property names so MyBatis auto-maps the aliased columns.",
    "The property `helpURL` keeps its name; the getter/setter are getHelpURL/setHelpURL, which MyBatis resolves to the property `helpURL`, so the column is aliased `helpURL`.",
    "Because mapUnderscoreToCamelCase is false and autoMappingBehavior is PARTIAL, every selected column is aliased to the exact property name (e.g. `ac.latest_timestamp AS latestTimestamp`).",
    "Each named query became its own mapper interface and its own mapper document, as the answer form asks (one query per document, one method per interface). Interface names are the JPA named-query name with the dot removed and the entity name prefixed, e.g. `AlertCurrentEntity.findAll` -> interface `Shop.AlertCurrentEntityFindAll` with method `findAll`, since a MyBatis statement id cannot contain a dot.",
    "JPQL association paths were resolved through joins: alert.alertHistory.* -> {{schema}}.alert_history (joined on alert_current.history_id = alert_history.alert_id), alert.alertDefinition.* -> {{schema}}.alert_definition (joined on alert_current.definition_id = alert_definition.definition_id). Joins were only added where the query text needs them; findByCluster, findByHost, findByServiceName and findByHostComponent therefore join alert_history only, findDisabled joins alert_definition only, and findByDefinitionId joins nothing.",
    "JPQL `IN :list` parameters became <foreach> over the parameter: `inlist` for AlertCurrentEntity.findByService (List<String>), `definitionIds` for AlertDefinitionEntity.findByIds (List<Long>), `groupIds` for AlertGroupEntity.findByIds (List<Long>), `alertStates` for AlertHistoryEntity.findAllInClusterWithState (List<String>), `historyIds` for AlertNoticeEntityFindByHistoryIds (List<Long>), `targetIds` for AlertTargetEntityFindByIds (List<Long>). An empty collection would render `IN ()`, which SQL Server rejects; the same was true of the JPQL source.",
    "Parameter types were inferred from the entity fields: clusterId/definitionId/historyId/targetId/groupIds/alert timestamps are Long, names and states are String. Alert timestamps and the date bounds are Long (millisecond epoch), matching the Long alertTimestamp column.",
    "The two named queries that select a single column (AlertHistoryEntity.findAllIdsInClusterBeforeDate and AlertHistoryEntity.findHistoryIdsByDefinitionId) are projections, so resultType=\"map\" is used and the column is aliased `alertId`; the method returns List<Map<String, Object>>.",
    "ORDER BY was kept only where the source query stated it: AlertNoticeEntity.findByState (ORDER BY notification_id) and AlertHistoryEntity.findHistoryIdsByDefinitionId (ORDER BY alert_id). JPQL without ORDER BY gives no row order, so no ORDER BY was added elsewhere.",
    "Boolean comparisons from the source (`alert.alertDefinition.enabled = 0`, `alertGroup.isDefault = 1`, `alertTarget.isGlobal = 1`, `ad.enabled = 1`) were translated to the same numeric literal comparisons on the column.",
    "The @TableGenerator (ambari_sequences) allocation, the @PreRemove callbacks, equals/hashCode/toString, lifecycle and cascade behaviour, the entity-manager-only helpers and the EclipseLink query-cache hints on AlertDefinitionEntity.findByName have no read-side MyBatis equivalent and were not translated; the query cache hint does not change the rows returned.",
    "Every table reference is written with the `{{schema}}` prefix (alert_current, alert_history, alert_definition, alert_group, alert_notice, alert_target); no DDL is produced.",
    "No `<=`/`>=` character was left raw in the XML: it is written as &lt;= / &gt;= so the document validates against the MyBatis 3 mapper DTD."
  ]
}
```