Feature: Service level agreements
  Agents track deadlines for the first response, follow-up and resolution of a ticket.

  @usecase:SlaUseCases
  Rule: The SLA package controls access to clocks

    @xunit:SlaTests.Apply_waits_until_the_package_is_installed
    Scenario: Applying a template requires the package
      Given SLA is not installed
      When an administrator applies the Always on template
      Then Desk asks the administrator to install SLA

    @usecase:DeskNavigation @xunit:DeskNavigationTests.Installing_sla_shows_the_sla_screen
    Scenario: Installing SLA makes the screen available
      Given the sidebar has no SLA entry
      When the administrator installs SLA
      Then the SLA screen appears in the sidebar

    @xunit:SlaTests.Uninstall_hides_the_clock_and_keeps_the_row
    Scenario: Removing SLA hides existing clocks without deleting them
      Given a ticket has an SLA clock
      When the administrator uninstalls SLA
      Then the ticket no longer shows its clock
      And reinstalling SLA makes the clock visible again

  @usecase:SlaUseCases
  Rule: The active template sets deadlines for new tickets

    @xunit:SlaTests.A_template_sets_the_clock_on_tickets_opened_afterwards
    Scenario: Always on sets three deadlines
      Given an administrator has applied Always on
      When a ticket is opened at 09:00 UTC
      Then the first response is due at 09:15 UTC
      And the follow-up is due at 10:00 UTC and resolution at 13:00 UTC

    @xunit:SlaTests.A_new_template_does_not_rewrite_an_open_clock
    Scenario: Switching templates preserves existing commitments
      Given a ticket was opened under Always on
      When the administrator switches to the office template
      Then that ticket keeps its Always on clock and 15-minute response deadline

    @usecase:WorkCalendar @xunit:SlaTests.Working_time_skips_the_weekend
    Scenario: A working-time deadline crosses the weekend
      Given working hours are Monday through Friday from 08:00 to 17:00 UTC
      When a two-hour deadline starts on Friday at 16:00 UTC
      Then it falls on Monday at 09:00 UTC

  @usecase:SlaUseCases
  Rule: Replies and closure determine whether the ticket escalates

    @xunit:SlaTests.A_later_service_reply_meets_follow_up_and_closing_meets_solution
    Scenario: Two service replies and closure meet all three targets
      Given the first agent reply met the response target but not the follow-up
      When the agent replies again and closes the ticket before the deadline
      Then the follow-up and resolution targets are met
      And the ticket shows no escalation after the deadline

    @xunit:SlaTests.A_passed_response_time_is_marked_escalated
    Scenario: An unanswered ticket misses its first deadline
      Given an Always on ticket has no reply
      When 16 minutes have passed since it opened
      Then the clock shows "Response time passed"
