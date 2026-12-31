FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientAttributeEntity
{
    public virtual ClientEntity? client { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientEntity
{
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
namespace Shop;

public class ClientScopeAttributeEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual string? name { get; set; }
    public virtual string? value { get; set; }
}
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeClientMappingEntity
{
    public virtual string? clientScopeId { get; set; }
    public virtual string? clientId { get; set; }
    public virtual bool defaultScope { get; set; }
}
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class ClientScopeEntity
{
    public virtual string? id { get; set; }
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
namespace Shop;

public class ClientScopeRoleMappingEntity
{
    public virtual ClientScopeEntity? clientScope { get; set; }
    public virtual RoleEntity? role { get; set; }
}
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class CompositeRoleEntity
{
    public virtual RoleEntity? parentRole { get; set; }
    public virtual RoleEntity? childRole { get; set; }
}
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace Shop;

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
namespace Shop;

public class FederatedIdentityEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? realmId { get; set; }
    public virtual string? identityProvider { get; set; }
    public virtual string? userId { get; set; }
    public virtual string? userName { get; set; }
    public virtual string? token { get; set; }
}
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace Shop;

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
namespace Shop;

public class GroupEntity
{
    public virtual string? id { get; set; }
    public virtual string? name { get; set; }
    public virtual string? description { get; set; }
    public virtual string? parentId { get; set; }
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
namespace Shop;

public class GroupRoleMappingEntity
{
    public virtual GroupEntity? group { get; set; }
    public virtual string? roleId { get; set; }
}
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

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
namespace Shop;

public class UserConsentClientScopeEntity
{
    public virtual UserConsentEntity? userConsent { get; set; }
    public virtual string? scopeId { get; set; }
    public virtual string? parameter { get; set; }
}
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserConsentEntity
{
    public virtual string? id { get; set; }
    public virtual UserEntity? user { get; set; }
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
namespace Shop;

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
namespace Shop;

public class UserGroupMembershipEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? groupId { get; set; }
    public virtual string? membershipType { get; set; }
}
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserRequiredActionEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? action { get; set; }
}
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
namespace Shop;

public class UserRoleMappingEntity
{
    public virtual UserEntity? user { get; set; }
    public virtual string? roleId { get; set; }
}
```

FILE: Shop.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nibernate-mapping-2.2" namespace="Shop">
  <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="clientId" column="CLIENT_ID" type="AnsiString" />
    <property name="enabled" column="ENABLED" type="Boolean" />
    <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" type="Boolean" />
    <property name="secret" column="SECRET" type="AnsiString" />
    <property name="registrationToken" column="REGISTRATION_TOKEN" type="AnsiString" />
    <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" type="AnsiString" />
    <property name="notBefore" column="NOT_BEFORE" type="Int32" />
    <property name="publicClient" column="PUBLIC_CLIENT" type="Boolean" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" />
    <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" type="Boolean" />
    <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" type="Boolean" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" type="Boolean" />
    <property name="rootUrl" column="ROOT_URL" type="AnsiString" />
    <property name="baseUrl" column="BASE_URL" type="AnsiString" />
    <property name="managementUrl" column="MANAGEMENT_URL" type="AnsiString" />
    <property name="bearerOnly" column="BEARER_ONLY" type="Boolean" />
    <property name="consentRequired" column="CONSENT_REQUIRED" type="Boolean" />
    <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" type="Boolean" />
    <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" type="Boolean" />
    <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" type="Boolean" />
    <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" type="Boolean" />
    <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" type="Int32" />
    <set name="webOrigins" table="WEB_ORIGINS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" />
    </set>
    <set name="redirectUris" table="REDIRECT_URIS" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID" />
      <element column="VALUE" type="AnsiString" />
    </set>
    <set name="scopeMappingIds" table="SCOPE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="CLIENT_ID" />
      <element column="ROLE_ID" type="AnsiString" />
    </set>
    <bag name="attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="CLIENT_ID" />
      <one-to-many class="ClientAttributeEntity" />
    </bag>
    <bag name="protocolMappers" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="CLIENT_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
  </class>

  <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="client" class="ClientEntity" column="CLIENT_ID" />
      <key-property name="name" column="NAME" type="AnsiString" />
    </composite-id>
    <property name="value" column="VALUE" type="String" />
  </class>

  <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" />
    <set name="scopeMappingIds" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}" lazy="true">
      <key column="SCOPE_ID" />
      <element column="ROLE_ID" type="AnsiString" />
    </set>
    <bag name="protocolMappers" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="CLIENT_SCOPE_ID" />
      <one-to-many class="ProtocolMapperEntity" />
    </bag>
    <bag name="attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="SCOPE_ID" />
      <one-to-many class="ClientScopeAttributeEntity" />
    </bag>
  </class>

  <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" />
      <key-property name="name" column="NAME" type="AnsiString" />
    </composite-id>
    <property name="value" column="VALUE" type="AnsiString" length="2048" />
  </class>

  <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
    <composite-id>
      <key-property name="clientScopeId" column="SCOPE_ID" type="AnsiString" length="36" />
      <key-property name="clientId" column="CLIENT_ID" type="AnsiString" length="36" />
    </composite-id>
    <property name="defaultScope" column="DEFAULT_SCOPE" type="Boolean" />
  </class>

  <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" />
      <key-many-to-one name="role" class="RoleEntity" column="ROLE_ID" />
    </composite-id>
  </class>

  <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="parentRole" class="RoleEntity" column="COMPOSITE" />
      <key-many-to-one name="childRole" class="RoleEntity" column="CHILD_ROLE" />
    </composite-id>
  </class>

  <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <version name="version" column="VERSION" type="Int32" />
    <property name="type" column="TYPE" type="AnsiString" />
    <property name="userLabel" column="USER_LABEL" type="AnsiString" />
    <property name="createdDate" column="CREATED_DATE" type="Int64" />
    <property name="secretData" column="SECRET_DATA" type="AnsiString" />
    <property name="credentialData" column="CREDENTIAL_DATA" type="AnsiString" />
    <property name="priority" column="PRIORITY" type="Int32" />
    <property name="salt" column="SALT" type="Binary" />
    <many-to-one name="user" class="UserEntity" column="USER_ID" />
  </class>

  <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="identityProvider" column="IDENTITY_PROVIDER" type="AnsiString" />
    </composite-id>
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="userId" column="FEDERATED_USER_ID" type="AnsiString" />
    <property name="userName" column="FEDERATED_USERNAME" type="AnsiString" />
    <property name="token" column="TOKEN" type="AnsiString" />
  </class>

  <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" />
    <property name="value" column="VALUE" type="String" />
    <many-to-one name="group" class="GroupEntity" column="GROUP_ID" />
  </class>

  <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="parentId" column="PARENT_GROUP" type="AnsiString" />
    <property name="realm" column="REALM_ID" type="AnsiString" />
    <property name="type" column="TYPE" type="Int32" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="organizationId" column="ORG_ID" type="AnsiString" />
    <bag name="attributes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="GROUP_ID" />
      <one-to-many class="GroupAttributeEntity" />
    </bag>
  </class>

  <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="group" class="GroupEntity" column="GROUP_ID" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" />
    </composite-id>
  </class>

  <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" />
    <property name="protocol" column="PROTOCOL" type="AnsiString" />
    <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" type="AnsiString" />
    <many-to-one name="client" class="ClientEntity" column="CLIENT_ID" />
    <many-to-one name="clientScope" class="ClientScopeEntity" column="CLIENT_SCOPE_ID" />
  </class>

  <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" />
    <property name="value" column="VALUE" type="String" />
    <many-to-one name="role" class="RoleEntity" column="ROLE_ID" />
  </class>

  <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="String" />
    <property name="description" column="DESCRIPTION" type="String" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="clientRole" column="CLIENT_ROLE" type="Boolean" />
    <property name="clientId" column="CLIENT" type="AnsiString" />
    <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" type="AnsiString" length="36" />
    <bag name="attributes" inverse="true" cascade="delete" lazy="true" batch-size="20">
      <key column="ROLE_ID" />
      <one-to-many class="RoleAttributeEntity" />
    </bag>
  </class>

  <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="name" column="NAME" type="AnsiString" />
    <property name="value" column="VALUE" type="String" />
    <property name="longValueHash" column="LONG_VALUE_HASH" type="Binary" />
    <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" type="Binary" />
    <property name="longValue" column="LONG_VALUE" type="String" />
    <many-to-one name="user" class="UserEntity" column="USER_ID" />
  </class>

  <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="userConsent" class="UserConsentEntity" column="USER_CONSENT_ID" />
      <key-property name="scopeId" column="SCOPE_ID" type="AnsiString" />
      <key-property name="parameter" column="PARAMETER" type="AnsiString" />
    </composite-id>
  </class>

  <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="clientId" column="CLIENT_ID" type="AnsiString" />
    <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" type="AnsiString" />
    <property name="externalClientId" column="EXTERNAL_CLIENT_ID" type="AnsiString" />
    <property name="createdDate" column="CREATED_DATE" type="Int64" />
    <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" type="Int64" />
    <many-to-one name="user" class="UserEntity" column="USER_ID" />
    <bag name="grantedClientScopes" inverse="true" cascade="all-delete-orphan" lazy="true">
      <key column="USER_CONSENT_ID" />
      <one-to-many class="UserConsentClientScopeEntity" />
    </bag>
  </class>

  <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
    <id name="id" column="ID" type="AnsiString" length="36">
      <generator class="assigned" />
    </id>
    <property name="username" column="USERNAME" type="String" />
    <property name="firstName" column="FIRST_NAME" type="String" />
    <property name="createdTimestamp" column="CREATED_TIMESTAMP" type="Int64" />
    <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" type="Int64" />
    <property name="lastName" column="LAST_NAME" type="String" />
    <property name="email" column="EMAIL" type="AnsiString" />
    <property name="enabled" column="ENABLED" type="Boolean" />
    <property name="emailVerified" column="EMAIL_VERIFIED" type="Boolean" />
    <property name="emailConstraint" column="EMAIL_CONSTRAINT" type="AnsiString" />
    <property name="realmId" column="REALM_ID" type="AnsiString" />
    <property name="federationLink" column="FEDERATION_LINK" type="AnsiString" />
    <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" type="AnsiString" />
    <property name="notBefore" column="NOT_BEFORE" type="Int32" />
    <bag name="attributes" inverse="true" cascade="delete" lazy="true" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserAttributeEntity" />
    </bag>
    <bag name="requiredActions" inverse="true" cascade="all-delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="UserRequiredActionEntity" />
    </bag>
    <bag name="credentials" inverse="true" cascade="all-delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="CredentialEntity" />
    </bag>
    <bag name="federatedIdentities" inverse="true" cascade="all-delete-orphan" lazy="true" batch-size="20">
      <key column="USER_ID" />
      <one-to-many class="FederatedIdentityEntity" />
    </bag>
  </class>

  <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="groupId" column="GROUP_ID" type="AnsiString" />
    </composite-id>
    <property name="membershipType" column="MEMBERSHIP_TYPE" type="AnsiString" />
  </class>

  <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="action" column="REQUIRED_ACTION" type="AnsiString" />
    </composite-id>
  </class>

  <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
    <composite-id>
      <key-many-to-one name="user" class="UserEntity" column="USER_ID" />
      <key-property name="roleId" column="ROLE_ID" type="AnsiString" />
    </composite-id>
  </class>
</hibernate-mapping>
```

FILE: getClientById.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getClientByIdQuery
{
    public static IQuery getClientById(ISession session, string? id, string? realm)
    {
        return session.CreateQuery("select client from ClientEntity client where client.id = :id and client.realmId = :realm")
            .SetParameter("id", id)
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientById.hql | HqlQuery
```text
select client from ClientEntity client where client.id = :id and client.realmId = :realm
```

FILE: getAlwaysDisplayInConsoleClients.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getAlwaysDisplayInConsoleClientsQuery
{
    public static IQuery getAlwaysDisplayInConsoleClients(ISession session, string? realm)
    {
        return session.CreateQuery("select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId")
            .SetParameter("realm", realm);
    }
}
```

FILE: getAlwaysDisplayInConsoleClients.hql | HqlQuery
```text
select client.id from ClientEntity client where client.alwaysDisplayInConsole = true and client.realmId = :realm order by client.clientId
```

FILE: findClientIdByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class findClientIdByClientIdQuery
{
    public static IQuery findClientIdByClientId(ISession session, string? clientId, string? realm)
    {
        return session.CreateQuery("select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm")
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientIdByClientId.hql | HqlQuery
```text
select client.id from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: findClientByClientId.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class findClientByClientIdQuery
{
    public static IQuery findClientByClientId(ISession session, string? clientId, string? realm)
    {
        return session.CreateQuery("select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm")
            .SetParameter("clientId", clientId)
            .SetParameter("realm", realm);
    }
}
```

FILE: findClientByClientId.hql | HqlQuery
```text
select client from ClientEntity client where client.clientId = :clientId and client.realmId = :realm
```

FILE: clientScopeClientMappingIdsByClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class clientScopeClientMappingIdsByClientQuery
{
    public static IQuery clientScopeClientMappingIdsByClient(ISession session, string? clientId, bool defaultScope)
    {
        return session.CreateQuery("select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope")
            .SetParameter("clientId", clientId)
            .SetParameter("defaultScope", defaultScope);
    }
}
```

FILE: clientScopeClientMappingIdsByClient.hql | HqlQuery
```text
select m.clientScopeId from ClientScopeClientMappingEntity m where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: getClientScopeIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getClientScopeIdsQuery
{
    public static IQuery getClientScopeIds(ISession session, string? realm)
    {
        return session.CreateQuery("select scope.id from ClientScopeEntity scope where scope.realmId = :realm")
            .SetParameter("realm", realm);
    }
}
```

FILE: getClientScopeIds.hql | HqlQuery
```text
select scope.id from ClientScopeEntity scope where scope.realmId = :realm
```

FILE: getClientScopesByProtocol.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getClientScopesByProtocolQuery
{
    public static IQuery getClientScopesByProtocol(ISession session, string? realm, string? protocol)
    {
        return session.CreateQuery("select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol")
            .SetParameter("realm", realm)
            .SetParameter("protocol", protocol);
    }
}
```

FILE: getClientScopesByProtocol.hql | HqlQuery
```text
select S from ClientScopeEntity S where S.realmId = :realm and S.protocol = :protocol
```

FILE: credentialByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class credentialByUserQuery
{
    public static IQuery credentialByUser(ISession session, string? userId)
    {
        return session.CreateQuery("select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user.id = u.id and u.id = :userId) order by cred.priority")
            .SetParameter("userId", userId);
    }
}
```

FILE: credentialByUser.hql | HqlQuery
```text
select cred from CredentialEntity cred where exists (select u.id from UserEntity u where cred.user.id = u.id and u.id = :userId) order by cred.priority
```

FILE: findFederatedIdentityByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class findFederatedIdentityByUserQuery
{
    public static IQuery findFederatedIdentityByUser(ISession session, string? userId)
    {
        return session.CreateQuery("select link from FederatedIdentityEntity link where link.user.id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: findFederatedIdentityByUser.hql | HqlQuery
```text
select link from FederatedIdentityEntity link where link.user.id = :userId
```

FILE: findFederatedIdentityByUserAndProvider.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class findFederatedIdentityByUserAndProviderQuery
{
    public static IQuery findFederatedIdentityByUserAndProvider(ISession session, string? userId, string? identityProvider)
    {
        return session.CreateQuery("select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider")
            .SetParameter("userId", userId)
            .SetParameter("identityProvider", identityProvider);
    }
}
```

FILE: findFederatedIdentityByUserAndProvider.hql | HqlQuery
```text
select link from FederatedIdentityEntity link where link.user.id = :userId and link.identityProvider = :identityProvider
```

FILE: findUserByFederatedIdentityAndRealm.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class findUserByFederatedIdentityAndRealmQuery
{
    public static IQuery findUserByFederatedIdentityAndRealm(ISession session, string? realmId, string? identityProvider, string? userId)
    {
        return session.CreateQuery("select u from UserEntity u where exists (select link.user.id from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)")
            .SetParameter("realmId", realmId)
            .SetParameter("identityProvider", identityProvider)
            .SetParameter("userId", userId);
    }
}
```

FILE: findUserByFederatedIdentityAndRealm.hql | HqlQuery
```text
select u from UserEntity u where exists (select link.user.id from FederatedIdentityEntity link where link.user.id = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: getGroupAttributesByNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getGroupAttributesByNameAndValueQuery
{
    public static IQuery getGroupAttributesByNameAndValue(ISession session, string? name, string? value)
    {
        return session.CreateQuery("select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value")
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getGroupAttributesByNameAndValue.hql | HqlQuery
```text
select attr from GroupAttributeEntity attr where attr.name = :name and attr.value = :value
```

FILE: getGroupIdsByParent.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getGroupIdsByParentQuery
{
    public static IQuery getGroupIdsByParent(ISession session, string? realm, string? parent)
    {
        return session.CreateQuery("select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC")
            .SetParameter("realm", realm)
            .SetParameter("parent", parent);
    }
}
```

FILE: getGroupIdsByParent.hql | HqlQuery
```text
select u.id from GroupEntity u where u.realm = :realm and u.type = 0 and u.parentId = :parent order by u.name ASC
```

FILE: getChildGroupIdsByParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getChildGroupIdsByParentIdsQuery
{
    public static IQuery getChildGroupIdsByParentIds(ISession session, string? realm, IEnumerable<string> parentIds)
    {
        return session.CreateQuery("select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)")
            .SetParameter("realm", realm)
            .SetParameterList("parentIds", parentIds);
    }
}
```

FILE: getChildGroupIdsByParentIds.hql | HqlQuery
```text
select g.id from GroupEntity g where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
```

FILE: groupHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class groupHasRoleQuery
{
    public static IQuery groupHasRole(ISession session, string? groupId, string? roleId)
    {
        return session.CreateQuery("select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId")
            .SetParameter("groupId", groupId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: groupHasRole.hql | HqlQuery
```text
select m from GroupRoleMappingEntity m where m.group.id = :groupId and m.roleId = :roleId
```

FILE: groupRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class groupRoleMappingsQuery
{
    public static IQuery groupRoleMappings(ISession session, string? groupId)
    {
        return session.CreateQuery("select m from GroupRoleMappingEntity m where m.group.id = :groupId")
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappings.hql | HqlQuery
```text
select m from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: groupRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class groupRoleMappingIdsQuery
{
    public static IQuery groupRoleMappingIds(ISession session, string? groupId)
    {
        return session.CreateQuery("select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId")
            .SetParameter("groupId", groupId);
    }
}
```

FILE: groupRoleMappingIds.hql | HqlQuery
```text
select m.roleId from GroupRoleMappingEntity m where m.group.id = :groupId
```

FILE: getClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getClientRolesQuery
{
    public static IQuery getClientRoles(ISession session, string? client)
    {
        return session.CreateQuery("select role from RoleEntity role where role.clientId = :client order by role.name")
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoles.hql | HqlQuery
```text
select role from RoleEntity role where role.clientId = :client order by role.name
```

FILE: getClientRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getClientRoleIdsQuery
{
    public static IQuery getClientRoleIds(ISession session, string? client)
    {
        return session.CreateQuery("select role.id from RoleEntity role where role.clientId = :client")
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIds.hql | HqlQuery
```text
select role.id from RoleEntity role where role.clientId = :client
```

FILE: getClientRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getClientRoleByNameQuery
{
    public static IQuery getClientRoleByName(ISession session, string? name, string? client)
    {
        return session.CreateQuery("select role from RoleEntity role where role.name = :name and role.clientId = :client")
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleByName.hql | HqlQuery
```text
select role from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: getClientRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getClientRoleIdByNameQuery
{
    public static IQuery getClientRoleIdByName(ISession session, string? name, string? client)
    {
        return session.CreateQuery("select role.id from RoleEntity role where role.name = :name and role.clientId = :client")
            .SetParameter("name", name)
            .SetParameter("client", client);
    }
}
```

FILE: getClientRoleIdByName.hql | HqlQuery
```text
select role.id from RoleEntity role where role.name = :name and role.clientId = :client
```

FILE: searchForClientRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class searchForClientRolesQuery
{
    public static IQuery searchForClientRoles(ISession session, string? client, string? search)
    {
        return session.CreateQuery("select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name")
            .SetParameter("client", client)
            .SetParameter("search", search);
    }
}
```

FILE: searchForClientRoles.hql | HqlQuery
```text
select role from RoleEntity role where role.clientId = :client and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmRolesQuery
{
    public static IQuery getRealmRoles(ISession session, string? realm)
    {
        return session.CreateQuery("select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name")
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoles.hql | HqlQuery
```text
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm order by role.name
```

FILE: getRealmRoleIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmRoleIdsQuery
{
    public static IQuery getRealmRoleIds(ISession session, string? realm)
    {
        return session.CreateQuery("select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm")
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIds.hql | HqlQuery
```text
select role.id from RoleEntity role where role.clientRole = false and role.realmId = :realm
```

FILE: getRealmRoleByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmRoleByNameQuery
{
    public static IQuery getRealmRoleByName(ISession session, string? name, string? realm)
    {
        return session.CreateQuery("select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm")
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleByName.hql | HqlQuery
```text
select role from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: getRealmRoleIdByName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmRoleIdByNameQuery
{
    public static IQuery getRealmRoleIdByName(ISession session, string? name, string? realm)
    {
        return session.CreateQuery("select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm")
            .SetParameter("name", name)
            .SetParameter("realm", realm);
    }
}
```

FILE: getRealmRoleIdByName.hql | HqlQuery
```text
select role.id from RoleEntity role where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: searchForRealmRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class searchForRealmRolesQuery
{
    public static IQuery searchForRealmRoles(ISession session, string? realm, string? search)
    {
        return session.CreateQuery("select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name")
            .SetParameter("realm", realm)
            .SetParameter("search", search);
    }
}
```

FILE: searchForRealmRoles.hql | HqlQuery
```text
select role from RoleEntity role where role.clientRole = false and role.realmId = :realm and ( lower(role.name) like :search or lower(role.description) like :search ) order by role.name
```

FILE: getRoleIdsFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRoleIdsFromIdListQuery
{
    public static IQuery getRoleIdsFromIdList(ISession session, string? realm, IEnumerable<string> ids)
    {
        return session.CreateQuery("select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC")
            .SetParameter("realm", realm)
            .SetParameterList("ids", ids);
    }
}
```

FILE: getRoleIdsFromIdList.hql | HqlQuery
```text
select role.id from RoleEntity role where role.realmId = :realm and role.id in (:ids) order by role.name ASC
```

FILE: getRoleIdsByNameContainingFromIdList.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRoleIdsByNameContainingFromIdListQuery
{
    public static IQuery getRoleIdsByNameContainingFromIdList(ISession session, string? realm, string? search, IEnumerable<string> ids)
    {
        return session.CreateQuery("select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(:search) and role.id in (:ids) order by role.name ASC")
            .SetParameter("realm", realm)
            .SetParameter("search", "%" + search + "%")
            .SetParameterList("ids", ids);
    }
}
```

FILE: getRoleIdsByNameContainingFromIdList.hql | HqlQuery
```text
select role.id from RoleEntity role where role.realmId = :realm and lower(role.name) like lower(:search) and role.id in (:ids) order by role.name ASC
```

FILE: getChildRoles.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getChildRolesQuery
{
    public static IQuery getChildRoles(ISession session, string? parentRoleId)
    {
        return session.CreateQuery("select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId")
            .SetParameter("parentRoleId", parentRoleId);
    }
}
```

FILE: getChildRoles.hql | HqlQuery
```text
select r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id = :parentRoleId
```

FILE: getChildRolesFromParentIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getChildRolesFromParentIdsQuery
{
    public static IQuery getChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
    {
        return session.CreateQuery("select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)")
            .SetParameterList("parentRoleIds", parentRoleIds);
    }
}
```

FILE: getChildRolesFromParentIds.hql | HqlQuery
```text
select distinct r from RoleEntity r, CompositeRoleEntity c where r.id = c.childRole.id and c.parentRole.id in (:parentRoleIds)
```

FILE: getRealmUserByUsername.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmUserByUsernameQuery
{
    public static IQuery getRealmUserByUsername(ISession session, string? username, string? realmId)
    {
        return session.CreateQuery("select u from UserEntity u where u.username = :username and u.realmId = :realmId")
            .SetParameter("username", username)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByUsername.hql | HqlQuery
```text
select u from UserEntity u where u.username = :username and u.realmId = :realmId
```

FILE: getRealmUserByEmail.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmUserByEmailQuery
{
    public static IQuery getRealmUserByEmail(ISession session, string? email, string? realmId)
    {
        return session.CreateQuery("select u from UserEntity u where u.email = :email and u.realmId = :realmId")
            .SetParameter("email", email)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByEmail.hql | HqlQuery
```text
select u from UserEntity u where u.email = :email and u.realmId = :realmId
```

FILE: getRealmUserByLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmUserByLastNameQuery
{
    public static IQuery getRealmUserByLastName(ISession session, string? lastName, string? realmId)
    {
        return session.CreateQuery("select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId")
            .SetParameter("lastName", lastName)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByLastName.hql | HqlQuery
```text
select u from UserEntity u where u.lastName = :lastName and u.realmId = :realmId
```

FILE: getRealmUserByFirstLastName.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmUserByFirstLastNameQuery
{
    public static IQuery getRealmUserByFirstLastName(ISession session, string? first, string? last, string? realmId)
    {
        return session.CreateQuery("select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId")
            .SetParameter("first", first)
            .SetParameter("last", last)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByFirstLastName.hql | HqlQuery
```text
select u from UserEntity u where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: getRealmUserByServiceAccount.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmUserByServiceAccountQuery
{
    public static IQuery getRealmUserByServiceAccount(ISession session, string? clientInternalId, string? realmId)
    {
        return session.CreateQuery("select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId")
            .SetParameter("clientInternalId", clientInternalId)
            .SetParameter("realmId", realmId);
    }
}
```

FILE: getRealmUserByServiceAccount.hql | HqlQuery
```text
select u from UserEntity u where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: getRealmUsersByAttributeNameAndValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmUsersByAttributeNameAndValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndValue(ISession session, string? realmId, string? name, string? value)
    {
        return session.CreateQuery("select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value")
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("value", value);
    }
}
```

FILE: getRealmUsersByAttributeNameAndValue.hql | HqlQuery
```text
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: getRealmUsersByAttributeNameAndLongValue.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class getRealmUsersByAttributeNameAndLongValueQuery
{
    public static IQuery getRealmUsersByAttributeNameAndLongValue(ISession session, string? realmId, string? name, byte[]? longValueHash)
    {
        return session.CreateQuery("select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash")
            .SetParameter("realmId", realmId)
            .SetParameter("name", name)
            .SetParameter("longValueHash", longValueHash);
    }
}
```

FILE: getRealmUsersByAttributeNameAndLongValue.hql | HqlQuery
```text
select u from UserEntity u join u.attributes attr where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: userConsentByUserAndClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userConsentByUserAndClientQuery
{
    public static IQuery userConsentByUserAndClient(ISession session, string? userId, string? clientId)
    {
        return session.CreateQuery("select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId")
            .SetParameter("userId", userId)
            .SetParameter("clientId", clientId);
    }
}
```

FILE: userConsentByUserAndClient.hql | HqlQuery
```text
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: userConsentByUserAndExternalClient.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userConsentByUserAndExternalClientQuery
{
    public static IQuery userConsentByUserAndExternalClient(ISession session, string? userId, string? clientStorageProvider, string? externalClientId)
    {
        return session.CreateQuery("select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId")
            .SetParameter("userId", userId)
            .SetParameter("clientStorageProvider", clientStorageProvider)
            .SetParameter("externalClientId", externalClientId);
    }
}
```

FILE: userConsentByUserAndExternalClient.hql | HqlQuery
```text
select consent from UserConsentEntity consent where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: userConsentsByUser.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userConsentsByUserQuery
{
    public static IQuery userConsentsByUser(ISession session, string? userId)
    {
        return session.CreateQuery("select consent from UserConsentEntity consent where consent.user.id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: userConsentsByUser.hql | HqlQuery
```text
select consent from UserConsentEntity consent where consent.user.id = :userId
```

FILE: userMemberOf.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userMemberOfQuery
{
    public static IQuery userMemberOf(ISession session, string? userId, string? groupId)
    {
        return session.CreateQuery("select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId")
            .SetParameter("userId", userId)
            .SetParameter("groupId", groupId);
    }
}
```

FILE: userMemberOf.hql | HqlQuery
```text
select m from UserGroupMembershipEntity m where m.user.id = :userId and m.groupId = :groupId
```

FILE: userGroupMembership.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userGroupMembershipQuery
{
    public static IQuery userGroupMembership(ISession session, string? userId)
    {
        return session.CreateQuery("select m from UserGroupMembershipEntity m where m.user.id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: userGroupMembership.hql | HqlQuery
```text
select m from UserGroupMembershipEntity m where m.user.id = :userId
```

FILE: userCountInGroups.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userCountInGroupsQuery
{
    public static IQuery userCountInGroups(ISession session, string? realmId, IEnumerable<string> groupIds)
    {
        return session.CreateQuery("select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)")
            .SetParameter("realmId", realmId)
            .SetParameterList("groupIds", groupIds);
    }
}
```

FILE: userCountInGroups.hql | HqlQuery
```text
select count(m.user.id) from UserGroupMembershipEntity m where m.user.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: userHasRole.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userHasRoleQuery
{
    public static IQuery userHasRole(ISession session, string? userId, string? roleId)
    {
        return session.CreateQuery("select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId")
            .SetParameter("userId", userId)
            .SetParameter("roleId", roleId);
    }
}
```

FILE: userHasRole.hql | HqlQuery
```text
select m from UserRoleMappingEntity m where m.user.id = :userId and m.roleId = :roleId
```

FILE: userRoleMappings.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userRoleMappingsQuery
{
    public static IQuery userRoleMappings(ISession session, string? userId)
    {
        return session.CreateQuery("select m from UserRoleMappingEntity m where m.user.id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappings.hql | HqlQuery
```text
select m from UserRoleMappingEntity m where m.user.id = :userId
```

FILE: userRoleMappingIds.cs | CSharpQuery
```csharp
using NHibernate;

namespace Shop;

public static class userRoleMappingIdsQuery
{
    public static IQuery userRoleMappingIds(ISession session, string? userId)
    {
        return session.CreateQuery("select m.roleId from UserRoleMappingEntity m where m.user.id = :userId")
            .SetParameter("userId", userId);
    }
}
```

FILE: userRoleMappingIds.hql | HqlQuery
```text
select m.roleId from UserRoleMappingEntity m where m.user.id = :userId
```

REPORT:
```json
{
  "model": "OpenAI ChatGPT (API model; exact version not specified)",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": [
    "JavaBean property names were retained in lower camel case as the NHibernate mapped property names, and HQL references were translated accordingly.",
    "The Nationalized columns were mapped as NHibernate String/nvarchar, while ordinary Java String columns were mapped as AnsiString/varchar; byte[] columns were mapped as Binary.",
    "Named-query references written with physical FK column names such as USER_ID, GROUP_ID, and SCOPE_ID were interpreted as the identifier of the corresponding association (for example, m.user.id or m.group.id).",
    "The query getRoleIdsByNameContainingFromIdList was expressed without concat by binding the search parameter as '%' + search + '%', preserving the original contains semantics.",
    "Composite-key helper classes, equals/hashCode implementations, lifecycle callbacks, and Java enum conversion were omitted because NHibernate mappings do not require them; membershipType was mapped as its persisted string.",
    "All queries are exposed as static methods returning IQuery, including scalar-selection and count queries."
  ]
}
```