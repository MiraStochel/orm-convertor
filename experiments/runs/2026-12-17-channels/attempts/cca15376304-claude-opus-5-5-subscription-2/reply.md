FILE: ClientAttributeEntity.java | JavaEntity
```java
package Shop;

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
package Shop;

import java.util.Collection;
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
package Shop;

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
package Shop;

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
package Shop;

public class CompositeRoleEntity {

    private RoleEntity parentRole;
    private RoleEntity childRole;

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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

import java.util.Collection;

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
    private Collection<GroupAttributeEntity> attributes;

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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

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
package Shop;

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
<mapper namespace="Shop.GetClientByIdMapper">
  <select id="getClientById" resultType="Shop.ClientEntity">
    SELECT c.[ID] AS [id], c.[NAME] AS [name], c.[DESCRIPTION] AS [description], c.[CLIENT_ID] AS [clientId],
           c.[ENABLED] AS [enabled], c.[ALWAYS_DISPLAY_IN_CONSOLE] AS [alwaysDisplayInConsole], c.[SECRET] AS [secret],
           c.[REGISTRATION_TOKEN] AS [registrationToken], c.[CLIENT_AUTHENTICATOR_TYPE] AS [clientAuthenticatorType],
           c.[NOT_BEFORE] AS [notBefore], c.[PUBLIC_CLIENT] AS [publicClient], c.[PROTOCOL] AS [protocol],
           c.[FRONTCHANNEL_LOGOUT] AS [frontchannelLogout], c.[FULL_SCOPE_ALLOWED] AS [fullScopeAllowed],
           c.[REALM_ID] AS [realmId], c.[CREATED_TIMESTAMP] AS [createdTimestamp], c.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           c.[SURROGATE_AUTH_REQUIRED] AS [surrogateAuthRequired], c.[ROOT_URL] AS [rootUrl], c.[BASE_URL] AS [baseUrl],
           c.[MANAGEMENT_URL] AS [managementUrl], c.[BEARER_ONLY] AS [bearerOnly], c.[CONSENT_REQUIRED] AS [consentRequired],
           c.[STANDARD_FLOW_ENABLED] AS [standardFlowEnabled], c.[IMPLICIT_FLOW_ENABLED] AS [implicitFlowEnabled],
           c.[DIRECT_ACCESS_GRANTS_ENABLED] AS [directAccessGrantsEnabled], c.[SERVICE_ACCOUNTS_ENABLED] AS [serviceAccountsEnabled],
           c.[NODE_REREG_TIMEOUT] AS [nodeReRegistrationTimeout]
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[ID] = #{id,jdbcType=VARCHAR}
      AND c.[REALM_ID] = #{realm,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetAlwaysDisplayInConsoleClientsMapper">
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindClientIdByClientIdMapper">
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindClientByClientIdMapper">
  <select id="findClientByClientId" resultType="Shop.ClientEntity">
    SELECT c.[ID] AS [id], c.[NAME] AS [name], c.[DESCRIPTION] AS [description], c.[CLIENT_ID] AS [clientId],
           c.[ENABLED] AS [enabled], c.[ALWAYS_DISPLAY_IN_CONSOLE] AS [alwaysDisplayInConsole], c.[SECRET] AS [secret],
           c.[REGISTRATION_TOKEN] AS [registrationToken], c.[CLIENT_AUTHENTICATOR_TYPE] AS [clientAuthenticatorType],
           c.[NOT_BEFORE] AS [notBefore], c.[PUBLIC_CLIENT] AS [publicClient], c.[PROTOCOL] AS [protocol],
           c.[FRONTCHANNEL_LOGOUT] AS [frontchannelLogout], c.[FULL_SCOPE_ALLOWED] AS [fullScopeAllowed],
           c.[REALM_ID] AS [realmId], c.[CREATED_TIMESTAMP] AS [createdTimestamp], c.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp],
           c.[SURROGATE_AUTH_REQUIRED] AS [surrogateAuthRequired], c.[ROOT_URL] AS [rootUrl], c.[BASE_URL] AS [baseUrl],
           c.[MANAGEMENT_URL] AS [managementUrl], c.[BEARER_ONLY] AS [bearerOnly], c.[CONSENT_REQUIRED] AS [consentRequired],
           c.[STANDARD_FLOW_ENABLED] AS [standardFlowEnabled], c.[IMPLICIT_FLOW_ENABLED] AS [implicitFlowEnabled],
           c.[DIRECT_ACCESS_GRANTS_ENABLED] AS [directAccessGrantsEnabled], c.[SERVICE_ACCOUNTS_ENABLED] AS [serviceAccountsEnabled],
           c.[NODE_REREG_TIMEOUT] AS [nodeReRegistrationTimeout]
    FROM [{{schema}}].[CLIENT] c
    WHERE c.[CLIENT_ID] = #{clientId,jdbcType=VARCHAR}
      AND c.[REALM_ID] = #{realm,jdbcType=VARCHAR}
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

FILE: ClientScopeClientMappingIdsByClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.ClientScopeClientMappingIdsByClientMapper">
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
package Shop;

import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface ClientScopeClientMappingIdsByClientMapper {
    List<Map<String, Object>> clientScopeClientMappingIdsByClient(@Param("clientId") String clientId, @Param("defaultScope") boolean defaultScope);
}
```

FILE: GetClientScopeIdsMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientScopeIdsMapper">
  <select id="getClientScopeIds" resultType="map">
    SELECT s.[ID] AS [id]
    FROM [{{schema}}].[CLIENT_SCOPE] s
    WHERE s.[REALM_ID] = #{realm,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientScopesByProtocolMapper">
  <select id="getClientScopesByProtocol" resultType="Shop.ClientScopeEntity">
    SELECT s.[ID] AS [id], s.[NAME] AS [name], s.[DESCRIPTION] AS [description],
           s.[REALM_ID] AS [realmId], s.[PROTOCOL] AS [protocol]
    FROM [{{schema}}].[CLIENT_SCOPE] s
    WHERE s.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND s.[PROTOCOL] = #{protocol,jdbcType=VARCHAR}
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

FILE: CredentialByUserMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.CredentialByUserMapper">
  <select id="credentialByUser" resultType="Shop.CredentialEntity">
    SELECT cred.[ID] AS [id], cred.[TYPE] AS [type], cred.[USER_LABEL] AS [userLabel], cred.[CREATED_DATE] AS [createdDate],
           cred.[USER_ID] AS [user.id], cred.[SECRET_DATA] AS [secretData], cred.[CREDENTIAL_DATA] AS [credentialData],
           cred.[PRIORITY] AS [priority], cred.[SALT] AS [salt], cred.[VERSION] AS [version]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindFederatedIdentityByUserMapper">
  <select id="findFederatedIdentityByUser" resultType="Shop.FederatedIdentityEntity">
    SELECT link.[USER_ID] AS [user.id], link.[REALM_ID] AS [realmId], link.[IDENTITY_PROVIDER] AS [identityProvider],
           link.[FEDERATED_USER_ID] AS [userId], link.[FEDERATED_USERNAME] AS [userName], link.[TOKEN] AS [token]
    FROM [{{schema}}].[FEDERATED_IDENTITY] link
    WHERE link.[USER_ID] = #{userId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindFederatedIdentityByUserAndProviderMapper">
  <select id="findFederatedIdentityByUserAndProvider" resultType="Shop.FederatedIdentityEntity">
    SELECT link.[USER_ID] AS [user.id], link.[REALM_ID] AS [realmId], link.[IDENTITY_PROVIDER] AS [identityProvider],
           link.[FEDERATED_USER_ID] AS [userId], link.[FEDERATED_USERNAME] AS [userName], link.[TOKEN] AS [token]
    FROM [{{schema}}].[FEDERATED_IDENTITY] link
    WHERE link.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND link.[IDENTITY_PROVIDER] = #{identityProvider,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.FindUserByFederatedIdentityAndRealmMapper">
  <select id="findUserByFederatedIdentityAndRealm" resultType="Shop.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled], u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetGroupAttributesByNameAndValueMapper">
  <select id="getGroupAttributesByNameAndValue" resultType="Shop.GroupAttributeEntity">
    SELECT attr.[ID] AS [id], attr.[GROUP_ID] AS [group.id], attr.[NAME] AS [name], attr.[VALUE] AS [value]
    FROM [{{schema}}].[GROUP_ATTRIBUTE] attr
    WHERE attr.[NAME] = #{name,jdbcType=VARCHAR}
      AND attr.[VALUE] = #{value,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetGroupIdsByParentMapper">
  <select id="getGroupIdsByParent" resultType="map">
    SELECT u.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_GROUP] u
    WHERE u.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND u.[TYPE] = 0
      AND u.[PARENT_GROUP] = #{parent,jdbcType=VARCHAR}
    ORDER BY u.[NAME] ASC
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildGroupIdsByParentIdsMapper">
  <select id="getChildGroupIdsByParentIds" resultType="map">
    SELECT g.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_GROUP] g
    WHERE g.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND g.[TYPE] = 0
      AND
      <choose>
        <when test="parentIds != null and parentIds.size() > 0">
          g.[PARENT_GROUP] IN
          <foreach collection="parentIds" item="item" open="(" separator="," close=")">#{item,jdbcType=VARCHAR}</foreach>
        </when>
        <otherwise>1 = 0</otherwise>
      </choose>
  </select>
</mapper>
```

FILE: GetChildGroupIdsByParentIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetChildGroupIdsByParentIdsMapper {
    List<Map<String, Object>> getChildGroupIdsByParentIds(@Param("realm") String realm, @Param("parentIds") Collection<String> parentIds);
}
```

FILE: GroupHasRoleMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupHasRoleMapper">
  <select id="groupHasRole" resultType="Shop.GroupRoleMappingEntity">
    SELECT m.[GROUP_ID] AS [group.id], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId,jdbcType=VARCHAR}
      AND m.[ROLE_ID] = #{roleId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingsMapper">
  <select id="groupRoleMappings" resultType="Shop.GroupRoleMappingEntity">
    SELECT m.[GROUP_ID] AS [group.id], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GroupRoleMappingIdsMapper">
  <select id="groupRoleMappingIds" resultType="map">
    SELECT m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[GROUP_ROLE_MAPPING] m
    WHERE m.[GROUP_ID] = #{groupId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRolesMapper">
  <select id="getClientRoles" resultType="Shop.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client,jdbcType=VARCHAR}
    ORDER BY r.[NAME]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRoleIdsMapper">
  <select id="getClientRoleIds" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRoleByNameMapper">
  <select id="getClientRoleByName" resultType="Shop.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[NAME] = #{name,jdbcType=VARCHAR}
      AND r.[CLIENT] = #{client,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetClientRoleIdByNameMapper">
  <select id="getClientRoleIdByName" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[NAME] = #{name,jdbcType=VARCHAR}
      AND r.[CLIENT] = #{client,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.SearchForClientRolesMapper">
  <select id="searchForClientRoles" resultType="Shop.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT] = #{client,jdbcType=VARCHAR}
      AND (LOWER(r.[NAME]) LIKE #{search,jdbcType=VARCHAR}
           OR LOWER(r.[DESCRIPTION]) LIKE #{search,jdbcType=VARCHAR})
    ORDER BY r.[NAME]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRolesMapper">
  <select id="getRealmRoles" resultType="Shop.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0
      AND r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
    ORDER BY r.[NAME]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRoleIdsMapper">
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRoleByNameMapper">
  <select id="getRealmRoleByName" resultType="Shop.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0
      AND r.[NAME] = #{name,jdbcType=VARCHAR}
      AND r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmRoleIdByNameMapper">
  <select id="getRealmRoleIdByName" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0
      AND r.[NAME] = #{name,jdbcType=VARCHAR}
      AND r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.SearchForRealmRolesMapper">
  <select id="searchForRealmRoles" resultType="Shop.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[CLIENT_ROLE] = 0
      AND r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND (LOWER(r.[NAME]) LIKE #{search,jdbcType=VARCHAR}
           OR LOWER(r.[DESCRIPTION]) LIKE #{search,jdbcType=VARCHAR})
    ORDER BY r.[NAME]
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleIdsFromIdListMapper">
  <select id="getRoleIdsFromIdList" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND
      <choose>
        <when test="ids != null and ids.size() > 0">
          r.[ID] IN
          <foreach collection="ids" item="item" open="(" separator="," close=")">#{item,jdbcType=VARCHAR}</foreach>
        </when>
        <otherwise>1 = 0</otherwise>
      </choose>
    ORDER BY r.[NAME] ASC
  </select>
</mapper>
```

FILE: GetRoleIdsFromIdListMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsFromIdListMapper {
    List<Map<String, Object>> getRoleIdsFromIdList(@Param("realm") String realm, @Param("ids") Collection<String> ids);
}
```

FILE: GetRoleIdsByNameContainingFromIdListMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRoleIdsByNameContainingFromIdListMapper">
  <select id="getRoleIdsByNameContainingFromIdList" resultType="map">
    SELECT r.[ID] AS [id]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    WHERE r.[REALM_ID] = #{realm,jdbcType=VARCHAR}
      AND LOWER(r.[NAME]) LIKE LOWER(CONCAT('%', #{search,jdbcType=VARCHAR}, '%'))
      AND
      <choose>
        <when test="ids != null and ids.size() > 0">
          r.[ID] IN
          <foreach collection="ids" item="item" open="(" separator="," close=")">#{item,jdbcType=VARCHAR}</foreach>
        </when>
        <otherwise>1 = 0</otherwise>
      </choose>
    ORDER BY r.[NAME] ASC
  </select>
</mapper>
```

FILE: GetRoleIdsByNameContainingFromIdListMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface GetRoleIdsByNameContainingFromIdListMapper {
    List<Map<String, Object>> getRoleIdsByNameContainingFromIdList(@Param("realm") String realm, @Param("search") String search, @Param("ids") Collection<String> ids);
}
```

FILE: GetChildRolesMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildRolesMapper">
  <select id="getChildRoles" resultType="Shop.RoleEntity">
    SELECT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
    WHERE c.[COMPOSITE] = #{parentRoleId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetChildRolesFromParentIdsMapper">
  <select id="getChildRolesFromParentIds" resultType="Shop.RoleEntity">
    SELECT DISTINCT r.[ID] AS [id], r.[NAME] AS [name], r.[DESCRIPTION] AS [description], r.[REALM_ID] AS [realmId],
           r.[CLIENT_ROLE] AS [clientRole], r.[CLIENT] AS [clientId], r.[CLIENT_REALM_CONSTRAINT] AS [clientRealmConstraint]
    FROM [{{schema}}].[KEYCLOAK_ROLE] r
    JOIN [{{schema}}].[COMPOSITE_ROLE] c ON r.[ID] = c.[CHILD_ROLE]
    WHERE
      <choose>
        <when test="parentRoleIds != null and parentRoleIds.size() > 0">
          c.[COMPOSITE] IN
          <foreach collection="parentRoleIds" item="item" open="(" separator="," close=")">#{item,jdbcType=VARCHAR}</foreach>
        </when>
        <otherwise>1 = 0</otherwise>
      </choose>
  </select>
</mapper>
```

FILE: GetChildRolesFromParentIdsMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import org.apache.ibatis.annotations.Param;

public interface GetChildRolesFromParentIdsMapper {
    List<RoleEntity> getChildRolesFromParentIds(@Param("parentRoleIds") Collection<String> parentRoleIds);
}
```

FILE: UserConsentByUserAndClientMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentByUserAndClientMapper">
  <select id="userConsentByUserAndClient" resultType="Shop.UserConsentEntity">
    SELECT consent.[ID] AS [id], consent.[USER_ID] AS [user.id], consent.[CLIENT_ID] AS [clientId],
           consent.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider], consent.[EXTERNAL_CLIENT_ID] AS [externalClientId],
           consent.[CREATED_DATE] AS [createdDate], consent.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
    FROM [{{schema}}].[USER_CONSENT] consent
    WHERE consent.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND consent.[CLIENT_ID] = #{clientId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentByUserAndExternalClientMapper">
  <select id="userConsentByUserAndExternalClient" resultType="Shop.UserConsentEntity">
    SELECT consent.[ID] AS [id], consent.[USER_ID] AS [user.id], consent.[CLIENT_ID] AS [clientId],
           consent.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider], consent.[EXTERNAL_CLIENT_ID] AS [externalClientId],
           consent.[CREATED_DATE] AS [createdDate], consent.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
    FROM [{{schema}}].[USER_CONSENT] consent
    WHERE consent.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND consent.[CLIENT_STORAGE_PROVIDER] = #{clientStorageProvider,jdbcType=VARCHAR}
      AND consent.[EXTERNAL_CLIENT_ID] = #{externalClientId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserConsentsByUserMapper">
  <select id="userConsentsByUser" resultType="Shop.UserConsentEntity">
    SELECT consent.[ID] AS [id], consent.[USER_ID] AS [user.id], consent.[CLIENT_ID] AS [clientId],
           consent.[CLIENT_STORAGE_PROVIDER] AS [clientStorageProvider], consent.[EXTERNAL_CLIENT_ID] AS [externalClientId],
           consent.[CREATED_DATE] AS [createdDate], consent.[LAST_UPDATED_DATE] AS [lastUpdatedDate]
    FROM [{{schema}}].[USER_CONSENT] consent
    WHERE consent.[USER_ID] = #{userId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByUsernameMapper">
  <select id="getRealmUserByUsername" resultType="Shop.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled], u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[USERNAME] = #{username,jdbcType=VARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByEmailMapper">
  <select id="getRealmUserByEmail" resultType="Shop.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled], u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[EMAIL] = #{email,jdbcType=VARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByLastNameMapper">
  <select id="getRealmUserByLastName" resultType="Shop.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled], u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[LAST_NAME] = #{lastName,jdbcType=VARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByFirstLastNameMapper">
  <select id="getRealmUserByFirstLastName" resultType="Shop.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled], u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[FIRST_NAME] = #{first,jdbcType=VARCHAR}
      AND u.[LAST_NAME] = #{last,jdbcType=VARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUserByServiceAccountMapper">
  <select id="getRealmUserByServiceAccount" resultType="Shop.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled], u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    WHERE u.[SERVICE_ACCOUNT_CLIENT_LINK] = #{clientInternalId,jdbcType=VARCHAR}
      AND u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUsersByAttributeNameAndValueMapper">
  <select id="getRealmUsersByAttributeNameAndValue" resultType="Shop.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled], u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.[USER_ID] = u.[ID]
    WHERE u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
      AND attr.[NAME] = #{name,jdbcType=VARCHAR}
      AND attr.[VALUE] = #{value,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.GetRealmUsersByAttributeNameAndLongValueMapper">
  <select id="getRealmUsersByAttributeNameAndLongValue" resultType="Shop.UserEntity">
    SELECT u.[ID] AS [id], u.[USERNAME] AS [username], u.[FIRST_NAME] AS [firstName], u.[CREATED_TIMESTAMP] AS [createdTimestamp],
           u.[LAST_MODIFIED_TIMESTAMP] AS [lastModifiedTimestamp], u.[LAST_NAME] AS [lastName], u.[EMAIL] AS [email],
           u.[ENABLED] AS [enabled], u.[EMAIL_VERIFIED] AS [emailVerified], u.[EMAIL_CONSTRAINT] AS [emailConstraint],
           u.[REALM_ID] AS [realmId], u.[FEDERATION_LINK] AS [federationLink],
           u.[SERVICE_ACCOUNT_CLIENT_LINK] AS [serviceAccountClientLink], u.[NOT_BEFORE] AS [notBefore]
    FROM [{{schema}}].[USER_ENTITY] u
    JOIN [{{schema}}].[USER_ATTRIBUTE] attr ON attr.[USER_ID] = u.[ID]
    WHERE u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
      AND attr.[NAME] = #{name,jdbcType=VARCHAR}
      AND attr.[LONG_VALUE_HASH] = #{longValueHash,jdbcType=VARBINARY}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserMemberOfMapper">
  <select id="userMemberOf" resultType="Shop.UserGroupMembershipEntity">
    SELECT m.[USER_ID] AS [user.id], m.[GROUP_ID] AS [groupId], m.[MEMBERSHIP_TYPE] AS [membershipType]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND m.[GROUP_ID] = #{groupId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserGroupMembershipMapper">
  <select id="userGroupMembership" resultType="Shop.UserGroupMembershipEntity">
    SELECT m.[USER_ID] AS [user.id], m.[GROUP_ID] AS [groupId], m.[MEMBERSHIP_TYPE] AS [membershipType]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserCountInGroupsMapper">
  <select id="userCountInGroups" resultType="map">
    SELECT COUNT_BIG(m.[USER_ID]) AS [count]
    FROM [{{schema}}].[USER_GROUP_MEMBERSHIP] m
    JOIN [{{schema}}].[USER_ENTITY] u ON u.[ID] = m.[USER_ID]
    WHERE u.[REALM_ID] = #{realmId,jdbcType=VARCHAR}
      AND
      <choose>
        <when test="groupIds != null and groupIds.size() > 0">
          m.[GROUP_ID] IN
          <foreach collection="groupIds" item="item" open="(" separator="," close=")">#{item,jdbcType=VARCHAR}</foreach>
        </when>
        <otherwise>1 = 0</otherwise>
      </choose>
  </select>
</mapper>
```

FILE: UserCountInGroupsMapper.java | JavaQuery
```java
package Shop;

import java.util.Collection;
import java.util.List;
import java.util.Map;
import org.apache.ibatis.annotations.Param;

public interface UserCountInGroupsMapper {
    List<Map<String, Object>> userCountInGroups(@Param("realmId") String realmId, @Param("groupIds") Collection<String> groupIds);
}
```

FILE: UserHasRoleMapper.xml | XML
```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserHasRoleMapper">
  <select id="userHasRole" resultType="Shop.UserRoleMappingEntity">
    SELECT m.[USER_ID] AS [user.id], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
      AND m.[ROLE_ID] = #{roleId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingsMapper">
  <select id="userRoleMappings" resultType="Shop.UserRoleMappingEntity">
    SELECT m.[USER_ID] AS [user.id], m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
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
<!DOCTYPE mapper PUBLIC "-//mybatis.org//DTD Mapper 3.0//EN" "https://mybatis.org/dtd/mybatis-3-mapper.dtd">
<mapper namespace="Shop.UserRoleMappingIdsMapper">
  <select id="userRoleMappingIds" resultType="map">
    SELECT m.[ROLE_ID] AS [roleId]
    FROM [{{schema}}].[USER_ROLE_MAPPING] m
    WHERE m.[USER_ID] = #{userId,jdbcType=VARCHAR}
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
  "model": "Claude Opus 5.5 (claude-opus-5-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [
    "The interface (Claude Code / Claude Agent SDK) automatically attached a 'userEmail' context entry identifying the user; it was ignored, not used in the translation, and is not repeated here because it is private.",
    "The interface supplied an environment description (working directory, platform, shell, OS version, date, model name); it was ignored except for the model name stated in this report."
  ],
  "assumptions": [
    "Package: all classes go in package 'Shop', as the task literally writes twice ('package Shop;'), rather than the input's package org.keycloak.models.jpa.entities; every mapper namespace and resultType uses 'Shop.'.",
    "One mapper per named query; the mapper is named after the query with its first letter capitalised and the suffix 'Mapper' (e.g. getClientById -> GetClientByIdMapper); the method name is the query name. 47 read-only named queries are translated; the queries the input already leaves out stay out.",
    "Projections (scalar selects such as 'select x.id' and the count) use resultType=\"map\" and the interface returns List<Map<String, Object>>; the map key is the alias given in the SQL (the source property name, e.g. 'id', 'roleId', 'clientScopeId'; 'count' for userCountInGroups).",
    "Entity results map by column aliases equal to the property names (no mapUnderscoreToCamelCase is assumed). A many-to-one association is kept as a property of the associated domain type and filled with only its key through MyBatis nested auto-mapping ('USER_ID AS [user.id]', 'GROUP_ID AS [group.id]'); the associated row is not loaded, as with Hibernate's lazy proxies.",
    "Collections (one-to-many and element collections: attributes, webOrigins, redirectUris, scopeMappingIds, protocolMappers, credentials, etc.) are kept as plain properties with getter and setter but are not populated by any query, since none of the source queries fetches them.",
    "Domain classes are plain beans: the composite-key nested Key classes, equals/hashCode, lifecycle callbacks, public static constants (ID_MAX_LENGTH, TOP_PARENT_ID, NOT_AVAILABLE_PARAM) and accessor logic are dropped. Getters/setters with special shapes are made plain: UserEntity.setEmail(String) instead of setEmail(String, boolean); ClientEntity.setScopeMappingIds instead of setScopeMapping; UserAttributeEntity.getValue returns the VALUE column only (longValue has its own property); UserConsentClientScopeEntity.getParameter returns String instead of Optional<String>; UserGroupMembershipEntity.membershipType is a String because MembershipType is outside the excerpt; RoleEntity setters no longer also set clientRealmConstraint.",
    "Rewritten queries that compare 'X.USER_ID'/'X.GROUP_ID' are read as comparisons of the foreign-key column; 'consent.user.id' is the USER_ID column; the correlated EXISTS forms are kept as EXISTS subqueries; 'm.user.realmId' is an inner join to USER_ENTITY.",
    "Joins through an association without fetch (getRealmUsersByAttributeNameAndValue/LongValue) return one row per matching attribute, as Hibernate 6+/7 does without deduplication; getChildRolesFromParentIds keeps SELECT DISTINCT.",
    "IN-list parameters are typed Collection<String> and expanded with <foreach>; an empty or null collection renders '1 = 0' (no match), matching Hibernate's handling of an empty IN list.",
    "HQL concat in getRoleIdsByNameContainingFromIdList is rendered with T-SQL CONCAT, which treats a NULL argument as an empty string (assumed to match Hibernate's null-safe concatenation on SQL Server).",
    "count(m.USER_ID) is rendered as COUNT_BIG so the value is a Long like Hibernate's count result.",
    "Boolean literals true/false are rendered as 1/0 against bit columns; the boolean parameter defaultScope is sent as BIT.",
    "Every parameter carries an explicit jdbcType (VARCHAR for strings, BIT for boolean, VARBINARY for byte[]) so that a null argument binds on SQL Server; a null argument then compares as '= NULL' and matches no row, as in Hibernate.",
    "Primitive properties (int notBefore, nodeReRegistrationTimeout, priority) stay at their default when the column is NULL, since MyBatis skips setters for null values."
  ]
}
```