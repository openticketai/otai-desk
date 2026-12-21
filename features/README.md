# OTAI Desk feature specs

Browse the [feature index](INDEX.md) or start with the
[ticket lifecycle](tickets/lifecycle.feature). The Gherkin files describe
behavior. The linked xUnit tests run it; there are no step definitions.

Write one `Feature` per file, group examples under a `Rule`, and describe
each `Scenario` with `Given`, `When` and `Then`. Each scenario needs both
links. Tags on a rule or feature apply to all scenarios beneath it.

- `@xunit:TicketUseCasesTests.Archiving_a_ticket_keeps_it_off_the_queue`
  names a `[Fact]` in `src/tests/TicketUseCasesTests.cs`.
- `@usecase:TicketUseCases` names a C# class in `src/Modules`, `src/Services`
  or `src/Shared`.

From the Desk directory, regenerate the index after editing the specs.
`check` validates the Gherkin structure, links and index without running Desk.

```powershell
uv run scripts/features.py index
uv run scripts/features.py check
```

To see results for a specific test run:

```powershell
dotnet test src/tests/OtaiDesk.Tests.csproj --logger "trx;LogFileName=desk.trx" --results-directory .tmp
uv run scripts/features.py report .tmp/desk.trx
```

The report prints Markdown. A scenario passes only when every linked test
passed. A failed test marks it failed. Missing or skipped results otherwise
leave it unverified. One test can cover several scenarios, so scenario counts
are not test counts.
