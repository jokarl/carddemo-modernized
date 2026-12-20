# carddemo-modernized

Lab target for the COBOL conversion factory (see [jokarl/labs](https://github.com/jokarl/labs), folders `agent-factory` and `cobol-modernization`). The COBOL comes from [AWS CardDemo](https://github.com/aws-samples/aws-mainframe-modernization-carddemo) at a pinned commit; the factory reads it and never writes to it.

**To convert a program:** open an issue with the *Convert a COBOL program* form. The factory posts a plan on the issue (source, copybooks, batch job, the tests generated from the original). A maintainer replies `/approve`; the factory then converts the program, tests it against the original's recorded results, repairs on the feedback tests, and keeps one comment on the issue up to date while it works. It ends with a draft pull request under `modernized/<language>/<PROGRAM>/` with an evidence report. When a repair taught it something, a second pull request proposes a rule for `modernized/learned-rules.md`.

Only a code owner can approve and merge. Commands on an issue, from the owner or a collaborator: `/approve`, `/stop`.
