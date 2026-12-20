# COBOL Dependency Diagram

> This is a visualization, not independent dependency discovery or proof of complete REKT evidence. See `dependency-map.json` evidence diagnostics and analysis insights for sources and limitations.

```mermaid
graph TB
    %% Deterministic view of supplied relationships, not proof of complete REKT evidence.
    N0["CEE3ABD"]
    N1["CVACT01Y.cpy"]
    N2["CVACT03Y.cpy"]
    N3["CVTRA01Y.cpy"]
    N4["CVTRA02Y.cpy"]
    N5["CVTRA05Y.cpy"]
    N6["carddemo/cbl/CBACT04C.cbl"]
    N6 -->|"CALL"| N0
    N6 -->|"COPY"| N1
    N6 -->|"COPY"| N2
    N6 -->|"COPY"| N3
    N6 -->|"COPY"| N4
    N6 -->|"COPY"| N5

```