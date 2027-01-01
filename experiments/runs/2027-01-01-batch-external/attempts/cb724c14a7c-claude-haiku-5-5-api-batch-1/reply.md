FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientAttributeEntity
{
    public virtual ClientEntity? client { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }

    public override bool Equals(object? obj) =>
        obj is ClientAttributeEntity other && client?.id == other.client?.id && name == other.name;

    public override int GetHashCode() => HashCode.Combine(client?.id, name);
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public const int ID_MAX_LENGTH = 36;

    public virtual string? id { get; set; }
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
    public virtual IList<ClientAttributeEntity> attributes { get; set; } = new List<ClientAttributeEntity>();
    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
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
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }

    public override bool Equals(object? obj) =>
        obj is ClientScopeAttributeEntity other && clientScope?.id == other.clientScope?.id && name == other.name;

    public override int GetHashCode() => HashCode.Combine(clientScope?.id, name);
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeClientMappingEntity
{
    public virtual string? clientScopeId { get; set; }
    public virtual string? clientId { get; set; }
    public virtual bool defaultScope { get; set; }

    public override bool Equals(object? obj) =>
        obj is ClientScopeClientMappingEntity other && clientScopeId == other.clientScopeId && clientId == other.clientId;

    public override int GetHashCode() => HashCode.Combine(clientScopeId, clientId);
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; } = new List<ProtocolMapperEntity>();
    public virtual string? realmId { get; set; }
    public virtual string? protocol { get; set; }
    public virtual IList<ClientScopeAttributeEntity> attributes { get; set; } = new List<ClientScopeAttributeEntity>();
    public virtual ISet<string> scopeMappingIds { get; set; } = new HashSet<string>();
}
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual RoleEntity? role { get; set; }

    public override bool Equals(object? obj) =>
        obj is ClientScopeRoleMappingEntity other && clientScope?.id == other.clientScope?.id && role?.id == other.role?.id;

    public override int GetHashCode() => HashCode.Combine(clientScope?.id, role?.id);
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CompositeRoleEntity
{
    public virtual RoleEntity? parentRole { get; set; }
    public virtual RoleEntity? childRole { get; set; }

    public override bool Equals(object? obj) =>
        obj is CompositeRoleEntity other && parentRole?.id == other.parentRole?.id && childRole?.id == other.childRole?.id;

    public override int GetHashCode() => HashCode.Combine(parentRole?.id, childRole?.id);
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public virtual string? id { get; set; }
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
    public virtual UserEntity? user { get; set; }
    public virtual string? realmId { get; set; }
    public virtual string? identityProvider { get; set; }
    public virtual string? userId { get; set; }
    public virtual string? userName { get; set; }
    public virtual string? token { get; set; }

    public override bool Equals(object? obj) =>
        obj is FederatedIdentityEntity other && user?.id == other.user?.id && identityProvider == other.identityProvider;

    public override int GetHashCode() => HashCode.Combine(user?.id, identityProvider);
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public virtual string? id { get; set; }
    public virtual GroupEntity? group { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public static string TOP_PARENT_ID = " ";

    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? parentId { get; set; }
    public virtual string? realm { get; set; }
    public virtual int type { get; set; }
    public virtual long? createdTimestamp { get; set; }
    public virtual long? lastModifiedTimestamp { get; set; }
    public virtual string? organizationId { get; set; }
    public virtual IList<GroupAttributeEntity> attributes { get; set; } = new List<GroupAttributeEntity>();
}
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity? group { get; set; }
    public virtual string? roleId { get; set; }

    public override bool Equals(object? obj) =>
        obj is GroupRoleMappingEntity other && group?.id == other.group?.id && roleId == other.roleId;

    public override int GetHashCode() => HashCode.Combine(group?.id, roleId);
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? protocol { get; set; }
    public virtual string? protocolMapper { get; set; }
    public virtual ClientEntity? client { get; set; }
    public virtual ClientScopeEntity? clientScope { get; set; }
}
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public virtual string? id { get; set; }
    public virtual RoleEntity? role { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public virtual string? id { get; set; }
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
    public virtual string? id { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? name { get; set; }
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
    public static string NOT_AVAILABLE_PARAM = "#N A#";

    public virtual UserConsentEntity? userConsent { get; set; }
    public virtual string? scopeId { get; set; }
    public virtual string? parameter { get; set; }

    public override bool Equals(object? obj) =>
        obj is UserConsentClientScopeEntity other && userConsent?.id == other.userConsent?.id
        && scopeId == other.scopeId && parameter == other.parameter;

    public override int GetHashCode() => HashCode.Combine(userConsent?.id, scopeId, parameter);
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public virtual string? id { get; set; }
    public virtual UserEntity? user { get; set; }
    public virtual string? clientId { get; set; }
    public virtual string? clientStorageProvider { get; set; }
    public virtual string? externalClientId { get; set; }
    public virtual IList<UserConsentClientScopeEntity> grantedClientScopes { get; set; } = new List<UserConsentClientScopeEntity>();
    public virtual long? createdDate { get; set; }
    public virtual long? lastUpdatedDate { get; set; }
}
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public virtual string? id { get; set; }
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
    public virtual IList<UserAttributeEntity> attributes { get; set; } = new List<UserAttributeEntity>();
    public virtual IList<UserRequiredActionEntity> requiredActions { get; set; } = new List<UserRequiredActionEntity>();
    public virtual IList<CredentialEntity> credentials { get; set; } = new List<CredentialEntity>();
    public virtual IList<FederatedIdentityEntity> federatedIdentities { get; set; } = new List<FederatedIdentityEntity>();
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
    public virtual UserEntity? user { get; set; }
    public virtual string? groupId { get; set; }
    public virtual string? membershipType { get; set; }

    public override bool Equals(object? obj) =>
        obj is UserGroupMembershipEntity other && user?.id == other.user?.id && groupId == other.groupId;

    public override int GetHashCode() => HashCode.Combine(user?.id, groupId);
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRequiredActionEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? action { get; set; }

    public override bool Equals(object? obj) =>
        obj is UserRequiredActionEntity other && user?.id == other.user?.id && action == other.action;

    public override int GetHashCode() => HashCode.Combine(user?.id, action);
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserRoleMappingEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? roleId { get; set; }

    public override bool Equals(object? obj) =>
        obj is UserRoleMappingEntity other && user?.id == other.user?.id && roleId == other.roleId;

    public override int GetHashCode() => HashCode.Combine(user?.id, roleId);
}
```

FILE: KeycloakEntities.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8"?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities" default-lazy="true" auto-import="true">

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="client" class="ClientEntity" column="CLIENT_ID" />
      <key-property name="name" type="string" column="NAME" />
    </composite-id>
    <property name="value" type="string" column="VALUE" />
  </class>

  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" type="string" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" type="string" column="NAME" />
    <property name="description" type="string" column="DESCRIPTION" />
    <property name="clientId" type="string" column="CLIENT_ID" />
    <property name="enabled" type="boolean" column="ENABLED" />
    <property name="alwaysDisplayInConsole" type="boolean" column="ALWAYS_DISPLAY_IN_CONSOLE" />
    <property name="secret" type="string" column="SECRET" />
    <property name="registrationToken" type="string" column="REGISTRATION_TOKEN" />
    <property name="clientAuthenticatorType" type="string" column="CLIENT_AUTHENTICATOR_TYPE" />
    <property name="notBefore" type="int" column="NOT_BEFORE" />
    <property name="publicClient" type="boolean" column="PUBLIC_CLIENT" />
    <property name="protocol" type="string" column="PROTOCOL" />
    <property name="frontchannelLogout" type="boolean" column="FRONTCHANNEL_LOGOUT" />
    <property name="fullScopeAllowed" type="boolean" column="FULL_SCOPE_ALLOWED" />
    <property name="realmId" type="string" column="REALM_ID" />
    <property name="createdTimestamp" type="long" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" type="long" column="LAST_MODIFIED_TIMESTAMP" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element type="string" column="VALUE" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element type="string" column="VALUE" />
    </set>
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="surrogateAuthRequired" type="boolean" column="SURROGATE_AUTH_REQUIRED" />
    <property name="rootUrl" type="string" column="ROOT_URL" />
    <property name="baseUrl" type="string" column="BASE_URL" />
    <property name="managementUrl" type="string" column="MANAGEMENT_URL" />
    <property name="bearerOnly" type="boolean" column="BEARER_ONLY" />
    <property name="consentRequired" type="boolean" column="CONSENT_REQUIRED" />
    <property name="standardFlowEnabled" type="boolean" column="STANDARD_FLOW_ENABLED" />
    <property name="implicitFlowEnabled" type="boolean" column="IMPLICIT_FLOW_ENABLED" />
    <property name="directAccessGrantsEnabled" type="boolean" column="DIRECT_ACCESS_GRANTS_ENABLED" />
    <property name="serviceAccountsEnabled" type="boolean" column="SERVICE_ACCOUNTS_ENABLED" />
    <property name="nodeReRegistrationTimeout" type="int" column="NODE_REREG_TIMEOUT" />
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}">
      <key column="CLIENT_ID" />
      <element type="string" column="ROLE_ID" />
    </set>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" />
      <key-property name="name" type="string" column="NAME" />
    </composite-id>
    <property name="value" type="string" column="VALUE" length="2048" />
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id mapped="true">
      <key-property name="clientScopeId" type="string" column="SCOPE_ID" />
      <key-property name="clientId" type="string" column="CLIENT_ID" />
    </composite-id>
    <property name="defaultScope" type="boolean" column="DEFAULT_SCOPE" />
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" type="string" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" type="string" column="NAME" />
    <property name="description" type="string" column="DESCRIPTION" />
    <bag name="protocolMappers" inverse="true" cascade="delete,delete-orphan">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <property name="realmId" type="string" column="REALM_ID" />
    <property name="protocol" type="string" column="PROTOCOL" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="SCOPE_ID" />
      <one-to-many class="ClientScopeAttributeEntity" />
    </bag>
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
      <key column="SCOPE_ID" />
      <element type="string" column="ROLE_ID" />
    </set>
  </class>

  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" />
      <key-many-to-one name="role" class="RoleEntity" column="ROLE_ID" />
    </composite-id>
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="parentRole" class="RoleEntity" column="COMPOSITE" />
      <key-many-to-one name="childRole" class="RoleEntity" column="CHILD_ROLE" />
    </composite-id>
  </class>

  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" type="string" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <version name="version" type="int" column="VERSION" />
    <property name="type" type="string" column="TYPE" />
    <property name="userLabel" type="string" column="USER_LABEL" />
    <property name="createdDate" type="long" column="CREATED_DATE" />
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
    <property name="secretData" type="string" column="SECRET_DATA" />
    <property name="credentialData" type="string" column="CREDENTIAL_DATA" />
    <property name="priority" type="int" column="PRIORITY" />
    <property name="salt" type="binary" column="SALT" />
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="identityProvider" type="string" column="IDENTITY_PROVIDER" />
    </composite-id>
    <property name="realmId" type="string" column="REALM_ID" />
    <property name="userId" type="string" column="FEDERATED_USER_ID" />
    <property name="userName" type="string" column="FEDERATED_USERNAME" />
    <property name="token" type="string" column="TOKEN" />
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" type="string" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="group" class="GroupEntity" column="GROUP_ID" lazy="proxy" />
    <property name="name" type="string" column="NAME" />
    <property name="value" type="string" column="VALUE" />
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" type="string" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" type="string" column="NAME" />
    <property name="description" type="string" column="DESCRIPTION" />
    <property name="parentId" type="string" column="PARENT_GROUP" />
    <property name="realm" type="string" column="REALM_ID" />
    <property name="type" type="int" column="TYPE" />
    <property name="createdTimestamp" type="long" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" type="long" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="organizationId" type="string" column="ORG_ID" />
    <bag name="attributes" inverse="true" cascade="delete,delete-orphan">
      <key column="GROUP_ID" />
      <one-to-many class="GroupAttributeEntity" />
    </bag>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="group" class="GroupEntity" column="GROUP_ID" />
      <key-property name="roleId" type="string" column="ROLE_ID" />
    </composite-id>
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" type="string" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" type="string" column="NAME" />
    <property name="protocol" type="string" column="PROTOCOL" />
    <property name="protocolMapper" type="string" column="PROTOCOL_MAPPER_NAME" />
    <many-to-one name="client" class="ClientEntity" column="CLIENT_ID" lazy="proxy" />
    <many-to-one name="clientScope" class="ClientScopeEntity" column="CLIENT_SCOPE_ID" lazy="proxy" />
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" type="string" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="role" class="RoleEntity" column="ROLE_ID" lazy="proxy" />
    <property name="name" type="string" column="NAME" />
    <property name="value" type="string" column="VALUE" />
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" type="string" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" type="string" column="NAME" />
    <property name="description" type="string" column="DESCRIPTION" />
    <property name="realmId" type="string" column="REALM_ID" />
    <property name="clientRole" type="boolean" column="CLIENT_ROLE" />
    <property name="clientId" type="string" column="CLIENT" />
    <property name="clientRealmConstraint" type="string" column="CLIENT_REALM_CONSTRAINT" length="36" />
    <bag name="attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="ROLE_ID" />
      <one-to-many class="RoleAttributeEntity" />
    </bag>
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" type="string" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
    <property name="name" type="string" column="NAME" />
    <property name="value" type="string" column="VALUE" />
    <property name="longValueHash" type="binary" column="LONG_VALUE_HASH" />
    <property name="longValueHashLowerCase" type="binary" column="LONG_VALUE_HASH_LOWER_CASE" />
    <property name="longValue" type="string" column="LONG_VALUE" />
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="userConsent" class="UserConsentEntity" column="USER_CONSENT_ID" />
      <key-property name="scopeId" type="string" column="SCOPE_ID" />
      <key-property name="parameter" type="string" column="PARAMETER" />
    </composite-id>
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" type="string" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <many-to-one name="user" class="UserEntity" column="USER_ID" lazy="proxy" />
    <property name="clientId" type="string" column="CLIENT_ID" />
    <property name="clientStorageProvider" type="string" column="CLIENT_STORAGE_PROVIDER" />
    <property name="externalClientId" type="string" column="EXTERNAL_CLIENT_ID" />
    <bag name="grantedClientScopes" inverse="true" cascade="delete,delete-orphan">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="UserConsentClientScopeEntity" />
    </bag>
    <property name="createdDate" type="long" column="CREATED_DATE" />
    <property name="lastUpdatedDate" type="long" column="LAST_UPDATED_DATE" />
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" type="string" column="ID" length="36">
      <generator class="assigned" />
    </id>
    <property name="username" type="string" column="USERNAME" />
    <property name="firstName" type="string" column="FIRST_NAME" />
    <property name="createdTimestamp" type="long" column="CREATED_TIMESTAMP" />
    <property name="lastModifiedTimestamp" type="long" column="LAST_MODIFIED_TIMESTAMP" />
    <property name="lastName" type="string" column="LAST_NAME" />
    <property name="email" type="string" column="EMAIL" />
    <property name="enabled" type="boolean" column="ENABLED" />
    <property name="emailVerified" type="boolean" column="EMAIL_VERIFIED" />
    <property name="emailConstraint" type="string" column="EMAIL_CONSTRAINT" />
    <property name="realmId" type="string" column="REALM_ID" />
    <bag name="attributes" inverse="true" cascade="delete" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserAttributeEntity" />
    </bag>
    <bag name="requiredActions" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserRequiredActionEntity" />
    </bag>
    <bag name="credentials" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="CredentialEntity" />
    </bag>
    <bag name="federatedIdentities" inverse="true" cascade="delete,delete-orphan" fetch="select" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="FederatedIdentityEntity" />
    </bag>
    <property name="federationLink" type="string" column="FEDERATION_LINK" />
    <property name="serviceAccountClientLink" type="string" column="SERVICE_ACCOUNT_CLIENT_LINK" />
    <property name="notBefore" type="int" column="NOT_BEFORE" />
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="groupId" type="string" column="GROUP_ID" />
    </composite-id>
    <property name="membershipType" type="string" column="MEMBERSHIP_TYPE" />
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="action" type="string" column="REQUIRED_ACTION" />
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id mapped="true">
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="roleId" type="string" column="ROLE_ID" />
    </composite-id>
  </class>

</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientByIdQuery
{
    public static IQuery getClientById(ISession session, string id, string realm)
    {
        var assembly = typeof(getClientByIdQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getClientById.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("id", id)
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientById.hql | HqlQuery
```hql
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string realm)
    {
        var assembly = typeof(getAlwaysDisplayInConsoleClientsQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getAlwaysDisplayInConsoleClients.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("realm", realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findClientIdByClientIdQuery
{
    public static IQuery findClientIdByClientId(ISession session, string clientId, string realm)
    {
        var assembly = typeof(findClientIdByClientIdQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("findClientIdByClientId.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```hql
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findClientByClientIdQuery
{
    public static IQuery findClientByClientId(ISession session, string clientId, string realm)
    {
        var assembly = typeof(findClientByClientIdQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("findClientByClientId.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientByClientId.hql | HqlQuery
```hql
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
    {
        var assembly = typeof(clientScopeClientMappingIdsByClientQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("clientScopeClientMappingIdsByClient.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("clientId", clientId)
            .SetParameter("defaultScope", defaultScope);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```hql
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopeIdsQuery
{
    public static IQuery getClientScopeIds(ISession session, string realm)
    {
        var assembly = typeof(getClientScopeIdsQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getClientScopeIds.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientScopeIds.hql | HqlQuery
```hql
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientScopesByProtocolQuery
{
    public static IQuery getClientScopesByProtocol(ISession session, string realm, string protocol)
    {
        var assembly = typeof(getClientScopesByProtocolQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getClientScopesByProtocol.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
    }
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```hql
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class credentialByUserQuery
{
    public static IQuery credentialByUser(ISession session, string userId)
    {
        var assembly = typeof(credentialByUserQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("credentialByUser.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("userId", userId);
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```hql
select cred from CredentialEntity cred where exists (select u from UserEntity u where cred.user = u and u.id = :userId) order by cred.priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string userId)
    {
        var assembly = typeof(findFederatedIdentityByUserQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("findFederatedIdentityByUser.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("userId", userId);
    }
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
    {
        var assembly = typeof(findFederatedIdentityByUserAndProviderQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("findFederatedIdentityByUserAndProvider.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```hql
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
    {
        var assembly = typeof(findUserByFederatedIdentityAndRealmQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("findUserByFederatedIdentityAndRealm.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```hql
select u from UserEntity u where exists (select link from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupAttributesByNameAndValueQuery
{
    public static IQuery getGroupAttributesByNameAndValue(ISession session, string name, string value)
    {
        var assembly = typeof(getGroupAttributesByNameAndValueQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getGroupAttributesByNameAndValue.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```hql
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getGroupIdsByParentQuery
{
    public static IQuery getGroupIdsByParent(ISession session, string realm, string parent)
    {
        var assembly = typeof(getGroupIdsByParentQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getGroupIdsByParent.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```hql
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildGroupIdsByParentIdsQuery
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
    {
        var assembly = typeof(getChildGroupIdsByParentIdsQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getChildGroupIdsByParentIds.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("realm", realm)
            .SetParameterList("parentIds", parentIds);
    }
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```hql
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupHasRoleQuery
{
    public static IQuery groupHasRole(ISession session, string groupId, string roleId)
    {
        var assembly = typeof(groupHasRoleQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("groupHasRole.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: groupHasRole.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string groupId)
    {
        var assembly = typeof(groupRoleMappingsQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("groupRoleMappings.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappings.hql | HqlQuery
```hql
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class groupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string groupId)
    {
        var assembly = typeof(groupRoleMappingIdsQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("groupRoleMappingIds.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```hql
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRolesQuery
{
    public static IQuery getClientRoles(ISession session, string client)
    {
        var assembly = typeof(getClientRolesQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getClientRoles.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdsQuery
{
    public static IQuery getClientRoleIds(ISession session, string client)
    {
        var assembly = typeof(getClientRoleIdsQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getClientRoleIds.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientId = :client
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleByNameQuery
{
    public static IQuery getClientRoleByName(ISession session, string name, string client)
    {
        var assembly = typeof(getClientRoleByNameQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getClientRoleByName.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getClientRoleIdByNameQuery
{
    public static IQuery getClientRoleIdByName(ISession session, string name, string client)
    {
        var assembly = typeof(getClientRoleIdByNameQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getClientRoleIdByName.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class searchForClientRolesQuery
{
    public static IQuery searchForClientRoles(ISession session, string client, string search)
    {
        var assembly = typeof(searchForClientRolesQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("searchForClientRoles.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("client", client)
            .SetParameter("search", search);
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string realm)
    {
        var assembly = typeof(getRealmRolesQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getRealmRoles.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdsQuery
{
    public static IQuery getRealmRoleIds(ISession session, string realm)
    {
        var assembly = typeof(getRealmRoleIdsQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getRealmRoleIds.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleByNameQuery
{
    public static IQuery getRealmRoleByName(ISession session, string name, string realm)
    {
        var assembly = typeof(getRealmRoleByNameQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getRealmRoleByName.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmRoleIdByNameQuery
{
    public static IQuery getRealmRoleIdByName(ISession session, string name, string realm)
    {
        var assembly = typeof(getRealmRoleIdByNameQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getRealmRoleIdByName.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class searchForRealmRolesQuery
{
    public static IQuery searchForRealmRoles(ISession session, string realm, string search)
    {
        var assembly = typeof(searchForRealmRolesQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("searchForRealmRoles.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("realm", realm)
            .SetParameter("search", search);
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```hql
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
    {
        var assembly = typeof(getRoleIdsFromIdListQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getRoleIdsFromIdList.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("realm", realm)
            .SetParameterList("ids", ids);
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
    {
        var assembly = typeof(getRoleIdsByNameContainingFromIdListQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getRoleIdsByNameContainingFromIdList.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("realm", realm)
            .SetParameter("search", search)
            .SetParameterList("ids", ids);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```hql
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(concat('%',:search,'%')) and role.id in (:ids) order by role.name ASC
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesQuery
{
    public static IQuery getChildRoles(ISession session, string parentRoleId)
    {
        var assembly = typeof(getChildRolesQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getChildRoles.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("parentRoleId", parentRoleId);
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```hql
select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getChildRolesFromParentIdsQuery
{
    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
    {
        var assembly = typeof(getChildRolesFromParentIdsQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getChildRolesFromParentIds.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameterList("parentRoleIds", parentRoleIds);
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```hql
select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByUsernameQuery
{
    public static IQuery getRealmUserByUsername(ISession session, string username, string realmId)
    {
        var assembly = typeof(getRealmUserByUsernameQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getRealmUserByUsername.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```hql
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByEmailQuery
{
    public static IQuery getRealmUserByEmail(ISession session, string email, string realmId)
    {
        var assembly = typeof(getRealmUserByEmailQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getRealmUserByEmail.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```hql
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByLastNameQuery
{
    public static IQuery getRealmUserByLastName(ISession session, string lastName, string realmId)
    {
        var assembly = typeof(getRealmUserByLastNameQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getRealmUserByLastName.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByFirstLastNameQuery
{
    public static IQuery getRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
    {
        var assembly = typeof(getRealmUserByFirstLastNameQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getRealmUserByFirstLastName.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```hql
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUserByServiceAccountQuery
{
    public static IQuery getRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
    {
        var assembly = typeof(getRealmUserByServiceAccountQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getRealmUserByServiceAccount.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```hql
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
    {
        var assembly = typeof(getRealmUsersByAttributeNameAndValueQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getRealmUsersByAttributeNameAndValue.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
    {
        var assembly = typeof(getRealmUsersByAttributeNameAndLongValueQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("getRealmUsersByAttributeNameAndLongValue.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```hql
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndClientQuery
{
    public static IQuery userConsentByUserAndClient(ISession session, string userId, string clientId)
    {
        var assembly = typeof(userConsentByUserAndClientQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("userConsentByUserAndClient.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
    }
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentByUserAndExternalClientQuery
{
    public static IQuery userConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
    {
        var assembly = typeof(userConsentByUserAndExternalClientQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("userConsentByUserAndExternalClient.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userConsentsByUserQuery
{
    public static IQuery userConsentsByUser(ISession session, string userId)
    {
        var assembly = typeof(userConsentsByUserQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("userConsentsByUser.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("userId", userId);
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```hql
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userMemberOfQuery
{
    public static IQuery userMemberOf(ISession session, string userId, string groupId)
    {
        var assembly = typeof(userMemberOfQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("userMemberOf.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: userMemberOf.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string userId)
    {
        var assembly = typeof(userGroupMembershipQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("userGroupMembership.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("userId", userId);
    }
}
```

FILE: userGroupMembership.hql | HqlQuery
```hql
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
    {
        var assembly = typeof(userCountInGroupsQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("userCountInGroups.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("realmId", realmId)
            .SetParameterList("groupIds", groupIds);
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```hql
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string userId, string roleId)
    {
        var assembly = typeof(userHasRoleQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("userHasRole.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("userId", userId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: userHasRole.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string userId)
    {
        var assembly = typeof(userRoleMappingsQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("userRoleMappings.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappings.hql | HqlQuery
```hql
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using System.IO;
using NHibernate;

namespace org.keycloak.models.jpa.entities;

public static class userRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string userId)
    {
        var assembly = typeof(userRoleMappingIdsQuery).Assembly;
        var resource = assembly.GetManifestResourceNames().Single(n => n.EndsWith("userRoleMappingIds.hql", StringComparison.Ordinal));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return session.CreateQuery(reader.ReadToEnd())
            .SetParameter("userId", userId);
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
  "model": "Claude, Anthropic large language model (exact version not stated by the interface)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "Namespace: the Java package org.keycloak.models.jpa.entities is used as the C# namespace of all entity and query files and as the namespace attribute of the mapping document.",
    "Entity names in HQL: the mapping uses the namespace attribute, so entity names are org.keycloak.models.jpa.entities.<Class>; HQL uses the short class names, relying on the default auto-import=true.",
    "Composite identifiers (Java @IdClass) are mapped with composite-id mapped=\"true\" on the entity itself; the nested Java Key classes are not translated because no separate identifier class is used. Key-type Equals/GetHashCode are implemented on the entity from the key properties.",
    "Equals/GetHashCode are implemented only for entities with composite identifiers; the single-id entities keep default reference equality (Java equals by id was not translated).",
    "Java fields become public virtual auto-properties with camelCase names identical to the Java field names; Java getters/setters with logic were dropped, and the raw fields are mapped (e.g. UserAttributeEntity.value and longValue are mapped directly, without the split logic of setValue).",
    "Collections: Java Collection/List become IList<T> mapped as bag; Java Set<String> becomes ISet<string> mapped as set; element collections use the tables and columns given in the Java annotations.",
    "Cascades: CascadeType.REMOVE maps to cascade=\"delete\"; orphanRemoval=true adds delete-orphan (cascade=\"delete,delete-orphan\"). Default collection fetch is kept as select where the Java code says FetchMode.SELECT, with batch-size from @BatchSize.",
    "Lifecycle callbacks (@PrePersist/@PreUpdate in ClientEntity) and initial-value logic (UserEntity.emailConstraint generated id, collection lazy initialisers, ClientEntity.ID_MAX_LENGTH used only as constant) were not translated, because no event listener or behaviour is registered by the caller.",
    "Unique constraints, @Nationalized, @Access(PROPERTY), @Deprecated, the enum conversion of MembershipType and the Optional wrapper of UserConsentClientScopeEntity.parameter were not translated; String properties map to NHibernate string (nvarchar on SQL Server) without explicit length, except where the Java column length is given.",
    "Version: CredentialEntity.version (@Version) maps to NHibernate <version> placed directly after the id.",
    "Table names and schema: every class and every element/collection table carries schema=\"{{schema}}\".",
    "HQL adaptations: Java attribute paths m.USER_ID and link.USER_ID, which are not attributes of the entities, are read as the association user and are written as user.id (the same foreign-key column); m.GROUP_ID is written as group.id; implicit joins and theta joins replace the ad-hoc join ... on clause of the RoleEntity queries, which NHibernate accepts only in the theta form.",
    "IN lists use the parenthesised form in (:param) and are bound with SetParameterList, because the list values are collections.",
    "Each query file is one static class named <queryName>Query with the method <queryName>; the HQL text is not written into the C# file. The C# method loads the sibling .hql file as a manifest resource whose name ends with <queryName>.hql; the caller's build must embed every .hql file as an embedded resource.",
    "Parameters are bound with SetParameter (type inferred from the CLR value), except collections (SetParameterList); parameter names and order follow the source queries.",
    "Boolean literals true and false in HQL are used as written; the count query returns a long as NHibernate's count does.",
    "The mapping file contains no assembly attribute, as specified; the caller's build is expected to supply it.",
    "Literal ordering in the result sets of queries without order by is not guaranteed by either side; this was not changed."
  ]
}
```