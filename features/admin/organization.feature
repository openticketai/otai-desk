Feature: Organization settings
  Administrators maintain queues, customer accounts and the words people see in Desk.

  @usecase:AdminUseCases @xunit:AdminUseCasesTests.A_queue_is_created_once_and_then_archived
  Rule: Queue names are unique regardless of capitalization

    Scenario: A second spelling does not create another queue
      Given a queue named "Raw" exists
      When an administrator creates "raw"
      Then Desk reports that the queue already exists

    Scenario: An archived queue leaves the list
      Given "Raw" is the only queue
      When an administrator archives "Raw"
      Then the queue list is empty

  @usecase:DeskService
  Rule: Archiving a customer account preserves its details

    @xunit:OtaiDeskRulesTests.Archiving_hides_an_account_and_keeps_the_row
    Scenario: Archive a renamed account
      Given an administrator renamed "Acme" to "Acme GmbH"
      When the administrator archives that account
      Then it disappears from the account list
      And the archived account retains the name "Acme GmbH"

  @usecase:DeskService
  Rule: Wording changes apply to one organization

    @xunit:WordingTests.An_override_belongs_to_one_organization_and_can_be_cleared
    Scenario: Resetting a label leaves another organization's wording intact
      Given two organizations call a queue "Team" and "Line" respectively
      When the first administrator clears both language overrides
      Then the first organization sees "Queue" in English and "Warteschlange" in German
      And the second still sees "Line" in English

    @xunit:WordingTests.An_agent_cannot_change_wording_and_an_unknown_string_is_rejected
    Scenario: An agent cannot rename a label for everyone
      Given an agent has the default agent privileges
      When the agent changes "Queue" to "Team"
      Then Desk reports "You cannot change wording"
