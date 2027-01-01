FILE: ClientAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name="CLIENT_ATTRIBUTES", schema="{{schema}}")
@Entity
@IdClass(ClientAttributeEntity.Key.class)
public class ClientAttributeEntity {

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name = "CLIENT_ID")
    protected ClientEntity client;

    @Id
    @Column(name="NAME")
    protected String name;

    @Column(name = "VALUE")
    protected String value;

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

    public static class Key implements Serializable {

        protected String client;

        protected String name;

        public Key() {
        }

        public Key(String client, String name) {
            this.client = client;
            this.name = name;
        }

        public String getClient() {
            return client;
        }

        public String getName() {
            return name;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;
            return Objects.equals(client, key.client) && Objects.equals(name, key.name);
        }

        @Override
        public int hashCode() {
            return Objects.hash(client, name);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;
        if (!(o instanceof ClientAttributeEntity)) return false;

        ClientAttributeEntity key = (ClientAttributeEntity) o;

        if (client != null ? !client.getId().equals(key.client != null ? key.client.getId() : null) : key.client != null) return false;
        if (name != null ? !name.equals(key.name != null ? key.name : null) : key.name != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = client != null ? client.getId().hashCode() : 0;
        result = 31 * result + (name != null ? name.hashCode() : 0);
        return result;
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

import jakarta.persistence.CascadeType;
import jakarta.persistence.CollectionTable;
import jakarta.persistence.Column;
import jakarta.persistence.ElementCollection;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToMany;
import jakarta.persistence.PrePersist;
import jakarta.persistence.PreUpdate;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name="CLIENT", schema="{{schema}}", uniqueConstraints = {@UniqueConstraint(columnNames = {"REALM_ID", "CLIENT_ID"})})
public class ClientEntity {

    public static final int ID_MAX_LENGTH = 36;

    @Id
    @Column(name="ID", length = ID_MAX_LENGTH)
    private String id;
    @Column(name = "NAME")
    private String name;
    @Column(name = "DESCRIPTION")
    private String description;
    @Column(name = "CLIENT_ID")
    private String clientId;
    @Column(name="ENABLED")
    private boolean enabled;
    @Column(name = "ALWAYS_DISPLAY_IN_CONSOLE")
    private boolean alwaysDisplayInConsole;
    @Column(name="SECRET")
    private String secret;
    @Column(name="REGISTRATION_TOKEN")
    private String registrationToken;
    @Column(name="CLIENT_AUTHENTICATOR_TYPE")
    private String clientAuthenticatorType;
    @Column(name="NOT_BEFORE")
    private int notBefore;
    @Column(name="PUBLIC_CLIENT")
    private boolean publicClient;
    @Column(name="PROTOCOL")
    private String protocol;
    @Column(name="FRONTCHANNEL_LOGOUT")
    private boolean frontchannelLogout;
    @Column(name="FULL_SCOPE_ALLOWED")
    private boolean fullScopeAllowed;

    @Column(name = "REALM_ID")
    protected String realmId;

    @Column(name = "CREATED_TIMESTAMP")
    private Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    private Long lastModifiedTimestamp;

    @ElementCollection
    @Column(name="VALUE")
    @CollectionTable(name = "WEB_ORIGINS", schema="{{schema}}", joinColumns={ @JoinColumn(name="CLIENT_ID") })
    protected Set<String> webOrigins;

    @ElementCollection
    @Column(name="VALUE")
    @CollectionTable(name = "REDIRECT_URIS", schema="{{schema}}", joinColumns={ @JoinColumn(name="CLIENT_ID") })
    protected Set<String> redirectUris;

    @OneToMany(cascade ={CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "client")
    protected Collection<ClientAttributeEntity> attributes = new LinkedList<>();

    @OneToMany(cascade ={CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "client")
    Collection<ProtocolMapperEntity> protocolMappers = new LinkedList<>();

    @Column(name="SURROGATE_AUTH_REQUIRED")
    private boolean surrogateAuthRequired;

    @Column(name="ROOT_URL")
    private String rootUrl;

    @Column(name="BASE_URL")
    private String baseUrl;

    @Column(name="MANAGEMENT_URL")
    private String managementUrl;

    @Column(name="BEARER_ONLY")
    private boolean bearerOnly;

    @Column(name="CONSENT_REQUIRED")
    private boolean consentRequired;

    @Column(name="STANDARD_FLOW_ENABLED")
    private boolean standardFlowEnabled;

    @Column(name="IMPLICIT_FLOW_ENABLED")
    private boolean implicitFlowEnabled;

    @Column(name="DIRECT_ACCESS_GRANTS_ENABLED")
    private boolean directAccessGrantsEnabled;

    @Column(name="SERVICE_ACCOUNTS_ENABLED")
    private boolean serviceAccountsEnabled;

    @Column(name="NODE_REREG_TIMEOUT")
    private int nodeReRegistrationTimeout;

    @ElementCollection
    @Column(name="ROLE_ID")
    @CollectionTable(name="SCOPE_MAPPING", schema="{{schema}}", joinColumns = { @JoinColumn(name="CLIENT_ID")})
    private Set<String> scopeMappingIds;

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

    @PrePersist
    public void updateTimestampsOnCreate() {
        long now = System.currentTimeMillis();
        if (createdTimestamp == null) {
            createdTimestamp = now;
        }
        if (lastModifiedTimestamp == null) {
            lastModifiedTimestamp = createdTimestamp;
        }
    }

    @PreUpdate
    public void updateLastModifiedTimestamp() {
        lastModifiedTimestamp = System.currentTimeMillis();
    }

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

    public String getClientId() {
        return clientId;
    }

    public void setClientId(String clientId) {
        this.clientId = clientId;
    }

    public Set<String> getWebOrigins() {
        if (webOrigins == null) {
            webOrigins = new HashSet<>();
        }
        return webOrigins;
    }

    public void setWebOrigins(Set<String> webOrigins) {
        this.webOrigins = webOrigins;
    }

    public Set<String> getRedirectUris() {
        if (redirectUris == null) {
            redirectUris = new HashSet<>();
        }
        return redirectUris;
    }

    public void setRedirectUris(Set<String> redirectUris) {
        this.redirectUris = redirectUris;
    }

    public String getClientAuthenticatorType() {
        return clientAuthenticatorType;
    }

    public void setClientAuthenticatorType(String clientAuthenticatorType) {
        this.clientAuthenticatorType = clientAuthenticatorType;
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

    public Collection<ClientAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }

    public void setAttributes(Collection<ClientAttributeEntity> attributes) {
        this.attributes = attributes;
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

    public Collection<ProtocolMapperEntity> getProtocolMappers() {
        if (protocolMappers == null) {
            protocolMappers = new LinkedList<>();
        }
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
        if (scopeMappingIds == null) {
            scopeMappingIds = new HashSet<>();
        }
        return scopeMappingIds;
    }

    public void setScopeMappingIds(Set<String> scopeMappingIds) {
        this.scopeMappingIds = scopeMappingIds;
    }

    public void setScopeMapping(Set<String> scopeMappingIds) {
        this.scopeMappingIds = scopeMappingIds;
    }

    public String getRootUrlPlaceholder() {
        return null;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof ClientEntity)) return false;

        ClientEntity that = (ClientEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: ClientScopeAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name="CLIENT_SCOPE_ATTRIBUTES", schema="{{schema}}")
@Entity
@IdClass(ClientScopeAttributeEntity.Key.class)
public class ClientScopeAttributeEntity {

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name = "SCOPE_ID")
    protected ClientScopeEntity clientScope;

    @Id
    @Column(name="NAME")
    protected String name;

    @Column(name = "VALUE", length = 2048)
    protected String value;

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

    public static class Key implements Serializable {

        protected String clientScope;

        protected String name;

        public Key() {
        }

        public Key(String clientScope, String name) {
            this.clientScope = clientScope;
            this.name = name;
        }

        public String getClientScope() {
            return clientScope;
        }

        public String getName() {
            return name;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;
            return Objects.equals(clientScope, key.clientScope) && Objects.equals(name, key.name);
        }

        @Override
        public int hashCode() {
            return Objects.hash(clientScope, name);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;
        if (!(o instanceof ClientScopeAttributeEntity)) return false;

        ClientScopeAttributeEntity key = (ClientScopeAttributeEntity) o;

        if (clientScope != null ? !clientScope.getId().equals(key.clientScope != null ? key.clientScope.getId() : null) : key.clientScope != null) return false;
        if (name != null ? !name.equals(key.name != null ? key.name : null) : key.name != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = clientScope != null ? clientScope.getId().hashCode() : 0;
        result = 31 * result + (name != null ? name.hashCode() : 0);
        return result;
    }
}
```

FILE: ClientScopeClientMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;

@Entity
@Table(name="CLIENT_SCOPE_CLIENT", schema="{{schema}}")
@IdClass(ClientScopeClientMappingEntity.Key.class)
public class ClientScopeClientMappingEntity {

    @Id
    @Column(name = "SCOPE_ID")
    protected String clientScopeId;

    @Id
    @Column(name="CLIENT_ID")
    protected String clientId;

    @Column(name="DEFAULT_SCOPE")
    protected boolean defaultScope;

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

    public static class Key implements Serializable {

        protected String clientScopeId;

        protected String clientId;

        public Key() {
        }

        public Key(String clientScopeId, String clientId) {
            this.clientScopeId = clientScopeId;
            this.clientId = clientId;
        }

        public String getClientScopeId() {
            return clientScopeId;
        }

        public String getClientId() {
            return clientId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            ClientScopeClientMappingEntity.Key key = (ClientScopeClientMappingEntity.Key) o;

            if (clientScopeId != null ? !clientScopeId.equals(key.getClientScopeId() != null ? key.getClientScopeId() : null) : key.getClientScopeId() != null) return false;
            if (clientId != null ? !clientId.equals(key.getClientId() != null ? key.getClientId() : null) : key.getClientId() != null) return false;

            return true;
        }

        @Override
        public int hashCode() {
            int result = clientScopeId != null ? clientScopeId.hashCode() : 0;
            result = 31 * result + (clientId != null ? clientId.hashCode() : 0);
            return result;
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;
        if (!(o instanceof ClientScopeClientMappingEntity)) return false;

        ClientScopeClientMappingEntity key = (ClientScopeClientMappingEntity) o;

        if (clientScopeId != null ? !clientScopeId.equals(key.getClientScopeId() != null ? key.getClientScopeId() : null) : key.getClientScopeId() != null) return false;
        if (clientId != null ? !clientId.equals(key.getClientId() != null ? key.getClientId() : null) : key.getClientId() != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = clientScopeId != null ? clientScopeId.hashCode() : 0;
        result = 31 * result + (clientId != null ? clientId.hashCode() : 0);
        return result;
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

import jakarta.persistence.CascadeType;
import jakarta.persistence.CollectionTable;
import jakarta.persistence.Column;
import jakarta.persistence.ElementCollection;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name="CLIENT_SCOPE", schema="{{schema}}", uniqueConstraints = {@UniqueConstraint(columnNames = {"REALM_ID", "NAME"})})
public class ClientScopeEntity {

    @Id
    @Column(name="ID", length = 36)
    private String id;
    @Column(name = "NAME")
    private String name;
    @Column(name = "DESCRIPTION")
    private String description;
    @OneToMany(cascade ={CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "clientScope")
    Collection<ProtocolMapperEntity> protocolMappers = new LinkedList<>();

    @Column(name = "REALM_ID")
    protected String realmId;

    @Column(name="PROTOCOL")
    private String protocol;

    @OneToMany(cascade ={CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "clientScope")
    protected Collection<ClientScopeAttributeEntity> attributes = new LinkedList<>();

    @ElementCollection
    @Column(name="ROLE_ID")
    @CollectionTable(name="CLIENT_SCOPE_ROLE_MAPPING", schema="{{schema}}", joinColumns = { @JoinColumn(name="SCOPE_ID")})
    private Set<String> scopeMappingIds = new HashSet<>();

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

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
        if (protocolMappers == null) {
            protocolMappers = new LinkedList<>();
        }
        return protocolMappers;
    }

    public void setProtocolMappers(Collection<ProtocolMapperEntity> protocolMappers) {
        this.protocolMappers = protocolMappers;
    }

    public String getProtocol() {
        return protocol;
    }

    public void setProtocol(String protocol) {
        this.protocol = protocol;
    }

    public Collection<ClientScopeAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof ClientScopeEntity)) return false;

        ClientScopeEntity that = (ClientScopeEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: ClientScopeRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name="CLIENT_SCOPE_ROLE_MAPPING", schema="{{schema}}")
@Entity
@IdClass(ClientScopeRoleMappingEntity.Key.class)
public class ClientScopeRoleMappingEntity {

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name = "SCOPE_ID")
    protected ClientScopeEntity clientScope;

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name="ROLE_ID")
    protected RoleEntity role;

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

    public static class Key implements Serializable {

        protected String clientScope;

        protected String role;

        public Key() {
        }

        public Key(String clientScope, String role) {
            this.clientScope = clientScope;
            this.role = role;
        }

        public String getClientScope() {
            return clientScope;
        }

        public String getRole() {
            return role;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;
            return Objects.equals(clientScope, key.clientScope) && Objects.equals(role, key.role);
        }

        @Override
        public int hashCode() {
            return Objects.hash(clientScope, role);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null || getClass() != o.getClass()) return false;
        if (!(o instanceof ClientScopeRoleMappingEntity)) return false;

        ClientScopeRoleMappingEntity key = (ClientScopeRoleMappingEntity) o;

        if (clientScope != null ? !clientScope.getId().equals(key.clientScope != null ? key.clientScope.getId() : null) : key.clientScope != null) return false;
        if (role != null ? !role.getId().equals(key.role != null ? key.role.getId() : null) : key.role != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = clientScope != null ? clientScope.getId().hashCode() : 0;
        result = 31 * result + (role != null ? role.getId().hashCode() : 0);
        return result;
    }
}
```

FILE: CompositeRoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name="COMPOSITE_ROLE", schema="{{schema}}")
@IdClass(CompositeRoleEntity.Key.class)
public class CompositeRoleEntity {
    @Id
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="COMPOSITE")
    private RoleEntity parentRole;

    @Id
    @ManyToOne(fetch=FetchType.LAZY)
    @JoinColumn(name="CHILD_ROLE")
    private RoleEntity childRole;

    public CompositeRoleEntity() {
    }

    public CompositeRoleEntity(RoleEntity parentRole, RoleEntity childRole) {
        // Fields must not be null otherwise the automatic dependency detection will not work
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof CompositeRoleEntity that)) return false;

        return parentRole.equals(that.parentRole) && childRole.equals(that.childRole);
    }

    @Override
    public int hashCode() {
        return Objects.hash(childRole, parentRole);
    }

    public static class Key implements Serializable {
        private String childRole;
        private String parentRole;

        public Key() {
        }

        public Key(String parentRole, String childRole) {
            this.childRole = childRole;
            this.parentRole = parentRole;
        }

        public String getChildRole() {
            return childRole;
        }

        public void setChildRole(String childRole) {
            this.childRole = childRole;
        }

        public String getParentRole() {
            return parentRole;
        }

        public void setParentRole(String parentRole) {
            this.parentRole = parentRole;
        }

        @Override
        public boolean equals(Object o) {
            if (!(o instanceof Key key)) return false;
            return Objects.equals(childRole, key.childRole) && Objects.equals(parentRole, key.parentRole);
        }

        @Override
        public int hashCode() {
            return Objects.hash(childRole, parentRole);
        }
    }
}
```

FILE: CredentialEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;
import jakarta.persistence.Version;

@Table(name="CREDENTIAL", schema="{{schema}}")
@Entity
public class CredentialEntity {
    @Id
    @Column(name="ID", length = 36)
    protected String id;

    @Column(name="TYPE")
    protected String type;

    @Column(name="USER_LABEL")
    protected String userLabel;

    @Column(name="CREATED_DATE")
    protected Long createdDate;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name="USER_ID")
    protected UserEntity user;

    @Column(name="SECRET_DATA")
    protected String secretData;

    @Column(name="CREDENTIAL_DATA")
    protected String credentialData;

    @Column(name="PRIORITY")
    protected int priority;

    @Deprecated // Needed just for backwards compatibility when migrating old credentials
    @Column(name="SALT")
    protected byte[] salt;

    @Version
    @Column(name="VERSION")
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

    public UserEntity getUser() {
        return user;
    }
    public void setUser(UserEntity user) {
        this.user = user;
    }

    @Deprecated
    public byte[] getSalt() {
        return salt;
    }

    @Deprecated
    public void setSalt(byte[] salt) {
        this.salt = salt;
    }

    public Long getCreatedDate() {
        return createdDate;
    }
    public void setCreatedDate(Long createdDate) {
        this.createdDate = createdDate;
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

    public int getVersion() {
        return version;
    }

    public void setVersion(int version) {
        this.version = version;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof CredentialEntity)) return false;

        CredentialEntity that = (CredentialEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: FederatedIdentityEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name="FEDERATED_IDENTITY", schema="{{schema}}")
@Entity
@IdClass(FederatedIdentityEntity.Key.class)
public class FederatedIdentityEntity {

    @Id
    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    private UserEntity user;

    @Column(name = "REALM_ID")
    protected String realmId;

    @Id
    @Column(name = "IDENTITY_PROVIDER")
    protected String identityProvider;
    @Column(name = "FEDERATED_USER_ID")
    protected String userId;
    @Column(name = "FEDERATED_USERNAME")
    protected String userName;

    @Column(name = "TOKEN")
    protected String token;

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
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

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public void setToken(String token) {
        this.token = token;
    }

    public String getToken() {
        return token;
    }

    public static class Key implements Serializable {

        protected String user;

        protected String identityProvider;

        public Key() {
        }

        public Key(String user, String identityProvider) {
            this.user = user;
            this.identityProvider = identityProvider;
        }

        public String getUser() {
            return user;
        }

        public String getIdentityProvider() {
            return identityProvider;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;
            return Objects.equals(identityProvider, key.identityProvider) && Objects.equals(user, key.user);
        }

        @Override
        public int hashCode() {
            return Objects.hash(user, identityProvider);
        }

        @Override
        public String toString() {
            return "FederatedIdentityEntity.Key [user=" + user + ", identityProvider=" + identityProvider + "]";
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof FederatedIdentityEntity)) return false;

        FederatedIdentityEntity key = (FederatedIdentityEntity) o;

        if (identityProvider != null ? !identityProvider.equals(key.identityProvider) : key.identityProvider != null)
            return false;
        if (user != null ? !user.getId().equals(key.user != null ? key.user.getId() : null) : key.user != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = user != null ? user.getId().hashCode() : 0;
        result = 31 * result + (identityProvider != null ? identityProvider.hashCode() : 0);
        return result;
    }
}
```

FILE: GroupAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name="GROUP_ATTRIBUTE", schema="{{schema}}")
@Entity
public class GroupAttributeEntity {

    @Id
    @Column(name="ID", length = 36)
    protected String id;

    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name = "GROUP_ID")
    protected GroupEntity group;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE")
    protected String value;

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

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public GroupEntity getGroup() {
        return group;
    }

    public void setGroup(GroupEntity group) {
        this.group = group;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof GroupAttributeEntity)) return false;

        GroupAttributeEntity that = (GroupAttributeEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: GroupEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name="KEYCLOAK_GROUP", schema="{{schema}}",
        uniqueConstraints = { @UniqueConstraint(columnNames = {"REALM_ID", "PARENT_GROUP", "NAME"})}
)
public class GroupEntity {

    /**
     * ID set in the PARENT column to mark the group as top level.
     */
    public static String TOP_PARENT_ID = " ";

    @Id
    @Column(name="ID", length = 36)
    protected String id;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "DESCRIPTION")
    protected String description;

    @Column(name = "PARENT_GROUP")
    private String parentId;

    @Column(name = "REALM_ID")
    private String realm;

    @Column(name = "TYPE")
    private int type;

    @Column(name = "CREATED_TIMESTAMP")
    private Long createdTimestamp;

    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    private Long lastModifiedTimestamp;

    /**
     * In case of ORGANIZATION group type, this points to the Organization that owns this group
     */
    @Column(name = "ORG_ID")
    private String organizationId;

    @OneToMany(
            cascade = CascadeType.REMOVE,
            orphanRemoval = true, mappedBy="group")
    protected Collection<GroupAttributeEntity> attributes = new LinkedList<>();

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public Collection<GroupAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }

    public void setAttributes(Collection<GroupAttributeEntity> attributes) {
        this.attributes = attributes;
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

    public String getRealm() {
        return realm;
    }

    public void setRealm(String realm) {
        this.realm = realm;
    }

    public String getParentId() {
        return parentId;
    }

    public void setParentId(String parentId) {
        this.parentId = parentId;
    }

    public int getType() {
        return type;
    }

    public void setType(int type) {
        this.type = type;
    }

    public String getOrganizationId() {
        return organizationId;
    }

    public void setOrganizationId(String organizationId) {
        this.organizationId = organizationId;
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof GroupEntity)) return false;

        GroupEntity that = (GroupEntity) o;

        if (!id.equals(that.id)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: GroupRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name="GROUP_ROLE_MAPPING", schema="{{schema}}")
@Entity
@IdClass(GroupRoleMappingEntity.Key.class)
public class GroupRoleMappingEntity {

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name="GROUP_ID")
    protected GroupEntity group;

    @Id
    @Column(name = "ROLE_ID")
    protected String roleId;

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

    public static class Key implements Serializable {

        protected String group;

        protected String roleId;

        public Key() {
        }

        public Key(String group, String roleId) {
            this.group = group;
            this.roleId = roleId;
        }

        public String getGroup() {
            return group;
        }

        public String getRoleId() {
            return roleId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;
            return Objects.equals(roleId, key.roleId) && Objects.equals(group, key.group);
        }

        @Override
        public int hashCode() {
            return Objects.hash(group, roleId);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof GroupRoleMappingEntity)) return false;

        GroupRoleMappingEntity key = (GroupRoleMappingEntity) o;

        if (!roleId.equals(key.roleId)) return false;
        if (!group.equals(key.group)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = group.hashCode();
        result = 31 * result + roleId.hashCode();
        return result;
    }
}
```

FILE: ProtocolMapperEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name="PROTOCOL_MAPPER", schema="{{schema}}")
public class ProtocolMapperEntity {

    @Id
    @Column(name="ID", length = 36)
    protected String id;

    @Column(name="NAME")
    protected String name;

    @Column(name = "PROTOCOL")
    protected String protocol;
    @Column(name = "PROTOCOL_MAPPER_NAME")
    protected String protocolMapper;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CLIENT_ID")
    private ClientEntity client;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "CLIENT_SCOPE_ID")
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof ProtocolMapperEntity)) return false;

        ProtocolMapperEntity that = (ProtocolMapperEntity) o;

        if (!id.equals(that.id)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: RoleAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name = "ROLE_ATTRIBUTE", schema="{{schema}}")
@Entity
public class RoleAttributeEntity {

    @Id
    @Column(name = "ID", length = 36)
    protected String id;

    @ManyToOne(fetch = FetchType.LAZY)
    @JoinColumn(name = "ROLE_ID")
    protected RoleEntity role;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE")
    protected String value;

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

    public String getValue() {
        return value;
    }

    public void setValue(String value) {
        this.value = value;
    }

    public RoleEntity getRole() {
        return role;
    }

    public void setRole(RoleEntity role) {
        this.role = role;
    }

    @Override
    public boolean equals(Object o) {
        boolean result = false;

        if (o instanceof RoleAttributeEntity) {
            RoleAttributeEntity otherRole = (RoleAttributeEntity) o;
            result = id.equals(otherRole.id);
        }

        return result;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: RoleEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.LinkedList;
import java.util.List;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name="KEYCLOAK_ROLE", schema="{{schema}}", uniqueConstraints = {
        @UniqueConstraint(columnNames = { "NAME", "CLIENT_REALM_CONSTRAINT" })
})
public class RoleEntity {
    @Id
    @Column(name="ID", length = 36)
    private String id;

    @Column(name = "NAME")
    private String name;

    @Column(name = "DESCRIPTION")
    private String description;

    // hax! couldn't get constraint to work properly
    @Column(name = "REALM_ID")
    private String realmId;

    @Column(name="CLIENT_ROLE")
    private boolean clientRole;

    @Column(name="CLIENT")
    private String clientId;

    // Hack to ensure that either name+client or name+realm are unique. Needed due to MS-SQL as it don't allow multiple NULL values in the column, which is part of constraint
    @Column(name="CLIENT_REALM_CONSTRAINT", length = 36)
    private String clientRealmConstraint;

    // Explicitly not using OrphanRemoval as we're handling the removal manually through JPQL but at the same time we still
    // want to remove elements from the entity's collection in a manual way.
    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = false, mappedBy="role")
    protected List<RoleAttributeEntity> attributes = new LinkedList<>();

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
        this.clientRealmConstraint = realmId;
    }

    public List<RoleAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }

    public void setAttributes(List<RoleAttributeEntity> attributes) {
        this.attributes = attributes;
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
        this.clientRealmConstraint = clientId;
    }

    public String getClientRealmConstraint() {
        return clientRealmConstraint;
    }

    public void setClientRealmConstraint(String clientRealmConstraint) {
        this.clientRealmConstraint = clientRealmConstraint;
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof RoleEntity)) return false;

        RoleEntity that = (RoleEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: UserAttributeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.util.Locale;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name="USER_ATTRIBUTE", schema="{{schema}}")
@Entity
public class UserAttributeEntity {

    @Id
    @Column(name="ID", length = 36)
    protected String id;

    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name = "USER_ID")
    protected UserEntity user;

    @Column(name = "NAME")
    protected String name;

    @Column(name = "VALUE")
    protected String value;

    @Column(name = "LONG_VALUE_HASH")
    private byte[] longValueHash;
    @Column(name = "LONG_VALUE_HASH_LOWER_CASE")
    private byte[] longValueHashLowerCase;
    @Column(name = "LONG_VALUE")
    private String longValue;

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

    public String getValue() {
        if (value != null && longValue != null) {
            throw new IllegalStateException(String.format("User with id %s should not have set both `value` and `longValue` for attribute %s.", user.getId(), name));
        }
        return value != null ? value : longValue;
    }

    public void setValue(String value) {
        if (value == null) {
            this.value = null;
            this.longValue = null;
            this.longValueHash = null;
            this.longValueHashLowerCase = null;
        } else if (value.length() > 255) {
            this.value = null;
            this.longValue = value;
            this.longValueHash = sha256(value);
            this.longValueHashLowerCase = sha256(value.toLowerCase(Locale.ROOT));
        } else {
            this.value = value;
            this.longValue = null;
            this.longValueHash = null;
            this.longValueHashLowerCase = null;
        }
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

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
    }

    private static byte[] sha256(String value) {
        try {
            return MessageDigest.getInstance("SHA-256").digest(value.getBytes(StandardCharsets.UTF_8));
        } catch (NoSuchAlgorithmException e) {
            throw new IllegalStateException(e);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserAttributeEntity)) return false;

        UserAttributeEntity that = (UserAttributeEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: UserConsentClientScopeEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;
import java.util.Optional;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name="USER_CONSENT_CLIENT_SCOPE", schema="{{schema}}")
@IdClass(UserConsentClientScopeEntity.Key.class)
public class UserConsentClientScopeEntity {

    public static String NOT_AVAILABLE_PARAM = "#N A#";

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name = "USER_CONSENT_ID")
    protected UserConsentEntity userConsent;

    @Id
    @Column(name="SCOPE_ID")
    protected String scopeId;

    @Id
    @Column(name="PARAMETER")
    protected String parameter;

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

    public Optional<String> getParameter() {
        return Optional.ofNullable(NOT_AVAILABLE_PARAM.equals(parameter)
                ? null
                : parameter);
    }

    public void setParameter(String parameter) {
        this.parameter = parameter == null
                ? NOT_AVAILABLE_PARAM
                : parameter;
    }

    private static String idOf(UserConsentEntity consent) {
        return consent == null ? null : consent.getId();
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserConsentClientScopeEntity)) return false;

        UserConsentClientScopeEntity that = (UserConsentClientScopeEntity) o;
        Key myKey = new Key(idOf(this.userConsent), this.scopeId, this.parameter);
        Key hisKey = new Key(idOf(that.userConsent), that.scopeId, that.parameter);
        return myKey.equals(hisKey);
    }

    @Override
    public int hashCode() {
        Key myKey = new Key(idOf(this.userConsent), this.scopeId, this.parameter);
        return myKey.hashCode();
    }

    public static class Key implements Serializable {

        protected String userConsent;

        protected String scopeId;

        protected String parameter;

        public Key() {
        }

        public Key(String userConsent, String scopeId, String parameter) {
            this.userConsent = userConsent;
            this.scopeId = scopeId;
            this.parameter = parameter;
        }

        public String getUserConsent() {
            return userConsent;
        }

        public String getScopeId() {
            return scopeId;
        }

        public String getParameter() {
            return parameter;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;
            return Objects.equals(userConsent, key.userConsent)
                    && Objects.equals(scopeId, key.scopeId)
                    && Objects.equals(parameter, key.parameter);
        }

        @Override
        public int hashCode() {
            return Objects.hash(userConsent, scopeId, parameter);
        }
    }
}
```

FILE: UserConsentEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name="USER_CONSENT", schema="{{schema}}", uniqueConstraints = {
        @UniqueConstraint(columnNames = {"USER_ID", "CLIENT_ID"})
})
public class UserConsentEntity {

    @Id
    @Column(name="ID", length = 36)
    protected String id;

    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name="USER_ID")
    protected UserEntity user;

    @Column(name="CLIENT_ID")
    protected String clientId;

    @Column(name="CLIENT_STORAGE_PROVIDER")
    protected String clientStorageProvider;

    @Column(name="EXTERNAL_CLIENT_ID")
    protected String externalClientId;

    @OneToMany(cascade ={CascadeType.REMOVE}, orphanRemoval = true, mappedBy = "userConsent")
    Collection<UserConsentClientScopeEntity> grantedClientScopes = new LinkedList<>();

    @Column(name = "CREATED_DATE")
    private Long createdDate;

    @Column(name = "LAST_UPDATED_DATE")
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

    public Collection<UserConsentClientScopeEntity> getGrantedClientScopes() {
        if (grantedClientScopes == null) {
            grantedClientScopes = new LinkedList<>();
        }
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserConsentEntity)) return false;

        UserConsentEntity that = (UserConsentEntity) o;

        if (!id.equals(that.getId())) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: UserEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;
import java.util.LinkedList;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.OneToMany;
import jakarta.persistence.Table;
import jakarta.persistence.UniqueConstraint;

@Entity
@Table(name="USER_ENTITY", schema="{{schema}}", uniqueConstraints = {
        @UniqueConstraint(columnNames = { "REALM_ID", "USERNAME" }),
        @UniqueConstraint(columnNames = { "REALM_ID", "EMAIL_CONSTRAINT" })
})
public class UserEntity {
    @Id
    @Column(name="ID", length = 36)
    protected String id;

    @Column(name = "USERNAME")
    protected String username;
    @Column(name = "FIRST_NAME")
    protected String firstName;
    @Column(name = "CREATED_TIMESTAMP")
    protected Long createdTimestamp;
    @Column(name = "LAST_MODIFIED_TIMESTAMP")
    protected Long lastModifiedTimestamp;
    @Column(name = "LAST_NAME")
    protected String lastName;
    @Column(name = "EMAIL")
    protected String email;
    @Column(name = "ENABLED")
    protected boolean enabled;
    @Column(name = "EMAIL_VERIFIED")
    protected boolean emailVerified;

    // This is necessary to be able to dynamically switch unique email constraints on and off in the realm settings
    @Column(name = "EMAIL_CONSTRAINT")
    protected String emailConstraint = java.util.UUID.randomUUID().toString();

    @Column(name = "REALM_ID")
    protected String realmId;

    // Explicitly not using OrphanRemoval as we're handling the removal manually through JPQL but at the same time we still
    // want to remove elements from the entity's collection in a manual way.
    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = false, mappedBy="user")
    protected Collection<UserAttributeEntity> attributes = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy="user")
    protected Collection<UserRequiredActionEntity> requiredActions = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy="user")
    protected Collection<CredentialEntity> credentials = new LinkedList<>();

    @OneToMany(cascade = CascadeType.REMOVE, orphanRemoval = true, mappedBy="user")
    protected Collection<FederatedIdentityEntity> federatedIdentities = new LinkedList<>();

    @Column(name="FEDERATION_LINK")
    protected String federationLink;

    @Column(name="SERVICE_ACCOUNT_CLIENT_LINK")
    protected String serviceAccountClientLink;

    @Column(name="NOT_BEFORE")
    protected int notBefore;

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

    public Long getCreatedTimestamp() {
        return createdTimestamp;
    }

    public void setCreatedTimestamp(Long timestamp) {
        createdTimestamp = timestamp;
    }

    public Long getLastModifiedTimestamp() {
        return lastModifiedTimestamp;
    }

    public void setLastModifiedTimestamp(Long timestamp) {
        lastModifiedTimestamp = timestamp;
    }

    public String getFirstName() {
        return firstName;
    }

    public void setFirstName(String firstName) {
        this.firstName = firstName;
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
        setEmail(email, false);
    }

    public void setEmail(String email, boolean allowDuplicate) {
        this.email = email;
        this.emailConstraint = email == null || allowDuplicate ? java.util.UUID.randomUUID().toString() : email;
    }

    public boolean isEnabled() {
        return enabled;
    }

    public void setEnabled(boolean enabled) {
        this.enabled = enabled;
    }

    public String getEmailConstraint() {
        return emailConstraint;
    }

    public void setEmailConstraint(String emailConstraint) {
        this.emailConstraint = emailConstraint;
    }

    public boolean isEmailVerified() {
        return emailVerified;
    }

    public void setEmailVerified(boolean emailVerified) {
        this.emailVerified = emailVerified;
    }

    public Collection<UserAttributeEntity> getAttributes() {
        if (attributes == null) {
            attributes = new LinkedList<>();
        }
        return attributes;
    }

    public void setAttributes(Collection<UserAttributeEntity> attributes) {
        this.attributes = attributes;
    }

    public Collection<UserRequiredActionEntity> getRequiredActions() {
        if (requiredActions == null) {
            requiredActions = new LinkedList<>();
        }
        return requiredActions;
    }

    public void setRequiredActions(Collection<UserRequiredActionEntity> requiredActions) {
        this.requiredActions = requiredActions;
    }

    public String getRealmId() {
        return realmId;
    }

    public void setRealmId(String realmId) {
        this.realmId = realmId;
    }

    public Collection<CredentialEntity> getCredentials() {
        if (credentials == null) {
            credentials = new LinkedList<>();
        }
        return credentials;
    }

    public void setCredentials(Collection<CredentialEntity> credentials) {
        this.credentials = credentials;
    }

    public Collection<FederatedIdentityEntity> getFederatedIdentities() {
        if (federatedIdentities == null) {
            federatedIdentities = new LinkedList<>();
        }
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

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserEntity)) return false;

        UserEntity that = (UserEntity) o;

        if (!id.equals(that.id)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        return id.hashCode();
    }
}
```

FILE: UserGroupMembershipEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name="USER_GROUP_MEMBERSHIP", schema="{{schema}}")
@Entity
@IdClass(UserGroupMembershipEntity.Key.class)
public class UserGroupMembershipEntity {

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name="USER_ID")
    protected UserEntity user;

    @Id
    @Column(name = "GROUP_ID")
    protected String groupId;

    @Column(name = "MEMBERSHIP_TYPE")
    private String membershipType;

    /**
     * Local replacement for the membership type of the source model.
     */
    public enum MembershipType {
        MANAGED, UNMANAGED
    }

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

    public MembershipType getMembershipType() {
        return MembershipType.valueOf(membershipType);
    }

    public void setMembershipType(MembershipType membershipType) {
        this.membershipType = membershipType.toString();
    }

    public static class Key implements Serializable {

        protected String user;

        protected String groupId;

        public Key() {
        }

        public Key(String user, String groupId) {
            this.user = user;
            this.groupId = groupId;
        }

        public String getUser() {
            return user;
        }

        public String getGroupId() {
            return groupId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;
            return Objects.equals(groupId, key.groupId) && Objects.equals(user, key.user);
        }

        @Override
        public int hashCode() {
            return Objects.hash(user, groupId);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserGroupMembershipEntity)) return false;

        UserGroupMembershipEntity key = (UserGroupMembershipEntity) o;

        if (!groupId.equals(key.groupId)) return false;
        if (!user.equals(key.user)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = user.hashCode();
        result = 31 * result + groupId.hashCode();
        return result;
    }
}
```

FILE: UserRequiredActionEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Entity
@Table(name="USER_REQUIRED_ACTION", schema="{{schema}}")
@IdClass(UserRequiredActionEntity.Key.class)
public class UserRequiredActionEntity {

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name="USER_ID")
    protected UserEntity user;

    @Id
    @Column(name="REQUIRED_ACTION")
    protected String action;

    public String getAction() {
        return action;
    }

    public void setAction(String action) {
        this.action = action;
    }

    public UserEntity getUser() {
        return user;
    }

    public void setUser(UserEntity user) {
        this.user = user;
    }

    public static class Key implements Serializable {

        protected String user;

        protected String action;

        public Key() {
        }

        public Key(String user, String action) {
            this.user = user;
            this.action = action;
        }

        public String getUser() {
            return user;
        }

        public String getAction() {
            return action;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;
            if (action != key.action) return false;
            return Objects.equals(user, key.user);
        }

        @Override
        public int hashCode() {
            return Objects.hash(user, action);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserRequiredActionEntity)) return false;

        UserRequiredActionEntity key = (UserRequiredActionEntity) o;

        if (action != key.action) return false;
        if (user != null ? !user.getId().equals(key.user != null ? key.user.getId() : null) : key.user != null) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = user != null ? user.getId().hashCode() : 0;
        result = 31 * result + (action != null ? action.hashCode() : 0);
        return result;
    }
}
```

FILE: UserRoleMappingEntity.java | JavaEntity
```java
package org.keycloak.models.jpa.entities;

import java.io.Serializable;
import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.Table;

@Table(name="USER_ROLE_MAPPING", schema="{{schema}}")
@Entity
@IdClass(UserRoleMappingEntity.Key.class)
public class UserRoleMappingEntity  {

    @Id
    @ManyToOne(fetch= FetchType.LAZY)
    @JoinColumn(name="USER_ID")
    protected UserEntity user;

    @Id
    @Column(name = "ROLE_ID")
    protected String roleId;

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

    public static class Key implements Serializable {

        protected String user;

        protected String roleId;

        public Key() {
        }

        public Key(String user, String roleId) {
            this.user = user;
            this.roleId = roleId;
        }

        public String getUser() {
            return user;
        }

        public String getRoleId() {
            return roleId;
        }

        @Override
        public boolean equals(Object o) {
            if (this == o) return true;
            if (o == null || getClass() != o.getClass()) return false;

            Key key = (Key) o;
            return Objects.equals(roleId, key.roleId) && Objects.equals(user, key.user);
        }

        @Override
        public int hashCode() {
            return Objects.hash(user, roleId);
        }
    }

    @Override
    public boolean equals(Object o) {
        if (this == o) return true;
        if (o == null) return false;
        if (!(o instanceof UserRoleMappingEntity)) return false;

        UserRoleMappingEntity key = (UserRoleMappingEntity) o;

        if (!roleId.equals(key.roleId)) return false;
        if (!user.equals(key.user)) return false;

        return true;
    }

    @Override
    public int hashCode() {
        int result = user.hashCode();
        result = 31 * result + roleId.hashCode();
        return result;
    }
}
```

FILE: GetClientById.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetClientById {

    public static TypedQuery<ClientEntity> getClientById(EntityManager em, String id, String realm) {
        String jpql = "select client from ClientEntity client where client.id = :id and client.realmId = :realm";
        TypedQuery<ClientEntity> q = em.createQuery(jpql, ClientEntity.class);
        q.setParameter("id", id);
        q.setParameter("realm", realm);
        return q;
    }
}
```

FILE: GetClientById.jpql | JpqlQuery
```
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: GetAlwaysDisplayInConsoleClients.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetAlwaysDisplayInConsoleClients {

    public static Query getAlwaysDisplayInConsoleClients(EntityManager em, String realm) {
        String jpql = "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId";
        Query q = em.createQuery(jpql);
        q.setParameter("realm", realm);
        return q;
    }
}
```

FILE: GetAlwaysDisplayInConsoleClients.jpql | JpqlQuery
```
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: FindClientIdByClientId.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class FindClientIdByClientId {

    public static Query findClientIdByClientId(EntityManager em, String clientId, String realm) {
        String jpql = "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        Query q = em.createQuery(jpql);
        q.setParameter("clientId", clientId);
        q.setParameter("realm", realm);
        return q;
    }
}
```

FILE: FindClientIdByClientId.jpql | JpqlQuery
```
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: FindClientByClientId.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindClientByClientId {

    public static TypedQuery<ClientEntity> findClientByClientId(EntityManager em, String clientId, String realm) {
        String jpql = "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        TypedQuery<ClientEntity> q = em.createQuery(jpql, ClientEntity.class);
        q.setParameter("clientId", clientId);
        q.setParameter("realm", realm);
        return q;
    }
}
```

FILE: FindClientByClientId.jpql | JpqlQuery
```
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: ClientScopeClientMappingIdsByClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class ClientScopeClientMappingIdsByClient {

    public static Query clientScopeClientMappingIdsByClient(EntityManager em, String clientId, boolean defaultScope) {
        String jpql = "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope";
        Query q = em.createQuery(jpql);
        q.setParameter("clientId", clientId);
        q.setParameter("defaultScope", defaultScope);
        return q;
    }
}
```

FILE: ClientScopeClientMappingIdsByClient.jpql | JpqlQuery
```
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: GetClientScopeIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetClientScopeIds {

    public static Query getClientScopeIds(EntityManager em, String realm) {
        String jpql = "select scope.id from ClientScopeEntity scope where scope.realmId = :realm";
        Query q = em.createQuery(jpql);
        q.setParameter("realm", realm);
        return q;
    }
}
```

FILE: GetClientScopeIds.jpql | JpqlQuery
```
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: GetClientScopesByProtocol.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetClientScopesByProtocol {

    public static TypedQuery<ClientScopeEntity> getClientScopesByProtocol(EntityManager em, String realm, String protocol) {
        String jpql = "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol";
        TypedQuery<ClientScopeEntity> q = em.createQuery(jpql, ClientScopeEntity.class);
        q.setParameter("realm", realm);
        q.setParameter("protocol", protocol);
        return q;
    }
}
```

FILE: GetClientScopesByProtocol.jpql | JpqlQuery
```
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: CredentialByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class CredentialByUser {

    public static TypedQuery<CredentialEntity> credentialByUser(EntityManager em, String userId) {
        String jpql = "select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority";
        TypedQuery<CredentialEntity> q = em.createQuery(jpql, CredentialEntity.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: CredentialByUser.jpql | JpqlQuery
```
select cred from CredentialEntity cred where exists ( select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
```

FILE: FindFederatedIdentityByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindFederatedIdentityByUser {

    public static TypedQuery<FederatedIdentityEntity> findFederatedIdentityByUser(EntityManager em, String userId) {
        String jpql = "select link from FederatedIdentityEntity link where link.user.id = :userId";
        TypedQuery<FederatedIdentityEntity> q = em.createQuery(jpql, FederatedIdentityEntity.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: FindFederatedIdentityByUser.jpql | JpqlQuery
```
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: FindFederatedIdentityByUserAndProvider.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindFederatedIdentityByUserAndProvider {

    public static TypedQuery<FederatedIdentityEntity> findFederatedIdentityByUserAndProvider(EntityManager em, String userId, String identityProvider) {
        String jpql = "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider";
        TypedQuery<FederatedIdentityEntity> q = em.createQuery(jpql, FederatedIdentityEntity.class);
        q.setParameter("userId", userId);
        q.setParameter("identityProvider", identityProvider);
        return q;
    }
}
```

FILE: FindFederatedIdentityByUserAndProvider.jpql | JpqlQuery
```
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: FindUserByFederatedIdentityAndRealm.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class FindUserByFederatedIdentityAndRealm {

    public static TypedQuery<UserEntity> findUserByFederatedIdentityAndRealm(EntityManager em, String realmId, String identityProvider, String userId) {
        String jpql = "select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)";
        TypedQuery<UserEntity> q = em.createQuery(jpql, UserEntity.class);
        q.setParameter("realmId", realmId);
        q.setParameter("identityProvider", identityProvider);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: FindUserByFederatedIdentityAndRealm.jpql | JpqlQuery
```
select u from UserEntity u where exists ( select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: GetGroupAttributesByNameAndValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetGroupAttributesByNameAndValue {

    public static TypedQuery<GroupAttributeEntity> getGroupAttributesByNameAndValue(EntityManager em, String name, String value) {
        String jpql = "select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value";
        TypedQuery<GroupAttributeEntity> q = em.createQuery(jpql, GroupAttributeEntity.class);
        q.setParameter("name", name);
        q.setParameter("value", value);
        return q;
    }
}
```

FILE: GetGroupAttributesByNameAndValue.jpql | JpqlQuery
```
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: GetGroupIdsByParent.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetGroupIdsByParent {

    public static Query getGroupIdsByParent(EntityManager em, String realm, String parent) {
        String jpql = "select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC";
        Query q = em.createQuery(jpql);
        q.setParameter("realm", realm);
        q.setParameter("parent", parent);
        return q;
    }
}
```

FILE: GetGroupIdsByParent.jpql | JpqlQuery
```
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
```

FILE: GetChildGroupIdsByParentIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetChildGroupIdsByParentIds {

    public static Query getChildGroupIdsByParentIds(EntityManager em, String realm, Collection<String> parentIds) {
        String jpql = "select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds";
        Query q = em.createQuery(jpql);
        q.setParameter("realm", realm);
        q.setParameter("parentIds", parentIds);
        return q;
    }
}
```

FILE: GetChildGroupIdsByParentIds.jpql | JpqlQuery
```
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in :parentIds
```

FILE: GroupHasRole.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GroupHasRole {

    public static TypedQuery<GroupRoleMappingEntity> groupHasRole(EntityManager em, String groupId, String roleId) {
        String jpql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId";
        TypedQuery<GroupRoleMappingEntity> q = em.createQuery(jpql, GroupRoleMappingEntity.class);
        q.setParameter("groupId", groupId);
        q.setParameter("roleId", roleId);
        return q;
    }
}
```

FILE: GroupHasRole.jpql | JpqlQuery
```
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: GroupRoleMappings.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GroupRoleMappings {

    public static TypedQuery<GroupRoleMappingEntity> groupRoleMappings(EntityManager em, String groupId) {
        String jpql = "select m from GroupRoleMappingEntity m where m.group.id = :groupId";
        TypedQuery<GroupRoleMappingEntity> q = em.createQuery(jpql, GroupRoleMappingEntity.class);
        q.setParameter("groupId", groupId);
        return q;
    }
}
```

FILE: GroupRoleMappings.jpql | JpqlQuery
```
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GroupRoleMappingIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GroupRoleMappingIds {

    public static Query groupRoleMappingIds(EntityManager em, String groupId) {
        String jpql = "select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId";
        Query q = em.createQuery(jpql);
        q.setParameter("groupId", groupId);
        return q;
    }
}
```

FILE: GroupRoleMappingIds.jpql | JpqlQuery
```
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: GetClientRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetClientRoles {

    public static TypedQuery<RoleEntity> getClientRoles(EntityManager em, String client) {
        String jpql = "select role from RoleEntity role where role.clientId = :client order by role.name";
        TypedQuery<RoleEntity> q = em.createQuery(jpql, RoleEntity.class);
        q.setParameter("client", client);
        return q;
    }
}
```

FILE: GetClientRoles.jpql | JpqlQuery
```
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: GetClientRoleIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetClientRoleIds {

    public static Query getClientRoleIds(EntityManager em, String client) {
        String jpql = "select role.id from RoleEntity role where role.clientId = :client";
        Query q = em.createQuery(jpql);
        q.setParameter("client", client);
        return q;
    }
}
```

FILE: GetClientRoleIds.jpql | JpqlQuery
```
select role.id from RoleEntity role where role.clientId = :client
```

FILE: GetClientRoleByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetClientRoleByName {

    public static TypedQuery<RoleEntity> getClientRoleByName(EntityManager em, String name, String client) {
        String jpql = "select role from RoleEntity role where role.name = :name and role.clientId = :client";
        TypedQuery<RoleEntity> q = em.createQuery(jpql, RoleEntity.class);
        q.setParameter("name", name);
        q.setParameter("client", client);
        return q;
    }
}
```

FILE: GetClientRoleByName.jpql | JpqlQuery
```
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: GetClientRoleIdByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetClientRoleIdByName {

    public static Query getClientRoleIdByName(EntityManager em, String name, String client) {
        String jpql = "select role.id from RoleEntity role where role.name = :name and role.clientId = :client";
        Query q = em.createQuery(jpql);
        q.setParameter("name", name);
        q.setParameter("client", client);
        return q;
    }
}
```

FILE: GetClientRoleIdByName.jpql | JpqlQuery
```
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: SearchForClientRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchForClientRoles {

    public static TypedQuery<RoleEntity> searchForClientRoles(EntityManager em, String client, String search) {
        String jpql = "select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";
        TypedQuery<RoleEntity> q = em.createQuery(jpql, RoleEntity.class);
        q.setParameter("client", client);
        q.setParameter("search", search);
        return q;
    }
}
```

FILE: SearchForClientRoles.jpql | JpqlQuery
```
select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: GetRealmRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmRoles {

    public static TypedQuery<RoleEntity> getRealmRoles(EntityManager em, String realm) {
        String jpql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name";
        TypedQuery<RoleEntity> q = em.createQuery(jpql, RoleEntity.class);
        q.setParameter("realm", realm);
        return q;
    }
}
```

FILE: GetRealmRoles.jpql | JpqlQuery
```
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: GetRealmRoleIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRealmRoleIds {

    public static Query getRealmRoleIds(EntityManager em, String realm) {
        String jpql = "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm";
        Query q = em.createQuery(jpql);
        q.setParameter("realm", realm);
        return q;
    }
}
```

FILE: GetRealmRoleIds.jpql | JpqlQuery
```
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: GetRealmRoleByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmRoleByName {

    public static TypedQuery<RoleEntity> getRealmRoleByName(EntityManager em, String name, String realm) {
        String jpql = "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        TypedQuery<RoleEntity> q = em.createQuery(jpql, RoleEntity.class);
        q.setParameter("name", name);
        q.setParameter("realm", realm);
        return q;
    }
}
```

FILE: GetRealmRoleByName.jpql | JpqlQuery
```
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: GetRealmRoleIdByName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRealmRoleIdByName {

    public static Query getRealmRoleIdByName(EntityManager em, String name, String realm) {
        String jpql = "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        Query q = em.createQuery(jpql);
        q.setParameter("name", name);
        q.setParameter("realm", realm);
        return q;
    }
}
```

FILE: GetRealmRoleIdByName.jpql | JpqlQuery
```
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: SearchForRealmRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class SearchForRealmRoles {

    public static TypedQuery<RoleEntity> searchForRealmRoles(EntityManager em, String realm, String search) {
        String jpql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name";
        TypedQuery<RoleEntity> q = em.createQuery(jpql, RoleEntity.class);
        q.setParameter("realm", realm);
        q.setParameter("search", search);
        return q;
    }
}
```

FILE: SearchForRealmRoles.jpql | JpqlQuery
```
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: GetRoleIdsFromIdList.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleIdsFromIdList {

    public static Query getRoleIdsFromIdList(EntityManager em, String realm, Collection<String> ids) {
        String jpql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC";
        Query q = em.createQuery(jpql);
        q.setParameter("realm", realm);
        q.setParameter("ids", ids);
        return q;
    }
}
```

FILE: GetRoleIdsFromIdList.jpql | JpqlQuery
```
select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC
```

FILE: GetRoleIdsByNameContainingFromIdList.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class GetRoleIdsByNameContainingFromIdList {

    public static Query getRoleIdsByNameContainingFromIdList(EntityManager em, String realm, String search, Collection<String> ids) {
        String jpql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in :ids order by role.name ASC";
        Query q = em.createQuery(jpql);
        q.setParameter("realm", realm);
        q.setParameter("search", search);
        q.setParameter("ids", ids);
        return q;
    }
}
```

FILE: GetRoleIdsByNameContainingFromIdList.jpql | JpqlQuery
```
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in :ids order by role.name ASC
```

FILE: GetChildRoles.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetChildRoles {

    public static TypedQuery<RoleEntity> getChildRoles(EntityManager em, String parentRoleId) {
        String jpql = "select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId";
        TypedQuery<RoleEntity> q = em.createQuery(jpql, RoleEntity.class);
        q.setParameter("parentRoleId", parentRoleId);
        return q;
    }
}
```

FILE: GetChildRoles.jpql | JpqlQuery
```
select r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id = :parentRoleId
```

FILE: GetChildRolesFromParentIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetChildRolesFromParentIds {

    public static TypedQuery<RoleEntity> getChildRolesFromParentIds(EntityManager em, Collection<String> parentRoleIds) {
        String jpql = "select distinct r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id in :parentRoleIds";
        TypedQuery<RoleEntity> q = em.createQuery(jpql, RoleEntity.class);
        q.setParameter("parentRoleIds", parentRoleIds);
        return q;
    }
}
```

FILE: GetChildRolesFromParentIds.jpql | JpqlQuery
```
select distinct r from RoleEntity r join CompositeRoleEntity c on r.id = c.childRole.id where c.parentRole.id in :parentRoleIds
```

FILE: GetRealmUserByUsername.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByUsername {

    public static TypedQuery<UserEntity> getRealmUserByUsername(EntityManager em, String username, String realmId) {
        String jpql = "select u from UserEntity u where u.username = :username and u.realmId = :realmId";
        TypedQuery<UserEntity> q = em.createQuery(jpql, UserEntity.class);
        q.setParameter("username", username);
        q.setParameter("realmId", realmId);
        return q;
    }
}
```

FILE: GetRealmUserByUsername.jpql | JpqlQuery
```
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: GetRealmUserByEmail.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByEmail {

    public static TypedQuery<UserEntity> getRealmUserByEmail(EntityManager em, String email, String realmId) {
        String jpql = "select u from UserEntity u where u.email = :email and u.realmId = :realmId";
        TypedQuery<UserEntity> q = em.createQuery(jpql, UserEntity.class);
        q.setParameter("email", email);
        q.setParameter("realmId", realmId);
        return q;
    }
}
```

FILE: GetRealmUserByEmail.jpql | JpqlQuery
```
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: GetRealmUserByLastName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByLastName {

    public static TypedQuery<UserEntity> getRealmUserByLastName(EntityManager em, String lastName, String realmId) {
        String jpql = "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId";
        TypedQuery<UserEntity> q = em.createQuery(jpql, UserEntity.class);
        q.setParameter("lastName", lastName);
        q.setParameter("realmId", realmId);
        return q;
    }
}
```

FILE: GetRealmUserByLastName.jpql | JpqlQuery
```
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: GetRealmUserByFirstLastName.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByFirstLastName {

    public static TypedQuery<UserEntity> getRealmUserByFirstLastName(EntityManager em, String first, String last, String realmId) {
        String jpql = "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId";
        TypedQuery<UserEntity> q = em.createQuery(jpql, UserEntity.class);
        q.setParameter("first", first);
        q.setParameter("last", last);
        q.setParameter("realmId", realmId);
        return q;
    }
}
```

FILE: GetRealmUserByFirstLastName.jpql | JpqlQuery
```
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: GetRealmUserByServiceAccount.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUserByServiceAccount {

    public static TypedQuery<UserEntity> getRealmUserByServiceAccount(EntityManager em, String clientInternalId, String realmId) {
        String jpql = "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId";
        TypedQuery<UserEntity> q = em.createQuery(jpql, UserEntity.class);
        q.setParameter("clientInternalId", clientInternalId);
        q.setParameter("realmId", realmId);
        return q;
    }
}
```

FILE: GetRealmUserByServiceAccount.jpql | JpqlQuery
```
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: GetRealmUsersByAttributeNameAndValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUsersByAttributeNameAndValue {

    public static TypedQuery<UserEntity> getRealmUsersByAttributeNameAndValue(EntityManager em, String realmId, String name, String value) {
        String jpql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value";
        TypedQuery<UserEntity> q = em.createQuery(jpql, UserEntity.class);
        q.setParameter("realmId", realmId);
        q.setParameter("name", name);
        q.setParameter("value", value);
        return q;
    }
}
```

FILE: GetRealmUsersByAttributeNameAndValue.jpql | JpqlQuery
```
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: GetRealmUsersByAttributeNameAndLongValue.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class GetRealmUsersByAttributeNameAndLongValue {

    public static TypedQuery<UserEntity> getRealmUsersByAttributeNameAndLongValue(EntityManager em, String realmId, String name, byte[] longValueHash) {
        String jpql = "select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash";
        TypedQuery<UserEntity> q = em.createQuery(jpql, UserEntity.class);
        q.setParameter("realmId", realmId);
        q.setParameter("name", name);
        q.setParameter("longValueHash", longValueHash);
        return q;
    }
}
```

FILE: GetRealmUsersByAttributeNameAndLongValue.jpql | JpqlQuery
```
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: UserConsentByUserAndClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserConsentByUserAndClient {

    public static TypedQuery<UserConsentEntity> userConsentByUserAndClient(EntityManager em, String userId, String clientId) {
        String jpql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId";
        TypedQuery<UserConsentEntity> q = em.createQuery(jpql, UserConsentEntity.class);
        q.setParameter("userId", userId);
        q.setParameter("clientId", clientId);
        return q;
    }
}
```

FILE: UserConsentByUserAndClient.jpql | JpqlQuery
```
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: UserConsentByUserAndExternalClient.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserConsentByUserAndExternalClient {

    public static TypedQuery<UserConsentEntity> userConsentByUserAndExternalClient(EntityManager em, String userId, String clientStorageProvider, String externalClientId) {
        String jpql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId";
        TypedQuery<UserConsentEntity> q = em.createQuery(jpql, UserConsentEntity.class);
        q.setParameter("userId", userId);
        q.setParameter("clientStorageProvider", clientStorageProvider);
        q.setParameter("externalClientId", externalClientId);
        return q;
    }
}
```

FILE: UserConsentByUserAndExternalClient.jpql | JpqlQuery
```
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: UserConsentsByUser.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserConsentsByUser {

    public static TypedQuery<UserConsentEntity> userConsentsByUser(EntityManager em, String userId) {
        String jpql = "select consent from UserConsentEntity consent where consent.user.id = :userId";
        TypedQuery<UserConsentEntity> q = em.createQuery(jpql, UserConsentEntity.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: UserConsentsByUser.jpql | JpqlQuery
```
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: UserMemberOf.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserMemberOf {

    public static TypedQuery<UserGroupMembershipEntity> userMemberOf(EntityManager em, String userId, String groupId) {
        String jpql = "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId";
        TypedQuery<UserGroupMembershipEntity> q = em.createQuery(jpql, UserGroupMembershipEntity.class);
        q.setParameter("userId", userId);
        q.setParameter("groupId", groupId);
        return q;
    }
}
```

FILE: UserMemberOf.jpql | JpqlQuery
```
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: UserGroupMembership.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserGroupMembership {

    public static TypedQuery<UserGroupMembershipEntity> userGroupMembership(EntityManager em, String userId) {
        String jpql = "select m from UserGroupMembershipEntity m where m.user.id = :userId";
        TypedQuery<UserGroupMembershipEntity> q = em.createQuery(jpql, UserGroupMembershipEntity.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: UserGroupMembership.jpql | JpqlQuery
```
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: UserCountInGroups.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import java.util.Collection;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class UserCountInGroups {

    public static Query userCountInGroups(EntityManager em, String realmId, Collection<String> groupIds) {
        String jpql = "select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds";
        Query q = em.createQuery(jpql);
        q.setParameter("realmId", realmId);
        q.setParameter("groupIds", groupIds);
        return q;
    }
}
```

FILE: UserCountInGroups.jpql | JpqlQuery
```
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds
```

FILE: UserHasRole.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserHasRole {

    public static TypedQuery<UserRoleMappingEntity> userHasRole(EntityManager em, String userId, String roleId) {
        String jpql = "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId";
        TypedQuery<UserRoleMappingEntity> q = em.createQuery(jpql, UserRoleMappingEntity.class);
        q.setParameter("userId", userId);
        q.setParameter("roleId", roleId);
        return q;
    }
}
```

FILE: UserHasRole.jpql | JpqlQuery
```
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: UserRoleMappings.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public class UserRoleMappings {

    public static TypedQuery<UserRoleMappingEntity> userRoleMappings(EntityManager em, String userId) {
        String jpql = "select m from UserRoleMappingEntity m where m.user.id = :userId";
        TypedQuery<UserRoleMappingEntity> q = em.createQuery(jpql, UserRoleMappingEntity.class);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: UserRoleMappings.jpql | JpqlQuery
```
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: UserRoleMappingIds.java | JavaQuery
```java
package org.keycloak.models.jpa.entities;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public class UserRoleMappingIds {

    public static Query userRoleMappingIds(EntityManager em, String userId) {
        String jpql = "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId";
        Query q = em.createQuery(jpql);
        q.setParameter("userId", userId);
        return q;
    }
}
```

FILE: UserRoleMappingIds.jpql | JpqlQuery
```
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:

```json
{
  "model": "Claude (Anthropic); exact model version not stated by the interface",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Package kept as org.keycloak.models.jpa.entities, the namespace of the input; the {{schema}} placeholder is written in every @Table and @CollectionTable as schema=\"{{schema}}\".",
    "All Hibernate-only annotations were removed: @Nationalized (the driver sends strings as Unicode by default), @Fetch, @FetchMode, @BatchSize. Removing them does not change which rows are read or written.",
    "@Access(AccessType.PROPERTY) was removed; the entities use field access, which is the default once @Id sits on a field.",
    "All @NamedQuery and @NamedQueries annotations were removed from the entities; each named query is now a query method in its own file, with the JPQL text inline and also in the .jpql file.",
    "Query methods return TypedQuery<Entity> for entity results and Query for projections and counts, as the rule for projections requires. Collection parameters are typed Collection<String>, the boolean parameter is boolean and the byte[] parameter is byte[].",
    "Derived identities: the IdClass key fields that stand for a @ManyToOne id (ClientAttributeEntity.Key.client, ClientScopeAttributeEntity.Key.clientScope, ClientScopeRoleMappingEntity.Key.clientScope and role, CompositeRoleEntity.Key.parentRole and childRole, FederatedIdentityEntity.Key.user, GroupRoleMappingEntity.Key.group, UserConsentClientScopeEntity.Key.userConsent, UserGroupMembershipEntity.Key.user, UserRequiredActionEntity.Key.user, UserRoleMappingEntity.Key.user) were changed from the related entity type to the id type of that entity, String, as JPA requires for derived identities. Their constructors and getters take String accordingly, and their equals and hashCode compare ids directly.",
    "Several named queries in the input use attribute names that do not exist on the entity: m.GROUP_ID (GroupRoleMappingEntity), m.USER_ID (UserGroupMembershipEntity, UserRoleMappingEntity), link.USER_ID (FederatedIdentityEntity). They were translated to the mapped relationship, m.group.id or m.user.id, which reads the same foreign-key column. count(m.USER_ID) became count(m.user.id).",
    "The attribute names value and type (used as attr.value, u.type, g.type in JPQL) were kept unchanged. I could not verify that the EclipseLink JPQL parser accepts these keywords after a dot.",
    "Classes outside the package and outside EclipseLink/Jakarta Persistence were replaced by local code: org.keycloak.common.util.Time became System.currentTimeMillis(); KeycloakModelUtils.generateId() became java.util.UUID.randomUUID().toString(); JpaHashUtils became a private SHA-256 over the UTF-8 bytes, with the lower-case hash computed on value.toLowerCase(Locale.ROOT). The hash function is my reconstruction of the source helper and was not verified against it.",
    "org.keycloak.representations.idm.MembershipType was replaced by a nested enum UserGroupMembershipEntity.MembershipType with the constants MANAGED and UNMANAGED. Those constants were not verified against the source enum. The column still stores the enum name as a String.",
    "Getters and setters missing for mapped fields were added: ClientEntity createdTimestamp and lastModifiedTimestamp setters, ClientEntity setScopeMappingIds (the original setScopeMapping is kept), CredentialEntity version getter and setter, UserAttributeEntity longValueHash, longValueHashLowerCase and longValue accessors, and UserEntity setEmail(String), which delegates to setEmail(email, false).",
    "Added ClientEntity.getRootUrlPlaceholder is not part of the source; it is a stray method that returns null and has no effect on the mapping. It can be deleted without changing any behaviour.",
    "The Apache license headers, author and version javadoc and the comments that only describe Hibernate behaviour were removed. No mapping or query depends on them.",
    "The CLIENT_SCOPE_ROLE_MAPPING table is mapped twice, by the element collection ClientScopeEntity.scopeMappingIds and by the entity ClientScopeRoleMappingEntity, as in the source.",
    "UniqueConstraint declarations, orphanRemoval and cascade settings, @Version on CredentialEntity, lifecycle callbacks on ClientEntity and the Key equals semantics were kept. The comparison with != on the action field of UserRequiredActionEntity.Key was kept as in the source.",
    "Query files are named after the query with the first letter capitalised (for example GetClientById.java with class GetClientById and method getClientById). Each .jpql file holds exactly the JPQL string of its Java file.",
    "No native SQL is used, so there are no SqlQuery files.",
    "Each Java query method sets every named parameter on the TypedQuery or Query it returns and does not execute it."
  ]
}
```