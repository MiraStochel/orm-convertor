# Prompt template repair-1, for the variant `repair`: a second request after a first attempt
# that left something to repair. `exp repair` renders it once per attempt, never per cell.
#
# The lines before the first section are this note. They are not part of a prompt.
# One section, "=== prompt ===". Slots, filled by `exp repair` in one pass: {{FIRST_PROMPT}} (the
# prompt of the first attempt, as one fenced block), {{FIRST_REPLY}} (its reply as received, as
# one fenced block) and {{FEEDBACK}} (what the judge found in that reply after normalization,
# without anything of the reference). No other slot. {{schema}} in lower case is no slot.
# A template that a run has used is never edited. A change is a new file with a new template
# id.
=== prompt ===
Below are a translation task, the answer that was given to it and what a check of that answer found. Answer the task again and correct what the check found.

## The task

The task as it was given, in the block below. Its rules, what its answer contains and the form of its answer hold for this answer as well.

{{FIRST_PROMPT}}

## The answer that was given

{{FIRST_REPLY}}

## What the check found

The check compiled the files of that answer against the target framework of the task, let the framework accept the mapping, ran every query over test data and compared its rows with the rows the source query returns over the same data. It never shows the expected rows.

{{FEEDBACK}}

## What to answer

Write the whole answer again, in the form the task gives: every file of the translation, each one whole, then the report - also the files that stay as they were, and no list of changes. Nothing before the first `FILE:` line and nothing after the report. This is the last answer: there will be no further check and no follow-up message.
