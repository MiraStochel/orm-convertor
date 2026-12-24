FILE: ClientAttributeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class ClientAttributeEntity
{
    public virtual string CLIENT_ID { get; set; }

    public virtual string name { get; set; }

    public virtual string? value { get; set; }

    public virtual ClientEntity client { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ClientAttributeEntity other)
        {
            return false;
        }

        return Equals(CLIENT_ID, other.CLIENT_ID)
            && Equals(name, other.name);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CLIENT_ID, name);
    }

}
```

FILE: ClientAttributeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="ClientAttributeEntity" table="CLIENT_ATTRIBUTES" schema="{{schema}}">
        <composite-id>
            <key-property name="CLIENT_ID" type="AnsiString">
                <column name="CLIENT_ID" length="36" />
            </key-property>
            <key-property name="name" type="AnsiString">
                <column name="NAME" length="255" />
            </key-property>
        </composite-id>
        <property name="value" column="VALUE" not-null="false" type="String" />
        <many-to-one name="client" class="ClientEntity" column="CLIENT_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: ClientEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientEntity
{
    public virtual string id { get; set; }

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

    public virtual long? createdTimestamp { get; protected set; }

    public virtual long? lastModifiedTimestamp { get; protected set; }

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

    public virtual IList<ClientAttributeEntity> attributes { get; set; }

    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; }

}
```

FILE: ClientEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="ClientEntity" table="CLIENT" schema="{{schema}}">
        <id name="id" type="AnsiString">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" not-null="false" type="String" length="255" />
        <property name="description" column="DESCRIPTION" not-null="false" type="String" length="255" />
        <property name="clientId" column="CLIENT_ID" not-null="false" type="AnsiString" length="255" unique-key="UK_B71CJLBENV945RB6GCON438AT" />
        <property name="enabled" column="ENABLED" not-null="true" type="Boolean" />
        <property name="alwaysDisplayInConsole" column="ALWAYS_DISPLAY_IN_CONSOLE" not-null="true" type="Boolean" />
        <property name="secret" column="SECRET" not-null="false" type="AnsiString" length="255" />
        <property name="registrationToken" column="REGISTRATION_TOKEN" not-null="false" type="AnsiString" length="255" />
        <property name="clientAuthenticatorType" column="CLIENT_AUTHENTICATOR_TYPE" not-null="false" type="AnsiString" length="255" />
        <property name="notBefore" column="NOT_BEFORE" not-null="true" type="Int32" />
        <property name="publicClient" column="PUBLIC_CLIENT" not-null="true" type="Boolean" />
        <property name="protocol" column="PROTOCOL" not-null="false" type="AnsiString" length="255" />
        <property name="frontchannelLogout" column="FRONTCHANNEL_LOGOUT" not-null="true" type="Boolean" />
        <property name="fullScopeAllowed" column="FULL_SCOPE_ALLOWED" not-null="true" type="Boolean" />
        <property name="realmId" column="REALM_ID" not-null="false" type="AnsiString" length="36" unique-key="UK_B71CJLBENV945RB6GCON438AT" />
        <property name="createdTimestamp" column="CREATED_TIMESTAMP" not-null="false" type="Int64" />
        <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" not-null="false" type="Int64" />
        <property name="surrogateAuthRequired" column="SURROGATE_AUTH_REQUIRED" not-null="true" type="Boolean" />
        <property name="rootUrl" column="ROOT_URL" not-null="false" type="AnsiString" length="255" />
        <property name="baseUrl" column="BASE_URL" not-null="false" type="AnsiString" length="255" />
        <property name="managementUrl" column="MANAGEMENT_URL" not-null="false" type="AnsiString" length="255" />
        <property name="bearerOnly" column="BEARER_ONLY" not-null="true" type="Boolean" />
        <property name="consentRequired" column="CONSENT_REQUIRED" not-null="true" type="Boolean" />
        <property name="standardFlowEnabled" column="STANDARD_FLOW_ENABLED" not-null="true" type="Boolean" />
        <property name="implicitFlowEnabled" column="IMPLICIT_FLOW_ENABLED" not-null="true" type="Boolean" />
        <property name="directAccessGrantsEnabled" column="DIRECT_ACCESS_GRANTS_ENABLED" not-null="true" type="Boolean" />
        <property name="serviceAccountsEnabled" column="SERVICE_ACCOUNTS_ENABLED" not-null="true" type="Boolean" />
        <property name="nodeReRegistrationTimeout" column="NODE_REREG_TIMEOUT" not-null="true" type="Int32" />
        <bag name="attributes" inverse="true">
            <key column="CLIENT_ID" />
            <one-to-many class="ClientAttributeEntity" />
        </bag>
        <bag name="protocolMappers" inverse="true">
            <key column="CLIENT_ID" />
            <one-to-many class="ProtocolMapperEntity" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: ClientScopeAttributeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class ClientScopeAttributeEntity
{
    public virtual string SCOPE_ID { get; set; }

    public virtual string name { get; set; }

    public virtual string? value { get; set; }

    public virtual ClientScopeEntity clientScope { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ClientScopeAttributeEntity other)
        {
            return false;
        }

        return Equals(SCOPE_ID, other.SCOPE_ID)
            && Equals(name, other.name);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(SCOPE_ID, name);
    }

}
```

FILE: ClientScopeAttributeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="ClientScopeAttributeEntity" table="CLIENT_SCOPE_ATTRIBUTES" schema="{{schema}}">
        <composite-id>
            <key-property name="SCOPE_ID" type="AnsiString">
                <column name="SCOPE_ID" length="36" />
            </key-property>
            <key-property name="name" type="AnsiString">
                <column name="NAME" length="255" />
            </key-property>
        </composite-id>
        <property name="value" column="VALUE" not-null="false" type="AnsiString" length="2048" />
        <many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: ClientScopeClientMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class ClientScopeClientMappingEntity
{
    public virtual string clientScopeId { get; set; }

    public virtual string clientId { get; set; }

    public virtual bool defaultScope { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ClientScopeClientMappingEntity other)
        {
            return false;
        }

        return Equals(clientScopeId, other.clientScopeId)
            && Equals(clientId, other.clientId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(clientScopeId, clientId);
    }

}
```

FILE: ClientScopeClientMappingEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="ClientScopeClientMappingEntity" table="CLIENT_SCOPE_CLIENT" schema="{{schema}}">
        <composite-id>
            <key-property name="clientScopeId" type="AnsiString">
                <column name="SCOPE_ID" length="255" />
            </key-property>
            <key-property name="clientId" type="AnsiString">
                <column name="CLIENT_ID" length="255" />
            </key-property>
        </composite-id>
        <property name="defaultScope" column="DEFAULT_SCOPE" not-null="true" type="Boolean" />
    </class>
</hibernate-mapping>
```

FILE: ClientScopeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ClientScopeEntity
{
    public virtual string id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string? realmId { get; set; }

    public virtual string? protocol { get; set; }

    public virtual IList<ProtocolMapperEntity> protocolMappers { get; set; }

    public virtual IList<ClientScopeAttributeEntity> attributes { get; set; }

}
```

FILE: ClientScopeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="ClientScopeEntity" table="CLIENT_SCOPE" schema="{{schema}}">
        <id name="id" type="AnsiString">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" not-null="false" type="AnsiString" length="255" unique-key="UK_CLI_SCOPE" />
        <property name="description" column="DESCRIPTION" not-null="false" type="String" length="255" />
        <property name="realmId" column="REALM_ID" not-null="false" type="AnsiString" length="36" unique-key="UK_CLI_SCOPE" />
        <property name="protocol" column="PROTOCOL" not-null="false" type="AnsiString" length="255" />
        <bag name="protocolMappers" inverse="true">
            <key column="CLIENT_SCOPE_ID" />
            <one-to-many class="ProtocolMapperEntity" />
        </bag>
        <bag name="attributes" inverse="true">
            <key column="SCOPE_ID" />
            <one-to-many class="ClientScopeAttributeEntity" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: ClientScopeRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class ClientScopeRoleMappingEntity
{
    public virtual string SCOPE_ID { get; set; }

    public virtual string ROLE_ID { get; set; }

    public virtual ClientScopeEntity clientScope { get; set; }

    public virtual RoleEntity role { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not ClientScopeRoleMappingEntity other)
        {
            return false;
        }

        return Equals(SCOPE_ID, other.SCOPE_ID)
            && Equals(ROLE_ID, other.ROLE_ID);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(SCOPE_ID, ROLE_ID);
    }

}
```

FILE: ClientScopeRoleMappingEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="ClientScopeRoleMappingEntity" table="CLIENT_SCOPE_ROLE_MAPPING" schema="{{schema}}">
        <composite-id>
            <key-property name="SCOPE_ID" type="AnsiString">
                <column name="SCOPE_ID" length="36" />
            </key-property>
            <key-property name="ROLE_ID" type="AnsiString">
                <column name="ROLE_ID" length="36" />
            </key-property>
        </composite-id>
        <many-to-one name="clientScope" class="ClientScopeEntity" column="SCOPE_ID" insert="false" update="false" />
        <many-to-one name="role" class="RoleEntity" column="ROLE_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: CompositeRoleEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class CompositeRoleEntity
{
    public virtual string COMPOSITE { get; set; }

    public virtual string CHILD_ROLE { get; set; }

    public virtual RoleEntity parentRole { get; set; }

    public virtual RoleEntity childRole { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not CompositeRoleEntity other)
        {
            return false;
        }

        return Equals(COMPOSITE, other.COMPOSITE)
            && Equals(CHILD_ROLE, other.CHILD_ROLE);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(COMPOSITE, CHILD_ROLE);
    }

}
```

FILE: CompositeRoleEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="CompositeRoleEntity" table="COMPOSITE_ROLE" schema="{{schema}}">
        <composite-id>
            <key-property name="COMPOSITE" type="AnsiString">
                <column name="COMPOSITE" length="36" />
            </key-property>
            <key-property name="CHILD_ROLE" type="AnsiString">
                <column name="CHILD_ROLE" length="36" />
            </key-property>
        </composite-id>
        <many-to-one name="parentRole" class="RoleEntity" column="COMPOSITE" insert="false" update="false" />
        <many-to-one name="childRole" class="RoleEntity" column="CHILD_ROLE" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: CredentialEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class CredentialEntity
{
    public virtual string id { get; set; }

    public virtual int version { get; set; }

    public virtual string? type { get; set; }

    public virtual string? userLabel { get; set; }

    public virtual long? createdDate { get; set; }

    public virtual string? secretData { get; set; }

    public virtual string? credentialData { get; set; }

    public virtual int priority { get; set; }

    public virtual byte[]? salt { get; set; }

    public virtual UserEntity? user { get; set; }

}
```

FILE: CredentialEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="CredentialEntity" table="CREDENTIAL" schema="{{schema}}">
        <id name="id" type="AnsiString">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <version name="version" type="Int32">
            <column name="VERSION" not-null="true" />
        </version>
        <property name="type" column="TYPE" not-null="false" type="AnsiString" length="255" />
        <property name="userLabel" column="USER_LABEL" not-null="false" type="AnsiString" length="255" />
        <property name="createdDate" column="CREATED_DATE" not-null="false" type="Int64" />
        <property name="secretData" column="SECRET_DATA" not-null="false" type="AnsiString" />
        <property name="credentialData" column="CREDENTIAL_DATA" not-null="false" type="AnsiString" />
        <property name="priority" column="PRIORITY" not-null="true" type="Int32" />
        <property name="salt" column="SALT" not-null="false" type="binary" length="16" />
        <many-to-one name="user" class="UserEntity" column="USER_ID" />
    </class>
</hibernate-mapping>
```

FILE: FederatedIdentityEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class FederatedIdentityEntity
{
    public virtual string USER_ID { get; set; }

    public virtual string identityProvider { get; set; }

    public virtual string? realmId { get; set; }

    public virtual string? userId { get; set; }

    public virtual string? userName { get; set; }

    public virtual string? token { get; set; }

    public virtual UserEntity user { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not FederatedIdentityEntity other)
        {
            return false;
        }

        return Equals(USER_ID, other.USER_ID)
            && Equals(identityProvider, other.identityProvider);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(USER_ID, identityProvider);
    }

}
```

FILE: FederatedIdentityEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="FederatedIdentityEntity" table="FEDERATED_IDENTITY" schema="{{schema}}">
        <composite-id>
            <key-property name="USER_ID" type="AnsiString">
                <column name="USER_ID" length="36" />
            </key-property>
            <key-property name="identityProvider" type="AnsiString">
                <column name="IDENTITY_PROVIDER" length="255" />
            </key-property>
        </composite-id>
        <property name="realmId" column="REALM_ID" not-null="false" type="AnsiString" length="36" />
        <property name="userId" column="FEDERATED_USER_ID" not-null="false" type="AnsiString" length="255" />
        <property name="userName" column="FEDERATED_USERNAME" not-null="false" type="AnsiString" length="255" />
        <property name="token" column="TOKEN" not-null="false" type="AnsiString" />
        <many-to-one name="user" class="UserEntity" column="USER_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: GroupAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupAttributeEntity
{
    public virtual string id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public virtual GroupEntity? group { get; set; }

}
```

FILE: GroupAttributeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="GroupAttributeEntity" table="GROUP_ATTRIBUTE" schema="{{schema}}">
        <id name="id" type="AnsiString">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" not-null="true" type="AnsiString" length="255" />
        <property name="value" column="VALUE" not-null="false" type="String" length="255" />
        <many-to-one name="group" class="GroupEntity" column="GROUP_ID" />
    </class>
</hibernate-mapping>
```

FILE: GroupEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class GroupEntity
{
    public virtual string id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string? parentId { get; set; }

    public virtual string? realm { get; set; }

    public virtual int type { get; set; }

    public virtual long? createdTimestamp { get; set; }

    public virtual long? lastModifiedTimestamp { get; set; }

    public virtual string? organizationId { get; set; }

    public virtual IList<GroupAttributeEntity> attributes { get; set; }

}
```

FILE: GroupEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="GroupEntity" table="KEYCLOAK_GROUP" schema="{{schema}}">
        <id name="id" type="AnsiString">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" not-null="false" type="String" length="255" unique-key="SIBLING_NAMES" />
        <property name="description" column="DESCRIPTION" not-null="false" type="String" length="255" />
        <property name="parentId" column="PARENT_GROUP" not-null="true" type="AnsiString" length="36" unique-key="SIBLING_NAMES" />
        <property name="realm" column="REALM_ID" not-null="false" type="AnsiString" length="36" unique-key="SIBLING_NAMES" />
        <property name="type" column="TYPE" not-null="true" type="Int32" />
        <property name="createdTimestamp" column="CREATED_TIMESTAMP" not-null="false" type="Int64" />
        <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" not-null="false" type="Int64" />
        <property name="organizationId" column="ORG_ID" not-null="false" type="AnsiString" length="255" />
        <bag name="attributes" inverse="true">
            <key column="GROUP_ID" />
            <one-to-many class="GroupAttributeEntity" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: GroupRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class GroupRoleMappingEntity
{
    public virtual string GROUP_ID { get; set; }

    public virtual string roleId { get; set; }

    public virtual GroupEntity group { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not GroupRoleMappingEntity other)
        {
            return false;
        }

        return Equals(GROUP_ID, other.GROUP_ID)
            && Equals(roleId, other.roleId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(GROUP_ID, roleId);
    }

}
```

FILE: GroupRoleMappingEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="GroupRoleMappingEntity" table="GROUP_ROLE_MAPPING" schema="{{schema}}">
        <composite-id>
            <key-property name="GROUP_ID" type="AnsiString">
                <column name="GROUP_ID" length="36" />
            </key-property>
            <key-property name="roleId" type="AnsiString">
                <column name="ROLE_ID" length="36" />
            </key-property>
        </composite-id>
        <many-to-one name="group" class="GroupEntity" column="GROUP_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: ProtocolMapperEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class ProtocolMapperEntity
{
    public virtual string id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? protocol { get; set; }

    public virtual string? protocolMapper { get; set; }

    public virtual ClientEntity? client { get; set; }

    public virtual ClientScopeEntity? clientScope { get; set; }

}
```

FILE: ProtocolMapperEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="ProtocolMapperEntity" table="PROTOCOL_MAPPER" schema="{{schema}}">
        <id name="id" type="AnsiString">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" not-null="true" type="AnsiString" length="255" />
        <property name="protocol" column="PROTOCOL" not-null="true" type="AnsiString" length="255" />
        <property name="protocolMapper" column="PROTOCOL_MAPPER_NAME" not-null="true" type="AnsiString" length="255" />
        <many-to-one name="client" class="ClientEntity" column="CLIENT_ID" />
        <many-to-one name="clientScope" class="ClientScopeEntity" column="CLIENT_SCOPE_ID" />
    </class>
</hibernate-mapping>
```

FILE: RoleAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleAttributeEntity
{
    public virtual string id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public virtual RoleEntity? role { get; set; }

}
```

FILE: RoleAttributeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="RoleAttributeEntity" table="ROLE_ATTRIBUTE" schema="{{schema}}">
        <id name="id" type="AnsiString">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" not-null="true" type="AnsiString" length="255" />
        <property name="value" column="VALUE" not-null="false" type="String" length="255" />
        <many-to-one name="role" class="RoleEntity" column="ROLE_ID" />
    </class>
</hibernate-mapping>
```

FILE: RoleEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class RoleEntity
{
    public virtual string id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? description { get; set; }

    public virtual string? realmId { get; set; }

    public virtual bool clientRole { get; set; }

    public virtual string? clientId { get; set; }

    public virtual string? clientRealmConstraint { get; set; }

    public virtual IList<RoleAttributeEntity> attributes { get; set; }

}
```

FILE: RoleEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="RoleEntity" table="KEYCLOAK_ROLE" schema="{{schema}}">
        <id name="id" type="AnsiString">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" not-null="false" type="String" length="255" unique-key="UK_J3RWUVD56ONTGSUHOGM184WW2-2" />
        <property name="description" column="DESCRIPTION" not-null="false" type="String" length="255" />
        <property name="realmId" column="REALM_ID" not-null="false" type="AnsiString" length="255" />
        <property name="clientRole" column="CLIENT_ROLE" not-null="true" type="Boolean" />
        <property name="clientId" column="CLIENT" not-null="false" type="AnsiString" length="36" />
        <property name="clientRealmConstraint" column="CLIENT_REALM_CONSTRAINT" not-null="false" type="AnsiString" length="36" unique-key="UK_J3RWUVD56ONTGSUHOGM184WW2-2" />
        <bag name="attributes" inverse="true">
            <key column="ROLE_ID" />
            <one-to-many class="RoleAttributeEntity" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: UserAttributeEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserAttributeEntity
{
    public virtual string id { get; set; }

    public virtual string? name { get; set; }

    public virtual string? value { get; set; }

    public virtual byte[]? longValueHash { get; set; }

    public virtual byte[]? longValueHashLowerCase { get; set; }

    public virtual string? longValue { get; set; }

    public virtual UserEntity? user { get; set; }

}
```

FILE: UserAttributeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="UserAttributeEntity" table="USER_ATTRIBUTE" schema="{{schema}}">
        <id name="id" type="AnsiString">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="name" column="NAME" not-null="true" type="AnsiString" length="255" />
        <property name="value" column="VALUE" not-null="false" type="String" length="255" />
        <property name="longValueHash" column="LONG_VALUE_HASH" not-null="false" type="binary" length="64" />
        <property name="longValueHashLowerCase" column="LONG_VALUE_HASH_LOWER_CASE" not-null="false" type="binary" length="64" />
        <property name="longValue" column="LONG_VALUE" not-null="false" type="String" />
        <many-to-one name="user" class="UserEntity" column="USER_ID" />
    </class>
</hibernate-mapping>
```

FILE: UserConsentClientScopeEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class UserConsentClientScopeEntity
{
    public virtual string USER_CONSENT_ID { get; set; }

    public virtual string scopeId { get; set; }

    public virtual string parameter { get; set; }

    public virtual UserConsentEntity userConsent { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not UserConsentClientScopeEntity other)
        {
            return false;
        }

        return Equals(USER_CONSENT_ID, other.USER_CONSENT_ID)
            && Equals(scopeId, other.scopeId)
            && Equals(parameter, other.parameter);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(USER_CONSENT_ID, scopeId, parameter);
    }

}
```

FILE: UserConsentClientScopeEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="UserConsentClientScopeEntity" table="USER_CONSENT_CLIENT_SCOPE" schema="{{schema}}">
        <composite-id>
            <key-property name="USER_CONSENT_ID" type="AnsiString">
                <column name="USER_CONSENT_ID" length="36" />
            </key-property>
            <key-property name="scopeId" type="AnsiString">
                <column name="SCOPE_ID" length="36" />
            </key-property>
            <key-property name="parameter" type="AnsiString">
                <column name="PARAMETER" length="255" />
            </key-property>
        </composite-id>
        <many-to-one name="userConsent" class="UserConsentEntity" column="USER_CONSENT_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: UserConsentEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserConsentEntity
{
    public virtual string id { get; set; }

    public virtual string? clientId { get; set; }

    public virtual string? clientStorageProvider { get; set; }

    public virtual string? externalClientId { get; set; }

    public virtual long? createdDate { get; set; }

    public virtual long? lastUpdatedDate { get; set; }

    public virtual UserEntity? user { get; set; }

    public virtual IList<UserConsentClientScopeEntity> grantedClientScopes { get; set; }

}
```

FILE: UserConsentEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="UserConsentEntity" table="USER_CONSENT" schema="{{schema}}">
        <id name="id" type="AnsiString">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="clientId" column="CLIENT_ID" not-null="false" type="AnsiString" length="255" unique-key="UQ_UserConsentEntity_user_clientId,UK_JKUWUVD56ONTGSUHOGM8UEWRT" />
        <property name="clientStorageProvider" column="CLIENT_STORAGE_PROVIDER" not-null="false" type="AnsiString" length="36" unique-key="UK_JKUWUVD56ONTGSUHOGM8UEWRT" />
        <property name="externalClientId" column="EXTERNAL_CLIENT_ID" not-null="false" type="AnsiString" length="255" unique-key="UK_JKUWUVD56ONTGSUHOGM8UEWRT" />
        <property name="createdDate" column="CREATED_DATE" not-null="false" type="Int64" />
        <property name="lastUpdatedDate" column="LAST_UPDATED_DATE" not-null="false" type="Int64" />
        <many-to-one name="user" class="UserEntity" column="USER_ID" unique-key="UQ_UserConsentEntity_user_clientId,UK_JKUWUVD56ONTGSUHOGM8UEWRT" />
        <bag name="grantedClientScopes" inverse="true">
            <key column="USER_CONSENT_ID" />
            <one-to-many class="UserConsentClientScopeEntity" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: UserEntity.cs | CSharpEntity
```csharp
namespace org.keycloak.models.jpa.entities;

public class UserEntity
{
    public virtual string id { get; set; }

    public virtual string? username { get; set; }

    public virtual string? firstName { get; set; }

    public virtual long? createdTimestamp { get; set; }

    public virtual long? lastModifiedTimestamp { get; set; }

    public virtual string? lastName { get; set; }

    public virtual string? email { get; protected set; }

    public virtual bool enabled { get; set; }

    public virtual bool emailVerified { get; set; }

    public virtual string? emailConstraint { get; set; }

    public virtual string? realmId { get; set; }

    public virtual string? federationLink { get; set; }

    public virtual string? serviceAccountClientLink { get; set; }

    public virtual int notBefore { get; set; }

    public virtual IList<UserAttributeEntity> attributes { get; set; }

    public virtual IList<UserRequiredActionEntity> requiredActions { get; set; }

    public virtual IList<CredentialEntity> credentials { get; set; }

    public virtual IList<FederatedIdentityEntity> federatedIdentities { get; set; }

}
```

FILE: UserEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="UserEntity" table="USER_ENTITY" schema="{{schema}}">
        <id name="id" type="AnsiString">
            <column name="ID" length="36" />
            <generator class="assigned" />
        </id>
        <property name="username" column="USERNAME" not-null="false" type="String" length="255" unique-key="UK_RU8TT6T700S9V50BU18WS5HA6" />
        <property name="firstName" column="FIRST_NAME" not-null="false" type="String" length="255" />
        <property name="createdTimestamp" column="CREATED_TIMESTAMP" not-null="false" type="Int64" />
        <property name="lastModifiedTimestamp" column="LAST_MODIFIED_TIMESTAMP" not-null="false" type="Int64" />
        <property name="lastName" column="LAST_NAME" not-null="false" type="String" length="255" />
        <property name="email" column="EMAIL" not-null="false" type="AnsiString" length="255" />
        <property name="enabled" column="ENABLED" not-null="true" type="Boolean" />
        <property name="emailVerified" column="EMAIL_VERIFIED" not-null="true" type="Boolean" />
        <property name="emailConstraint" column="EMAIL_CONSTRAINT" not-null="false" type="AnsiString" length="255" unique-key="UK_DYKN684SL8UP1CRFEI6ECKHD7" />
        <property name="realmId" column="REALM_ID" not-null="false" type="AnsiString" length="255" unique-key="UK_RU8TT6T700S9V50BU18WS5HA6,UK_DYKN684SL8UP1CRFEI6ECKHD7" />
        <property name="federationLink" column="FEDERATION_LINK" not-null="false" type="AnsiString" length="255" />
        <property name="serviceAccountClientLink" column="SERVICE_ACCOUNT_CLIENT_LINK" not-null="false" type="AnsiString" length="255" />
        <property name="notBefore" column="NOT_BEFORE" not-null="true" type="Int32" />
        <bag name="attributes" inverse="true">
            <key column="USER_ID" />
            <one-to-many class="UserAttributeEntity" />
        </bag>
        <bag name="requiredActions" inverse="true">
            <key column="USER_ID" />
            <one-to-many class="UserRequiredActionEntity" />
        </bag>
        <bag name="credentials" inverse="true">
            <key column="USER_ID" />
            <one-to-many class="CredentialEntity" />
        </bag>
        <bag name="federatedIdentities" inverse="true">
            <key column="USER_ID" />
            <one-to-many class="FederatedIdentityEntity" />
        </bag>
    </class>
</hibernate-mapping>
```

FILE: UserGroupMembershipEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class UserGroupMembershipEntity
{
    public virtual string USER_ID { get; set; }

    public virtual string groupId { get; set; }

    public virtual string? membershipType { get; set; }

    public virtual UserEntity user { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not UserGroupMembershipEntity other)
        {
            return false;
        }

        return Equals(USER_ID, other.USER_ID)
            && Equals(groupId, other.groupId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(USER_ID, groupId);
    }

}
```

FILE: UserGroupMembershipEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="UserGroupMembershipEntity" table="USER_GROUP_MEMBERSHIP" schema="{{schema}}">
        <composite-id>
            <key-property name="USER_ID" type="AnsiString">
                <column name="USER_ID" length="36" />
            </key-property>
            <key-property name="groupId" type="AnsiString">
                <column name="GROUP_ID" length="36" />
            </key-property>
        </composite-id>
        <property name="membershipType" column="MEMBERSHIP_TYPE" not-null="true" type="AnsiString" length="255" />
        <many-to-one name="user" class="UserEntity" column="USER_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: UserRequiredActionEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class UserRequiredActionEntity
{
    public virtual string USER_ID { get; set; }

    public virtual string action { get; set; }

    public virtual UserEntity user { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not UserRequiredActionEntity other)
        {
            return false;
        }

        return Equals(USER_ID, other.USER_ID)
            && Equals(action, other.action);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(USER_ID, action);
    }

}
```

FILE: UserRequiredActionEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="UserRequiredActionEntity" table="USER_REQUIRED_ACTION" schema="{{schema}}">
        <composite-id>
            <key-property name="USER_ID" type="AnsiString">
                <column name="USER_ID" length="36" />
            </key-property>
            <key-property name="action" type="AnsiString">
                <column name="REQUIRED_ACTION" length="255" />
            </key-property>
        </composite-id>
        <many-to-one name="user" class="UserEntity" column="USER_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: UserRoleMappingEntity.cs | CSharpEntity
```csharp
using System;

namespace org.keycloak.models.jpa.entities;

[Serializable]
public class UserRoleMappingEntity
{
    public virtual string USER_ID { get; set; }

    public virtual string roleId { get; set; }

    public virtual UserEntity user { get; set; }

    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (obj is not UserRoleMappingEntity other)
        {
            return false;
        }

        return Equals(USER_ID, other.USER_ID)
            && Equals(roleId, other.roleId);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(USER_ID, roleId);
    }

}
```

FILE: UserRoleMappingEntity.hbm.xml | XML
```xml
<?xml version="1.0" encoding="utf-8" ?>
<hibernate-mapping xmlns="urn:nhibernate-mapping-2.2" namespace="org.keycloak.models.jpa.entities">
    <class name="UserRoleMappingEntity" table="USER_ROLE_MAPPING" schema="{{schema}}">
        <composite-id>
            <key-property name="USER_ID" type="AnsiString">
                <column name="USER_ID" length="36" />
            </key-property>
            <key-property name="roleId" type="AnsiString">
                <column name="ROLE_ID" length="255" />
            </key-property>
        </composite-id>
        <many-to-one name="user" class="UserEntity" column="USER_ID" insert="false" update="false" />
    </class>
</hibernate-mapping>
```

FILE: GetClientByIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdQuery
{
public static IQuery GetClientById(ISession session, string id, string realm)
{
    return session.CreateQuery(
        """
        from ClientEntity client
        where client.id = :id and client.realmId = :realm
        """)
        .SetParameter("id", id)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery.hql | HqlQuery
```hql
from ClientEntity client
where client.id = :id and client.realmId = :realm
```

FILE: GetClientByIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientByIdLinqQuery
{
public static IQueryable<ClientEntity> GetClientById(ISession session, string id, string realm)
{
    return session.Query<ClientEntity>()
        .Where(client => client.id == id && client.realmId == realm);
}
}
```

FILE: GetAlwaysDisplayInConsoleClientsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsQuery
{
public static IQuery GetAlwaysDisplayInConsoleClients(ISession session, string realm)
{
    return session.CreateQuery(
        """
        select client.id
        from ClientEntity client
        where client.alwaysDisplayInConsole = true and client.realmId = :realm
        order by client.clientId asc
        """)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery2.hql | HqlQuery
```hql
select client.id
from ClientEntity client
where client.alwaysDisplayInConsole = true and client.realmId = :realm
order by client.clientId asc
```

FILE: GetAlwaysDisplayInConsoleClientsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetAlwaysDisplayInConsoleClientsLinqQuery
{
public static IQueryable GetAlwaysDisplayInConsoleClients(ISession session, string realm)
{
    return session.Query<ClientEntity>()
        .Where(client => client.alwaysDisplayInConsole == true && client.realmId == realm)
        .OrderBy(client => client.clientId)
        .Select(client => new { id = client.id });
}
}
```

FILE: FindClientIdByClientIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdQuery
{
public static IQuery FindClientIdByClientId(ISession session, string clientId, string realm)
{
    return session.CreateQuery(
        """
        select client.id
        from ClientEntity client
        where client.clientId = :clientId and client.realmId = :realm
        """)
        .SetParameter("clientId", clientId)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery3.hql | HqlQuery
```hql
select client.id
from ClientEntity client
where client.clientId = :clientId and client.realmId = :realm
```

FILE: FindClientIdByClientIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindClientIdByClientIdLinqQuery
{
public static IQueryable FindClientIdByClientId(ISession session, string clientId, string realm)
{
    return session.Query<ClientEntity>()
        .Where(client => client.clientId == clientId && client.realmId == realm)
        .Select(client => new { id = client.id });
}
}
```

FILE: FindClientByClientIdQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdQuery
{
public static IQuery FindClientByClientId(ISession session, string clientId, string realm)
{
    return session.CreateQuery(
        """
        from ClientEntity client
        where client.clientId = :clientId and client.realmId = :realm
        """)
        .SetParameter("clientId", clientId)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery4.hql | HqlQuery
```hql
from ClientEntity client
where client.clientId = :clientId and client.realmId = :realm
```

FILE: FindClientByClientIdLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindClientByClientIdLinqQuery
{
public static IQueryable<ClientEntity> FindClientByClientId(ISession session, string clientId, string realm)
{
    return session.Query<ClientEntity>()
        .Where(client => client.clientId == clientId && client.realmId == realm);
}
}
```

FILE: ClientScopeClientMappingIdsByClientQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientQuery
{
public static IQuery ClientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
{
    return session.CreateQuery(
        """
        select m.clientScopeId
        from ClientScopeClientMappingEntity m
        where m.clientId = :clientId and m.defaultScope = :defaultScope
        """)
        .SetParameter("clientId", clientId)
        .SetParameter("defaultScope", defaultScope);
}
}
```

FILE: HqlQuery5.hql | HqlQuery
```hql
select m.clientScopeId
from ClientScopeClientMappingEntity m
where m.clientId = :clientId and m.defaultScope = :defaultScope
```

FILE: ClientScopeClientMappingIdsByClientLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class ClientScopeClientMappingIdsByClientLinqQuery
{
public static IQueryable ClientScopeClientMappingIdsByClient(ISession session, string clientId, bool defaultScope)
{
    return session.Query<ClientScopeClientMappingEntity>()
        .Where(m => m.clientId == clientId && m.defaultScope == defaultScope)
        .Select(m => new { clientScopeId = m.clientScopeId });
}
}
```

FILE: GetClientScopeIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsQuery
{
public static IQuery GetClientScopeIds(ISession session, string realm)
{
    return session.CreateQuery(
        """
        select scope.id
        from ClientScopeEntity scope
        where scope.realmId = :realm
        """)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery6.hql | HqlQuery
```hql
select scope.id
from ClientScopeEntity scope
where scope.realmId = :realm
```

FILE: GetClientScopeIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopeIdsLinqQuery
{
public static IQueryable GetClientScopeIds(ISession session, string realm)
{
    return session.Query<ClientScopeEntity>()
        .Where(scope => scope.realmId == realm)
        .Select(scope => new { id = scope.id });
}
}
```

FILE: GetClientScopesByProtocolQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolQuery
{
public static IQuery GetClientScopesByProtocol(ISession session, string realm, string protocol)
{
    return session.CreateQuery(
        """
        from ClientScopeEntity S
        where S.realmId = :realm and S.protocol = :protocol
        """)
        .SetParameter("realm", realm)
        .SetParameter("protocol", protocol);
}
}
```

FILE: HqlQuery7.hql | HqlQuery
```hql
from ClientScopeEntity S
where S.realmId = :realm and S.protocol = :protocol
```

FILE: GetClientScopesByProtocolLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientScopesByProtocolLinqQuery
{
public static IQueryable<ClientScopeEntity> GetClientScopesByProtocol(ISession session, string realm, string protocol)
{
    return session.Query<ClientScopeEntity>()
        .Where(S => S.realmId == realm && S.protocol == protocol);
}
}
```

FILE: CredentialByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserQuery
{
public static IQuery CredentialByUser(ISession session, string userId)
{
    return session.CreateQuery(
        """
        from CredentialEntity cred
        where exists (from UserEntity u where cred.user.id = u.id and u.id = :userId)
        order by cred.priority asc
        """)
        .SetParameter("userId", userId);
}
}
```

FILE: HqlQuery8.hql | HqlQuery
```hql
from CredentialEntity cred
where exists (from UserEntity u where cred.user.id = u.id and u.id = :userId)
order by cred.priority asc
```

FILE: CredentialByUserLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class CredentialByUserLinqQuery
{
public static IQueryable<CredentialEntity> CredentialByUser(ISession session, string userId)
{
    return session.Query<CredentialEntity>()
        .Where(cred => session.Query<UserEntity>().Where(u => cred.user.id == u.id && u.id == userId).Any())
        .OrderBy(cred => cred.priority);
}
}
```

FILE: FindFederatedIdentityByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserQuery
{
public static IQuery FindFederatedIdentityByUser(ISession session, string userId)
{
    return session.CreateQuery(
        """
        from FederatedIdentityEntity link
        where link.USER_ID = :userId
        """)
        .SetParameter("userId", userId);
}
}
```

FILE: HqlQuery9.hql | HqlQuery
```hql
from FederatedIdentityEntity link
where link.USER_ID = :userId
```

FILE: FindFederatedIdentityByUserLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserLinqQuery
{
public static IQueryable<FederatedIdentityEntity> FindFederatedIdentityByUser(ISession session, string userId)
{
    return session.Query<FederatedIdentityEntity>()
        .Where(link => link.USER_ID == userId);
}
}
```

FILE: FindFederatedIdentityByUserAndProviderQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderQuery
{
public static IQuery FindFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
{
    return session.CreateQuery(
        """
        from FederatedIdentityEntity link
        where link.USER_ID = :userId and link.identityProvider = :identityProvider
        """)
        .SetParameter("userId", userId)
        .SetParameter("identityProvider", identityProvider);
}
}
```

FILE: HqlQuery10.hql | HqlQuery
```hql
from FederatedIdentityEntity link
where link.USER_ID = :userId and link.identityProvider = :identityProvider
```

FILE: FindFederatedIdentityByUserAndProviderLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindFederatedIdentityByUserAndProviderLinqQuery
{
public static IQueryable<FederatedIdentityEntity> FindFederatedIdentityByUserAndProvider(ISession session, string userId, string identityProvider)
{
    return session.Query<FederatedIdentityEntity>()
        .Where(link => link.USER_ID == userId && link.identityProvider == identityProvider);
}
}
```

FILE: FindUserByFederatedIdentityAndRealmQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmQuery
{
public static IQuery FindUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
{
    return session.CreateQuery(
        """
        from UserEntity u
        where exists (from FederatedIdentityEntity link where link.USER_ID = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
        """)
        .SetParameter("realmId", realmId)
        .SetParameter("identityProvider", identityProvider)
        .SetParameter("userId", userId);
}
}
```

FILE: HqlQuery11.hql | HqlQuery
```hql
from UserEntity u
where exists (from FederatedIdentityEntity link where link.USER_ID = u.id and link.realmId = :realmId and link.identityProvider = :identityProvider and link.userId = :userId)
```

FILE: FindUserByFederatedIdentityAndRealmLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class FindUserByFederatedIdentityAndRealmLinqQuery
{
public static IQueryable<UserEntity> FindUserByFederatedIdentityAndRealm(ISession session, string realmId, string identityProvider, string userId)
{
    return session.Query<UserEntity>()
        .Where(u => session.Query<FederatedIdentityEntity>().Where(link => link.USER_ID == u.id && link.realmId == realmId && link.identityProvider == identityProvider && link.userId == userId).Any());
}
}
```

FILE: GetGroupAttributesByNameAndValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueQuery
{
public static IQuery GetGroupAttributesByNameAndValue(ISession session, string name, string value)
{
    return session.CreateQuery(
        """
        from GroupAttributeEntity attr
        where attr.name = :name and attr.value = :value
        """)
        .SetParameter("name", name)
        .SetParameter("value", value);
}
}
```

FILE: HqlQuery12.hql | HqlQuery
```hql
from GroupAttributeEntity attr
where attr.name = :name and attr.value = :value
```

FILE: GetGroupAttributesByNameAndValueLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupAttributesByNameAndValueLinqQuery
{
public static IQueryable<GroupAttributeEntity> GetGroupAttributesByNameAndValue(ISession session, string name, string value)
{
    return session.Query<GroupAttributeEntity>()
        .Where(attr => attr.name == name && attr.value == value);
}
}
```

FILE: GetGroupIdsByParentQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentQuery
{
public static IQuery GetGroupIdsByParent(ISession session, string realm, string parent)
{
    return session.CreateQuery(
        """
        select u.id
        from GroupEntity u
        where u.realm = :realm and u.type = 0 and u.parentId = :parent
        order by u.name asc
        """)
        .SetParameter("realm", realm)
        .SetParameter("parent", parent);
}
}
```

FILE: HqlQuery13.hql | HqlQuery
```hql
select u.id
from GroupEntity u
where u.realm = :realm and u.type = 0 and u.parentId = :parent
order by u.name asc
```

FILE: GetGroupIdsByParentLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetGroupIdsByParentLinqQuery
{
public static IQueryable GetGroupIdsByParent(ISession session, string realm, string parent)
{
    return session.Query<GroupEntity>()
        .Where(u => u.realm == realm && u.type == 0 && u.parentId == parent)
        .OrderBy(u => u.name)
        .Select(u => new { id = u.id });
}
}
```

FILE: GetChildGroupIdsByParentIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsQuery
{
public static IQuery GetChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
{
    return session.CreateQuery(
        """
        select g.id
        from GroupEntity g
        where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
        """)
        .SetParameter("realm", realm)
        .SetParameterList("parentIds", parentIds);
}
}
```

FILE: HqlQuery14.hql | HqlQuery
```hql
select g.id
from GroupEntity g
where g.realm = :realm and g.type = 0 and g.parentId in (:parentIds)
```

FILE: GetChildGroupIdsByParentIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetChildGroupIdsByParentIdsLinqQuery
{
public static IQueryable GetChildGroupIdsByParentIds(ISession session, string realm, IEnumerable<string> parentIds)
{
    return session.Query<GroupEntity>()
        .Where(g => g.realm == realm && g.type == 0 && parentIds.Contains(g.parentId))
        .Select(g => new { id = g.id });
}
}
```

FILE: GroupHasRoleQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleQuery
{
public static IQuery GroupHasRole(ISession session, string groupId, string roleId)
{
    return session.CreateQuery(
        """
        from GroupRoleMappingEntity m
        where m.GROUP_ID = :groupId and m.roleId = :roleId
        """)
        .SetParameter("groupId", groupId)
        .SetParameter("roleId", roleId);
}
}
```

FILE: HqlQuery15.hql | HqlQuery
```hql
from GroupRoleMappingEntity m
where m.GROUP_ID = :groupId and m.roleId = :roleId
```

FILE: GroupHasRoleLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GroupHasRoleLinqQuery
{
public static IQueryable<GroupRoleMappingEntity> GroupHasRole(ISession session, string groupId, string roleId)
{
    return session.Query<GroupRoleMappingEntity>()
        .Where(m => m.GROUP_ID == groupId && m.roleId == roleId);
}
}
```

FILE: GroupRoleMappingsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsQuery
{
public static IQuery GroupRoleMappings(ISession session, string groupId)
{
    return session.CreateQuery(
        """
        from GroupRoleMappingEntity m
        where m.GROUP_ID = :groupId
        """)
        .SetParameter("groupId", groupId);
}
}
```

FILE: HqlQuery16.hql | HqlQuery
```hql
from GroupRoleMappingEntity m
where m.GROUP_ID = :groupId
```

FILE: GroupRoleMappingsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingsLinqQuery
{
public static IQueryable<GroupRoleMappingEntity> GroupRoleMappings(ISession session, string groupId)
{
    return session.Query<GroupRoleMappingEntity>()
        .Where(m => m.GROUP_ID == groupId);
}
}
```

FILE: GroupRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsQuery
{
public static IQuery GroupRoleMappingIds(ISession session, string groupId)
{
    return session.CreateQuery(
        """
        select m.roleId
        from GroupRoleMappingEntity m
        where m.GROUP_ID = :groupId
        """)
        .SetParameter("groupId", groupId);
}
}
```

FILE: HqlQuery17.hql | HqlQuery
```hql
select m.roleId
from GroupRoleMappingEntity m
where m.GROUP_ID = :groupId
```

FILE: GroupRoleMappingIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GroupRoleMappingIdsLinqQuery
{
public static IQueryable GroupRoleMappingIds(ISession session, string groupId)
{
    return session.Query<GroupRoleMappingEntity>()
        .Where(m => m.GROUP_ID == groupId)
        .Select(m => new { roleId = m.roleId });
}
}
```

FILE: GetClientRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesQuery
{
public static IQuery GetClientRoles(ISession session, string client)
{
    return session.CreateQuery(
        """
        from RoleEntity role
        where role.clientId = :client
        order by role.name asc
        """)
        .SetParameter("client", client);
}
}
```

FILE: HqlQuery18.hql | HqlQuery
```hql
from RoleEntity role
where role.clientId = :client
order by role.name asc
```

FILE: GetClientRolesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRolesLinqQuery
{
public static IQueryable<RoleEntity> GetClientRoles(ISession session, string client)
{
    return session.Query<RoleEntity>()
        .Where(role => role.clientId == client)
        .OrderBy(role => role.name);
}
}
```

FILE: GetClientRoleIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsQuery
{
public static IQuery GetClientRoleIds(ISession session, string client)
{
    return session.CreateQuery(
        """
        select role.id
        from RoleEntity role
        where role.clientId = :client
        """)
        .SetParameter("client", client);
}
}
```

FILE: HqlQuery19.hql | HqlQuery
```hql
select role.id
from RoleEntity role
where role.clientId = :client
```

FILE: GetClientRoleIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdsLinqQuery
{
public static IQueryable GetClientRoleIds(ISession session, string client)
{
    return session.Query<RoleEntity>()
        .Where(role => role.clientId == client)
        .Select(role => new { id = role.id });
}
}
```

FILE: GetClientRoleByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameQuery
{
public static IQuery GetClientRoleByName(ISession session, string name, string client)
{
    return session.CreateQuery(
        """
        from RoleEntity role
        where role.name = :name and role.clientId = :client
        """)
        .SetParameter("name", name)
        .SetParameter("client", client);
}
}
```

FILE: HqlQuery20.hql | HqlQuery
```hql
from RoleEntity role
where role.name = :name and role.clientId = :client
```

FILE: GetClientRoleByNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleByNameLinqQuery
{
public static IQueryable<RoleEntity> GetClientRoleByName(ISession session, string name, string client)
{
    return session.Query<RoleEntity>()
        .Where(role => role.name == name && role.clientId == client);
}
}
```

FILE: GetClientRoleIdByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameQuery
{
public static IQuery GetClientRoleIdByName(ISession session, string name, string client)
{
    return session.CreateQuery(
        """
        select role.id
        from RoleEntity role
        where role.name = :name and role.clientId = :client
        """)
        .SetParameter("name", name)
        .SetParameter("client", client);
}
}
```

FILE: HqlQuery21.hql | HqlQuery
```hql
select role.id
from RoleEntity role
where role.name = :name and role.clientId = :client
```

FILE: GetClientRoleIdByNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetClientRoleIdByNameLinqQuery
{
public static IQueryable GetClientRoleIdByName(ISession session, string name, string client)
{
    return session.Query<RoleEntity>()
        .Where(role => role.name == name && role.clientId == client)
        .Select(role => new { id = role.id });
}
}
```

FILE: SearchForClientRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesQuery
{
public static IQuery SearchForClientRoles(ISession session, string client, string search)
{
    return session.CreateQuery(
        """
        from RoleEntity role
        where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search)
        order by role.name asc
        """)
        .SetParameter("client", client)
        .SetParameter("search", search);
}
}
```

FILE: HqlQuery22.hql | HqlQuery
```hql
from RoleEntity role
where role.clientId = :client and (lower(role.name) like :search or lower(role.description) like :search)
order by role.name asc
```

FILE: SearchForClientRolesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class SearchForClientRolesLinqQuery
{
public static IQueryable<RoleEntity> SearchForClientRoles(ISession session, string client, string search)
{
    return session.Query<RoleEntity>()
        .Where(role => role.clientId == client && (role.name.ToLower().Like(search) || role.description.ToLower().Like(search)))
        .OrderBy(role => role.name);
}
}
```

FILE: GetRealmRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesQuery
{
public static IQuery GetRealmRoles(ISession session, string realm)
{
    return session.CreateQuery(
        """
        from RoleEntity role
        where role.clientRole = false and role.realmId = :realm
        order by role.name asc
        """)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery23.hql | HqlQuery
```hql
from RoleEntity role
where role.clientRole = false and role.realmId = :realm
order by role.name asc
```

FILE: GetRealmRolesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRolesLinqQuery
{
public static IQueryable<RoleEntity> GetRealmRoles(ISession session, string realm)
{
    return session.Query<RoleEntity>()
        .Where(role => role.clientRole == false && role.realmId == realm)
        .OrderBy(role => role.name);
}
}
```

FILE: GetRealmRoleIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsQuery
{
public static IQuery GetRealmRoleIds(ISession session, string realm)
{
    return session.CreateQuery(
        """
        select role.id
        from RoleEntity role
        where role.clientRole = false and role.realmId = :realm
        """)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery24.hql | HqlQuery
```hql
select role.id
from RoleEntity role
where role.clientRole = false and role.realmId = :realm
```

FILE: GetRealmRoleIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdsLinqQuery
{
public static IQueryable GetRealmRoleIds(ISession session, string realm)
{
    return session.Query<RoleEntity>()
        .Where(role => role.clientRole == false && role.realmId == realm)
        .Select(role => new { id = role.id });
}
}
```

FILE: GetRealmRoleByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameQuery
{
public static IQuery GetRealmRoleByName(ISession session, string name, string realm)
{
    return session.CreateQuery(
        """
        from RoleEntity role
        where role.clientRole = false and role.name = :name and role.realmId = :realm
        """)
        .SetParameter("name", name)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery25.hql | HqlQuery
```hql
from RoleEntity role
where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: GetRealmRoleByNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleByNameLinqQuery
{
public static IQueryable<RoleEntity> GetRealmRoleByName(ISession session, string name, string realm)
{
    return session.Query<RoleEntity>()
        .Where(role => role.clientRole == false && role.name == name && role.realmId == realm);
}
}
```

FILE: GetRealmRoleIdByNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameQuery
{
public static IQuery GetRealmRoleIdByName(ISession session, string name, string realm)
{
    return session.CreateQuery(
        """
        select role.id
        from RoleEntity role
        where role.clientRole = false and role.name = :name and role.realmId = :realm
        """)
        .SetParameter("name", name)
        .SetParameter("realm", realm);
}
}
```

FILE: HqlQuery26.hql | HqlQuery
```hql
select role.id
from RoleEntity role
where role.clientRole = false and role.name = :name and role.realmId = :realm
```

FILE: GetRealmRoleIdByNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmRoleIdByNameLinqQuery
{
public static IQueryable GetRealmRoleIdByName(ISession session, string name, string realm)
{
    return session.Query<RoleEntity>()
        .Where(role => role.clientRole == false && role.name == name && role.realmId == realm)
        .Select(role => new { id = role.id });
}
}
```

FILE: SearchForRealmRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesQuery
{
public static IQuery SearchForRealmRoles(ISession session, string realm, string search)
{
    return session.CreateQuery(
        """
        from RoleEntity role
        where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search)
        order by role.name asc
        """)
        .SetParameter("realm", realm)
        .SetParameter("search", search);
}
}
```

FILE: HqlQuery27.hql | HqlQuery
```hql
from RoleEntity role
where role.clientRole = false and role.realmId = :realm and (lower(role.name) like :search or lower(role.description) like :search)
order by role.name asc
```

FILE: SearchForRealmRolesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class SearchForRealmRolesLinqQuery
{
public static IQueryable<RoleEntity> SearchForRealmRoles(ISession session, string realm, string search)
{
    return session.Query<RoleEntity>()
        .Where(role => role.clientRole == false && role.realmId == realm && (role.name.ToLower().Like(search) || role.description.ToLower().Like(search)))
        .OrderBy(role => role.name);
}
}
```

FILE: GetRoleIdsFromIdListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListQuery
{
public static IQuery GetRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
{
    return session.CreateQuery(
        """
        select role.id
        from RoleEntity role
        where role.realmId = :realm and role.id in (:ids)
        order by role.name asc
        """)
        .SetParameter("realm", realm)
        .SetParameterList("ids", ids);
}
}
```

FILE: HqlQuery28.hql | HqlQuery
```hql
select role.id
from RoleEntity role
where role.realmId = :realm and role.id in (:ids)
order by role.name asc
```

FILE: GetRoleIdsFromIdListLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsFromIdListLinqQuery
{
public static IQueryable GetRoleIdsFromIdList(ISession session, string realm, IEnumerable<string> ids)
{
    return session.Query<RoleEntity>()
        .Where(role => role.realmId == realm && ids.Contains(role.id))
        .OrderBy(role => role.name)
        .Select(role => new { id = role.id });
}
}
```

FILE: GetRoleIdsByNameContainingFromIdListQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListQuery
{
public static IQuery GetRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
{
    return session.CreateQuery(
        """
        select role.id
        from RoleEntity role
        where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids)
        order by role.name asc
        """)
        .SetParameter("realm", realm)
        .SetParameter("search", search)
        .SetParameterList("ids", ids);
}
}
```

FILE: HqlQuery29.hql | HqlQuery
```hql
select role.id
from RoleEntity role
where role.realmId = :realm and lower(role.name) like lower(concat('%', :search, '%')) and role.id in (:ids)
order by role.name asc
```

FILE: GetRoleIdsByNameContainingFromIdListLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRoleIdsByNameContainingFromIdListLinqQuery
{
public static IQueryable GetRoleIdsByNameContainingFromIdList(ISession session, string realm, string search, IEnumerable<string> ids)
{
    return session.Query<RoleEntity>()
        .Where(role => role.realmId == realm && role.name.ToLower().Like(("%" + search + "%").ToLower()) && ids.Contains(role.id))
        .OrderBy(role => role.name)
        .Select(role => new { id = role.id });
}
}
```

FILE: GetChildRolesQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesQuery
{
public static IQuery GetChildRoles(ISession session, string parentRoleId)
{
    return session.CreateQuery(
        """
        select distinct r
        from RoleEntity r
            inner join CompositeRoleEntity c with r.id = c.CHILD_ROLE
        where c.COMPOSITE = :parentRoleId
        """)
        .SetParameter("parentRoleId", parentRoleId);
}
}
```

FILE: HqlQuery30.hql | HqlQuery
```hql
select distinct r
from RoleEntity r
    inner join CompositeRoleEntity c with r.id = c.CHILD_ROLE
where c.COMPOSITE = :parentRoleId
```

FILE: GetChildRolesLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesLinqQuery
{
public static IQueryable<RoleEntity> GetChildRoles(ISession session, string parentRoleId)
{
    return session.Query<RoleEntity>()
        .Join(session.Query<CompositeRoleEntity>(), r => r.id, c => c.CHILD_ROLE, (r, c) => new { r, c })
        .Where(t => t.c.COMPOSITE == parentRoleId)
        .Select(t => t.r)
        .Distinct();
}
}
```

FILE: GetChildRolesFromParentIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsQuery
{
public static IQuery GetChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
{
    return session.CreateQuery(
        """
        select distinct r
        from RoleEntity r
            inner join CompositeRoleEntity c with r.id = c.CHILD_ROLE
        where c.COMPOSITE in (:parentRoleIds)
        """)
        .SetParameterList("parentRoleIds", parentRoleIds);
}
}
```

FILE: HqlQuery31.hql | HqlQuery
```hql
select distinct r
from RoleEntity r
    inner join CompositeRoleEntity c with r.id = c.CHILD_ROLE
where c.COMPOSITE in (:parentRoleIds)
```

FILE: GetChildRolesFromParentIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetChildRolesFromParentIdsLinqQuery
{
public static IQueryable<RoleEntity> GetChildRolesFromParentIds(ISession session, IEnumerable<string> parentRoleIds)
{
    return session.Query<RoleEntity>()
        .Join(session.Query<CompositeRoleEntity>(), r => r.id, c => c.CHILD_ROLE, (r, c) => new { r, c })
        .Where(t => parentRoleIds.Contains(t.c.COMPOSITE))
        .Select(t => t.r)
        .Distinct();
}
}
```

FILE: UserConsentByUserAndClientQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientQuery
{
public static IQuery UserConsentByUserAndClient(ISession session, string userId, string clientId)
{
    return session.CreateQuery(
        """
        from UserConsentEntity consent
        where consent.user.id = :userId and consent.clientId = :clientId
        """)
        .SetParameter("userId", userId)
        .SetParameter("clientId", clientId);
}
}
```

FILE: HqlQuery32.hql | HqlQuery
```hql
from UserConsentEntity consent
where consent.user.id = :userId and consent.clientId = :clientId
```

FILE: UserConsentByUserAndClientLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndClientLinqQuery
{
public static IQueryable<UserConsentEntity> UserConsentByUserAndClient(ISession session, string userId, string clientId)
{
    return session.Query<UserConsentEntity>()
        .Where(consent => consent.user.id == userId && consent.clientId == clientId);
}
}
```

FILE: UserConsentByUserAndExternalClientQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientQuery
{
public static IQuery UserConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
{
    return session.CreateQuery(
        """
        from UserConsentEntity consent
        where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
        """)
        .SetParameter("userId", userId)
        .SetParameter("clientStorageProvider", clientStorageProvider)
        .SetParameter("externalClientId", externalClientId);
}
}
```

FILE: HqlQuery33.hql | HqlQuery
```hql
from UserConsentEntity consent
where consent.user.id = :userId and consent.clientStorageProvider = :clientStorageProvider and consent.externalClientId = :externalClientId
```

FILE: UserConsentByUserAndExternalClientLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentByUserAndExternalClientLinqQuery
{
public static IQueryable<UserConsentEntity> UserConsentByUserAndExternalClient(ISession session, string userId, string clientStorageProvider, string externalClientId)
{
    return session.Query<UserConsentEntity>()
        .Where(consent => consent.user.id == userId && consent.clientStorageProvider == clientStorageProvider && consent.externalClientId == externalClientId);
}
}
```

FILE: UserConsentsByUserQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserQuery
{
public static IQuery UserConsentsByUser(ISession session, string userId)
{
    return session.CreateQuery(
        """
        from UserConsentEntity consent
        where consent.user.id = :userId
        """)
        .SetParameter("userId", userId);
}
}
```

FILE: HqlQuery34.hql | HqlQuery
```hql
from UserConsentEntity consent
where consent.user.id = :userId
```

FILE: UserConsentsByUserLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserConsentsByUserLinqQuery
{
public static IQueryable<UserConsentEntity> UserConsentsByUser(ISession session, string userId)
{
    return session.Query<UserConsentEntity>()
        .Where(consent => consent.user.id == userId);
}
}
```

FILE: GetRealmUserByUsernameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameQuery
{
public static IQuery GetRealmUserByUsername(ISession session, string username, string realmId)
{
    return session.CreateQuery(
        """
        from UserEntity u
        where u.username = :username and u.realmId = :realmId
        """)
        .SetParameter("username", username)
        .SetParameter("realmId", realmId);
}
}
```

FILE: HqlQuery35.hql | HqlQuery
```hql
from UserEntity u
where u.username = :username and u.realmId = :realmId
```

FILE: GetRealmUserByUsernameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByUsernameLinqQuery
{
public static IQueryable<UserEntity> GetRealmUserByUsername(ISession session, string username, string realmId)
{
    return session.Query<UserEntity>()
        .Where(u => u.username == username && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByEmailQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailQuery
{
public static IQuery GetRealmUserByEmail(ISession session, string email, string realmId)
{
    return session.CreateQuery(
        """
        from UserEntity u
        where u.email = :email and u.realmId = :realmId
        """)
        .SetParameter("email", email)
        .SetParameter("realmId", realmId);
}
}
```

FILE: HqlQuery36.hql | HqlQuery
```hql
from UserEntity u
where u.email = :email and u.realmId = :realmId
```

FILE: GetRealmUserByEmailLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByEmailLinqQuery
{
public static IQueryable<UserEntity> GetRealmUserByEmail(ISession session, string email, string realmId)
{
    return session.Query<UserEntity>()
        .Where(u => u.email == email && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByLastNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameQuery
{
public static IQuery GetRealmUserByLastName(ISession session, string lastName, string realmId)
{
    return session.CreateQuery(
        """
        from UserEntity u
        where u.lastName = :lastName and u.realmId = :realmId
        """)
        .SetParameter("lastName", lastName)
        .SetParameter("realmId", realmId);
}
}
```

FILE: HqlQuery37.hql | HqlQuery
```hql
from UserEntity u
where u.lastName = :lastName and u.realmId = :realmId
```

FILE: GetRealmUserByLastNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByLastNameLinqQuery
{
public static IQueryable<UserEntity> GetRealmUserByLastName(ISession session, string lastName, string realmId)
{
    return session.Query<UserEntity>()
        .Where(u => u.lastName == lastName && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByFirstLastNameQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameQuery
{
public static IQuery GetRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
{
    return session.CreateQuery(
        """
        from UserEntity u
        where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
        """)
        .SetParameter("first", first)
        .SetParameter("last", last)
        .SetParameter("realmId", realmId);
}
}
```

FILE: HqlQuery38.hql | HqlQuery
```hql
from UserEntity u
where u.firstName = :first and u.lastName = :last and u.realmId = :realmId
```

FILE: GetRealmUserByFirstLastNameLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByFirstLastNameLinqQuery
{
public static IQueryable<UserEntity> GetRealmUserByFirstLastName(ISession session, string first, string last, string realmId)
{
    return session.Query<UserEntity>()
        .Where(u => u.firstName == first && u.lastName == last && u.realmId == realmId);
}
}
```

FILE: GetRealmUserByServiceAccountQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountQuery
{
public static IQuery GetRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
{
    return session.CreateQuery(
        """
        from UserEntity u
        where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
        """)
        .SetParameter("clientInternalId", clientInternalId)
        .SetParameter("realmId", realmId);
}
}
```

FILE: HqlQuery39.hql | HqlQuery
```hql
from UserEntity u
where u.serviceAccountClientLink = :clientInternalId and u.realmId = :realmId
```

FILE: GetRealmUserByServiceAccountLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUserByServiceAccountLinqQuery
{
public static IQueryable<UserEntity> GetRealmUserByServiceAccount(ISession session, string clientInternalId, string realmId)
{
    return session.Query<UserEntity>()
        .Where(u => u.serviceAccountClientLink == clientInternalId && u.realmId == realmId);
}
}
```

FILE: GetRealmUsersByAttributeNameAndValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueQuery
{
public static IQuery GetRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
{
    return session.CreateQuery(
        """
        select distinct u
        from UserEntity u
            inner join UserAttributeEntity attr with attr.user = u
        where u.realmId = :realmId and attr.name = :name and attr.value = :value
        """)
        .SetParameter("realmId", realmId)
        .SetParameter("name", name)
        .SetParameter("value", value);
}
}
```

FILE: HqlQuery40.hql | HqlQuery
```hql
select distinct u
from UserEntity u
    inner join UserAttributeEntity attr with attr.user = u
where u.realmId = :realmId and attr.name = :name and attr.value = :value
```

FILE: GetRealmUsersByAttributeNameAndValueLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndValueLinqQuery
{
public static IQueryable<UserEntity> GetRealmUsersByAttributeNameAndValue(ISession session, string realmId, string name, string value)
{
    return session.Query<UserEntity>()
        .Join(session.Query<UserAttributeEntity>(), u => u.id, attr => attr.user.id, (u, attr) => new { u, attr })
        .Where(t => t.u.realmId == realmId && t.attr.name == name && t.attr.value == value)
        .Select(t => t.u)
        .Distinct();
}
}
```

FILE: GetRealmUsersByAttributeNameAndLongValueQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueQuery
{
public static IQuery GetRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
{
    return session.CreateQuery(
        """
        select distinct u
        from UserEntity u
            inner join UserAttributeEntity attr with attr.user = u
        where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
        """)
        .SetParameter("realmId", realmId)
        .SetParameter("name", name)
        .SetParameter("longValueHash", longValueHash);
}
}
```

FILE: HqlQuery41.hql | HqlQuery
```hql
select distinct u
from UserEntity u
    inner join UserAttributeEntity attr with attr.user = u
where u.realmId = :realmId and attr.name = :name and attr.longValueHash = :longValueHash
```

FILE: GetRealmUsersByAttributeNameAndLongValueLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class GetRealmUsersByAttributeNameAndLongValueLinqQuery
{
public static IQueryable<UserEntity> GetRealmUsersByAttributeNameAndLongValue(ISession session, string realmId, string name, byte[] longValueHash)
{
    return session.Query<UserEntity>()
        .Join(session.Query<UserAttributeEntity>(), u => u.id, attr => attr.user.id, (u, attr) => new { u, attr })
        .Where(t => t.u.realmId == realmId && t.attr.name == name && t.attr.longValueHash == longValueHash)
        .Select(t => t.u)
        .Distinct();
}
}
```

FILE: UserMemberOfQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfQuery
{
public static IQuery UserMemberOf(ISession session, string userId, string groupId)
{
    return session.CreateQuery(
        """
        from UserGroupMembershipEntity m
        where m.USER_ID = :userId and m.groupId = :groupId
        """)
        .SetParameter("userId", userId)
        .SetParameter("groupId", groupId);
}
}
```

FILE: HqlQuery42.hql | HqlQuery
```hql
from UserGroupMembershipEntity m
where m.USER_ID = :userId and m.groupId = :groupId
```

FILE: UserMemberOfLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserMemberOfLinqQuery
{
public static IQueryable<UserGroupMembershipEntity> UserMemberOf(ISession session, string userId, string groupId)
{
    return session.Query<UserGroupMembershipEntity>()
        .Where(m => m.USER_ID == userId && m.groupId == groupId);
}
}
```

FILE: UserGroupMembershipQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipQuery
{
public static IQuery UserGroupMembership(ISession session, string userId)
{
    return session.CreateQuery(
        """
        from UserGroupMembershipEntity m
        where m.USER_ID = :userId
        """)
        .SetParameter("userId", userId);
}
}
```

FILE: HqlQuery43.hql | HqlQuery
```hql
from UserGroupMembershipEntity m
where m.USER_ID = :userId
```

FILE: UserGroupMembershipLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserGroupMembershipLinqQuery
{
public static IQueryable<UserGroupMembershipEntity> UserGroupMembership(ISession session, string userId)
{
    return session.Query<UserGroupMembershipEntity>()
        .Where(m => m.USER_ID == userId);
}
}
```

FILE: UserCountInGroupsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserCountInGroupsQuery
{
public static IQuery UserCountInGroups(ISession session, string realmId, IEnumerable<string> groupIds)
{
    return session.CreateQuery(
        """
        select count(m.USER_ID)
        from UserGroupMembershipEntity m
            inner join UserEntity m_user with m.USER_ID = m_user.id
        where m_user.realmId = :realmId and m.groupId in (:groupIds)
        """)
        .SetParameter("realmId", realmId)
        .SetParameterList("groupIds", groupIds);
}
}
```

FILE: HqlQuery44.hql | HqlQuery
```hql
select count(m.USER_ID)
from UserGroupMembershipEntity m
    inner join UserEntity m_user with m.USER_ID = m_user.id
where m_user.realmId = :realmId and m.groupId in (:groupIds)
```

FILE: UserHasRoleQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleQuery
{
public static IQuery UserHasRole(ISession session, string userId, string roleId)
{
    return session.CreateQuery(
        """
        from UserRoleMappingEntity m
        where m.USER_ID = :userId and m.roleId = :roleId
        """)
        .SetParameter("userId", userId)
        .SetParameter("roleId", roleId);
}
}
```

FILE: HqlQuery45.hql | HqlQuery
```hql
from UserRoleMappingEntity m
where m.USER_ID = :userId and m.roleId = :roleId
```

FILE: UserHasRoleLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserHasRoleLinqQuery
{
public static IQueryable<UserRoleMappingEntity> UserHasRole(ISession session, string userId, string roleId)
{
    return session.Query<UserRoleMappingEntity>()
        .Where(m => m.USER_ID == userId && m.roleId == roleId);
}
}
```

FILE: UserRoleMappingsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsQuery
{
public static IQuery UserRoleMappings(ISession session, string userId)
{
    return session.CreateQuery(
        """
        from UserRoleMappingEntity m
        where m.USER_ID = :userId
        """)
        .SetParameter("userId", userId);
}
}
```

FILE: HqlQuery46.hql | HqlQuery
```hql
from UserRoleMappingEntity m
where m.USER_ID = :userId
```

FILE: UserRoleMappingsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingsLinqQuery
{
public static IQueryable<UserRoleMappingEntity> UserRoleMappings(ISession session, string userId)
{
    return session.Query<UserRoleMappingEntity>()
        .Where(m => m.USER_ID == userId);
}
}
```

FILE: UserRoleMappingIdsQuery.cs | CSharpQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsQuery
{
public static IQuery UserRoleMappingIds(ISession session, string userId)
{
    return session.CreateQuery(
        """
        select m.roleId
        from UserRoleMappingEntity m
        where m.USER_ID = :userId
        """)
        .SetParameter("userId", userId);
}
}
```

FILE: HqlQuery47.hql | HqlQuery
```hql
select m.roleId
from UserRoleMappingEntity m
where m.USER_ID = :userId
```

FILE: UserRoleMappingIdsLinqQuery.cs | CSharpLinqQuery
```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using NHibernate;
using NHibernate.Linq;

namespace org.keycloak.models.jpa.entities;

public static class UserRoleMappingIdsLinqQuery
{
public static IQueryable UserRoleMappingIds(ISession session, string userId)
{
    return session.Query<UserRoleMappingEntity>()
        .Where(m => m.USER_ID == userId)
        .Select(m => new { roleId = m.roleId });
}
}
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
    "Convention (GroupAttributeEntity.id, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (UserAttributeEntity.id, artifact XML): No generation strategy was stated; the generator 'assigned' is written, which is a convention of the target, not a fact of the source.",
    "Convention (UserConsentEntity.user, artifact XML): The unique constraint over (user, clientId) has no name and NHibernate groups its columns by one, so unique-key=\"UQ_UserConsentEntity_user_clientId\" is written by the tool's own convention (decision 055).",
    "Convention (query getChildRoles, unit RoleEntity.java, artifact JpqlQuery): The query selects the entity 'r' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query getRealmUsersByAttributeNameAndValue, unit UserEntity.java, artifact JpqlQuery): The query selects the entity 'u' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Convention (query getRealmUsersByAttributeNameAndLongValue, unit UserEntity.java, artifact JpqlQuery): The query selects the entity 'u' alone over a row source that may repeat its row, and Hibernate hands each entity of such a result over once; the query was read as select distinct, which returns those rows.",
    "Omitted (query userCountInGroups, unit UserGroupMembershipEntity.java, artifact CSharpLinqQuery): COUNT is projected without a grouping, and NHibernate 5.7.0 has no chain measured to answer with the one row of such a query over no rows, so the query has no LINQ form and the HQL form stands alone."
  ]
}
```
