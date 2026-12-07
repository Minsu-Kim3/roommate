# Sprint 3 Report
Video Link: [add link]

## What's New (User Facing)
* Send roommate requests from the Find Roommates page
* Accept or decline received roommate requests
* Confirmed roommate pairs, shown on the Requests page
* Navbar "Requests" link with a badge showing how many requests are waiting
* New optional Social Interaction preference (1 = very introverted, 5 = very outgoing) on profiles, included in the compatibility score
* Descriptions for each 1-5 preference rating on the profile forms
* Housing administrator login with a Confirmed Pairs page

## Work Summary (Developer Facing)
During Sprint 3, we completed the remaining functional requirements. We added a RoommateRequest model with send, respond, and pairing logic, and a Requests page for managing them. Because existing SQLite databases are created with EnsureCreated, we added a DatabaseSchemaUpdater that adds new tables and columns on startup. We extended the Profile class with an optional Social Interaction rating and generalized the compatibility score to average over however many categories both students answered. We added a pending request count to the navbar for notifications and an Admin role with a page listing confirmed pairs. We also added Docker support and a GitHub Actions workflow that builds and pushes the Docker image.

## Design Decisions
- Social Interaction is optional (nullable). It only counts toward the score when both students answered it, so existing profiles keep the same scores.
- The compatibility score averages over the answered categories instead of dividing by a fixed 3, so new preference categories can be added without rewriting the formula.
- A student can have only one confirmed roommate. Accepting a request is rejected if either student is already paired.
- Notifications are shown in-app as a pending count in the navbar instead of email, since the system has no email service.
- The housing administrator is identified by a fixed account and receives an "Admin" role claim at login. The Confirmed Pairs page requires that role.
- Schema changes are applied by DatabaseSchemaUpdater so team members' existing databases keep working without being deleted.

## Testing
- Unit tests are written with xUnit. There are [36] test cases. All passed on `main` on [December 7, 2026].
- New in Sprint 3: 5 preference test cases (`PreferenceTests.cs`) and 4 notification and admin test cases (`RequestAdminTests.cs`).
- Evidence: ![Test results](tests.png)

## Unfinished Work
All 10 functional requirements are complete. The allergies preference from the Profile-Improvements branch was not merged.

## Completed Issues/User Stories
- #__ FR-06: Send Roommate Requests
- #__ FR-07: Roommate Request Notifications
- #__ FR-08: Accept or Decline Roommate Requests
- #__ FR-09: Confirm Roommate Pair
- #__ FR-10: Housing Administrator View of Confirmed Pairs
- #__ Profile Preferences: Social Interaction
- #__ Preference Score Descriptions on Profile Pages
- #__ Docker Support
- #__ GitHub Actions Docker Workflow
- #__ Sprint 3 Tests

## Incomplete Issues/User Stories
- #__ Profile Preference Fields (Profile-Improvements branch): one work-in-progress commit on November 6; not merged into `main`.

## Team Contributions
- Minsu: roommate requests (send, accept or decline, pairing), Requests page, user names, preference descriptions on profile pages, Docker support, integration, and demo slides.
- Joshua: social interaction preference and compatibility score update, request notifications, housing administrator view, GitHub Actions Docker workflow, Sprint 3 tests, and Sprint 3 documentation.
- Stockton: one work-in-progress commit on the Profile-Improvements branch (November 6) adding preference fields; it was not merged. FR-10 was reassigned from Stockton to Joshua.

## Code Files for Review
Please review the following code files, which were actively developed during this sprint, for quality:
* [Profile.Compatibility.cs](https://github.com/Minsu-Kim3/roommate/blob/main/code/backend/src/RoomMate/Models/Profile.Compatibility.cs)
* [RoommateRequest.GetConfirmedPairs.cs](https://github.com/Minsu-Kim3/roommate/blob/main/code/backend/src/RoomMate/Models/RoommateRequest.GetConfirmedPairs.cs)
* [RoommateRequest.RespondRequest.cs](https://github.com/Minsu-Kim3/roommate/blob/main/code/backend/src/RoomMate/Models/RoommateRequest.RespondRequest.cs)
* [RoommateRequest.SendRequest.cs](https://github.com/Minsu-Kim3/roommate/blob/main/code/backend/src/RoomMate/Models/RoommateRequest.SendRequest.cs)
* [PreferenceTests.cs](https://github.com/Minsu-Kim3/roommate/blob/main/code/backend/tests/RoomMate.Tests/PreferenceTests.cs)
* [RequestAdminTests.cs](https://github.com/Minsu-Kim3/roommate/blob/main/code/backend/tests/RoomMate.Tests/RequestAdminTests.cs)

## Retrospective Summary
# Here's what went well:
* All 10 functional requirements are complete and demonstrated.
* The compatibility score now supports additional preference categories.
* Docker support and an automated image build were added.
# Here's what we'd like to improve:
* Merging earlier: Sprint 3 features were merged the night before the demo instead of 3 days before.
* Following through on the mid-sprint check-in to reassign stalled work sooner.
* Writing tests alongside each feature rather than at the end.
# Here are changes we plan to implement in the next sprint:
* Not applicable. Sprint 3 was the final sprint.
