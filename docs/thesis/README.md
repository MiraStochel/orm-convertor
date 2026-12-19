# Master thesis

The whole thesis is one file, `DP_ORMorpher.tex`: the metadata, both abstracts, the settings, the macros, the title pages and the text. Beside it are only `bibliography.bib` (the bibliography entries) and `img/logo-en.pdf` (the faculty logo of the title page).

It is based on the MFF UK template [thesis-en](https://gitlab.mff.cuni.cz/teaching/thesis-templates/thesis-en) (Martin Mareš, Arnošt Komárek, Michal Kulich; CC-0 licence). The use of the faculty logo is governed by the Dean's directive 5/2016.

## Compiling the thesis

LuaLaTeX and `biber` are needed; `latexmk` runs both as many times as it takes.

```sh
latexmk -lualatex DP_ORMorpher
```

The result is `DP_ORMorpher.pdf` in the PDF/A-2u format.

## Printing the abstracts

The abstract is submitted to SIS beside the thesis in English and in Czech, each as a PDF of its own. The text of both abstracts is in the main file, in the macros `\Abstract` and `\AbstractCS`; the stand-alone PDF is made from the same file by the switch `\AbstractOnly`:

```sh
lualatex -jobname=abstract-en "\def\AbstractOnly{en}\input{DP_ORMorpher}"
lualatex -jobname=abstract-cs "\def\AbstractOnly{cs}\input{DP_ORMorpher}"
```

| Switch | Output | Content |
|---|---|---|
| `\def\AbstractOnly{en}` | `abstract-en.pdf` | the text of `\Abstract` |
| `\def\AbstractOnly{cs}` | `abstract-cs.pdf` | the text of `\AbstractCS`, hyphenated as Czech |

One pass is enough and `biber` is not needed. The main file does not change and `DP_ORMorpher.pdf` stays as it was, because the output takes its name from `-jobname`.
