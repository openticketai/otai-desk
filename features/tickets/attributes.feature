Feature: Ticket attributes
  An agent can fill in custom fields using the values allowed by their definitions.

  @usecase:TicketUseCases
  Rule: Desk rejects unknown fields and choices

    @xunit:TicketUseCasesTests.An_unknown_attribute_is_rejected
    Scenario: A draft names an undefined field
      Given there is no field named "colour"
      When an agent submits a ticket with colour "red"
      Then Desk rejects the ticket

    @xunit:TicketUseCasesTests.A_ticket_needs_a_title_and_a_real_attribute_value
    Scenario: An invalid severity identifies the field to correct
      Given "sev9" is not a severity choice
      When an agent submits "VPN drops" with severity "sev9"
      Then Desk rejects the ticket and names "severity" in the error

  @usecase:TicketUseCases
  Rule: The field type determines the accepted format

    @xunit:TicketUseCasesTests.A_ticket_needs_a_title_and_a_real_attribute_value
    Scenario: A due date does not accept a time
      Given the date field "due_on" rejected "2026-11-09T13:00"
      When the agent submits the ticket with "2026-11-09"
      Then the ticket keeps "2026-11-09" as its due date

    @xunit:OtaiDeskRulesTests.A_standard_field_keeps_a_real_value_and_rejects_a_bad_one
    Scenario: An email field requires an email address
      Given an administrator has defined the email field "mail"
      When an agent submits a ticket with "not-an-email" in that field
      Then Desk rejects the ticket and names "mail" in the error
