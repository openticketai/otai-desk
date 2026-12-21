Feature: Microsoft 365 mail
  An administrator connects a support mailbox for incoming and outgoing email.

  @usecase:MicrosoftMailUseCases @xunit:MicrosoftMailTests.Connecting_Microsoft_365_stores_a_refresh_token_and_returns_an_access_token
  Rule: Connecting a mailbox requires a configured Microsoft 365 app

    Scenario: A missing app prevents connection
      Given no Microsoft 365 app is configured
      When the administrator begins connecting an incoming mailbox
      Then Desk asks for the Microsoft 365 app

    Scenario: An authorized incoming mailbox uses IMAP
      Given the administrator configured a Microsoft 365 app
      When Microsoft confirms the incoming mailbox "support@contoso.com"
      Then Desk lists "support@contoso.com" as connected using Microsoft 365 IMAP

    Scenario: An authorized outgoing mailbox uses SMTP
      Given the administrator configured a Microsoft 365 app
      When Microsoft confirms the outgoing mailbox "support@contoso.com"
      Then Desk uses the Microsoft 365 SMTP host and port
