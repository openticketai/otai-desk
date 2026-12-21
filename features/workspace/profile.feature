Feature: Personal settings
  People edit their own profile and choose a personal design.

  @usecase:DeskService @xunit:ProfileTests.A_person_changes_only_the_profile_fields_their_role_allows
  Rule: Privileges apply separately to each profile field

    Scenario: A forbidden first name change prevents a partial save
      Given Ada Lovelace may edit her last name but not her first name
      When she tries to change both names at once
      Then Desk rejects the change and keeps "Ada Lovelace"

    Scenario: An allowed last name change updates the display name
      Given Ada Lovelace may edit her last name but not her first name
      When she changes just her last name to "Byron"
      Then her display name becomes "Ada Byron"

  @usecase:DeskService
  Rule: Custom designs belong to their creator

    @xunit:OtaiDeskRulesTests.Desk_core_creates_a_ticket_and_keeps_designs_personal
    Scenario: Another person's design is unavailable
      Given Ada created "Moss" and Bea uses "dark-forrest"
      When Bea tries to select "Moss"
      Then Desk rejects the change and Bea keeps "dark-forrest"
