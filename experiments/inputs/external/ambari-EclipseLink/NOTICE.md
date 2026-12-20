# Notice

The files under `files/` are an excerpt of a third-party project. They are not the whole project and not an unchanged copy of it. `LICENSE.txt` is the licence of the project.

- The notes that name the project, the commit and the path of every file, say whether it was changed, and mark each changed place are in *Changes in the files* at the end of this document; the files hold none of them, so a prompt shows the code alone. A changed file of a project under the Apache License 2.0 keeps one line saying that it was modified from its original.
- `schema.sql` and `fixture.sql` are not files of the project. Their opening note says what they were made from. They hold tables and no rows.
- The description below was kept with the excerpt where this input was taken from. It covers the whole excerpt. This input holds the code files of `entities/`, without their folders.
- Where the description or a note says `README.md`, it means this document. "The tool" in them is the program the excerpt was first prepared for.
- Changed for this input, in the files and in the description: the first word of a note, references to numbered records of the place of origin, and line endings.

---

## Apache Ambari: alerts

- **Project:** [apache/ambari](https://github.com/apache/ambari), a manager of Hadoop clusters;
  JPA entities on EclipseLink 4.0.2, `jakarta.persistence` annotations.
- **Commit:** `a01b6745cf618b20accde2e670b7c78115c21367` (2026-09-23).
- **Licence:** Apache License 2.0, [`LICENSE.txt`](LICENSE.txt) and the project's `NOTICE` file, reproduced at the end of this document.
  The project's own `LICENSE.txt` appends the licences of subcomponents it bundles; none of them
  is part of this excerpt, so the copy here stops at the end of the Apache License.
- **Taken from:** `ambari-server/src/main/java/org/apache/ambari/server/orm/entities/`, the six
  alert entities of its 98 - definitions, groups, targets, the current alert, its history and
  the notices sent for it, with two many-to-many relations through join tables.

### Schema

`schema.sql` is the project's `ambari-server/src/main/resources/Ambari-DDL-SQLServer-CREATE.sql`
at the same commit, cut down to the six alert tables, the two join tables (`alert_grouping`,
`alert_group_target`), `alert_target_states` and `ambari_sequences`, which the `@TableGenerator`
of every entity names; the foreign keys to `clusters`, the indexes and the inserted data are left
out, and every table is qualified with `{{schema}}`.

### What was changed

Ambari keeps its queries in `@NamedQuery` annotations on the entities and runs them with
`createNamedQuery`; the tool reads a named query where it is defined, so the queries stay in the
annotations. Every change is marked in the file where it stands, with a note above the query,
and the opening note of each file counts the changes it carries.

1. **The six named queries that delete are left out**, each with a note in place of its
   annotation: the tool translates read-only queries.
2. **Two queries are left out**, each with a note in place of its annotation:
   `AlertDefinitionEntity.findByServiceMaster` names an enum constant by its Java path
   (`ad.sourceType <> org.apache.ambari.server.state.alert.SourceType.AGGREGATE`), which the tool
   does not read as a value;
   `AlertGroupEntity.findByAssociatedDefinition` asks `MEMBER OF` a many-to-many with the whole
   entity as the parameter.
3. **The six enum-typed columns are rewritten as `String`**, with their accessors and with the
   original text above each: `scope` and `sourceType` of `AlertDefinitionEntity`,
   `maintenanceState` and `firmness` of `AlertCurrentEntity`, `alertState` of
   `AlertHistoryEntity` and `notifyState` of `AlertNoticeEntity`. Every one of them is
   `@Enumerated(EnumType.STRING)`, so the column holds the constant's name and a `String` reads
   the same rows. The enums (`Scope`, `SourceType`, `MaintenanceState`, `AlertFirmness`,
   `AlertState`, `NotificationState`) live outside the excerpt and the tool reads no enum, so
   their names went into the generated classes as types nobody declares: the first check of
   the experiment run found the Dapper, EF Core and NHibernate translations of the excerpt not
   compilable for it (2026-10-24). With the columns as `String`, the four queries that compare
   them with a parameter (`AlertCurrentEntity.findByService`,
   `AlertDefinitionEntity.findBySourceType`, `AlertHistoryEntity.findAllInClusterWithState`,
   `AlertNoticeEntity.findByState`) are back as the project wrote them.
4. **One association to an entity outside the excerpt is left out** with its accessors, with a
   note in its place: `AlertDefinitionEntity.clusterEntity`, a read-only `@ManyToOne` over
   `cluster_id` (`insertable = false, updatable = false`) to `ClusterEntity`, which the same check
   found in the generated classes as a type nobody declares. The column stays as the project's
   `clusterId` beside it; `ClusterEntity` itself refers to most of Ambari's model.
5. **One element collection is left out** with its accessors, with a note in its place:
   `AlertTargetEntity.alertStates` (`@ElementCollection Set<AlertState>` over
   `alert_target_states`). A collection table is not a column of the entity's table and the tool
   does not translate it, and its element is the enum of change 3.
6. **No read-only query is rewritten.** The eight queries of `AlertCurrentEntity` with a path
   through an association in a condition (`alert.alertHistory.clusterId = :clusterId`,
   `alert.alertHistory.alertDefinition.definitionName = :definitionName`) stand as the project
   wrote them: the tool reads a path to the referenced key as the foreign key column and every
   other path as an implicit join.
7. **The query hints stand as the project wrote them** (`eclipselink.query-results-cache` on
   `AlertDefinitionEntity.findByName`); the tool reports each as a dropped hint.

---

## The NOTICE file of the project

```text
Apache Ambari
Copyright 2011-2013 The Apache Software Foundation

This product includes software developed at The Apache Software
Foundation (http://www.apache.org/).

Resource management library derived from Kokki, which is under following copyright:
 
Copyright (c) 2009 Samuel Stauffer <samuel@descolada.com>
All rights reserved.

Jinja2 and MarkupSafe, used by the resource management library:

Copyright 2007 Pallets
Copyright 2010 Pallets
```

---

## Changes in the files

The notes below stood as comments in the files until 2026-12-20 and were moved here, so that a prompt holds the code without them. Each note is kept as it was written; "the tool" in them is the program the excerpt was first prepared for. A changed file keeps one line saying that it was modified from its original, as section 4(b) of the Apache License 2.0 asks.

### `AlertCurrentEntity.java`

    Excerpt note: taken from apache/ambari at a01b674, ambari-server/src/main/java/org/apache/ambari/server/orm/entities/AlertCurrentEntity.java.
    Changed: of its 13 named queries, 3 that write are left out, each with a note above it; the rest stand as the project wrote them.
    The two enum-typed columns (maintenanceState, firmness) are rewritten as String with their accessors, each with the original text above it. See README.md.
    Excerpt note: "AlertCurrentEntity.removeByHistoryId" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    The remove queries can be handled by a simpler JPQL query,
    however, MySQL gtid enforce policy gets violated due to creation and
    deletion of TEMP table in the same transaction
    Excerpt note: "AlertCurrentEntity.removeByHistoryIds" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "AlertCurrentEntity.removeByDefinitionId" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: rewritten. The enum MaintenanceState is not part of the excerpt and the tool reads no enum; the column holds the constant's name (EnumType.STRING), so a String reads the same rows; the project wrote:
      @Column(name = "maintenance_state", length = 255)
      @Enumerated(value = EnumType.STRING)
      private MaintenanceState maintenanceState = MaintenanceState.OFF;
    Excerpt note: rewritten. The enum AlertFirmness is not part of the excerpt and the tool reads no enum; the column holds the constant's name (EnumType.STRING), so a String reads the same rows; the project wrote:
      @Column(name = "firmness", nullable = false)
      @Enumerated(value = EnumType.STRING)
      private AlertFirmness firmness = AlertFirmness.HARD;
    Excerpt note: rewritten with the column; the project typed the accessors MaintenanceState.
    Excerpt note: rewritten with the column; the project typed the accessors AlertFirmness.

### `AlertDefinitionEntity.java`

    Excerpt note: taken from apache/ambari at a01b674, ambari-server/src/main/java/org/apache/ambari/server/orm/entities/AlertDefinitionEntity.java.
    Changed: of its 9 named queries, 1 the tool reads in no form is left out, with a note above it; the rest stand as the project wrote them.
    The two enum-typed columns (scope, sourceType) are rewritten as String with their accessors, each with the original text above it; the association "clusterEntity" to ClusterEntity, which is outside the excerpt and only shadows the column clusterId, is left out with its accessors. See README.md.
    Excerpt note: "AlertDefinitionEntity.findByServiceMaster" is left out: it names an enum constant by its Java path (ad.sourceType <> org.apache.ambari.server.state.alert.SourceType.AGGREGATE), which the tool does not read as a value.
    Excerpt note: the association "clusterEntity" (@ManyToOne over cluster_id, insertable = false, updatable = false) is left out: ClusterEntity is not part of the excerpt, and the column it stands on is already read as clusterId above.
    Excerpt note: rewritten. The enum Scope is not part of the excerpt and the tool reads no enum; the column holds the constant's name (EnumType.STRING), so a String reads the same rows; the project wrote:
      @Column(name = "scope", length = 255)
      @Enumerated(value = EnumType.STRING)
      private Scope scope;
    Excerpt note: rewritten. The enum SourceType is not part of the excerpt and the tool reads no enum; the column holds the constant's name (EnumType.STRING), so a String reads the same rows; the project wrote:
      @Column(name = "source_type", nullable = false, length = 255)
      @Enumerated(value = EnumType.STRING)
      private SourceType sourceType;
    Excerpt note: getCluster and setCluster are left out with the association they access.
    Excerpt note: rewritten with the column; the project typed the accessors Scope.
    Excerpt note: rewritten with the column; the project typed the accessors SourceType.

### `AlertGroupEntity.java`

    Excerpt note: taken from apache/ambari at a01b674, ambari-server/src/main/java/org/apache/ambari/server/orm/entities/AlertGroupEntity.java.
    Changed: of its 6 named queries, 1 the tool reads in no form is left out, each with a note above it; the rest stand as the project wrote them. See README.md.
    Excerpt note: "AlertGroupEntity.findByAssociatedDefinition" is left out: it asks MEMBER OF a many-to-many with the whole entity as the parameter, which the tool reads in no form.

### `AlertHistoryEntity.java`

    Excerpt note: taken from apache/ambari at a01b674, ambari-server/src/main/java/org/apache/ambari/server/orm/entities/AlertHistoryEntity.java.
    Changed: of its 10 named queries, 2 that write are left out, each with a note above it; the rest stand as the project wrote them.
    The enum-typed column alertState is rewritten as String with its accessors, with the original text above it. See README.md.
    Excerpt note: "AlertHistoryEntity.removeByDefinitionId" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: "AlertHistoryEntity.removeInClusterBeforeDate" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: rewritten. The enum AlertState is not part of the excerpt and the tool reads no enum; the column holds the constant's name (EnumType.STRING), so a String reads the same rows; the project wrote:
      @Enumerated(value = EnumType.STRING)
      @Column(name = "alert_state", nullable = false, length = 255)
      private AlertState alertState;
    Excerpt note: rewritten with the column; the project typed the accessors AlertState.

### `AlertNoticeEntity.java`

    Excerpt note: taken from apache/ambari at a01b674, ambari-server/src/main/java/org/apache/ambari/server/orm/entities/AlertNoticeEntity.java.
    Changed: of its 5 named queries, 1 that write is left out, with a note above it; the rest stand as the project wrote them.
    The enum-typed column notifyState is rewritten as String with its accessors, with the original text above it. See README.md.
    Excerpt note: "AlertNoticeEntity.removeByHistoryIds" is left out: it is a bulk delete statement, which changes the rows other queries read; the tool translates read-only queries.
    Excerpt note: rewritten. The enum NotificationState is not part of the excerpt and the tool reads no enum; the column holds the constant's name (EnumType.STRING), so a String reads the same rows; the project wrote:
      @Enumerated(value = EnumType.STRING)
      @Column(name = "notify_state", nullable = false, length = 255)
      private NotificationState notifyState;
    Excerpt note: rewritten with the column; the project typed the accessors NotificationState.

### `AlertTargetEntity.java`

    Excerpt note: taken from apache/ambari at a01b674, ambari-server/src/main/java/org/apache/ambari/server/orm/entities/AlertTargetEntity.java.
    Changed: the element collection of enums (alertStates) is left out with its accessors, each with a note in its place; its named queries stand as the project wrote them. See README.md.
    Excerpt note: the element collection "alertStates" (@ElementCollection Set<AlertState> over alert_target_states) is left out: a collection table is not a column of this entity's table and the tool does not translate it, and its element is an enum outside the excerpt.
    Excerpt note: getAlertStates is left out with the element collection it accesses.
    Excerpt note: setAlertStates is left out with the element collection it accesses.

### `schema.sql` and `fixture.sql`

The note that opened both scripts until 2026-12-20, when it was moved here because the DDL of `schema.sql` is the database section of a prompt of the variant `schema`:

    Excerpt note: taken from apache/ambari at a01b674, ambari-server/src/main/resources/Ambari-DDL-SQLServer-CREATE.sql.
    Changed: only the tables the excerpt maps are kept - the six alert tables, the two join tables
    alert_grouping and alert_group_target, and ambari_sequences, which the @TableGenerator of every
    entity names; the rest of the script (the other tables, the indexes, the inserted data) is left
    out. Every table is qualified with {{schema}}, the schema the caller creates, where the script
    creates in the default schema. The two foreign keys to clusters (alert_definition.cluster_id,
    alert_history.cluster_id) are left out, because clusters is outside the excerpt; the table
    alert_target_states of the element collection the excerpt leaves out stays, as the project has
    it. Column types, defaults, constraint names and the unnamed constraints are the script's own.
    
    The test suites put these tables, empty, into a schema of their own as the catalog of the
    excerpt.
