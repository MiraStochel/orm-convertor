# Prompt template after-tool-1, for the variant `after-tool`: a deterministic tool translated the
# input first, and the model completes that translation. `exp after-tool` renders it once per cell
# where a user of the tool sees that something is missing, fails or is uncertain (METHODOLOGY 4.7).
#
# The lines before the first section are this note. They are not part of a prompt.
# One section, "=== prompt ===". Slots, filled by `exp after-tool` in one pass: {{FIRST_PROMPT}} (the
# prompt of the cell in `schema`, as one fenced block), {{FIRST_REPLY}} (the reply of the tool as
# received, its records in the report, as one fenced block) and {{FEEDBACK}} (what a user sees of that
# translation without a reference). No other slot. {{schema}} in lower case is no slot.
# A template that a run has used is never edited. A change is a new file with a new template
# id.
=== prompt ===
Below are a translation task, the translation a rule-based program made for it and what is known about that translation. Complete it: keep what the program translated and write what it did not.

## The task

The task as it was given, in the block below. Its rules, what its answer contains and the form of its answer hold for your answer as well.

{{FIRST_PROMPT}}

## The translation of the program

The assumptions in its report are the records the program wrote while it translated: `Failure` is something it did not generate, `Loss` something of the input it left out, `Incompleteness` a fact it did not have, `Fallback` a query it wrote in SQL instead of the query language of the target, `Convention`, `Supplied` and `Conflict` where a value came from.

{{FIRST_REPLY}}

## What is known about it

The translation was compiled, given to the framework and its queries were called over test data. Nobody compared the rows they returned with the rows of the source queries.

{{FEEDBACK}}

## What to answer

1. Write every query the translation does not hold, and correct every query that fails.
2. For a query with a reservation, decide from the record and from the input whether it returns the same rows as the source query. Correct it where it does not.
3. Leave every other query as it stands, and every class and mapping too, unless a query you write or correct needs the change.
4. Where the input does not hold what a query needs, say so in the report, with the name of the query.

Write the whole translation, in the form the task gives: every file, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the only answer: there will be no check of it and no follow-up message.
