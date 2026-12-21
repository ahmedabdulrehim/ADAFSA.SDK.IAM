# Contributing

Follow the UDP Engineering Workflow Standard: short-lived branches from `main`, a Conventional
Commit pull request title, signed commits, at most 400 changed lines per pull request, and
squash merge after two approvals.

## Build and test

```powershell
dotnet restore ADAFSA.Sdk.Auth.slnx --locked-mode
dotnet build ADAFSA.Sdk.Auth.slnx -c Release
dotnet test ADAFSA.Sdk.Auth.slnx -c Release
```

After you change a package reference, run `dotnet restore` without `--locked-mode` and commit
the updated `packages.lock.json` files.

## Approving a public API change

Each package has `PublicApi.approved.txt` in its project folder (TPL-12). `PublicApiTests`
compares it with the compiled public surface. When they differ, the test fails and writes
`PublicApi.received.txt` next to the approved file (git ignores it).

1. Compare the two files and check that every difference is intended.
2. While the version base is `0.x`, snapshots only grow (DP-27). To change a signature, add the
   new member and mark the old one `[Obsolete]`. Do not remove members.
3. Replace `PublicApi.approved.txt` with `PublicApi.received.txt` and commit it with the code.
4. Name the API change in the pull request. Reviewers approve it as an API review.

On pull requests, the template fails when an approved file loses a line and the major version
was not raised.
