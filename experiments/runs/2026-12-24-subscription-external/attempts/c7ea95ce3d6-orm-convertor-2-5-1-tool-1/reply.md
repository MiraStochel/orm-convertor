FILE: AlertCurrentEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertCurrentEntity {

    private Long alertId;

    private long historyId;

    private long definitionId;

    private long latestTimestamp;

    private String maintenanceState = "OFF";

    private long originalTimestamp;

    private String latestText = null;

    private long occurrences;

    private String firmness = "HARD";

    private AlertHistoryEntity alertHistory;

    private AlertDefinitionEntity alertDefinition;

    public Long getAlertId() {
        return alertId;
    }

    public void setAlertId(Long value) {
        this.alertId = value;
    }

    public long getHistoryId() {
        return historyId;
    }

    public void setHistoryId(long value) {
        this.historyId = value;
    }

    public long getDefinitionId() {
        return definitionId;
    }

    public void setDefinitionId(long value) {
        this.definitionId = value;
    }

    public long getLatestTimestamp() {
        return latestTimestamp;
    }

    public void setLatestTimestamp(long value) {
        this.latestTimestamp = value;
    }

    public String getMaintenanceState() {
        return maintenanceState;
    }

    public void setMaintenanceState(String value) {
        this.maintenanceState = value;
    }

    public long getOriginalTimestamp() {
        return originalTimestamp;
    }

    public void setOriginalTimestamp(long value) {
        this.originalTimestamp = value;
    }

    public String getLatestText() {
        return latestText;
    }

    public void setLatestText(String value) {
        this.latestText = value;
    }

    public long getOccurrences() {
        return occurrences;
    }

    public void setOccurrences(long value) {
        this.occurrences = value;
    }

    public String getFirmness() {
        return firmness;
    }

    public void setFirmness(String value) {
        this.firmness = value;
    }

    public AlertHistoryEntity getAlertHistory() {
        return alertHistory;
    }

    public void setAlertHistory(AlertHistoryEntity value) {
        this.alertHistory = value;
    }

    public AlertDefinitionEntity getAlertDefinition() {
        return alertDefinition;
    }

    public void setAlertDefinition(AlertDefinitionEntity value) {
        this.alertDefinition = value;
    }
}
```

FILE: AlertCurrentEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityMapper">
    <resultMap id="AlertCurrentEntity" type="org.apache.ambari.server.orm.entities.AlertCurrentEntity" autoMapping="false">
        <id column="alert_id" property="alertId" jdbcType="BIGINT" />
        <result column="history_id" property="historyId" jdbcType="BIGINT" />
        <result column="definition_id" property="definitionId" jdbcType="BIGINT" />
        <result column="latest_timestamp" property="latestTimestamp" jdbcType="BIGINT" />
        <result column="maintenance_state" property="maintenanceState" jdbcType="VARCHAR" />
        <result column="original_timestamp" property="originalTimestamp" jdbcType="BIGINT" />
        <result column="latest_text" property="latestText" jdbcType="LONGVARCHAR" />
        <result column="occurrences" property="occurrences" jdbcType="BIGINT" />
        <result column="firmness" property="firmness" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
```

FILE: AlertDefinitionEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.HashSet;
import java.util.Set;

public class AlertDefinitionEntity {

    private Long definitionId;

    private String source;

    private long clusterId;

    private String componentName;

    private String definitionName;

    private String label;

    private String helpURL;

    private String description;

    private String scope;

    private int enabled;

    private String hash;

    private int scheduleInterval;

    private String serviceName;

    private String sourceType;

    private int ignoreHost;

    private int repeatTolerance;

    private short repeatToleranceEnabled;

    private Set<alert_grouping> alertGroups = new HashSet<>();

    public Long getDefinitionId() {
        return definitionId;
    }

    public void setDefinitionId(Long value) {
        this.definitionId = value;
    }

    public String getSource() {
        return source;
    }

    public void setSource(String value) {
        this.source = value;
    }

    public long getClusterId() {
        return clusterId;
    }

    public void setClusterId(long value) {
        this.clusterId = value;
    }

    public String getComponentName() {
        return componentName;
    }

    public void setComponentName(String value) {
        this.componentName = value;
    }

    public String getDefinitionName() {
        return definitionName;
    }

    public void setDefinitionName(String value) {
        this.definitionName = value;
    }

    public String getLabel() {
        return label;
    }

    public void setLabel(String value) {
        this.label = value;
    }

    public String getHelpURL() {
        return helpURL;
    }

    public void setHelpURL(String value) {
        this.helpURL = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }

    public String getScope() {
        return scope;
    }

    public void setScope(String value) {
        this.scope = value;
    }

    public int getEnabled() {
        return enabled;
    }

    public void setEnabled(int value) {
        this.enabled = value;
    }

    public String getHash() {
        return hash;
    }

    public void setHash(String value) {
        this.hash = value;
    }

    public int getScheduleInterval() {
        return scheduleInterval;
    }

    public void setScheduleInterval(int value) {
        this.scheduleInterval = value;
    }

    public String getServiceName() {
        return serviceName;
    }

    public void setServiceName(String value) {
        this.serviceName = value;
    }

    public String getSourceType() {
        return sourceType;
    }

    public void setSourceType(String value) {
        this.sourceType = value;
    }

    public int getIgnoreHost() {
        return ignoreHost;
    }

    public void setIgnoreHost(int value) {
        this.ignoreHost = value;
    }

    public int getRepeatTolerance() {
        return repeatTolerance;
    }

    public void setRepeatTolerance(int value) {
        this.repeatTolerance = value;
    }

    public short getRepeatToleranceEnabled() {
        return repeatToleranceEnabled;
    }

    public void setRepeatToleranceEnabled(short value) {
        this.repeatToleranceEnabled = value;
    }

    public Set<alert_grouping> getAlertGroups() {
        return alertGroups;
    }

    public void setAlertGroups(Set<alert_grouping> value) {
        this.alertGroups = value;
    }
}
```

FILE: AlertDefinitionEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityMapper">
    <resultMap id="AlertDefinitionEntity" type="org.apache.ambari.server.orm.entities.AlertDefinitionEntity" autoMapping="false">
        <id column="definition_id" property="definitionId" jdbcType="BIGINT" />
        <result column="alert_source" property="source" jdbcType="LONGVARCHAR" />
        <result column="cluster_id" property="clusterId" jdbcType="BIGINT" />
        <result column="component_name" property="componentName" jdbcType="VARCHAR" />
        <result column="definition_name" property="definitionName" jdbcType="VARCHAR" />
        <result column="label" property="label" jdbcType="VARCHAR" />
        <result column="help_url" property="helpURL" jdbcType="VARCHAR" />
        <result column="description" property="description" jdbcType="LONGVARCHAR" />
        <result column="scope" property="scope" jdbcType="VARCHAR" />
        <result column="enabled" property="enabled" jdbcType="SMALLINT" />
        <result column="hash" property="hash" jdbcType="VARCHAR" />
        <result column="schedule_interval" property="scheduleInterval" jdbcType="INTEGER" />
        <result column="service_name" property="serviceName" jdbcType="VARCHAR" />
        <result column="source_type" property="sourceType" jdbcType="VARCHAR" />
        <result column="ignore_host" property="ignoreHost" jdbcType="SMALLINT" />
        <result column="repeat_tolerance" property="repeatTolerance" jdbcType="INTEGER" />
        <result column="repeat_tolerance_enabled" property="repeatToleranceEnabled" jdbcType="SMALLINT" />
    </resultMap>
</mapper>
```

FILE: AlertGroupEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.HashSet;
import java.util.Set;

public class AlertGroupEntity {

    private Long groupId;

    private long clusterId;

    private String groupName;

    private int isDefault;

    private String serviceName;

    private Set<alert_grouping> alertDefinitions = new HashSet<>();

    private Set<alert_group_target> alertTargets = new HashSet<>();

    public Long getGroupId() {
        return groupId;
    }

    public void setGroupId(Long value) {
        this.groupId = value;
    }

    public long getClusterId() {
        return clusterId;
    }

    public void setClusterId(long value) {
        this.clusterId = value;
    }

    public String getGroupName() {
        return groupName;
    }

    public void setGroupName(String value) {
        this.groupName = value;
    }

    public int getIsDefault() {
        return isDefault;
    }

    public void setIsDefault(int value) {
        this.isDefault = value;
    }

    public String getServiceName() {
        return serviceName;
    }

    public void setServiceName(String value) {
        this.serviceName = value;
    }

    public Set<alert_grouping> getAlertDefinitions() {
        return alertDefinitions;
    }

    public void setAlertDefinitions(Set<alert_grouping> value) {
        this.alertDefinitions = value;
    }

    public Set<alert_group_target> getAlertTargets() {
        return alertTargets;
    }

    public void setAlertTargets(Set<alert_group_target> value) {
        this.alertTargets = value;
    }
}
```

FILE: AlertGroupEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityMapper">
    <resultMap id="AlertGroupEntity" type="org.apache.ambari.server.orm.entities.AlertGroupEntity" autoMapping="false">
        <id column="group_id" property="groupId" jdbcType="BIGINT" />
        <result column="cluster_id" property="clusterId" jdbcType="BIGINT" />
        <result column="group_name" property="groupName" jdbcType="VARCHAR" />
        <result column="is_default" property="isDefault" jdbcType="SMALLINT" />
        <result column="service_name" property="serviceName" jdbcType="VARCHAR" />
    </resultMap>
</mapper>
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

    private long alertTimestamp;

    private long clusterId;

    private String componentName;

    private String hostName;

    private String serviceName;

    private long alertDefinitionId;

    private AlertDefinitionEntity alertDefinition;

    public Long getAlertId() {
        return alertId;
    }

    public void setAlertId(Long value) {
        this.alertId = value;
    }

    public String getAlertInstance() {
        return alertInstance;
    }

    public void setAlertInstance(String value) {
        this.alertInstance = value;
    }

    public String getAlertLabel() {
        return alertLabel;
    }

    public void setAlertLabel(String value) {
        this.alertLabel = value;
    }

    public String getAlertState() {
        return alertState;
    }

    public void setAlertState(String value) {
        this.alertState = value;
    }

    public String getAlertText() {
        return alertText;
    }

    public void setAlertText(String value) {
        this.alertText = value;
    }

    public long getAlertTimestamp() {
        return alertTimestamp;
    }

    public void setAlertTimestamp(long value) {
        this.alertTimestamp = value;
    }

    public long getClusterId() {
        return clusterId;
    }

    public void setClusterId(long value) {
        this.clusterId = value;
    }

    public String getComponentName() {
        return componentName;
    }

    public void setComponentName(String value) {
        this.componentName = value;
    }

    public String getHostName() {
        return hostName;
    }

    public void setHostName(String value) {
        this.hostName = value;
    }

    public String getServiceName() {
        return serviceName;
    }

    public void setServiceName(String value) {
        this.serviceName = value;
    }

    public long getAlertDefinitionId() {
        return alertDefinitionId;
    }

    public void setAlertDefinitionId(long value) {
        this.alertDefinitionId = value;
    }

    public AlertDefinitionEntity getAlertDefinition() {
        return alertDefinition;
    }

    public void setAlertDefinition(AlertDefinitionEntity value) {
        this.alertDefinition = value;
    }
}
```

FILE: AlertHistoryEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityMapper">
    <resultMap id="AlertHistoryEntity" type="org.apache.ambari.server.orm.entities.AlertHistoryEntity" autoMapping="false">
        <id column="alert_id" property="alertId" jdbcType="BIGINT" />
        <result column="alert_instance" property="alertInstance" jdbcType="VARCHAR" />
        <result column="alert_label" property="alertLabel" jdbcType="VARCHAR" />
        <result column="alert_state" property="alertState" jdbcType="VARCHAR" />
        <result column="alert_text" property="alertText" jdbcType="LONGVARCHAR" />
        <result column="alert_timestamp" property="alertTimestamp" jdbcType="BIGINT" />
        <result column="cluster_id" property="clusterId" jdbcType="BIGINT" />
        <result column="component_name" property="componentName" jdbcType="VARCHAR" />
        <result column="host_name" property="hostName" jdbcType="VARCHAR" />
        <result column="service_name" property="serviceName" jdbcType="VARCHAR" />
        <result column="alert_definition_id" property="alertDefinitionId" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

FILE: AlertNoticeEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class AlertNoticeEntity {

    private Long notificationId;

    private String notifyState;

    private String uuid;

    private long historyId;

    private AlertHistoryEntity alertHistory;

    private AlertTargetEntity alertTarget;

    public Long getNotificationId() {
        return notificationId;
    }

    public void setNotificationId(Long value) {
        this.notificationId = value;
    }

    public String getNotifyState() {
        return notifyState;
    }

    public void setNotifyState(String value) {
        this.notifyState = value;
    }

    public String getUuid() {
        return uuid;
    }

    public void setUuid(String value) {
        this.uuid = value;
    }

    public long getHistoryId() {
        return historyId;
    }

    public void setHistoryId(long value) {
        this.historyId = value;
    }

    public AlertHistoryEntity getAlertHistory() {
        return alertHistory;
    }

    public void setAlertHistory(AlertHistoryEntity value) {
        this.alertHistory = value;
    }

    public AlertTargetEntity getAlertTarget() {
        return alertTarget;
    }

    public void setAlertTarget(AlertTargetEntity value) {
        this.alertTarget = value;
    }
}
```

FILE: AlertNoticeEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityMapper">
    <resultMap id="AlertNoticeEntity" type="org.apache.ambari.server.orm.entities.AlertNoticeEntity" autoMapping="false">
        <id column="notification_id" property="notificationId" jdbcType="BIGINT" />
        <result column="notify_state" property="notifyState" jdbcType="VARCHAR" />
        <result column="uuid" property="uuid" jdbcType="VARCHAR" />
        <result column="history_id" property="historyId" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

FILE: AlertTargetEntity.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

public class AlertTargetEntity {

    private Long targetId;

    private String description;

    private String notificationType;

    private String properties;

    private String targetName;

    private short isGlobal;

    private short isEnabled;

    private Set<alert_group_target> alertGroups = new HashSet<>();

    private List<AlertNoticeEntity> alertNotices = new ArrayList<>();

    public Long getTargetId() {
        return targetId;
    }

    public void setTargetId(Long value) {
        this.targetId = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }

    public String getNotificationType() {
        return notificationType;
    }

    public void setNotificationType(String value) {
        this.notificationType = value;
    }

    public String getProperties() {
        return properties;
    }

    public void setProperties(String value) {
        this.properties = value;
    }

    public String getTargetName() {
        return targetName;
    }

    public void setTargetName(String value) {
        this.targetName = value;
    }

    public short getIsGlobal() {
        return isGlobal;
    }

    public void setIsGlobal(short value) {
        this.isGlobal = value;
    }

    public short getIsEnabled() {
        return isEnabled;
    }

    public void setIsEnabled(short value) {
        this.isEnabled = value;
    }

    public Set<alert_group_target> getAlertGroups() {
        return alertGroups;
    }

    public void setAlertGroups(Set<alert_group_target> value) {
        this.alertGroups = value;
    }

    public List<AlertNoticeEntity> getAlertNotices() {
        return alertNotices;
    }

    public void setAlertNotices(List<AlertNoticeEntity> value) {
        this.alertNotices = value;
    }
}
```

FILE: AlertTargetEntity.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityMapper">
    <resultMap id="AlertTargetEntity" type="org.apache.ambari.server.orm.entities.AlertTargetEntity" autoMapping="false">
        <id column="target_id" property="targetId" jdbcType="BIGINT" />
        <result column="description" property="description" jdbcType="VARCHAR" />
        <result column="notification_type" property="notificationType" jdbcType="VARCHAR" />
        <result column="properties" property="properties" jdbcType="LONGVARCHAR" />
        <result column="target_name" property="targetName" jdbcType="VARCHAR" />
        <result column="is_global" property="isGlobal" jdbcType="SMALLINT" />
        <result column="is_enabled" property="isEnabled" jdbcType="SMALLINT" />
    </resultMap>
</mapper>
```

FILE: alert_grouping.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class alert_grouping {

    private Long definition_id;

    private Long group_id;

    private AlertDefinitionEntity AlertDefinitionEntity;

    private AlertGroupEntity AlertGroupEntity;

    public Long getDefinition_id() {
        return definition_id;
    }

    public void setDefinition_id(Long value) {
        this.definition_id = value;
    }

    public Long getGroup_id() {
        return group_id;
    }

    public void setGroup_id(Long value) {
        this.group_id = value;
    }

    public AlertDefinitionEntity getAlertDefinitionEntity() {
        return AlertDefinitionEntity;
    }

    public void setAlertDefinitionEntity(AlertDefinitionEntity value) {
        this.AlertDefinitionEntity = value;
    }

    public AlertGroupEntity getAlertGroupEntity() {
        return AlertGroupEntity;
    }

    public void setAlertGroupEntity(AlertGroupEntity value) {
        this.AlertGroupEntity = value;
    }
}
```

FILE: alert_grouping.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.alert_groupingMapper">
    <resultMap id="alert_grouping" type="org.apache.ambari.server.orm.entities.alert_grouping" autoMapping="false">
        <id column="definition_id" property="definition_id" jdbcType="BIGINT" />
        <id column="group_id" property="group_id" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

FILE: alert_group_target.java | JavaEntity
```java
package org.apache.ambari.server.orm.entities;

public class alert_group_target {

    private Long group_id;

    private Long target_id;

    private AlertGroupEntity AlertGroupEntity;

    private AlertTargetEntity AlertTargetEntity;

    public Long getGroup_id() {
        return group_id;
    }

    public void setGroup_id(Long value) {
        this.group_id = value;
    }

    public Long getTarget_id() {
        return target_id;
    }

    public void setTarget_id(Long value) {
        this.target_id = value;
    }

    public AlertGroupEntity getAlertGroupEntity() {
        return AlertGroupEntity;
    }

    public void setAlertGroupEntity(AlertGroupEntity value) {
        this.AlertGroupEntity = value;
    }

    public AlertTargetEntity getAlertTargetEntity() {
        return AlertTargetEntity;
    }

    public void setAlertTargetEntity(AlertTargetEntity value) {
        this.AlertTargetEntity = value;
    }
}
```

FILE: alert_group_target.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.alert_group_targetMapper">
    <resultMap id="alert_group_target" type="org.apache.ambari.server.orm.entities.alert_group_target" autoMapping="false">
        <id column="group_id" property="group_id" jdbcType="BIGINT" />
        <id column="target_id" property="target_id" jdbcType="BIGINT" />
    </resultMap>
</mapper>
```

FILE: AlertCurrentEntityFindAllMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentEntityFindAllMapper {
List<AlertCurrentEntity> alertCurrentEntityFindAll();
}
```

FILE: XML.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindAllMapper">
    <select id="alertCurrentEntityFindAll" resultMap="org.apache.ambari.server.orm.entities.AlertCurrentEntityMapper.AlertCurrentEntity">
        SELECT *
        FROM alert_current AS alert
    </select>
</mapper>
```

FILE: AlertCurrentEntityFindByClusterMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByClusterMapper {
List<AlertCurrentEntity> alertCurrentEntityFindByCluster(@Param("clusterId") long clusterId);
}
```

FILE: XML2.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByClusterMapper">
    <select id="alertCurrentEntityFindByCluster" resultMap="org.apache.ambari.server.orm.entities.AlertCurrentEntityMapper.AlertCurrentEntity">
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
        WHERE alert_alertHistory.cluster_id = #{clusterId}
    </select>
</mapper>
```

FILE: AlertCurrentEntityFindByDefinitionIdMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByDefinitionIdMapper {
List<AlertCurrentEntity> alertCurrentEntityFindByDefinitionId(@Param("definitionId") long definitionId);
}
```

FILE: XML3.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByDefinitionIdMapper">
    <select id="alertCurrentEntityFindByDefinitionId" resultMap="org.apache.ambari.server.orm.entities.AlertCurrentEntityMapper.AlertCurrentEntity">
        SELECT *
        FROM alert_current AS alert
        WHERE alert.definition_id = #{definitionId}
    </select>
</mapper>
```

FILE: AlertCurrentEntityFindByServiceMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByServiceMapper {
List<AlertCurrentEntity> alertCurrentEntityFindByService(@Param("clusterId") long clusterId, @Param("serviceName") String serviceName, @Param("inlist") Collection<String> inlist);
}
```

FILE: XML4.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByServiceMapper">
    <select id="alertCurrentEntityFindByService" resultMap="org.apache.ambari.server.orm.entities.AlertCurrentEntityMapper.AlertCurrentEntity">
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
        INNER JOIN alert_definition alert_alertHistory_alertDefinition ON alert_alertHistory.alert_definition_id = alert_alertHistory_alertDefinition.definition_id
        WHERE alert_alertHistory.cluster_id = #{clusterId} AND alert_alertHistory.service_name = #{serviceName} AND alert_alertHistory_alertDefinition.scope IN <foreach item="item" collection="inlist" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostAndNameMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostAndNameMapper {
List<AlertCurrentEntity> alertCurrentEntityFindByHostAndName(@Param("clusterId") long clusterId, @Param("definitionName") String definitionName, @Param("hostName") String hostName);
}
```

FILE: XML5.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHostAndNameMapper">
    <select id="alertCurrentEntityFindByHostAndName" resultMap="org.apache.ambari.server.orm.entities.AlertCurrentEntityMapper.AlertCurrentEntity">
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
        INNER JOIN alert_definition alert_alertHistory_alertDefinition ON alert_alertHistory.alert_definition_id = alert_alertHistory_alertDefinition.definition_id
        WHERE alert_alertHistory.cluster_id = #{clusterId} AND alert_alertHistory_alertDefinition.definition_name = #{definitionName} AND alert_alertHistory.host_name = #{hostName}
    </select>
</mapper>
```

FILE: AlertCurrentEntityFindByNameAndNoHostMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByNameAndNoHostMapper {
List<AlertCurrentEntity> alertCurrentEntityFindByNameAndNoHost(@Param("clusterId") long clusterId, @Param("definitionName") String definitionName);
}
```

FILE: XML6.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByNameAndNoHostMapper">
    <select id="alertCurrentEntityFindByNameAndNoHost" resultMap="org.apache.ambari.server.orm.entities.AlertCurrentEntityMapper.AlertCurrentEntity">
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
        INNER JOIN alert_definition alert_alertHistory_alertDefinition ON alert_alertHistory.alert_definition_id = alert_alertHistory_alertDefinition.definition_id
        WHERE alert_alertHistory.cluster_id = #{clusterId} AND alert_alertHistory_alertDefinition.definition_name = #{definitionName} AND alert_alertHistory.host_name IS NULL
    </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostComponentMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostComponentMapper {
List<AlertCurrentEntity> alertCurrentEntityFindByHostComponent(@Param("serviceName") String serviceName, @Param("componentName") String componentName, @Param("hostName") String hostName);
}
```

FILE: XML7.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHostComponentMapper">
    <select id="alertCurrentEntityFindByHostComponent" resultMap="org.apache.ambari.server.orm.entities.AlertCurrentEntityMapper.AlertCurrentEntity">
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
        WHERE alert_alertHistory.service_name = #{serviceName} AND alert_alertHistory.component_name = #{componentName} AND alert_alertHistory.host_name = #{hostName}
    </select>
</mapper>
```

FILE: AlertCurrentEntityFindByHostMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByHostMapper {
List<AlertCurrentEntity> alertCurrentEntityFindByHost(@Param("hostName") String hostName);
}
```

FILE: XML8.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByHostMapper">
    <select id="alertCurrentEntityFindByHost" resultMap="org.apache.ambari.server.orm.entities.AlertCurrentEntityMapper.AlertCurrentEntity">
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
        WHERE alert_alertHistory.host_name = #{hostName}
    </select>
</mapper>
```

FILE: AlertCurrentEntityFindByServiceNameMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertCurrentEntityFindByServiceNameMapper {
List<AlertCurrentEntity> alertCurrentEntityFindByServiceName(@Param("serviceName") String serviceName);
}
```

FILE: XML9.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindByServiceNameMapper">
    <select id="alertCurrentEntityFindByServiceName" resultMap="org.apache.ambari.server.orm.entities.AlertCurrentEntityMapper.AlertCurrentEntity">
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_history alert_alertHistory ON alert.history_id = alert_alertHistory.alert_id
        WHERE alert_alertHistory.service_name = #{serviceName}
    </select>
</mapper>
```

FILE: AlertCurrentEntityFindDisabledMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertCurrentEntityFindDisabledMapper {
List<AlertCurrentEntity> alertCurrentEntityFindDisabled();
}
```

FILE: XML10.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertCurrentEntityFindDisabledMapper">
    <select id="alertCurrentEntityFindDisabled" resultMap="org.apache.ambari.server.orm.entities.AlertCurrentEntityMapper.AlertCurrentEntity">
        SELECT alert.*
        FROM alert_current AS alert
        INNER JOIN alert_definition alert_alertDefinition ON alert.definition_id = alert_alertDefinition.definition_id
        WHERE alert_alertDefinition.enabled = 0
    </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertDefinitionEntityFindAllMapper {
List<AlertDefinitionEntity> alertDefinitionEntityFindAll();
}
```

FILE: XML11.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAllMapper">
    <select id="alertDefinitionEntityFindAll" resultMap="org.apache.ambari.server.orm.entities.AlertDefinitionEntityMapper.AlertDefinitionEntity">
        SELECT *
        FROM alert_definition AS ad
    </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllInClusterMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindAllInClusterMapper {
List<AlertDefinitionEntity> alertDefinitionEntityFindAllInCluster(@Param("clusterId") long clusterId);
}
```

FILE: XML12.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAllInClusterMapper">
    <select id="alertDefinitionEntityFindAllInCluster" resultMap="org.apache.ambari.server.orm.entities.AlertDefinitionEntityMapper.AlertDefinitionEntity">
        SELECT *
        FROM alert_definition AS ad
        WHERE ad.cluster_id = #{clusterId}
    </select>
</mapper>
```

FILE: AlertDefinitionEntityFindAllEnabledInClusterMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindAllEnabledInClusterMapper {
List<AlertDefinitionEntity> alertDefinitionEntityFindAllEnabledInCluster(@Param("clusterId") long clusterId);
}
```

FILE: XML13.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindAllEnabledInClusterMapper">
    <select id="alertDefinitionEntityFindAllEnabledInCluster" resultMap="org.apache.ambari.server.orm.entities.AlertDefinitionEntityMapper.AlertDefinitionEntity">
        SELECT *
        FROM alert_definition AS ad
        WHERE ad.cluster_id = #{clusterId} AND ad.enabled = 1
    </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByNameMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByNameMapper {
List<AlertDefinitionEntity> alertDefinitionEntityFindByName(@Param("definitionName") String definitionName, @Param("clusterId") long clusterId);
}
```

FILE: XML14.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByNameMapper">
    <select id="alertDefinitionEntityFindByName" resultMap="org.apache.ambari.server.orm.entities.AlertDefinitionEntityMapper.AlertDefinitionEntity">
        SELECT *
        FROM alert_definition AS ad
        WHERE ad.definition_name = #{definitionName} AND ad.cluster_id = #{clusterId}
    </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByServiceMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByServiceMapper {
List<AlertDefinitionEntity> alertDefinitionEntityFindByService(@Param("serviceName") String serviceName, @Param("clusterId") long clusterId);
}
```

FILE: XML15.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByServiceMapper">
    <select id="alertDefinitionEntityFindByService" resultMap="org.apache.ambari.server.orm.entities.AlertDefinitionEntityMapper.AlertDefinitionEntity">
        SELECT *
        FROM alert_definition AS ad
        WHERE ad.service_name = #{serviceName} AND ad.cluster_id = #{clusterId}
    </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByServiceAndComponentMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByServiceAndComponentMapper {
List<AlertDefinitionEntity> alertDefinitionEntityFindByServiceAndComponent(@Param("serviceName") String serviceName, @Param("componentName") String componentName, @Param("clusterId") long clusterId);
}
```

FILE: XML16.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByServiceAndComponentMapper">
    <select id="alertDefinitionEntityFindByServiceAndComponent" resultMap="org.apache.ambari.server.orm.entities.AlertDefinitionEntityMapper.AlertDefinitionEntity">
        SELECT *
        FROM alert_definition AS ad
        WHERE ad.service_name = #{serviceName} AND ad.component_name = #{componentName} AND ad.cluster_id = #{clusterId}
    </select>
</mapper>
```

FILE: AlertDefinitionEntityFindByIdsMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindByIdsMapper {
List<AlertDefinitionEntity> alertDefinitionEntityFindByIds(@Param("definitionIds") Collection<Long> definitionIds);
}
```

FILE: XML17.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindByIdsMapper">
    <select id="alertDefinitionEntityFindByIds" resultMap="org.apache.ambari.server.orm.entities.AlertDefinitionEntityMapper.AlertDefinitionEntity">
        SELECT *
        FROM alert_definition AS ad
        WHERE ad.definition_id IN <foreach item="item" collection="definitionIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: AlertDefinitionEntityFindBySourceTypeMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertDefinitionEntityFindBySourceTypeMapper {
List<AlertDefinitionEntity> alertDefinitionEntityFindBySourceType(@Param("clusterId") long clusterId, @Param("sourceType") String sourceType);
}
```

FILE: XML18.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertDefinitionEntityFindBySourceTypeMapper">
    <select id="alertDefinitionEntityFindBySourceType" resultMap="org.apache.ambari.server.orm.entities.AlertDefinitionEntityMapper.AlertDefinitionEntity">
        SELECT *
        FROM alert_definition AS ad
        WHERE ad.cluster_id = #{clusterId} AND ad.source_type = #{sourceType}
    </select>
</mapper>
```

FILE: AlertGroupEntityFindAllMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertGroupEntityFindAllMapper {
List<AlertGroupEntity> alertGroupEntityFindAll();
}
```

FILE: XML19.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindAllMapper">
    <select id="alertGroupEntityFindAll" resultMap="org.apache.ambari.server.orm.entities.AlertGroupEntityMapper.AlertGroupEntity">
        SELECT *
        FROM alert_group AS alertGroup
    </select>
</mapper>
```

FILE: AlertGroupEntityFindAllInClusterMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindAllInClusterMapper {
List<AlertGroupEntity> alertGroupEntityFindAllInCluster(@Param("clusterId") long clusterId);
}
```

FILE: XML20.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindAllInClusterMapper">
    <select id="alertGroupEntityFindAllInCluster" resultMap="org.apache.ambari.server.orm.entities.AlertGroupEntityMapper.AlertGroupEntity">
        SELECT *
        FROM alert_group AS alertGroup
        WHERE alertGroup.cluster_id = #{clusterId}
    </select>
</mapper>
```

FILE: AlertGroupEntityFindByNameInClusterMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindByNameInClusterMapper {
List<AlertGroupEntity> alertGroupEntityFindByNameInCluster(@Param("groupName") String groupName, @Param("clusterId") long clusterId);
}
```

FILE: XML21.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindByNameInClusterMapper">
    <select id="alertGroupEntityFindByNameInCluster" resultMap="org.apache.ambari.server.orm.entities.AlertGroupEntityMapper.AlertGroupEntity">
        SELECT *
        FROM alert_group AS alertGroup
        WHERE alertGroup.group_name = #{groupName} AND alertGroup.cluster_id = #{clusterId}
    </select>
</mapper>
```

FILE: AlertGroupEntityFindServiceDefaultGroupMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindServiceDefaultGroupMapper {
List<AlertGroupEntity> alertGroupEntityFindServiceDefaultGroup(@Param("clusterId") long clusterId, @Param("serviceName") String serviceName);
}
```

FILE: XML22.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindServiceDefaultGroupMapper">
    <select id="alertGroupEntityFindServiceDefaultGroup" resultMap="org.apache.ambari.server.orm.entities.AlertGroupEntityMapper.AlertGroupEntity">
        SELECT *
        FROM alert_group AS alertGroup
        WHERE alertGroup.cluster_id = #{clusterId} AND alertGroup.service_name = #{serviceName} AND alertGroup.is_default = 1
    </select>
</mapper>
```

FILE: AlertGroupEntityFindByIdsMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertGroupEntityFindByIdsMapper {
List<AlertGroupEntity> alertGroupEntityFindByIds(@Param("groupIds") Collection<Long> groupIds);
}
```

FILE: XML23.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertGroupEntityFindByIdsMapper">
    <select id="alertGroupEntityFindByIds" resultMap="org.apache.ambari.server.orm.entities.AlertGroupEntityMapper.AlertGroupEntity">
        SELECT *
        FROM alert_group AS alertGroup
        WHERE alertGroup.group_id IN <foreach item="item" collection="groupIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertHistoryEntityFindAllMapper {
List<AlertHistoryEntity> alertHistoryEntityFindAll();
}
```

FILE: XML24.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllMapper">
    <select id="alertHistoryEntityFindAll" resultMap="org.apache.ambari.server.orm.entities.AlertHistoryEntityMapper.AlertHistoryEntity">
        SELECT *
        FROM alert_history AS alertHistory
    </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterMapper {
List<AlertHistoryEntity> alertHistoryEntityFindAllInCluster(@Param("clusterId") long clusterId);
}
```

FILE: XML25.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterMapper">
    <select id="alertHistoryEntityFindAllInCluster" resultMap="org.apache.ambari.server.orm.entities.AlertHistoryEntityMapper.AlertHistoryEntity">
        SELECT *
        FROM alert_history AS alertHistory
        WHERE alertHistory.cluster_id = #{clusterId}
    </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterWithStateMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterWithStateMapper {
List<AlertHistoryEntity> alertHistoryEntityFindAllInClusterWithState(@Param("clusterId") long clusterId, @Param("alertStates") Collection<String> alertStates);
}
```

FILE: XML26.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterWithStateMapper">
    <select id="alertHistoryEntityFindAllInClusterWithState" resultMap="org.apache.ambari.server.orm.entities.AlertHistoryEntityMapper.AlertHistoryEntity">
        SELECT *
        FROM alert_history AS alertHistory
        WHERE alertHistory.cluster_id = #{clusterId} AND alertHistory.alert_state IN <foreach item="item" collection="alertStates" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterBetweenDatesMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterBetweenDatesMapper {
List<AlertHistoryEntity> alertHistoryEntityFindAllInClusterBetweenDates(@Param("clusterId") long clusterId, @Param("startDate") long startDate, @Param("endDate") long endDate);
}
```

FILE: XML27.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterBetweenDatesMapper">
    <select id="alertHistoryEntityFindAllInClusterBetweenDates" resultMap="org.apache.ambari.server.orm.entities.AlertHistoryEntityMapper.AlertHistoryEntity">
        SELECT *
        FROM alert_history AS alertHistory
        WHERE alertHistory.cluster_id = #{clusterId} AND alertHistory.alert_timestamp &gt;= #{startDate} AND alertHistory.alert_timestamp &lt;= #{endDate}
    </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterBeforeDateMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterBeforeDateMapper {
List<AlertHistoryEntity> alertHistoryEntityFindAllInClusterBeforeDate(@Param("clusterId") long clusterId, @Param("beforeDate") long beforeDate);
}
```

FILE: XML28.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterBeforeDateMapper">
    <select id="alertHistoryEntityFindAllInClusterBeforeDate" resultMap="org.apache.ambari.server.orm.entities.AlertHistoryEntityMapper.AlertHistoryEntity">
        SELECT *
        FROM alert_history AS alertHistory
        WHERE alertHistory.cluster_id = #{clusterId} AND alertHistory.alert_timestamp &lt;= #{beforeDate}
    </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper {
List<Map<String, Object>> alertHistoryEntityFindAllIdsInClusterBeforeDate(@Param("clusterId") long clusterId, @Param("beforeDate") long beforeDate);
}
```

FILE: XML29.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllIdsInClusterBeforeDateMapper">
    <select id="alertHistoryEntityFindAllIdsInClusterBeforeDate" resultType="map">
        SELECT alertHistory.alert_id
        FROM alert_history AS alertHistory
        WHERE alertHistory.cluster_id = #{clusterId} AND alertHistory.alert_timestamp &lt;= #{beforeDate}
    </select>
</mapper>
```

FILE: AlertHistoryEntityFindAllInClusterAfterDateMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindAllInClusterAfterDateMapper {
List<AlertHistoryEntity> alertHistoryEntityFindAllInClusterAfterDate(@Param("clusterId") long clusterId, @Param("afterDate") long afterDate);
}
```

FILE: XML30.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindAllInClusterAfterDateMapper">
    <select id="alertHistoryEntityFindAllInClusterAfterDate" resultMap="org.apache.ambari.server.orm.entities.AlertHistoryEntityMapper.AlertHistoryEntity">
        SELECT *
        FROM alert_history AS alertHistory
        WHERE alertHistory.cluster_id = #{clusterId} AND alertHistory.alert_timestamp &gt;= #{afterDate}
    </select>
</mapper>
```

FILE: AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper {
List<Map<String, Object>> alertHistoryEntityFindHistoryIdsByDefinitionId(@Param("definitionId") long definitionId);
}
```

FILE: XML31.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertHistoryEntityFindHistoryIdsByDefinitionIdMapper">
    <select id="alertHistoryEntityFindHistoryIdsByDefinitionId" resultType="map">
        SELECT alertHistory.alert_id
        FROM alert_history AS alertHistory
        WHERE alertHistory.alert_definition_id = #{definitionId}
        ORDER BY alertHistory.alert_id ASC
    </select>
</mapper>
```

FILE: AlertNoticeEntityFindAllMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertNoticeEntityFindAllMapper {
List<AlertNoticeEntity> alertNoticeEntityFindAll();
}
```

FILE: XML32.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindAllMapper">
    <select id="alertNoticeEntityFindAll" resultMap="org.apache.ambari.server.orm.entities.AlertNoticeEntityMapper.AlertNoticeEntity">
        SELECT *
        FROM alert_notice AS notice
    </select>
</mapper>
```

FILE: AlertNoticeEntityFindByStateMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByStateMapper {
List<AlertNoticeEntity> alertNoticeEntityFindByState(@Param("notifyState") String notifyState);
}
```

FILE: XML33.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByStateMapper">
    <select id="alertNoticeEntityFindByState" resultMap="org.apache.ambari.server.orm.entities.AlertNoticeEntityMapper.AlertNoticeEntity">
        SELECT *
        FROM alert_notice AS notice
        WHERE notice.notify_state = #{notifyState}
        ORDER BY notice.notification_id ASC
    </select>
</mapper>
```

FILE: AlertNoticeEntityFindByUuidMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByUuidMapper {
List<AlertNoticeEntity> alertNoticeEntityFindByUuid(@Param("uuid") String uuid);
}
```

FILE: XML34.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByUuidMapper">
    <select id="alertNoticeEntityFindByUuid" resultMap="org.apache.ambari.server.orm.entities.AlertNoticeEntityMapper.AlertNoticeEntity">
        SELECT *
        FROM alert_notice AS notice
        WHERE notice.uuid = #{uuid}
    </select>
</mapper>
```

FILE: AlertNoticeEntityFindByHistoryIdsMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertNoticeEntityFindByHistoryIdsMapper {
List<AlertNoticeEntity> alertNoticeEntityFindByHistoryIds(@Param("historyIds") Collection<Long> historyIds);
}
```

FILE: XML35.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertNoticeEntityFindByHistoryIdsMapper">
    <select id="alertNoticeEntityFindByHistoryIds" resultMap="org.apache.ambari.server.orm.entities.AlertNoticeEntityMapper.AlertNoticeEntity">
        SELECT *
        FROM alert_notice AS notice
        WHERE notice.history_id IN <foreach item="item" collection="historyIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

FILE: AlertTargetEntityFindAllMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetEntityFindAllMapper {
List<AlertTargetEntity> alertTargetEntityFindAll();
}
```

FILE: XML36.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindAllMapper">
    <select id="alertTargetEntityFindAll" resultMap="org.apache.ambari.server.orm.entities.AlertTargetEntityMapper.AlertTargetEntity">
        SELECT *
        FROM alert_target AS alertTarget
    </select>
</mapper>
```

FILE: AlertTargetEntityFindAllGlobalMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;

public interface AlertTargetEntityFindAllGlobalMapper {
List<AlertTargetEntity> alertTargetEntityFindAllGlobal();
}
```

FILE: XML37.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindAllGlobalMapper">
    <select id="alertTargetEntityFindAllGlobal" resultMap="org.apache.ambari.server.orm.entities.AlertTargetEntityMapper.AlertTargetEntity">
        SELECT *
        FROM alert_target AS alertTarget
        WHERE alertTarget.is_global = 1
    </select>
</mapper>
```

FILE: AlertTargetEntityFindByNameMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntityFindByNameMapper {
List<AlertTargetEntity> alertTargetEntityFindByName(@Param("targetName") String targetName);
}
```

FILE: XML38.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindByNameMapper">
    <select id="alertTargetEntityFindByName" resultMap="org.apache.ambari.server.orm.entities.AlertTargetEntityMapper.AlertTargetEntity">
        SELECT *
        FROM alert_target AS alertTarget
        WHERE alertTarget.target_name = #{targetName}
    </select>
</mapper>
```

FILE: AlertTargetEntityFindByIdsMapper.java | JavaQuery
```java
package org.apache.ambari.server.orm.entities;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface AlertTargetEntityFindByIdsMapper {
List<AlertTargetEntity> alertTargetEntityFindByIds(@Param("targetIds") Collection<Long> targetIds);
}
```

FILE: XML39.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN"
        "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.apache.ambari.server.orm.entities.AlertTargetEntityFindByIdsMapper">
    <select id="alertTargetEntityFindByIds" resultMap="org.apache.ambari.server.orm.entities.AlertTargetEntityMapper.AlertTargetEntity">
        SELECT *
        FROM alert_target AS alertTarget
        WHERE alertTarget.target_id IN <foreach item="item" collection="targetIds" open="(" separator="," close=")">#{item}</foreach>
    </select>
</mapper>
```

REPORT:
```json
{
  "model": "tool 2.5.1",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "database catalog: Reached"
  ],
  "assumptions": [
    "Loss (AlertCurrentEntity.occurrences, unit AlertCurrentEntity.java, artifact JavaEntity): The initializer 'Long.valueOf(1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertCurrentEntity.alertId, unit AlertCurrentEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertCurrentEntity.latestText, unit AlertCurrentEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertCurrentEntity.alertHistory, unit AlertCurrentEntity.java, artifact JavaEntity): The annotation OneToOne(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertDefinitionEntity.enabled, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.ignoreHost, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.repeatTolerance, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.repeatToleranceEnabled, unit AlertDefinitionEntity.java, artifact JavaEntity): The initializer 'Short.valueOf((short) 0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertDefinitionEntity.definitionId, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertDefinitionEntity.source, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertDefinitionEntity.description, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertDefinitionEntity.alertGroups, unit AlertDefinitionEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertGroupEntity.isDefault, unit AlertGroupEntity.java, artifact JavaEntity): The initializer 'Integer.valueOf(0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertGroupEntity.groupId, unit AlertGroupEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertGroupEntity.alertDefinitions, unit AlertGroupEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertGroupEntity.alertTargets, unit AlertGroupEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertHistoryEntity.alertId, unit AlertHistoryEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertHistoryEntity.alertText, unit AlertHistoryEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertNoticeEntity.notificationId, unit AlertNoticeEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertNoticeEntity.alertTarget, unit AlertNoticeEntity.java, artifact JavaEntity): The annotation ManyToOne(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertTargetEntity.isGlobal, unit AlertTargetEntity.java, artifact JavaEntity): The initializer 'Short.valueOf((short) 0)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertTargetEntity.isEnabled, unit AlertTargetEntity.java, artifact JavaEntity): The initializer 'Short.valueOf((short) 1)' is not a literal both languages spell alike; it was dropped.",
    "Loss (AlertTargetEntity.targetId, unit AlertTargetEntity.java, artifact JavaEntity): The annotation Column(updatable = false) leaves the column out of the framework's write statements; the intermediate representation has no place for it and it was dropped.",
    "Loss (AlertTargetEntity.properties, unit AlertTargetEntity.java, artifact JavaEntity): The annotation @Lob has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertTargetEntity.alertGroups, unit AlertTargetEntity.java, artifact JavaEntity): The annotation ManyToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (AlertTargetEntity.alertNotices, unit AlertTargetEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Supplied (AlertCurrentEntity.alertId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.historyId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.definitionId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.latestTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.maintenanceState): Database type VarChar supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.originalTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.latestText): Database type Text supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.occurrences): Database type BigInt supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertCurrentEntity.firmness): Database type VarChar supplied by the database catalog from '{{schema}}.alert_current'.",
    "Supplied (AlertDefinitionEntity.definitionId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.source): Database type Text supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.clusterId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.componentName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.definitionName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.label): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.helpURL): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.description): Database type Text supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.scope): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.enabled): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.hash): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.scheduleInterval): Database type Integer supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.serviceName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.sourceType): Database type VarChar supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.ignoreHost): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.repeatTolerance): Database type Integer supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertDefinitionEntity.repeatToleranceEnabled): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_definition'.",
    "Supplied (AlertGroupEntity.groupId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertGroupEntity.clusterId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertGroupEntity.groupName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertGroupEntity.isDefault): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertGroupEntity.serviceName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_group'.",
    "Supplied (AlertHistoryEntity.alertId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertInstance): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertLabel): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertState): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertText): Database type Text supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.clusterId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.componentName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.hostName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.serviceName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertHistoryEntity.alertDefinitionId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_history'.",
    "Supplied (AlertNoticeEntity.notificationId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertNoticeEntity.notifyState): Database type VarChar supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertNoticeEntity.uuid): Database type VarChar supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertNoticeEntity.historyId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_notice'.",
    "Supplied (AlertTargetEntity.targetId): Database type BigInt supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.notificationType): Database type VarChar supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.properties): Database type Text supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.targetName): Database type VarChar supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.isGlobal): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_target'.",
    "Supplied (AlertTargetEntity.isEnabled): Database type SmallInt supplied by the database catalog from '{{schema}}.alert_target'.",
    "Convention (alert_grouping): The many-to-many between 'AlertDefinitionEntity' and 'AlertGroupEntity' is generated as the explicit junction entity 'alert_grouping' with two many-to-one relations, and both collections now hold it (decision 005). The class name derives from the table 'alert_grouping', which is the tool's convention, not a fact of the source.",
    "Convention (alert_group_target): The many-to-many between 'AlertGroupEntity' and 'AlertTargetEntity' is generated as the explicit junction entity 'alert_group_target' with two many-to-one relations, and both collections now hold it (decision 005). The class name derives from the table 'alert_group_target', which is the tool's convention, not a fact of the source.",
    "Loss (AlertCurrentEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.historyId): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.definitionId): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.maintenanceState): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.alertId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.historyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.definitionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.latestTimestamp): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.originalTimestamp): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.occurrences): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.firmness): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.alertHistory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.alertDefinition): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.alertId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.alertHistory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertCurrentEntity.alertDefinition): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.source): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.componentName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.definitionName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.label): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.helpURL): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.description): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.scope): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.hash): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.serviceName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.sourceType): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.definitionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.source): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.clusterId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.definitionName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.label): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.helpURL): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.description): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.enabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.hash): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.scheduleInterval): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.serviceName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.sourceType): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.ignoreHost): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.repeatTolerance): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.repeatToleranceEnabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.definitionId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertDefinitionEntity.alertGroups, artifact XML): The relation to 'alert_grouping' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (AlertGroupEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.groupName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.serviceName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.groupId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.clusterId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.groupName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.isDefault): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.serviceName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.groupId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.alertDefinitions): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity.alertTargets): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertGroupEntity): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertInstance): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertLabel): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertState): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.componentName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.hostName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.serviceName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertDefinitionId): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertState): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertTimestamp): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.clusterId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.serviceName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertDefinition): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertDefinitionId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertHistoryEntity.alertDefinition): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.notifyState): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.uuid): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.historyId): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.notificationId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.notifyState): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.uuid): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.alertHistory): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.historyId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.alertTarget): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.notificationId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.alertHistory): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.alertTarget): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertNoticeEntity.uuid): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.description): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.notificationType): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.properties): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.targetName): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.isGlobal): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.isEnabled): The source states Length and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.targetId): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.notificationType): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.targetName): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.isGlobal): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.isEnabled): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.targetId): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.targetName): The source states UniqueConstraint and the target has no way to record it; the fact is dropped from the output.",
    "Loss (AlertTargetEntity.alertGroups, artifact XML): The relation to 'alert_group_target' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (AlertTargetEntity.alertNotices, artifact XML): The relation to 'AlertNoticeEntity' has no place in a MyBatis mapper: the framework states a relation only inside the result shape of a statement, and the entity mapper carries none. The member stays on the class and the navigation is not mapped.",
    "Loss (alert_grouping): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_grouping.definition_id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_grouping.group_id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_grouping.definition_id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_grouping.group_id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_grouping.AlertDefinitionEntity): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_grouping.AlertGroupEntity): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target): The source states TableName and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target.group_id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target.target_id): The source states Nullability and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target.group_id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target.target_id): The source states PrimaryKeyStrategy and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target.AlertGroupEntity): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (alert_group_target.AlertTargetEntity): The source states ForeignKeyColumns and the target has no way to record it; the fact is dropped from the output.",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache.ignore-null\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Loss (query AlertDefinitionEntity.findByName, unit AlertDefinitionEntity.java, artifact JpqlQuery): The hint \"eclipselink.query-results-cache.size\" of the named query 'AlertDefinitionEntity.findByName' is a hint the reading does not take; it was dropped, which changes nothing the query text says about its rows.",
    "Convention (query AlertHistoryEntity.findAllInClusterBetweenDates, unit AlertHistoryEntity.java, artifact JpqlQuery): A between predicate was rewritten as a pair of comparisons (rule Q14)."
  ]
}
```
