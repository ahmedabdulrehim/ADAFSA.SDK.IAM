# Definition of Done

Three levels apply: task, story and release. A phase is done when its stories are done and its exit criteria have evidence.

## Task

- The completion criteria of the task are met.
- Tests named in the task exist and are green.
- A second person reviewed the change.

## Story

- Every acceptance criterion is proven by a test or a named evidence record.
- Every specification criterion assigned to the story is proven.
- New public members are in the approved API file, after an API review.
- Telemetry goes through the facade, and the leak scan is clean.
- Pages in `docs/` describe the implemented behaviour and settings.
- Blocking questions are answered and written into the specification. With an interim rule only, the story can be merged but not accepted.

## Release

- The [Template-Compliance-Checklist](../00-Template-Analysis/Template-Compliance-Checklist.md) is complete.
- Unit, integration and conformance tests are green in the release run. Skipped tests are explained.
- No open critical vulnerability.
- The performance report meets the agreed target, or the architect accepted the deviation.
- The security review is signed.
- The release notes name open questions, interim rules and the signing status.
- For production use: OQ-22 is decided, and every Must requirement is accepted.
