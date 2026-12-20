# COBOL to C# .NET Migration Report
Generated: 2026-12-20 11:49:19 UTC
Total Migration Time: 00:05:48.7575139

## 📊 Migration Overview
- **Source Files**: 6 COBOL files
- **Generated Files**: 6 C# files
- **Dependencies Found**: 6
- **Copybooks Analyzed**: 5
- **Average Dependencies per Program**: 6.0


## Assisted conversion

All 1 program(s) Verified.

### Verified (1)

Complete parser evidence; no assumptions.
- carddemo/cbl/CBACT04C.cbl

### Converted with assumptions (0)

None.

### Blocked (0)

None.

### Skipped: low confidence (0)

None.

## 🔍 Conversion Parity (preview)

### Bounded parity repairs

| Source | Attempts | Batches | Accepted | Remaining issue |
|---|---|---|---|---|
| carddemo/cbl/CBACT04C.cbl | 1 | - | 1 | - |

Structural coverage of the generated C# against the COBOL each file came from. Threshold `MIN_PROGRAM_SCORE=0.75`, gate `ON_LOW_SCORE=warn`.

- Evaluated: **6**, not evaluated: **0**
- Average score: **0.99**
- Scored against reduced evidence: **6** of 6
  (see each program's evidence notes: unavailable copybook fields are excluded, and directly declared copybook members do not establish nested COPY or storage-layout equivalence)
- Failing parity: **0**

All evaluated programs meet the threshold.

Parity measures structural representation, not behavioural equivalence. A passing score means the COBOL procedures, fields, `CALL` targets and SQL tables are visible in the generated code — it does not mean the logic is correct.

## 🧱 Compile Status

**The generated project compiles** (`dotnet build`, 0 errors).

| Round | Errors | Files repaired | Repairs rejected |
|---|---|---|---|
| 0 | 0 | 0 | 0 |


## Runtime implementation requirements

The source-backed CICS/SQL operations were passed to code generation, not rejected because target adapters did not already exist. See runtime-implementation-requirements.json for the original operations and bindings. **Runtime behavior is not verified by compilation or name-based parity.** Exercise persistence, SQL results, status/error paths, transactions and control transfers before claiming application equivalence.

### Initial C# compiler-repair history

## 🧱 Compile Status

**The generated project compiles** (`dotnet build`, 0 errors).

| Round | Errors | Files repaired | Repairs rejected |
|---|---|---|---|
| 0 | 0 | 0 | 0 |

## 🗂️ File Mapping
| COBOL File | C# File | Type |
|------------|-----------|------|
| CBACT04C.cbl | Cbact04cService | Program |
| CVTRA01Y.cpy | Cvtra01y | Copybook |
| CVACT03Y.cpy | Cvact03y | Copybook |
| CVTRA02Y.cpy | Cvtra02y | Copybook |
| CVACT01Y.cpy | Cvact01y | Copybook |
| CVTRA05Y.cpy | Cvtra05y | Copybook |

## 🔗 Dependency Analysis
### Most Used Copybooks
- **CVACT01Y.cpy**: Used by 1 programs
- **CVACT03Y.cpy**: Used by 1 programs
- **CVTRA01Y.cpy**: Used by 1 programs
- **CVTRA02Y.cpy**: Used by 1 programs
- **CVTRA05Y.cpy**: Used by 1 programs

## 📈 Migration Metrics
- **Files per Minute**: 1.0
- **Average File Size**: 9614 characters
- **Total Lines of Code**: 736

## 🚀 Next Steps
1. Review generated Java files for accuracy
2. Run unit tests (if UnitTestAgent is configured)
3. Check dependency diagram for architecture insights
4. Validate business logic in converted code
5. Configure Quarkus application properties

## 📁 Generated Files
- `dependency-map.json` - Complete dependency analysis
- `dependency-diagram.md` - Mermaid dependency visualization
- `migration-conversation-log.md` - AI agent conversation log
- Individual Java files in respective packages
