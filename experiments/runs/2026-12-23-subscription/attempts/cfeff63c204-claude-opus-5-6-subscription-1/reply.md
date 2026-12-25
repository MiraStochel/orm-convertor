FILE: ClientAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientAttributeEntity {

    private ClientEntity client;
    private String name;
    private String value;

    public ClientEntity getClient() {
        return client;
    }

    public void setClient(ClientEntity client) {
        this.client = client;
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
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.HashSet;
import java.util.LinkedList;
import java.util.Set;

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
    private Set<String> webOrigins = new HashSet<>();
    private Set<String> redirectUris = new HashSet<>();
    private Collection<ClientAttributeEntity> attributes = new LinkedList<>();
    private Collection<ProtocolMapperEntity> protocolMappers = new LinkedList<>();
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
    private Set<String> scopeMappingIds = new HashSet<>();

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

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String protocol) {
        this.protocol = protocol;
    }

    public boolean isFrontchannelLogout() {
        return frontchannelLogout;
    }

    public void setFrontchannelLogout(boolean frontchannelLogout) {
        this.frontchannelLogout = frontchannelLogout;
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

    public Set<String> getWebOrigins() {
        return webOrigins;
    }

    public void setWebOrigins(Set<String> webOrigins) {
        this.webOrigins = webOrigins;
    }

    public Set<String> getRedirectUris() {
        return redirectUris;
    }

    public void setRedirectUris(Set<String> redirectUris) {
        this.redirectUris = redirectUris;
    }

    public Collection<ClientAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(Collection<ClientAttributeEntity> attributes) {
        this.attributes = attributes;
    }

    public Collection<ProtocolMapperEntity> getProtocolMappers() {
        return protocolMappers;
    }

    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) {
        this.protocolMappers = protocolMappers;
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

    public Set<String> getScopeMappingIds() {
        return scopeMappingIds;
    }

    public void setScopeMappingIds(Set<String> scopeMappingIds) {
        this.scopeMappingIds = scopeMappingIds;
    }
}
```

FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity {

    private ClientScopeEntity clientScope;
    private String name;
    private String value;

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity clientScope) {
        this.clientScope = clientScope;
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
package org.keycloak.models.jpa.entities;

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
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.HashSet;
import java.util.LinkedList;
import java.util.Set;

public class ClientScopeEntity {

    private String id;
    private String name;
    private String description;
    private Collection<ProtocolMapperEntity> protocolMappers = new LinkedList<>();
    private String realmId;
    private String protocol;
    private Collection<ClientScopeAttributeEntity> attributes = new LinkedList<>();
    private Set<String> scopeMappingIds = new HashSet<>();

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

    public Collection<ProtocolMapperEntity> getProtocolMappers() {
        return protocolMappers;
    }

    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) {
        this.protocolMappers = protocolMappers;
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

    public Collection<ClientScopeAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(Collection<ClientScopeAttributeEntity> attributes) {
        this.attributes = attributes;
    }

    public Set<String> getScopeMappingIds() {
        return scopeMappingIds;
    }

    public void setScopeMappingIds(Set<String> scopeMappingIds) {
        this.scopeMappingIds = scopeMappingIds;
    }
}
```

FILE: ClientScopeRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity {

    private ClientScopeEntity clientScope;
    private RoleEntity role;

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity clientScope) {
        this.clientScope = clientScope;
    }

    public RoleEntity getRole() {
        return role;
    }

    public void setRole(RoleEntity role) {
        this.role = role;
    }
}
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class CompositeRoleEntity {

    private RoleEntity parentRole;
    private RoleEntity childRole;

    public CompositeRoleEntity() {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole) {
        this.parentRole = parentRole;
        this.childRole = childRole;
    }

    public RoleEntity getParentRole() {
        return parentRole;
    }

    public void setParentRole(RoleEntity parentRole) {
        this.parentRole = parentRole;
    }

    public RoleEntity getChildRole() {
        return childRole;
    }

    public void setChildRole(RoleEntity childRole) {
        this.childRole = childRole;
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

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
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
package org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity {

    private UserEntity user;
    private String realmId;
    private String identityProvider;
    private String userId;
    private String userName;
    private String token;

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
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
package org.keycloak.models.jpa.entities;

public class GroupAttributeEntity {

    private String id;
    private GroupEntity group;
    private String name;
    private String value;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public GroupEntity getGroup() {
        return group;
    }

    public void setGroup(GroupEntity group) {
        this.group = group;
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
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;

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
    private Collection<GroupAttributeEntity> attributes = new LinkedList<>();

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

    public Collection<GroupAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(Collection<GroupAttributeEntity> attributes) {
        this.attributes = attributes;
    }
}
```

FILE: GroupRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity {

    private GroupEntity group;
    private String roleId;

    public GroupEntity getGroup() {
        return group;
    }

    public void setGroup(GroupEntity group) {
        this.group = group;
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
package org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity {

    private String id;
    private String name;
    private String protocol;
    private String protocolMapper;
    private ClientEntity client;
    private ClientScopeEntity clientScope;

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

    public ClientEntity getClient() {
        return client;
    }

    public void setClient(ClientEntity client) {
        this.client = client;
    }

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity clientScope) {
        this.clientScope = clientScope;
    }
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

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public RoleEntity getRole() {
        return role;
    }

    public void setRole(RoleEntity role) {
        this.role = role;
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
package org.keycloak.models.jpa.entities;

import java.util.LinkedList;
import java.util.List;

public class RoleEntity {

    private String id;
    private String name;
    private String description;
    private String realmId;
    private boolean clientRole;
    private String clientId;
    private String clientRealmConstraint;
    private List<RoleAttributeEntity> attributes = new LinkedList<>();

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

    public List<RoleAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(List<RoleAttributeEntity> attributes) {
        this.attributes = attributes;
    }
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

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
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
package org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity {

    private UserConsentEntity userConsent;
    private String scopeId;
    private String parameter;

    public UserConsentEntity getUserConsent() {
        return userConsent;
    }

    public void setUserConsent(UserConsentEntity userConsent) {
        this.userConsent = userConsent;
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
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;

public class UserConsentEntity {

    private String id;
    private UserEntity user;
    private String clientId;
    private String clientStorageProvider;
    private String externalClientId;
    private Collection<UserConsentClientScopeEntity> grantedClientScopes = new LinkedList<>();
    private Long createdDate;
    private Long lastUpdatedDate;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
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

    public Collection<UserConsentClientScopeEntity> getGrantedClientScopes() {
        return grantedClientScopes;
    }

    public void setGrantedClientScopes(Collection<UserConsentClientScopeEntity> grantedClientScopes) {
        this.grantedClientScopes = grantedClientScopes;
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
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;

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
    private Collection<UserAttributeEntity> attributes = new LinkedList<>();
    private Collection<UserRequiredActionEntity> requiredActions = new LinkedList<>();
    private Collection<CredentialEntity> credentials = new LinkedList<>();
    private Collection<FederatedIdentityEntity> federatedIdentities = new LinkedList<>();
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

    public Collection<UserAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(Collection<UserAttributeEntity> attributes) {
        this.attributes = attributes;
    }

    public Collection<UserRequiredActionEntity> getRequiredActions() {
        return requiredActions;
    }

    public void setRequiredActions(Collection<UserRequiredActionEntity> requiredActions) {
        this.requiredActions = requiredActions;
    }

    public Collection<CredentialEntity> getCredentials() {
        return credentials;
    }

    public void setCredentials(Collection<CredentialEntity> credentials) {
        this.credentials = credentials;
    }

    public Collection<FederatedIdentityEntity> getFederatedIdentities() {
        return federatedIdentities;
    }

    public void setFederatedIdentities(Collection<FederatedIdentityEntity> federatedIdentities) {
        this.federatedIdentities = federatedIdentities;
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
package org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity {

    private UserEntity user;
    private String groupId;
    private String membershipType;

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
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
package org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity {

    private UserEntity user;
    private String action;

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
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
package org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity {

    private UserEntity user;
    private String roleId;

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientByIdMapper">
  <select id="getClientById" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT c.[ID] AS [id],
           c.[NAME] AS [name],
           c.[DESCRIPTION] AS [description],
           c.[CLIENT_ID] AS [clientId],
           c.[ENABLED] AS [enabled],
           c.[ALWAYS_DISPLAY_IN_CONSOLE] AS [alwaysDisplayInConsole],
           c.[SECRET] AS [secret],
           c.[REGISTRATION_TOKEN] AS [registrationToken],
           c.[CLIENT_AUTHENTICATOR_TYPE] AS [clientAuthenticatorType],
           c.[NOT_BEFORE] AS [notBefore],
           c.[PUBLIC_CLIENT] AS [publicClient],
           c.[PROTOCOL] AS [protocol],
           c.[FRONTCHANNEL_LOGOUT] AS [frontchannelLogout],
           c.[FULL_SCOPE_ALLOWED] AS [fullScopeAllowed],
           c.[REALM_ID] AS [realmId],
           c.[CREATED_TIMESTAMP] AS [createdTimestamp],
           c.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           c.[SURROGATE_AUTH_REQUIRED] AS [surrogateAuthRequired],
           c.[ROOT_URL] AS [rootUrl],
           c.[BASE_URL] AS [baseUrl],
           c.[MANAGEMENT_URL] AS [managementUrl],
           c.[BEARER_ONLY] AS [bearerOnly],
           c.[CONSENT_REQUIRED] AS [consentRequired],
           c.[STANDARD_FLOW_ENABLED] AS [standardFlowEnabled],
           c.[IMPLICIT_FLOW_ENABLED] AS [implicitFlowEnabled],
           c.[DIRECT_ACCESS_GRANTS_ENABLED] AS [directAccessGrantsEnabled],
           c.[SERVICE_ACCOUNTS_ENABLED] AS [serviceAccountsEnabled],
           c.[NODE_REREG_TIMEOUT] AS [nodeReRegistrationTimeout]
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[ID] = #{id,jdbcType=VARCHAR}
      AND c.[REALM_ID] = #{realm,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetClientByIdMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientByIdMapper {

    List<ClientEntity> getClientById(@Param("id") String id, @Param("realm") String realm);
}
```

FILE: GetAlwaysDisplayInConsoleClientsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetAlwaysDisplayInConsoleClientsMapper">
  <select id="getAlwaysDisplayInConsoleClients" resultType="map">
    SELECT c.[ID] AS [id]
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[ALWAYS_DISPLAY_IN_CONSOLE] = 1
      AND c.[REALM_ID] = #{realm,jdbcType=VARCHAR}
    ORDER BY c.[CLIENT_ID]
  </select>
</mapper>
```

FILE: GetAlwaysDisplayInConsoleClientsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientIdByClientIdMapper">
  <select id="findClientIdByClientId" resultType="map">
    SELECT c.[ID] AS [id]
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[CLIENT_ID] = #{clientId,jdbcType=VARCHAR}
      AND c.[REALM_ID] = #{realm,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: FindClientIdByClientIdMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindClientByClientIdMapper">
  <select id="findClientByClientId" resultType="org.keycloak.models.jpa.entities.ClientEntity">
    SELECT c.[ID] AS [id],
           c.[NAME] AS [name],
           c.[DESCRIPTION] AS [description],
           c.[CLIENT_ID] AS [clientId],
           c.[ENABLED] AS [enabled],
           c.[ALWAYS_DISPLAY_IN_CONSOLE] AS [alwaysDisplayInConsole],
           c.[SECRET] AS [secret],
           c.[REGISTRATION_TOKEN] AS [registrationToken],
           c.[CLIENT_AUTHENTICATOR_TYPE] AS [clientAuthenticatorType],
           c.[NOT_BEFORE] AS [notBefore],
           c.[PUBLIC_CLIENT] AS [publicClient],
           c.[PROTOCOL] AS [protocol],
           c.[FRONTCHANNEL_LOGOUT] AS [frontchannelLogout],
           c.[FULL_SCOPE_ALLOWED] AS [fullScopeAllowed],
           c.[REALM_ID] AS [realmId],
           c.[CREATED_TIMESTAMP] AS [createdTimestamp],
           c.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           c.[SURROGATE_AUTH_REQUIRED] AS [surrogateAuthRequired],
           c.[ROOT_URL] AS [rootUrl],
           c.[BASE_URL] AS [baseUrl],
           c.[MANAGEMENT_URL] AS [managementUrl],
           c.[BEARER_ONLY] AS [bearerOnly],
           c.[CONSENT_REQUIRED] AS [consentRequired],
           c.[STANDARD_FLOW_ENABLED] AS [standardFlowEnabled],
           c.[IMPLICIT_FLOW_ENABLED] AS [implicitFlowEnabled],
           c.[DIRECT_ACCESS_GRANTS_ENABLED] AS [directAccessGrantsEnabled],
           c.[SERVICE_ACCOUNTS_ENABLED] AS [serviceAccountsEnabled],
           c.[NODE_REREG_TIMEOUT] AS [nodeReRegistrationTimeout]
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[CLIENT_ID] = #{clientId,jdbcType=VARCHAR}
      AND c.[REALM_ID] = #{realm,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: FindClientByClientIdMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindClientByClientIdMapper {

    List<ClientEntity> findClientByClientId(@Param("clientId") String clientId, @Param("realm") String realm);
}
```

FILE: ClientScopeClientMappingIdsByClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.ClientScopeClientMappingIdsByClientMapper">
  <select id="clientScopeClientMappingIdsByClient" resultType="map">
    SELECT m.[SCOPE_ID] AS [clientScopeId]
    FROM [{{schema}}].[CLIENT_SCOPE_CLIENT] m
    WHERE m.[CLIENT_ID] = #{clientId,jdbcType=VARCHAR}
      AND m.[DEFAULT_SCOPE] = #{defaultScope,jdbcType=BIT}
  </select>
</mapper>
```

FILE: ClientScopeClientMappingIdsByClientMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;
import java.util.Map;

import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingIdsByClientMapper {

    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") Boolean defaultScope);
}
```

FILE: GetClientScopeIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopeIdsMapper">
  <select id="getClientScopeIds" resultType="map">
    SELECT s.[ID] AS [id]
    FROM [{{schema}}].[CLIENT_SCOPE] s
    WHERE s.[REALM_ID] = #{realm,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetClientScopeIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientScopesByProtocolMapper">
  <select id="getClientScopesByProtocol" resultType="org.keycloak.models.jpa.entities.ClientScopeEntity">
    SELECT s.[ID] AS [id],
           s.[NAME] AS [name],
           s.[DESCRIPTION] AS [description],
           s.[REALM_ID] AS [realmId],
           s.[PROTOCOL] AS [protocol]
    FROM [{{schema}}].[CLIENT_SCOPE] s
    WHERE s.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND s.[PROTOCOL] = #{protocol,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetClientScopesByProtocolMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientScopesByProtocolMapper {

    List<ClientScopeEntity> getClientScopesByProtocol(@Param("realm") String realm, @Param("protocol") String protocol);
}
```

FILE: CredentialByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.CredentialByUserMapper">
  <select id="credentialByUser" resultType="org.keycloak.models.jpa.entities.CredentialEntity">
    SELECT cred.[ID] AS [id],
           cred.[TYPE] AS [type],
           cred.[USER_LABEL] AS [userLabel],
           cred.[CREATED_DATE] AS [createdDate],
           cred.[USER_ID] AS [user.id],
           cred.[SECRET_DATA] AS [secretData],
           cred.[CREDENTIAL_DATA] AS [credentialData],
           cred.[PRIORITY] AS [priority],
           cred.[SALT] AS [salt],
           cred.[VERSION] AS [version]
    FROM [{{schema}}].[CREDENTIAL] cred
    WHERE EXISTS (
        SELECT 1
        FROM [{{schema}}].[USER_ENTITY] u
        WHERE cred.[USER_ID] = u.[ID]
          AND u.[ID] = #{userId,jdbcType=VARCHAR}
    )
    ORDER BY cred.[PRIORITY]
  </select>
</mapper>
```

FILE: CredentialByUserMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface CredentialByUserMapper {

    List<CredentialEntity> credentialByUser(@Param("userId") String userId);
}
```

FILE: FindFederatedIdentityByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserMapper">
  <select id="findFederatedIdentityByUser" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT link.[USER_ID] AS [user.id],
           link.[REALM_ID] AS [realmId],
           link.[IDENTITY_PROVIDER] AS [identityProvider],
           link.[FEDERATED_USER_ID] AS [userId],
           link.[FEDERATED_USERNAME] AS [userName],
           link.[TOKEN] AS [token]
    FROM [{{schema}}].[FEDERATED_IDENTITY] link
    WHERE link.[USER_ID] = #{userId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: FindFederatedIdentityByUserMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserMapper {

    List<FederatedIdentityEntity> findFederatedIdentityByUser(@Param("userId") String userId);
}
```

FILE: FindFederatedIdentityByUserAndProviderMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindFederatedIdentityByUserAndProviderMapper">
  <select id="findFederatedIdentityByUserAndProvider" resultType="org.keycloak.models.jpa.entities.FederatedIdentityEntity">
    SELECT link.[USER_ID] AS [user.id],
           link.[REALM_ID] AS [realmId],
           link.[IDENTITY_PROVIDER] AS [identityProvider],
           link.[FEDERATED_USER_ID] AS [userId],
           link.[FEDERATED_USERNAME] AS [userName],
           link.[TOKEN] AS [token]
    FROM [{{schema}}].[FEDERATED_IDENTITY] link
    WHERE link.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND link.[IDENTITY_PROVIDER] = #{identityProvider,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: FindFederatedIdentityByUserAndProviderMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindFederatedIdentityByUserAndProviderMapper {

    List<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(@Param("userId") String userId, @Param("identityProvider") String identityProvider);
}
```

FILE: FindUserByFederatedIdentityAndRealmMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.FindUserByFederatedIdentityAndRealmMapper">
  <select id="findUserByFederatedIdentityAndRealm" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id],
           u.[USERNAME] AS [username],
           u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName],
           u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified],
           u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId],
           u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
           u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE EXISTS (
        SELECT 1
        FROM [{{schema}}].[FEDERATED_IDENTITY] link
        WHERE link.[USER_ID] = u.[ID]
          AND link.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
          AND link.[IDENTITY_PROVIDER] = #{identityProvider,jdbcType=VARCHAR}
          AND link.[FEDERATED_USER_ID] = #{userId,jdbcType=VARCHAR}
    )
  </select>
</mapper>
```

FILE: FindUserByFederatedIdentityAndRealmMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface FindUserByFederatedIdentityAndRealmMapper {

    List<UserEntity> findUserByFederatedIdentityAndRealm(@Param("realmId") String realmId, @Param("identityProvider") String identityProvider, @Param("userId") String userId);
}
```

FILE: GetGroupAttributesByNameAndValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupAttributesByNameAndValueMapper">
  <select id="getGroupAttributesByNameAndValue" resultType="org.keycloak.models.jpa.entities.GroupAttributeEntity">
    SELECT attr.[ID] AS [id],
           attr.[GROUP_ID] AS [group.id],
           attr.[NAME] AS [name],
           attr.[VALUE] AS [value]
    FROM [{{schema}}].[GROUP_ATTRIBUTE] attr
    WHERE attr.[NAME] = #{name,jdbcType=VARCHAR}
      AND attr.[VALUE] = #{value,jdbcType=NVARCHAR}
  </select>
</mapper>
```

FILE: GetGroupAttributesByNameAndValueMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetGroupAttributesByNameAndValueMapper {

    List<GroupAttributeEntity> getGroupAttributesByNameAndValue(@Param("name") String name, @Param("value") String value);
}
```

FILE: GetGroupIdsByParentMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetGroupIdsByParentMapper">
  <select id="getGroupIdsByParent" resultType="map">
    SELECT g.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_GROUP] g
    WHERE g.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND g.[TYPE] = 0
      AND g.[PARENT_GROUP] = #{parent,jdbcType=VARCHAR}
    ORDER BY g.[NAME] ASC
  </select>
</mapper>
```

FILE: GetGroupIdsByParentMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildGroupIdsByParentIdsMapper">
  <select id="getChildGroupIdsByParentIds" resultType="map">
    SELECT g.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_GROUP] g
    WHERE g.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND g.[TYPE] = 0
    <choose>
      <when test="parentIds != null and parentIds.size > 0">
      AND g.[PARENT_GROUP] IN
        <foreach collection="parentIds" item="parentId" open="(" separator=", " close=")">#{parentId,jdbcType=VARCHAR}</foreach>
      </when>
      <otherwise>
      AND 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetChildGroupIdsByParentIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupHasRoleMapper">
  <select id="groupHasRole" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT m.[GROUP_ID] AS [group.id],
           m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId,jdbcType=VARCHAR}
      AND m.[ROLE_ID] = #{roleId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GroupHasRoleMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupHasRoleMapper {

    List<GroupRoleMappingEntity> groupHasRole(@Param("groupId") String groupId, @Param("roleId") String roleId);
}
```

FILE: GroupRoleMappingsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingsMapper">
  <select id="groupRoleMappings" resultType="org.keycloak.models.jpa.entities.GroupRoleMappingEntity">
    SELECT m.[GROUP_ID] AS [group.id],
           m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GroupRoleMappingsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GroupRoleMappingsMapper {

    List<GroupRoleMappingEntity> groupRoleMappings(@Param("groupId") String groupId);
}
```

FILE: GroupRoleMappingIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GroupRoleMappingIdsMapper">
  <select id="groupRoleMappingIds" resultType="map">
    SELECT m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GroupRoleMappingIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRolesMapper">
  <select id="getClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id],
           r.[NAME] AS [name],
           r.[DESCRIPTION] AS [description],
           r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole],
           r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client,jdbcType=VARCHAR}
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: GetClientRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientRolesMapper {

    List<RoleEntity> getClientRoles(@Param("client") String client);
}
```

FILE: GetClientRoleIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdsMapper">
  <select id="getClientRoleIds" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetClientRoleIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleByNameMapper">
  <select id="getClientRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id],
           r.[NAME] AS [name],
           r.[DESCRIPTION] AS [description],
           r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole],
           r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[NAME] = #{name,jdbcType=NVARCHAR}
      AND r.[CLIENT] = #{client,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetClientRoleByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetClientRoleByNameMapper {

    List<RoleEntity> getClientRoleByName(@Param("name") String name, @Param("client") String client);
}
```

FILE: GetClientRoleIdByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetClientRoleIdByNameMapper">
  <select id="getClientRoleIdByName" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[NAME] = #{name,jdbcType=NVARCHAR}
      AND r.[CLIENT] = #{client,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetClientRoleIdByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForClientRolesMapper">
  <select id="searchForClientRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id],
           r.[NAME] AS [name],
           r.[DESCRIPTION] AS [description],
           r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole],
           r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client,jdbcType=VARCHAR}
      AND (LOWER(r.[NAME]) LIKE #{search,jdbcType=NVARCHAR}
           OR LOWER(r.[DESCRIPTION]) LIKE #{search,jdbcType=NVARCHAR})
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: SearchForClientRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface SearchForClientRolesMapper {

    List<RoleEntity> searchForClientRoles(@Param("client") String client, @Param("search") String search);
}
```

FILE: GetRealmRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRolesMapper">
  <select id="getRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id],
           r.[NAME] AS [name],
           r.[DESCRIPTION] AS [description],
           r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole],
           r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0
      AND r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: GetRealmRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRolesMapper {

    List<RoleEntity> getRealmRoles(@Param("realm") String realm);
}
```

FILE: GetRealmRoleIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdsMapper">
  <select id="getRealmRoleIds" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0
      AND r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetRealmRoleIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleByNameMapper">
  <select id="getRealmRoleByName" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id],
           r.[NAME] AS [name],
           r.[DESCRIPTION] AS [description],
           r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole],
           r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0
      AND r.[NAME] = #{name,jdbcType=NVARCHAR}
      AND r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetRealmRoleByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmRoleByNameMapper {

    List<RoleEntity> getRealmRoleByName(@Param("name") String name, @Param("realm") String realm);
}
```

FILE: GetRealmRoleIdByNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmRoleIdByNameMapper">
  <select id="getRealmRoleIdByName" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0
      AND r.[NAME] = #{name,jdbcType=NVARCHAR}
      AND r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetRealmRoleIdByNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.SearchForRealmRolesMapper">
  <select id="searchForRealmRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id],
           r.[NAME] AS [name],
           r.[DESCRIPTION] AS [description],
           r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole],
           r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0
      AND r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND (LOWER(r.[NAME]) LIKE #{search,jdbcType=NVARCHAR}
           OR LOWER(r.[DESCRIPTION]) LIKE #{search,jdbcType=NVARCHAR})
    ORDER BY r.[NAME]
  </select>
</mapper>
```

FILE: SearchForRealmRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface SearchForRealmRolesMapper {

    List<RoleEntity> searchForRealmRoles(@Param("realm") String realm, @Param("search") String search);
}
```

FILE: GetRoleIdsFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsFromIdListMapper">
  <select id="getRoleIdsFromIdList" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
    <choose>
      <when test="ids != null and ids.size > 0">
      AND r.[ID] IN
        <foreach collection="ids" item="roleId" open="(" separator=", " close=")">#{roleId,jdbcType=VARCHAR}</foreach>
      </when>
      <otherwise>
      AND 1 = 0
      </otherwise>
    </choose>
    ORDER BY r.[NAME] ASC
  </select>
</mapper>
```

FILE: GetRoleIdsFromIdListMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRoleIdsByNameContainingFromIdListMapper">
  <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND LOWER(r.[NAME]) LIKE LOWER(N'%' + #{search,jdbcType=NVARCHAR} + N'%')
    <choose>
      <when test="ids != null and ids.size > 0">
      AND r.[ID] IN
        <foreach collection="ids" item="roleId" open="(" separator=", " close=")">#{roleId,jdbcType=VARCHAR}</foreach>
      </when>
      <otherwise>
      AND 1 = 0
      </otherwise>
    </choose>
    ORDER BY r.[NAME] ASC
  </select>
</mapper>
```

FILE: GetRoleIdsByNameContainingFromIdListMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesMapper">
  <select id="getChildRoles" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT r.[ID] AS [id],
           r.[NAME] AS [name],
           r.[DESCRIPTION] AS [description],
           r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole],
           r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
    WHERE c.[COMPOSITE] = #{parentRoleId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetChildRolesMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetChildRolesMapper {

    List<RoleEntity> getChildRoles(@Param("parentRoleId") String parentRoleId);
}
```

FILE: GetChildRolesFromParentIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetChildRolesFromParentIdsMapper">
  <select id="getChildRolesFromParentIds" resultType="org.keycloak.models.jpa.entities.RoleEntity">
    SELECT DISTINCT
           r.[ID] AS [id],
           r.[NAME] AS [name],
           r.[DESCRIPTION] AS [description],
           r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole],
           r.[CLIENT] AS [clientId],
           r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    INNER JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
    <choose>
      <when test="parentRoleIds != null and parentRoleIds.size > 0">
    WHERE c.[COMPOSITE] IN
        <foreach collection="parentRoleIds" item="parentRoleId" open="(" separator=", " close=")">#{parentRoleId,jdbcType=VARCHAR}</foreach>
      </when>
      <otherwise>
    WHERE 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: GetChildRolesFromParentIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetChildRolesFromParentIdsMapper {

    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") List<String> parentRoleIds);
}
```

FILE: UserConsentByUserAndClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndClientMapper">
  <select id="userConsentByUserAndClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT consent.[ID] AS [id],
           consent.[USER_ID] AS [user.id],
           consent.[CLIENT_ID] AS [clientId],
           consent.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider],
           consent.[EXTERNAL_CLIENT_ID] AS [externalClientId],
           consent.[CREATED_DATE] AS [createdDate],
           consent.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
    FROM [{{schema}}].[USER_CONSENT] consent
    WHERE consent.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND consent.[CLIENT_ID] = #{clientId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: UserConsentByUserAndClientMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndClientMapper {

    List<UserConsentEntity> userConsentByUserAndClient(@Param("userId") String userId, @Param("clientId") String clientId);
}
```

FILE: UserConsentByUserAndExternalClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentByUserAndExternalClientMapper">
  <select id="userConsentByUserAndExternalClient" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT consent.[ID] AS [id],
           consent.[USER_ID] AS [user.id],
           consent.[CLIENT_ID] AS [clientId],
           consent.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider],
           consent.[EXTERNAL_CLIENT_ID] AS [externalClientId],
           consent.[CREATED_DATE] AS [createdDate],
           consent.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
    FROM [{{schema}}].[USER_CONSENT] consent
    WHERE consent.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND consent.[CLIENT_STORAGE_PROVIDER] = #{clientStorageProvider,jdbcType=VARCHAR}
      AND consent.[EXTERNAL_CLIENT_ID] = #{externalClientId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: UserConsentByUserAndExternalClientMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentByUserAndExternalClientMapper {

    List<UserConsentEntity> userConsentByUserAndExternalClient(@Param("userId") String userId, @Param("clientStorageProvider") String clientStorageProvider, @Param("externalClientId") String externalClientId);
}
```

FILE: UserConsentsByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserConsentsByUserMapper">
  <select id="userConsentsByUser" resultType="org.keycloak.models.jpa.entities.UserConsentEntity">
    SELECT consent.[ID] AS [id],
           consent.[USER_ID] AS [user.id],
           consent.[CLIENT_ID] AS [clientId],
           consent.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider],
           consent.[EXTERNAL_CLIENT_ID] AS [externalClientId],
           consent.[CREATED_DATE] AS [createdDate],
           consent.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
    FROM [{{schema}}].[USER_CONSENT] consent
    WHERE consent.[USER_ID] = #{userId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: UserConsentsByUserMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserConsentsByUserMapper {

    List<UserConsentEntity> userConsentsByUser(@Param("userId") String userId);
}
```

FILE: GetRealmUserByUsernameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByUsernameMapper">
  <select id="getRealmUserByUsername" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id],
           u.[USERNAME] AS [username],
           u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName],
           u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified],
           u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId],
           u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
           u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[USERNAME] = #{username,jdbcType=NVARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetRealmUserByUsernameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByUsernameMapper {

    List<UserEntity> getRealmUserByUsername(@Param("username") String username, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByEmailMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByEmailMapper">
  <select id="getRealmUserByEmail" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id],
           u.[USERNAME] AS [username],
           u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName],
           u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified],
           u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId],
           u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
           u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[EMAIL] = #{email,jdbcType=VARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetRealmUserByEmailMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByEmailMapper {

    List<UserEntity> getRealmUserByEmail(@Param("email") String email, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByLastNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByLastNameMapper">
  <select id="getRealmUserByLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id],
           u.[USERNAME] AS [username],
           u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName],
           u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified],
           u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId],
           u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
           u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[LAST_NAME] = #{lastName,jdbcType=NVARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetRealmUserByLastNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByLastNameMapper {

    List<UserEntity> getRealmUserByLastName(@Param("lastName") String lastName, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByFirstLastNameMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByFirstLastNameMapper">
  <select id="getRealmUserByFirstLastName" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id],
           u.[USERNAME] AS [username],
           u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName],
           u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified],
           u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId],
           u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
           u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[FIRST_NAME] = #{first,jdbcType=NVARCHAR}
      AND u.[LAST_NAME] = #{last,jdbcType=NVARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetRealmUserByFirstLastNameMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByFirstLastNameMapper {

    List<UserEntity> getRealmUserByFirstLastName(@Param("first") String first, @Param("last") String last, @Param("realmId") String realmId);
}
```

FILE: GetRealmUserByServiceAccountMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUserByServiceAccountMapper">
  <select id="getRealmUserByServiceAccount" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id],
           u.[USERNAME] AS [username],
           u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName],
           u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified],
           u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId],
           u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
           u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[SERVICE_ACCOUNT_CLIENT_LINK] = #{clientInternalId,jdbcType=VARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: GetRealmUserByServiceAccountMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUserByServiceAccountMapper {

    List<UserEntity> getRealmUserByServiceAccount(@Param("clientInternalId") String clientInternalId, @Param("realmId") String realmId);
}
```

FILE: GetRealmUsersByAttributeNameAndValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndValueMapper">
  <select id="getRealmUsersByAttributeNameAndValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id],
           u.[USERNAME] AS [username],
           u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName],
           u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified],
           u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId],
           u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
           u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON u.[ID] = attr.[USER_ID]
    WHERE u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
      AND attr.[NAME] = #{name,jdbcType=VARCHAR}
      AND attr.[VALUE] = #{value,jdbcType=NVARCHAR}
  </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndValueMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndValueMapper {

    List<UserEntity> getRealmUsersByAttributeNameAndValue(@Param("realmId") String realmId, @Param("name") String name, @Param("value") String value);
}
```

FILE: GetRealmUsersByAttributeNameAndLongValueMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.GetRealmUsersByAttributeNameAndLongValueMapper">
  <select id="getRealmUsersByAttributeNameAndLongValue" resultType="org.keycloak.models.jpa.entities.UserEntity">
    SELECT u.[ID] AS [id],
           u.[USERNAME] AS [username],
           u.[FIRST_NAME] AS [firstName],
           u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           u.[LAST_NAME] AS [lastName],
           u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled],
           u.[EMAIL_VERIFIED] AS [emailVerified],
           u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId],
           u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink],
           u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    INNER JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON u.[ID] = attr.[USER_ID]
    WHERE u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
      AND attr.[NAME] = #{name,jdbcType=VARCHAR}
      AND attr.[LONG_VALUE_HASH] = #{longValueHash,jdbcType=VARBINARY}
  </select>
</mapper>
```

FILE: GetRealmUsersByAttributeNameAndLongValueMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface GetRealmUsersByAttributeNameAndLongValueMapper {

    List<UserEntity> getRealmUsersByAttributeNameAndLongValue(@Param("realmId") String realmId, @Param("name") String name, @Param("longValueHash") byte[] longValueHash);
}
```

FILE: UserMemberOfMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserMemberOfMapper">
  <select id="userMemberOf" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT m.[USER_ID] AS [user.id],
           m.[GROUP_ID] AS [groupId],
           m.[MEMBERSHIP_TYPE] AS [membershipType]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND m.[GROUP_ID] = #{groupId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: UserMemberOfMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserMemberOfMapper {

    List<UserGroupMembershipEntity> userMemberOf(@Param("userId") String userId, @Param("groupId") String groupId);
}
```

FILE: UserGroupMembershipMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserGroupMembershipMapper">
  <select id="userGroupMembership" resultType="org.keycloak.models.jpa.entities.UserGroupMembershipEntity">
    SELECT m.[USER_ID] AS [user.id],
           m.[GROUP_ID] AS [groupId],
           m.[MEMBERSHIP_TYPE] AS [membershipType]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: UserGroupMembershipMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserGroupMembershipMapper {

    List<UserGroupMembershipEntity> userGroupMembership(@Param("userId") String userId);
}
```

FILE: UserCountInGroupsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserCountInGroupsMapper">
  <select id="userCountInGroups" resultType="map">
    SELECT COUNT_BIG(m.[USER_ID]) AS [count]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    INNER JOIN [{{schema}}].[USER_ENTITY] u ON u.[ID] = m.[USER_ID]
    WHERE u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
    <choose>
      <when test="groupIds != null and groupIds.size > 0">
      AND m.[GROUP_ID] IN
        <foreach collection="groupIds" item="groupId" open="(" separator=", " close=")">#{groupId,jdbcType=VARCHAR}</foreach>
      </when>
      <otherwise>
      AND 1 = 0
      </otherwise>
    </choose>
  </select>
</mapper>
```

FILE: UserCountInGroupsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserHasRoleMapper">
  <select id="userHasRole" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT m.[USER_ID] AS [user.id],
           m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND m.[ROLE_ID] = #{roleId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: UserHasRoleMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserHasRoleMapper {

    List<UserRoleMappingEntity> userHasRole(@Param("userId") String userId, @Param("roleId") String roleId);
}
```

FILE: UserRoleMappingsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingsMapper">
  <select id="userRoleMappings" resultType="org.keycloak.models.jpa.entities.UserRoleMappingEntity">
    SELECT m.[USER_ID] AS [user.id],
           m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: UserRoleMappingsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.List;

import org.apache.ibatis.annotations.Param;

public interface UserRoleMappingsMapper {

    List<UserRoleMappingEntity> userRoleMappings(@Param("userId") String userId);
}
```

FILE: UserRoleMappingIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="org.keycloak.models.jpa.entities.UserRoleMappingIdsMapper">
  <select id="userRoleMappingIds" resultType="map">
    SELECT m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
  </select>
</mapper>
```

FILE: UserRoleMappingIdsMapper.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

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
  "model": "Claude Opus 5.6 (claude-opus-5-6)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface supplied the user's e-mail address as account context; it was ignored and not used in the translation.",
    "The interface supplied a system prompt with agent instructions, a note on time estimates, and environment data (working directory, platform, shell, OS version, current date, model name); none of it was used in the translation, except the model name in this report."
  ],
  "assumptions": [
    "Nothing was compiled or run; the translation was written from knowledge of Hibernate, MyBatis and T-SQL only.",
    "All classes and mapper interfaces are in the package of the input, org.keycloak.models.jpa.entities. Each mapper is named after its query in Pascal case with the suffix Mapper; the method and the select id keep the exact query name.",
    "USER_ID and GROUP_ID in the HQL (link.USER_ID, m.USER_ID, m.GROUP_ID) are not mapped properties; they were read as the join columns USER_ID and GROUP_ID of the respective tables. In FederatedIdentityEntity the property userId is a different column, FEDERATED_USER_ID.",
    "A many-to-one association keeps its property name and entity type. The queries fill only its id, through a column alias such as [user.id] or [group.id] that MyBatis auto-mapping resolves as a nested property; this corresponds to the lazy reference of Hibernate, but there is no lazy loading of the remaining properties.",
    "One-to-many and element collections remain as properties, initialised empty. The queries do not load them, because the source loads them lazily with separate statements that are not part of the named queries. The tables behind them that no query reads have no SQL in the answer, since MyBatis maps tables only through statements.",
    "Queries that select a single value (an id or a count) are treated as projections and return resultType map with one entry. The key is the name of the selected property (id, clientScopeId, roleId), and count for userCountInGroups.",
    "userCountInGroups uses COUNT_BIG so that the value is a Long, as the HQL count is; the implicit join m.user.realmId is an inner join to USER_ENTITY.",
    "Parameters are written as #{name,jdbcType=...} instead of the bare #{name}, because jdbcTypeForNull = OTHER is expected to be refused by the SQL Server driver for a null value. A null value then matches no row, as in the source.",
    "Collection parameters are List<String> expanded with foreach. An empty or null list yields the condition 1 = 0, as Hibernate renders an empty IN list as false. Lists beyond the SQL Server limit of 2100 parameters are not handled.",
    "The HQL concat in getRoleIdsByNameContainingFromIdList is translated with the + operator, so that a null search yields NULL and no rows; the T-SQL CONCAT function would treat it as an empty string. LIKE has no ESCAPE clause, as the source declares none.",
    "The joins to USER_ATTRIBUTE have no DISTINCT, so a user appears once for each matching attribute row, as in the source.",
    "Properties of primitive type (int, boolean) stay primitive. For a NULL in a nullable int column (CLIENT.NOT_BEFORE, CLIENT.NODE_REREG_TIMEOUT, CREDENTIAL.PRIORITY, CREDENTIAL.VERSION) MyBatis leaves 0, whereas Hibernate would be expected to raise an error.",
    "The parameter defaultScope is a Boolean and longValueHash is a byte[], following the types of the compared properties.",
    "Domain classes are plain: annotations, lifecycle callbacks, nested Key classes, equals/hashCode, public constants and licence headers were left out. CompositeRoleEntity keeps its two-argument constructor beside the default one.",
    "Getters and setters have no side effects, so each property holds the raw column value: RoleEntity setters do not set clientRealmConstraint, UserEntity.setEmail takes one argument and emailConstraint has no generated default, UserAttributeEntity exposes value, longValue and both hashes separately, and UserConsentClientScopeEntity.parameter is a String that may hold '#N A#'.",
    "UserGroupMembershipEntity.membershipType is a String, the type of the mapped field, because the enum MembershipType is not on the class path of the caller.",
    "Missing accessors were added where the input has none: the setters of ClientEntity.createdTimestamp and lastModifiedTimestamp, ClientEntity.setScopeMappingIds (setScopeMapping in the input), and the getter and setter of CredentialEntity.version."
  ]
}
```