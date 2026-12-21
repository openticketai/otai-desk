Feature: Ticket lifecycle
  An agent opens a ticket, records the conversation and archives it when the work is done.

  @usecase:TicketUseCases
  Rule: Every new ticket needs a title and gets a number

    @xunit:OtaiDeskRulesTests.Desk_core_creates_a_ticket_and_keeps_designs_personal
    Scenario: A printer incident gets a ticket number
      Given an agent is signed in
      When the agent creates "Printer jam" in the Hardware queue
      Then the ticket number starts with "IT-"

    @xunit:TicketUseCasesTests.A_ticket_needs_a_title_and_a_real_attribute_value
    Scenario: Spaces alone do not count as a title
      Given an open ticket draft
      When the agent submits it with only spaces in the title
      Then Desk rejects the draft and identifies the title as the problem

  @usecase:TicketUseCases
  Rule: Changing fields preserves the conversation

    @xunit:TicketUseCasesTests.A_ticket_keeps_replies_field_changes_and_attributes
    Scenario: An agent clears the queue without losing the reply or priority
      Given "VPN drops" is a high priority ticket in Network with severity "sev2"
      And the agent has replied "Restarted the tunnel"
      When the agent clears the queue, sets the state to pending and changes severity to "sev1"
      Then the saved ticket is pending with no queue and severity "sev1"
      And the priority is still high and the reply is still present

  @usecase:TicketUseCases
  Rule: Archiving removes a ticket from the queue without deleting it

    @xunit:TicketUseCasesTests.Archiving_a_ticket_keeps_it_off_the_queue
    Scenario: An archived ticket can still be opened by its ID
      Given "VPN drops" is open in Network
      When the agent archives it
      Then the ticket disappears from the list
      And opening it by ID shows when it was archived
