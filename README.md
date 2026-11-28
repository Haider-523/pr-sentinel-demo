# pr-sentinel-demo

Demo target repo for PR Sentinel (Agentware 2026, Team CodeSheild).

- `main` is the clean version: `dotnet test` passes 3/3.
- PR #1 introduces one reproducible defect in `Calculator/Calculator.cs`
  (`Add` returns `a + b + 1`); `Add_ReturnsSum` fails, the other tests pass.
- PR Sentinel runs against this PR: reads the diff, runs the tests in
  Docker, diagnoses the failure, posts an evidence-backed comment and,
  after verifying the fix, opens a draft PR.

Run the tests: `dotnet test`
