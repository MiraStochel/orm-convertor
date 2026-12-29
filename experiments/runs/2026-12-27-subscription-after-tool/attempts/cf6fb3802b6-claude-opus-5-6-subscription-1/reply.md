FILE: ClientAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "CLIENT_ATTRIBUTES", schema = "{{schema}}")
@IdClass(ClientAttributeEntity.Key.class)
public class ClientAttributeEntity {

    @Id
    @Column(name = "CLIENT_ID", length = 36)
    private String CLIENT_ID;

    @Id
    @Column(name = "NAME", length = 255)
    private String name;

    @Column(name = "VALUE", nullable = true, columnDefinition = "nvarchar(255)")
    private String value;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CLIENT_ID", referencedColumnName = "ID", nullable = false, insertable = false, updatable = false)
    private ClientEntity client;

    public static class Key implements Serializable {
        private String CLIENT_ID;
        private String name;

        public Key() {
        }

        public Key(String CLIENT_ID, String name) {
            this.CLIENT_ID = CLIENT_ID;
            this.name = name;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(CLIENT_ID, other.CLIENT_ID)
                && Objects.equals(name, other.name);
        }

        @Override
        public int hashCode() {
            return Objects.hash(CLIENT_ID, name);
        }
    }

    public String getCLIENT_ID() {
        return CLIENT_ID;
    }

    public void setCLIENT_ID(String value) {
        this.CLIENT_ID = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public ClientEntity getClient() {
        return client;
    }

    public void setClient(ClientEntity value) {
        this.client = value;
    }
}
```

FILE: ClientEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "CLIENT", schema = "{{schema}}", uniqueConstraints = { @UniqueConstraint(name = "UK_B71CJLBENV945RB6GCON438AT", columnNames = { "REALM_ID", "CLIENT_ID" }) })
public class ClientEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "NAME", length = 255, nullable = true, columnDefinition = "nvarchar(255)")
    private String name;

    @Column(name = "DESCRIPTION", length = 255, nullable = true, columnDefinition = "nvarchar(255)")
    private String description;

    @Column(name = "CLIENT_ID", length = 255, nullable = true)
    private String clientId;

    @Column(name = "ENABLED", nullable = false)
    private boolean enabled;

    @Column(name = "ALWAYS_DISPLAY_IN_CONSOLE", nullable = false)
    private boolean alwaysDisplayInConsole;

    @Column(name = "SECRET", length = 255, nullable = true)
    private String secret;

    @Column(name = "REGISTRATION_TOKEN", length = 255, nullable = true)
    private String registrationToken;

    @Column(name = "CLIENT_AUTHENTICATOR_TYPE", length = 255, nullable = true)
    private String clientAuthenticatorType;

    @Column(name = "NOT_BEFORE", nullable = false)
    private int notBefore;

    @Column(name = "PUBLIC_CLIENT", nullable = false)
    private boolean publicClient;

    @Column(name = "PROTOCOL", length = 255, nullable = true)
    private String protocol;

    @Column(name = "FRONTCHANNEL_LOGOUT", nullable = false)
    private boolean frontchannelLogout;

    @Column(name = "FULL_SCOPE_ALLOWED", nullable = false)
    private boolean fullScopeAllowed;

    @Column(name = "REALM_ID", length = 36, nullable = true)
    private String realmId;

    @Column(name = "CREATED_TIMESTAMP", nullable = true)
    private Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP", nullable = true)
    private Long lastModifiedTimestamp;

    @Column(name = "SURROGATE_AUTH_REQUIRED", nullable = false)
    private boolean surrogateAuthRequired;

    @Column(name = "ROOT_URL", length = 255, nullable = true)
    private String rootUrl;

    @Column(name = "BASE_URL", length = 255, nullable = true)
    private String baseUrl;

    @Column(name = "MANAGEMENT_URL", length = 255, nullable = true)
    private String managementUrl;

    @Column(name = "BEARER_ONLY", nullable = false)
    private boolean bearerOnly;

    @Column(name = "CONSENT_REQUIRED", nullable = false)
    private boolean consentRequired;

    @Column(name = "STANDARD_FLOW_ENABLED", nullable = false)
    private boolean standardFlowEnabled;

    @Column(name = "IMPLICIT_FLOW_ENABLED", nullable = false)
    private boolean implicitFlowEnabled;

    @Column(name = "DIRECT_ACCESS_GRANTS_ENABLED", nullable = false)
    private boolean directAccessGrantsEnabled;

    @Column(name = "SERVICE_ACCOUNTS_ENABLED", nullable = false)
    private boolean serviceAccountsEnabled;

    @Column(name = "NODE_REREG_TIMEOUT", nullable = false)
    private int nodeReRegistrationTimeout;

    @OneToMany(mappedBy = "client")
    private List<ClientAttributeEntity> attributes = new ArrayList<>();

    @OneToMany(mappedBy = "client")
    private List<ProtocolMapperEntity> protocolMappers = new ArrayList<>();

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String value) {
        this.clientId = value;
    }

    public boolean isEnabled() {
        return enabled;
    }

    public void setEnabled(boolean value) {
        this.enabled = value;
    }

    public boolean isAlwaysDisplayInConsole() {
        return alwaysDisplayInConsole;
    }

    public void setAlwaysDisplayInConsole(boolean value) {
        this.alwaysDisplayInConsole = value;
    }

    public String getSecret() {
        return secret;
    }

    public void setSecret(String value) {
        this.secret = value;
    }

    public String getRegistrationToken() {
        return registrationToken;
    }

    public void setRegistrationToken(String value) {
        this.registrationToken = value;
    }

    public String getClientAuthenticatorType() {
        return clientAuthenticatorType;
    }

    public void setClientAuthenticatorType(String value) {
        this.clientAuthenticatorType = value;
    }

    public int getNotBefore() {
        return notBefore;
    }

    public void setNotBefore(int value) {
        this.notBefore = value;
    }

    public boolean isPublicClient() {
        return publicClient;
    }

    public void setPublicClient(boolean value) {
        this.publicClient = value;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String value) {
        this.protocol = value;
    }

    public boolean isFrontchannelLogout() {
        return frontchannelLogout;
    }

    public void setFrontchannelLogout(boolean value) {
        this.frontchannelLogout = value;
    }

    public boolean isFullScopeAllowed() {
        return fullScopeAllowed;
    }

    public void setFullScopeAllowed(boolean value) {
        this.fullScopeAllowed = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        this.realmId = value;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public boolean isSurrogateAuthRequired() {
        return surrogateAuthRequired;
    }

    public void setSurrogateAuthRequired(boolean value) {
        this.surrogateAuthRequired = value;
    }

    public String getRootUrl() {
        return rootUrl;
    }

    public void setRootUrl(String value) {
        this.rootUrl = value;
    }

    public String getBaseUrl() {
        return baseUrl;
    }

    public void setBaseUrl(String value) {
        this.baseUrl = value;
    }

    public String getManagementUrl() {
        return managementUrl;
    }

    public void setManagementUrl(String value) {
        this.managementUrl = value;
    }

    public boolean isBearerOnly() {
        return bearerOnly;
    }

    public void setBearerOnly(boolean value) {
        this.bearerOnly = value;
    }

    public boolean isConsentRequired() {
        return consentRequired;
    }

    public void setConsentRequired(boolean value) {
        this.consentRequired = value;
    }

    public boolean isStandardFlowEnabled() {
        return standardFlowEnabled;
    }

    public void setStandardFlowEnabled(boolean value) {
        this.standardFlowEnabled = value;
    }

    public boolean isImplicitFlowEnabled() {
        return implicitFlowEnabled;
    }

    public void setImplicitFlowEnabled(boolean value) {
        this.implicitFlowEnabled = value;
    }

    public boolean isDirectAccessGrantsEnabled() {
        return directAccessGrantsEnabled;
    }

    public void setDirectAccessGrantsEnabled(boolean value) {
        this.directAccessGrantsEnabled = value;
    }

    public boolean isServiceAccountsEnabled() {
        return serviceAccountsEnabled;
    }

    public void setServiceAccountsEnabled(boolean value) {
        this.serviceAccountsEnabled = value;
    }

    public int getNodeReRegistrationTimeout() {
        return nodeReRegistrationTimeout;
    }

    public void setNodeReRegistrationTimeout(int value) {
        this.nodeReRegistrationTimeout = value;
    }

    public List<ClientAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(List<ClientAttributeEntity> value) {
        this.attributes = value;
    }

    public List<ProtocolMapperEntity> getProtocolMappers() {
        return protocolMappers;
    }

    public void setProtocolMappers(List<ProtocolMapperEntity> value) {
        this.protocolMappers = value;
    }
}
```

FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "CLIENT_SCOPE_ATTRIBUTES", schema = "{{schema}}")
@IdClass(ClientScopeAttributeEntity.Key.class)
public class ClientScopeAttributeEntity {

    @Id
    @Column(name = "SCOPE_ID", length = 36)
    private String SCOPE_ID;

    @Id
    @Column(name = "NAME", length = 255)
    private String name;

    @Column(name = "VALUE", length = 2048, nullable = true)
    private String value;

    @ManyToOne(optional = false)
    @JoinColumn(name = "SCOPE_ID", referencedColumnName = "ID", nullable = false, insertable = false, updatable = false)
    private ClientScopeEntity clientScope;

    public static class Key implements Serializable {
        private String SCOPE_ID;
        private String name;

        public Key() {
        }

        public Key(String SCOPE_ID, String name) {
            this.SCOPE_ID = SCOPE_ID;
            this.name = name;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(SCOPE_ID, other.SCOPE_ID)
                && Objects.equals(name, other.name);
        }

        @Override
        public int hashCode() {
            return Objects.hash(SCOPE_ID, name);
        }
    }

    public String getSCOPE_ID() {
        return SCOPE_ID;
    }

    public void setSCOPE_ID(String value) {
        this.SCOPE_ID = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity value) {
        this.clientScope = value;
    }
}
```

FILE: ClientScopeClientMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "CLIENT_SCOPE_CLIENT", schema = "{{schema}}")
@IdClass(ClientScopeClientMappingEntity.Key.class)
public class ClientScopeClientMappingEntity {

    @Id
    @Column(name = "SCOPE_ID", length = 255)
    private String clientScopeId;

    @Id
    @Column(name = "CLIENT_ID", length = 255)
    private String clientId;

    @Column(name = "DEFAULT_SCOPE", nullable = false)
    private boolean defaultScope;

    public static class Key implements Serializable {
        private String clientScopeId;
        private String clientId;

        public Key() {
        }

        public Key(String clientScopeId, String clientId) {
            this.clientScopeId = clientScopeId;
            this.clientId = clientId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(clientScopeId, other.clientScopeId)
                && Objects.equals(clientId, other.clientId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(clientScopeId, clientId);
        }
    }

    public String getClientScopeId() {
        return clientScopeId;
    }

    public void setClientScopeId(String value) {
        this.clientScopeId = value;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String value) {
        this.clientId = value;
    }

    public boolean isDefaultScope() {
        return defaultScope;
    }

    public void setDefaultScope(boolean value) {
        this.defaultScope = value;
    }
}
```

FILE: ClientScopeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "CLIENT_SCOPE", schema = "{{schema}}", uniqueConstraints = { @UniqueConstraint(name = "UK_CLI_SCOPE", columnNames = { "REALM_ID", "NAME" }) })
public class ClientScopeEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "NAME", length = 255, nullable = true)
    private String name;

    @Column(name = "DESCRIPTION", length = 255, nullable = true, columnDefinition = "nvarchar(255)")
    private String description;

    @Column(name = "REALM_ID", length = 36, nullable = true)
    private String realmId;

    @Column(name = "PROTOCOL", length = 255, nullable = true)
    private String protocol;

    @OneToMany(mappedBy = "clientScope")
    private List<ProtocolMapperEntity> protocolMappers = new ArrayList<>();

    @OneToMany(mappedBy = "clientScope")
    private List<ClientScopeAttributeEntity> attributes = new ArrayList<>();

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        this.realmId = value;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String value) {
        this.protocol = value;
    }

    public List<ProtocolMapperEntity> getProtocolMappers() {
        return protocolMappers;
    }

    public void setProtocolMappers(List<ProtocolMapperEntity> value) {
        this.protocolMappers = value;
    }

    public List<ClientScopeAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(List<ClientScopeAttributeEntity> value) {
        this.attributes = value;
    }
}
```

FILE: ClientScopeRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "CLIENT_SCOPE_ROLE_MAPPING", schema = "{{schema}}")
@IdClass(ClientScopeRoleMappingEntity.Key.class)
public class ClientScopeRoleMappingEntity {

    @Id
    @Column(name = "SCOPE_ID", length = 36)
    private String SCOPE_ID;

    @Id
    @Column(name = "ROLE_ID", length = 36)
    private String ROLE_ID;

    @ManyToOne(optional = false)
    @JoinColumn(name = "SCOPE_ID", referencedColumnName = "ID", nullable = false, insertable = false, updatable = false)
    private ClientScopeEntity clientScope;

    @ManyToOne(optional = false)
    @JoinColumn(name = "ROLE_ID", referencedColumnName = "ID", nullable = false, insertable = false, updatable = false)
    private RoleEntity role;

    public static class Key implements Serializable {
        private String SCOPE_ID;
        private String ROLE_ID;

        public Key() {
        }

        public Key(String SCOPE_ID, String ROLE_ID) {
            this.SCOPE_ID = SCOPE_ID;
            this.ROLE_ID = ROLE_ID;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(SCOPE_ID, other.SCOPE_ID)
                && Objects.equals(ROLE_ID, other.ROLE_ID);
        }

        @Override
        public int hashCode() {
            return Objects.hash(SCOPE_ID, ROLE_ID);
        }
    }

    public String getSCOPE_ID() {
        return SCOPE_ID;
    }

    public void setSCOPE_ID(String value) {
        this.SCOPE_ID = value;
    }

    public String getROLE_ID() {
        return ROLE_ID;
    }

    public void setROLE_ID(String value) {
        this.ROLE_ID = value;
    }

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity value) {
        this.clientScope = value;
    }

    public RoleEntity getRole() {
        return role;
    }

    public void setRole(RoleEntity value) {
        this.role = value;
    }
}
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "COMPOSITE_ROLE", schema = "{{schema}}")
@IdClass(CompositeRoleEntity.Key.class)
public class CompositeRoleEntity {

    @Id
    @Column(name = "COMPOSITE", length = 36)
    private String COMPOSITE;

    @Id
    @Column(name = "CHILD_ROLE", length = 36)
    private String CHILD_ROLE;

    @ManyToOne(optional = false)
    @JoinColumn(name = "COMPOSITE", referencedColumnName = "ID", nullable = false, insertable = false, updatable = false)
    private RoleEntity parentRole;

    @ManyToOne(optional = false)
    @JoinColumn(name = "CHILD_ROLE", referencedColumnName = "ID", nullable = false, insertable = false, updatable = false)
    private RoleEntity childRole;

    public static class Key implements Serializable {
        private String COMPOSITE;
        private String CHILD_ROLE;

        public Key() {
        }

        public Key(String COMPOSITE, String CHILD_ROLE) {
            this.COMPOSITE = COMPOSITE;
            this.CHILD_ROLE = CHILD_ROLE;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(COMPOSITE, other.COMPOSITE)
                && Objects.equals(CHILD_ROLE, other.CHILD_ROLE);
        }

        @Override
        public int hashCode() {
            return Objects.hash(COMPOSITE, CHILD_ROLE);
        }
    }

    public String getCOMPOSITE() {
        return COMPOSITE;
    }

    public void setCOMPOSITE(String value) {
        this.COMPOSITE = value;
    }

    public String getCHILD_ROLE() {
        return CHILD_ROLE;
    }

    public void setCHILD_ROLE(String value) {
        this.CHILD_ROLE = value;
    }

    public RoleEntity getParentRole() {
        return parentRole;
    }

    public void setParentRole(RoleEntity value) {
        this.parentRole = value;
    }

    public RoleEntity getChildRole() {
        return childRole;
    }

    public void setChildRole(RoleEntity value) {
        this.childRole = value;
    }
}
```

FILE: CredentialEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Version;

@Entity
@Table(name = "CREDENTIAL", schema = "{{schema}}")
public class CredentialEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "TYPE", length = 255, nullable = true)
    private String type;

    @Column(name = "USER_LABEL", length = 255, nullable = true)
    private String userLabel;

    @Column(name = "CREATED_DATE", nullable = true)
    private Long createdDate;

    @Column(name = "SECRET_DATA", nullable = true)
    private String secretData;

    @Column(name = "CREDENTIAL_DATA", nullable = true)
    private String credentialData;

    @Column(name = "PRIORITY", nullable = false)
    private int priority;

    @Column(name = "SALT", length = 16, nullable = true)
    private byte[] salt;

    @Version
    @Column(name = "VERSION", nullable = false)
    private int version;

    @ManyToOne
    @JoinColumn(name = "USER_ID", referencedColumnName = "ID")
    private UserEntity user;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getType() {
        return type;
    }

    public void setType(String value) {
        this.type = value;
    }

    public String getUserLabel() {
        return userLabel;
    }

    public void setUserLabel(String value) {
        this.userLabel = value;
    }

    public Long getCreatedDate() {
        return createdDate;
    }

    public void setCreatedDate(Long value) {
        this.createdDate = value;
    }

    public String getSecretData() {
        return secretData;
    }

    public void setSecretData(String value) {
        this.secretData = value;
    }

    public String getCredentialData() {
        return credentialData;
    }

    public void setCredentialData(String value) {
        this.credentialData = value;
    }

    public int getPriority() {
        return priority;
    }

    public void setPriority(int value) {
        this.priority = value;
    }

    public byte[] getSalt() {
        return salt;
    }

    public void setSalt(byte[] value) {
        this.salt = value;
    }

    public int getVersion() {
        return version;
    }

    public void setVersion(int value) {
        this.version = value;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity value) {
        this.user = value;
    }
}
```

FILE: FederatedIdentityEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "FEDERATED_IDENTITY", schema = "{{schema}}")
@IdClass(FederatedIdentityEntity.Key.class)
public class FederatedIdentityEntity {

    @Id
    @Column(name = "USER_ID", length = 36)
    private String USER_ID;

    @Id
    @Column(name = "IDENTITY_PROVIDER", length = 255)
    private String identityProvider;

    @Column(name = "REALM_ID", length = 36, nullable = true)
    private String realmId;

    @Column(name = "FEDERATED_USER_ID", length = 255, nullable = true)
    private String userId;

    @Column(name = "FEDERATED_USERNAME", length = 255, nullable = true)
    private String userName;

    @Column(name = "TOKEN", nullable = true)
    private String token;

    @ManyToOne(optional = false)
    @JoinColumn(name = "USER_ID", referencedColumnName = "ID", nullable = false, insertable = false, updatable = false)
    private UserEntity user;

    public static class Key implements Serializable {
        private String USER_ID;
        private String identityProvider;

        public Key() {
        }

        public Key(String USER_ID, String identityProvider) {
            this.USER_ID = USER_ID;
            this.identityProvider = identityProvider;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(USER_ID, other.USER_ID)
                && Objects.equals(identityProvider, other.identityProvider);
        }

        @Override
        public int hashCode() {
            return Objects.hash(USER_ID, identityProvider);
        }
    }

    public String getUSER_ID() {
        return USER_ID;
    }

    public void setUSER_ID(String value) {
        this.USER_ID = value;
    }

    public String getIdentityProvider() {
        return identityProvider;
    }

    public void setIdentityProvider(String value) {
        this.identityProvider = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        this.realmId = value;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String value) {
        this.userId = value;
    }

    public String getUserName() {
        return userName;
    }

    public void setUserName(String value) {
        this.userName = value;
    }

    public String getToken() {
        return token;
    }

    public void setToken(String value) {
        this.token = value;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity value) {
        this.user = value;
    }
}
```

FILE: GroupAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "GROUP_ATTRIBUTE", schema = "{{schema}}")
public class GroupAttributeEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "NAME", length = 255, nullable = false)
    private String name;

    @Column(name = "VALUE", length = 255, nullable = true, columnDefinition = "nvarchar(255)")
    private String value;

    @ManyToOne
    @JoinColumn(name = "GROUP_ID", referencedColumnName = "ID")
    private GroupEntity group;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public GroupEntity getGroup() {
        return group;
    }

    public void setGroup(GroupEntity value) {
        this.group = value;
    }
}
```

FILE: GroupEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "KEYCLOAK_GROUP", schema = "{{schema}}", uniqueConstraints = { @UniqueConstraint(name = "SIBLING_NAMES", columnNames = { "REALM_ID", "PARENT_GROUP", "NAME" }) })
public class GroupEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "NAME", length = 255, nullable = true, columnDefinition = "nvarchar(255)")
    private String name;

    @Column(name = "DESCRIPTION", length = 255, nullable = true, columnDefinition = "nvarchar(255)")
    private String description;

    @Column(name = "PARENT_GROUP", length = 36, nullable = false)
    private String parentId;

    @Column(name = "REALM_ID", length = 36, nullable = true)
    private String realm;

    @Column(name = "TYPE", nullable = false)
    private int type;

    @Column(name = "CREATED_TIMESTAMP", nullable = true)
    private Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP", nullable = true)
    private Long lastModifiedTimestamp;

    @Column(name = "ORG_ID", length = 255, nullable = true)
    private String organizationId;

    @OneToMany(mappedBy = "group")
    private List<GroupAttributeEntity> attributes = new ArrayList<>();

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }

    public String getParentId() {
        return parentId;
    }

    public void setParentId(String value) {
        this.parentId = value;
    }

    public String getRealm() {
        return realm;
    }

    public void setRealm(String value) {
        this.realm = value;
    }

    public int getType() {
        return type;
    }

    public void setType(int value) {
        this.type = value;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long value) {
        this.createdTimestamp = value;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long value) {
        this.lastModifiedTimestamp = value;
    }

    public String getOrganizationId() {
        return organizationId;
    }

    public void setOrganizationId(String value) {
        this.organizationId = value;
    }

    public List<GroupAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(List<GroupAttributeEntity> value) {
        this.attributes = value;
    }
}
```

FILE: GroupRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "GROUP_ROLE_MAPPING", schema = "{{schema}}")
@IdClass(GroupRoleMappingEntity.Key.class)
public class GroupRoleMappingEntity {

    @Id
    @Column(name = "GROUP_ID", length = 36)
    private String GROUP_ID;

    @Id
    @Column(name = "ROLE_ID", length = 36)
    private String roleId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "GROUP_ID", referencedColumnName = "ID", nullable = false, insertable = false, updatable = false)
    private GroupEntity group;

    public static class Key implements Serializable {
        private String GROUP_ID;
        private String roleId;

        public Key() {
        }

        public Key(String GROUP_ID, String roleId) {
            this.GROUP_ID = GROUP_ID;
            this.roleId = roleId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(GROUP_ID, other.GROUP_ID)
                && Objects.equals(roleId, other.roleId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(GROUP_ID, roleId);
        }
    }

    public String getGROUP_ID() {
        return GROUP_ID;
    }

    public void setGROUP_ID(String value) {
        this.GROUP_ID = value;
    }

    public String getRoleId() {
        return roleId;
    }

    public void setRoleId(String value) {
        this.roleId = value;
    }

    public GroupEntity getGroup() {
        return group;
    }

    public void setGroup(GroupEntity value) {
        this.group = value;
    }
}
```

FILE: ProtocolMapperEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "PROTOCOL_MAPPER", schema = "{{schema}}")
public class ProtocolMapperEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "NAME", length = 255, nullable = false)
    private String name;

    @Column(name = "PROTOCOL", length = 255, nullable = false)
    private String protocol;

    @Column(name = "PROTOCOL_MAPPER_NAME", length = 255, nullable = false)
    private String protocolMapper;

    @ManyToOne
    @JoinColumn(name = "CLIENT_ID", referencedColumnName = "ID")
    private ClientEntity client;

    @ManyToOne
    @JoinColumn(name = "CLIENT_SCOPE_ID", referencedColumnName = "ID")
    private ClientScopeEntity clientScope;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String value) {
        this.protocol = value;
    }

    public String getProtocolMapper() {
        return protocolMapper;
    }

    public void setProtocolMapper(String value) {
        this.protocolMapper = value;
    }

    public ClientEntity getClient() {
        return client;
    }

    public void setClient(ClientEntity value) {
        this.client = value;
    }

    public ClientScopeEntity getClientScope() {
        return clientScope;
    }

    public void setClientScope(ClientScopeEntity value) {
        this.clientScope = value;
    }
}
```

FILE: RoleAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "ROLE_ATTRIBUTE", schema = "{{schema}}")
public class RoleAttributeEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "NAME", length = 255, nullable = false)
    private String name;

    @Column(name = "VALUE", length = 255, nullable = true, columnDefinition = "nvarchar(255)")
    private String value;

    @ManyToOne
    @JoinColumn(name = "ROLE_ID", referencedColumnName = "ID")
    private RoleEntity role;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public RoleEntity getRole() {
        return role;
    }

    public void setRole(RoleEntity value) {
        this.role = value;
    }
}
```

FILE: RoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "KEYCLOAK_ROLE", schema = "{{schema}}", uniqueConstraints = { @UniqueConstraint(name = "UK_J3RWUVD56ONTGSUHOGM184WW2-2", columnNames = { "NAME", "CLIENT_REALM_CONSTRAINT" }) })
public class RoleEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "NAME", length = 255, nullable = true, columnDefinition = "nvarchar(255)")
    private String name;

    @Column(name = "DESCRIPTION", length = 255, nullable = true, columnDefinition = "nvarchar(255)")
    private String description;

    @Column(name = "REALM_ID", length = 255, nullable = true)
    private String realmId;

    @Column(name = "CLIENT_ROLE", nullable = false)
    private boolean clientRole;

    @Column(name = "CLIENT", length = 36, nullable = true)
    private String clientId;

    @Column(name = "CLIENT_REALM_CONSTRAINT", length = 36, nullable = true)
    private String clientRealmConstraint;

    @OneToMany(mappedBy = "role")
    private List<RoleAttributeEntity> attributes = new ArrayList<>();

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String value) {
        this.description = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        this.realmId = value;
    }

    public boolean isClientRole() {
        return clientRole;
    }

    public void setClientRole(boolean value) {
        this.clientRole = value;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String value) {
        this.clientId = value;
    }

    public String getClientRealmConstraint() {
        return clientRealmConstraint;
    }

    public void setClientRealmConstraint(String value) {
        this.clientRealmConstraint = value;
    }

    public List<RoleAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(List<RoleAttributeEntity> value) {
        this.attributes = value;
    }
}
```

FILE: UserAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name = "USER_ATTRIBUTE", schema = "{{schema}}")
public class UserAttributeEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "NAME", length = 255, nullable = false)
    private String name;

    @Column(name = "VALUE", length = 255, nullable = true, columnDefinition = "nvarchar(255)")
    private String value;

    @Column(name = "LONG_VALUE_HASH", length = 64, nullable = true)
    private byte[] longValueHash;

    @Column(name = "LONG_VALUE_HASH_LOWER_CASE", length = 64, nullable = true)
    private byte[] longValueHashLowerCase;

    @Column(name = "LONG_VALUE", nullable = true, columnDefinition = "nvarchar(255)")
    private String longValue;

    @ManyToOne
    @JoinColumn(name = "USER_ID", referencedColumnName = "ID")
    private UserEntity user;

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getName() {
        return name;
    }

    public void setName(String value) {
        this.name = value;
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

    public void setLongValueHash(byte[] value) {
        this.longValueHash = value;
    }

    public byte[] getLongValueHashLowerCase() {
        return longValueHashLowerCase;
    }

    public void setLongValueHashLowerCase(byte[] value) {
        this.longValueHashLowerCase = value;
    }

    public String getLongValue() {
        return longValue;
    }

    public void setLongValue(String value) {
        this.longValue = value;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity value) {
        this.user = value;
    }
}
```

FILE: UserConsentClientScopeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "USER_CONSENT_CLIENT_SCOPE", schema = "{{schema}}")
@IdClass(UserConsentClientScopeEntity.Key.class)
public class UserConsentClientScopeEntity {

    @Id
    @Column(name = "USER_CONSENT_ID", length = 36)
    private String USER_CONSENT_ID;

    @Id
    @Column(name = "SCOPE_ID", length = 36)
    private String scopeId;

    @Id
    @Column(name = "PARAMETER", length = 255)
    private String parameter;

    @ManyToOne(optional = false)
    @JoinColumn(name = "USER_CONSENT_ID", referencedColumnName = "ID", nullable = false, insertable = false, updatable = false)
    private UserConsentEntity userConsent;

    public static class Key implements Serializable {
        private String USER_CONSENT_ID;
        private String scopeId;
        private String parameter;

        public Key() {
        }

        public Key(String USER_CONSENT_ID, String scopeId, String parameter) {
            this.USER_CONSENT_ID = USER_CONSENT_ID;
            this.scopeId = scopeId;
            this.parameter = parameter;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(USER_CONSENT_ID, other.USER_CONSENT_ID)
                && Objects.equals(scopeId, other.scopeId)
                && Objects.equals(parameter, other.parameter);
        }

        @Override
        public int hashCode() {
            return Objects.hash(USER_CONSENT_ID, scopeId, parameter);
        }
    }

    public String getUSER_CONSENT_ID() {
        return USER_CONSENT_ID;
    }

    public void setUSER_CONSENT_ID(String value) {
        this.USER_CONSENT_ID = value;
    }

    public String getScopeId() {
        return scopeId;
    }

    public void setScopeId(String value) {
        this.scopeId = value;
    }

    public String getParameter() {
        return parameter;
    }

    public void setParameter(String value) {
        this.parameter = value;
    }

    public UserConsentEntity getUserConsent() {
        return userConsent;
    }

    public void setUserConsent(UserConsentEntity value) {
        this.userConsent = value;
    }
}
```

FILE: UserConsentEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "USER_CONSENT", schema = "{{schema}}", uniqueConstraints = { @UniqueConstraint(columnNames = { "USER_ID", "CLIENT_ID" }), @UniqueConstraint(name = "UK_JKUWUVD56ONTGSUHOGM8UEWRT", columnNames = { "CLIENT_ID", "CLIENT_STORAGE_PROVIDER", "EXTERNAL_CLIENT_ID", "USER_ID" }) })
public class UserConsentEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "CLIENT_ID", length = 255, nullable = true)
    private String clientId;

    @Column(name = "CLIENT_STORAGE_PROVIDER", length = 36, nullable = true)
    private String clientStorageProvider;

    @Column(name = "EXTERNAL_CLIENT_ID", length = 255, nullable = true)
    private String externalClientId;

    @Column(name = "CREATED_DATE", nullable = true)
    private Long createdDate;

    @Column(name = "LAST_UPDATED_DATE", nullable = true)
    private Long lastUpdatedDate;

    @ManyToOne
    @JoinColumn(name = "USER_ID", referencedColumnName = "ID")
    private UserEntity user;

    @OneToMany(mappedBy = "userConsent")
    private List<UserConsentClientScopeEntity> grantedClientScopes = new ArrayList<>();

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String value) {
        this.clientId = value;
    }

    public String getClientStorageProvider() {
        return clientStorageProvider;
    }

    public void setClientStorageProvider(String value) {
        this.clientStorageProvider = value;
    }

    public String getExternalClientId() {
        return externalClientId;
    }

    public void setExternalClientId(String value) {
        this.externalClientId = value;
    }

    public Long getCreatedDate() {
        return createdDate;
    }

    public void setCreatedDate(Long value) {
        this.createdDate = value;
    }

    public Long getLastUpdatedDate() {
        return lastUpdatedDate;
    }

    public void setLastUpdatedDate(Long value) {
        this.lastUpdatedDate = value;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity value) {
        this.user = value;
    }

    public List<UserConsentClientScopeEntity> getGrantedClientScopes() {
        return grantedClientScopes;
    }

    public void setGrantedClientScopes(List<UserConsentClientScopeEntity> value) {
        this.grantedClientScopes = value;
    }
}
```

FILE: UserEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;
import java.util.ArrayList;
import java.util.List;

@Entity
@Table(name = "USER_ENTITY", schema = "{{schema}}", uniqueConstraints = { @UniqueConstraint(name = "UK_RU8TT6T700S9V50BU18WS5HA6", columnNames = { "REALM_ID", "USERNAME" }), @UniqueConstraint(name = "UK_DYKN684SL8UP1CRFEI6ECKHD7", columnNames = { "REALM_ID", "EMAIL_CONSTRAINT" }) })
public class UserEntity {

    @Id
    @Column(name = "ID", length = 36)
    private String id;

    @Column(name = "USERNAME", length = 255, nullable = true, columnDefinition = "nvarchar(255)")
    private String username;

    @Column(name = "FIRST_NAME", length = 255, nullable = true, columnDefinition = "nvarchar(255)")
    private String firstName;

    @Column(name = "CREATED_TIMESTAMP", nullable = true)
    private Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP", nullable = true)
    private Long lastModifiedTimestamp;

    @Column(name = "LAST_NAME", length = 255, nullable = true, columnDefinition = "nvarchar(255)")
    private String lastName;

    @Column(name = "EMAIL", length = 255, nullable = true)
    private String email;

    @Column(name = "ENABLED", nullable = false)
    private boolean enabled;

    @Column(name = "EMAIL_VERIFIED", nullable = false)
    private boolean emailVerified;

    @Column(name = "EMAIL_CONSTRAINT", length = 255, nullable = true)
    private String emailConstraint;

    @Column(name = "REALM_ID", length = 255, nullable = true)
    private String realmId;

    @Column(name = "FEDERATION_LINK", length = 255, nullable = true)
    private String federationLink;

    @Column(name = "SERVICE_ACCOUNT_CLIENT_LINK", length = 255, nullable = true)
    private String serviceAccountClientLink;

    @Column(name = "NOT_BEFORE", nullable = false)
    private int notBefore;

    @OneToMany(mappedBy = "user")
    private List<UserAttributeEntity> attributes = new ArrayList<>();

    @OneToMany(mappedBy = "user")
    private List<UserRequiredActionEntity> requiredActions = new ArrayList<>();

    @OneToMany(mappedBy = "user")
    private List<CredentialEntity> credentials = new ArrayList<>();

    @OneToMany(mappedBy = "user")
    private List<FederatedIdentityEntity> federatedIdentities = new ArrayList<>();

    public String getId() {
        return id;
    }

    public void setId(String value) {
        this.id = value;
    }

    public String getUsername() {
        return username;
    }

    public void setUsername(String value) {
        this.username = value;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String value) {
        this.firstName = value;
    }

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long value) {
        this.createdTimestamp = value;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long value) {
        this.lastModifiedTimestamp = value;
    }

    public String getLastName() {
        return lastName;
    }

    public void setLastName(String value) {
        this.lastName = value;
    }

    public String getEmail() {
        return email;
    }

    public boolean isEnabled() {
        return enabled;
    }

    public void setEnabled(boolean value) {
        this.enabled = value;
    }

    public boolean isEmailVerified() {
        return emailVerified;
    }

    public void setEmailVerified(boolean value) {
        this.emailVerified = value;
    }

    public String getEmailConstraint() {
        return emailConstraint;
    }

    public void setEmailConstraint(String value) {
        this.emailConstraint = value;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String value) {
        this.realmId = value;
    }

    public String getFederationLink() {
        return federationLink;
    }

    public void setFederationLink(String value) {
        this.federationLink = value;
    }

    public String getServiceAccountClientLink() {
        return serviceAccountClientLink;
    }

    public void setServiceAccountClientLink(String value) {
        this.serviceAccountClientLink = value;
    }

    public int getNotBefore() {
        return notBefore;
    }

    public void setNotBefore(int value) {
        this.notBefore = value;
    }

    public List<UserAttributeEntity> getAttributes() {
        return attributes;
    }

    public void setAttributes(List<UserAttributeEntity> value) {
        this.attributes = value;
    }

    public List<UserRequiredActionEntity> getRequiredActions() {
        return requiredActions;
    }

    public void setRequiredActions(List<UserRequiredActionEntity> value) {
        this.requiredActions = value;
    }

    public List<CredentialEntity> getCredentials() {
        return credentials;
    }

    public void setCredentials(List<CredentialEntity> value) {
        this.credentials = value;
    }

    public List<FederatedIdentityEntity> getFederatedIdentities() {
        return federatedIdentities;
    }

    public void setFederatedIdentities(List<FederatedIdentityEntity> value) {
        this.federatedIdentities = value;
    }
}
```

FILE: UserGroupMembershipEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "USER_GROUP_MEMBERSHIP", schema = "{{schema}}")
@IdClass(UserGroupMembershipEntity.Key.class)
public class UserGroupMembershipEntity {

    @Id
    @Column(name = "USER_ID", length = 36)
    private String USER_ID;

    @Id
    @Column(name = "GROUP_ID", length = 36)
    private String groupId;

    @Column(name = "MEMBERSHIP_TYPE", length = 255, nullable = false)
    private String membershipType;

    @ManyToOne(optional = false)
    @JoinColumn(name = "USER_ID", referencedColumnName = "ID", nullable = false, insertable = false, updatable = false)
    private UserEntity user;

    public static class Key implements Serializable {
        private String USER_ID;
        private String groupId;

        public Key() {
        }

        public Key(String USER_ID, String groupId) {
            this.USER_ID = USER_ID;
            this.groupId = groupId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(USER_ID, other.USER_ID)
                && Objects.equals(groupId, other.groupId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(USER_ID, groupId);
        }
    }

    public String getUSER_ID() {
        return USER_ID;
    }

    public void setUSER_ID(String value) {
        this.USER_ID = value;
    }

    public String getGroupId() {
        return groupId;
    }

    public void setGroupId(String value) {
        this.groupId = value;
    }

    public String getMembershipType() {
        return membershipType;
    }

    public void setMembershipType(String value) {
        this.membershipType = value;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity value) {
        this.user = value;
    }
}
```

FILE: UserRequiredActionEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "USER_REQUIRED_ACTION", schema = "{{schema}}")
@IdClass(UserRequiredActionEntity.Key.class)
public class UserRequiredActionEntity {

    @Id
    @Column(name = "USER_ID", length = 36)
    private String USER_ID;

    @Id
    @Column(name = "REQUIRED_ACTION", length = 255)
    private String action;

    @ManyToOne(optional = false)
    @JoinColumn(name = "USER_ID", referencedColumnName = "ID", nullable = false, insertable = false, updatable = false)
    private UserEntity user;

    public static class Key implements Serializable {
        private String USER_ID;
        private String action;

        public Key() {
        }

        public Key(String USER_ID, String action) {
            this.USER_ID = USER_ID;
            this.action = action;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(USER_ID, other.USER_ID)
                && Objects.equals(action, other.action);
        }

        @Override
        public int hashCode() {
            return Objects.hash(USER_ID, action);
        }
    }

    public String getUSER_ID() {
        return USER_ID;
    }

    public void setUSER_ID(String value) {
        this.USER_ID = value;
    }

    public String getAction() {
        return action;
    }

    public void setAction(String value) {
        this.action = value;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity value) {
        this.user = value;
    }
}
```

FILE: UserRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.util.Objects;

@Entity
@Table(name = "USER_ROLE_MAPPING", schema = "{{schema}}")
@IdClass(UserRoleMappingEntity.Key.class)
public class UserRoleMappingEntity {

    @Id
    @Column(name = "USER_ID", length = 36)
    private String USER_ID;

    @Id
    @Column(name = "ROLE_ID", length = 255)
    private String roleId;

    @ManyToOne(optional = false)
    @JoinColumn(name = "USER_ID", referencedColumnName = "ID", nullable = false, insertable = false, updatable = false)
    private UserEntity user;

    public static class Key implements Serializable {
        private String USER_ID;
        private String roleId;

        public Key() {
        }

        public Key(String USER_ID, String roleId) {
            this.USER_ID = USER_ID;
            this.roleId = roleId;
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof Key other
                && Objects.equals(USER_ID, other.USER_ID)
                && Objects.equals(roleId, other.roleId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(USER_ID, roleId);
        }
    }

    public String getUSER_ID() {
        return USER_ID;
    }

    public void setUSER_ID(String value) {
        this.USER_ID = value;
    }

    public String getRoleId() {
        return roleId;
    }

    public void setRoleId(String value) {
        this.roleId = value;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity value) {
        this.user = value;
    }
}
```

FILE: GetClientByIdQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetClientByIdQuery {
public static TypedQuery<ClientEntity> getClientById(EntityManager em, String id, String realm) {
    return em.createQuery("""
        select client
        from ClientEntity client
        where client.id = :id and client.realmId = :realm
        """, ClientEntity.class)
        .setParameter("id", id)
        .setParameter("realm", realm);
}
}
```

FILE: JpqlQuery.jpql | JpqlQuery
```jpql
select client
from ClientEntity client
where client.id = :id and client.realmId = :realm
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetAlwaysDisplayInConsoleClientsQuery {
public static Query getAlwaysDisplayInConsoleClients(EntityManager em, String realm) {
    return em.createQuery("""
        select client.id
        from ClientEntity client
        where client.alwaysDisplayInConsole = true and client.realmId = :realm
        order by client.clientId asc
        """)
        .setParameter("realm", realm);
}
}
```

FILE: JpqlQuery2.jpql | JpqlQuery
```jpql
select client.id
from ClientEntity client
where client.alwaysDisplayInConsole = true and client.realmId = :realm
order by client.clientId asc
```

FILE: FindClientIdByClientIdQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class FindClientIdByClientIdQuery {
public static Query findClientIdByClientId(EntityManager em, String clientId, String realm) {
    return em.createQuery("""
        select client.id
        from ClientEntity client
        where client.clientId = :clientId and client.realmId = :realm
        """)
        .setParameter("clientId", clientId)
        .setParameter("realm", realm);
}
}
```

FILE: JpqlQuery3.jpql | JpqlQuery
```jpql
select client.id
from ClientEntity client
where client.clientId = :clientId and client.realmId = :realm
```

FILE: FindClientByClientIdQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindClientByClientIdQuery {
public static TypedQuery<ClientEntity> findClientByClientId(EntityManager em, String clientId, String realm) {
    return em.createQuery("""
        select client
        from ClientEntity client
        where client.clientId = :clientId and client.realmId = :realm
        """, ClientEntity.class)
        .setParameter("clientId", clientId)
        .setParameter("realm", realm);
}
}
```

FILE: JpqlQuery4.jpql | JpqlQuery
```jpql
select client
from ClientEntity client
where client.clientId = :clientId and client.realmId = :realm
```

FILE: ClientScopeClientMappingIdsByClientQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class ClientScopeClientMappingIdsByClientQuery {
public static Query clientScopeClientMappingIdsByClient(EntityManager em, String clientId, boolean defaultScope) {
    return em.createQuery("""
        select m.clientScopeId
        from ClientScopeClientMappingEntity m
        where m.clientId = :clientId and m.defaultScope = :defaultScope
        """)
        .setParameter("clientId", clientId)
        .setParameter("defaultScope", defaultScope);
}
}
```

FILE: JpqlQuery5.jpql | JpqlQuery
```jpql
select m.clientScopeId
from ClientScopeClientMappingEntity m
where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: GetClientScopeIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetClientScopeIdsQuery {
public static Query getClientScopeIds(EntityManager em, String realm) {
    return em.createQuery("""
        select scope.id
        from ClientScopeEntity scope
        where scope.realmId = :realm
        """)
        .setParameter("realm", realm);
}
}
```

FILE: JpqlQuery6.jpql | JpqlQuery
```jpql
select scope.id
from ClientScopeEntity scope
where scope.realmId = :realm
```

FILE: GetClientScopesByProtocolQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetClientScopesByProtocolQuery {
public static TypedQuery<ClientScopeEntity> getClientScopesByProtocol(EntityManager em, String realm, String protocol) {
    return em.createQuery("""
        select S
        from ClientScopeEntity S
        where S.realmId = :realm and S.protocol = :protocol
        """, ClientScopeEntity.class)
        .setParameter("realm", realm)
        .setParameter("protocol", protocol);
}
}
```

FILE: JpqlQuery7.jpql | JpqlQuery
```jpql
select S
from ClientScopeEntity S
where S.realmId = :realm and S.protocol = :protocol
```

FILE: CredentialByUserQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class CredentialByUserQuery {
public static Query credentialByUser(EntityManager em, String userId) {
    return em.createNativeQuery("""
        SELECT *
        FROM {{schema}}.CREDENTIAL AS cred
        WHERE EXISTS (SELECT * FROM {{schema}}.USER_ENTITY AS u WHERE cred.USER_ID = u.ID AND u.ID = ?1)
        ORDER BY cred.PRIORITY ASC
        """, CredentialEntity.class)
        .setParameter(1, userId);
}
}
```

FILE: SqlQuery.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.CREDENTIAL AS cred
WHERE EXISTS (SELECT * FROM {{schema}}.USER_ENTITY AS u WHERE cred.USER_ID = u.ID AND u.ID = @userId)
ORDER BY cred.PRIORITY ASC
```

FILE: FindFederatedIdentityByUserQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindFederatedIdentityByUserQuery {
public static TypedQuery<FederatedIdentityEntity> findFederatedIdentityByUser(EntityManager em, String userId) {
    return em.createQuery("""
        select link
        from FederatedIdentityEntity link
        where link.USER_ID = :userId
        """, FederatedIdentityEntity.class)
        .setParameter("userId", userId);
}
}
```

FILE: JpqlQuery8.jpql | JpqlQuery
```jpql
select link
from FederatedIdentityEntity link
where link.USER_ID = :userId
```

FILE: FindFederatedIdentityByUserAndProviderQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindFederatedIdentityByUserAndProviderQuery {
public static TypedQuery<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(EntityManager em, String userId, String identityProvider) {
    return em.createQuery("""
        select link
        from FederatedIdentityEntity link
        where link.USER_ID = :userId and link.identityProvider = :identityProvider
        """, FederatedIdentityEntity.class)
        .setParameter("userId", userId)
        .setParameter("identityProvider", identityProvider);
}
}
```

FILE: JpqlQuery9.jpql | JpqlQuery
```jpql
select link
from FederatedIdentityEntity link
where link.USER_ID = :userId and link.identityProvider = :identityProvider
```

FILE: FindUserByFederatedIdentityAndRealmQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class FindUserByFederatedIdentityAndRealmQuery {
public static TypedQuery<UserEntity> findUserByFederatedIdentityAndRealm(EntityManager em, String realmId, String identityProvider, String userId) {
    return em.createQuery("""
        select u
        from UserEntity u
        where exists (select link from FederatedIdentityEntity link where link.USER_ID = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
        """, UserEntity.class)
        .setParameter("realmId", realmId)
        .setParameter("identityProvider", identityProvider)
        .setParameter("userId", userId);
}
}
```

FILE: JpqlQuery10.jpql | JpqlQuery
```jpql
select u
from UserEntity u
where exists (select link from FederatedIdentityEntity link where link.USER_ID = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: GetGroupAttributesByNameAndValueQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetGroupAttributesByNameAndValueQuery {
public static TypedQuery<GroupAttributeEntity> getGroupAttributesByNameAndValue(EntityManager em, String name, String value) {
    return em.createQuery("""
        select attr
        from GroupAttributeEntity attr
        where attr.name = :name and attr.value = :value
        """, GroupAttributeEntity.class)
        .setParameter("name", name)
        .setParameter("value", value);
}
}
```

FILE: JpqlQuery11.jpql | JpqlQuery
```jpql
select attr
from GroupAttributeEntity attr
where attr.name = :name and attr.value = :value
```

FILE: GetGroupIdsByParentQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetGroupIdsByParentQuery {
public static Query getGroupIdsByParent(EntityManager em, String realm, String parent) {
    return em.createQuery("""
        select u.id
        from GroupEntity u
        where u.realm = :realm and u.type = 0 and u.parentId = :parent
        order by u.name asc
        """)
        .setParameter("realm", realm)
        .setParameter("parent", parent);
}
}
```

FILE: JpqlQuery12.jpql | JpqlQuery
```jpql
select u.id
from GroupEntity u
where u.realm = :realm and u.type = 0 and u.parentId = :parent
order by u.name asc
```

FILE: GetChildGroupIdsByParentIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public final class GetChildGroupIdsByParentIdsQuery {
public static Query getChildGroupIdsByParentIds(EntityManager em, String realm, Collection<String> parentIds) {
    return em.createQuery("""
        select g.id
        from GroupEntity g
        where g.realm = :realm and g.type = 0 and g.parentId in :parentIds
        """)
        .setParameter("realm", realm)
        .setParameter("parentIds", parentIds);
}
}
```

FILE: JpqlQuery13.jpql | JpqlQuery
```jpql
select g.id
from GroupEntity g
where g.realm = :realm and g.type = 0 and g.parentId in :parentIds
```

FILE: GroupHasRoleQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GroupHasRoleQuery {
public static TypedQuery<GroupRoleMappingEntity> groupHasRole(EntityManager em, String groupId, String roleId) {
    return em.createQuery("""
        select m
        from GroupRoleMappingEntity m
        where m.GROUP_ID = :groupId and m.roleId = :roleId
        """, GroupRoleMappingEntity.class)
        .setParameter("groupId", groupId)
        .setParameter("roleId", roleId);
}
}
```

FILE: JpqlQuery14.jpql | JpqlQuery
```jpql
select m
from GroupRoleMappingEntity m
where m.GROUP_ID = :groupId and m.roleId = :roleId
```

FILE: GroupRoleMappingsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GroupRoleMappingsQuery {
public static TypedQuery<GroupRoleMappingEntity> groupRoleMappings(EntityManager em, String groupId) {
    return em.createQuery("""
        select m
        from GroupRoleMappingEntity m
        where m.GROUP_ID = :groupId
        """, GroupRoleMappingEntity.class)
        .setParameter("groupId", groupId);
}
}
```

FILE: JpqlQuery15.jpql | JpqlQuery
```jpql
select m
from GroupRoleMappingEntity m
where m.GROUP_ID = :groupId
```

FILE: GroupRoleMappingIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GroupRoleMappingIdsQuery {
public static Query groupRoleMappingIds(EntityManager em, String groupId) {
    return em.createQuery("""
        select m.roleId
        from GroupRoleMappingEntity m
        where m.GROUP_ID = :groupId
        """)
        .setParameter("groupId", groupId);
}
}
```

FILE: JpqlQuery16.jpql | JpqlQuery
```jpql
select m.roleId
from GroupRoleMappingEntity m
where m.GROUP_ID = :groupId
```

FILE: GetClientRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetClientRolesQuery {
public static TypedQuery<RoleEntity> getClientRoles(EntityManager em, String client) {
    return em.createQuery("""
        select role
        from RoleEntity role
        where role.clientId = :client
        order by role.name asc
        """, RoleEntity.class)
        .setParameter("client", client);
}
}
```

FILE: JpqlQuery17.jpql | JpqlQuery
```jpql
select role
from RoleEntity role
where role.clientId = :client
order by role.name asc
```

FILE: GetClientRoleIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetClientRoleIdsQuery {
public static Query getClientRoleIds(EntityManager em, String client) {
    return em.createQuery("""
        select role.id
        from RoleEntity role
        where role.clientId = :client
        """)
        .setParameter("client", client);
}
}
```

FILE: JpqlQuery18.jpql | JpqlQuery
```jpql
select role.id
from RoleEntity role
where role.clientId = :client
```

FILE: GetClientRoleByNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetClientRoleByNameQuery {
public static TypedQuery<RoleEntity> getClientRoleByName(EntityManager em, String name, String client) {
    return em.createQuery("""
        select role
        from RoleEntity role
        where role.name = :name and role.clientId = :client
        """, RoleEntity.class)
        .setParameter("name", name)
        .setParameter("client", client);
}
}
```

FILE: JpqlQuery19.jpql | JpqlQuery
```jpql
select role
from RoleEntity role
where role.name = :name and role.clientId = :client
```

FILE: GetClientRoleIdByNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetClientRoleIdByNameQuery {
public static Query getClientRoleIdByName(EntityManager em, String name, String client) {
    return em.createQuery("""
        select role.id
        from RoleEntity role
        where role.name = :name and role.clientId = :client
        """)
        .setParameter("name", name)
        .setParameter("client", client);
}
}
```

FILE: JpqlQuery20.jpql | JpqlQuery
```jpql
select role.id
from RoleEntity role
where role.name = :name and role.clientId = :client
```

FILE: SearchForClientRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class SearchForClientRolesQuery {
public static TypedQuery<RoleEntity> searchForClientRoles(EntityManager em, String client, String search) {
    return em.createQuery("""
        select role
        from RoleEntity role
        where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search)
        order by role.name asc
        """, RoleEntity.class)
        .setParameter("client", client)
        .setParameter("search", search);
}
}
```

FILE: JpqlQuery21.jpql | JpqlQuery
```jpql
select role
from RoleEntity role
where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search)
order by role.name asc
```

FILE: GetRealmRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetRealmRolesQuery {
public static TypedQuery<RoleEntity> getRealmRoles(EntityManager em, String realm) {
    return em.createQuery("""
        select role
        from RoleEntity role
        where role.clientRole = false and role.realmId = :realm
        order by role.name asc
        """, RoleEntity.class)
        .setParameter("realm", realm);
}
}
```

FILE: JpqlQuery22.jpql | JpqlQuery
```jpql
select role
from RoleEntity role
where role.clientRole = false and role.realmId = :realm
order by role.name asc
```

FILE: GetRealmRoleIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetRealmRoleIdsQuery {
public static Query getRealmRoleIds(EntityManager em, String realm) {
    return em.createQuery("""
        select role.id
        from RoleEntity role
        where role.clientRole = false and role.realmId = :realm
        """)
        .setParameter("realm", realm);
}
}
```

FILE: JpqlQuery23.jpql | JpqlQuery
```jpql
select role.id
from RoleEntity role
where role.clientRole = false and role.realmId = :realm
```

FILE: GetRealmRoleByNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetRealmRoleByNameQuery {
public static TypedQuery<RoleEntity> getRealmRoleByName(EntityManager em, String name, String realm) {
    return em.createQuery("""
        select role
        from RoleEntity role
        where role.clientRole = false and role.name = :name and role.realmId = :realm
        """, RoleEntity.class)
        .setParameter("name", name)
        .setParameter("realm", realm);
}
}
```

FILE: JpqlQuery24.jpql | JpqlQuery
```jpql
select role
from RoleEntity role
where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: GetRealmRoleIdByNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class GetRealmRoleIdByNameQuery {
public static Query getRealmRoleIdByName(EntityManager em, String name, String realm) {
    return em.createQuery("""
        select role.id
        from RoleEntity role
        where role.clientRole = false and role.name = :name and role.realmId = :realm
        """)
        .setParameter("name", name)
        .setParameter("realm", realm);
}
}
```

FILE: JpqlQuery25.jpql | JpqlQuery
```jpql
select role.id
from RoleEntity role
where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: SearchForRealmRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class SearchForRealmRolesQuery {
public static TypedQuery<RoleEntity> searchForRealmRoles(EntityManager em, String realm, String search) {
    return em.createQuery("""
        select role
        from RoleEntity role
        where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search)
        order by role.name asc
        """, RoleEntity.class)
        .setParameter("realm", realm)
        .setParameter("search", search);
}
}
```

FILE: JpqlQuery26.jpql | JpqlQuery
```jpql
select role
from RoleEntity role
where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search)
order by role.name asc
```

FILE: GetRoleIdsFromIdListQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public final class GetRoleIdsFromIdListQuery {
public static Query getRoleIdsFromIdList(EntityManager em, String realm, Collection<String> ids) {
    return em.createQuery("""
        select role.id
        from RoleEntity role
        where role.realmId = :realm and role.id in :ids
        order by role.name asc
        """)
        .setParameter("realm", realm)
        .setParameter("ids", ids);
}
}
```

FILE: JpqlQuery27.jpql | JpqlQuery
```jpql
select role.id
from RoleEntity role
where role.realmId = :realm and role.id in :ids
order by role.name asc
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public final class GetRoleIdsByNameContainingFromIdListQuery {
public static Query getRoleIdsByNameContainingFromIdList(EntityManager em, String realm, String search, Collection<String> ids) {
    return em.createQuery("""
        select role.id
        from RoleEntity role
        where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in :ids
        order by role.name asc
        """)
        .setParameter("realm", realm)
        .setParameter("search", search)
        .setParameter("ids", ids);
}
}
```

FILE: JpqlQuery28.jpql | JpqlQuery
```jpql
select role.id
from RoleEntity role
where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in :ids
order by role.name asc
```

FILE: GetChildRolesQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetChildRolesQuery {
public static TypedQuery<RoleEntity> getChildRoles(EntityManager em, String parentRoleId) {
    return em.createQuery("""
        select distinct r
        from RoleEntity r
            join CompositeRoleEntity c on r.id = c.CHILD_ROLE
        where c.COMPOSITE = :parentRoleId
        """, RoleEntity.class)
        .setParameter("parentRoleId", parentRoleId);
}
}
```

FILE: JpqlQuery29.jpql | JpqlQuery
```jpql
select distinct r
from RoleEntity r
    join CompositeRoleEntity c on r.id = c.CHILD_ROLE
where c.COMPOSITE = :parentRoleId
```

FILE: GetChildRolesFromParentIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;
import java.util.Collection;

public final class GetChildRolesFromParentIdsQuery {
public static TypedQuery<RoleEntity> getChildRolesFromParentIds(EntityManager em, Collection<String> parentRoleIds) {
    return em.createQuery("""
        select distinct r
        from RoleEntity r
            join CompositeRoleEntity c on r.id = c.CHILD_ROLE
        where c.COMPOSITE in :parentRoleIds
        """, RoleEntity.class)
        .setParameter("parentRoleIds", parentRoleIds);
}
}
```

FILE: JpqlQuery30.jpql | JpqlQuery
```jpql
select distinct r
from RoleEntity r
    join CompositeRoleEntity c on r.id = c.CHILD_ROLE
where c.COMPOSITE in :parentRoleIds
```

FILE: UserConsentByUserAndClientQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class UserConsentByUserAndClientQuery {
public static Query userConsentByUserAndClient(EntityManager em, String userId, String clientId) {
    return em.createNativeQuery("""
        SELECT *
        FROM {{schema}}.USER_CONSENT AS consent
        WHERE consent.USER_ID = ?1 AND consent.CLIENT_ID = ?2
        """, UserConsentEntity.class)
        .setParameter(1, userId)
        .setParameter(2, clientId);
}
}
```

FILE: SqlQuery2.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.USER_CONSENT AS consent
WHERE consent.USER_ID = @userId AND consent.CLIENT_ID = @clientId
```

FILE: UserConsentByUserAndExternalClientQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class UserConsentByUserAndExternalClientQuery {
public static Query userConsentByUserAndExternalClient(EntityManager em, String userId, String clientStorageProvider, String externalClientId) {
    return em.createNativeQuery("""
        SELECT *
        FROM {{schema}}.USER_CONSENT AS consent
        WHERE consent.USER_ID = ?1 AND consent.CLIENT_STORAGE_PROVIDER = ?2 AND consent.EXTERNAL_CLIENT_ID = ?3
        """, UserConsentEntity.class)
        .setParameter(1, userId)
        .setParameter(2, clientStorageProvider)
        .setParameter(3, externalClientId);
}
}
```

FILE: SqlQuery3.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.USER_CONSENT AS consent
WHERE consent.USER_ID = @userId AND consent.CLIENT_STORAGE_PROVIDER = @clientStorageProvider AND consent.EXTERNAL_CLIENT_ID = @externalClientId
```

FILE: UserConsentsByUserQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class UserConsentsByUserQuery {
public static Query userConsentsByUser(EntityManager em, String userId) {
    return em.createNativeQuery("""
        SELECT *
        FROM {{schema}}.USER_CONSENT AS consent
        WHERE consent.USER_ID = ?1
        """, UserConsentEntity.class)
        .setParameter(1, userId);
}
}
```

FILE: SqlQuery4.sql | SqlQuery
```sql
SELECT *
FROM {{schema}}.USER_CONSENT AS consent
WHERE consent.USER_ID = @userId
```

FILE: GetRealmUserByUsernameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetRealmUserByUsernameQuery {
public static TypedQuery<UserEntity> getRealmUserByUsername(EntityManager em, String username, String realmId) {
    return em.createQuery("""
        select u
        from UserEntity u
        where u.username = :username and u.realmId = :realmId
        """, UserEntity.class)
        .setParameter("username", username)
        .setParameter("realmId", realmId);
}
}
```

FILE: JpqlQuery31.jpql | JpqlQuery
```jpql
select u
from UserEntity u
where u.username = :username and u.realmId = :realmId
```

FILE: GetRealmUserByEmailQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetRealmUserByEmailQuery {
public static TypedQuery<UserEntity> getRealmUserByEmail(EntityManager em, String email, String realmId) {
    return em.createQuery("""
        select u
        from UserEntity u
        where u.email = :email and u.realmId = :realmId
        """, UserEntity.class)
        .setParameter("email", email)
        .setParameter("realmId", realmId);
}
}
```

FILE: JpqlQuery32.jpql | JpqlQuery
```jpql
select u
from UserEntity u
where u.email = :email and u.realmId = :realmId
```

FILE: GetRealmUserByLastNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetRealmUserByLastNameQuery {
public static TypedQuery<UserEntity> getRealmUserByLastName(EntityManager em, String lastName, String realmId) {
    return em.createQuery("""
        select u
        from UserEntity u
        where u.lastName = :lastName and u.realmId = :realmId
        """, UserEntity.class)
        .setParameter("lastName", lastName)
        .setParameter("realmId", realmId);
}
}
```

FILE: JpqlQuery33.jpql | JpqlQuery
```jpql
select u
from UserEntity u
where u.lastName = :lastName and u.realmId = :realmId
```

FILE: GetRealmUserByFirstLastNameQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetRealmUserByFirstLastNameQuery {
public static TypedQuery<UserEntity> getRealmUserByFirstLastName(EntityManager em, String first, String last, String realmId) {
    return em.createQuery("""
        select u
        from UserEntity u
        where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
        """, UserEntity.class)
        .setParameter("first", first)
        .setParameter("last", last)
        .setParameter("realmId", realmId);
}
}
```

FILE: JpqlQuery34.jpql | JpqlQuery
```jpql
select u
from UserEntity u
where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: GetRealmUserByServiceAccountQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetRealmUserByServiceAccountQuery {
public static TypedQuery<UserEntity> getRealmUserByServiceAccount(EntityManager em, String clientInternalId, String realmId) {
    return em.createQuery("""
        select u
        from UserEntity u
        where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
        """, UserEntity.class)
        .setParameter("clientInternalId", clientInternalId)
        .setParameter("realmId", realmId);
}
}
```

FILE: JpqlQuery35.jpql | JpqlQuery
```jpql
select u
from UserEntity u
where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetRealmUsersByAttributeNameAndValueQuery {
public static TypedQuery<UserEntity> getRealmUsersByAttributeNameAndValue(EntityManager em, String realmId, String name, String value) {
    return em.createQuery("""
        select distinct u
        from UserEntity u
            join UserAttributeEntity attr on attr.user = u
        where u.realmId = :realmId and attr.name = :name and attr.value = :value
        """, UserEntity.class)
        .setParameter("realmId", realmId)
        .setParameter("name", name)
        .setParameter("value", value);
}
}
```

FILE: JpqlQuery36.jpql | JpqlQuery
```jpql
select distinct u
from UserEntity u
    join UserAttributeEntity attr on attr.user = u
where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class GetRealmUsersByAttributeNameAndLongValueQuery {
public static TypedQuery<UserEntity> getRealmUsersByAttributeNameAndLongValue(EntityManager em, String realmId, String name, byte[] longValueHash) {
    return em.createQuery("""
        select distinct u
        from UserEntity u
            join UserAttributeEntity attr on attr.user = u
        where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
        """, UserEntity.class)
        .setParameter("realmId", realmId)
        .setParameter("name", name)
        .setParameter("longValueHash", longValueHash);
}
}
```

FILE: JpqlQuery37.jpql | JpqlQuery
```jpql
select distinct u
from UserEntity u
    join UserAttributeEntity attr on attr.user = u
where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: UserMemberOfQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class UserMemberOfQuery {
public static TypedQuery<UserGroupMembershipEntity> userMemberOf(EntityManager em, String userId, String groupId) {
    return em.createQuery("""
        select m
        from UserGroupMembershipEntity m
        where m.USER_ID = :userId and m.groupId = :groupId
        """, UserGroupMembershipEntity.class)
        .setParameter("userId", userId)
        .setParameter("groupId", groupId);
}
}
```

FILE: JpqlQuery38.jpql | JpqlQuery
```jpql
select m
from UserGroupMembershipEntity m
where m.USER_ID = :userId and m.groupId = :groupId
```

FILE: UserGroupMembershipQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class UserGroupMembershipQuery {
public static TypedQuery<UserGroupMembershipEntity> userGroupMembership(EntityManager em, String userId) {
    return em.createQuery("""
        select m
        from UserGroupMembershipEntity m
        where m.USER_ID = :userId
        """, UserGroupMembershipEntity.class)
        .setParameter("userId", userId);
}
}
```

FILE: JpqlQuery39.jpql | JpqlQuery
```jpql
select m
from UserGroupMembershipEntity m
where m.USER_ID = :userId
```

FILE: UserCountInGroupsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;
import java.util.Collection;

public final class UserCountInGroupsQuery {
public static Query userCountInGroups(EntityManager em, String realmId, Collection<String> groupIds) {
    return em.createQuery("""
        select count(m.USER_ID)
        from UserGroupMembershipEntity m
            join UserEntity m_user on m.USER_ID = m_user.id
        where m_user.realmId = :realmId and m.groupId in :groupIds
        """)
        .setParameter("realmId", realmId)
        .setParameter("groupIds", groupIds);
}
}
```

FILE: JpqlQuery40.jpql | JpqlQuery
```jpql
select count(m.USER_ID)
from UserGroupMembershipEntity m
    join UserEntity m_user on m.USER_ID = m_user.id
where m_user.realmId = :realmId and m.groupId in :groupIds
```

FILE: UserHasRoleQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class UserHasRoleQuery {
public static TypedQuery<UserRoleMappingEntity> userHasRole(EntityManager em, String userId, String roleId) {
    return em.createQuery("""
        select m
        from UserRoleMappingEntity m
        where m.USER_ID = :userId and m.roleId = :roleId
        """, UserRoleMappingEntity.class)
        .setParameter("userId", userId)
        .setParameter("roleId", roleId);
}
}
```

FILE: JpqlQuery41.jpql | JpqlQuery
```jpql
select m
from UserRoleMappingEntity m
where m.USER_ID = :userId and m.roleId = :roleId
```

FILE: UserRoleMappingsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class UserRoleMappingsQuery {
public static TypedQuery<UserRoleMappingEntity> userRoleMappings(EntityManager em, String userId) {
    return em.createQuery("""
        select m
        from UserRoleMappingEntity m
        where m.USER_ID = :userId
        """, UserRoleMappingEntity.class)
        .setParameter("userId", userId);
}
}
```

FILE: JpqlQuery42.jpql | JpqlQuery
```jpql
select m
from UserRoleMappingEntity m
where m.USER_ID = :userId
```

FILE: UserRoleMappingIdsQuery.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class UserRoleMappingIdsQuery {
public static Query userRoleMappingIds(EntityManager em, String userId) {
    return em.createQuery("""
        select m.roleId
        from UserRoleMappingEntity m
        where m.USER_ID = :userId
        """)
        .setParameter("userId", userId);
}
}
```

FILE: JpqlQuery43.jpql | JpqlQuery
```jpql
select m.roleId
from UserRoleMappingEntity m
where m.USER_ID = :userId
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
    "Loss (ClientAttributeEntity.client, unit ClientAttributeEntity.java, artifact JavaEntity): @Id on the relation 'client' (derived identity) is read as its join column(s) 'CLIENT_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ClientEntity.attributes, unit ClientEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientEntity.protocolMappers, unit ClientEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientEntity.webOrigins, unit ClientEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientEntity.redirectUris, unit ClientEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientEntity.scopeMappingIds, unit ClientEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientEntity.id, unit ClientEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.attributes, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.attributes, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.protocolMappers, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientEntity.protocolMappers, unit ClientEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeAttributeEntity.clientScope, unit ClientScopeAttributeEntity.java, artifact JavaEntity): @Id on the relation 'clientScope' (derived identity) is read as its join column(s) 'SCOPE_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ClientScopeEntity.protocolMappers, unit ClientScopeEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientScopeEntity.attributes, unit ClientScopeEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientScopeEntity.scopeMappingIds, unit ClientScopeEntity.java, artifact JavaEntity): The initializer 'new HashSet<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (ClientScopeEntity.scopeMappingIds, unit ClientScopeEntity.java, artifact JavaEntity): The property is mapped by @ElementCollection, which the intermediate representation does not carry (excluded area 2); it is left out of the entity with everything stated about it (decision 177).",
    "Loss (ClientScopeEntity.id, unit ClientScopeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.protocolMappers, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.protocolMappers, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.attributes, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeEntity.attributes, unit ClientScopeEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (ClientScopeRoleMappingEntity.clientScope, unit ClientScopeRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'clientScope' (derived identity) is read as its join column(s) 'SCOPE_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ClientScopeRoleMappingEntity.role, unit ClientScopeRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'role' (derived identity) is read as its join column(s) 'ROLE_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (CompositeRoleEntity.parentRole, unit CompositeRoleEntity.java, artifact JavaEntity): @Id on the relation 'parentRole' (derived identity) is read as its join column(s) 'COMPOSITE' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (CompositeRoleEntity.childRole, unit CompositeRoleEntity.java, artifact JavaEntity): @Id on the relation 'childRole' (derived identity) is read as its join column(s) 'CHILD_ROLE' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (CredentialEntity.id, unit CredentialEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (CredentialEntity.salt, unit CredentialEntity.java, artifact JavaEntity): The annotation @Deprecated has no counterpart in the intermediate representation and was dropped.",
    "Loss (FederatedIdentityEntity.user, unit FederatedIdentityEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (GroupAttributeEntity.id, unit GroupAttributeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupEntity.attributes, unit GroupEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (GroupEntity.id, unit GroupEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupEntity.attributes, unit GroupEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupEntity.attributes, unit GroupEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (GroupRoleMappingEntity.group, unit GroupRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'group' (derived identity) is read as its join column(s) 'GROUP_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (ProtocolMapperEntity.id, unit ProtocolMapperEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleAttributeEntity.id, unit RoleAttributeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (RoleEntity.id, unit RoleEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (RoleEntity.attributes, unit RoleEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserAttributeEntity.id, unit UserAttributeEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserConsentClientScopeEntity.userConsent, unit UserConsentClientScopeEntity.java, artifact JavaEntity): @Id on the relation 'userConsent' (derived identity) is read as its join column(s) 'USER_CONSENT_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (UserConsentEntity.grantedClientScopes, unit UserConsentEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserConsentEntity.id, unit UserConsentEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserConsentEntity.grantedClientScopes, unit UserConsentEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserConsentEntity.grantedClientScopes, unit UserConsentEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.emailConstraint, unit UserEntity.java, artifact JavaEntity): The initializer 'KeycloakModelUtils.generateId()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The initializer 'new LinkedList<>()' is not a literal both languages spell alike; it was dropped.",
    "Loss (UserEntity.id, unit UserEntity.java, artifact JavaEntity): The annotation @Access has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.attributes, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.requiredActions, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.credentials, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(cascade) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation OneToMany(orphanRemoval) has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation @Fetch has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserEntity.federatedIdentities, unit UserEntity.java, artifact JavaEntity): The annotation @BatchSize has no counterpart in the intermediate representation and was dropped.",
    "Loss (UserGroupMembershipEntity.user, unit UserGroupMembershipEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (UserRequiredActionEntity.user, unit UserRequiredActionEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Loss (UserRoleMappingEntity.user, unit UserRoleMappingEntity.java, artifact JavaEntity): @Id on the relation 'user' (derived identity) is read as its join column(s) 'USER_ID' plus the relation: the key renders flat (decision 006), so the key part is the column and the relation stands beside it read-only over the same column; the reference form of the key part is not restated in the output.",
    "Supplied (ClientAttributeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ClientAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.name): Length 255 supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.value): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.CLIENT_ID): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.CLIENT_ID): Length 36 supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.CLIENT_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_ATTRIBUTES'.",
    "Supplied (ClientAttributeEntity.name): Assigned generation supplied by the database catalog: 'NAME' of '{{schema}}.CLIENT_ATTRIBUTES' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ClientEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ClientEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.id): Length 36 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.name): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.name): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.description): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.description): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.clientId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.clientId): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.clientId): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.enabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.alwaysDisplayInConsole): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.secret): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.secret): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.secret): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.registrationToken): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.registrationToken): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.registrationToken): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.clientAuthenticatorType): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.clientAuthenticatorType): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.clientAuthenticatorType): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.notBefore): Database type Integer supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Conflict (ClientEntity.notBefore): The source states the property is not nullable, the catalog column 'NOT_BEFORE' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (ClientEntity.publicClient): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.protocol): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.protocol): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.protocol): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.frontchannelLogout): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.fullScopeAllowed): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.realmId): Length 36 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.realmId): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.createdTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.createdTimestamp): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.lastModifiedTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.lastModifiedTimestamp): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.surrogateAuthRequired): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.rootUrl): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.rootUrl): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.rootUrl): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.baseUrl): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.baseUrl): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.baseUrl): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.managementUrl): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.managementUrl): Length 255 supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.managementUrl): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.bearerOnly): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.consentRequired): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.standardFlowEnabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.implicitFlowEnabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.directAccessGrantsEnabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.serviceAccountsEnabled): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientEntity.nodeReRegistrationTimeout): Database type Integer supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Conflict (ClientEntity.nodeReRegistrationTimeout): The source states the property is not nullable, the catalog column 'NODE_REREG_TIMEOUT' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (ClientEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.CLIENT' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ClientScopeAttributeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ClientScopeAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.name): Length 255 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.value): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.SCOPE_ID): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.SCOPE_ID): Length 36 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.SCOPE_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ATTRIBUTES'.",
    "Supplied (ClientScopeAttributeEntity.name): Assigned generation supplied by the database catalog: 'NAME' of '{{schema}}.CLIENT_SCOPE_ATTRIBUTES' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ClientScopeClientMappingEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ClientScopeClientMappingEntity.clientScopeId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Supplied (ClientScopeClientMappingEntity.clientScopeId): Length 255 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Supplied (ClientScopeClientMappingEntity.clientScopeId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Supplied (ClientScopeClientMappingEntity.clientId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Supplied (ClientScopeClientMappingEntity.clientId): Length 255 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Supplied (ClientScopeClientMappingEntity.clientId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Supplied (ClientScopeClientMappingEntity.defaultScope): Database type Boolean supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_CLIENT'.",
    "Conflict (ClientScopeClientMappingEntity): The source states the primary key (SCOPE_ID, CLIENT_ID), the catalog states (CLIENT_ID, SCOPE_ID) for '{{schema}}.CLIENT_SCOPE_CLIENT'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (ClientScopeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ClientScopeEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.name): Length 255 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.name): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.description): Length 255 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.description): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.realmId): Length 36 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.realmId): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.protocol): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.protocol): Length 255 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.protocol): Nullability (NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (ClientScopeEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.CLIENT_SCOPE' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (ClientScopeRoleMappingEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ClientScopeRoleMappingEntity.SCOPE_ID): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ROLE_MAPPING'.",
    "Supplied (ClientScopeRoleMappingEntity.SCOPE_ID): Length 36 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ROLE_MAPPING'.",
    "Supplied (ClientScopeRoleMappingEntity.SCOPE_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ROLE_MAPPING'.",
    "Supplied (ClientScopeRoleMappingEntity.ROLE_ID): Database type VarChar supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ROLE_MAPPING'.",
    "Supplied (ClientScopeRoleMappingEntity.ROLE_ID): Length 36 supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ROLE_MAPPING'.",
    "Supplied (ClientScopeRoleMappingEntity.ROLE_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE_ROLE_MAPPING'.",
    "Supplied (CompositeRoleEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (CompositeRoleEntity.COMPOSITE): Database type VarChar supplied by the database catalog from '{{schema}}.COMPOSITE_ROLE'.",
    "Supplied (CompositeRoleEntity.COMPOSITE): Length 36 supplied by the database catalog from '{{schema}}.COMPOSITE_ROLE'.",
    "Supplied (CompositeRoleEntity.COMPOSITE): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.COMPOSITE_ROLE'.",
    "Supplied (CompositeRoleEntity.CHILD_ROLE): Database type VarChar supplied by the database catalog from '{{schema}}.COMPOSITE_ROLE'.",
    "Supplied (CompositeRoleEntity.CHILD_ROLE): Length 36 supplied by the database catalog from '{{schema}}.COMPOSITE_ROLE'.",
    "Supplied (CompositeRoleEntity.CHILD_ROLE): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.COMPOSITE_ROLE'.",
    "Supplied (CredentialEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (CredentialEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.type): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.type): Length 255 supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.type): Nullability (NULL) supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.userLabel): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.userLabel): Length 255 supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.userLabel): Nullability (NULL) supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.createdDate): Database type BigInt supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.createdDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.secretData): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.secretData): Nullability (NULL) supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.credentialData): Database type VarChar supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.credentialData): Nullability (NULL) supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.priority): Database type Integer supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Conflict (CredentialEntity.priority): The source states the property is not nullable, the catalog column 'PRIORITY' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (CredentialEntity.salt): Database type VarBinary supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.salt): Length 16 supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.salt): Nullability (NULL) supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Supplied (CredentialEntity.version): Database type Integer supplied by the database catalog from '{{schema}}.CREDENTIAL'.",
    "Conflict (CredentialEntity.version): The source states the property is not nullable, the catalog column 'VERSION' is NULL. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (CredentialEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.CREDENTIAL' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (FederatedIdentityEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (FederatedIdentityEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.realmId): Length 36 supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.realmId): Nullability (NULL) supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.identityProvider): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.identityProvider): Length 255 supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.identityProvider): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.userId): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.userId): Length 255 supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.userId): Nullability (NULL) supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.userName): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.userName): Length 255 supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.userName): Nullability (NULL) supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.token): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.token): Nullability (NULL) supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.USER_ID): Database type VarChar supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.USER_ID): Length 36 supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Supplied (FederatedIdentityEntity.USER_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.FEDERATED_IDENTITY'.",
    "Conflict (FederatedIdentityEntity): The source states the primary key (USER_ID, IDENTITY_PROVIDER), the catalog states (IDENTITY_PROVIDER, USER_ID) for '{{schema}}.FEDERATED_IDENTITY'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (GroupAttributeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (GroupAttributeEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.name): Length 255 supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.value): Length 255 supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Supplied (GroupAttributeEntity.value): Nullability (NULL) supplied by the database catalog from '{{schema}}.GROUP_ATTRIBUTE'.",
    "Incompleteness (GroupAttributeEntity.id): The key column 'ID' of '{{schema}}.GROUP_ATTRIBUTE' is filled by a default constraint; the catalog cannot name the mechanism, so the generation strategy stays unspecified (decision 064).",
    "Supplied (GroupEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (GroupEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.name): Length 255 supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.name): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.description): Length 255 supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.description): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.parentId): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.parentId): Length 36 supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.parentId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.realm): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.realm): Length 36 supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.realm): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.type): Database type Integer supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.createdTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.createdTimestamp): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.lastModifiedTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.lastModifiedTimestamp): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.organizationId): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.organizationId): Length 255 supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.organizationId): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (GroupEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.KEYCLOAK_GROUP' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (GroupRoleMappingEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (GroupRoleMappingEntity.roleId): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ROLE_MAPPING'.",
    "Supplied (GroupRoleMappingEntity.roleId): Length 36 supplied by the database catalog from '{{schema}}.GROUP_ROLE_MAPPING'.",
    "Supplied (GroupRoleMappingEntity.roleId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.GROUP_ROLE_MAPPING'.",
    "Supplied (GroupRoleMappingEntity.GROUP_ID): Database type VarChar supplied by the database catalog from '{{schema}}.GROUP_ROLE_MAPPING'.",
    "Supplied (GroupRoleMappingEntity.GROUP_ID): Length 36 supplied by the database catalog from '{{schema}}.GROUP_ROLE_MAPPING'.",
    "Supplied (GroupRoleMappingEntity.GROUP_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.GROUP_ROLE_MAPPING'.",
    "Conflict (GroupRoleMappingEntity): The source states the primary key (GROUP_ID, ROLE_ID), the catalog states (ROLE_ID, GROUP_ID) for '{{schema}}.GROUP_ROLE_MAPPING'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (ProtocolMapperEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (ProtocolMapperEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.name): Length 255 supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.protocol): Database type VarChar supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.protocol): Length 255 supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.protocol): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.protocolMapper): Database type VarChar supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.protocolMapper): Length 255 supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.protocolMapper): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.PROTOCOL_MAPPER'.",
    "Supplied (ProtocolMapperEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.PROTOCOL_MAPPER' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (RoleAttributeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (RoleAttributeEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.name): Length 255 supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.value): Length 255 supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.value): Nullability (NULL) supplied by the database catalog from '{{schema}}.ROLE_ATTRIBUTE'.",
    "Supplied (RoleAttributeEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.ROLE_ATTRIBUTE' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (RoleEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (RoleEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.name): Length 255 supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.name): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.description): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.description): Length 255 supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.description): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.realmId): Length 255 supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.realmId): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.clientRole): Database type Boolean supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.clientId): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.clientId): Length 36 supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.clientId): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.clientRealmConstraint): Database type VarChar supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Conflict (RoleEntity.clientRealmConstraint): The source states length 36, the catalog column 'CLIENT_REALM_CONSTRAINT' has 255. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (RoleEntity.clientRealmConstraint): Nullability (NULL) supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (RoleEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.KEYCLOAK_ROLE' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (UserAttributeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserAttributeEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.name): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.name): Length 255 supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.name): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.value): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.value): Length 255 supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.value): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValueHash): Database type Binary supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValueHash): Length 64 supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValueHash): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValueHashLowerCase): Database type Binary supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValueHashLowerCase): Length 64 supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValueHashLowerCase): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValue): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Supplied (UserAttributeEntity.longValue): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ATTRIBUTE'.",
    "Incompleteness (UserAttributeEntity.id): The key column 'ID' of '{{schema}}.USER_ATTRIBUTE' is filled by a default constraint; the catalog cannot name the mechanism, so the generation strategy stays unspecified (decision 064).",
    "Supplied (UserConsentClientScopeEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserConsentClientScopeEntity.scopeId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.scopeId): Length 36 supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.scopeId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.parameter): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.parameter): Length 255 supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.parameter): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.USER_CONSENT_ID): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.USER_CONSENT_ID): Length 36 supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.USER_CONSENT_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT_CLIENT_SCOPE'.",
    "Supplied (UserConsentClientScopeEntity.scopeId): Assigned generation supplied by the database catalog: 'SCOPE_ID' of '{{schema}}.USER_CONSENT_CLIENT_SCOPE' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Incompleteness (UserConsentClientScopeEntity.parameter): The key column 'PARAMETER' of '{{schema}}.USER_CONSENT_CLIENT_SCOPE' is filled by a default constraint; the catalog cannot name the mechanism, so the generation strategy stays unspecified (decision 064).",
    "Supplied (UserConsentEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserConsentEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.clientId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.clientId): Length 255 supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.clientId): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.clientStorageProvider): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.clientStorageProvider): Length 36 supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.clientStorageProvider): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.externalClientId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.externalClientId): Length 255 supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.externalClientId): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.createdDate): Database type BigInt supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.createdDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.lastUpdatedDate): Database type BigInt supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.lastUpdatedDate): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserConsentEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.USER_CONSENT' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (UserEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserEntity.id): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.id): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.username): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.username): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.username): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.firstName): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.firstName): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.firstName): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.createdTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.createdTimestamp): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.lastModifiedTimestamp): Database type BigInt supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.lastModifiedTimestamp): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.lastName): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.lastName): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.lastName): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.email): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.email): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.email): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.enabled): Database type Boolean supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.emailVerified): Database type Boolean supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.emailConstraint): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.emailConstraint): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.emailConstraint): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.realmId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.realmId): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.realmId): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.federationLink): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.federationLink): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.federationLink): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.serviceAccountClientLink): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.serviceAccountClientLink): Length 255 supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.serviceAccountClientLink): Nullability (NULL) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.notBefore): Database type Integer supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity.id): Assigned generation supplied by the database catalog: 'ID' of '{{schema}}.USER_ENTITY' is neither an IDENTITY column nor backed by a default, so the value must arrive with the INSERT (decision 064).",
    "Supplied (UserGroupMembershipEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserGroupMembershipEntity.groupId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.groupId): Length 36 supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.groupId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.membershipType): Database type VarChar supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.membershipType): Length 255 supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.membershipType): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.USER_ID): Database type VarChar supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.USER_ID): Length 36 supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Supplied (UserGroupMembershipEntity.USER_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_GROUP_MEMBERSHIP'.",
    "Conflict (UserGroupMembershipEntity): The source states the primary key (USER_ID, GROUP_ID), the catalog states (GROUP_ID, USER_ID) for '{{schema}}.USER_GROUP_MEMBERSHIP'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (UserRequiredActionEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserRequiredActionEntity.action): Database type VarChar supplied by the database catalog from '{{schema}}.USER_REQUIRED_ACTION'.",
    "Supplied (UserRequiredActionEntity.action): Length 255 supplied by the database catalog from '{{schema}}.USER_REQUIRED_ACTION'.",
    "Supplied (UserRequiredActionEntity.action): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_REQUIRED_ACTION'.",
    "Supplied (UserRequiredActionEntity.USER_ID): Database type VarChar supplied by the database catalog from '{{schema}}.USER_REQUIRED_ACTION'.",
    "Supplied (UserRequiredActionEntity.USER_ID): Length 36 supplied by the database catalog from '{{schema}}.USER_REQUIRED_ACTION'.",
    "Supplied (UserRequiredActionEntity.USER_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_REQUIRED_ACTION'.",
    "Conflict (UserRequiredActionEntity): The source states the primary key (USER_ID, REQUIRED_ACTION), the catalog states (REQUIRED_ACTION, USER_ID) for '{{schema}}.USER_REQUIRED_ACTION'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (UserRoleMappingEntity): Schema '{{schema}}' supplied by the database catalog.",
    "Supplied (UserRoleMappingEntity.roleId): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ROLE_MAPPING'.",
    "Supplied (UserRoleMappingEntity.roleId): Length 255 supplied by the database catalog from '{{schema}}.USER_ROLE_MAPPING'.",
    "Supplied (UserRoleMappingEntity.roleId): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_ROLE_MAPPING'.",
    "Supplied (UserRoleMappingEntity.USER_ID): Database type VarChar supplied by the database catalog from '{{schema}}.USER_ROLE_MAPPING'.",
    "Supplied (UserRoleMappingEntity.USER_ID): Length 36 supplied by the database catalog from '{{schema}}.USER_ROLE_MAPPING'.",
    "Supplied (UserRoleMappingEntity.USER_ID): Nullability (NOT NULL) supplied by the database catalog from '{{schema}}.USER_ROLE_MAPPING'.",
    "Conflict (UserRoleMappingEntity): The source states the primary key (USER_ID, ROLE_ID), the catalog states (ROLE_ID, USER_ID) for '{{schema}}.USER_ROLE_MAPPING'. The source outranks the catalog (rule E9, decision 015), so the source value is kept.",
    "Supplied (CompositeRoleEntity): The whole primary key of '{{schema}}.COMPOSITE_ROLE' consists of two foreign keys, so the entity is marked as a junction table (decisions 005 and 015).",
    "Supplied (ClientEntity): Name 'UK_B71CJLBENV945RB6GCON438AT' of the unique constraint over (realmId, clientId) supplied by the database catalog from '{{schema}}.CLIENT'.",
    "Supplied (ClientScopeEntity): Name 'UK_CLI_SCOPE' of the unique constraint over (realmId, name) supplied by the database catalog from '{{schema}}.CLIENT_SCOPE'.",
    "Supplied (GroupEntity): Name 'SIBLING_NAMES' of the unique constraint over (realm, parentId, name) supplied by the database catalog from '{{schema}}.KEYCLOAK_GROUP'.",
    "Supplied (RoleEntity): Name 'UK_J3RWUVD56ONTGSUHOGM184WW2-2' of the unique constraint over (name, clientRealmConstraint) supplied by the database catalog from '{{schema}}.KEYCLOAK_ROLE'.",
    "Supplied (UserConsentEntity): Unique constraint 'UK_JKUWUVD56ONTGSUHOGM8UEWRT' (CLIENT_ID, CLIENT_STORAGE_PROVIDER, EXTERNAL_CLIENT_ID, USER_ID) supplied by the database catalog from '{{schema}}.USER_CONSENT'.",
    "Supplied (UserEntity): Name 'UK_DYKN684SL8UP1CRFEI6ECKHD7' of the unique constraint over (realmId, emailConstraint) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Supplied (UserEntity): Name 'UK_RU8TT6T700S9V50BU18WS5HA6' of the unique constraint over (realmId, username) supplied by the database catalog from '{{schema}}.USER_ENTITY'.",
    "Convention (ClientAttributeEntity.CLIENT_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (ClientScopeAttributeEntity.SCOPE_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (ClientScopeRoleMappingEntity.SCOPE_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (ClientScopeRoleMappingEntity.ROLE_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (CompositeRoleEntity.COMPOSITE): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (CompositeRoleEntity.CHILD_ROLE): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (FederatedIdentityEntity.USER_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (GroupRoleMappingEntity.GROUP_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (UserConsentClientScopeEntity.USER_CONSENT_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (UserGroupMembershipEntity.USER_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (UserRequiredActionEntity.USER_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (UserRoleMappingEntity.USER_ID): The property has no language type; String was inferred from the database type VarChar - a third-level convention (decision 015).",
    "Convention (ClientAttributeEntity.value, artifact JavaEntity): No length was stated and the literal type that carries the unicode facet needs one, so the artifact writes 255, the length Jakarta Persistence gives @Column when nobody states it (decision 080).",
    "Convention (ClientScopeClientMappingEntity.clientScopeId, artifact JavaEntity): No generation strategy was stated; an @Id without @GeneratedValue is assigned by the application in JPA, which is a convention of the target, not a fact of the source.",
    "Convention (ClientScopeClientMappingEntity.clientId, artifact JavaEntity): No generation strategy was stated; an @Id without @GeneratedValue is assigned by the application in JPA, which is a convention of the target, not a fact of the source.",
    "Convention (FederatedIdentityEntity.identityProvider, artifact JavaEntity): No generation strategy was stated; an @Id without @GeneratedValue is assigned by the application in JPA, which is a convention of the target, not a fact of the source.",
    "Convention (GroupAttributeEntity.id, artifact JavaEntity): No generation strategy was stated; an @Id without @GeneratedValue is assigned by the application in JPA, which is a convention of the target, not a fact of the source.",
    "Convention (GroupRoleMappingEntity.roleId, artifact JavaEntity): No generation strategy was stated; an @Id without @GeneratedValue is assigned by the application in JPA, which is a convention of the target, not a fact of the source.",
    "Convention (UserAttributeEntity.id, artifact JavaEntity): No generation strategy was stated; an @Id without @GeneratedValue is assigned by the application in JPA, which is a convention of the target, not a fact of the source.",
    "Convention (UserAttributeEntity.longValue, artifact JavaEntity): No length was stated and the literal type that carries the unicode facet needs one, so the artifact writes 255, the length Jakarta Persistence gives @Column when nobody states it (decision 080).",
    "Convention (UserConsentClientScopeEntity.parameter, artifact JavaEntity): No generation strategy was stated; an @Id without @GeneratedValue is assigned by the application in JPA, which is a convention of the target, not a fact of the source.",
    "Convention (UserGroupMembershipEntity.groupId, artifact JavaEntity): No generation strategy was stated; an @Id without @GeneratedValue is assigned by the application in JPA, which is a convention of the target, not a fact of the source.",
    "Convention (UserRequiredActionEntity.action, artifact JavaEntity): No generation strategy was stated; an @Id without @GeneratedValue is assigned by the application in JPA, which is a convention of the target, not a fact of the source.",
    "Convention (UserRoleMappingEntity.roleId, artifact JavaEntity): No generation strategy was stated; an @Id without @GeneratedValue is assigned by the application in JPA, which is a convention of the target, not a fact of the source.",
    "Fallback (query credentialByUser, unit CredentialEntity.java, artifact JavaQuery): JPQL in EclipseLink reaches the key 'id' the reference 'user' holds as 'USER_ID' only through an inner join of the referenced table, which drops the rows whose foreign key is NULL, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Convention (query getChildRoles, unit RoleEntity.java, artifact JpqlQuery): The query selects the entity 'r' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Fallback (query userConsentByUserAndClient, unit UserConsentEntity.java, artifact JavaQuery): JPQL in EclipseLink reaches the key 'id' the reference 'user' holds as 'USER_ID' only through an inner join of the referenced table, which drops the rows whose foreign key is NULL, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query userConsentByUserAndExternalClient, unit UserConsentEntity.java, artifact JavaQuery): JPQL in EclipseLink reaches the key 'id' the reference 'user' holds as 'USER_ID' only through an inner join of the referenced table, which drops the rows whose foreign key is NULL, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Fallback (query userConsentsByUser, unit UserConsentEntity.java, artifact JavaQuery): JPQL in EclipseLink reaches the key 'id' the reference 'user' holds as 'USER_ID' only through an inner join of the referenced table, which drops the rows whose foreign key is NULL, so the whole query was written in the native SQL of SqlServer2022 and handed to EntityManager.createNativeQuery; the artifact is bound to that dialect.",
    "Convention (query getRealmUsersByAttributeNameAndValue, unit UserEntity.java, artifact JpqlQuery): The query selects the entity 'u' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query getRealmUsersByAttributeNameAndLongValue, unit UserEntity.java, artifact JpqlQuery): The query selects the entity 'u' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows."
  ]
}
```
