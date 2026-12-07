# RoomMate - Sprint 3 Retrospective
Sprint Period: November 4 - December 7, 2026

## What Improved Since Sprint 2
* All remaining functional requirements (FR-06 through FR-10) were completed, finishing 10 of 10.
* Stalled work was reassigned: FR-10 moved from Stockton to Joshua.
* The project gained Docker support and a GitHub Actions workflow that builds the Docker image.
* The test suite grew from 27 to [36] test cases.

## Remaining Challenges
* The action item to merge 3 days before the deadline was not met. Sprint 3 features were merged the night before the demo.
* Work distribution remained uneven, and the Profile-Improvements branch was never finished or merged.
* Kanban board updates still lagged behind the code.

## Key Lessons
* Schema changes need a plan for existing databases. EnsureCreated does not update tables, so DatabaseSchemaUpdater was added.
* Designing the compatibility score to average over answered categories made it easy to add a new preference without breaking existing scores or tests.
* Reassigning work only helps if it happens early enough to finish without a last-minute rush.

## Action Items (for future projects)
* Hold the mid-sprint check-in on a fixed date and reassign stalled work immediately.
* Merge each feature as soon as it passes tests instead of batching at the end.
* Write tests in the same pull request as the feature.

## Conclusion
Sprint 3 completed the RoomMate system: students can register, build profiles, search by compatibility, send and respond to roommate requests, and form confirmed pairs, and housing administrators can view those pairs.
