# FraudDetection

Console app which detects from a set of records which are frauds based on a set of rules

## How to run

Requirements: .NET 10 SDK.

```bash
dotnet run --project src/FraudDetection.Console                     # uses the bundled sampleInput.txt
dotnet run --project src/FraudDetection.Console -- path/to/orders.txt
dotnet test
```

## Design

- `Program`: reads the file, calls the detector and prints the result. It is the only part that does I/O.
- `OrderParser`: turns each input line into an `Order`.
- `FraudDetector`: groups orders by the buyer identity each rule provides. If a group contains more than one
  distinct credit card, every order in that group is fraudulent.
- `IFraudRule`: defines who the buyer is for a deal, as a buyer identity
  (e.g. deal id + normalised email). There are two rules: email and address.
- `EmailNormalizer` / `AddressNormalizer`: convert equivalent values to a canonical form
  (`BuGS+10@bunny.com` → `bugs@bunny.com`, `St.` → `street`, `IL` → `illinois`), so the rules
  compare like with like.
- The detection logic lives in a class library with no I/O, so another entry point could reuse it.
- A new rule is a new `IFraudRule` class, with no changes to the detector.

## Assumptions

- The first line (record count) is skipped; the actual lines are processed.
- Fields don't contain commas, so `Split(',')` is enough.
- Only the username part of an email ignores `.` and `+suffix`; dots in the domain are kept.
- Street abbreviations are replaced as whole words (`Stanley Street` is not changed).
- Unknown states are compared as written (lower case).

## Testing

- Normalizer tests: tricks mentioned in the statement (case, dots, plus suffix, abbreviations, states).
- Rule tests: equivalent orders get the same buyer identity; different deals don't.
- `sampleInput.txt` covers one case per trick and returns `1,2,4,5,6,7,10,11`.

## Notes

AI assistance was used for discussion, syntax and code review.