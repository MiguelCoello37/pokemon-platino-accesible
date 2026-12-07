Feature: Ready, with the real game
  The tool, inside BizHawk and with the player's own ROM, says it is ready.

  # ST-04: AC 1, 2
  @e2e
  Scenario: The player's Spanish Platinum is ready
    Given the player's ROM and a save state
    When BizHawk starts with them and the tool
    Then the player hears "Listo. Platino, español"

  # ISSUE-01
  @e2e
  Scenario: The game has the focus once it is ready
    Given the player's ROM and a save state
    When BizHawk starts with them and the tool
    Then the player hears "Listo. Platino, español"
    And the game's window has the focus
    And the player hears "Listo. Platino, español" again

  # ISSUE-03
  @e2e
  Scenario: The tool's window doesn't cover the game once it is ready
    Given the player's ROM and a save state
    When BizHawk starts with them and the tool
    Then the player hears "Listo. Platino, español"
    And the game's window has the focus
    And the tool's window is behind the game's window
