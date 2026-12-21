Feature: People and access
  Administrators assign roles, and each person sees the tools their privileges allow.

  @usecase:AdminUseCases
  Rule: A new person needs a known role

    @usecase:DeskService @xunit:AdminUseCasesTests.A_custom_role_can_be_assigned_and_a_seeded_role_keeps_an_edited_privilege_list
    Scenario: Assign a custom reviewer role
      Given an administrator has created the role "reviewer"
      When the administrator creates Ada with that role
      Then Ada has the role "reviewer"

    @usecase:DeskService @xunit:AdminUseCasesTests.A_custom_role_can_be_assigned_and_a_seeded_role_keeps_an_edited_privilege_list
    Scenario: Reject a role that does not exist
      Given there is no role named "missing"
      When the administrator creates Bea with that role
      Then Desk reports "Unknown role"

  @usecase:DeskNavigation
  Rule: Privileges determine which screens appear

    @xunit:DeskNavigationTests.An_admin_sees_the_admin_menu_and_an_agent_does_not
    Scenario: The default agent and administrator share Tickets but not Admin
      Given an administrator and an agent with their default privileges
      When each opens Desk
      Then both see Tickets
      And only the administrator sees the Admin menu

  @usecase:DeskService
  Rule: Archived people cannot sign in again

    @xunit:OtaiDeskRulesTests.Desk_core_creates_a_ticket_and_keeps_designs_personal
    Scenario: Signing in does not reactivate an archived person
      Given an administrator archived a person who previously signed in
      When that person signs in again through OpenID Connect
      Then Desk refuses access

  @usecase:AdminUseCases
  Rule: Administrators retain a backup sign-in

    @xunit:AdminUseCasesTests.Built_in_roles_system_privileges_and_the_password_provider_stay
    Scenario: Built-in sign-in providers cannot be archived
      Given OpenID Connect and the backup password provider are configured
      When an administrator tries to archive either provider
      Then Desk refuses both changes

    @xunit:AdminUseCasesTests.A_weak_backup_password_is_rejected_and_a_generated_one_signs_in
    Scenario: A generated password satisfies the backup policy
      Given the default policy rejected a short backup password
      When the administrator generates a new backup password
      Then Desk accepts the generated password for the backup username
      And rejects an incorrect password
