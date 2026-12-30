# Attempts in a web chat

`prompts/` holds {{PROMPTS}} prompts. Each is sent once, alone, to one model in a web chat, and the reply is saved.

## Before the first prompt

- Choose one model and keep it for every prompt.
- Turn off web search, tools and code execution, connectors, memory, personalization and custom instructions. Use no project and attach no file.

## For each file in `prompts/`

1. Start a new chat.
2. Open the file in a plain text editor, copy all of it, paste it as one message and send it. A site that turns a long pasted text into an attachment by itself does no harm.
3. Wait until the reply ends. Send nothing more: no "continue", no answer to a question of the model.
4. Copy the whole reply with the copy button of the site and save it, unchanged, under the name of the prompt file in `replies/`.

Where the site refuses a prompt, for its length or for anything else, or answers with another model than the chosen one, no reply is saved: the name of the file and what happened go into `notes` of `environment.json`. A chat that got a second message, or ran with search or a tool on, is noted the same way and the prompt is sent again in a new chat.

## At the end

Fill in `environment.json`:

| Field | Content |
|---|---|
| `model` | the name of the model exactly as the site shows it, with its mode or effort where it has one |
| `client` | the address of the site |
| `account` | `free`, or the name of the paid plan |
| `dates` | the days of the attempts, as `["2026-01-31"]` |
| `trainingCutoff` | the training cutoff the vendor states for the model, as `2026-06`; empty where it states none |
| `notes` | anything that went otherwise |

Search the replies for your name and your e-mail address and replace each by `[redacted]`. Then send the whole folder back, as an archive.

## Good to know

- Size: {{PROMPTS}} messages, about {{TOKENS}} tokens of input in all (an estimate). The longest prompt has {{LONGEST}} characters. The attempts use the quota of the plan.
- A person who has seen the expected results of these tasks does not make the attempts.
- The other files of the folder stay as they are: the prompts are checked by their hashes when the folder comes back.
