Feature: Ticket event subscriptions
  Administrators notify other systems when tickets change.

  @usecase:EventSubscriptionUseCases @xunit:EventSubscriptionTests.A_webhook_url_and_a_non_admin_are_refused
  Rule: Only administrators can subscribe to supported events

    Scenario: An agent cannot register a webhook
      Given an agent has the default agent privileges
      When the agent subscribes a webhook to ticket events
      Then Desk rejects the subscription

    Scenario: An unknown event cannot be subscribed to
      Given an administrator has a webhook address
      When the administrator subscribes to "ticket.exploded"
      Then Desk rejects the subscription

  @usecase:EventSubscriptionUseCases @usecase:EventDispatcher @xunit:EventSubscriptionTests.An_admin_subscribes_and_desk_signs_the_ticket_events
  Rule: Active subscriptions receive ticket changes

    Scenario: A move produces both an update and a move event
      Given a webhook subscribes to ticket creation, replies, updates and moves
      When an agent creates a ticket, replies and moves it from Network to Mail
      Then the webhook receives "ticket.created", "ticket.replied", "ticket.updated" and "ticket.moved" in order
      And the creation event carries a valid signature

    Scenario: Delivered events are not sent again
      Given the webhook has received all pending events
      When Desk checks for pending events again
      Then no further delivery occurs

    Scenario: Unsubscribing stops future deliveries
      Given an administrator removed the subscription
      When an agent creates "Printer jam"
      Then the webhook receives no creation event for that ticket
