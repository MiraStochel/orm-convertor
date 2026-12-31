# Attempts with a model you bring

`prompts/` holds {{PROMPTS}} prompts. Each is one task for a language model. Each is given once, alone, to the same model, in a new conversation that holds nothing else, and the reply is saved unchanged. Then two forms are filled in and the folder goes back. Nothing is graded here.

This file is the whole instruction. It is written for a person, and for an agent that is shown this folder and told to do what it says.

## Two roles

| Role | Who | What it does |
|---|---|---|
| the model | the language model that is measured | answers one prompt. It gets that prompt and nothing else: not this file, not another prompt, not another reply |
| the operator | a person, or an agent | gives each prompt to the model, saves each reply, fills in the forms. The operator never answers a prompt, never changes a reply, and never tells the model anything beyond the prompt |

For an agent as the operator:

- Every attempt is a new process of a command-line client, started by a command. It is not a sub-agent, not a tool call that returns text, and not a turn of the agent's own conversation: each of those carries the agent's context to the model.
- The agent does not answer a prompt itself, also not one the client failed on.
- The agent copies files. It does not need to read a prompt or a reply, and it does not summarize, repair or complete one.
- An agent that cannot start a separate clean conversation makes no attempt. It writes why into `notes` of `environment.json` and stops.

## Before the first prompt

- Choose one model and one reasoning effort, and keep both for every prompt.
- Choose one way and keep it: **a chat** in a browser or an app, or **a command-line client** that takes one prompt and prints one reply (a coding agent started without its interactive screen).
- Turn off everything that gives the model more than the prompt: web search, tools, code execution, access to files, connectors, memory, personalization, custom instructions, projects, earlier conversations.

## One attempt

One attempt is one file of `prompts/`. The attempts are made in any order, one after another or several at a time.

**In a chat:**

1. Start a new chat.
2. Open the prompt file in a plain text editor, copy all of it, paste it as one message and send it. A site that turns a long pasted text into an attachment by itself does no harm.
3. Wait until the reply ends.
4. Copy the whole reply with the copy button of the site and save it under the name of the prompt file in `replies/`.

**With a command-line client:**

1. Make a new empty folder outside this folder and outside any repository, and start the client there. No instruction file the client reads by itself (`AGENTS.md`, `CLAUDE.md` and the like) is in that folder or above it, and the instructions of the user account are off where the client has an option for it.
2. Start the client once, without its interactive screen, with its tools off, and give it the content of the prompt file as its one message: on its standard input, or as a file it is told to send. The prompt is not typed, not pasted into a terminal and not put into another text.
3. Save the final message of the client under the name of the prompt file in `replies/`. The file holds that message and nothing else: no banner, no log, no line of the terminal.
4. Use the same command for every prompt. Only the two file names differ.

**In both ways:**

- The prompt goes in unchanged, with nothing before it and nothing after it.
- One prompt, one reply. No second message: no "continue", no answer to a question of the model. A reply that stops early is saved as it is.
- The reply is saved as it came: nothing is corrected, shortened, reformatted or completed.
- An attempt is not made again because its reply looks wrong, short or like a refusal. That reply is the result.
- An attempt is made again in two cases only. No reply came (an error, a time limit, a usage limit): it is made again, and `note` of its row says what happened. A rule above was broken (a second message, a tool or a search used, another model answered): its reply is kept as `replies/<name>.refused-1.md`, with `<name>` the name of the prompt file without `.md`, the attempt is made again, and `note` of its row says which rule.
- Where the site or the client refuses a prompt every time, for its length or for anything else, no reply is saved: the row gets `failed` in `status` and the reason in `note`. A prompt is never shortened or split.

## The three things to fill in

**1. `replies/`**: one file for every prompt, with the same name, for example `replies/c0bc6cdbf09.md` for `prompts/c0bc6cdbf09.md`.

**2. `attempts.tsv`**: one row for every prompt, with tabs between its columns. The header, the order of the rows and the columns that are filled in already stay as they are. Of a row, only these columns are written, each where the site or the client shows the value:

| Column | Content |
|---|---|
| `startedUtc` | when the attempt started, in UTC, as `2026-01-31T14:05:00Z` |
| `seconds` | how long it took, as `83.5` |
| `tokensIn`, `tokensOut`, `tokensReasoning` | the tokens the client reports for the attempt |
| `status` | `failed` for a prompt that got no reply; otherwise empty |
| `note` | what went otherwise in this attempt; otherwise empty |

A value that was not measured stays empty. An estimate is never written. A chat shows none of these values, so in a chat the file is touched only for a `failed` or a `note`.

**3. `environment.json`**: once, for all attempts.

| Field | Content |
|---|---|
| `way` | `chat` or `client` |
| `model` | the name of the model exactly as the site or the client shows it |
| `effort` | the reasoning effort or mode, as the site or the client names it; empty where the model has none |
| `client` | chat: the address of the site. Client: its name and version, as `example-cli 1.2.3` |
| `command` | client: the command of one attempt with all its options, with `PROMPT` and `REPLY` in place of the two files. Chat: empty |
| `account` | `free`, or the name of the paid plan, or `API key` |
| `dates` | the days of the attempts, as `["2026-01-31"]` |
| `trainingCutoff` | the training cutoff the vendor states for the model, as `2026-06`; empty where it states none |
| `operator` | `person`, or `agent` with the model that ran this folder, as `agent: example-model-1` |
| `notes` | anything that went otherwise and belongs to no single attempt: what could not be turned off, what the client adds to a prompt by itself, a change of the day or the version |

## Before the folder goes back

1. `replies/` has {{PROMPTS}} files with the names of the prompt files, apart from the rows marked `failed` and the kept `.refused-` files.
2. The replies, `attempts.tsv` and `environment.json` are searched for the name, the e-mail address and the user name of the account, and for paths of the machine (the home folder, the folder of the attempts). Each occurrence is replaced by `[redacted]`, and `note` of the row says so. Nothing else in a reply is changed.
3. `attempts.tsv` still has {{PROMPTS}} rows under its header, every row with the same number of tabs as the header.
4. `environment.json` is still valid JSON, with `way`, `model`, `client`, `account` and `dates` filled in.
5. Nothing else was changed, added or removed: `prompts/`, `package.json`, `NOTICES/` and this file are as they came. The prompts are checked by their hashes when the folder comes back.
6. The whole folder goes back, as one archive.

## Good to know

- Size: {{PROMPTS}} attempts, about {{TOKENS}} tokens of input in all (an estimate). The longest prompt has {{LONGEST}} characters. The output is not estimated; one reply can have several tens of thousands of tokens. The attempts use the quota of the plan.
- A person or an agent that has seen the expected results of these tasks does not make the attempts.
- The folder is kept apart from any project that works on these tasks, and no result, review or other model's reply is put beside it.
- `NOTICES/` holds the licence notices of the third-party code some prompts quote. It is no part of a prompt.
