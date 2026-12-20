## Evidence: CBACT04C converted to C#

Source: `aws-samples/aws-mainframe-modernization-carddemo` at `59cc6c2`, read only. Model: gpt-5.5 through the API Management gateway. Starforge took 5 min.

Every test runs the original COBOL's recorded result against the converted program and compares every output field, the return code and abends. Feedback tests may go back to the repair step; hidden tests never reach any agent.

| | Feedback tests | Hidden tests | Byte-identical (hidden) |
|---|---|---|---|
| Before repair | 19/19 | 29/29 | 29/29 |
| Final | 19/19 | 29/29 | 29/29 |

**Repair rounds:** 0

Tokens: 111,675 in, 80,462 out; about $3.27 at list price.
Byte differences outside compared fields are in unused record areas (FILLER); see the lab's byte-difference report.
