# FraudDetection

Console app which detects from a set of records which are frauds based on a set of rules

## How to run

Requirements: .NET 10 SDK.

```bash
dotnet run --project src/Wordlist                    # uses the bundled wordlist.txt
dotnet run --project src/Wordlist -- path/to/list.txt
dotnet test
```

## Design
- `Program`: reads the file, calls the detector and prints the result. It is the only part that does I/O.
- `OrderParser`: turns each input line into an `Order`.
- `FraudDetector`: groups orders by the key each rule provides. If a group contains more than one
  distinct credit card, every order in that group is fraudulent.
- `IFraudRule`: defines when two orders belong to the same buyer for the same deal, as a grouping
  key (e.g. deal id + normalised email). There are two rules: email and address.
- `EmailNormalizer` / `AddressNormalizer`: convert equivalent values to a canonical form
  (`BuGS+10@bunny.com` → `bugs@bunny.com`, `St.` → `street`, `IL` → `illinois`), so the rules
  compare like with like.
