Feature: Packages and knowledge base
  An administrator installs optional features and can remove them without losing their data.

  @usecase:DeskService
  Rule: Packages start out uninstalled

    @xunit:PackageTests.A_fresh_desk_lists_faq_and_cmdb_as_not_installed
    Scenario: Inspect the package catalog on a fresh Desk
      Given a new Desk without demo data
      When the administrator opens Packages
      Then CMDB, FAQ and SLA are all listed as not installed

    @xunit:PackageTests.An_unknown_package_is_rejected
    Scenario: Only known packages can be installed
      Given the package catalog has no entry for "skins"
      When the administrator tries to install "skins"
      Then Desk rejects the request and names "skins"

  @usecase:DeskService
  Rule: Uninstalling FAQ keeps the questions

    @usecase:DeskNavigation @xunit:DeskNavigationTests.Installing_faq_shows_knowledge
    Scenario: Installing FAQ adds Knowledge to the sidebar
      Given Knowledge is absent from the sidebar
      When the administrator installs FAQ
      Then Knowledge appears in the sidebar

    @xunit:PackageTests.Uninstall_keeps_faq_rows
    Scenario: A password reset question survives removal
      Given FAQ contains "How do I reset a password?"
      When the administrator uninstalls FAQ
      Then FAQ is listed as not installed
      And Desk retains the password reset question
