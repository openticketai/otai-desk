Feature: Ticket workflow conditions
  An administrator defines which new tickets qualify for a workflow.

  @usecase:WorkflowCondition
  Rule: The unassigned priority 1 workflow requires both conditions

    @xunit:WorkflowConditionTests.Priority_one_without_an_owner_matches
    Scenario: An unassigned priority 1 ticket qualifies
      Given a new priority 1 ticket has no owner
      When Desk evaluates the workflow condition
      Then the ticket matches

    @xunit:WorkflowConditionTests.An_owner_does_not_match
    Scenario: An assigned priority 1 ticket does not qualify
      Given Ada owns a new priority 1 ticket
      When Desk evaluates the workflow condition
      Then the ticket does not match

    @xunit:WorkflowConditionTests.Another_priority_does_not_match
    Scenario: An unassigned priority 2 ticket does not qualify
      Given a new priority 2 ticket has no owner
      When Desk evaluates the workflow condition
      Then the ticket does not match

  @usecase:WorkflowParser
  Rule: Conditions must use supported operators

    @xunit:WorkflowConditionTests.An_unknown_operator_is_rejected
    Scenario: An unsupported comparison is reported by name
      Given a workflow compares priorities using "like"
      When Desk reads the workflow
      Then Desk rejects it and names "like" in the error
