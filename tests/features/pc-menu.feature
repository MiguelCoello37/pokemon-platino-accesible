Feature: Menu of a Pokémon in the PC
  The player hears the menu that A opens on a Pokémon of the PC's team window.
  The game's sentences here are invented: its own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player's team is:
      | name    | level | gender | hp | max hp |
      | Starly  | 20    | female | 52 | 52     |
      | Turtwig | 5     | male   | 17 | 23     |

  # ST-70: AC 1
  @pending
  Scenario: The menu of a Pokémon of the PC is heard with its question
    Given the PC is in deposit mode
    And the PC's team window appears with the first Pokémon selected
    When the PC's menu of the Pokémon appears under "¿Qué quieres hacer?" with "Depositar" selected
    Then the last thing the player hears is "¿Qué quieres hacer? Depositar, 1 de 5"
    And "¿Qué quieres hacer? Depositar, 1 de 5" interrupts what was being spoken

  # ST-70: AC 1
  @pending
  Scenario: The menu of the PC in withdraw mode starts with its own option
    Given the PC is in withdraw mode
    And the PC's team window appears with the first Pokémon selected
    When the PC's menu of the Pokémon appears under "¿Qué quieres hacer?" with "Sacar" selected
    Then the last thing the player hears is "¿Qué quieres hacer? Sacar, 1 de 5"

  # ST-70: AC 2
  @pending
  Scenario: Moving in the menu of the PC says the new option
    Given the PC is in deposit mode
    And the PC's menu of the first Pokémon appears with "Depositar" selected
    When the player presses down and the PC's menu selects "Datos"
    Then the player hears "Datos, 2 de 5"
    And "Datos, 2 de 5" interrupts what was being spoken
    When the player presses T
    Then the player has heard "Datos, 2 de 5" 2 times

  # ST-70: AC 3
  @pending
  Scenario: The marks of a Pokémon are heard with their state
    Given the PC is in deposit mode
    And the first Pokémon has the mark "Círculo" set
    When the PC's marks menu of the first Pokémon appears with "Círculo" selected
    Then the last thing the player hears is "Círculo, marcado, 1 de 8"
    When the player presses A and the PC's marks menu toggles "Círculo"
    Then the last thing the player hears is "Círculo, sin marcar, 1 de 8"

  # ST-70: AC 4
  @pending
  Scenario: Releasing a Pokémon asks and is heard
    Given the PC is in deposit mode
    And the PC's menu of the first Pokémon appears with "Soltar" selected
    When the PC asks "¿Soltar a Starly?" with "No" selected
    Then the last thing the player hears is "¿Soltar a Starly? No, 2 de 2"

  # ST-70: AC 5
  @pending
  Scenario: What the PC writes after depositing is heard
    Given the PC is in deposit mode
    And the PC's menu of the first Pokémon appears with "Depositar" selected
    When the PC writes "Starly ha sido depositado en la caja 1."
    Then the last thing the player hears is "Starly ha sido depositado en la caja 1."
    When the player presses T
    Then the player has heard "Starly ha sido depositado en la caja 1." 2 times

  # ST-70: AC 6
  @pending
  Scenario: Closing the menu of the PC says the Pokémon again
    Given the PC is in deposit mode
    And the PC's menu of the first Pokémon appears with "Depositar" selected
    When the PC's menu closes and the team window selects the first Pokémon
    Then the last thing the player hears is "Starly, nivel 20, hembra, sin objeto, 1 de 2"

  # ST-70: AC 7
  @pending
  Scenario: Closing the menu of the PC stops it being spoken
    Given the PC is in deposit mode
    And the PC's menu of the first Pokémon appears with "Depositar" selected
    When the PC's menu closes and the team window selects the first Pokémon
    Then "Depositar, 1 de 5" stops being spoken
    When the player presses T
    Then the player has heard "Depositar, 1 de 5" 1 time
