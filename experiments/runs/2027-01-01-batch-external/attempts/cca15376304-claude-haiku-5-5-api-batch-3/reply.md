FILE: ClientAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

public class ClientAttributeEntity {

    private ClientEntity client;
    private String name;
    private String value;

    public ClientEntity getClient() { return client; }
    public void setClient(ClientEntity client) { this.client = client; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public static class Key implements Serializable {

        private ClientEntity client;
        private String name;

        public Key() { }

        public Key(ClientEntity client, String name) {
            this.client = client;
            this.name = name;
        }

        public ClientEntity getClient() { return client; }
        public void setClient(ClientEntity client) { this.client = client; }

        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
    }
}
```

FILE: ClientEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.Set;

public class ClientEntity {

    public static final int ID_MAX_LENGTH = 36;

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
    private Set<String> webOrigins;
    private Set<String> redirectUris;
    private Collection<ClientAttributeEntity> attributes;
    private Collection<ProtocolMapperEntity> protocolMappers;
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
    private Set<String> scopeMappingIds;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }

    public boolean isEnabled() { return enabled; }
    public void setEnabled(boolean enabled) { this.enabled = enabled; }

    public boolean isAlwaysDisplayInConsole() { return alwaysDisplayInConsole; }
    public void setAlwaysDisplayInConsole(boolean alwaysDisplayInConsole) { this.alwaysDisplayInConsole = alwaysDisplayInConsole; }

    public String getSecret() { return secret; }
    public void setSecret(String secret) { this.secret = secret; }

    public String getRegistrationToken() { return registrationToken; }
    public void setRegistrationToken(String registrationToken) { this.registrationToken = registrationToken; }

    public String getClientAuthenticatorType() { return clientAuthenticatorType; }
    public void setClientAuthenticatorType(String clientAuthenticatorType) { this.clientAuthenticatorType = clientAuthenticatorType; }

    public int getNotBefore() { return notBefore; }
    public void setNotBefore(int notBefore) { this.notBefore = notBefore; }

    public boolean isPublicClient() { return publicClient; }
    public void setPublicClient(boolean publicClient) { this.publicClient = publicClient; }

    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }

    public boolean isFrontchannelLogout() { return frontchannelLogout; }
    public void setFrontchannelLogout(boolean frontchannelLogout) { this.frontchannelLogout = frontchannelLogout; }

    public boolean isFullScopeAllowed() { return fullScopeAllowed; }
    public void setFullScopeAllowed(boolean fullScopeAllowed) { this.fullScopeAllowed = fullScopeAllowed; }

    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }

    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }

    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }

    public Set<String> getWebOrigins() { return webOrigins; }
    public void setWebOrigins(Set<String> webOrigins) { this.webOrigins = webOrigins; }

    public Set<String> getRedirectUris() { return redirectUris; }
    public void setRedirectUris(Set<String> redirectUris) { this.redirectUris = redirectUris; }

    public Collection<ClientAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<ClientAttributeEntity> attributes) { this.attributes = attributes; }

    public Collection<ProtocolMapperEntity> getProtocolMappers() { return protocolMappers; }
    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) { this.protocolMappers = protocolMappers; }

    public boolean isSurrogateAuthRequired() { return surrogateAuthRequired; }
    public void setSurrogateAuthRequired(boolean surrogateAuthRequired) { this.surrogateAuthRequired = surrogateAuthRequired; }

    public String getRootUrl() { return rootUrl; }
    public void setRootUrl(String rootUrl) { this.rootUrl = rootUrl; }

    public String getBaseUrl() { return baseUrl; }
    public void setBaseUrl(String baseUrl) { this.baseUrl = baseUrl; }

    public String getManagementUrl() { return managementUrl; }
    public void setManagementUrl(String managementUrl) { this.managementUrl = managementUrl; }

    public boolean isBearerOnly() { return bearerOnly; }
    public void setBearerOnly(boolean bearerOnly) { this.bearerOnly = bearerOnly; }

    public boolean isConsentRequired() { return consentRequired; }
    public void setConsentRequired(boolean consentRequired) { this.consentRequired = consentRequired; }

    public boolean isStandardFlowEnabled() { return standardFlowEnabled; }
    public void setStandardFlowEnabled(boolean standardFlowEnabled) { this.standardFlowEnabled = standardFlowEnabled; }

    public boolean isImplicitFlowEnabled() { return implicitFlowEnabled; }
    public void setImplicitFlowEnabled(boolean implicitFlowEnabled) { this.implicitFlowEnabled = implicitFlowEnabled; }

    public boolean isDirectAccessGrantsEnabled() { return directAccessGrantsEnabled; }
    public void setDirectAccessGrantsEnabled(boolean directAccessGrantsEnabled) { this.directAccessGrantsEnabled = directAccessGrantsEnabled; }

    public boolean isServiceAccountsEnabled() { return serviceAccountsEnabled; }
    public void setServiceAccountsEnabled(boolean serviceAccountsEnabled) { this.serviceAccountsEnabled = serviceAccountsEnabled; }

    public int getNodeReRegistrationTimeout() { return nodeReRegistrationTimeout; }
    public void setNodeReRegistrationTimeout(int nodeReRegistrationTimeout) { this.nodeReRegistrationTimeout = nodeReRegistrationTimeout; }

    public Set<String> getScopeMappingIds() { return scopeMappingIds; }
    public void setScopeMappingIds(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }
    public void setScopeMapping(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }
}
```

FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

public class ClientScopeAttributeEntity {

    private ClientScopeEntity clientScope;
    private String name;
    private String value;

    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public static class Key implements Serializable {

        private ClientScopeEntity clientScope;
        private String name;

        public Key() { }

        public Key(ClientScopeEntity clientScope, String name) {
            this.clientScope = clientScope;
            this.name = name;
        }

        public ClientScopeEntity getClientScope() { return clientScope; }
        public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }

        public String getName() { return name; }
        public void setName(String name) { this.name = name; }
    }
}
```

FILE: ClientScopeClientMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

public class ClientScopeClientMappingEntity {

    private String clientScopeId;
    private String clientId;
    private boolean defaultScope;

    public String getClientScopeId() { return clientScopeId; }
    public void setClientScopeId(String clientScopeId) { this.clientScopeId = clientScopeId; }

    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }

    public boolean isDefaultScope() { return defaultScope; }
    public void setDefaultScope(boolean defaultScope) { this.defaultScope = defaultScope; }

    public static class Key implements Serializable {

        private String clientScopeId;
        private String clientId;

        public Key() { }

        public Key(String clientScopeId, String clientId) {
            this.clientScopeId = clientScopeId;
            this.clientId = clientId;
        }

        public String getClientScopeId() { return clientScopeId; }
        public void setClientScopeId(String clientScopeId) { this.clientScopeId = clientScopeId; }

        public String getClientId() { return clientId; }
        public void setClientId(String clientId) { this.clientId = clientId; }
    }
}
```

FILE: ClientScopeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.Set;

public class ClientScopeEntity {

    private String id;
    private String name;
    private String description;
    private Collection<ProtocolMapperEntity> protocolMappers;
    private String realmId;
    private String protocol;
    private Collection<ClientScopeAttributeEntity> attributes;
    private Set<String> scopeMappingIds;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public Collection<ProtocolMapperEntity> getProtocolMappers() { return protocolMappers; }
    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) { this.protocolMappers = protocolMappers; }

    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }

    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }

    public Collection<ClientScopeAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<ClientScopeAttributeEntity> attributes) { this.attributes = attributes; }

    public Set<String> getScopeMappingIds() { return scopeMappingIds; }
    public void setScopeMappingIds(Set<String> scopeMappingIds) { this.scopeMappingIds = scopeMappingIds; }
}
```

FILE: ClientScopeRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

public class ClientScopeRoleMappingEntity {

    private ClientScopeEntity clientScope;
    private RoleEntity role;

    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }

    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }

    public static class Key implements Serializable {

        private ClientScopeEntity clientScope;
        private RoleEntity role;

        public Key() { }

        public Key(ClientScopeEntity clientScope, RoleEntity role) {
            this.clientScope = clientScope;
            this.role = role;
        }

        public ClientScopeEntity getClientScope() { return clientScope; }
        public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }

        public RoleEntity getRole() { return role; }
        public void setRole(RoleEntity role) { this.role = role; }
    }
}
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

public class CompositeRoleEntity {

    private RoleEntity parentRole;
    private RoleEntity childRole;

    public CompositeRoleEntity() {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole) {
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

    public RoleEntity getParentRole() { return parentRole; }
    public void setParentRole(RoleEntity parentRole) { this.parentRole = parentRole; }

    public RoleEntity getChildRole() { return childRole; }
    public void setChildRole(RoleEntity childRole) { this.childRole = childRole; }

    public static class Key implements Serializable {

        private RoleEntity childRole;
        private RoleEntity parentRole;

        public Key() { }

        public Key(RoleEntity parentRole, RoleEntity childRole) {
            this.childRole = childRole;
            this.parentRole = parentRole;
        }

        public RoleEntity getChildRole() { return childRole; }
        public void setChildRole(RoleEntity childRole) { this.childRole = childRole; }

        public RoleEntity getParentRole() { return parentRole; }
        public void setParentRole(RoleEntity parentRole) { this.parentRole = parentRole; }
    }
}
```

FILE: CredentialEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class CredentialEntity {

    private String id;
    private String type;
    private String userLabel;
    private Long createdDate;
    private UserEntity user;
    private String secretData;
    private String credentialData;
    private int priority;
    private byte[] salt;
    private int version;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public String getType() { return type; }
    public void setType(String type) { this.type = type; }

    public String getUserLabel() { return userLabel; }
    public void setUserLabel(String userLabel) { this.userLabel = userLabel; }

    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    public String getSecretData() { return secretData; }
    public void setSecretData(String secretData) { this.secretData = secretData; }

    public String getCredentialData() { return credentialData; }
    public void setCredentialData(String credentialData) { this.credentialData = credentialData; }

    public int getPriority() { return priority; }
    public void setPriority(int priority) { this.priority = priority; }

    public byte[] getSalt() { return salt; }
    public void setSalt(byte[] salt) { this.salt = salt; }

    public int getVersion() { return version; }
    public void setVersion(int version) { this.version = version; }
}
```

FILE: FederatedIdentityEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

public class FederatedIdentityEntity {

    private UserEntity user;
    private String realmId;
    private String identityProvider;
    private String userId;
    private String userName;
    private String token;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }

    public String getIdentityProvider() { return identityProvider; }
    public void setIdentityProvider(String identityProvider) { this.identityProvider = identityProvider; }

    public String getUserId() { return userId; }
    public void setUserId(String userId) { this.userId = userId; }

    public String getUserName() { return userName; }
    public void setUserName(String userName) { this.userName = userName; }

    public String getToken() { return token; }
    public void setToken(String token) { this.token = token; }

    public static class Key implements Serializable {

        private UserEntity user;
        private String identityProvider;

        public Key() { }

        public Key(UserEntity user, String identityProvider) {
            this.user = user;
            this.identityProvider = identityProvider;
        }

        public UserEntity getUser() { return user; }
        public void setUser(UserEntity user) { this.user = user; }

        public String getIdentityProvider() { return identityProvider; }
        public void setIdentityProvider(String identityProvider) { this.identityProvider = identityProvider; }
    }
}
```

FILE: GroupAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class GroupAttributeEntity {

    private String id;
    private GroupEntity group;
    private String name;
    private String value;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }
}
```

FILE: GroupEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

public class GroupEntity {

    public static String TOP_PARENT_ID = " ";

    private String id;
    private String name;
    private String description;
    private String parentId;
    private String realm;
    private int type;
    private Long createdTimestamp;
    private Long lastModifiedTimestamp;
    private String organizationId;
    private Collection<GroupAttributeEntity> attributes;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public Collection<GroupAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<GroupAttributeEntity> attributes) { this.attributes = attributes; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public String getRealm() { return realm; }
    public void setRealm(String realm) { this.realm = realm; }

    public String getParentId() { return parentId; }
    public void setParentId(String parentId) { this.parentId = parentId; }

    public int getType() { return type; }
    public void setType(int type) { this.type = type; }

    public String getOrganizationId() { return organizationId; }
    public void setOrganizationId(String organizationId) { this.organizationId = organizationId; }

    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }

    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }
}
```

FILE: GroupRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

public class GroupRoleMappingEntity {

    private GroupEntity group;
    private String roleId;

    public GroupEntity getGroup() { return group; }
    public void setGroup(GroupEntity group) { this.group = group; }

    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }

    public static class Key implements Serializable {

        private GroupEntity group;
        private String roleId;

        public Key() { }

        public Key(GroupEntity group, String roleId) {
            this.group = group;
            this.roleId = roleId;
        }

        public GroupEntity getGroup() { return group; }
        public void setGroup(GroupEntity group) { this.group = group; }

        public String getRoleId() { return roleId; }
        public void setRoleId(String roleId) { this.roleId = roleId; }
    }
}
```

FILE: ProtocolMapperEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity {

    private String id;
    private String name;
    private String protocol;
    private String protocolMapper;
    private ClientEntity client;
    private ClientScopeEntity clientScope;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getProtocol() { return protocol; }
    public void setProtocol(String protocol) { this.protocol = protocol; }

    public String getProtocolMapper() { return protocolMapper; }
    public void setProtocolMapper(String protocolMapper) { this.protocolMapper = protocolMapper; }

    public ClientEntity getClient() { return client; }
    public void setClient(ClientEntity client) { this.client = client; }

    public ClientScopeEntity getClientScope() { return clientScope; }
    public void setClientScope(ClientScopeEntity clientScope) { this.clientScope = clientScope; }
}
```

FILE: RoleAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class RoleAttributeEntity {

    private String id;
    private RoleEntity role;
    private String name;
    private String value;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public RoleEntity getRole() { return role; }
    public void setRole(RoleEntity role) { this.role = role; }
}
```

FILE: RoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

public class RoleEntity {

    private String id;
    private String name;
    private String description;
    private String realmId;
    private boolean clientRole;
    private String clientId;
    private String clientRealmConstraint;
    private List<RoleAttributeEntity> attributes;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }

    public List<RoleAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(List<RoleAttributeEntity> attributes) { this.attributes = attributes; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getDescription() { return description; }
    public void setDescription(String description) { this.description = description; }

    public boolean isClientRole() { return clientRole; }
    public void setClientRole(boolean clientRole) { this.clientRole = clientRole; }

    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }

    public String getClientRealmConstraint() { return clientRealmConstraint; }
    public void setClientRealmConstraint(String clientRealmConstraint) { this.clientRealmConstraint = clientRealmConstraint; }
}
```

FILE: UserAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class UserAttributeEntity {

    private String id;
    private UserEntity user;
    private String name;
    private String value;
    private byte[] longValueHash;
    private byte[] longValueHashLowerCase;
    private String longValue;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public String getValue() { return value; }
    public void setValue(String value) { this.value = value; }

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    public byte[] getLongValueHash() { return longValueHash; }
    public void setLongValueHash(byte[] longValueHash) { this.longValueHash = longValueHash; }

    public byte[] getLongValueHashLowerCase() { return longValueHashLowerCase; }
    public void setLongValueHashLowerCase(byte[] longValueHashLowerCase) { this.longValueHashLowerCase = longValueHashLowerCase; }

    public String getLongValue() { return longValue; }
    public void setLongValue(String longValue) { this.longValue = longValue; }
}
```

FILE: UserConsentClientScopeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Optional;

public class UserConsentClientScopeEntity {

    public static String NOT_AVAILABLE_PARAM = "#N A#";

    private UserConsentEntity userConsent;
    private String scopeId;
    private String parameter;

    public UserConsentEntity getUserConsent() { return userConsent; }
    public void setUserConsent(UserConsentEntity userConsent) { this.userConsent = userConsent; }

    public String getScopeId() { return scopeId; }
    public void setScopeId(String scopeId) { this.scopeId = scopeId; }

    public Optional<String> getParameter() {
        return Optional.ofNullable(NOT_AVAILABLE_PARAM.equals(parameter) ? null : parameter);
    }

    public void setParameter(String parameter) {
        this.parameter = parameter == null ? NOT_AVAILABLE_PARAM : parameter;
    }

    public static class Key implements Serializable {

        private UserConsentEntity userConsent;
        private String scopeId;
        private String parameter;

        public Key() { }

        public Key(UserConsentEntity userConsent, String scopeId, String parameter) {
            this.userConsent = userConsent;
            this.scopeId = scopeId;
            this.parameter = parameter;
        }

        public UserConsentEntity getUserConsent() { return userConsent; }
        public void setUserConsent(UserConsentEntity userConsent) { this.userConsent = userConsent; }

        public String getScopeId() { return scopeId; }
        public void setScopeId(String scopeId) { this.scopeId = scopeId; }

        public String getParameter() { return parameter; }
        public void setParameter(String parameter) { this.parameter = parameter; }
    }
}
```

FILE: UserConsentEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

public class UserConsentEntity {

    private String id;
    private UserEntity user;
    private String clientId;
    private String clientStorageProvider;
    private String externalClientId;
    private Collection<UserConsentClientScopeEntity> grantedClientScopes;
    private Long createdDate;
    private Long lastUpdatedDate;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    public Collection<UserConsentClientScopeEntity> getGrantedClientScopes() { return grantedClientScopes; }
    public void setGrantedClientScopes(Collection<UserConsentClientScopeEntity> grantedClientScopes) { this.grantedClientScopes = grantedClientScopes; }

    public Long getCreatedDate() { return createdDate; }
    public void setCreatedDate(Long createdDate) { this.createdDate = createdDate; }

    public Long getLastUpdatedDate() { return lastUpdatedDate; }
    public void setLastUpdatedDate(Long lastUpdatedDate) { this.lastUpdatedDate = lastUpdatedDate; }

    public String getClientId() { return clientId; }
    public void setClientId(String clientId) { this.clientId = clientId; }

    public String getClientStorageProvider() { return clientStorageProvider; }
    public void setClientStorageProvider(String clientStorageProvider) { this.clientStorageProvider = clientStorageProvider; }

    public String getExternalClientId() { return externalClientId; }
    public void setExternalClientId(String externalClientId) { this.externalClientId = externalClientId; }
}
```

FILE: UserEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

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
    private Collection<UserAttributeEntity> attributes;
    private Collection<UserRequiredActionEntity> requiredActions;
    private Collection<CredentialEntity> credentials;
    private Collection<FederatedIdentityEntity> federatedIdentities;
    private String federationLink;
    private String serviceAccountClientLink;
    private int notBefore;

    public String getId() { return id; }
    public void setId(String id) { this.id = id; }

    public String getUsername() { return username; }
    public void setUsername(String username) { this.username = username; }

    public Long getCreatedTimestamp() { return createdTimestamp; }
    public void setCreatedTimestamp(Long createdTimestamp) { this.createdTimestamp = createdTimestamp; }

    public Long getLastModifiedTimestamp() { return lastModifiedTimestamp; }
    public void setLastModifiedTimestamp(Long lastModifiedTimestamp) { this.lastModifiedTimestamp = lastModifiedTimestamp; }

    public String getFirstName() { return firstName; }
    public void setFirstName(String firstName) { this.firstName = firstName; }

    public String getLastName() { return lastName; }
    public void setLastName(String lastName) { this.lastName = lastName; }

    public String getEmail() { return email; }
    public void setEmail(String email) { this.email = email; }

    public boolean isEnabled() { return enabled; }
    public void setEnabled(boolean enabled) { this.enabled = enabled; }

    public String getEmailConstraint() { return emailConstraint; }
    public void setEmailConstraint(String emailConstraint) { this.emailConstraint = emailConstraint; }

    public boolean isEmailVerified() { return emailVerified; }
    public void setEmailVerified(boolean emailVerified) { this.emailVerified = emailVerified; }

    public Collection<UserAttributeEntity> getAttributes() { return attributes; }
    public void setAttributes(Collection<UserAttributeEntity> attributes) { this.attributes = attributes; }

    public Collection<UserRequiredActionEntity> getRequiredActions() { return requiredActions; }
    public void setRequiredActions(Collection<UserRequiredActionEntity> requiredActions) { this.requiredActions = requiredActions; }

    public String getRealmId() { return realmId; }
    public void setRealmId(String realmId) { this.realmId = realmId; }

    public Collection<CredentialEntity> getCredentials() { return credentials; }
    public void setCredentials(Collection<CredentialEntity> credentials) { this.credentials = credentials; }

    public Collection<FederatedIdentityEntity> getFederatedIdentities() { return federatedIdentities; }
    public void setFederatedIdentities(Collection<FederatedIdentityEntity> federatedIdentities) { this.federatedIdentities = federatedIdentities; }

    public String getFederationLink() { return federationLink; }
    public void setFederationLink(String federationLink) { this.federationLink = federationLink; }

    public String getServiceAccountClientLink() { return serviceAccountClientLink; }
    public void setServiceAccountClientLink(String serviceAccountClientLink) { this.serviceAccountClientLink = serviceAccountClientLink; }

    public int getNotBefore() { return notBefore; }
    public void setNotBefore(int notBefore) { this.notBefore = notBefore; }
}
```

FILE: UserGroupMembershipEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

public class UserGroupMembershipEntity {

    private UserEntity user;
    private String groupId;
    private String membershipType;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    public String getGroupId() { return groupId; }
    public void setGroupId(String groupId) { this.groupId = groupId; }

    public String getMembershipType() { return membershipType; }
    public void setMembershipType(String membershipType) { this.membershipType = membershipType; }

    public static class Key implements Serializable {

        private UserEntity user;
        private String groupId;

        public Key() { }

        public Key(UserEntity user, String groupId) {
            this.user = user;
            this.groupId = groupId;
        }

        public UserEntity getUser() { return user; }
        public void setUser(UserEntity user) { this.user = user; }

        public String getGroupId() { return groupId; }
        public void setGroupId(String groupId) { this.groupId = groupId; }
    }
}
```

FILE: UserRequiredActionEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

public class UserRequiredActionEntity {

    private UserEntity user;
    private String action;

    public String getAction() { return action; }
    public void setAction(String action) { this.action = action; }

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    public static class Key implements Serializable {

        private UserEntity user;
        private String action;

        public Key() { }

        public Key(UserEntity user, String action) {
            this.user = user;
            this.action = action;
        }

        public UserEntity getUser() { return user; }
        public void setUser(UserEntity user) { this.user = user; }

        public String getAction() { return action; }
        public void setAction(String action) { this.action = action; }
    }
}
```

FILE: UserRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

public class UserRoleMappingEntity {

    private UserEntity user;
    private String roleId;

    public UserEntity getUser() { return user; }
    public void setUser(UserEntity user) { this.user = user; }

    public String getRoleId() { return roleId; }
    public void setRoleId(String roleId) { this.roleId = roleId; }

    public static class Key implements Serializable {

        private UserEntity user;
        private String roleId;

        public Key() { }

        public Key(UserEntity user, String roleId) {
            this.user = user;
            this.roleId = roleId;
        }

        public UserEntity getUser() { return user; }
        public void setUser(UserEntity user) { this.user = user; }

        public String getRoleId() { return roleId; }
        public void setRoleId(String roleId) { this.roleId = roleId; }
    }
}
```

FILE: ClientEntity_getClientById.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientEntity_getClientById">
  <select id="getClientById" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT ID AS id, NAME AS name, DESCRIPTION AS description, CLIENT_ID AS clientId, ENABLED AS enabled, ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole, SECRET AS secret, REGISTRATION_TOKEN AS registrationToken, CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, NOT_BEFORE AS notBefore, PUBLIC_CLIENT AS publicClient, PROTOCOL AS protocol, FRONTCHANNEL_LOGOUT AS frontchannelLogout, FULL_SCOPE_ALLOWED AS fullScopeAllowed, REALM_ID AS realmId, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, ROOT_URL AS rootUrl, BASE_URL AS baseUrl, MANAGEMENT_URL AS managementUrl, BEARER_ONLY AS bearerOnly, CONSENT_REQUIRED AS consentRequired, STANDARD_FLOW_ENABLED AS standardFlowEnabled, IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled, DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled, SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled, NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
    FROM [{{schema}}].[CLIENT]
    WHERE ID = #{id} AND REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: ClientEntity_getClientById.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface ClientEntity_getClientById {

    List<ClientEntity> getClientById(@Param("id") String id, @Param("realm") String realm);
}
```

FILE: ClientEntity_getAlwaysDisplayInConsoleClients.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientEntity_getAlwaysDisplayInConsoleClients">
  <select id="getAlwaysDisplayInConsoleClients" resultType="map">
    SELECT ID AS id
    FROM [{{schema}}].[CLIENT]
    WHERE ALWAYS_DISPLAY_IN_CONSOLE = 1 AND REALM_ID = #{realm}
    ORDER BY CLIENT_ID
  </select>
</mapper>
```

FILE: ClientEntity_getAlwaysDisplayInConsoleClients.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientEntity_getAlwaysDisplayInConsoleClients {

    List<Map<String, Object>> getAlwaysDisplayInConsoleClients(@Param("realm") String realm);
}
```

FILE: ClientEntity_findClientIdByClientId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientEntity_findClientIdByClientId">
  <select id="findClientIdByClientId" resultType="map">
    SELECT ID AS id
    FROM [{{schema}}].[CLIENT]
    WHERE CLIENT_ID = #{clientId} AND REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: ClientEntity_findClientIdByClientId.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientEntity_findClientIdByClientId {

    List<Map<String, Object>> findClientIdByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: ClientEntity_findClientByClientId.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientEntity_findClientByClientId">
  <select id="findClientByClientId" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT ID AS id, NAME AS name, DESCRIPTION AS description, CLIENT_ID AS clientId, ENABLED AS enabled, ALWAYS_DISPLAY_IN_CONSOLE AS alwaysDisplayInConsole, SECRET AS secret, REGISTRATION_TOKEN AS registrationToken, CLIENT_AUTHENTICATOR_TYPE AS clientAuthenticatorType, NOT_BEFORE AS notBefore, PUBLIC_CLIENT AS publicClient, PROTOCOL AS protocol, FRONTCHANNEL_LOGOUT AS frontchannelLogout, FULL_SCOPE_ALLOWED AS fullScopeAllowed, REALM_ID AS realmId, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, SURROGATE_AUTH_REQUIRED AS surrogateAuthRequired, ROOT_URL AS rootUrl, BASE_URL AS baseUrl, MANAGEMENT_URL AS managementUrl, BEARER_ONLY AS bearerOnly, CONSENT_REQUIRED AS consentRequired, STANDARD_FLOW_ENABLED AS standardFlowEnabled, IMPLICIT_FLOW_ENABLED AS implicitFlowEnabled, DIRECT_ACCESS_GRANTS_ENABLED AS directAccessGrantsEnabled, SERVICE_ACCOUNTS_ENABLED AS serviceAccountsEnabled, NODE_REREG_TIMEOUT AS nodeReRegistrationTimeout
    FROM [{{schema}}].[CLIENT]
    WHERE CLIENT_ID = #{clientId} AND REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: ClientEntity_findClientByClientId.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface ClientEntity_findClientByClientId {

    List<ClientEntity> findClientByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient">
  <select id="clientScopeClientMappingIdsByClient" resultType="map">
    SELECT SCOPE_ID AS clientScopeId
    FROM [{{schema}}].[CLIENT_SCOPE_CLIENT]
    WHERE CLIENT_ID = #{clientId} AND DEFAULT_SCOPE = #{defaultScope}
  </select>
</mapper>
```

FILE: ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingEntity_clientScopeClientMappingIdsByClient {

    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") boolean defaultScope);
}
```

FILE: ClientScopeEntity_getClientScopeIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeEntity_getClientScopeIds">
  <select id="getClientScopeIds" resultType="map">
    SELECT ID AS id
    FROM [{{schema}}].[CLIENT_SCOPE]
    WHERE REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: ClientScopeEntity_getClientScopeIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientScopeEntity_getClientScopeIds {

    List<Map<String, Object>> getClientScopeIds(@Param("realm") String realm);
}
```

FILE: ClientScopeEntity_getClientScopesByProtocol.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeEntity_getClientScopesByProtocol">
  <select id="getClientScopesByProtocol" resultType="org.keycloak.models.jpa.entities.ClientScopeEntity">
    SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId, PROTOCOL AS protocol
    FROM [{{schema}}].[CLIENT_SCOPE]
    WHERE REALM_ID = #{realm} AND PROTOCOL = #{protocol}
  </select>
</mapper>
```

FILE: ClientScopeEntity_getClientScopesByProtocol.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface ClientScopeEntity_getClientScopesByProtocol {

    List<ClientScopeEntity> getClientScopesByProtocol(@Param("realm") String realm, @Param("protocol") String protocol);
}
```

FILE: CredentialEntity_credentialByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.CredentialEntity_credentialByUser">
  <select id="credentialByUser" resultType="org.keycloak.models.jpa.entities.CredentialEntity">
    SELECT c.ID AS id, c.[TYPE] AS type, c.USER_LABEL AS userLabel, c.CREATED_DATE AS createdDate, c.SECRET_DATA AS secretData, c.CREDENTIAL_DATA AS credentialData, c.PRIORITY AS priority, c.SALT AS salt, c.VERSION AS version
    FROM [{{schema}}].[CREDENTIAL] c
    WHERE EXISTS (SELECT 1 FROM [{{schema}}].[USER_ENTITY] u WHERE c.USER_ID = u.ID AND u.ID = #{userId})
    ORDER BY c.PRIORITY
  </select>
</mapper>
```

FILE: CredentialEntity_credentialByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface CredentialEntity_credentialByUser {

    List<CredentialEntity> credentialByUser(@Param("userId") String userId);
}
```

FILE: FederatedIdentityEntity_findFederatedIdentityByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FederatedIdentityEntity_findFederatedIdentityByUser">
  <select id="findFederatedIdentityByUser" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT IDENTITY_PROVIDER AS identityProvider, REALM_ID AS realmId, FEDERATED_USER_ID AS userId, FEDERATED_USERNAME AS userName, TOKEN AS token
    FROM [{{schema}}].[FEDERATED_IDENTITY]
    WHERE USER_ID = #{userId}
  </select>
</mapper>
```

FILE: FederatedIdentityEntity_findFederatedIdentityByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FederatedIdentityEntity_findFederatedIdentityByUser {

    List<FederatedIdentityEntity> findFederatedIdentityByUser(@Param("userId") String userId);
}
```

FILE: FederatedIdentityEntity_findFederatedIdentityByUserAndProvider.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FederatedIdentityEntity_findFederatedIdentityByUserAndProvider">
  <select id="findFederatedIdentityByUserAndProvider" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT IDENTITY_PROVIDER AS identityProvider, REALM_ID AS realmId, FEDERATED_USER_ID AS userId, FEDERATED_USERNAME AS userName, TOKEN AS token
    FROM [{{schema}}].[FEDERATED_IDENTITY]
    WHERE USER_ID = #{userId} AND IDENTITY_PROVIDER = #{identityProvider}
  </select>
</mapper>
```

FILE: FederatedIdentityEntity_findFederatedIdentityByUserAndProvider.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FederatedIdentityEntity_findFederatedIdentityByUserAndProvider {

    List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(@Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```

FILE: FederatedIdentityEntity_findUserByFederatedIdentityAndRealm.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FederatedIdentityEntity_findUserByFederatedIdentityAndRealm">
  <select id="findUserByFederatedIdentityAndRealm" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE EXISTS (SELECT 1 FROM [{{schema}}].[FEDERATED_IDENTITY] link
                  WHERE link.USER_ID = u.ID
                    AND link.REALM_ID = #{realmId}
                    AND link.IDENTITY_PROVIDER = #{identityProvider}
                    AND link.FEDERATED_USER_ID = #{userId})
  </select>
</mapper>
```

FILE: FederatedIdentityEntity_findUserByFederatedIdentityAndRealm.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FederatedIdentityEntity_findUserByFederatedIdentityAndRealm {

    List<UserEntity> findUserByFederatedIdentityAndRealm(@Param("realmId") String realmId, @Param("identityProvider") String identityProvider, @Param("userId") String userId);
}
```

FILE: GroupAttributeEntity_getGroupAttributesByNameAndValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupAttributeEntity_getGroupAttributesByNameAndValue">
  <select id="getGroupAttributesByNameAndValue" resultType="org.keycloak.models.jpa.entities.GroupAttributeEntity">
    SELECT ID AS id, NAME AS name, [VALUE] AS value
    FROM [{{schema}}].[GROUP_ATTRIBUTE]
    WHERE NAME = #{name} AND [VALUE] = #{value}
  </select>
</mapper>
```

FILE: GroupAttributeEntity_getGroupAttributesByNameAndValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupAttributeEntity_getGroupAttributesByNameAndValue {

    List<GroupAttributeEntity> getGroupAttributesByNameAndValue(@Param("name") String name, @Param("value") String value);
}
```

FILE: GroupEntity_getGroupIdsByParent.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupEntity_getGroupIdsByParent">
  <select id="getGroupIdsByParent" resultType="map">
    SELECT ID AS id
    FROM [{{schema}}].[KEYCLOAK_GROUP]
    WHERE REALM_ID = #{realm} AND [TYPE] = 0 AND PARENT_GROUP = #{parent}
    ORDER BY NAME ASC
  </select>
</mapper>
```

FILE: GroupEntity_getGroupIdsByParent.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GroupEntity_getGroupIdsByParent {

    List<Map<String, Object>> getGroupIdsByParent(@Param("realm") String realm, @Param("parent") String parent);
}
```

FILE: GroupEntity_getChildGroupIdsByParentIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupEntity_getChildGroupIdsByParentIds">
  <select id="getChildGroupIdsByParentIds" resultType="map">
    SELECT g.ID AS id
    FROM [{{schema}}].[KEYCLOAK_GROUP] g
    WHERE g.REALM_ID = #{realm} AND g.[TYPE] = 0
      AND g.PARENT_GROUP IN (NULL<foreach collection="parentIds" item="pid">, #{pid}</foreach>)
  </select>
</mapper>
```

FILE: GroupEntity_getChildGroupIdsByParentIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GroupEntity_getChildGroupIdsByParentIds {

    List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") List<String> parentIds);
}
```

FILE: GroupRoleMappingEntity_groupHasRole.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingEntity_groupHasRole">
  <select id="groupHasRole" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT ROLE_ID AS roleId
    FROM [{{schema}}].[GROUP_ROLE_MAPPING]
    WHERE GROUP_ID = #{groupId} AND ROLE_ID = #{roleId}
  </select>
</mapper>
```

FILE: GroupRoleMappingEntity_groupHasRole.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingEntity_groupHasRole {

    List<GroupRoleMappingEntity> groupHasRole(@Param("groupId") String groupId, @Param("roleId") String roleId);
}
```

FILE: GroupRoleMappingEntity_groupRoleMappings.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingEntity_groupRoleMappings">
  <select id="groupRoleMappings" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT ROLE_ID AS roleId
    FROM [{{schema}}].[GROUP_ROLE_MAPPING]
    WHERE GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: GroupRoleMappingEntity_groupRoleMappings.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingEntity_groupRoleMappings {

    List<GroupRoleMappingEntity> groupRoleMappings(@Param("groupId") String groupId);
}
```

FILE: GroupRoleMappingEntity_groupRoleMappingIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingEntity_groupRoleMappingIds">
  <select id="groupRoleMappingIds" resultType="map">
    SELECT ROLE_ID AS roleId
    FROM [{{schema}}].[GROUP_ROLE_MAPPING]
    WHERE GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: GroupRoleMappingEntity_groupRoleMappingIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingEntity_groupRoleMappingIds {

    List<Map<String, Object>> groupRoleMappingIds(@Param("groupId") String groupId);
}
```

FILE: RoleEntity_getClientRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntity_getClientRoles">
  <select id="getClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, [CLIENT] AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE]
    WHERE [CLIENT] = #{client}
    ORDER BY NAME
  </select>
</mapper>
```

FILE: RoleEntity_getClientRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getClientRoles {

    List<RoleEntity> getClientRoles(@Param("client") String client);
}
```

FILE: RoleEntity_getClientRoleIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntity_getClientRoleIds">
  <select id="getClientRoleIds" resultType="map">
    SELECT ID AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE]
    WHERE [CLIENT] = #{client}
  </select>
</mapper>
```

FILE: RoleEntity_getClientRoleIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getClientRoleIds {

    List<Map<String, Object>> getClientRoleIds(@Param("client") String client);
}
```

FILE: RoleEntity_getClientRoleByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntity_getClientRoleByName">
  <select id="getClientRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, [CLIENT] AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE]
    WHERE NAME = #{name} AND [CLIENT] = #{client}
  </select>
</mapper>
```

FILE: RoleEntity_getClientRoleByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getClientRoleByName {

    List<RoleEntity> getClientRoleByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: RoleEntity_getClientRoleIdByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntity_getClientRoleIdByName">
  <select id="getClientRoleIdByName" resultType="map">
    SELECT ID AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE]
    WHERE NAME = #{name} AND [CLIENT] = #{client}
  </select>
</mapper>
```

FILE: RoleEntity_getClientRoleIdByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getClientRoleIdByName {

    List<Map<String, Object>> getClientRoleIdByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: RoleEntity_searchForClientRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntity_searchForClientRoles">
  <select id="searchForClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, [CLIENT] AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE]
    WHERE [CLIENT] = #{client} AND (LOWER(NAME) LIKE #{search} OR LOWER(DESCRIPTION) LIKE #{search})
    ORDER BY NAME
  </select>
</mapper>
```

FILE: RoleEntity_searchForClientRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_searchForClientRoles {

    List<RoleEntity> searchForClientRoles(@Param("client") String client, @Param("search") String search);
}
```

FILE: RoleEntity_getRealmRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntity_getRealmRoles">
  <select id="getRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, [CLIENT] AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE]
    WHERE CLIENT_ROLE = 0 AND REALM_ID = #{realm}
    ORDER BY NAME
  </select>
</mapper>
```

FILE: RoleEntity_getRealmRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getRealmRoles {

    List<RoleEntity> getRealmRoles(@Param("realm") String realm);
}
```

FILE: RoleEntity_getRealmRoleIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntity_getRealmRoleIds">
  <select id="getRealmRoleIds" resultType="map">
    SELECT ID AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE]
    WHERE CLIENT_ROLE = 0 AND REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: RoleEntity_getRealmRoleIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getRealmRoleIds {

    List<Map<String, Object>> getRealmRoleIds(@Param("realm") String realm);
}
```

FILE: RoleEntity_getRealmRoleByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntity_getRealmRoleByName">
  <select id="getRealmRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, [CLIENT] AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE]
    WHERE CLIENT_ROLE = 0 AND NAME = #{name} AND REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: RoleEntity_getRealmRoleByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getRealmRoleByName {

    List<RoleEntity> getRealmRoleByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: RoleEntity_getRealmRoleIdByName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntity_getRealmRoleIdByName">
  <select id="getRealmRoleIdByName" resultType="map">
    SELECT ID AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE]
    WHERE CLIENT_ROLE = 0 AND NAME = #{name} AND REALM_ID = #{realm}
  </select>
</mapper>
```

FILE: RoleEntity_getRealmRoleIdByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getRealmRoleIdByName {

    List<Map<String, Object>> getRealmRoleIdByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: RoleEntity_searchForRealmRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntity_searchForRealmRoles">
  <select id="searchForRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT ID AS id, NAME AS name, DESCRIPTION AS description, REALM_ID AS realmId, CLIENT_ROLE AS clientRole, [CLIENT] AS clientId, CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE]
    WHERE CLIENT_ROLE = 0 AND REALM_ID = #{realm} AND (LOWER(NAME) LIKE #{search} OR LOWER(DESCRIPTION) LIKE #{search})
    ORDER BY NAME
  </select>
</mapper>
```

FILE: RoleEntity_searchForRealmRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_searchForRealmRoles {

    List<RoleEntity> searchForRealmRoles(@Param("realm") String realm, @Param("search") String search);
}
```

FILE: RoleEntity_getRoleIdsFromIdList.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntity_getRoleIdsFromIdList">
  <select id="getRoleIdsFromIdList" resultType="map">
    SELECT ID AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE]
    WHERE REALM_ID = #{realm} AND ID IN (NULL<foreach collection="ids" item="rid">, #{rid}</foreach>)
    ORDER BY NAME ASC
  </select>
</mapper>
```

FILE: RoleEntity_getRoleIdsFromIdList.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getRoleIdsFromIdList {

    List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") List<String> ids);
}
```

FILE: RoleEntity_getRoleIdsByNameContainingFromIdList.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntity_getRoleIdsByNameContainingFromIdList">
  <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
    SELECT ID AS id
    FROM [{{schema}}].[KEYCLOAK_ROLE]
    WHERE REALM_ID = #{realm}
      AND LOWER(NAME) LIKE LOWER(CONCAT('%', #{search}, '%'))
      AND ID IN (NULL<foreach collection="ids" item="rid">, #{rid}</foreach>)
    ORDER BY NAME ASC
  </select>
</mapper>
```

FILE: RoleEntity_getRoleIdsByNameContainingFromIdList.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getRoleIdsByNameContainingFromIdList {

    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") List<String> ids);
}
```

FILE: RoleEntity_getChildRoles.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntity_getChildRoles">
  <select id="getChildRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole, r.[CLIENT] AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.ID = c.CHILD_ROLE
    WHERE c.COMPOSITE = #{parentRoleId}
  </select>
</mapper>
```

FILE: RoleEntity_getChildRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getChildRoles {

    List<RoleEntity> getChildRoles(@Param("parentRoleId") String parentRoleId);
}
```

FILE: RoleEntity_getChildRolesFromParentIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.RoleEntity_getChildRolesFromParentIds">
  <select id="getChildRolesFromParentIds" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT DISTINCT r.ID AS id, r.NAME AS name, r.DESCRIPTION AS description, r.REALM_ID AS realmId, r.CLIENT_ROLE AS clientRole, r.[CLIENT] AS clientId, r.CLIENT_REALM_CONSTRAINT AS clientRealmConstraint
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.ID = c.CHILD_ROLE
    WHERE c.COMPOSITE IN (NULL<foreach collection="parentRoleIds" item="prid">, #{prid}</foreach>)
  </select>
</mapper>
```

FILE: RoleEntity_getChildRolesFromParentIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface RoleEntity_getChildRolesFromParentIds {

    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") List<String> parentRoleIds);
}
```

FILE: UserConsentEntity_userConsentByUserAndClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentEntity_userConsentByUserAndClient">
  <select id="userConsentByUserAndClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT ID AS id, CLIENT_ID AS clientId, CLIENT_STORAGE_PROVIDER AS clientStorageProvider, EXTERNAL_CLIENT_ID AS externalClientId, CREATED_DATE AS createdDate, LAST_UPDATED_DATE AS lastUpdatedDate
    FROM [{{schema}}].[USER_CONSENT]
    WHERE USER_ID = #{userId} AND CLIENT_ID = #{clientId}
  </select>
</mapper>
```

FILE: UserConsentEntity_userConsentByUserAndClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentEntity_userConsentByUserAndClient {

    List<UserConsentEntity> userConsentByUserAndClient(@Param("userId") String userId, @Param("clientId") String clientId);
}
```

FILE: UserConsentEntity_userConsentByUserAndExternalClient.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentEntity_userConsentByUserAndExternalClient">
  <select id="userConsentByUserAndExternalClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT ID AS id, CLIENT_ID AS clientId, CLIENT_STORAGE_PROVIDER AS clientStorageProvider, EXTERNAL_CLIENT_ID AS externalClientId, CREATED_DATE AS createdDate, LAST_UPDATED_DATE AS lastUpdatedDate
    FROM [{{schema}}].[USER_CONSENT]
    WHERE USER_ID = #{userId} AND CLIENT_STORAGE_PROVIDER = #{clientStorageProvider} AND EXTERNAL_CLIENT_ID = #{externalClientId}
  </select>
</mapper>
```

FILE: UserConsentEntity_userConsentByUserAndExternalClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentEntity_userConsentByUserAndExternalClient {

    List<UserConsentEntity> userConsentByUserAndExternalClient(@Param("userId") String userId, @Param("clientStorageProvider") String clientStorageProvider, @Param("externalClientId") String externalClientId);
}
```

FILE: UserConsentEntity_userConsentsByUser.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentEntity_userConsentsByUser">
  <select id="userConsentsByUser" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT ID AS id, CLIENT_ID AS clientId, CLIENT_STORAGE_PROVIDER AS clientStorageProvider, EXTERNAL_CLIENT_ID AS externalClientId, CREATED_DATE AS createdDate, LAST_UPDATED_DATE AS lastUpdatedDate
    FROM [{{schema}}].[USER_CONSENT]
    WHERE USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserConsentEntity_userConsentsByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentEntity_userConsentsByUser {

    List<UserConsentEntity> userConsentsByUser(@Param("userId") String userId);
}
```

FILE: UserEntity_getRealmUserByUsername.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserEntity_getRealmUserByUsername">
  <select id="getRealmUserByUsername" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT ID AS id, USERNAME AS username, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL AS email, ENABLED AS enabled, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY]
    WHERE USERNAME = #{username} AND REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: UserEntity_getRealmUserByUsername.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntity_getRealmUserByUsername {

    List<UserEntity> getRealmUserByUsername(@Param("username") String username, @Param("realmId") String realmId);
}
```

FILE: UserEntity_getRealmUserByEmail.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserEntity_getRealmUserByEmail">
  <select id="getRealmUserByEmail" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT ID AS id, USERNAME AS username, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL AS email, ENABLED AS enabled, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY]
    WHERE EMAIL = #{email} AND REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: UserEntity_getRealmUserByEmail.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntity_getRealmUserByEmail {

    List<UserEntity> getRealmUserByEmail(@Param("email") String email, @Param("realmId") String realmId);
}
```

FILE: UserEntity_getRealmUserByLastName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserEntity_getRealmUserByLastName">
  <select id="getRealmUserByLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT ID AS id, USERNAME AS username, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL AS email, ENABLED AS enabled, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY]
    WHERE LAST_NAME = #{lastName} AND REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: UserEntity_getRealmUserByLastName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntity_getRealmUserByLastName {

    List<UserEntity> getRealmUserByLastName(@Param("lastName") String lastName, @Param("realmId") String realmId);
}
```

FILE: UserEntity_getRealmUserByFirstLastName.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserEntity_getRealmUserByFirstLastName">
  <select id="getRealmUserByFirstLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT ID AS id, USERNAME AS username, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL AS email, ENABLED AS enabled, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY]
    WHERE FIRST_NAME = #{first} AND LAST_NAME = #{last} AND REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: UserEntity_getRealmUserByFirstLastName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntity_getRealmUserByFirstLastName {

    List<UserEntity> getRealmUserByFirstLastName(@Param("first") String first, @Param("last") String last, @Param("realmId") String realmId);
}
```

FILE: UserEntity_getRealmUserByServiceAccount.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserEntity_getRealmUserByServiceAccount">
  <select id="getRealmUserByServiceAccount" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT ID AS id, USERNAME AS username, FIRST_NAME AS firstName, CREATED_TIMESTAMP AS createdTimestamp, LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, LAST_NAME AS lastName, EMAIL AS email, ENABLED AS enabled, EMAIL_VERIFIED AS emailVerified, EMAIL_CONSTRAINT AS emailConstraint, REALM_ID AS realmId, FEDERATION_LINK AS federationLink, SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY]
    WHERE SERVICE_ACCOUNT_CLIENT_LINK = #{clientInternalId} AND REALM_ID = #{realmId}
  </select>
</mapper>
```

FILE: UserEntity_getRealmUserByServiceAccount.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntity_getRealmUserByServiceAccount {

    List<UserEntity> getRealmUserByServiceAccount(@Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```

FILE: UserEntity_getRealmUsersByAttributeNameAndValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserEntity_getRealmUsersByAttributeNameAndValue">
  <select id="getRealmUsersByAttributeNameAndValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.USER_ID = u.ID
    WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.[VALUE] = #{value}
  </select>
</mapper>
```

FILE: UserEntity_getRealmUsersByAttributeNameAndValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntity_getRealmUsersByAttributeNameAndValue {

    List<UserEntity> getRealmUsersByAttributeNameAndValue(@Param("realmId") String realmId, @Param("name") String name, @Param("value") String value);
}
```

FILE: UserEntity_getRealmUsersByAttributeNameAndLongValue.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserEntity_getRealmUsersByAttributeNameAndLongValue">
  <select id="getRealmUsersByAttributeNameAndLongValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.ID AS id, u.USERNAME AS username, u.FIRST_NAME AS firstName, u.CREATED_TIMESTAMP AS createdTimestamp, u.LAST_MODIFIED_TIMESTAMP AS lastModifiedTimestamp, u.LAST_NAME AS lastName, u.EMAIL AS email, u.ENABLED AS enabled, u.EMAIL_VERIFIED AS emailVerified, u.EMAIL_CONSTRAINT AS emailConstraint, u.REALM_ID AS realmId, u.FEDERATION_LINK AS federationLink, u.SERVICE_ACCOUNT_CLIENT_LINK AS serviceAccountClientLink, u.NOT_BEFORE AS notBefore
    FROM [{{schema}}].[USER_ENTITY] u
    JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.USER_ID = u.ID
    WHERE u.REALM_ID = #{realmId} AND attr.NAME = #{name} AND attr.LONG_VALUE_HASH = #{longValueHash}
  </select>
</mapper>
```

FILE: UserEntity_getRealmUsersByAttributeNameAndLongValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserEntity_getRealmUsersByAttributeNameAndLongValue {

    List<UserEntity> getRealmUsersByAttributeNameAndLongValue(@Param("realmId") String realmId, @Param("name") String name, @Param("longValueHash") byte[] longValueHash);
}
```

FILE: UserGroupMembershipEntity_userMemberOf.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserGroupMembershipEntity_userMemberOf">
  <select id="userMemberOf" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT GROUP_ID AS groupId, MEMBERSHIP_TYPE AS membershipType
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP]
    WHERE USER_ID = #{userId} AND GROUP_ID = #{groupId}
  </select>
</mapper>
```

FILE: UserGroupMembershipEntity_userMemberOf.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipEntity_userMemberOf {

    List<UserGroupMembershipEntity> userMemberOf(@Param("userId") String userId, @Param("groupId") String groupId);
}
```

FILE: UserGroupMembershipEntity_userGroupMembership.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserGroupMembershipEntity_userGroupMembership">
  <select id="userGroupMembership" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT GROUP_ID AS groupId, MEMBERSHIP_TYPE AS membershipType
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP]
    WHERE USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserGroupMembershipEntity_userGroupMembership.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipEntity_userGroupMembership {

    List<UserGroupMembershipEntity> userGroupMembership(@Param("userId") String userId);
}
```

FILE: UserGroupMembershipEntity_userCountInGroups.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserGroupMembershipEntity_userCountInGroups">
  <select id="userCountInGroups" resultType="map">
    SELECT COUNT(m.USER_ID) AS [count]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    INNER JOIN [{{schema}}].[USER_ENTITY] u ON u.ID = m.USER_ID
    WHERE u.REALM_ID = #{realmId}
      AND m.GROUP_ID IN (NULL<foreach collection="groupIds" item="gid">, #{gid}</foreach>)
  </select>
</mapper>
```

FILE: UserGroupMembershipEntity_userCountInGroups.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipEntity_userCountInGroups {

    List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") List<String> groupIds);
}
```

FILE: UserRoleMappingEntity_userHasRole.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingEntity_userHasRole">
  <select id="userHasRole" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT ROLE_ID AS roleId
    FROM [{{schema}}].[USER_ROLE_MAPPING]
    WHERE USER_ID = #{userId} AND ROLE_ID = #{roleId}
  </select>
</mapper>
```

FILE: UserRoleMappingEntity_userHasRole.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingEntity_userHasRole {

    List<UserRoleMappingEntity> userHasRole(@Param("userId") String userId, @Param("roleId") String roleId);
}
```

FILE: UserRoleMappingEntity_userRoleMappings.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingEntity_userRoleMappings">
  <select id="userRoleMappings" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT ROLE_ID AS roleId
    FROM [{{schema}}].[USER_ROLE_MAPPING]
    WHERE USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserRoleMappingEntity_userRoleMappings.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingEntity_userRoleMappings {

    List<UserRoleMappingEntity> userRoleMappings(@Param("userId") String userId);
}
```

FILE: UserRoleMappingEntity_userRoleMappingIds.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "http://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingEntity_userRoleMappingIds">
  <select id="userRoleMappingIds" resultType="map">
    SELECT ROLE_ID AS roleId
    FROM [{{schema}}].[USER_ROLE_MAPPING]
    WHERE USER_ID = #{userId}
  </select>
</mapper>
```

FILE: UserRoleMappingEntity_userRoleMappingIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingEntity_userRoleMappingIds {

    List<Map<String, Object>> userRoleMappingIds(@Param("userId") String userId);
}
```

REPORT:
```json
{
  "model": "Claude, a model by Anthropic (exact version not known to me)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The package and mapper namespace org.keycloak.models.jpa.entities are taken from the input package declarations.",
    "Every input class is translated to a domain class in its own file; nested Key classes are kept as public static nested classes, but no mapper uses them.",
    "All JPA and Hibernate annotations, named queries, lifecycle callbacks, equals and hashCode overrides, lazy collection initialisers and ID generation are dropped, because the domain classes must carry no annotations and MyBatis does not need them.",
    "External dependencies are dropped: KeycloakModelUtils, JpaHashUtils and Time are not on the class path, and their logic (ID generation, attribute value hashing, timestamp callbacks) is not reproduced.",
    "MembershipType from org.keycloak.representations.idm is not on the class path, so UserGroupMembershipEntity.membershipType is a String holding the same text that the input stores in MEMBERSHIP_TYPE.",
    "Each domain property keeps the name of the input field; getters and setters are written for every field, and the setter ScopeMapping of ClientEntity is kept next to setScopeMappingIds.",
    "Result columns are aliased to the property names (resultType requires this because mapUnderscoreToCamelCase is false); only scalar columns are selected, and foreign-key columns are not selected because the association properties are not populated by these statements.",
    "Entity-typed associations (ManyToOne, collections) are therefore null in the rows returned by the entity queries; this is a limitation of the resultType mapping that the report accepts.",
    "Every named query is mapped to one mapper document and one interface named <Entity>_<query>; the XML file has the same base name. Queries with no named query (plain entities) have no mapper.",
    "Projections (single-column selects of the input) return resultType map with the alias equal to the property name, so the interface returns List of Map of String to Object.",
    "The HQL paths written as column names (link.USER_ID, m.USER_ID, m.GROUP_ID, m.ROLE_ID, m.user.realmId, consent.user.id) are read as the column of the association, as they map to the join columns.",
    "HQL boolean literals true and false become the bit values 1 and 0 in T-SQL.",
    "An IN list parameter is rendered as IN (NULL, item, ...), so an empty list returns no rows instead of a syntax error; NULL never matches, so the rows returned for a non-empty list are the same.",
    "Joined entity queries (UserEntity with attributes) do not use DISTINCT, because Hibernate 6 does not remove duplicate root entities; the only DISTINCT is the one the input states explicitly in getChildRolesFromParentIds.",
    "The HQL attr.value compares the VALUE column only, as the input maps value to VALUE; long values stored in LONG_VALUE are not matched by it, as in the input.",
    "The HQL concat('%', :search, '%') is rendered with CONCAT, which treats a NULL search as an empty string; Hibernate may differ for a NULL search, which the translation does not handle.",
    "The count query userCountInGroups returns one row with the alias count, and uses an inner join to USER_ENTITY, as the implicit path m.user.realmId does.",
    "Column names VALUE and TYPE are written in brackets in SQL text; the other column names are not reserved words in SQL Server.",
    "The schema placeholder is written as [{{schema}}] before every table name in SQL text, and no table annotation exists because the domain classes carry no annotations.",
    "Boolean parameters (defaultScope) are passed as Java boolean values, and byte array parameters (longValueHash) as byte[]."
  ]
}
```