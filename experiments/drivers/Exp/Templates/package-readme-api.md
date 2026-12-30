# Attempts over an API

`prompts/` holds {{PROMPTS}} prompts. The program in `bin/` sends each of them once, alone, to one model over its API and saves the reply. Nothing is installed.

## Steps

1. **The model.** Open `model.json` and fill in the three values in angle brackets or zero, unless they are filled in already:

   | Field | Content |
   |---|---|
   | `url` | the address of the API, up to and with `/v1` |
   | `model` | the identifier of the model |
   | `maxTokens` | the largest output the model allows, reasoning included |

2. **The key.** Put the API key into the environment variable `API_KEY`, in the terminal of step 3. PowerShell: `$env:API_KEY = "<key>"`. Linux and macOS: `export API_KEY=<key>`. The key is written into no file, and the program refuses a `model.json` that holds one.

3. **The run.** In the folder, Windows: `.\run.cmd`. Linux and macOS: `sh run.sh`. The program prints a line per prompt and writes the replies under `attempts/`. When it stops early, the same command goes on where it stopped; with `--retry-failed` at its end it also repeats the requests that failed.

4. **Back.** Delete `bin/` and send the whole folder back, as an archive.

## Good to know

- Size: {{PROMPTS}} requests, about {{TOKENS}} tokens of input in all (an estimate). The output is not estimated. The owner of the key pays for both.
- `protocol` in `model.json` is `openai` for every API that speaks Chat Completions. For the API of Anthropic it is `anthropic`, with the `url` `https://api.anthropic.com`.
- `effort` is the reasoning effort. Its line is removed for a model that takes none.
- On Linux the program needs the ICU library (`libicu`), which a desktop system has.
- `model.json` is not changed after the first request, and nothing else in the folder is changed at all: the prompts are checked by their hashes when the folder comes back.
