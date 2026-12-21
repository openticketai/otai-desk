Feature: Saved views
  People choose which tickets and columns appear in their lists.

  @usecase:ViewUseCases
  Rule: A saved view applies its filters when reopened

    @xunit:ViewUseCasesTests.The_dashboard_counts_open_tickets_and_a_view_can_filter_them
    Scenario: A title filter ignores capitalization
      Given the All view contains "VPN drops" and "Mail delay"
      When a person saves a title-only view where the title contains "vpn"
      Then opening the saved view shows only "VPN drops"

    @xunit:ViewUseCasesTests.A_view_keeps_the_requesters_tickets_and_rejects_a_bad_filter
    Scenario: A requester finds their own ticket
      Given a person requested "VPN drops"
      When the person filters by requester equal to "me"
      Then the view includes "VPN drops"

  @usecase:ViewUseCases @xunit:ViewUseCasesTests.A_view_keeps_the_requesters_tickets_and_rejects_a_bad_filter
  Rule: Invalid filters cannot be saved

    Scenario: A filter names a field that does not exist
      Given there is no field named "colour"
      When a person saves a filter for colour equal to red
      Then Desk rejects the filter and names "colour"

    Scenario: Text fields cannot use a numeric comparison
      Given the ticket title is a text field
      When a person saves a title filter with the operator "gt"
      Then Desk rejects the filter and names "gt"
