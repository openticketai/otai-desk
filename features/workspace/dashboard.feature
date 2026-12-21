Feature: Dashboard
  People see open work at a glance and choose how to arrange it.

  @usecase:ViewUseCases
  Rule: The open count and ticket list agree

    @xunit:ViewUseCasesTests.The_dashboard_counts_open_tickets_and_a_view_can_filter_them
    Scenario: Closed tickets do not count as open work
      Given "VPN drops" is open and "Mail delay" is closed
      When a person opens the default dashboard
      Then the Open count is 1
      And the table shows only "VPN drops"

    @xunit:ViewUseCasesTests.The_dashboard_and_the_ticket_list_both_open_when_loaded_together
    Scenario: Loading the dashboard and tickets together gives consistent results
      Given "VPN drops" is the only ticket and it is open
      When a person opens the dashboard and the ticket list at the same time
      Then the dashboard counts one open ticket and the list includes "VPN drops"

  @usecase:ViewUseCases
  Rule: The dashboard remembers the chosen layout

    @xunit:ViewUseCasesTests.The_dashboard_counts_open_tickets_and_a_view_can_filter_them
    Scenario: Switch from automatic layout to three columns
      Given the dashboard uses the automatic layout
      When a person selects three columns
      Then the dashboard loads with three columns
