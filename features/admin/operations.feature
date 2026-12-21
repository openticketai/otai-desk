Feature: Backups and updates
  Administrators schedule backups and check whether an update actually started.

  @usecase:OperationUseCases @xunit:UpdateTests.An_admin_saves_backup_settings_and_starts_an_update
  Rule: Backup settings persist only when the interval is valid

    Scenario: Keep hourly backups for two weeks
      Given backups run daily with seven days of retention
      When an administrator saves an hourly interval and 14 days of retention
      Then reopening the settings shows an hourly interval and 14 days of retention

    Scenario: Reject intervals shorter than one minute
      Given the administrator is editing backup settings
      When the administrator requests a backup every 30 seconds
      Then Desk reports the minimum interval of 60 seconds

  @usecase:OperationUseCases
  Rule: Starting an update requires a configured runner

    @xunit:UpdateTests.An_admin_saves_backup_settings_and_starts_an_update
    Scenario: An available runner accepts the update
      Given the update runner is ready
      When an administrator starts an update
      Then Desk reports "Update started." with status "running"

    @xunit:UpdateTests.A_missing_runner_does_not_report_a_started_update
    Scenario: A missing runner is reported before an update starts
      Given no update runner is configured
      When an administrator checks the status and tries to start an update
      Then the status is "unavailable" and Desk rejects the request
