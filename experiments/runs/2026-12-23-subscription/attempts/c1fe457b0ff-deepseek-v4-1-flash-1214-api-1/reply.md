FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity client { get; set; } = default!;
    public virtual string name { get; set; } = default!;
    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientAttributeEntity other) return false;
        return string.Equals(client?.id, other.client?.id, StringComparison.Ordinal)
            && string.Equals(name, other.name, StringComparison.Ordinal);
    }

    public override int GetHashCode() => HashCode.Combine(client?.id, name);
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public virtual string id { get; set; } = default!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? clientId { get; set; }
    public virtual bool enabled { get; set; }
    public virtual bool alwaysDisplayInConsole { get; set; }
    public virtual string? secret { get; set; }
    public virtual string? registrationToken { get; set; }
    public virtual string? clientAuthenticatorType { get; set; }
    public virtual int notBefore { get; set; }
    public virtual bool publicClient { get; set; }
    public virtual string? protocol { get; set; }
    public virtual bool frontchannelLogout { get; set; }
    public virtual bool fullScopeAllowed { get; set; }
    public virtual string? realmId { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual ISet<string> webOrigins { get; set; } = new HashSet<string>();
    public virtual ISet<string> redirectUris { get; set; } = new HashSet<string>();
    public virtual ICollection<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();
    public virtual ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual bool surrogateAuthRequired { get; set; }
    public virtual string? rootUrl { get; set; }
    public virtual string? baseUrl { get; set; }
    public virtual string? managementUrl { get; set; }
    public virtual bool bearerOnly { get; set; }
    public virtual bool consentRequired { get; set; }
    public virtual bool standardFlowEnabled { get; set; }
    public virtual bool implicitFlowEnabled { get; set; }
    public virtual bool directAccessGrantsEnabled { get; set; }
    public virtual bool serviceAccountsEnabled { get; set; }
    public virtual int nodeReRegistrationTimeout { get; set; }
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();
}
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity clientScope { get; set; } = default!;
    public virtual string name { get; set; } = default!;
    public virtual string? value { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientScopeAttributeEntity other) return false;
        return string.Equals(clientScope?.id, other.clientScope?.id, StringComparison.Ordinal)
            && string.Equals(name, other.name, StringComparison.Ordinal);
    }

    public override int GetHashCode() => HashCode.Combine(clientScope?.id, name);
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public virtual string clientScopeId { get; set; } = default!;
    public virtual string clientId { get; set; } = default!;
    public virtual bool defaultScope { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientScopeClientMappingEntity other) return false;
        return string.Equals(clientScopeId, other.clientScopeId, StringComparison.Ordinal)
            && string.Equals(clientId, other.clientId, StringComparison.Ordinal);
    }

    public override int GetHashCode() => HashCode.Combine(clientScopeId, clientId);
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public virtual string id { get; set; } = default!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual ICollection<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual string? realmId { get; set; }
    public virtual string? protocol { get; set; }
    public virtual ICollection<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity clientScope { get; set; } = default!;
    public virtual RoleEntity role { get; set; } = default!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not ClientScopeRoleMappingEntity other) return false;
        return string.Equals(clientScope?.id, other.clientScope?.id, StringComparison.Ordinal)
            && string.Equals(role?.id, other.role?.id, StringComparison.Ordinal);
    }

    public override int GetHashCode() => HashCode.Combine(clientScope?.id, role?.id);
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public virtual RoleEntity parentRole { get; set; } = default!;
    public virtual RoleEntity childRole { get; set; } = default!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not CompositeRoleEntity other) return false;
        return string.Equals(parentRole?.id, other.parentRole?.id, StringComparison.Ordinal)
            && string.Equals(childRole?.id, other.childRole?.id, StringComparison.Ordinal);
    }

    public override int GetHashCode() => HashCode.Combine(parentRole?.id, childRole?.id);
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public virtual string id { get; set; } = default!;
    public virtual string? type { get; set; }
    public virtual string? userLabel { get; set; }
    public virtual long? createdDate { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? secretData { get; set; }
    public virtual string? credentialData { get; set; }
    public virtual int priority { get; set; }
    public virtual byte[]? salt { get; set; }
    public virtual int version { get; set; }
}
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class FederatedIdentityEntity
{
    public virtual UserEntity user { get; set; } = default!;
    public virtual string? realmId { get; set; }
    public virtual string identityProvider { get; set; } = default!;
    public virtual string? userId { get; set; }
    public virtual string? userName { get; set; }
    public virtual string? token { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not FederatedIdentityEntity other) return false;
        return string.Equals(user?.id, other.user?.id, StringComparison.Ordinal)
            && string.Equals(identityProvider, other.identityProvider, StringComparison.Ordinal);
    }

    public override int GetHashCode() => HashCode.Combine(user?.id, identityProvider);
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public virtual string id { get; set; } = default!;
    public virtual GroupEntity group { get; set; } = default!;
    public virtual string name { get; set; } = default!;
    public virtual string? value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public virtual string id { get; set; } = default!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string parentId { get; set; } = default!;
    public virtual string? realm { get; set; }
    public virtual int type { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? organizationId { get; set; }
    public virtual ICollection<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity group { get; set; } = default!;
    public virtual string roleId { get; set; } = default!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not GroupRoleMappingEntity other) return false;
        return string.Equals(group?.id, other.group?.id, StringComparison.Ordinal)
            && string.Equals(roleId, other.roleId, StringComparison.Ordinal);
    }

    public override int GetHashCode() => HashCode.Combine(group?.id, roleId);
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public virtual string id { get; set; } = default!;
    public virtual string name { get; set; } = default!;
    public virtual string protocol { get; set; } = default!;
    public virtual string protocolMapper { get; set; } = default!;
    public virtual ClientEntity? client { get; set; }
    public virtual ClientScopeEntity? clientScope { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public virtual string id { get; set; } = default!;
    public virtual RoleEntity role { get; set; } = default!;
    public virtual string name { get; set; } = default!;
    public virtual string? value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public virtual string id { get; set; } = default!;
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? realmId { get; set; }
    public virtual bool clientRole { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientRealmConstraint { get; set; }
    public virtual IList<RoleAttributeEntity> attributes { get; set; } = new List<RoleAttributeEntity>();
}
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public virtual string id { get; set; } = default!;
    public virtual UserEntity user { get; set; } = default!;
    public virtual string name { get; set; } = default!;
    public virtual string? value { get; set; }
    public virtual byte[]? longValueHash { get; set; }
    public virtual byte[]? longValueHashLowerCase { get; set; }
    public virtual string? longValue { get; set; }
}
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentClientScopeEntity
{
    public virtual UserConsentEntity userConsent { get; set; } = default!;
    public virtual string scopeId { get; set; } = default!;
    public virtual string parameter { get; set; } = default!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserConsentClientScopeEntity other) return false;
        return string.Equals(userConsent?.id, other.userConsent?.id, StringComparison.Ordinal)
            && string.Equals(scopeId, other.scopeId, StringComparison.Ordinal)
            && string.Equals(parameter, other.parameter, StringComparison.Ordinal);
    }

    public override int GetHashCode() => HashCode.Combine(userConsent?.id, scopeId, parameter);
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public virtual string id { get; set; } = default!;
    public virtual UserEntity user { get; set; } = default!;
    public virtual string? clientId { get; set; }
    public virtual string? clientStorageProvider { get; set; }
    public virtual string? externalClientId { get; set; }
    public virtual ICollection<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
    public virtual long? createdDate { get; set; }
    public virtual long? lastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public virtual string id { get; set; } = default!;
    public virtual string? username { get; set; }
    public virtual string? firstName { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? lastName { get; set; }
    public virtual string? email { get; set; }
    public virtual bool enabled { get; set; }
    public virtual bool emailVerified { get; set; }
    public virtual string? emailConstraint { get; set; }
    public virtual string? realmId { get; set; }
    public virtual ICollection<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();
    public virtual ICollection<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();
    public virtual ICollection<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();
    public virtual ICollection<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
    public virtual string? federationLink { get; set; }
    public virtual string? serviceAccountClientLink { get; set; }
    public virtual int notBefore { get; set; }
}
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserGroupMembershipEntity
{
    public virtual UserEntity user { get; set; } = default!;
    public virtual string groupId { get; set; } = default!;
    public virtual string membershipType { get; set; } = default!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserGroupMembershipEntity other) return false;
        return string.Equals(user?.id, other.user?.id, StringComparison.Ordinal)
            && string.Equals(groupId, other.groupId, StringComparison.Ordinal);
    }

    public override int GetHashCode() => HashCode.Combine(user?.id, groupId);
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public virtual UserEntity user { get; set; } = default!;
    public virtual string action { get; set; } = default!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserRequiredActionEntity other) return false;
        return string.Equals(user?.id, other.user?.id, StringComparison.Ordinal)
            && string.Equals(action, other.action, StringComparison.Ordinal);
    }

    public override int GetHashCode() => HashCode.Combine(user?.id, action);
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public virtual UserEntity user { get; set; } = default!;
    public virtual string roleId { get; set; } = default!;

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj)) return true;
        if (obj is not UserRoleMappingEntity other) return false;
        return string.Equals(user?.id, other.user?.id, StringComparison.Ordinal)
            && string.Equals(roleId, other.roleId, StringComparison.Ordinal);
    }

    public override int GetHashCode() => HashCode.Combine(user?.id, roleId);
}
```

FILE: Mappings.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" auto-import="true">

  <class name="org.keycloak.models.jpa.entities.ClientEntity" table="{{schema}}.CLIENT">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" length="255" />
    <property name="description" column="DESCRIPTION" type="String" length="255" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    <property name="enabled" column="ENABLED" type="Boolean" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" type="Boolean" />
    <property name="secret" column="SECRET" type="AnsiString" length="255" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="AnsiString" length="255" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="AnsiString" length="255" />
    <property name="notBefore" column="NOT_BEFORE" type="Int32" />
    <property name="publicClient" column="PUBLIC_CLIENT" type="Boolean" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" type="Boolean" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" type="Boolean" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <set name="webOrigins" table="{{schema}}.WEB_ORIGINS" lazy="true">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" length="255" />
    </set>
    <set name="redirectUris" table="{{schema}}.REDIRECT_URIS" lazy="true">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" length="255" />
    </set>
    <bag name="attributes" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="CLIENT_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="CLIENT_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ProtocolMapperEntity" />
    </bag>
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" type="Boolean" />
    <property name="rootUrl" column="ROOT_URL" type="AnsiString" length="255" />
    <property name="baseUrl" column="BASE_URL" type="AnsiString" length="255" />
    <property name="managementUrl" column="MANAGEMENT_URL" type="AnsiString" length="255" />
    <property name="bearerOnly" column="BEARER_ONLY" type="Boolean" />
    <property name="consentRequired" column="CONSENT_REQUIRED" type="Boolean" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" type="Boolean" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" type="Boolean" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" type="Boolean" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" type="Boolean" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" type="Int32" />
    <set name="scopeMappingIds" table="{{schema}}.SCOPE_MAPPING" lazy="true">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="AnsiString" length="36" />
    </set>
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientAttributeEntity" table="{{schema}}.CLIENT_ATTRIBUTES">
    <composite-id>
      <key-many-to-one name="client" class="org.keycloak.models.jpa.entities.ClientEntity" column="CLIENT_ID" />
      <key-property name="name" column="NAME" type="AnsiString" length="255" />
    </composite-id>
    <property name="value" column="VALUE" type="String" length="2147483647" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeEntity" table="{{schema}}.CLIENT_SCOPE">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="description" column="DESCRIPTION" type="String" length="255" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <bag name="protocolMappers" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ProtocolMapperEntity" />
    </bag>
    <bag name="attributes" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="SCOPE_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity" />
    </bag>
    <set name="scopeMappingIds" table="{{schema}}.CLIENT_SCOPE_ROLE_MAPPING" lazy="true">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="AnsiString" length="36" />
    </set>
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeAttributeEntity" table="{{schema}}.CLIENT_SCOPE_ATTRIBUTES">
    <composite-id>
      <key-many-to-one name="clientScope" class="org.keycloak.models.jpa.entities.ClientScopeEntity" column="SCOPE_ID" />
      <key-property name="name" column="NAME" type="AnsiString" length="255" />
    </composite-id>
    <property name="value" column="VALUE" type="AnsiString" length="2048" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeClientMappingEntity" table="{{schema}}.CLIENT_SCOPE_CLIENT">
    <composite-id>
      <key-property name="clientScopeId" column="SCOPE_ID" type="AnsiString" length="255" />
      <key-property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" type="Boolean" />
  </class>

  <class name="org.keycloak.models.jpa.entities.ClientScopeRoleMappingEntity" table="{{schema}}.CLIENT_SCOPE_ROLE_MAPPING">
    <composite-id>
      <key-many-to-one name="clientScope" class="org.keycloak.models.jpa.entities.ClientScopeEntity" column="SCOPE_ID" />
      <key-many-to-one name="role" class="org.keycloak.models.jpa.entities.RoleEntity" column="ROLE_ID" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.CompositeRoleEntity" table="{{schema}}.COMPOSITE_ROLE">
    <composite-id>
      <key-many-to-one name="parentRole" class="org.keycloak.models.jpa.entities.RoleEntity" column="COMPOSITE" />
      <key-many-to-one name="childRole" class="org.keycloak.models.jpa.entities.RoleEntity" column="CHILD_ROLE" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.CredentialEntity" table="{{schema}}.CREDENTIAL">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="type" column="TYPE" type="AnsiString" length="255" />
    <property name="userLabel" column="USER_LABEL" type="AnsiString" length="255" />
    <property name="createdDate" column="CREATED_DATE" type="Int64" />
    <many-to-one name="user" class="org.keycloak.models.jpa.entities.UserEntity" column="USER_ID" />
    <property name="secretData" column="SECRET_DATA" type="AnsiString" length="2147483647" />
    <property name="credentialData" column="CREDENTIAL_DATA" type="AnsiString" length="2147483647" />
    <property name="priority" column="PRIORITY" type="Int32" />
    <property name="salt" column="SALT" type="Binary" length="16" />
    <property name="version" column="VERSION" type="Int32" />
  </class>

  <class name="org.keycloak.models.jpa.entities.FederatedIdentityEntity" table="{{schema}}.FEDERATED_IDENTITY">
    <composite-id>
      <key-many-to-one name="user" class="org.keycloak.models.jpa.entities.UserEntity" column="USER_ID" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="AnsiString" length="255" />
    </composite-id>
    <property name="realmId" column="REALM_ID" type="AnsiString" length="36" />
    <property name="userId" column="FEDERATED_USER_ID" type="AnsiString" length="255" />
    <property name="userName" column="FEDERATED_USERNAME" type="AnsiString" length="255" />
    <property name="token" column="TOKEN" type="AnsiString" length="2147483647" />
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupEntity" table="{{schema}}.KEYCLOAK_GROUP">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" length="255" />
    <property name="description" column="DESCRIPTION" type="String" length="255" />
    <property name="parentId" column="PARENT_GROUP" type="AnsiString" length="36" />
    <property name="realm" column="REALM_ID" type="AnsiString" length="36" />
    <property name="type" column="TYPE" type="Int32" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="organizationId" column="ORG_ID" type="AnsiString" length="255" />
    <bag name="attributes" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="GROUP_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.GroupAttributeEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupAttributeEntity" table="{{schema}}.GROUP_ATTRIBUTE">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="group" class="org.keycloak.models.jpa.entities.GroupEntity" column="GROUP_ID" />
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="value" column="VALUE" type="String" length="255" />
  </class>

  <class name="org.keycloak.models.jpa.entities.GroupRoleMappingEntity" table="{{schema}}.GROUP_ROLE_MAPPING">
    <composite-id>
      <key-many-to-one name="group" class="org.keycloak.models.jpa.entities.GroupEntity" column="GROUP_ID" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" length="36" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.ProtocolMapperEntity" table="{{schema}}.PROTOCOL_MAPPER">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" length="255" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="AnsiString" length="255" />
    <many-to-one name="client" class="org.keycloak.models.jpa.entities.ClientEntity" column="CLIENT_ID" />
    <many-to-one name="clientScope" class="org.keycloak.models.jpa.entities.ClientScopeEntity" column="CLIENT_SCOPE_ID" />
  </class>

  <class name="org.keycloak.models.jpa.entities.RoleEntity" table="{{schema}}.KEYCLOAK_ROLE">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" length="255" />
    <property name="description" column="DESCRIPTION" type="String" length="255" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="255" />
    <property name="clientRole" column="CLIENT_ROLE" type="Boolean" />
    <property name="clientId" column="CLIENT" type="AnsiString" length="36" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="AnsiString" length="255" />
    <bag name="attributes" inverse="true" cascade="delete" lazy="true">
      <key column="ROLE_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.RoleAttributeEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.RoleAttributeEntity" table="{{schema}}.ROLE_ATTRIBUTE">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="role" class="org.keycloak.models.jpa.entities.RoleEntity" column="ROLE_ID" />
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="value" column="VALUE" type="String" length="255" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserEntity" table="{{schema}}.USER_ENTITY">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" type="String" length="255" />
    <property name="firstName" column="FIRST_NAME" type="String" length="255" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="lastName" column="LAST_NAME" type="String" length="255" />
    <property name="email" column="EMAIL" type="AnsiString" length="255" />
    <property name="enabled" column="ENABLED" type="Boolean" />
    <property name="emailVerified" column="EMAIL_VERIFIED" type="Boolean" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="AnsiString" length="255" />
    <property name="realmId" column="REALM_ID" type="AnsiString" length="255" />
    <property name="federationLink" column="FEDERATION_LINK" type="AnsiString" length="255" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="AnsiString" length="255" />
    <property name="notBefore" column="NOT_BEFORE" type="Int32" />
    <bag name="attributes" inverse="true" cascade="delete" lazy="true">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.UserAttributeEntity" />
    </bag>
    <bag name="requiredActions" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.UserRequiredActionEntity" />
    </bag>
    <bag name="credentials" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.CredentialEntity" />
    </bag>
    <bag name="federatedIdentities" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="USER_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.FederatedIdentityEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserAttributeEntity" table="{{schema}}.USER_ATTRIBUTE">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" class="org.keycloak.models.jpa.entities.UserEntity" column="USER_ID" />
    <property name="name" column="NAME" type="AnsiString" length="255" />
    <property name="value" column="VALUE" type="String" length="255" />
    <property name="longValueHash" column="LONG_VALUE_HASH" type="Binary" length="64" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="Binary" length="64" />
    <property name="longValue" column="LONG_VALUE" type="String" length="2147483647" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserConsentEntity" table="{{schema}}.USER_CONSENT">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" class="org.keycloak.models.jpa.entities.UserEntity" column="USER_ID" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" length="255" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="AnsiString" length="36" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="AnsiString" length="255" />
    <property name="createdDate" column="CREATED_DATE" type="Int64" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" type="Int64" />
    <bag name="grantedClientScopes" inverse="true" cascade="delete-orphan" lazy="true">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity" />
    </bag>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserConsentClientScopeEntity" table="{{schema}}.USER_CONSENT_CLIENT_SCOPE">
    <composite-id>
      <key-many-to-one name="userConsent" class="org.keycloak.models.jpa.entities.UserConsentEntity" column="USER_CONSENT_ID" />
      <key-property name="scopeId" column="SCOPE_ID" type="AnsiString" length="36" />
      <key-property name="parameter" column="PARAMETER" type="AnsiString" length="255" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserGroupMembershipEntity" table="{{schema}}.USER_GROUP_MEMBERSHIP">
    <composite-id>
      <key-many-to-one name="user" class="org.keycloak.models.jpa.entities.UserEntity" column="USER_ID" />
      <key-property name="groupId" column="GROUP_ID" type="AnsiString" length="36" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="AnsiString" length="255" />
  </class>

  <class name="org.keycloak.models.jpa.entities.UserRequiredActionEntity" table="{{schema}}.USER_REQUIRED_ACTION">
    <composite-id>
      <key-many-to-one name="user" class="org.keycloak.models.jpa.entities.UserEntity" column="USER_ID" />
      <key-property name="action" column="REQUIRED_ACTION" type="AnsiString" length="255" />
    </composite-id>
  </class>

  <class name="org.keycloak.models.jpa.entities.UserRoleMappingEntity" table="{{schema}}.USER_ROLE_MAPPING">
    <composite-id>
      <key-many-to-one name="user" class="org.keycloak.models.jpa.entities.UserEntity" column="USER_ID" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" length="255" />
    </composite-id>
  </class>

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQuery getClientById(ISession session, string? id, string? realm)
    {
        const string hql = "select client from ClientEntity client where client.id = :id and client.realmId = :realm";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("id", id);
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: getClientById.hql | HqlQuery
```hql
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string? realm)
    {
        const string hql = "select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    public static IQuery findClientIdByClientId(ISession session, string? clientId, string? realm)
    {
        const string hql = "select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("clientId", clientId);
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static IQuery findClientByClientId(ISession session, string? clientId, string? realm)
    {
        const string hql = "select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("clientId", clientId);
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: findClientByClientId.hql | HqlQuery
```hql
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string? clientId, bool defaultScope)
    {
        const string hql = "select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("clientId", clientId);
        query.SetParameter("defaultScope", defaultScope);
        return query;
    }
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```hql
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static IQuery getClientScopeIds(ISession session, string? realm)
    {
        const string hql = "select scope.id from ClientScopeEntity scope where scope.realmId = :realm";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: getClientScopeIds.hql | HqlQuery
```hql
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static IQuery getClientScopesByProtocol(ISession session, string? realm, string? protocol)
    {
        const string hql = "select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("realm", realm);
        query.SetParameter("protocol", protocol);
        return query;
    }
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```hql
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    public static IQuery credentialByUser(ISession session, string? userId)
    {
        const string hql = "select cred from CredentialEntity cred where cred.user.id = :userId order by cred.priority";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("userId", userId);
        return query;
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```hql
select cred from CredentialEntity cred where cred.user.id = :userId order by cred.priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string? userId)
    {
        const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("userId", userId);
        return query;
    }
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string? userId, string? identityProvider)
    {
        const string hql = "select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("userId", userId);
        query.SetParameter("identityProvider", identityProvider);
        return query;
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string? realmId, string? identityProvider, string? userId)
    {
        const string hql = "select u from UserEntity u where exists (select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("realmId", realmId);
        query.SetParameter("identityProvider", identityProvider);
        query.SetParameter("userId", userId);
        return query;
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```hql
select u from UserEntity u where exists (select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static IQuery getGroupAttributesByNameAndValue(ISession session, string? name, string? value)
    {
        const string hql = "select attr from GroupAttributeEntity attr where attr.name = :name and attr.`value` = :value";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("name", name);
        query.SetParameter("value", value);
        return query;
    }
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```hql
select attr from GroupAttributeEntity attr where attr.name = :name and attr.`value` = :value
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static IQuery getGroupIdsByParent(ISession session, string? realm, string? parent)
    {
        const string hql = "select u.id from GroupEntity u where u.realm = :realm and u.`type` = 0 and u.parentId = :parent order by u.name ASC";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("realm", realm);
        query.SetParameter("parent", parent);
        return query;
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```hql
select u.id from GroupEntity u where u.realm = :realm and u.`type` = 0 and u.parentId = :parent order by u.name ASC
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string? realm, IEnumerable<string> parentIds)
    {
        const string hql = "select g.id from GroupEntity g where g.realm = :realm and g.`type` = 0 and g.parentId in :parentIds";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("realm", realm);
        query.SetParameterList("parentIds", parentIds);
        return query;
    }
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```hql
select g.id from GroupEntity g where g.realm = :realm and g.`type` = 0 and g.parentId in :parentIds
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    public static IQuery groupHasRole(ISession session, string? groupId, string? roleId)
    {
        const string hql = "select m from GroupRoleMappingEntity m where m.`group`.id = :groupId and m.roleId = :roleId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("groupId", groupId);
        query.SetParameter("roleId", roleId);
        return query;
    }
}
```

FILE: groupHasRole.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.`group`.id = :groupId and m.roleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string? groupId)
    {
        const string hql = "select m from GroupRoleMappingEntity m where m.`group`.id = :groupId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("groupId", groupId);
        return query;
    }
}
```

FILE: groupRoleMappings.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.`group`.id = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string? groupId)
    {
        const string hql = "select m.roleId from GroupRoleMappingEntity m where m.`group`.id = :groupId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("groupId", groupId);
        return query;
    }
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from GroupRoleMappingEntity m where m.`group`.id = :groupId
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    public static IQuery getClientRoles(ISession session, string? client)
    {
        const string hql = "select role from RoleEntity role where role.clientId = :client order by role.name";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("client", client);
        return query;
    }
}
```

FILE: getClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static IQuery getClientRoleIds(ISession session, string? client)
    {
        const string hql = "select role.id from RoleEntity role where role.clientId = :client";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("client", client);
        return query;
    }
}
```

FILE: getClientRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientId = :client
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static IQuery getClientRoleByName(ISession session, string? name, string? client)
    {
        const string hql = "select role from RoleEntity role where role.name = :name and role.clientId = :client";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("name", name);
        query.SetParameter("client", client);
        return query;
    }
}
```

FILE: getClientRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    public static IQuery getClientRoleIdByName(ISession session, string? name, string? client)
    {
        const string hql = "select role.id from RoleEntity role where role.name = :name and role.clientId = :client";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("name", name);
        query.SetParameter("client", client);
        return query;
    }
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    public static IQuery searchForClientRoles(ISession session, string? client, string? search)
    {
        const string hql = "select role from RoleEntity role where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search) order by role.name";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("client", client);
        query.SetParameter("search", search);
        return query;
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search) order by role.name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string? realm)
    {
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: getRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static IQuery getRealmRoleIds(ISession session, string? realm)
    {
        const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    public static IQuery getRealmRoleByName(ISession session, string? name, string? realm)
    {
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("name", name);
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static IQuery getRealmRoleIdByName(ISession session, string? name, string? realm)
    {
        const string hql = "select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("name", name);
        query.SetParameter("realm", realm);
        return query;
    }
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    public static IQuery searchForRealmRoles(ISession session, string? realm, string? search)
    {
        const string hql = "select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search) order by role.name";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("realm", realm);
        query.SetParameter("search", search);
        return query;
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search) order by role.name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string? realm, IEnumerable<string> ids)
    {
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("realm", realm);
        query.SetParameterList("ids", ids);
        return query;
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and role.id in :ids order by role.name ASC
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string? realm, string? search, IEnumerable<string> ids)
    {
        const string hql = "select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat(concat('%', coalesce(:search, '')), '%')) and role.id in :ids order by role.name ASC";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("realm", realm);
        query.SetParameter("search", search);
        query.SetParameterList("ids", ids);
        return query;
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat(concat('%', coalesce(:search, '')), '%')) and role.id in :ids order by role.name ASC
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    public static IQuery getChildRoles(ISession session, string? parentRoleId)
    {
        const string hql = "select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("parentRoleId", parentRoleId);
        return query;
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```hql
select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
    {
        const string hql = "select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in :parentRoleIds";
        IQuery query = session.CreateQuery(hql);
        query.SetParameterList("parentRoleIds", parentRoleIds);
        return query;
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```hql
select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in :parentRoleIds
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static IQuery getRealmUserByUsername(ISession session, string? username, string? realmId)
    {
        const string hql = "select u from UserEntity u where u.username = :username and u.realmId = :realmId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("username", username);
        query.SetParameter("realmId", realmId);
        return query;
    }
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```hql
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static IQuery getRealmUserByEmail(ISession session, string? email, string? realmId)
    {
        const string hql = "select u from UserEntity u where u.email = :email and u.realmId = :realmId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("email", email);
        query.SetParameter("realmId", realmId);
        return query;
    }
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```hql
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static IQuery getRealmUserByLastName(ISession session, string? lastName, string? realmId)
    {
        const string hql = "select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("lastName", lastName);
        query.SetParameter("realmId", realmId);
        return query;
    }
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static IQuery getRealmUserByFirstLastName(ISession session, string? first, string? last, string? realmId)
    {
        const string hql = "select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("first", first);
        query.SetParameter("last", last);
        query.SetParameter("realmId", realmId);
        return query;
    }
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static IQuery getRealmUserByServiceAccount(ISession session, string? clientInternalId, string? realmId)
    {
        const string hql = "select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("clientInternalId", clientInternalId);
        query.SetParameter("realmId", realmId);
        return query;
    }
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```hql
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string? realmId, string? name, string? value)
    {
        const string hql = "select distinct u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.`value` = :value";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("realmId", realmId);
        query.SetParameter("name", name);
        query.SetParameter("value", value);
        return query;
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```hql
select distinct u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.`value` = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string? realmId, string? name, byte[]? longValueHash)
    {
        const string hql = "select distinct u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("realmId", realmId);
        query.SetParameter("name", name);
        query.SetParameter("longValueHash", longValueHash);
        return query;
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```hql
select distinct u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static IQuery userConsentByUserAndClient(ISession session, string? userId, string? clientId)
    {
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("userId", userId);
        query.SetParameter("clientId", clientId);
        return query;
    }
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    public static IQuery userConsentByUserAndExternalClient(ISession session, string? userId, string? clientStorageProvider, string? externalClientId)
    {
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("userId", userId);
        query.SetParameter("clientStorageProvider", clientStorageProvider);
        query.SetParameter("externalClientId", externalClientId);
        return query;
    }
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static IQuery userConsentsByUser(ISession session, string? userId)
    {
        const string hql = "select consent from UserConsentEntity consent where consent.user.id = :userId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("userId", userId);
        return query;
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static IQuery userMemberOf(ISession session, string? userId, string? groupId)
    {
        const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("userId", userId);
        query.SetParameter("groupId", groupId);
        return query;
    }
}
```

FILE: userMemberOf.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string? userId)
    {
        const string hql = "select m from UserGroupMembershipEntity m where m.user.id = :userId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("userId", userId);
        return query;
    }
}
```

FILE: userGroupMembership.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string? realmId, IEnumerable<string> groupIds)
    {
        const string hql = "select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("realmId", realmId);
        query.SetParameterList("groupIds", groupIds);
        return query;
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```hql
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in :groupIds
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string? userId, string? roleId)
    {
        const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("userId", userId);
        query.SetParameter("roleId", roleId);
        return query;
    }
}
```

FILE: userHasRole.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string? userId)
    {
        const string hql = "select m from UserRoleMappingEntity m where m.user.id = :userId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("userId", userId);
        return query;
    }
}
```

FILE: userRoleMappings.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string? userId)
    {
        const string hql = "select m.roleId from UserRoleMappingEntity m where m.user.id = :userId";
        IQuery query = session.CreateQuery(hql);
        query.SetParameter("userId", userId);
        return query;
    }
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:

```json
{
  "model": "OpenAI ChatGPT (GPT-5)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "The input namespace org.keycloak.models.jpa.entities is preserved for all C# entities and query classes.",
    "Mapped property names are the Java persistent field names, preserving lower-camel spelling.",
    "JPA composite identifiers are mapped with NHibernate composite-id, key-property and key-many-to-one; each entity carrying a composite-id overrides Equals and GetHashCode as NHibernate requires.",
    "Hibernate @Nationalized String properties are mapped as NHibernate String (nvarchar), non-nationalized strings as AnsiString (varchar), and maximum-length character columns with length 2147483647.",
    "Nullable reference annotations are used for nullable database columns and query parameters; string? is used for string query parameters so null can be supplied without nullable warnings.",
    "The two user-attribute collection joins use select distinct to match Hibernate ORM 7's deduplication of entity query results.",
    "Named queries are exposed as NHibernate HQL IQuery factory methods, with collection parameters bound through SetParameterList.",
    "Reserved-word HQL property names group, type and value are backtick-quoted, and concat is nested in two-argument form with null handled through coalesce to preserve the source query's null behavior.",
    "NHibernate @Version optimistic-locking behavior is not needed by the row-returning queries, so CredentialEntity.version is mapped as an ordinary Int32 property.",
    "No tool, repository, file, memory, saved user fact, custom instruction or other outside context was used."
  ]
}
```