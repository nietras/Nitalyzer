# Nitalyzer development

- Keep the analyzer assembly compatible with Roslyn's compiler host by targeting
  `netstandard2.0`; application and test projects may target .NET 11.
- Register diagnostic IDs only in `src/Nitalyzer/DiagnosticIds.cs` and keep the
  `NITxxxx` four-digit format. Do not rename or reuse a published ID.
- Update `AnalyzerReleases.Unshipped.md` whenever a rule ID, default severity,
  category, or enabled-by-default behavior changes.
- Preserve MinVer's `v<major>.<minor>.<patch>` tags. The first stable MVP commit
  is tagged `v0.0.1`; untagged development builds use preview versions.
- Prefer symbol or syntax actions that are stateless and safe for concurrent
  execution. Avoid compilation-wide rescans for rules that can run incrementally.
- Add positive and negative analyzer tests. Test configuration, generated code,
  and false-positive boundaries that are relevant to each rule.
- Start analyzer and code-fix work with failing tests: add the positive and
  negative example expectations first, confirm the targeted test fails, and
  only then implement the rule or fix.
- Run `dotnet test Nitalyzer.slnx -c Release` and
  `dotnet pack src/Nitalyzer/Nitalyzer.csproj -c Release` before completing a
  change.
