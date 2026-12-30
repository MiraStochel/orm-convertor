FILE: ClientAttributeEntity.java | JavaEntity

```java
package Shop;

public class ClientAttributeEntity {

    private String clientId;

    private String name;

    private String value;

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
}
```

FILE: ClientEntity.java | JavaEntity

```java
package Shop;

public class ClientEntity {

    private String id;

    private String name;

    private String description;

    private String clientId;

    private boolean enabled;

    private boolean alwaysDisplayInConsole;

    private String secret;

    private String registrationToken;

    private String clientAuthenticatorType;

    private int notBefore;

    private boolean publicClient;

    private String protocol;

    private boolean frontchannelLogout;

    private boolean fullScopeAllowed;

    private String realmId;

    private Long createdTimestamp;

    private Long lastModifiedTimestamp;

    private boolean surrogateAuthRequired;

    private String rootUrl;

    private String baseUrl;

    private String managementUrl;

    private boolean bearerOnly;

    private boolean consentRequired;

    private boolean standardFlowEnabled;

    private boolean implicitFlowEnabled;

    private boolean directAccessGrantsEnabled;

    private boolean serviceAccountsEnabled;

    private int nodeReRegistrationTimeout;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }

    public boolean isEnabled() {
        return enabled;
    }

    public void setEnabled(boolean enabled) {
        this.enabled = enabled;
    }

    public boolean isAlwaysDisplayInConsole() {
        return alwaysDisplayInConsole;
    }

    public void setAlwaysDisplayInConsole(boolean alwaysDisplayInConsole) {
        this.alwaysDisplayInConsole = alwaysDisplayInConsole;
    }

    public String getSecret() {
        return secret;
    }

    public void setSecret(String secret) {
        this.secret = secret;
    }

    public String getRegistrationToken() {
        return registrationToken;
    }

    public void setRegistrationToken(String registrationToken) {
        this.registrationToken = registrationToken;
    }

    public String getClientAuthenticatorType() {
        return clientAuthenticatorType;
    }

    public void setClientAuthenticatorType(String clientAuthenticatorType) {
        this.clientAuthenticatorType = clientAuthenticatorType;
    }

    public int getNotBefore() {
        return notBefore;
    }

    public void setNotBefore(int notBefore) {
        this.notBefore = notBefore;
    }

    public boolean isPublicClient() {
        return publicClient;
    }

    public void setPublicClient(boolean publicClient) {
        this.publicClient = publicClient;
    }

    public boolean isFullScopeAllowed() {
        return fullScopeAllowed;
    }

    public void setFullScopeAllowed(boolean fullScopeAllowed) {
        this.fullScopeAllowed = fullScopeAllowed;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long createdTimestamp) {
        this.createdTimestamp = createdTimestamp;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) {
        this.lastModifiedTimestamp = lastModifiedTimestamp;
    }

    public boolean isSurrogateAuthRequired() {
        return surrogateAuthRequired;
    }

    public void setSurrogateAuthRequired(boolean surrogateAuthRequired) {
        this.surrogateAuthRequired = surrogateAuthRequired;
    }

    public String getRootUrl() {
        return rootUrl;
    }

    public void setRootUrl(String rootUrl) {
        this.rootUrl = rootUrl;
    }

    public String getBaseUrl() {
        return baseUrl;
    }

    public void setBaseUrl(String baseUrl) {
        this.baseUrl = baseUrl;
    }

    public String getManagementUrl() {
        return managementUrl;
    }

    public void setManagementUrl(String managementUrl) {
        this.managementUrl = managementUrl;
    }

    public boolean isBearerOnly() {
        return bearerOnly;
    }

    public void setBearerOnly(boolean bearerOnly) {
        this.bearerOnly = bearerOnly;
    }

    public boolean isConsentRequired() {
        return consentRequired;
    }

    public void setConsentRequired(boolean consentRequired) {
        this.consentRequired = consentRequired;
    }

    public boolean isStandardFlowEnabled() {
        return standardFlowEnabled;
    }

    public void setStandardFlowEnabled(boolean standardFlowEnabled) {
        this.standardFlowEnabled = standardFlowEnabled;
    }

    public boolean isImplicitFlowEnabled() {
        return implicitFlowEnabled;
    }

    public void setImplicitFlowEnabled(boolean implicitFlowEnabled) {
        this.implicitFlowEnabled = implicitFlowEnabled;
    }

    public boolean isDirectAccessGrantsEnabled() {
        return directAccessGrantsEnabled;
    }

    public void setDirectAccessGrantsEnabled(boolean directAccessGrantsEnabled) {
        this.directAccessGrantsEnabled = directAccessGrantsEnabled;
    }

    public boolean isServiceAccountsEnabled() {
        return serviceAccountsEnabled;
    }

    public void setServiceAccountsEnabled(boolean serviceAccountsEnabled) {
        this.serviceAccountsEnabled = serviceAccountsEnabled;
    }

    public int getNodeReRegistrationTimeout() {
        return nodeReRegistrationTimeout;
    }

    public void setNodeReRegistrationTimeout(int nodeReRegistrationTimeout) {
        this.nodeReRegistrationTimeout = nodeReRegistrationTimeout;
    }
}
```

FILE: ClientScopeAttributeEntity.java | JavaEntity

```java
package Shop;

public class ClientScopeAttributeEntity {

    private String scopeId;

    private String name;

    private String value;

    public String getScopeId() {
        return scopeId;
    }

    public void setScopeId(String scopeId) {
        this.scopeId = scopeId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
}
```

FILE: ClientScopeClientMappingEntity.java | JavaEntity

```java
package Shop;

public class ClientScopeClientMappingEntity {

    private String clientScopeId;

    private String clientId;

    private boolean defaultScope;

    public String getClientScopeId() {
        return clientScopeId;
    }

    public void setClientScopeId(String clientScopeId) {
        this.clientScopeId = clientScopeId;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }

    public boolean isDefaultScope() {
        return defaultScope;
    }

    public void setDefaultScope(boolean defaultScope) {
        this.defaultScope = defaultScope;
    }
}
```

FILE: ClientScopeEntity.java | JavaEntity

```java
package Shop;

public class ClientScopeEntity {

    private String id;

    private String name;

    private String description;

    private String realmId;

    private String protocol;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String protocol) {
        this.protocol = protocol;
    }
}
```

FILE: ClientScopeRoleMappingEntity.java | JavaEntity

```java
package Shop;

public class ClientScopeRoleMappingEntity {

    private String scopeId;

    private String roleId;

    public String getScopeId() {
        return scopeId;
    }

    public void setScopeId(String scopeId) {
        this.scopeId = scopeId;
    }

    public String getRoleId() {
        return roleId;
    }

    public void setRoleId(String roleId) {
        this.roleId = roleId;
    }
}
```

FILE: CompositeRoleEntity.java | JavaEntity

```java
package Shop;

public class CompositeRoleEntity {

    private String composite;

    private String childRole;

    public String getComposite() {
        return composite;
    }

    public void setComposite(String composite) {
        this.composite = composite;
    }

    public String getChildRole() {
        return childRole;
    }

    public void setChildRole(String childRole) {
        this.childRole = childRole;
    }
}
```

FILE: CredentialEntity.java | JavaEntity

```java
package Shop;

public class CredentialEntity {

    private String id;

    private String type;

    private String userLabel;

    private Long createdDate;

    private String userId;

    private String secretData;

    private String credentialData;

    private int priority;

    private byte[] salt;

    private int version;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public String getUserLabel() {
        return userLabel;
    }

    public void setUserLabel(String userLabel) {
        this.userLabel = userLabel;
    }

    public Long getCreatedDate() {
        return createdDate;
    }

    public void setCreatedDate(Long createdDate) {
        this.createdDate = createdDate;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getSecretData() {
        return secretData;
    }

    public void setSecretData(String secretData) {
        this.secretData = secretData;
    }

    public String getCredentialData() {
        return credentialData;
    }

    public void setCredentialData(String credentialData) {
        this.credentialData = credentialData;
    }

    public int getPriority() {
        return priority;
    }

    public void setPriority(int priority) {
        this.priority = priority;
    }

    public byte[] getSalt() {
        return salt;
    }

    public void setSalt(byte[] salt) {
        this.salt = salt;
    }

    public int getVersion() {
        return version;
    }

    public void setVersion(int version) {
        this.version = version;
    }
}
```

FILE: FederatedIdentityEntity.java | JavaEntity

```java
package Shop;

public class FederatedIdentityEntity {

    private String userEntityId;

    private String realmId;

    private String identityProvider;

    private String userId;

    private String userName;

    private String token;

    public String getUserEntityId() {
        return userEntityId;
    }

    public void setUserEntityId(String userEntityId) {
        this.userEntityId = userEntityId;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public String getIdentityProvider() {
        return identityProvider;
    }

    public void setIdentityProvider(String identityProvider) {
        this.identityProvider = identityProvider;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String userName) {
        this.userName = userName;
    }

    public String getToken() {
        return token;
    }

    public void setToken(String token) {
        this.token = token;
    }
}
```

FILE: GroupAttributeEntity.java | JavaEntity

```java
package Shop;

public class GroupAttributeEntity {

    private String id;

    private String groupId;

    private String name;

    private String value;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getGroupId() {
        return groupId;
    }

    public void setGroupId(String groupId) {
        this.groupId = groupId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
}
```

FILE: GroupEntity.java | JavaEntity

```java
package Shop;

public class GroupEntity {

    private String id;

    private String name;

    private String description;

    private String parentId;

    private String realm;

    private int type;

    private Long createdTimestamp;

    private Long lastModifiedTimestamp;

    private String organizationId;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getParentId() {
        return parentId;
    }

    public void setParentId(String parentId) {
        this.parentId = parentId;
    }

    public String getRealm() {
        return realm;
    }

    public void setRealm(String realm) {
        this.realm = realm;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long createdTimestamp) {
        this.createdTimestamp = createdTimestamp;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) {
        this.lastModifiedTimestamp = lastModifiedTimestamp;
    }

    public String getOrganizationId() {
        return organizationId;
    }

    public void setOrganizationId(String organizationId) {
        this.organizationId = organizationId;
    }
}
```

FILE: GroupRoleMappingEntity.java | JavaEntity

```java
package Shop;

public class GroupRoleMappingEntity {

    private String groupId;

    private String roleId;

    public String getGroupId() {
        return groupId;
    }

    public void setGroupId(String groupId) {
        this.groupId = groupId;
    }

    public String getRoleId() {
        return roleId;
    }

    public void setRoleId(String roleId) {
        this.roleId = roleId;
    }
}
```

FILE: ProtocolMapperEntity.java | JavaEntity

```java
package Shop;

public class ProtocolMapperEntity {

    private String id;

    private String name;

    private String protocol;

    private String protocolMapper;

    private String clientId;

    private String clientScopeId;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String protocol) {
        this.protocol = protocol;
    }

    public String getProtocolMapper() {
        return protocolMapper;
    }

    public void setProtocolMapper(String protocolMapper) {
        this.protocolMapper = protocolMapper;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }

    public String getClientScopeId() {
        return clientScopeId;
    }

    public void setClientScopeId(String clientScopeId) {
        this.clientScopeId = clientScopeId;
    }
}
```

FILE: RoleAttributeEntity.java | JavaEntity

```java
package Shop;

public class RoleAttributeEntity {

    private String id;

    private String roleId;

    private String name;

    private String value;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getRoleId() {
        return roleId;
    }

    public void setRoleId(String roleId) {
        this.roleId = roleId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }
}
```

FILE: RoleEntity.java | JavaEntity

```java
package Shop;

public class RoleEntity {

    private String id;

    private String name;

    private String description;

    private String realmId;

    private boolean clientRole;

    private String clientId;

    private String clientRealmConstraint;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public boolean isClientRole() {
        return clientRole;
    }

    public void setClientRole(boolean clientRole) {
        this.clientRole = clientRole;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }

    public String getClientRealmConstraint() {
        return clientRealmConstraint;
    }

    public void setClientRealmConstraint(String clientRealmConstraint) {
        this.clientRealmConstraint = clientRealmConstraint;
    }
}
```

FILE: UserAttributeEntity.java | JavaEntity

```java
package Shop;

public class UserAttributeEntity {

    private String id;

    private String userId;

    private String name;

    private String value;

    private byte[] longValueHash;

    private byte[] longValueHashLowerCase;

    private String longValue;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public byte[] getLongValueHash() {
        return longValueHash;
    }

    public void setLongValueHash(byte[] longValueHash) {
        this.longValueHash = longValueHash;
    }

    public byte[] getLongValueHashLowerCase() {
        return longValueHashLowerCase;
    }

    public void setLongValueHashLowerCase(byte[] longValueHashLowerCase) {
        this.longValueHashLowerCase = longValueHashLowerCase;
    }

    public String getLongValue() {
        return longValue;
    }

    public void setLongValue(String longValue) {
        this.longValue = longValue;
    }
}
```

FILE: UserConsentClientScopeEntity.java | JavaEntity

```java
package Shop;

public class UserConsentClientScopeEntity {

    private String userConsentId;

    private String scopeId;

    private String parameter;

    public String getUserConsentId() {
        return userConsentId;
    }

    public void setUserConsentId(String userConsentId) {
        this.userConsentId = userConsentId;
    }

    public String getScopeId() {
        return scopeId;
    }

    public void setScopeId(String scopeId) {
        this.scopeId = scopeId;
    }

    public String getParameter() {
        return parameter;
    }

    public void setParameter(String parameter) {
        this.parameter = parameter;
    }
}
```

FILE: UserConsentEntity.java | JavaEntity

```java
package Shop;

public class UserConsentEntity {

    private String id;

    private String userId;

    private String clientId;

    private String clientStorageProvider;

    private String externalClientId;

    private Long createdDate;

    private Long lastUpdatedDate;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }

    public String getClientStorageProvider() {
        return clientStorageProvider;
    }

    public void setClientStorageProvider(String clientStorageProvider) {
        this.clientStorageProvider = clientStorageProvider;
    }

    public String getExternalClientId() {
        return externalClientId;
    }

    public void setExternalClientId(String externalClientId) {
        this.externalClientId = externalClientId;
    }

    public Long getCreatedDate() {
        return createdDate;
    }

    public void setCreatedDate(Long createdDate) {
        this.createdDate = createdDate;
    }

    public Long getLastUpdatedDate() {
        return lastUpdatedDate;
    }

    public void setLastUpdatedDate(Long lastUpdatedDate) {
        this.lastUpdatedDate = lastUpdatedDate;
    }
}
```

FILE: UserEntity.java | JavaEntity

```java
package Shop;

public class UserEntity {

    private String id;

    private String username;

    private String firstName;

    private Long createdTimestamp;

    private Long lastModifiedTimestamp;

    private String lastName;

    private String email;

    private boolean enabled;

    private boolean emailVerified;

    private String emailConstraint;

    private String realmId;

    private String federationLink;

    private String serviceAccountClientLink;

    private int notBefore;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getUsername() {
        return username;
    }

    public void setUsername(String username) {
        this.username = username;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long createdTimestamp) {
        this.createdTimestamp = createdTimestamp;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) {
        this.lastModifiedTimestamp = lastModifiedTimestamp;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String lastName) {
        this.lastName = lastName;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public boolean isEnabled() {
        return enabled;
    }

    public void setEnabled(boolean enabled) {
        this.enabled = enabled;
    }

    public boolean isEmailVerified() {
        return emailVerified;
    }

    public void setEmailVerified(boolean emailVerified) {
        this.emailVerified = emailVerified;
    }

    public String getEmailConstraint() {
        return emailConstraint;
    }

    public void setEmailConstraint(String emailConstraint) {
        this.emailConstraint = emailConstraint;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public String getFederationLink() {
        return federationLink;
    }

    public void setFederationLink(String federationLink) {
        this.federationLink = federationLink;
    }

    public String getServiceAccountClientLink() {
        return serviceAccountClientLink;
    }

    public void setServiceAccountClientLink(String serviceAccountClientLink) {
        this.serviceAccountClientLink = serviceAccountClientLink;
    }

    public int getNotBefore() {
        return notBefore;
    }

    public void setNotBefore(int notBefore) {
        this.notBefore = notBefore;
    }
}
```

FILE: UserGroupMembershipEntity.java | JavaEntity

```java
package Shop;

public class UserGroupMembershipEntity {

    private String userId;

    private String groupId;

    private String membershipType;

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getGroupId() {
        return groupId;
    }

    public void setGroupId(String groupId) {
        this.groupId = groupId;
    }

    public String getMembershipType() {
        return membershipType;
    }

    public void setMembershipType(String membershipType) {
        this.membershipType = membershipType;
    }
}
```

FILE: UserRequiredActionEntity.java | JavaEntity

```java
package Shop;

public class UserRequiredActionEntity {

    private String userId;

    private String action;

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getAction() {
        return action;
    }

    public void setAction(String action) {
        this.action = action;
    }
}
```

FILE: UserRoleMappingEntity.java | JavaEntity

```java
package Shop;

public class UserRoleMappingEntity {

    private String userId;

    private String roleId;

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getRoleId() {
        return roleId;
    }

    public void setRoleId(String roleId) {
        this.roleId = roleId;
    }
}
```

FILE: GetClientByIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientByIdMapper">
    <select id="getClientById" resultType="Shop.ClientEntity">
        SELECT
            [ID] AS id,
            [NAME] AS name,
            [DESCRIPTION] AS description,
            [CLIENT_ID] AS clientId,
            [ENABLED] AS enabled,
            [ALWAYS_DISPLAY_IN_CONSOLE] AS alwaysDisplayInConsole,
            [SECRET] AS secret,
            [REGISTRATION_TOKEN] AS registrationToken,
            [CLIENT_AUTHENTICATOR_TYPE] AS clientAuthenticatorType,
            [NOT_BEFORE] AS notBefore,
            [PUBLIC_CLIENT] AS publicClient,
            [PROTOCOL] AS protocol,
            [FRONTCHANNEL_LOGOUT] AS frontchannelLogout,
            [FULL_SCOPE_ALLOWED] AS fullScopeAllowed,
            [REALM_ID] AS realmId,
            [CREATED_TIMESTAMP] AS createdTimestamp,
            [LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
            [SURROGATE_AUTH_REQUIRED] AS surrogateAuthRequired,
            [ROOT_URL] AS rootUrl,
            [BASE_URL] AS baseUrl,
            [MANAGEMENT_URL] AS managementUrl,
            [BEARER_ONLY] AS bearerOnly,
            [CONSENT_REQUIRED] AS consentRequired,
            [STANDARD_FLOW_ENABLED] AS standardFlowEnabled,
            [IMPLICIT_FLOW_ENABLED] AS implicitFlowEnabled,
            [DIRECT_ACCESS_GRANTS_ENABLED] AS directAccessGrantsEnabled,
            [SERVICE_ACCOUNTS_ENABLED] AS serviceAccountsEnabled,
            [NODE_REREG_TIMEOUT] AS nodeReRegistrationTimeout
        FROM {{schema}}.[CLIENT]
        WHERE [ID] = #{id}
          AND [REALM_ID] = #{realm}
    </select>
</mapper>
```

FILE: GetClientByIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientByIdMapper {

    List<ClientEntity> getClientById(@Param("id") String id, @Param("realm") String realm);
}
```

FILE: GetAlwaysDisplayInConsoleClientsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAlwaysDisplayInConsoleClientsMapper">
    <select id="getAlwaysDisplayInConsoleClients" resultType="map">
        SELECT [ID] AS id
        FROM {{schema}}.[CLIENT]
        WHERE [ALWAYS_DISPLAY_IN_CONSOLE] = 1
          AND [REALM_ID] = #{realm}
        ORDER BY [CLIENT_ID]
    </select>
</mapper>
```

FILE: GetAlwaysDisplayInConsoleClientsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetAlwaysDisplayInConsoleClientsMapper {

    List<Map<String, Object>> getAlwaysDisplayInConsoleClients(@Param("realm") String realm);
}
```

FILE: FindClientIdByClientIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindClientIdByClientIdMapper">
    <select id="findClientIdByClientId" resultType="map">
        SELECT [ID] AS id
        FROM {{schema}}.[CLIENT]
        WHERE [CLIENT_ID] = #{clientId}
          AND [REALM_ID] = #{realm}
    </select>
</mapper>
```

FILE: FindClientIdByClientIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface FindClientIdByClientIdMapper {

    List<Map<String, Object>> findClientIdByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: FindClientByClientIdMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindClientByClientIdMapper">
    <select id="findClientByClientId" resultType="Shop.ClientEntity">
        SELECT
            [ID] AS id,
            [NAME] AS name,
            [DESCRIPTION] AS description,
            [CLIENT_ID] AS clientId,
            [ENABLED] AS enabled,
            [ALWAYS_DISPLAY_IN_CONSOLE] AS alwaysDisplayInConsole,
            [SECRET] AS secret,
            [REGISTRATION_TOKEN] AS registrationToken,
            [CLIENT_AUTHENTICATOR_TYPE] AS clientAuthenticatorType,
            [NOT_BEFORE] AS notBefore,
            [PUBLIC_CLIENT] AS publicClient,
            [PROTOCOL] AS protocol,
            [FRONTCHANNEL_LOGOUT] AS frontchannelLogout,
            [FULL_SCOPE_ALLOWED] AS fullScopeAllowed,
            [REALM_ID] AS realmId,
            [CREATED_TIMESTAMP] AS createdTimestamp,
            [LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
            [SURROGATE_AUTH_REQUIRED] AS surrogateAuthRequired,
            [ROOT_URL] AS rootUrl,
            [BASE_URL] AS baseUrl,
            [MANAGEMENT_URL] AS managementUrl,
            [BEARER_ONLY] AS bearerOnly,
            [CONSENT_REQUIRED] AS consentRequired,
            [STANDARD_FLOW_ENABLED] AS standardFlowEnabled,
            [IMPLICIT_FLOW_ENABLED] AS implicitFlowEnabled,
            [DIRECT_ACCESS_GRANTS_ENABLED] AS directAccessGrantsEnabled,
            [SERVICE_ACCOUNTS_ENABLED] AS serviceAccountsEnabled,
            [NODE_REREG_TIMEOUT] AS nodeReRegistrationTimeout
        FROM {{schema}}.[CLIENT]
        WHERE [CLIENT_ID] = #{clientId}
          AND [REALM_ID] = #{realm}
    </select>
</mapper>
```

FILE: FindClientByClientIdMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindClientByClientIdMapper {

    List<ClientEntity> findClientByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: GetClientScopeIdsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientScopeIdsMapper">
    <select id="getClientScopeIds" resultType="map">
        SELECT [ID] AS id
        FROM {{schema}}.[CLIENT_SCOPE]
        WHERE [REALM_ID] = #{realm}
    </select>
</mapper>
```

FILE: GetClientScopeIdsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetClientScopeIdsMapper {

    List<Map<String, Object>> getClientScopeIds(@Param("realm") String realm);
}
```

FILE: GetClientScopesByProtocolMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientScopesByProtocolMapper">
    <select id="getClientScopesByProtocol" resultType="Shop.ClientScopeEntity">
        SELECT
            [ID] AS id,
            [NAME] AS name,
            [DESCRIPTION] AS description,
            [REALM_ID] AS realmId,
            [PROTOCOL] AS protocol
        FROM {{schema}}.[CLIENT_SCOPE]
        WHERE [REALM_ID] = #{realm}
          AND [PROTOCOL] = #{protocol}
    </select>
</mapper>
```

FILE: GetClientScopesByProtocolMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientScopesByProtocolMapper {

    List<ClientScopeEntity> getClientScopesByProtocol(@Param("realm") String realm, @Param("protocol") String protocol);
}
```

FILE: ClientScopeClientMappingIdsByClientMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeClientMappingIdsByClientMapper">
    <select id="clientScopeClientMappingIdsByClient" resultType="map">
        SELECT [SCOPE_ID] AS clientScopeId
        FROM {{schema}}.[CLIENT_SCOPE_CLIENT]
        WHERE [CLIENT_ID] = #{clientId}
          AND [DEFAULT_SCOPE] = #{defaultScope}
    </select>
</mapper>
```

FILE: ClientScopeClientMappingIdsByClientMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingIdsByClientMapper {

    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") boolean defaultScope);
}
```

FILE: CredentialByUserMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CredentialByUserMapper">
    <select id="credentialByUser" resultType="Shop.CredentialEntity">
        SELECT
            c.[ID] AS id,
            c.[TYPE] AS type,
            c.[USER_LABEL] AS userLabel,
            c.[CREATED_DATE] AS createdDate,
            c.[USER_ID] AS userId,
            c.[SECRET_DATA] AS secretData,
            c.[CREDENTIAL_DATA] AS credentialData,
            c.[PRIORITY] AS priority,
            c.[SALT] AS salt,
            c.[VERSION] AS version
        FROM {{schema}}.[CREDENTIAL] c
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.[USER_ENTITY] u
            WHERE u.[ID] = c.[USER_ID]
              AND u.[ID] = #{userId}
        )
        ORDER BY c.[PRIORITY]
    </select>
</mapper>
```

FILE: CredentialByUserMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface CredentialByUserMapper {

    List<CredentialEntity> credentialByUser(@Param("userId") String userId);
}
```

FILE: FindFederatedIdentityByUserMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindFederatedIdentityByUserMapper">
    <select id="findFederatedIdentityByUser" resultType="Shop.FederatedIdentityEntity">
        SELECT
            [IDENTITY_PROVIDER] AS identityProvider,
            [REALM_ID] AS realmId,
            [FEDERATED_USER_ID] AS userId,
            [FEDERATED_USERNAME] AS userName,
            [TOKEN] AS token,
            [USER_ID] AS userEntityId
        FROM {{schema}}.[FEDERATED_IDENTITY]
        WHERE [USER_ID] = #{userId}
    </select>
</mapper>
```

FILE: FindFederatedIdentityByUserMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserMapper {

    List<FederatedIdentityEntity> findFederatedIdentityByUser(@Param("userId") String userId);
}
```

FILE: FindFederatedIdentityByUserAndProviderMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindFederatedIdentityByUserAndProviderMapper">
    <select id="findFederatedIdentityByUserAndProvider" resultType="Shop.FederatedIdentityEntity">
        SELECT
            [IDENTITY_PROVIDER] AS identityProvider,
            [REALM_ID] AS realmId,
            [FEDERATED_USER_ID] AS userId,
            [FEDERATED_USERNAME] AS userName,
            [TOKEN] AS token,
            [USER_ID] AS userEntityId
        FROM {{schema}}.[FEDERATED_IDENTITY]
        WHERE [USER_ID] = #{userId}
          AND [IDENTITY_PROVIDER] = #{identityProvider}
    </select>
</mapper>
```

FILE: FindFederatedIdentityByUserAndProviderMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserAndProviderMapper {

    List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(@Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```

FILE: FindUserByFederatedIdentityAndRealmMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindUserByFederatedIdentityAndRealmMapper">
    <select id="findUserByFederatedIdentityAndRealm" resultType="Shop.UserEntity">
        SELECT
            u.[ID] AS id,
            u.[USERNAME] AS username,
            u.[FIRST_NAME] AS firstName,
            u.[CREATED_TIMESTAMP] AS createdTimestamp,
            u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
            u.[LAST_NAME] AS lastName,
            u.[EMAIL] AS email,
            u.[ENABLED] AS enabled,
            u.[EMAIL_VERIFIED] AS emailVerified,
            u.[EMAIL_CONSTRAINT] AS emailConstraint,
            u.[REALM_ID] AS realmId,
            u.[FEDERATION_LINK] AS federationLink,
            u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink,
            u.[NOT_BEFORE] AS notBefore
        FROM {{schema}}.[USER_ENTITY] u
        WHERE EXISTS (
            SELECT 1
            FROM {{schema}}.[FEDERATED_IDENTITY] link
            WHERE link.[USER_ID] = u.[ID]
              AND link.[REALM_ID] = #{realmId}
              AND link.[IDENTITY_PROVIDER] = #{identityProvider}
              AND link.[FEDERATED_USER_ID] = #{userId}
        )
    </select>
</mapper>
```

FILE: FindUserByFederatedIdentityAndRealmMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindUserByFederatedIdentityAndRealmMapper {

    List<UserEntity> findUserByFederatedIdentityAndRealm(@Param("realmId") String realmId, @Param("identityProvider") String identityProvider, @Param("userId") String userId);
}
```

FILE: GetGroupAttributesByNameAndValueMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetGroupAttributesByNameAndValueMapper">
    <select id="getGroupAttributesByNameAndValue" resultType="Shop.GroupAttributeEntity">
        SELECT
            [ID] AS id,
            [GROUP_ID] AS groupId,
            [NAME] AS name,
            [VALUE] AS value
        FROM {{schema}}.[GROUP_ATTRIBUTE]
        WHERE [NAME] = #{name}
          AND [VALUE] = #{value}
    </select>
</mapper>
```

FILE: GetGroupAttributesByNameAndValueMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetGroupAttributesByNameAndValueMapper {

    List<GroupAttributeEntity> getGroupAttributesByNameAndValue(@Param("name") String name, @Param("value") String value);
}
```

FILE: GetGroupIdsByParentMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetGroupIdsByParentMapper">
    <select id="getGroupIdsByParent" resultType="map">
        SELECT [ID] AS id
        FROM {{schema}}.[KEYCLOAK_GROUP]
        WHERE [REALM_ID] = #{realm}
          AND [TYPE] = 0
          AND [PARENT_GROUP] = #{parent}
        ORDER BY [NAME] ASC
    </select>
</mapper>
```

FILE: GetGroupIdsByParentMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetGroupIdsByParentMapper {

    List<Map<String, Object>> getGroupIdsByParent(@Param("realm") String realm, @Param("parent") String parent);
}
```

FILE: GetChildGroupIdsByParentIdsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildGroupIdsByParentIdsMapper">
    <select id="getChildGroupIdsByParentIds" resultType="map">
        SELECT [ID] AS id
        FROM {{schema}}.[KEYCLOAK_GROUP]
        WHERE [REALM_ID] = #{realm}
          AND [TYPE] = 0
          AND [PARENT_GROUP] IN
        <foreach collection="parentIds" item="parentId" open="(" separator="," close=")">
            #{parentId}
        </foreach>
    </select>
</mapper>
```

FILE: GetChildGroupIdsByParentIdsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetChildGroupIdsByParentIdsMapper {

    List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") List<String> parentIds);
}
```

FILE: GroupHasRoleMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupHasRoleMapper">
    <select id="groupHasRole" resultType="Shop.GroupRoleMappingEntity">
        SELECT
            [GROUP_ID] AS groupId,
            [ROLE_ID] AS roleId
        FROM {{schema}}.[GROUP_ROLE_MAPPING]
        WHERE [GROUP_ID] = #{groupId}
          AND [ROLE_ID] = #{roleId}
    </select>
</mapper>
```

FILE: GroupHasRoleMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupHasRoleMapper {

    List<GroupRoleMappingEntity> groupHasRole(@Param("groupId") String groupId, @Param("roleId") String roleId);
}
```

FILE: GroupRoleMappingsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingsMapper">
    <select id="groupRoleMappings" resultType="Shop.GroupRoleMappingEntity">
        SELECT
            [GROUP_ID] AS groupId,
            [ROLE_ID] AS roleId
        FROM {{schema}}.[GROUP_ROLE_MAPPING]
        WHERE [GROUP_ID] = #{groupId}
    </select>
</mapper>
```

FILE: GroupRoleMappingsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingsMapper {

    List<GroupRoleMappingEntity> groupRoleMappings(@Param("groupId") String groupId);
}
```

FILE: GroupRoleMappingIdsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingIdsMapper">
    <select id="groupRoleMappingIds" resultType="map">
        SELECT [ROLE_ID] AS roleId
        FROM {{schema}}.[GROUP_ROLE_MAPPING]
        WHERE [GROUP_ID] = #{groupId}
    </select>
</mapper>
```

FILE: GroupRoleMappingIdsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingIdsMapper {

    List<Map<String, Object>> groupRoleMappingIds(@Param("groupId") String groupId);
}
```

FILE: GetClientRolesMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRolesMapper">
    <select id="getClientRoles" resultType="Shop.RoleEntity">
        SELECT
            [ID] AS id,
            [NAME] AS name,
            [DESCRIPTION] AS description,
            [REALM_ID] AS realmId,
            [CLIENT_ROLE] AS clientRole,
            [CLIENT] AS clientId,
            [CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
        FROM {{schema}}.[KEYCLOAK_ROLE]
        WHERE [CLIENT] = #{client}
        ORDER BY [NAME]
    </select>
</mapper>
```

FILE: GetClientRolesMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientRolesMapper {

    List<RoleEntity> getClientRoles(@Param("client") String client);
}
```

FILE: GetClientRoleIdsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRoleIdsMapper">
    <select id="getClientRoleIds" resultType="map">
        SELECT [ID] AS id
        FROM {{schema}}.[KEYCLOAK_ROLE]
        WHERE [CLIENT] = #{client}
    </select>
</mapper>
```

FILE: GetClientRoleIdsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdsMapper {

    List<Map<String, Object>> getClientRoleIds(@Param("client") String client);
}
```

FILE: GetClientRoleByNameMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRoleByNameMapper">
    <select id="getClientRoleByName" resultType="Shop.RoleEntity">
        SELECT
            [ID] AS id,
            [NAME] AS name,
            [DESCRIPTION] AS description,
            [REALM_ID] AS realmId,
            [CLIENT_ROLE] AS clientRole,
            [CLIENT] AS clientId,
            [CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
        FROM {{schema}}.[KEYCLOAK_ROLE]
        WHERE [NAME] = #{name}
          AND [CLIENT] = #{client}
    </select>
</mapper>
```

FILE: GetClientRoleByNameMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientRoleByNameMapper {

    List<RoleEntity> getClientRoleByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: GetClientRoleIdByNameMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRoleIdByNameMapper">
    <select id="getClientRoleIdByName" resultType="map">
        SELECT [ID] AS id
        FROM {{schema}}.[KEYCLOAK_ROLE]
        WHERE [NAME] = #{name}
          AND [CLIENT] = #{client}
    </select>
</mapper>
```

FILE: GetClientRoleIdByNameMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetClientRoleIdByNameMapper {

    List<Map<String, Object>> getClientRoleIdByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: SearchForClientRolesMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.SearchForClientRolesMapper">
    <select id="searchForClientRoles" resultType="Shop.RoleEntity">
        SELECT
            [ID] AS id,
            [NAME] AS name,
            [DESCRIPTION] AS description,
            [REALM_ID] AS realmId,
            [CLIENT_ROLE] AS clientRole,
            [CLIENT] AS clientId,
            [CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
        FROM {{schema}}.[KEYCLOAK_ROLE]
        WHERE [CLIENT] = #{client}
          AND ( LOWER([NAME]) LIKE #{search} OR LOWER([DESCRIPTION]) LIKE #{search} )
        ORDER BY [NAME]
    </select>
</mapper>
```

FILE: SearchForClientRolesMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface SearchForClientRolesMapper {

    List<RoleEntity> searchForClientRoles(@Param("client") String client, @Param("search") String search);
}
```

FILE: GetRealmRolesMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRolesMapper">
    <select id="getRealmRoles" resultType="Shop.RoleEntity">
        SELECT
            [ID] AS id,
            [NAME] AS name,
            [DESCRIPTION] AS description,
            [REALM_ID] AS realmId,
            [CLIENT_ROLE] AS clientRole,
            [CLIENT] AS clientId,
            [CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
        FROM {{schema}}.[KEYCLOAK_ROLE]
        WHERE [CLIENT_ROLE] = 0
          AND [REALM_ID] = #{realm}
        ORDER BY [NAME]
    </select>
</mapper>
```

FILE: GetRealmRolesMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRolesMapper {

    List<RoleEntity> getRealmRoles(@Param("realm") String realm);
}
```

FILE: GetRealmRoleIdsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRoleIdsMapper">
    <select id="getRealmRoleIds" resultType="map">
        SELECT [ID] AS id
        FROM {{schema}}.[KEYCLOAK_ROLE]
        WHERE [CLIENT_ROLE] = 0
          AND [REALM_ID] = #{realm}
    </select>
</mapper>
```

FILE: GetRealmRoleIdsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdsMapper {

    List<Map<String, Object>> getRealmRoleIds(@Param("realm") String realm);
}
```

FILE: GetRealmRoleByNameMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRoleByNameMapper">
    <select id="getRealmRoleByName" resultType="Shop.RoleEntity">
        SELECT
            [ID] AS id,
            [NAME] AS name,
            [DESCRIPTION] AS description,
            [REALM_ID] AS realmId,
            [CLIENT_ROLE] AS clientRole,
            [CLIENT] AS clientId,
            [CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
        FROM {{schema}}.[KEYCLOAK_ROLE]
        WHERE [CLIENT_ROLE] = 0
          AND [NAME] = #{name}
          AND [REALM_ID] = #{realm}
    </select>
</mapper>
```

FILE: GetRealmRoleByNameMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleByNameMapper {

    List<RoleEntity> getRealmRoleByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: GetRealmRoleIdByNameMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRoleIdByNameMapper">
    <select id="getRealmRoleIdByName" resultType="map">
        SELECT [ID] AS id
        FROM {{schema}}.[KEYCLOAK_ROLE]
        WHERE [CLIENT_ROLE] = 0
          AND [NAME] = #{name}
          AND [REALM_ID] = #{realm}
    </select>
</mapper>
```

FILE: GetRealmRoleIdByNameMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleIdByNameMapper {

    List<Map<String, Object>> getRealmRoleIdByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: SearchForRealmRolesMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.SearchForRealmRolesMapper">
    <select id="searchForRealmRoles" resultType="Shop.RoleEntity">
        SELECT
            [ID] AS id,
            [NAME] AS name,
            [DESCRIPTION] AS description,
            [REALM_ID] AS realmId,
            [CLIENT_ROLE] AS clientRole,
            [CLIENT] AS clientId,
            [CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
        FROM {{schema}}.[KEYCLOAK_ROLE]
        WHERE [CLIENT_ROLE] = 0
          AND [REALM_ID] = #{realm}
          AND ( LOWER([NAME]) LIKE #{search} OR LOWER([DESCRIPTION]) LIKE #{search} )
        ORDER BY [NAME]
    </select>
</mapper>
```

FILE: SearchForRealmRolesMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface SearchForRealmRolesMapper {

    List<RoleEntity> searchForRealmRoles(@Param("realm") String realm, @Param("search") String search);
}
```

FILE: GetRoleIdsFromIdListMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleIdsFromIdListMapper">
    <select id="getRoleIdsFromIdList" resultType="map">
        SELECT [ID] AS id
        FROM {{schema}}.[KEYCLOAK_ROLE]
        WHERE [REALM_ID] = #{realm}
          AND [ID] IN
        <foreach collection="ids" item="id" open="(" separator="," close=")">
            #{id}
        </foreach>
        ORDER BY [NAME] ASC
    </select>
</mapper>
```

FILE: GetRoleIdsFromIdListMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsFromIdListMapper {

    List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") List<String> ids);
}
```

FILE: GetRoleIdsByNameContainingFromIdListMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleIdsByNameContainingFromIdListMapper">
    <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
        SELECT [ID] AS id
        FROM {{schema}}.[KEYCLOAK_ROLE]
        WHERE [REALM_ID] = #{realm}
          AND LOWER([NAME]) LIKE LOWER(CONCAT('%', #{search}, '%'))
          AND [ID] IN
        <foreach collection="ids" item="id" open="(" separator="," close=")">
            #{id}
        </foreach>
        ORDER BY [NAME] ASC
    </select>
</mapper>
```

FILE: GetRoleIdsByNameContainingFromIdListMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsByNameContainingFromIdListMapper {

    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") List<String> ids);
}
```

FILE: GetChildRolesMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildRolesMapper">
    <select id="getChildRoles" resultType="Shop.RoleEntity">
        SELECT
            r.[ID] AS id,
            r.[NAME] AS name,
            r.[DESCRIPTION] AS description,
            r.[REALM_ID] AS realmId,
            r.[CLIENT_ROLE] AS clientRole,
            r.[CLIENT] AS clientId,
            r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
        FROM {{schema}}.[KEYCLOAK_ROLE] r
        INNER JOIN {{schema}}.[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
        WHERE c.[COMPOSITE] = #{parentRoleId}
    </select>
</mapper>
```

FILE: GetChildRolesMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetChildRolesMapper {

    List<RoleEntity> getChildRoles(@Param("parentRoleId") String parentRoleId);
}
```

FILE: GetChildRolesFromParentIdsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildRolesFromParentIdsMapper">
    <select id="getChildRolesFromParentIds" resultType="Shop.RoleEntity">
        SELECT DISTINCT
            r.[ID] AS id,
            r.[NAME] AS name,
            r.[DESCRIPTION] AS description,
            r.[REALM_ID] AS realmId,
            r.[CLIENT_ROLE] AS clientRole,
            r.[CLIENT] AS clientId,
            r.[CLIENT_REALM_CONSTRAINT] AS clientRealmConstraint
        FROM {{schema}}.[KEYCLOAK_ROLE] r
        INNER JOIN {{schema}}.[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
        WHERE c.[COMPOSITE] IN
        <foreach collection="parentRoleIds" item="parentRoleId" open="(" separator="," close=")">
            #{parentRoleId}
        </foreach>
    </select>
</mapper>
```

FILE: GetChildRolesFromParentIdsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetChildRolesFromParentIdsMapper {

    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") List<String> parentRoleIds);
}
```

FILE: UserConsentByUserAndClientMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentByUserAndClientMapper">
    <select id="userConsentByUserAndClient" resultType="Shop.UserConsentEntity">
        SELECT
            [ID] AS id,
            [USER_ID] AS userId,
            [CLIENT_ID] AS clientId,
            [CLIENT_STORAGE_PROVIDER] AS clientStorageProvider,
            [EXTERNAL_CLIENT_ID] AS externalClientId,
            [CREATED_DATE] AS createdDate,
            [LAST_UPDATED_DATE] AS lastUpdatedDate
        FROM {{schema}}.[USER_CONSENT]
        WHERE [USER_ID] = #{userId}
          AND [CLIENT_ID] = #{clientId}
    </select>
</mapper>
```

FILE: UserConsentByUserAndClientMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndClientMapper {

    List<UserConsentEntity> userConsentByUserAndClient(@Param("userId") String userId, @Param("clientId") String clientId);
}
```

FILE: UserConsentByUserAndExternalClientMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentByUserAndExternalClientMapper">
    <select id="userConsentByUserAndExternalClient" resultType="Shop.UserConsentEntity">
        SELECT
            [ID] AS id,
            [USER_ID] AS userId,
            [CLIENT_ID] AS clientId,
            [CLIENT_STORAGE_PROVIDER] AS clientStorageProvider,
            [EXTERNAL_CLIENT_ID] AS externalClientId,
            [CREATED_DATE] AS createdDate,
            [LAST_UPDATED_DATE] AS lastUpdatedDate
        FROM {{schema}}.[USER_CONSENT]
        WHERE [USER_ID] = #{userId}
          AND [CLIENT_STORAGE_PROVIDER] = #{clientStorageProvider}
          AND [EXTERNAL_CLIENT_ID] = #{externalClientId}
    </select>
</mapper>
```

FILE: UserConsentByUserAndExternalClientMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndExternalClientMapper {

    List<UserConsentEntity> userConsentByUserAndExternalClient(@Param("userId") String userId, @Param("clientStorageProvider") String clientStorageProvider, @Param("externalClientId") String externalClientId);
}
```

FILE: UserConsentsByUserMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentsByUserMapper">
    <select id="userConsentsByUser" resultType="Shop.UserConsentEntity">
        SELECT
            [ID] AS id,
            [USER_ID] AS userId,
            [CLIENT_ID] AS clientId,
            [CLIENT_STORAGE_PROVIDER] AS clientStorageProvider,
            [EXTERNAL_CLIENT_ID] AS externalClientId,
            [CREATED_DATE] AS createdDate,
            [LAST_UPDATED_DATE] AS lastUpdatedDate
        FROM {{schema}}.[USER_CONSENT]
        WHERE [USER_ID] = #{userId}
    </select>
</mapper>
```

FILE: UserConsentsByUserMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentsByUserMapper {

    List<UserConsentEntity> userConsentsByUser(@Param("userId") String userId);
}
```

FILE: GetRealmUserByUsernameMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByUsernameMapper">
    <select id="getRealmUserByUsername" resultType="Shop.UserEntity">
        SELECT
            [ID] AS id,
            [USERNAME] AS username,
            [FIRST_NAME] AS firstName,
            [CREATED_TIMESTAMP] AS createdTimestamp,
            [LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
            [LAST_NAME] AS lastName,
            [EMAIL] AS email,
            [ENABLED] AS enabled,
            [EMAIL_VERIFIED] AS emailVerified,
            [EMAIL_CONSTRAINT] AS emailConstraint,
            [REALM_ID] AS realmId,
            [FEDERATION_LINK] AS federationLink,
            [SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink,
            [NOT_BEFORE] AS notBefore
        FROM {{schema}}.[USER_ENTITY]
        WHERE [USERNAME] = #{username}
          AND [REALM_ID] = #{realmId}
    </select>
</mapper>
```

FILE: GetRealmUserByUsernameMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByUsernameMapper {

    List<UserEntity> getRealmUserByUsername(@Param("username") String username, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByEmailMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByEmailMapper">
    <select id="getRealmUserByEmail" resultType="Shop.UserEntity">
        SELECT
            [ID] AS id,
            [USERNAME] AS username,
            [FIRST_NAME] AS firstName,
            [CREATED_TIMESTAMP] AS createdTimestamp,
            [LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
            [LAST_NAME] AS lastName,
            [EMAIL] AS email,
            [ENABLED] AS enabled,
            [EMAIL_VERIFIED] AS emailVerified,
            [EMAIL_CONSTRAINT] AS emailConstraint,
            [REALM_ID] AS realmId,
            [FEDERATION_LINK] AS federationLink,
            [SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink,
            [NOT_BEFORE] AS notBefore
        FROM {{schema}}.[USER_ENTITY]
        WHERE [EMAIL] = #{email}
          AND [REALM_ID] = #{realmId}
    </select>
</mapper>
```

FILE: GetRealmUserByEmailMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByEmailMapper {

    List<UserEntity> getRealmUserByEmail(@Param("email") String email, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByLastNameMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByLastNameMapper">
    <select id="getRealmUserByLastName" resultType="Shop.UserEntity">
        SELECT
            [ID] AS id,
            [USERNAME] AS username,
            [FIRST_NAME] AS firstName,
            [CREATED_TIMESTAMP] AS createdTimestamp,
            [LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
            [LAST_NAME] AS lastName,
            [EMAIL] AS email,
            [ENABLED] AS enabled,
            [EMAIL_VERIFIED] AS emailVerified,
            [EMAIL_CONSTRAINT] AS emailConstraint,
            [REALM_ID] AS realmId,
            [FEDERATION_LINK] AS federationLink,
            [SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink,
            [NOT_BEFORE] AS notBefore
        FROM {{schema}}.[USER_ENTITY]
        WHERE [LAST_NAME] = #{lastName}
          AND [REALM_ID] = #{realmId}
    </select>
</mapper>
```

FILE: GetRealmUserByLastNameMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByLastNameMapper {

    List<UserEntity> getRealmUserByLastName(@Param("lastName") String lastName, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByFirstLastNameMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByFirstLastNameMapper">
    <select id="getRealmUserByFirstLastName" resultType="Shop.UserEntity">
        SELECT
            [ID] AS id,
            [USERNAME] AS username,
            [FIRST_NAME] AS firstName,
            [CREATED_TIMESTAMP] AS createdTimestamp,
            [LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
            [LAST_NAME] AS lastName,
            [EMAIL] AS email,
            [ENABLED] AS enabled,
            [EMAIL_VERIFIED] AS emailVerified,
            [EMAIL_CONSTRAINT] AS emailConstraint,
            [REALM_ID] AS realmId,
            [FEDERATION_LINK] AS federationLink,
            [SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink,
            [NOT_BEFORE] AS notBefore
        FROM {{schema}}.[USER_ENTITY]
        WHERE [FIRST_NAME] = #{first}
          AND [LAST_NAME] = #{last}
          AND [REALM_ID] = #{realmId}
    </select>
</mapper>
```

FILE: GetRealmUserByFirstLastNameMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByFirstLastNameMapper {

    List<UserEntity> getRealmUserByFirstLastName(@Param("first") String first, @Param("last") String last, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByServiceAccountMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByServiceAccountMapper">
    <select id="getRealmUserByServiceAccount" resultType="Shop.UserEntity">
        SELECT
            [ID] AS id,
            [USERNAME] AS username,
            [FIRST_NAME] AS firstName,
            [CREATED_TIMESTAMP] AS createdTimestamp,
            [LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
            [LAST_NAME] AS lastName,
            [EMAIL] AS email,
            [ENABLED] AS enabled,
            [EMAIL_VERIFIED] AS emailVerified,
            [EMAIL_CONSTRAINT] AS emailConstraint,
            [REALM_ID] AS realmId,
            [FEDERATION_LINK] AS federationLink,
            [SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink,
            [NOT_BEFORE] AS notBefore
        FROM {{schema}}.[USER_ENTITY]
        WHERE [SERVICE_ACCOUNT_CLIENT_LINK] = #{clientInternalId}
          AND [REALM_ID] = #{realmId}
    </select>
</mapper>
```

FILE: GetRealmUserByServiceAccountMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByServiceAccountMapper {

    List<UserEntity> getRealmUserByServiceAccount(@Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```

FILE: GetRealmUsersByAttributeNameAndValueMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUsersByAttributeNameAndValueMapper">
    <select id="getRealmUsersByAttributeNameAndValue" resultType="Shop.UserEntity">
        SELECT
            u.[ID] AS id,
            u.[USERNAME] AS username,
            u.[FIRST_NAME] AS firstName,
            u.[CREATED_TIMESTAMP] AS createdTimestamp,
            u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
            u.[LAST_NAME] AS lastName,
            u.[EMAIL] AS email,
            u.[ENABLED] AS enabled,
            u.[EMAIL_VERIFIED] AS emailVerified,
            u.[EMAIL_CONSTRAINT] AS emailConstraint,
            u.[REALM_ID] AS realmId,
            u.[FEDERATION_LINK] AS federationLink,
            u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink,
            u.[NOT_BEFORE] AS notBefore
        FROM {{schema}}.[USER_ENTITY] u
        INNER JOIN {{schema}}.[USER_ATTRIBUTE] attr ON attr.[USER_ID] = u.[ID]
        WHERE u.[REALM_ID] = #{realmId}
          AND attr.[NAME] = #{name}
          AND attr.[VALUE] = #{value}
    </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndValueMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndValueMapper {

    List<UserEntity> getRealmUsersByAttributeNameAndValue(@Param("realmId") String realmId, @Param("name") String name, @Param("value") String value);
}
```

FILE: GetRealmUsersByAttributeNameAndLongValueMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUsersByAttributeNameAndLongValueMapper">
    <select id="getRealmUsersByAttributeNameAndLongValue" resultType="Shop.UserEntity">
        SELECT
            u.[ID] AS id,
            u.[USERNAME] AS username,
            u.[FIRST_NAME] AS firstName,
            u.[CREATED_TIMESTAMP] AS createdTimestamp,
            u.[LAST_MODIFIED_TIMESTAMP] AS lastModifiedTimestamp,
            u.[LAST_NAME] AS lastName,
            u.[EMAIL] AS email,
            u.[ENABLED] AS enabled,
            u.[EMAIL_VERIFIED] AS emailVerified,
            u.[EMAIL_CONSTRAINT] AS emailConstraint,
            u.[REALM_ID] AS realmId,
            u.[FEDERATION_LINK] AS federationLink,
            u.[SERVICE_ACCOUNT_CLIENT_LINK] AS serviceAccountClientLink,
            u.[NOT_BEFORE] AS notBefore
        FROM {{schema}}.[USER_ENTITY] u
        INNER JOIN {{schema}}.[USER_ATTRIBUTE] attr ON attr.[USER_ID] = u.[ID]
        WHERE u.[REALM_ID] = #{realmId}
          AND attr.[NAME] = #{name}
          AND attr.[LONG_VALUE_HASH] = #{longValueHash}
    </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndLongValueMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndLongValueMapper {

    List<UserEntity> getRealmUsersByAttributeNameAndLongValue(@Param("realmId") String realmId, @Param("name") String name, @Param("longValueHash") byte[] longValueHash);
}
```

FILE: UserMemberOfMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserMemberOfMapper">
    <select id="userMemberOf" resultType="Shop.UserGroupMembershipEntity">
        SELECT
            [USER_ID] AS userId,
            [GROUP_ID] AS groupId,
            [MEMBERSHIP_TYPE] AS membershipType
        FROM {{schema}}.[USER_GROUP_MEMBERSHIP]
        WHERE [USER_ID] = #{userId}
          AND [GROUP_ID] = #{groupId}
    </select>
</mapper>
```

FILE: UserMemberOfMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserMemberOfMapper {

    List<UserGroupMembershipEntity> userMemberOf(@Param("userId") String userId, @Param("groupId") String groupId);
}
```

FILE: UserGroupMembershipMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembershipMapper">
    <select id="userGroupMembership" resultType="Shop.UserGroupMembershipEntity">
        SELECT
            [USER_ID] AS userId,
            [GROUP_ID] AS groupId,
            [MEMBERSHIP_TYPE] AS membershipType
        FROM {{schema}}.[USER_GROUP_MEMBERSHIP]
        WHERE [USER_ID] = #{userId}
    </select>
</mapper>
```

FILE: UserGroupMembershipMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipMapper {

    List<UserGroupMembershipEntity> userGroupMembership(@Param("userId") String userId);
}
```

FILE: UserCountInGroupsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserCountInGroupsMapper">
    <select id="userCountInGroups" resultType="map">
        SELECT COUNT(ugm.[USER_ID]) AS total
        FROM {{schema}}.[USER_GROUP_MEMBERSHIP] ugm
        INNER JOIN {{schema}}.[USER_ENTITY] u ON u.[ID] = ugm.[USER_ID]
        WHERE u.[REALM_ID] = #{realmId}
          AND ugm.[GROUP_ID] IN
        <foreach collection="groupIds" item="groupId" open="(" separator="," close=")">
            #{groupId}
        </foreach>
    </select>
</mapper>
```

FILE: UserCountInGroupsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface UserCountInGroupsMapper {

    List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") List<String> groupIds);
}
```

FILE: UserHasRoleMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserHasRoleMapper">
    <select id="userHasRole" resultType="Shop.UserRoleMappingEntity">
        SELECT
            [USER_ID] AS userId,
            [ROLE_ID] AS roleId
        FROM {{schema}}.[USER_ROLE_MAPPING]
        WHERE [USER_ID] = #{userId}
          AND [ROLE_ID] = #{roleId}
    </select>
</mapper>
```

FILE: UserHasRoleMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserHasRoleMapper {

    List<UserRoleMappingEntity> userHasRole(@Param("userId") String userId, @Param("roleId") String roleId);
}
```

FILE: UserRoleMappingsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingsMapper">
    <select id="userRoleMappings" resultType="Shop.UserRoleMappingEntity">
        SELECT
            [USER_ID] AS userId,
            [ROLE_ID] AS roleId
        FROM {{schema}}.[USER_ROLE_MAPPING]
        WHERE [USER_ID] = #{userId}
    </select>
</mapper>
```

FILE: UserRoleMappingsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingsMapper {

    List<UserRoleMappingEntity> userRoleMappings(@Param("userId") String userId);
}
```

FILE: UserRoleMappingIdsMapper.xml | XML

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingIdsMapper">
    <select id="userRoleMappingIds" resultType="map">
        SELECT [ROLE_ID] AS roleId
        FROM {{schema}}.[USER_ROLE_MAPPING]
        WHERE [USER_ID] = #{userId}
    </select>
</mapper>
```

FILE: UserRoleMappingIdsMapper.java | JavaQuery

```java
package Shop;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingIdsMapper {

    List<Map<String, Object>> userRoleMappingIds(@Param("userId") String userId);
}
```

REPORT:

```json
{
  "model": "Qwen3.8-Max",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "All domain classes are written in package Shop, as the form of the answer requires, although the input namespace is org.keycloak.models.jpa.entities.",
    "One mapper document and one mapper interface are produced per named query, because a MyBatis namespace (and a statement id inside it) must be unique across all parsed documents; the mapper name is the query name with a leading capital plus 'Mapper' (e.g. getClientById -> Shop.GetClientByIdMapper), so every namespace and every statement id is distinct. The statement id and every parameter name are the names the input gives.",
    "Every named query of every input entity is translated; 47 queries in total.",
    "Because mapUnderscoreToCamelCase is false, each selected column is aliased to its camelCase property name (e.g. [NODE_REREG_TIMEOUT] AS nodeReRegistrationTimeout) so that automatic mapping fills the domain class.",
    "Entity properties that map a single column are kept with their input names. @ManyToOne associations are represented by a private String field holding the foreign-key column, since a resultType mapping cannot build the associated entity: client->clientId, clientScope->scopeId, role->roleId, group->groupId, user->userId, userConsent->userConsentId, parentRole->composite, childRole->childRole, client->clientId and clientScope->clientScopeId in ProtocolMapperEntity.",
    "In FederatedIdentityEntity the association 'user' would give the field name userId, which is already taken by the property mapped to FEDERATED_USER_ID; the foreign key of USER_ID is therefore the field userEntityId.",
    "Collection-valued properties (@ElementCollection webOrigins, redirectUris, scopeMappingIds and the @OneToMany attributes, protocolMappers, requiredActions, credentials, federatedIdentities, grantedClientScopes) are not columns and are not fields of the domain classes.",
    "The nested @IdClass 'Key' inner classes, the static constants (ID_MAX_LENGTH, TOP_PARENT_ID, NOT_AVAILABLE_PARAM), equals/hashCode, @PrePersist/@PreUpdate callbacks and the @Version semantics are not part of a plain MyBatis row type and are omitted; VERSION and the rest are ordinary fields.",
    "Accessors with behaviour in the input are reduced to plain getters and setters: UserAttributeEntity.getValue()/setValue() (no longValue/hash logic), UserConsentClientScopeEntity.getParameter()/setParameter() (no Optional, no '#N A#' substitution), UserGroupMembershipEntity.getMembershipType()/setMembershipType() (plain String instead of the MembershipType enum, which is outside the class path).",
    "SQL Server 'bit' columns are mapped to boolean fields and compared with 1/0 for constant true/false; 'binary(64)' and 'varbinary(16)' columns are mapped to byte[].",
    "Queries whose HQL selects a scalar (ids, roleId, count) are projections: resultType=\"map\" and List<Map<String, Object>>; the single column is aliased (id, clientScopeId, roleId, total).",
    "HQL collection parameters ('in :ids', ':parentIds', ':parentRoleIds', ':groupIds') are rendered with <foreach> over the parameter of that name, with item variables id, parentId, parentRoleId and groupId; every other parameter is written as #{name} exactly as named in the HQL.",
    "EXISTS subqueries are kept as EXISTS subqueries; implicit joins through to-one associations (cred.user = u, m.user.realmId) are written as explicit INNER JOINs on the foreign key, which cannot change the row set because the foreign keys are NOT NULL.",
    "No DISTINCT was added where the HQL had none (getChildRoles keeps the possible duplicates of the join, getChildRolesFromParentIds keeps DISTINCT), and no ORDER BY was added where the HQL had none.",
    "searchForClientRoles and searchForRealmRoles keep 'LIKE #{search}' because the caller of the original query supplies the wildcards in the parameter; getRoleIdsByNameContainingFromIdList uses LOWER(CONCAT('%', #{search}, '%')) as the HQL concat does.",
    "Table names are bracketed and prefixed with {{schema}} everywhere; nothing is created, altered or dropped."
  ]
}
```