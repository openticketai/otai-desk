Feature: Erasure and retention
  People can erase their own data, and administrators set how long records are kept.

  @usecase:PrivacyUseCases @xunit:PrivacyTests.A_person_is_archived_and_a_restore_blanks_them_again
  Rule: Erasure still applies after a restore

    Scenario: Erase a person's contributions without removing someone else's ticket
      Given Ada requested "VPN for Ada" and replied to another person's "Office move" ticket
      When Ada erases her data
      Then her account is inactive and her own ticket title becomes "Removed"
      And "Office move" keeps its title but Ada's reply is blank

    Scenario: Restoring old data does not bring back an erased person
      Given a restore brought back Ada's erased account and original ticket title
      When Desk reapplies recorded erasures
      Then Ada's account is inactive again and its email is anonymized
      And the ticket title is "Removed" again

  @usecase:PrivacyUseCases @xunit:PrivacyTests.Old_rows_go_away_and_ai_chats_use_a_short_duration
  Rule: Different record types expire on different schedules

    Scenario: The default retention period for chats is one day
      Given a chat from 25 hours ago and a new chat
      When Desk applies the default retention rules
      Then only the new chat remains

    Scenario: Recent tickets survive the yearly cutoff
      Given one ticket is more than 365 days old and another was opened today
      When Desk applies the default retention rules
      Then only today's ticket remains
