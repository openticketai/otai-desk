Feature: Search
  People can find tickets, articles and screens they have permission to read.

  @usecase:SearchUseCases @xunit:SearchTests.A_search_opens_the_ticket_the_article_and_the_screen
  Rule: Results link to the matching item

    Scenario: Finding a reply leads to its ticket
      Given "Quartz relay failed" has a public reply "public-quartz-note"
      When an administrator searches for the reply text
      Then the result links to the same ticket as a search for "Quartz relay"

    Scenario: Archived tickets leave search results
      Given "Quartz relay failed" has been archived
      When an administrator searches for "Quartz relay"
      Then the ticket is absent from the results

  @usecase:SearchUseCases @xunit:SearchTests.A_search_opens_the_ticket_the_article_and_the_screen
  Rule: Search respects privileges and organization boundaries

    Scenario: A ticket reader finds public replies but not internal notes
      Given a ticket has a public reply and an internal note
      When a person with only ticket read access searches for each text
      Then only the public reply is found

    Scenario: An admin screen is searchable only with the right privileges
      Given an administrator can find the Data retention screen
      When a person with only ticket read access searches for "Data retention"
      Then the screen is absent from the results

    Scenario: Even an administrator cannot search another organization's tickets
      Given a ticket belongs to another organization
      When the administrator searches for its exact title
      Then there are no results

  @usecase:SearchUseCases
  Rule: A search needs a term

    @xunit:SearchTests.An_empty_search_is_rejected
    Scenario: A blank search is rejected
      Given a person can search Desk
      When the person submits only spaces
      Then Desk rejects the search
