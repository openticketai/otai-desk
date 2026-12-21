---
title: "OTAI Desk UI walk transcript"
description: "Shot list a narrator can read over the Playwright recording."
---

# Desk UI walk

The same walk runs for every profile. Only the frame, the type size, and the pace change.

| Profile | Frame | Type | Pace |
| --- | --- | --- | --- |
| `normal` | 1280×720 | Page default | No extra pause |
| `large` | 1920×1080 | Page default | No extra pause |
| `laptop` | 1440×900 | Page default | No extra pause |
| `smartphone` | 390×844, touch | Page default | No extra pause |
| `laptop-bigger-fonts` | 1440×900 | Root font size 22px | No extra pause |
| `laptop-bigger-fonts-slower` | 1440×900 | Root font size 22px | Slow motion, then a short pause before each click and each field |

## Shot list

1. The browser opens the Desk base URL.
2. If a sign-in form is on screen, the test types the username and password from the environment into Username (or Username or email) and Password, then clicks Sign In. If Desk is already signed in, this step is skipped. The shell shows the avatar.
3. The test opens Personal settings, opens the Language dropdown, and clicks English. The page reloads in English. The Desk navigation is on the left, or across the top on a phone.
4. The test clicks Dashboard. The heading is Dashboard. A full-page screenshot is saved.
5. The test clicks Tickets. The heading is Tickets. The ticket list is on screen. A Create link is there when this person can write tickets. A screenshot is saved.
6. The test clicks Create. If that link is missing, it opens `/tickets/new` directly. The heading is New ticket.
7. The test types a title that starts with `UI walk`, then the time. It types Status `open`, Queue `Network`, Priority `high`, Type `incident`, and Service `vpn`. If a Description field is on the form, it types `Opened by the Desk UI walk.` A screenshot of the filled form is saved.
8. The test clicks the Create button. Either the ticket page opens and the heading is that title, with the address ending in `/tickets/` and an id, or the New ticket page stays and a message is shown under the heading. A screenshot is saved either way. The test does not archive the ticket and does not send a reply.
9. If Knowledge is not in the Desk navigation, the test opens `/knowledge`. The heading is Knowledge. That page is either the knowledge list or the note that says to install the FAQ package. A screenshot is saved.
10. The test clicks each remaining Desk link except Dashboard and Tickets. That is Knowledge when the FAQ package is installed, and SLA when the SLA package is installed. Each page's heading matches the link. A screenshot is saved for each.
11. When an Admin navigation is on screen, the test clicks each link in order: Users, Organization, Attributes, Packages, Wording, Queues, roles, privileges, Email management, Notification management, Ticket settings, Auth management, and Backups & restore. Each heading matches the link. A screenshot is saved for each. Nothing is created, edited, installed, or archived on these pages.
12. The test clicks Personal settings (the avatar). The heading is Personal settings. The language dropdown shows the English flag, and the skin table is on screen. A screenshot is saved. The test does not create a skin and does not sign out.

The header link OTAI Studio is not opened. There is no page for it in this app.
