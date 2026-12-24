You are given the data-access code of an application written for EclipseLink 5.0.0. Translate it into Dapper 2.1.79, so that the translated code maps the same tables and its queries return the same rows from the same database.

## Rules

1. Work only from this message and from what you already know. Do not search the web, do not open links, do not open any repository on GitHub or on any other code host, do not run code, do not read or write files on any computer - the one your interface runs on included - and do not use any other tool. Do not try to find out where this task comes from. If your interface searched or used a tool by itself, say so in the report.
2. Use nothing from outside this conversation: no memory of other conversations, no saved facts about the user, no custom instructions, no project, no attached or uploaded file. If your interface supplied any such context, ignore it and name it in the report.
3. Answer in this one reply. There will be no follow-up message and no answer to a question: where something is unclear, decide, and write the assumption into the report.
4. The database is Microsoft SQL Server 2022, and the SQL is its T-SQL. Its tables already exist and stay as they are; the translated code creates, alters and drops nothing. Every table of the input lives in the schema `{{schema}}` of that database: write `{{schema}}` as the schema of every table - in a table annotation, a mapping attribute or an SQL text -, whether or not the input writes it. It is replaced with the real schema before the code is compiled.
5. Translate every input file. Keep the names of the classes, of their properties, of the queries and of their parameters as the input has them, unless Dapper requires another spelling.
6. Your reply is one document in the form given at the end of this message, and nothing else: no greeting, no explanation, no summary, no question, no text before the first `FILE:` line and none after the report. Everything you want to say goes into the report.
7. Each file carries every using directive or import it needs; the caller supplies only the implicit usings its shape names below, and nothing else.

## What the answer contains

- **Entity classes**, role `CSharpEntity`: plain public classes with public properties that have a getter and a setter, named and typed after the columns they read, in a file-scoped namespace (`namespace Shop;` - the namespace of the input where it has one).
- **One query file per query**, role `CSharpQuery`: a complete C# source file - its using directives (`using Dapper;`, `using System.Data;`, …), the namespace of the entity classes (`namespace Shop;`) and one public static class holding one public static method `public static List<TRow> MethodName(IDbConnection connection, …)`, which runs the SQL text with Dapper (`connection.Query<TRow>(sql, new { … })`) and returns the list - of the entity class, or `List<dynamic>` where the query returns a projection. The caller compiles the file as it is, together with the entity files, in a project that references Dapper and has the implicit usings `System`, `System.Collections.Generic` and `System.Linq`; every other using directive stands in the file.
- **The build of the caller**: the files are compiled as C# 14 for .NET 10 with nullable reference types enabled, in one assembly that references the package `Dapper` of the version named above with its dependencies, and no other package - no database driver: the method works with the connection it is given. The name of every file ends in the extension of its role: `.cs` for `CSharpEntity` and `CSharpQuery`.
- Nothing else: no repository class, no configuration, no connection string.

## How the query is called

Each query method takes the open connection (`IDbConnection connection`) first and then one parameter for each parameter of its source query, under the name the source gives it. The caller compiles the translation and lets the framework accept it.

## The environment of the caller

The caller supplies this environment, and the translation neither configures nor changes it:

- The code runs against Microsoft SQL Server 2022, database compatibility level 160, collation `SQL_Latin1_General_CP1_CI_AS`.
- The session has the defaults of the driver: language `us_english`, `DATEFIRST 7`, `DATEFORMAT mdy`; `ANSI_NULLS`, `QUOTED_IDENTIFIER`, `ANSI_WARNINGS`, `ANSI_PADDING` and `CONCAT_NULL_YIELDS_NULL` on, `ARITHABORT` off; isolation level `READ COMMITTED`.
- The default schema of the login is `dbo`, and the tables of the input are not in it.
- The process and the server run in the time zone UTC. The culture of a .NET process is the invariant culture, the locale of a Java process is `en_US`.
- Every query runs in a connection, context, session or entity manager of its own, and the caller begins no transaction. The command timeout is 120 seconds.
- The caller creates and validates no table: no schema generation, no migration, no schema validation.
- The connection is an open `Microsoft.Data.SqlClient.SqlConnection`.
- Dapper runs with its default settings: the caller registers no type handler and no type map and changes nothing in `SqlMapper.Settings`; `DefaultTypeMap.MatchNamesWithUnderscores` is `false`.

## Examples

A worked example of the same translation, over other tables and other classes: the tables, the source files and the whole answer, in the form given at the end of this message. It shows the form of an answer and is no part of the input: translate none of it.

The tables of the example:

```sql
CREATE TABLE [{{schema}}].[Shippers] (
    [ShipperId]  INT             IDENTITY(1,1) NOT NULL,
    [FullName]   NVARCHAR(100)   NOT NULL,
    [Remarks]    NVARCHAR(400)   NULL,
    CONSTRAINT [PK_Shippers] PRIMARY KEY ([ShipperId])
);
GO
CREATE TABLE [{{schema}}].[Cargoes] (
    [CargoId]      INT             NOT NULL,
    [CargoName]    NVARCHAR(100)   NOT NULL,
    [TariffCode]   VARCHAR(32)     NOT NULL,
    [Rate]         DECIMAL(18,4)   NOT NULL,
    [IsHazardous]  BIT             NOT NULL,
    CONSTRAINT [PK_Cargoes] PRIMARY KEY ([CargoId])
);
GO
CREATE TABLE [{{schema}}].[Voyages] (
    [PortId]      INT            NOT NULL,
    [VoyageId]    INT            NOT NULL,
    [ShipperId]   INT            NOT NULL,
    [DepartedAt]  DATETIME2(3)   NOT NULL,
    [IsAborted]   BIT            NOT NULL,
    CONSTRAINT [PK_Voyages] PRIMARY KEY ([PortId], [VoyageId]),
    CONSTRAINT [FK_Voyages_Shippers] FOREIGN KEY ([ShipperId])
        REFERENCES [{{schema}}].[Shippers] ([ShipperId])
);
GO
CREATE TABLE [{{schema}}].[Containers] (
    [PortId]      INT             NOT NULL,
    [VoyageId]    INT             NOT NULL,
    [SlotNumber]  INT             NOT NULL,
    [CargoId]     INT             NOT NULL,
    [Contents]    NVARCHAR(200)   NOT NULL,
    [Pieces]      INT             NOT NULL,
    [Weight]      DECIMAL(18,4)   NOT NULL,
    CONSTRAINT [PK_Containers] PRIMARY KEY ([PortId], [VoyageId], [SlotNumber]),
    CONSTRAINT [FK_Containers_Voyages] FOREIGN KEY ([PortId], [VoyageId])
        REFERENCES [{{schema}}].[Voyages] ([PortId], [VoyageId]),
    CONSTRAINT [FK_Containers_Cargoes] FOREIGN KEY ([CargoId])
        REFERENCES [{{schema}}].[Cargoes] ([CargoId])
);
GO
```

Its source files, written for EclipseLink:

FILE: Shipper.java
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.Table;

@Entity
@Table(name = "Shippers", schema = "{{schema}}")
public class Shipper {

    @Id
    @GeneratedValue(strategy = GenerationType.IDENTITY)
    @Column(name = "ShipperId")
    private Integer ShipperId;

    @Column(name = "FullName", nullable = false)
    private String FullName;

    @Column(name = "Remarks")
    private String Remarks;

    public Integer getShipperId() {
        return ShipperId;
    }

    public void setShipperId(Integer value) {
        ShipperId = value;
    }

    public String getFullName() {
        return FullName;
    }

    public void setFullName(String value) {
        FullName = value;
    }

    public String getRemarks() {
        return Remarks;
    }

    public void setRemarks(String value) {
        Remarks = value;
    }
}
```

FILE: Voyage.java
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.time.LocalDateTime;
import java.util.Objects;

@Entity
@Table(name = "Voyages", schema = "{{schema}}")
@IdClass(Voyage.VoyageKey.class)
public class Voyage {

    @Id
    @Column(name = "PortId")
    private Integer PortId;

    @Id
    @Column(name = "VoyageId")
    private Integer VoyageId;

    @Column(name = "ShipperId", nullable = false)
    private Integer ShipperId;

    @Column(name = "DepartedAt", nullable = false)
    private LocalDateTime DepartedAt;

    @Column(name = "IsAborted", nullable = false)
    private boolean IsAborted;

    public Integer getPortId() {
        return PortId;
    }

    public void setPortId(Integer value) {
        PortId = value;
    }

    public Integer getVoyageId() {
        return VoyageId;
    }

    public void setVoyageId(Integer value) {
        VoyageId = value;
    }

    public Integer getShipperId() {
        return ShipperId;
    }

    public void setShipperId(Integer value) {
        ShipperId = value;
    }

    public LocalDateTime getDepartedAt() {
        return DepartedAt;
    }

    public void setDepartedAt(LocalDateTime value) {
        DepartedAt = value;
    }

    public boolean isIsAborted() {
        return IsAborted;
    }

    public void setIsAborted(boolean value) {
        IsAborted = value;
    }

    public static class VoyageKey implements Serializable {
        private Integer PortId;
        private Integer VoyageId;

        public VoyageKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof VoyageKey other
                && Objects.equals(PortId, other.PortId)
                && Objects.equals(VoyageId, other.VoyageId);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PortId, VoyageId);
        }
    }
}
```

FILE: Container.java
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.IdClass;
import jakarta.persistence.Table;
import java.io.Serializable;
import java.math.BigDecimal;
import java.util.Objects;

@Entity
@Table(name = "Containers", schema = "{{schema}}")
@IdClass(Container.ContainerKey.class)
public class Container {

    @Id
    @Column(name = "PortId")
    private Integer PortId;

    @Id
    @Column(name = "VoyageId")
    private Integer VoyageId;

    @Id
    @Column(name = "SlotNumber")
    private Integer SlotNumber;

    @Column(name = "CargoId", nullable = false)
    private Integer CargoId;

    @Column(name = "Contents", nullable = false)
    private String Contents;

    @Column(name = "Pieces", nullable = false)
    private int Pieces;

    @Column(name = "Weight", nullable = false)
    private BigDecimal Weight;

    public Integer getPortId() {
        return PortId;
    }

    public void setPortId(Integer value) {
        PortId = value;
    }

    public Integer getVoyageId() {
        return VoyageId;
    }

    public void setVoyageId(Integer value) {
        VoyageId = value;
    }

    public Integer getSlotNumber() {
        return SlotNumber;
    }

    public void setSlotNumber(Integer value) {
        SlotNumber = value;
    }

    public Integer getCargoId() {
        return CargoId;
    }

    public void setCargoId(Integer value) {
        CargoId = value;
    }

    public String getContents() {
        return Contents;
    }

    public void setContents(String value) {
        Contents = value;
    }

    public int getPieces() {
        return Pieces;
    }

    public void setPieces(int value) {
        Pieces = value;
    }

    public BigDecimal getWeight() {
        return Weight;
    }

    public void setWeight(BigDecimal value) {
        Weight = value;
    }

    public static class ContainerKey implements Serializable {
        private Integer PortId;
        private Integer VoyageId;
        private Integer SlotNumber;

        public ContainerKey() {
        }

        @Override
        public boolean equals(Object obj) {
            return obj instanceof ContainerKey other
                && Objects.equals(PortId, other.PortId)
                && Objects.equals(VoyageId, other.VoyageId)
                && Objects.equals(SlotNumber, other.SlotNumber);
        }

        @Override
        public int hashCode() {
            return Objects.hash(PortId, VoyageId, SlotNumber);
        }
    }
}
```

FILE: Cargo.java
```java
package Harbour;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.Id;
import jakarta.persistence.Table;
import java.math.BigDecimal;

@Entity
@Table(name = "Cargoes", schema = "{{schema}}")
public class Cargo {

    @Id
    @Column(name = "CargoId")
    private Integer CargoId;

    @Column(name = "CargoName", nullable = false)
    private String CargoName;

    @Column(name = "TariffCode", nullable = false)
    private String TariffCode;

    @Column(name = "Rate", nullable = false)
    private BigDecimal Rate;

    @Column(name = "IsHazardous", nullable = false)
    private boolean IsHazardous;

    public Integer getCargoId() {
        return CargoId;
    }

    public void setCargoId(Integer value) {
        CargoId = value;
    }

    public String getCargoName() {
        return CargoName;
    }

    public void setCargoName(String value) {
        CargoName = value;
    }

    public String getTariffCode() {
        return TariffCode;
    }

    public void setTariffCode(String value) {
        TariffCode = value;
    }

    public BigDecimal getRate() {
        return Rate;
    }

    public void setRate(BigDecimal value) {
        Rate = value;
    }

    public boolean isIsHazardous() {
        return IsHazardous;
    }

    public void setIsHazardous(boolean value) {
        IsHazardous = value;
    }
}
```

FILE: ListContainerContentsQuery.java
```java
package Harbour;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class ListContainerContentsQuery {

    public static Query listContainerContents(EntityManager em) {
        return em.createQuery(
                "select ct.Contents as Goods, ct.Pieces as Amount from Container ct");
    }
}
```

FILE: ListHeavyContainersQuery.java
```java
package Harbour;

import jakarta.persistence.EntityManager;
import jakarta.persistence.TypedQuery;

public final class ListHeavyContainersQuery {

    public static TypedQuery<Container> listHeavyContainers(EntityManager em) {
        return em.createQuery(
                "select ct from Container ct where (ct.Pieces > 4 or ct.Weight >= 250.5) and ct.Contents is not null and not (ct.CargoId = 2)",
                Container.class);
    }
}
```

FILE: ListShippedContentsQuery.java
```java
package Harbour;

import jakarta.persistence.EntityManager;
import jakarta.persistence.Query;

public final class ListShippedContentsQuery {

    public static Query listShippedContents(EntityManager em) {
        return em.createQuery(
                "select ct.Contents as Goods, v.ShipperId as ShipperId "
                + "from Container ct "
                + "inner join Voyage v on v.PortId = ct.PortId and v.VoyageId = ct.VoyageId "
                + "where v.ShipperId > 0");
    }
}
```

The answer, for Dapper:

FILE: Harbour.cs | CSharpEntity
```csharp
using System;

namespace Harbour;

public class Shipper
{
    public int ShipperId { get; set; }
    public string FullName { get; set; }
    public string? Remarks { get; set; }
}

public class Voyage
{
    public int PortId { get; set; }
    public int VoyageId { get; set; }
    public int ShipperId { get; set; }
    public DateTime DepartedAt { get; set; }
    public bool IsAborted { get; set; }
}

public class Container
{
    public int PortId { get; set; }
    public int VoyageId { get; set; }
    public int SlotNumber { get; set; }
    public int CargoId { get; set; }
    public string Contents { get; set; }
    public int Pieces { get; set; }
    public decimal Weight { get; set; }
}

public class Cargo
{
    public int CargoId { get; set; }
    public string CargoName { get; set; }
    public string TariffCode { get; set; }
    public decimal Rate { get; set; }
    public bool IsHazardous { get; set; }
}
```

FILE: ListContainerContentsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Harbour;

public static class ListContainerContentsQuery
{
    public static List<dynamic> ListContainerContents(IDbConnection connection)
    {
        const string sql = @"
            SELECT ct.Contents AS Goods, ct.Pieces AS Amount
            FROM {{schema}}.Containers AS ct";

        return connection.Query(sql).ToList();
    }
}
```

FILE: ListHeavyContainersQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Harbour;

public static class ListHeavyContainersQuery
{
    public static List<Container> ListHeavyContainers(IDbConnection connection)
    {
        const string sql = @"
            SELECT *
            FROM {{schema}}.Containers AS ct
            WHERE (ct.Pieces > 4 OR ct.Weight >= 250.5) AND ct.Contents IS NOT NULL AND NOT (ct.CargoId = 2)";

        return connection.Query<Container>(sql).ToList();
    }
}
```

FILE: ListShippedContentsQuery.cs | CSharpQuery
```csharp
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Dapper;

namespace Harbour;

public static class ListShippedContentsQuery
{
    public static List<dynamic> ListShippedContents(IDbConnection connection)
    {
        const string sql = @"
            SELECT ct.Contents AS Goods, v.ShipperId AS ShipperId
            FROM {{schema}}.Containers AS ct
            INNER JOIN {{schema}}.Voyages AS v ON v.PortId = ct.PortId AND v.VoyageId = ct.VoyageId
            WHERE v.ShipperId > 0";

        return connection.Query(sql).ToList();
    }
}
```

REPORT:

```json
{
  "model": "<the name and version of the model you are>",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": []
}
```

## The database

The tables of the input are these, in the schema `{{schema}}`; the translation maps them and creates none of them:

```sql
-- This file was modified from its original.

CREATE TABLE [{{schema}}].ambari_sequences (
  sequence_name VARCHAR(255) NOT NULL,
  [sequence_value] BIGINT NOT NULL,
  CONSTRAINT PK_ambari_sequences PRIMARY KEY (sequence_name));

CREATE TABLE [{{schema}}].alert_definition (
  definition_id BIGINT NOT NULL,
  cluster_id BIGINT NOT NULL,
  definition_name VARCHAR(255) NOT NULL,
  service_name VARCHAR(255) NOT NULL,
  component_name VARCHAR(255),
  scope VARCHAR(255) DEFAULT 'ANY' NOT NULL,
  label VARCHAR(255),
  help_url VARCHAR(512),
  description TEXT,
  enabled SMALLINT DEFAULT 1 NOT NULL,
  schedule_interval INTEGER NOT NULL,
  source_type VARCHAR(255) NOT NULL,
  alert_source TEXT NOT NULL,
  hash VARCHAR(64) NOT NULL,
  ignore_host SMALLINT DEFAULT 0 NOT NULL,
  repeat_tolerance INTEGER DEFAULT 1 NOT NULL,
  repeat_tolerance_enabled SMALLINT DEFAULT 0 NOT NULL,
  CONSTRAINT PK_alert_definition PRIMARY KEY CLUSTERED (definition_id),
  CONSTRAINT uni_alert_def_name UNIQUE(cluster_id,definition_name)
);

CREATE TABLE [{{schema}}].alert_history (
  alert_id BIGINT NOT NULL,
  cluster_id BIGINT NOT NULL,
  alert_definition_id BIGINT NOT NULL,
  service_name VARCHAR(255) NOT NULL,
  component_name VARCHAR(255),
  host_name VARCHAR(255),
  alert_instance VARCHAR(255),
  alert_timestamp BIGINT NOT NULL,
  alert_label VARCHAR(1024),
  alert_state VARCHAR(255) NOT NULL,
  alert_text TEXT,
  CONSTRAINT PK_alert_history PRIMARY KEY CLUSTERED (alert_id),
  FOREIGN KEY (alert_definition_id) REFERENCES [{{schema}}].alert_definition(definition_id)
);

CREATE TABLE [{{schema}}].alert_current (
  alert_id BIGINT NOT NULL,
  definition_id BIGINT NOT NULL,
  history_id BIGINT NOT NULL UNIQUE,
  maintenance_state VARCHAR(255) NOT NULL,
  original_timestamp BIGINT NOT NULL,
  latest_timestamp BIGINT NOT NULL,
  latest_text TEXT,
  occurrences BIGINT NOT NULL DEFAULT 1,
  firmness VARCHAR(255) NOT NULL DEFAULT 'HARD',
  CONSTRAINT PK_alert_current PRIMARY KEY CLUSTERED (alert_id),
  FOREIGN KEY (definition_id) REFERENCES [{{schema}}].alert_definition(definition_id),
  FOREIGN KEY (history_id) REFERENCES [{{schema}}].alert_history(alert_id)
);

CREATE TABLE [{{schema}}].alert_group (
  group_id BIGINT NOT NULL,
  cluster_id BIGINT NOT NULL,
  group_name VARCHAR(255) NOT NULL,
  is_default SMALLINT NOT NULL DEFAULT 0,
  service_name VARCHAR(255),
  CONSTRAINT PK_alert_group PRIMARY KEY CLUSTERED (group_id),
  CONSTRAINT uni_alert_group_name UNIQUE(cluster_id,group_name)
);

CREATE TABLE [{{schema}}].alert_target (
  target_id BIGINT NOT NULL,
  target_name VARCHAR(255) NOT NULL UNIQUE,
  notification_type VARCHAR(64) NOT NULL,
  properties TEXT,
  description VARCHAR(1024),
  is_global SMALLINT NOT NULL DEFAULT 0,
  is_enabled SMALLINT NOT NULL DEFAULT 1,
  CONSTRAINT PK_alert_target PRIMARY KEY CLUSTERED (target_id)
);

CREATE TABLE [{{schema}}].alert_target_states (
  target_id BIGINT NOT NULL,
  alert_state VARCHAR(255) NOT NULL,
  FOREIGN KEY (target_id) REFERENCES [{{schema}}].alert_target(target_id)
);

CREATE TABLE [{{schema}}].alert_group_target (
  group_id BIGINT NOT NULL,
  target_id BIGINT NOT NULL,
  CONSTRAINT PK_alert_group_target PRIMARY KEY CLUSTERED (group_id, target_id),
  FOREIGN KEY (group_id) REFERENCES [{{schema}}].alert_group(group_id),
  FOREIGN KEY (target_id) REFERENCES [{{schema}}].alert_target(target_id)
);

CREATE TABLE [{{schema}}].alert_grouping (
  definition_id BIGINT NOT NULL,
  group_id BIGINT NOT NULL,
  CONSTRAINT PK_alert_grouping PRIMARY KEY CLUSTERED (group_id, definition_id),
  FOREIGN KEY (definition_id) REFERENCES [{{schema}}].alert_definition(definition_id),
  FOREIGN KEY (group_id) REFERENCES [{{schema}}].alert_group(group_id)
);

CREATE TABLE [{{schema}}].alert_notice (
  notification_id BIGINT NOT NULL,
  target_id BIGINT NOT NULL,
  history_id BIGINT NOT NULL,
  notify_state VARCHAR(255) NOT NULL,
  uuid VARCHAR(64) NOT NULL UNIQUE,
  CONSTRAINT PK_alert_notice PRIMARY KEY CLUSTERED (notification_id),
  FOREIGN KEY (target_id) REFERENCES [{{schema}}].alert_target(target_id),
  FOREIGN KEY (history_id) REFERENCES [{{schema}}].alert_history(alert_id)
);
```

## The input

FILE: AlertCurrentEntity.java
```java
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.Lob;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.OneToOne;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

import org.apache.ambari.server.state.AlertFirmness;
import org.apache.ambari.server.state.AlertState;
import org.apache.ambari.server.state.MaintenanceState;
import org.apache.commons.lang3.builder.EqualsBuilder;

/**
 * The {@link AlertCurrentEntity} class represents the most recently received an
 * alert data for a given instance. This class always has an associated matching
 * {@link AlertHistoryEntity} that defines the actual data of the alert.
 * <p/>
 * There will only ever be a single entity for each given
 * {@link AlertDefinitionEntity}.
 */
@Entity
@Table(name = "alert_current")
@TableGenerator(name = "alert_current_id_generator", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_current_id_seq", initialValue = 0)
@NamedQueries({
  @NamedQuery(name = "AlertCurrentEntity.findAll", query = "SELECT alert FROM AlertCurrentEntity alert"),
  @NamedQuery(name = "AlertCurrentEntity.findByCluster", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId"),
  @NamedQuery(name = "AlertCurrentEntity.findByDefinitionId", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.definitionId = :definitionId"),
  @NamedQuery(name = "AlertCurrentEntity.findByService", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.alertDefinition.scope IN :inlist"),
  @NamedQuery(name = "AlertCurrentEntity.findByHostAndName", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName = :hostName"),
  @NamedQuery(name = "AlertCurrentEntity.findByNameAndNoHost", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.clusterId = :clusterId AND alert.alertHistory.alertDefinition.definitionName = :definitionName AND alert.alertHistory.hostName IS NULL"),
  @NamedQuery(name = "AlertCurrentEntity.findByHostComponent", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName AND alert.alertHistory.componentName = :componentName AND alert.alertHistory.hostName = :hostName"),
  @NamedQuery(name = "AlertCurrentEntity.findByHost", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.hostName = :hostName"),
  @NamedQuery(name = "AlertCurrentEntity.findByServiceName", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertHistory.serviceName = :serviceName"),
  @NamedQuery(name = "AlertCurrentEntity.findDisabled", query = "SELECT alert FROM AlertCurrentEntity alert WHERE alert.alertDefinition.enabled = 0")
})
public class AlertCurrentEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_current_id_generator")
  @Column(name = "alert_id", nullable = false, updatable = false)
  private Long alertId;

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false, length = 10)
  private Long historyId;

  @Column(name = "definition_id", nullable = false, insertable = false, updatable = false, length = 10)
  private Long definitionId;

  @Column(name = "latest_timestamp", nullable = false)
  private Long latestTimestamp;

  @Column(name = "maintenance_state", length = 255)
  private String maintenanceState = "OFF";

  @Column(name = "original_timestamp", nullable = false)
  private Long originalTimestamp;

  @Lob
  @Column(name = "latest_text")
  private String latestText = null;

  /**
   * The number of occurrences of this alert in its current state. States which
   * are not {@link AlertState#OK} are aggregated such that transitioning
   * between these states should not reset this value. For example, if an alert
   * bounces between {@link AlertState#WARNING} and {@link AlertState#CRITICAL},
   * then it will not reset this value.
   *
   */
  @Column(name="occurrences", nullable=false)
  private Long occurrences = Long.valueOf(1);

  @Column(name = "firmness", nullable = false)
  private String firmness = "HARD";

  /**
   * Unidirectional one-to-one association to {@link AlertHistoryEntity}
   */
  @OneToOne(cascade = { CascadeType.PERSIST, CascadeType.REFRESH })
  @JoinColumn(name = "history_id", unique = true, nullable = false)
  private AlertHistoryEntity alertHistory;

  /**
   * Unidirectional one-to-one association to {@link AlertDefinitionEntity}
   */
  @OneToOne
  @JoinColumn(name = "definition_id", unique = false, nullable = false)
  private AlertDefinitionEntity alertDefinition;

  /**
   * Constructor.
   */
  public AlertCurrentEntity() {
  }

  /**
   * Gets the unique ID for this current alert.
   *
   * @return the ID (never {@code null}).
   */
  public Long getAlertId() {
    return alertId;
  }

  /**
   * Sets the unique ID for this current alert.
   *
   * @param alertId
   *          the ID (not {@code null}).
   */
  public void setAlertId(Long alertId) {
    this.alertId = alertId;
  }

  /**
   * Get the related alert history id.
   * @return history id
   */
  public Long getHistoryId() {
    return historyId;
  }

  /**
   * Set the related history id.
   * @param historyId historyId
   */
  public void setHistoryId(Long historyId) {
    this.historyId = historyId;
  }

  /**
   * Get parent alert definition id
   * @return definition id
   */
  public Long getDefinitionId() {
    return definitionId;
  }

  /**
   * Set the parent alert definition id
   * @param definitionId definition id
   */
  public void setDefinitionId(Long definitionId) {
    this.definitionId = definitionId;
  }

  /**
   * Gets the time, in millis, that the last instance of this alert state was
   * received.
   *
   * @return the time of the most recently received alert data for this instance
   *         (never {@code null}).
   */
  public Long getLatestTimestamp() {
    return latestTimestamp;
  }

  /**
   * Sets the time, in millis, that the last instance of this alert state was
   * received.
   *
   * @param latestTimestamp
   *          the time of the most recently received alert data for this
   *          instance (never {@code null}).
   */
  public void setLatestTimestamp(Long latestTimestamp) {
    this.latestTimestamp = latestTimestamp;
  }

  /**
   * Gets the current maintenance state for the alert.
   *
   * @return the current maintenance state (never {@code null}).
   */
  public String getMaintenanceState() {
    return maintenanceState;
  }

  /**
   * Sets the current maintenance state for the alert.
   *
   * @param maintenanceState
   *          the state to set (not {@code null}).
   */
  public void setMaintenanceState(String maintenanceState) {
    this.maintenanceState = maintenanceState;
  }

  /**
   * Gets the time, in milliseconds, when the alert was first received with the
   * current state.
   *
   * @return the time of the first instance of this alert.
   */
  public Long getOriginalTimestamp() {
    return originalTimestamp;
  }

  /**
   * Sets the time, in milliseconds, when the alert was first received with the
   * current state.
   *
   * @param originalTimestamp
   *          the time of the first instance of this alert (not {@code null}).
   */
  public void setOriginalTimestamp(Long originalTimestamp) {
    this.originalTimestamp = originalTimestamp;
  }

  /**
   * Gets the latest text for this alert.  History will not get a new record on
   * update when the state is the same, but the text may be changed.  For example,
   * CPU utilization includes the usage in the text and should be available.
   */
  public String getLatestText() {
    return latestText;
  }

  /**
   * Sets the latest text.  {@link #getLatestText()}
   */
  public void setLatestText(String text) {
    latestText = text;
  }

  /**
   * Gets the number of occurrences of this alert in its current state. States
   * which are not {@link AlertState#OK} are aggregated such that transitioning
   * between these states should not reset this value. For example, if an alert
   * bounces between {@link AlertState#WARNING} and {@link AlertState#CRITICAL},
   * then it will not reset this value.
   *
   * @return the number of occurrences.
   */
  public Long getOccurrences() {
    return occurrences;
  }

  /**
   * Sets the number of occurrences for this alert instance.
   *
   * @param occurrences
   *          the occurrences.
   * @see #getOccurrences()
   *
   */
  public void setOccurrences(long occurrences) {
    this.occurrences = occurrences;
  }

  /**
   * Gets the firmness of the alert, indicating whether or not it could be a
   * potential false positive.
   *
   * @return the alert firmness.
   */
  public String getFirmness() {
    return firmness;
  }

  /**
   * Sets the firmness of the alert, indicating whether or not it could be a
   * potential false positive.
   *
   * @param firmness
   *          the firmness (not {@code null}).
   */
  public void setFirmness(String firmness) {
    this.firmness = firmness;
  }

  /**
   * Gets the associated {@link AlertHistoryEntity} entry for this current alert
   * instance.
   *
   * @return the most recently received history entry (never {@code null}).
   */
  public AlertHistoryEntity getAlertHistory() {
    return alertHistory;
  }

  /**
   * Sets the associated {@link AlertHistoryEntity} entry for this current alert
   * instance. This will update the internal fields of this current alert with
   * those from the alertHistory.
   *
   * @param alertHistory
   *          the most recently received history entry (not {@code null}).
   */
  public void setAlertHistory(AlertHistoryEntity alertHistory) {
    this.alertHistory = alertHistory;
    historyId = alertHistory.getAlertId();
    alertDefinition = alertHistory.getAlertDefinition();
    definitionId = alertHistory.getAlertDefinitionId();
    latestText = alertHistory.getAlertText();
  }

  /**
   * Gets the equality to another alert based on the following criteria:
   * <ul>
   * <li>{@link #alertId}
   * <li>{@link #alertHistory}
   * </ul>
   * <p/>
   * {@inheritDoc}
   */
  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertCurrentEntity that = (AlertCurrentEntity) object;
    EqualsBuilder equalsBuilder = new EqualsBuilder();

    equalsBuilder.append(alertId, that.alertId);
    equalsBuilder.append(alertHistory, that.alertHistory);
    return equalsBuilder.isEquals();
  }

  /**
   * Generates a hash for the current alert based on the following criteria:
   * <ul>
   * <li>{@link #alertId}
   * <li>{@link #alertHistory}
   * </ul>
   * <p/>
   * For new alerts, the associated {@link AlertHistoryEntity} may not be
   * persisted yet. This will rely on the
   * {@link AlertHistoryEntity#equals(Object)} and
   * {@link AlertHistoryEntity#hashCode()} being correct.
   * <p/>
   * {@inheritDoc}
   */
  @Override
  public int hashCode() {
    return Objects.hash(alertId, alertHistory);
  }

  /**
   * {@inheritDoc}
   */
  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder("AlertCurrentEntity{");
    buffer.append("alertId=").append(alertId);
    if( null != alertDefinition) {
      buffer.append(", name=").append(alertDefinition.getDefinitionName());
    }

    if (null != alertHistory) {
      buffer.append(", state=").append(alertHistory.getAlertState());
    }

    buffer.append(", latestTimestamp=").append(latestTimestamp);

    buffer.append("}");
    return buffer.toString();
  }
}
```

FILE: AlertDefinitionEntity.java
```java
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.apache.ambari.server.orm.entities;

import java.util.Collections;
import java.util.HashSet;
import java.util.Iterator;
import java.util.Objects;
import java.util.Set;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.Lob;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.PreRemove;
import jakarta.persistence.QueryHint;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

import org.apache.ambari.server.state.AlertState;
import org.apache.ambari.server.state.alert.Scope;
import org.apache.ambari.server.state.alert.SourceType;

/**
 * The {@link AlertDefinitionEntity} class is used to model an alert that needs
 * to run in the system. Each received alert from an agent will essentially be
 * an instance of this template.
 */
@Entity
@Table(name = "alert_definition", uniqueConstraints = @UniqueConstraint(columnNames = {
  "cluster_id", "definition_name"}))
@TableGenerator(name = "alert_definition_id_generator", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_definition_id_seq", initialValue = 0)
@NamedQueries({
  @NamedQuery(name = "AlertDefinitionEntity.findAll", query = "SELECT ad FROM AlertDefinitionEntity ad"),
  @NamedQuery(name = "AlertDefinitionEntity.findAllInCluster", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId"),
  @NamedQuery(name = "AlertDefinitionEntity.findAllEnabledInCluster", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.enabled = 1"),
  @NamedQuery(name = "AlertDefinitionEntity.findByName", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionName = :definitionName AND ad.clusterId = :clusterId",
    hints = {
      @QueryHint(name = "eclipselink.query-results-cache", value = "true"),
      @QueryHint(name = "eclipselink.query-results-cache.ignore-null", value = "true"),
      @QueryHint(name = "eclipselink.query-results-cache.size", value = "5000")
    }),
  @NamedQuery(name = "AlertDefinitionEntity.findByService", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.clusterId = :clusterId"),
  @NamedQuery(name = "AlertDefinitionEntity.findByServiceAndComponent", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.serviceName = :serviceName AND ad.componentName = :componentName AND ad.clusterId = :clusterId"),
  @NamedQuery(name = "AlertDefinitionEntity.findByIds", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.definitionId IN :definitionIds"),
  @NamedQuery(name = "AlertDefinitionEntity.findBySourceType", query = "SELECT ad FROM AlertDefinitionEntity ad WHERE ad.clusterId = :clusterId AND ad.sourceType = :sourceType")})
public class AlertDefinitionEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_definition_id_generator")
  @Column(name = "definition_id", nullable = false, updatable = false)
  private Long definitionId;

  @Lob
  @Basic
  @Column(name = "alert_source", nullable = false, length = 32672)
  private String source;

  @Column(name = "cluster_id", nullable = false)
  private Long clusterId;


  @Column(name = "component_name", length = 255)
  private String componentName;

  @Column(name = "definition_name", nullable = false, length = 255)
  private String definitionName;

  @Column(name = "label", nullable = true, length = 255)
  private String label;

  @Column(name = "help_url", nullable = true, length = 512)
  private String helpURL;

  @Lob
  @Basic
  @Column(name = "description", nullable = true, length = 32672)
  private String description;

  @Column(name = "scope", length = 255)
  private String scope;

  @Column(nullable = false)
  private Integer enabled = Integer.valueOf(1);

  @Column(nullable = false, length = 64)
  private String hash;

  @Column(name = "schedule_interval", nullable = false)
  private Integer scheduleInterval;

  @Column(name = "service_name", nullable = false, length = 255)
  private String serviceName;

  @Column(name = "source_type", nullable = false, length = 255)
  private String sourceType;

  @Column(name = "ignore_host", nullable = false)
  private Integer ignoreHost = Integer.valueOf(0);

  /**
   * Indicates how many sequential alerts must be received for a non-OK state
   * change to be considered correct. This value is meant to eliminate
   * false-positive notifications on alerts which are flaky.
   */
  @Column(name = "repeat_tolerance", nullable = false)
  private Integer repeatTolerance = Integer.valueOf(1);

  /**
   * If {@code 1}, then the value of {@link #repeatTolerance} is used to
   * override the global alert tolerance value.
   */
  @Column(name = "repeat_tolerance_enabled", nullable = false)
  private Short repeatToleranceEnabled = Short.valueOf((short) 0);

  /**
   * Bi-directional many-to-many association to {@link AlertGroupEntity}
   */
  @ManyToMany(mappedBy = "alertDefinitions", cascade = {CascadeType.PERSIST,
    CascadeType.MERGE, CascadeType.REFRESH})
  private Set<AlertGroupEntity> alertGroups;

  /**
   * Constructor.
   */
  public AlertDefinitionEntity() {
  }

  /**
   * Gets the unique identifier for this alert definition.
   *
   * @return the ID.
   */
  public Long getDefinitionId() {
    return definitionId;
  }

  /**
   * Sets the unique identifier for this alert definition.
   *
   * @param definitionId the ID (not {@code null}).
   */
  public void setDefinitionId(Long definitionId) {
    this.definitionId = definitionId;
  }

  /**
   * Gets the source that defines the type of alert and the alert properties.
   * This is typically a JSON structure that can be mapped to a first-class
   * object.
   *
   * @return the alert source (never {@code null}).
   */
  public String getSource() {
    return source;
  }

  /**
   * Sets the source of the alert, typically in JSON, that defines the type of
   * the alert and its properties.
   *
   * @param alertSource the alert source (not {@code null}).
   */
  public void setSource(String alertSource) {
    source = alertSource;
  }

  /**
   * Gets the ID of the cluster that this alert definition is created for. Each
   * cluster has their own set of alert definitions that are not shared with any
   * other cluster.
   *
   * @return the ID of the cluster (never {@code null}).
   */
  public Long getClusterId() {
    return clusterId;
  }

  /**
   * Sets the ID of the cluster that this alert definition is created for. Each
   * cluster has their own set of alert definitions that are not shared with any
   * other cluster.
   *
   * @param clusterId the ID of the cluster (not {@code null}).
   */
  public void setClusterId(Long clusterId) {
    this.clusterId = clusterId;
  }


  /**
   * Gets the component name that this alert is associated with, if any. Some
   * alerts are scoped at the service level and will not have a component name.
   *
   * @return the component name or {@code null} if none.
   */
  public String getComponentName() {
    return componentName;
  }

  /**
   * Sets the component name that this alert is associated with, if any. Some
   * alerts are scoped at the service level and will not have a component name.
   *
   * @param componentName the component name or {@code null} if none.
   */
  public void setComponentName(String componentName) {
    this.componentName = componentName;
  }

  /**
   * Gets the scope of the alert definition. The scope is defined as either
   * being for a {@link Scope#SERVICE} or {@link Scope#HOST}.
   *
   * @return the scope, or {@code null} if not defined.
   */
  public String getScope() {
    return scope;
  }

  /**
   * Sets the scope of the alert definition. The scope is defined as either
   * being for a {@link Scope#SERVICE} or {@link Scope#HOST}.
   *
   * @param scope the scope to set, or {@code null} for none.
   */
  public void setScope(String scope) {
    this.scope = scope;
  }

  /**
   * Gets the name of this alert definition. Alert definition names are unique
   * within a cluster.
   *
   * @return the name of the alert definition (never {@code null}).
   */
  public String getDefinitionName() {
    return definitionName;
  }

  /**
   * Sets the name of this alert definition. Alert definition names are unique
   * within a cluster.
   *
   * @param definitionName the name of the alert definition (not {@code null}).
   */
  public void setDefinitionName(String definitionName) {
    this.definitionName = definitionName;
  }

  /**
   * Gets whether this alert definition is enabled. Disabling an alert
   * definition will prevent agents from scheduling the alerts. No alerts will
   * be triggered and no alert data will be collected.
   *
   * @return {@code true} if this alert definition is enabled, {@code false}
   * otherwise.
   */
  public boolean getEnabled() {
    return !Objects.equals(enabled, 0);
  }

  /**
   * Sets whether this alert definition is enabled.
   *
   * @param enabled {@code true} if this alert definition is enabled, {@code false}
   *                otherwise.
   */
  public void setEnabled(boolean enabled) {
    this.enabled = enabled ? Integer.valueOf(1) : Integer.valueOf(0);
  }

  /**
   * Gets whether this alert definition will ignore the hosts reporting the
   * alert and combine them all into a single alert entry.
   *
   * @return {@code true} if this alert definition is to ignore hosts and
   * combine all alert instances into a single entry, {@code false}
   * otherwise.
   */
  public boolean isHostIgnored() {
    return !Objects.equals(ignoreHost, 0);
  }

  /**
   * Sets whether this alert definition will ignore the hosts reporting the
   * alert and combine them all into a single alert entry.
   *
   * @param ignoreHost {@code true} if this alert definition is to ignore hosts and
   *                   combine all alert instances into a single entry, {@code false}
   *                   otherwise.
   */
  public void setHostIgnored(boolean ignoreHost) {
    this.ignoreHost = ignoreHost ? Integer.valueOf(1) : Integer.valueOf(0);
  }

  /**
   * Gets the unique hash for the current state of this definition. If a
   * property of this definition changes, a new hash is calculated.
   *
   * @return the unique hash or {@code null} if there is none.
   */
  public String getHash() {
    return hash;
  }

  /**
   * Gets the unique hash for the current state of this definition. If a
   * property of this definition changes, a new hash is calculated.
   *
   * @param hash the unique hash to set or {@code null} for none.
   */
  public void setHash(String hash) {
    this.hash = hash;
  }

  /**
   * Gets the alert trigger interval, in seconds.
   *
   * @return the interval, in seconds.
   */
  public Integer getScheduleInterval() {
    return scheduleInterval;
  }

  /**
   * Sets the alert trigger interval, in seconds.
   *
   * @param scheduleInterval the interval, in seconds.
   */
  public void setScheduleInterval(Integer scheduleInterval) {
    this.scheduleInterval = scheduleInterval;
  }

  /**
   * Gets the name of the service that this alert definition is associated with.
   * Every alert definition is associated with exactly one service.
   *
   * @return the name of the service (never {@code null}).
   */
  public String getServiceName() {
    return serviceName;
  }

  /**
   * Gets the name of the service that this alert definition is associated with.
   * Every alert definition is associated with exactly one service.
   *
   * @param serviceName the name of the service (not {@code null}).
   */
  public void setServiceName(String serviceName) {
    this.serviceName = serviceName;
  }

  /**
   * @return
   */
  public String getSourceType() {
    return sourceType;
  }

  /**
   * @param sourceType
   */
  public void setSourceType(String sourceType) {
    this.sourceType = sourceType;
  }

  /**
   * Gets the alert groups that this alert definition is associated with.
   *
   * @return the groups, or {@code null} if none.
   */
  public Set<AlertGroupEntity> getAlertGroups() {
    return Collections.unmodifiableSet(alertGroups);
  }

  /**
   * Sets the alert groups that this alert definition is associated with.
   *
   * @param alertGroups the groups, or {@code null} for none.
   */
  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
    this.alertGroups = alertGroups;
  }

  /**
   * Sets a human readable label for this alert definition.
   *
   * @param label the label or {@code null} if none.
   */
  public void setLabel(String label) {
    this.label = label;
  }

  /**
   * Gets the label for this alert definition.
   *
   * @return the label or {@code null} if none.
   */
  public String getLabel() {
    return label;
  }

  /**
   * Gets the help url for this alert.
   *
   * @return the helpURL or {@code null} if none.
   */
  public String getHelpURL() {
    return helpURL;
  }

  /**
   * Sets a help url for this alert.
   *
   * @param helpURL the helpURL or {@code null} if none.
   */
  public void setHelpURL(String helpURL) {
    this.helpURL = helpURL;
  }

  /**
   * Gets the optional description for this alert definition.
   *
   * @return the description, or {@code null} if none.
   */
  public String getDescription() {
    return description;
  }

  /**
   * Gets the optional description for this alert definition.
   *
   * @param description the description to set or {@code null} for none.
   */
  public void setDescription(String description) {
    this.description = description;
  }

  /**
   * Gets the number of sequential instances of an non-OK {@link AlertState}
   * must be received in order to consider the alert instance as truly being in
   * that {@link AlertState}.
   * <p/>
   * A value of 1 or less indicates that there is no tolerance and a single
   * alert will cause dispatching of alert notifications.
   *
   * @return the repeatTolerance
   */
  public int getRepeatTolerance() {
    return repeatTolerance;
  }

  /**
   * Sets the number of sequential instances of an non-OK {@link AlertState}
   * must be received in order to consider the alert instance as truly being in
   * that {@link AlertState}.
   * <p/>
   * A value of 1 or less indicates that there is no tolerance and a single
   * alert will cause dispatching of alert notifications.
   *
   * @param repeatTolerance
   *          the tolerance to set
   */
  public void setRepeatTolerance(int repeatTolerance) {
    this.repeatTolerance = repeatTolerance;
  }

  /**
   * Gets whether this definition overrides the default global tolerance value
   * specified in {@code cluster-env/alerts.repeat.tolerance}. If enabled, the
   * value from {@link #getRepeatTolerance()} should be used to calculate retry
   * tolerance.
   *
   * @return the repeatToleranceEnabled {@code true} to override the global
   *         value.
   */
  public boolean isRepeatToleranceEnabled() {
    return !Objects.equals(repeatToleranceEnabled, (short) 0);
  }

  /**
   * Sets whether this definition overrides the default global tolerance value
   * specified in {@code cluster-env/alerts.repeat.tolerance}. If enabled, the
   * value from {@link #getRepeatTolerance()} should be used to calculate retry
   * tolerance.
   *
   * @param enabled
   *          {@code true} to override the defautlt value and use the value
   *          returned from {@link #getRepeatTolerance()}.
   */
  public void setRepeatToleranceEnabled(boolean enabled) {
    repeatToleranceEnabled = enabled ? Short.valueOf((short) 1) : 0;
  }

  /**
   * Adds the specified alert group to the groups that this definition is
   * associated with. This is used to complement the JPA bidirectional
   * association.
   *
   * @param alertGroup
   */
  protected void addAlertGroup(AlertGroupEntity alertGroup) {
    if (null == alertGroups) {
      alertGroups = new HashSet<>();
    }

    alertGroups.add(alertGroup);
  }

  /**
   * Removes the specified alert group to the groups that this definition is
   * associated with. This is used to complement the JPA bidirectional
   * association.
   *
   * @param alertGroup
   */
  protected void removeAlertGroup(AlertGroupEntity alertGroup) {
    if (null != alertGroups && alertGroups.contains(alertGroup)) {
      alertGroups.remove(alertGroup);
    }
  }

  /**
   * Called before {@link EntityManager#remove(Object)} for this entity, removes
   * the non-owning relationship between definitions and groups.
   */
  @PreRemove
  public void preRemove() {
    if (null == alertGroups || alertGroups.size() == 0) {
      return;
    }

    Iterator<AlertGroupEntity> iterator = alertGroups.iterator();
    while (iterator.hasNext()) {
      AlertGroupEntity group = iterator.next();
      iterator.remove();

      group.removeAlertDefinition(this);
    }
  }

  /**
   * Gets the equality to another historical alert entry based on the following criteria:
   * <ul>
   * <li>{@link #definitionId}
   * <li>{@link #clusterId}
   * <li>{@link #definitionName}
   * </ul>
   * <p/>
   * However, since we're guaranteed that {@link #definitionId} is unique among persisted entities, we
   * can return the hashCode based on this value if it is set.
   * <p/>
   * {@inheritDoc}
   */
  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertDefinitionEntity that = (AlertDefinitionEntity) object;

    // use the unique ID if it exists
    if( null != definitionId ){
      return Objects.equals(definitionId, that.definitionId);
    }

    return Objects.equals(definitionId, that.definitionId) &&
        Objects.equals(clusterId, that.clusterId) &&
        Objects.equals(definitionName, that.definitionName);
  }

  /**
   * Gets a hash to uniquely identify this alert definition. Since we're
   * guaranteed that {@link #definitionId} is unique among persisted entities,
   * we can return the hashCode based on this value if it is set.
   * <p/>
   * {@inheritDoc}
   */
  @Override
  public int hashCode() {
    // use the unique ID if it exists
    if( null != definitionId ){
      return definitionId.hashCode();
    }

    return Objects.hash(definitionId, clusterId, definitionName);
  }

  /**
   * {@inheritDoc}
   */
  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(definitionId);
    buffer.append(", name=").append(definitionName);
    buffer.append(", serviceName=").append(serviceName);
    buffer.append(", componentName=").append(componentName);
    buffer.append(", enabled=").append(enabled);
    buffer.append(", hash=").append(hash);
    buffer.append("}");
    return buffer.toString();
  }
}
```

FILE: AlertGroupEntity.java
```java
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.apache.ambari.server.orm.entities;

import java.util.Collections;
import java.util.HashSet;
import java.util.Objects;
import java.util.Set;

import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.JoinTable;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;
import jakarta.persistence.UniqueConstraint;

/**
 * The {@link AlertGroupEntity} class manages the logical groupings of
 * {@link AlertDefinitionEntity}s in order to easily define what alerts an
 * {@link AlertTargetEntity} should be notified on.
 */
@Entity
@Table(
    name = "alert_group",
    uniqueConstraints = @UniqueConstraint(columnNames = { "cluster_id", "group_name" }))
@TableGenerator(
    name = "alert_group_id_generator",
    table = "ambari_sequences",
    pkColumnName = "sequence_name",
    valueColumnName = "sequence_value",
    pkColumnValue = "alert_group_id_seq",
    initialValue = 0)
@NamedQueries({
    @NamedQuery(
        name = "AlertGroupEntity.findAll",
        query = "SELECT alertGroup FROM AlertGroupEntity alertGroup"),
    @NamedQuery(
        name = "AlertGroupEntity.findAllInCluster",
        query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId"),
    @NamedQuery(
        name = "AlertGroupEntity.findByNameInCluster",
        query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupName = :groupName AND alertGroup.clusterId = :clusterId"),
    @NamedQuery(
        name = "AlertGroupEntity.findServiceDefaultGroup",
        query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.clusterId = :clusterId AND alertGroup.serviceName = :serviceName AND alertGroup.isDefault = 1"),
    @NamedQuery(
        name = "AlertGroupEntity.findByIds",
        query = "SELECT alertGroup FROM AlertGroupEntity alertGroup WHERE alertGroup.groupId IN :groupIds")
})
public class AlertGroupEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_group_id_generator")
  @Column(name = "group_id", nullable = false, updatable = false)
  private Long groupId;

  @Column(name = "cluster_id", nullable = false)
  private Long clusterId;

  @Column(name = "group_name", nullable = false, length = 255)
  private String groupName;

  @Column(name = "is_default", nullable = false)
  private Integer isDefault = Integer.valueOf(0);

  @Column(name = "service_name", nullable = true, length = 255)
  private String serviceName;

  /**
   * Bi-directional many-to-many association to {@link AlertDefinitionEntity}
   */
  @ManyToMany(cascade = CascadeType.MERGE)
  @JoinTable(
      name = "alert_grouping",
      joinColumns = { @JoinColumn(name = "group_id", nullable = false) },
      inverseJoinColumns = { @JoinColumn(name = "definition_id", nullable = false) })
  private Set<AlertDefinitionEntity> alertDefinitions;

  /**
   * Unidirectional many-to-many association to {@link AlertTargetEntity}
   */
  @ManyToMany(fetch = FetchType.EAGER, cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  @JoinTable(
      name = "alert_group_target",
      joinColumns = { @JoinColumn(name = "group_id", nullable = false) },
      inverseJoinColumns = { @JoinColumn(name = "target_id", nullable = false) })
  private Set<AlertTargetEntity> alertTargets;

  /**
   * Gets the unique ID of this grouping of alerts.
   *
   * @return the ID (never {@code null}).
   */
  public Long getGroupId() {
    return groupId;
  }

  /**
   * Sets the unique ID of this grouping of alerts.
   *
   * @param groupId
   *          the ID (not {@code null}).
   */
  public void setGroupId(Long groupId) {
    this.groupId = groupId;
  }

  /**
   * Gets the ID of the cluster that this alert group is a part of.
   *
   * @return the ID (never {@code null}).
   */
  public Long getClusterId() {
    return clusterId;
  }

  /**
   * Sets the ID of the cluster that this alert group is a part of.
   *
   * @param clusterId
   *          the ID of the cluster (not {@code null}).
   */
  public void setClusterId(Long clusterId) {
    this.clusterId = clusterId;
  }

  /**
   * Gets the name of the grouping of alerts. Group names are unique in a given
   * cluster.
   *
   * @return the group name (never {@code null}).
   */
  public String getGroupName() {
    return groupName;
  }

  /**
   * Sets the name of this grouping of alerts. Group names are unique in a given
   * cluster.
   *
   * @param groupName
   *          the name of the group (not {@code null}).
   */
  public void setGroupName(String groupName) {
    this.groupName = groupName;
  }

  /**
   * Gets whether this is a default group and is mostly read-only. Default
   * groups cannot have their alert definition groupings changed. New alert
   * definitions are automtaically added to the default group that belongs to
   * the service of that definition.
   *
   * @return {@code true} if this is a default group, {@code false} otherwise.
   */
  public boolean isDefault() {
    return isDefault == 0 ? false : true;
  }

  /**
   * Sets whether this is a default group and is immutable.
   *
   * @param isDefault
   *          {@code true} to make this group immutable.
   */
  public void setDefault(boolean isDefault) {
    this.isDefault = isDefault == false ? 0 : 1;
  }

  /**
   * Gets the name of the service. This is only applicable when
   * {@link #isDefault()} is {@code true}.
   *
   * @return the service that this is the default group for, or {@code null} if
   *         this is not a default group.
   */
  public String getServiceName() {
    return serviceName;
  }

  /**
   * Set the service name. This is only applicable when {@link #isDefault()} is
   * {@code true}.
   *
   * @param serviceName
   *          the service that this is the default group for, or {@code null} if
   *          this is not a default group.
   */
  public void setServiceName(String serviceName) {
    this.serviceName = serviceName;
  }

  /**
   * Gets all of the alert definitions that are a part of this grouping.
   *
   * @return the alert definitions or an empty set if none (never {@code null).
   */
  public Set<AlertDefinitionEntity> getAlertDefinitions() {
    if (null == alertDefinitions) {
      alertDefinitions = new HashSet<>();
    }

    return Collections.unmodifiableSet(alertDefinitions);
  }

  /**
   * Set all of the alert definitions that are part of this alert group.
   *
   * @param alertDefinitions
   *          the definitions, or {@code null} for none.
   */
  public void setAlertDefinitions(Set<AlertDefinitionEntity> alertDefinitions) {
    if (null != this.alertDefinitions) {
      for (AlertDefinitionEntity definition : this.alertDefinitions) {
        definition.removeAlertGroup(this);
      }
    }

    this.alertDefinitions = alertDefinitions;

    if (null != alertDefinitions) {
      for (AlertDefinitionEntity definition : alertDefinitions) {
        definition.addAlertGroup(this);
      }
    }
  }

  /**
   * Adds the specified definition to the definitions that this group will
   * dispatch to.
   *
   * @param definition
   *          the definition to add (not {@code null}).
   */
  public void addAlertDefinition(AlertDefinitionEntity definition) {
    if (null == alertDefinitions) {
      alertDefinitions = new HashSet<>();
    }

    alertDefinitions.add(definition);
    definition.addAlertGroup(this);
  }

  /**
   * Removes the specified definition from the definitions that this group will
   * dispatch to.
   *
   * @param definition
   *          the definition to remove (not {@code null}).
   */
  public void removeAlertDefinition(AlertDefinitionEntity definition) {
    if (null != alertDefinitions) {
      alertDefinitions.remove(definition);
    }

    definition.removeAlertGroup(this);
  }

  /**
   * Gets an immutable set of the targets that will receive notifications for
   * alert definitions in this group.
   *
   * @return the targets that will be dispatch to for alerts in this group, or
   *         an empty set if there are none (never {@code null}).
   */
  public Set<AlertTargetEntity> getAlertTargets() {
    if( null == alertTargets ) {
      return Collections.emptySet();
    }

    return Collections.unmodifiableSet(alertTargets);
  }

  /**
   * Adds the specified target to the targets that this group will dispatch to.
   *
   * @param alertTarget
   *          the target to add (not {@code null}).
   */
  public void addAlertTarget(AlertTargetEntity alertTarget) {
    if (null == alertTargets) {
      alertTargets = new HashSet<>();
    }

    alertTargets.add(alertTarget);
    alertTarget.addAlertGroup(this);
  }

  /**
   * Removes the specified target from the targets that this group will dispatch
   * to.
   *
   * @param alertTarget
   *          the target to remove (not {@code null}).
   */
  public void removeAlertTarget(AlertTargetEntity alertTarget) {
    if (null != alertTargets) {
      alertTargets.remove(alertTarget);
    }

    alertTarget.removeAlertGroup(this);
  }

  /**
   * Sets all of the targets that will receive notifications for alert
   * definitions in this group.
   *
   * @param alertTargets
   *          the targets, or {@code null} if there are none.
   */
  public void setAlertTargets(Set<AlertTargetEntity> alertTargets) {
    // for any existing associations, remove "this" from those associations
    if (null != this.alertTargets) {
      // make a copy to prevent ConcurrentModificiationExceptions
      Set<AlertTargetEntity> copyOfAssociatedTargets = new HashSet<>(this.alertTargets);
      for (AlertTargetEntity target : copyOfAssociatedTargets) {
        target.removeAlertGroup(this);
      }
    }

    // update all new targets to reflect "this" as an associated group
    if (null != alertTargets) {
      for (AlertTargetEntity target : alertTargets) {
        target.addAlertGroup(this);
      }
    }

    // update reference
    this.alertTargets = alertTargets;
  }

  /**
   *
   */
  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertGroupEntity that = (AlertGroupEntity) object;

    // use the unique ID if it exists
    if( null != groupId ){
      return Objects.equals(groupId, that.groupId);
    }

    return Objects.equals(groupId, that.groupId) &&
        Objects.equals(clusterId, that.clusterId) &&
        Objects.equals(groupName, that.groupName) &&
        Objects.equals(serviceName, that.serviceName);
  }

  /**
   *
   */
  @Override
  public int hashCode() {
    // use the unique ID if it exists
    if( null != groupId ){
      return groupId.hashCode();
    }

    return Objects.hash(groupId, clusterId, groupName, serviceName);
  }

  /**
   * {@inheritDoc}
   */
  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(groupId);
    buffer.append(", name=").append(groupName);
    buffer.append(", default=").append(isDefault);
    buffer.append("}");
    return buffer.toString();
  }
}
```

FILE: AlertHistoryEntity.java
```java
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.apache.ambari.server.orm.entities;

import java.util.Objects;

import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.Lob;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

import org.apache.ambari.server.state.AlertState;

/**
 * The {@link AlertHistoryEntity} class is an instance of an alert state change
 * that was received. Instances are only stored in the history if there is a
 * state change event. Subsequent alerts that are received for the same state
 * update the timestamps in {@link AlertNoticeEntity} but do not receive a new
 * {@link AlertHistoryEntity}.
 */
@Entity
@Table(name = "alert_history")
@TableGenerator(name = "alert_history_id_generator", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_history_id_seq", initialValue = 0)
@NamedQueries({
  @NamedQuery(name = "AlertHistoryEntity.findAll", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory"),
  @NamedQuery(name = "AlertHistoryEntity.findAllInCluster", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId"),
  @NamedQuery(name = "AlertHistoryEntity.findAllInClusterWithState", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertState IN :alertStates"),
  @NamedQuery(name = "AlertHistoryEntity.findAllInClusterBetweenDates", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp BETWEEN :startDate AND :endDate"),
  @NamedQuery(name = "AlertHistoryEntity.findAllInClusterBeforeDate", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate"),
  @NamedQuery(name = "AlertHistoryEntity.findAllIdsInClusterBeforeDate", query = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp <= :beforeDate"),
  @NamedQuery(name = "AlertHistoryEntity.findAllInClusterAfterDate", query = "SELECT alertHistory FROM AlertHistoryEntity alertHistory WHERE alertHistory.clusterId = :clusterId AND alertHistory.alertTimestamp >= :afterDate"),
  @NamedQuery(name = "AlertHistoryEntity.findHistoryIdsByDefinitionId", query = "SELECT alertHistory.alertId FROM AlertHistoryEntity alertHistory WHERE alertHistory.alertDefinitionId = :definitionId ORDER BY alertHistory.alertId")
})
public class AlertHistoryEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_history_id_generator")
  @Column(name = "alert_id", nullable = false, updatable = false)
  private Long alertId;

  @Column(name = "alert_instance", length = 255)
  private String alertInstance;

  @Column(name = "alert_label", length = 1024)
  private String alertLabel;

  @Column(name = "alert_state", nullable = false, length = 255)
  private String alertState;

  @Lob
  @Column(name = "alert_text")
  private String alertText;

  @Column(name = "alert_timestamp", nullable = false)
  private Long alertTimestamp;

  @Column(name = "cluster_id", nullable = false)
  private Long clusterId;

  @Column(name = "component_name", length = 255)
  private String componentName;

  @Column(name = "host_name", length = 255)
  private String hostName;

  @Column(name = "service_name", nullable = false, length = 255)
  private String serviceName;

  /**
   * Unidirectional many-to-one association to {@link AlertDefinitionEntity}
   */
  @ManyToOne
  @JoinColumn(name = "alert_definition_id", nullable = false)
  private AlertDefinitionEntity alertDefinition;

  @Column(name = "alert_definition_id", nullable = false, insertable = false, updatable = false, length = 10)
  private Long alertDefinitionId;

  /**
   * Constructor.
   */
  public AlertHistoryEntity() {
  }

  /**
   * Gets the unique ID for this alert instance.
   *
   * @return the unique ID (never {@code null}).
   */
  public Long getAlertId() {
    return alertId;
  }

  /**
   * Sets the unique ID for this alert instance.
   *
   * @param alertId
   *          the unique ID (not {@code null}).
   */
  public void setAlertId(Long alertId) {
    this.alertId = alertId;
  }

  /**
   * Gets the instance identifier, if any, for this alert instance.
   *
   * @return the instance ID or {@code null} if none.
   */
  public String getAlertInstance() {
    return alertInstance;
  }

  /**
   * Sets the instance identifier, if any, for this alert instance.
   *
   * @param alertInstance
   *          the instance ID or {@code null} if none.
   */
  public void setAlertInstance(String alertInstance) {
    this.alertInstance = alertInstance;
  }

  /**
   * Gets the label for this alert instance. The label is typically an
   * abbreviated form of the alert text.
   *
   * @return the alert instance label or {@code null} if none.
   * @see #getAlertText()
   */
  public String getAlertLabel() {
    return alertLabel;
  }

  /**
   * Sets the label for this alert instance.
   *
   * @param alertLabel
   *          the label or {@code null} if none.
   */
  public void setAlertLabel(String alertLabel) {
    this.alertLabel = alertLabel;
  }

  /**
   * Gets the state of this alert instance.
   *
   * @return the alert state (never {@code null}).
   */
  public String getAlertState() {
    return alertState;
  }

  /**
   * Sets the state of this alert instance.
   *
   * @param alertState
   *          the alert state (not {@code null}).
   */
  public void setAlertState(String alertState) {
    this.alertState = alertState;
  }

  /**
   * Gets the text of the alert instance.
   *
   * @return the text of the alert instance or {@code null} if none.
   */
  public String getAlertText() {
    return alertText;
  }

  /**
   * Sets the text of the alert instance.
   *
   * @param alertText
   *          the text, or {@code null} if none.
   */
  public void setAlertText(String alertText) {
    this.alertText = alertText;
  }

  /**
   * Gets the time that the alert instace was received. This will be the value,
   * in milliseconds, since the UNIX/Java epoch, represented in UTC time.
   *
   * @return the time of the alert instance (never {@code null}).
   */
  public Long getAlertTimestamp() {
    return alertTimestamp;
  }

  /**
   * Sets the time that the alert instace was received. This should be the
   * value, in milliseconds, since the UNIX/Java epoch, represented in UTC time.
   *
   * @param alertTimestamp
   *          the time of the alert instance (not {@code null}).
   */
  public void setAlertTimestamp(Long alertTimestamp) {
    this.alertTimestamp = alertTimestamp;
  }

  /**
   * Gets the ID of the cluster that this alert is associated with.
   *
   * @return the ID of the cluster for the server that this alert is for (never
   *         {@code null}).
   */
  public Long getClusterId() {
    return clusterId;
  }

  /**
   * Sets the ID of the cluster that this alert is associated with.
   *
   * @param clusterId
   *          the ID of the cluster for the server that this alert is for (never
   *          {@code null}).
   */
  public void setClusterId(Long clusterId) {
    this.clusterId = clusterId;
  }

  /**
   * Gets the name of the component, if any, that this alert instance is for.
   * Some alerts, such as those that are scoped for the entire service, do not
   * have component names.
   *
   * @return the name of the component, or {@code null} for none.
   */
  public String getComponentName() {
    return componentName;
  }

  /**
   * Sets the name of the component that this alert instance is associated with.
   * Component names are not required if the alert definition is scoped for a
   * service. If specified, there is always a 1:1 mapping between alert
   * definitions and components.
   *
   * @param componentName
   *          the name of the component, or {@code null} if none.
   */
  public void setComponentName(String componentName) {
    this.componentName = componentName;
  }

  /**
   * Gets the name of the host that the alert is for. Some alerts do not run
   * against hosts, such as aggregate alert definitions, so this may be
   * {@code null}.
   *
   * @return the name of the host or {@code null} if none.
   */
  public String getHostName() {
    return hostName;
  }

  /**
   * Sets the name of the host that the alert is for.
   *
   * @param hostName
   *          the name of the host or {@code null} if none.
   */
  public void setHostName(String hostName) {
    this.hostName = hostName;
  }

  /**
   * Gets the name of the service that the alert is defined for.
   *
   * @return the name of the service (never {@code null}).
   */
  public String getServiceName() {
    return serviceName;
  }

  /**
   * Sets the name of the service that the alert is defined for. Every alert
   * definition is related to exactly 1 service.
   *
   * @param serviceName
   *          the name of the service (not {@code null}).
   */
  public void setServiceName(String serviceName) {
    this.serviceName = serviceName;
  }

  /**
   * Gets the associated alert definition for this alert instance. The alert
   * definition can be used to retrieve global information about an alert such
   * as the interval and the name.
   *
   * @return the alert definition (never {@code null}).
   */
  public AlertDefinitionEntity getAlertDefinition() {
    return alertDefinition;
  }

  /**
   * Sets the associated alert definition for this alert instance.
   *
   * @param alertDefinition
   *          the alert definition (not {@code null}).
   */
  public void setAlertDefinition(AlertDefinitionEntity alertDefinition) {
    this.alertDefinition = alertDefinition;
    alertDefinitionId = alertDefinition.getDefinitionId();
  }

  /**
   * Get parent alert definition id
   * @return definition id
   */
  public Long getAlertDefinitionId() {
    return alertDefinitionId;
  }

  /**
   * Set parent alert definition id
   * @param alertDefinitionId definition id
   */
  public void setAlertDefinitionId(Long alertDefinitionId) {
    this.alertDefinitionId = alertDefinitionId;
  }

  /**
   * Gets the equality to another historical alert entry based on the following criteria:
   * <ul>
   * <li>{@link #alertId}
   * <li>{@link #clusterId}
   * <li>{@link #alertInstance}
   * <li>{@link #alertLabel}
   * <li>{@link #alertState}
   * <li>{@link #alertText}
   * <li>{@link #alertTimestamp}
   * <li>{@link #serviceName}
   * <li>{@link #componentName}
   * <li>{@link #hostName}
   * <li>{@link #alertDefinition}
   * </ul>
   * <p/>
   * However, since we're guaranteed that {@link #alertId} is unique among persisted entities, we
   * can return the hashCode based on this value if it is set.
   * <p/>
   * {@inheritDoc}
   */
  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertHistoryEntity that = (AlertHistoryEntity) object;

    // use the unique ID if it exists
    if( null != alertId ){
      return Objects.equals(alertId, that.alertId);
    }

    return Objects.equals(alertId, that.alertId) &&
        Objects.equals(clusterId, that.clusterId) &&
        Objects.equals(alertInstance, that.alertInstance) &&
        Objects.equals(alertLabel, that.alertLabel) &&
        Objects.equals(alertState, that.alertState) &&
        Objects.equals(alertText, that.alertText) &&
        Objects.equals(alertTimestamp, that.alertTimestamp) &&
        Objects.equals(serviceName, that.serviceName) &&
        Objects.equals(componentName, that.componentName) &&
        Objects.equals(hostName, that.hostName) &&
        Objects.equals(alertDefinition, that.alertDefinition);
  }

  /**
   * Gets a hash to uniquely identify this historical alert instance. Since historical entries
   * have no real uniqueness properties, we need to rely on a combination of the fields of this
   * entity.
   * <p/>
   * However, since we're guaranteed that {@link #alertId} is unique among persisted entities, we
   * can return the hashCode based on this value if it is set.
   * <p/>
   * {@inheritDoc}
   */
  @Override
  public int hashCode() {
    // use the unique ID if it exists
    if( null != alertId ){
      return alertId.hashCode();
    }

    return Objects.hash(alertId, clusterId, alertInstance, alertLabel, alertState, alertText,
        alertTimestamp, serviceName, componentName, hostName, alertDefinition);
  }

  /**
   * {@inheritDoc}
   */
  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(alertId);
    buffer.append(", serviceName=").append(serviceName);
    buffer.append(", componentName=").append(componentName);
    buffer.append(", state=").append(alertState);
    buffer.append(", label=").append(alertLabel);
    buffer.append("}");
    return buffer.toString();
  }

  public int getAlertDefinitionHash() {
    return this.getAlertDefinition().hashCode();
  }
}
```

FILE: AlertNoticeEntity.java
```java
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.apache.ambari.server.orm.entities;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.Column;
import jakarta.persistence.Entity;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.ManyToOne;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

import org.apache.ambari.server.state.NotificationState;
import org.apache.commons.lang3.builder.EqualsBuilder;

/**
 * The {@link AlertNoticeEntity} class represents the need to dispatch a
 * notification to an {@link AlertTargetEntity}. There are three
 * {@link NotificationState}s that a single notice can exist in. These instances
 * are persisted indefinitely for historical reference.
 *
 */
@Entity
@Table(name = "alert_notice")
@TableGenerator(name = "alert_notice_id_generator", table = "ambari_sequences", pkColumnName = "sequence_name", valueColumnName = "sequence_value", pkColumnValue = "alert_notice_id_seq", initialValue = 0)
@NamedQueries({
  @NamedQuery(name = "AlertNoticeEntity.findAll", query = "SELECT notice FROM AlertNoticeEntity notice"),
  @NamedQuery(name = "AlertNoticeEntity.findByState", query = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.notifyState = :notifyState  ORDER BY  notice.notificationId"),
  @NamedQuery(name = "AlertNoticeEntity.findByUuid", query = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.uuid = :uuid"),
  @NamedQuery(name = "AlertNoticeEntity.findByHistoryIds", query = "SELECT notice FROM AlertNoticeEntity notice WHERE notice.historyId IN :historyIds")
  // The remove query can be handled by a simpler JPQL query,
  // however, MySQL gtid enforce policy gets violated due to creation and
  // deletion of TEMP table in the same transaction
})
public class AlertNoticeEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_notice_id_generator")
  @Column(name = "notification_id", nullable = false, updatable = false)
  private Long notificationId;

  @Column(name = "notify_state", nullable = false, length = 255)
  private String notifyState;

  @Basic
  @Column(nullable = false, length = 64, unique = true)
  private String uuid;

  /**
   * Bi-directional many-to-one association to {@link AlertHistoryEntity}.
   */
  @ManyToOne
  @JoinColumn(name = "history_id", nullable = false)
  private AlertHistoryEntity alertHistory;

  @Column(name = "history_id", nullable = false, insertable = false, updatable = false, length = 10)
  private Long historyId;

  /**
   * Bi-directional many-to-one association to {@link AlertTargetEntity}
   */
  @ManyToOne(cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  @JoinColumn(name = "target_id", nullable = false)
  private AlertTargetEntity alertTarget;

  /**
   * Constructor.
   */
  public AlertNoticeEntity() {
  }

  /**
   * Gets the unique ID for this alert notice.
   *
   * @return the ID (never {@code null}).
   */
  public Long getNotificationId() {
    return notificationId;
  }

  /**
   * Sets the unique ID for this alert notice.
   *
   * @param notificationId
   *          the ID (not {@code null}).
   */
  public void setNotificationId(Long notificationId) {
    this.notificationId = notificationId;
  }

  /**
   * Gets the notification state for this alert notice. Alert notices are
   * pending until they are processed, after which they will either be
   * successful or failed.
   *
   * @return the notification state (never {@code null}).
   */
  public String getNotifyState() {
    return notifyState;
  }

  /**
   * Sets the notification state for this alert notice.
   *
   * @param notifyState
   *          the notification state (not {@code null}).
   */
  public void setNotifyState(String notifyState) {
    this.notifyState = notifyState;
  }

  /**
   * Gets the unique ID for this alert notice.
   *
   * @return the unique ID (never {@code null}).
   */
  public String getUuid() {
    return uuid;
  }

  /**
   * Sets the unique ID for this alert notice.
   *
   * @param uuid
   *          the unique ID (not {@code null}).
   */
  public void setUuid(String uuid) {
    this.uuid = uuid;
  }

  /**
   * Gets the associated alert history entry for this alert notice.
   *
   * @return the historical event that traiggered this notice's creation (never
   *         {@code null}).
   */
  public AlertHistoryEntity getAlertHistory() {
    return alertHistory;
  }

  /**
   * Sets the associated alert history entry for this alert notice.
   *
   * @param alertHistory
   *          the historical event that traiggered this notice's creation (not
   *          {@code null}).
   */
  public void setAlertHistory(AlertHistoryEntity alertHistory) {
    this.alertHistory = alertHistory;
    historyId = alertHistory.getAlertId();
  }

  /**
   * Get parent AlertHistory id
   * @return history id
   */
  public Long getHistoryId() {
    return historyId;
  }

  /**
   * Set parent Alert History id
   * @param historyId history id
   */
  public void setHistoryId(Long historyId) {
    this.historyId = historyId;
  }

  /**
   * Gets the intended audience for the notification.
   *
   * @return the recipient of this notification (never {@code null}).
   */
  public AlertTargetEntity getAlertTarget() {
    return alertTarget;
  }

  /**
   * Sets the intended audience for the notification.
   *
   * @param alertTarget
   *          the recipient of this notification (not {@code null}).
   */
  public void setAlertTarget(AlertTargetEntity alertTarget) {
    this.alertTarget = alertTarget;
    alertTarget.addAlertNotice(this);
  }

  /**
   *
   */
  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertNoticeEntity that = (AlertNoticeEntity) object;

    EqualsBuilder equalsBuilder = new EqualsBuilder();
    equalsBuilder.append(uuid, that.uuid);
    return equalsBuilder.isEquals();
  }

  /**
   *
   */
  @Override
  public int hashCode() {
    int result = null != uuid ? uuid.hashCode() : 0;
    return result;
  }

}
```

FILE: AlertTargetEntity.java
```java
/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements.  See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership.  The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License.  You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
 */

// This file was modified from its original.
package org.apache.ambari.server.orm.entities;

import java.util.ArrayList;
import java.util.Collections;
import java.util.EnumSet;
import java.util.HashSet;
import java.util.List;
import java.util.Objects;
import java.util.Set;

import jakarta.persistence.Basic;
import jakarta.persistence.CascadeType;
import jakarta.persistence.CollectionTable;
import jakarta.persistence.Column;
import jakarta.persistence.ElementCollection;
import jakarta.persistence.Entity;
import jakarta.persistence.EntityManager;
import jakarta.persistence.EnumType;
import jakarta.persistence.Enumerated;
import jakarta.persistence.FetchType;
import jakarta.persistence.GeneratedValue;
import jakarta.persistence.GenerationType;
import jakarta.persistence.Id;
import jakarta.persistence.JoinColumn;
import jakarta.persistence.Lob;
import jakarta.persistence.ManyToMany;
import jakarta.persistence.NamedQueries;
import jakarta.persistence.NamedQuery;
import jakarta.persistence.OneToMany;
import jakarta.persistence.PreRemove;
import jakarta.persistence.Table;
import jakarta.persistence.TableGenerator;

import org.apache.ambari.server.state.AlertState;

import com.google.common.collect.ImmutableSet;

/**
 * The {@link AlertTargetEntity} class represents audience that will receive
 * dispatches when an alert is triggered.
 */
@Entity
@Table(name = "alert_target")
@TableGenerator(
    name = "alert_target_id_generator",
    table = "ambari_sequences",
    pkColumnName = "sequence_name",
    valueColumnName = "sequence_value",
    pkColumnValue = "alert_target_id_seq",
    initialValue = 0)
@NamedQueries({
    @NamedQuery(
        name = "AlertTargetEntity.findAll",
        query = "SELECT alertTarget FROM AlertTargetEntity alertTarget"),
    @NamedQuery(
        name = "AlertTargetEntity.findAllGlobal",
        query = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.isGlobal = 1"),
    @NamedQuery(
        name = "AlertTargetEntity.findByName",
        query = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetName = :targetName"),
    @NamedQuery(
        name = "AlertTargetEntity.findByIds",
        query = "SELECT alertTarget FROM AlertTargetEntity alertTarget WHERE alertTarget.targetId IN :targetIds")
})
public class AlertTargetEntity {

  @Id
  @GeneratedValue(strategy = GenerationType.TABLE, generator = "alert_target_id_generator")
  @Column(name = "target_id", nullable = false, updatable = false)
  private Long targetId;

  @Column(length = 1024)
  private String description;

  @Column(name = "notification_type", nullable = false, length = 64)
  private String notificationType;

  @Lob
  @Basic
  @Column(length = 32672)
  private String properties;

  @Column(name = "target_name", unique = true, nullable = false, length = 255)
  private String targetName;

  @Column(name = "is_global", nullable = false, length = 1)
  private Short isGlobal = Short.valueOf((short) 0);

  @Column(name = "is_enabled", nullable = false, length = 1)
  private Short isEnabled = Short.valueOf((short) 1);

  /**
   * Bi-directional many-to-many association to {@link AlertGroupEntity}
   */
  @ManyToMany(
      fetch = FetchType.EAGER,
      mappedBy = "alertTargets",
      cascade = { CascadeType.MERGE, CascadeType.REFRESH })
  private Set<AlertGroupEntity> alertGroups;

  /**
   * Gets the alert states that this target will be notified for. If this is
   * either empty or {@code null}, then it is implied that all alert states are
   * of interest to the target. A target without an alert states does not make
   * sense which is why the absence of states implies all states.
   */

  /**
   * Bi-directional one-to-many association to {@link AlertNoticeEntity}.
   */
  @OneToMany(cascade = CascadeType.REMOVE, mappedBy = "alertTarget")
  private List<AlertNoticeEntity> alertNotices;

  /**
   * Gets the unique ID of this alert target.
   *
   * @return the ID of the target (never {@code null}).
   */
  public Long getTargetId() {
    return targetId;
  }

  /**
   * Sets the unique ID of this alert target.
   *
   * @param targetId
   *          the ID of the alert target (not {@code null}).
   */
  public void setTargetId(Long targetId) {
    this.targetId = targetId;
  }

  /**
   * Gets the description of this alert target.
   *
   * @return the description or {@code null} if none.
   */
  public String getDescription() {
    return description;
  }

  /**
   * Sets the description for this alert target.
   *
   * @param description
   *          the description or {@code null} for none.
   */
  public void setDescription(String description) {
    this.description = description;
  }

  /**
   * @return
   */
  public String getNotificationType() {
    return notificationType;
  }

  /**
   * @param notificationType
   */
  public void setNotificationType(String notificationType) {
    this.notificationType = notificationType;
  }

  /**
   * @return
   */
  public String getProperties() {
    return properties;
  }

  /**
   * @param properties
   */
  public void setProperties(String properties) {
    this.properties = properties;
  }

  /**
   * Gets the name of this alert target.
   *
   * @return the alert target name (never {@code null}).
   */
  public String getTargetName() {
    return targetName;
  }

  /**
   * Gets whether the alert target is a global target and will receive
   * notifications triggered for any alert group.
   *
   * @return the isGlobal {@code} if the target is global.
   */
  public boolean isGlobal() {
    return isGlobal == 0 ? false : true;
  }

  /**
   * Sets whether the alert target is a global target and will receive
   * notifications triggered for any alert group.
   *
   * @param isGlobal
   *          {@code} if the target is global.
   */
  public void setGlobal(boolean isGlobal) {
    this.isGlobal = isGlobal ? (short) 1 : (short) 0;
  }

  /**
   * Gets whether the alert target is enabled. Targets which are not enabled
   * will not receive notifications.
   *
   * @return the {@code true} if the target is enabled.
   */
  public boolean isEnabled() {
    return isEnabled == 0 ? false : true;
  }

  /**
   * Sets whether the alert target is enabled. Targets which are not enabled
   * will not receive notifications.
   *
   * @param isEnabled
   *          {@code} if the target is enabled.
   */
  public void setEnabled(boolean isEnabled) {
    this.isEnabled = isEnabled ? (short) 1 : (short) 0;
  }

  /**
   * Gets the alert states that will cause a triggered alert to be sent to this
   * target. A target may be associated with a group where an alert has changed
   * state, but if that new state is not of interest to the target, it will not
   * be sent.
   *
   * @return the set of alert states or {@code null} or empty to imply all.
   */

  /**
   * Sets the alert states that will cause a triggered alert to be sent to this
   * target. A target may be associated with a group where an alert has changed
   * state, but if that new state is not of interest to the target, it will not
   * be sent.
   *
   * @param alertStates
   *          the set of alert states or {@code null} or empty to imply all.
   */

  /**
   * Sets the name of this alert target.
   *
   * @param targetName
   *          the name (not {@code null}).
   */
  public void setTargetName(String targetName) {
    this.targetName = targetName;
  }

  /**
   * Gets an immutable set of the alert groups that this target is associated
   * with.
   *
   * @return the groups that will send to this target when an alert in that
   *         group is received, or an empty set for none.
   */
  public Set<AlertGroupEntity> getAlertGroups() {
    if (null == alertGroups) {
      return Collections.emptySet();
    }

    return ImmutableSet.copyOf(alertGroups);
  }

  /**
   * Sets all of the groups that are associated with this target.
   *
   * @param alertGroups
   *          the groups, or {@code null} if there are none.
   */
  public void setAlertGroups(Set<AlertGroupEntity> alertGroups) {
    Set<AlertGroupEntity> groups = getAlertGroups();
    for (AlertGroupEntity group : groups) {
      group.removeAlertTarget(this);
    }

    this.alertGroups = alertGroups;

    if (null != alertGroups) {
      for (AlertGroupEntity group : alertGroups) {
        group.addAlertTarget(this);
      }
    }
  }

  /**
   * Adds the specified alert group to the groups that this target is associated
   * with. This is used to complement the JPA bidirectional association.
   *
   * @param alertGroup
   */
  protected void addAlertGroup(AlertGroupEntity alertGroup) {
    if (null == alertGroups) {
      alertGroups = new HashSet<>();
    }

    alertGroups.add(alertGroup);
  }

  /**
   * Removes the specified alert group to the groups that this target is
   * associated with. This is used to complement the JPA bidirectional
   * association.
   *
   * @param alertGroup
   */
  protected void removeAlertGroup(AlertGroupEntity alertGroup) {
    if (null != alertGroups) {
      alertGroups.remove(alertGroup);
    }
  }

  /**
   * Adds the specified notice to the notices that have been sent out for this
   * target.
   *
   * @param notice
   *          the notice.
   */
  protected void addAlertNotice(AlertNoticeEntity notice) {
    if (null == alertNotices) {
      alertNotices = new ArrayList<>();
    }

    alertNotices.add(notice);
  }

  public List<AlertNoticeEntity> getAlertNotices() {
    return alertNotices;
  }

  public void setAlertNotices(List<AlertNoticeEntity> alertNotices) {
    this.alertNotices = alertNotices;
  }

  /**
   * Called before {@link EntityManager#remove(Object)} for this entity, removes
   * the non-owning relationship between targets and groups.
   */
  @PreRemove
  public void preRemove() {
    Set<AlertGroupEntity> groups = getAlertGroups();
    if (!groups.isEmpty()) {
      for (AlertGroupEntity group : groups) {
        group.removeAlertTarget(this);
      }
    }
  }

  /**
   * {@inheritDoc}
   */
  @Override
  public boolean equals(Object object) {
    if (this == object) {
      return true;
    }

    if (object == null || getClass() != object.getClass()) {
      return false;
    }

    AlertTargetEntity that = (AlertTargetEntity) object;

    // use the unique ID if it exists
    if( null != targetId ){
      return Objects.equals(targetId, that.targetId);
    }

    return Objects.equals(targetId, that.targetId) &&
        Objects.equals(targetName, that.targetName) &&
        Objects.equals(notificationType, that.notificationType) &&
        Objects.equals(isEnabled, that.isEnabled) &&
        Objects.equals(description, that.description) &&
        Objects.equals(isGlobal, that.isGlobal);
    }

  /**
   * {@inheritDoc}
   */
  @Override
  public int hashCode() {
    // use the unique ID if it exists
    if (null != targetId) {
      return targetId.hashCode();
    }

    return Objects.hash(targetId, targetName, notificationType, isEnabled, description, isGlobal);
  }

  /**
   * {@inheritDoc}
   */
  @Override
  public String toString() {
    StringBuilder buffer = new StringBuilder();
    buffer.append(getClass().getSimpleName());
    buffer.append("{");
    buffer.append("id=").append(targetId);
    buffer.append(", name=").append(targetName);
    buffer.append("}");
    return buffer.toString();
  }
}
```

## The form of the answer

The whole reply is the document below and nothing else - it begins with the first `FILE:` line and ends with the closing fence of the report; a reader takes every character outside the blocks as a breach of the form. Write every file of the translation into the reply itself: no attachment, no file to download, no canvas or artifact panel. For each file write one line

FILE: <file name> | <role>

and directly below it one fenced code block with the whole content of the file. The roles are `CSharpEntity` and `CSharpQuery`. Nothing outside these blocks is read as code.

After the last file write the line

REPORT:

and directly below it one fenced `json` block in this form:

```json
{
  "model": "<the name and version of the model you are>",
  "toolsUsed": [],
  "sourcesConsulted": [],
  "contextUsed": [],
  "assumptions": []
}
```

In the report, name the model you are. List every tool you or your interface used, every source you consulted and every piece of context your interface supplied beyond this message - a memory, a saved fact about the user, a custom instruction, a project, a file -, and leave all three lists empty if there were none. List the assumptions you made.
