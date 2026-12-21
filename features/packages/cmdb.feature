Feature: Configuration items
  People track equipment, its location and the tickets that affect it.

  @usecase:CmdbUseCases
  Rule: The CMDB package controls access to the catalog

    @xunit:CmdbTests.The_package_has_to_be_installed
    Scenario: The catalog is unavailable before installation
      Given CMDB is not installed
      When an administrator tries to open the catalog
      Then Desk asks the administrator to install the package

    @xunit:CmdbTests.A_computer_inherits_device_and_points_at_a_room
    Scenario: Reinstalling CMDB restores access to existing equipment
      Given the catalog contains laptop "INV-1042"
      When the administrator uninstalls CMDB
      Then the laptop cannot be opened until CMDB is reinstalled
      And after reinstallation its inventory number is still "INV-1042"

  @usecase:CmdbUseCases @xunit:CmdbTests.A_computer_inherits_device_and_points_at_a_room
  Rule: A computer connects related items and tickets

    Scenario: A laptop shows its room and network interface
      Given a laptop is assigned to "Room 12"
      When an agent links the network interface "wlan0" to the laptop
      Then the laptop shows "Room 12" and lists "wlan0" as a related item

    Scenario: Link a Wi-Fi incident by ticket number
      Given a laptop and the ticket "No Wi-Fi in room 12"
      When an agent links the ticket number to the laptop
      Then the laptop lists "No Wi-Fi in room 12" among its tickets

  @usecase:CmdbUseCases @xunit:CmdbTests.A_class_keeps_one_parent_and_its_own_screen
  Rule: Classes form a hierarchy with their own screens

    Scenario: A class cannot inherit from its own descendant
      Given Phone inherits from Computer and Computer inherits from Device
      When an administrator makes Phone the parent of Device
      Then Desk rejects the loop

    Scenario: A custom phone card does not change the room screen
      Given Phone has a Handset card with an IMEI field
      When an agent saves a phone with IMEI "4901"
      Then the phone shows "4901" on its Handset card
      And a room still shows its Place card
