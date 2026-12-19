Feature: Menu of a Pokémon in the PC
  The player hears the menu that A opens on a Pokémon of the PC's team window, in deposit mode.
  The game's sentences here are invented: its own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player's team is:
      | name    | level | gender | hp | max hp |
      | Starly  | 20    | female | 52 | 52     |
      | Turtwig | 5     | male   | 17 | 23     |
    And the PC is in deposit mode

  # ST-70: AC 1
  @pending
  Scenario: The menu of a Pokémon of the PC is heard without its statement
    Given the PC's team window appears with the first Pokémon selected
    When the PC's menu of the Pokémon appears under "Starly está seleccionado" with "Depositar" selected
    Then the last thing the player hears is "Depositar, 1 de 5"
    And "Depositar, 1 de 5" interrupts what was being spoken
    And the player has not heard "Starly está seleccionado"

  # ST-70: AC 2
  @pending
  Scenario: Moving in the menu of the PC says the new option
    Given the PC's menu of the first Pokémon appears with "Depositar" selected
    When the player presses down and the PC's menu selects "Datos"
    Then the player hears "Datos, 2 de 5"
    And "Datos, 2 de 5" interrupts what was being spoken
    When the player presses T
    Then the player has heard "Datos, 2 de 5" 2 times

  # ST-70: AC 3
  @pending
  Scenario: The marks of a Pokémon are heard with their state
    Given the first Pokémon has the mark "Círculo" set
    When the PC's marks menu of the first Pokémon appears under "Marca tu Pokémon" with "Círculo" selected
    Then the last thing the player hears is "Marca tu Pokémon. Círculo, marcado, 1 de 8"
    When the player presses A and the PC's marks menu toggles "Círculo"
    Then the last thing the player hears is "Círculo, sin marcar, 1 de 8"

  # ST-70: AC 4
  @pending
  Scenario: Releasing a Pokémon asks and is heard
    Given the PC's menu of the first Pokémon appears with "Liberar" selected
    When the PC asks "¿Liberas a este Pokémon?" with "No" selected
    Then the last thing the player hears is "¿Liberas a este Pokémon? No, 2 de 2"

  # ST-70: AC 5
  @pending
  Scenario: Storing a Pokémon says the question of the boxes
    Given the PC's menu of the first Pokémon appears with "Depositar" selected
    When the PC's box selector appears under "¿Dejar en qué caja?"
    Then the last thing the player hears is "¿Dejar en qué caja?"

  # ST-70: AC 6
  @pending
  Scenario: What the PC writes after releasing is heard
    Given the PC's menu of the first Pokémon appears with "Liberar" selected
    When the PC writes "Starly fue liberado"
    Then the last thing the player hears is "Starly fue liberado"
    When the player presses T
    Then the player has heard "Starly fue liberado" 2 times
    When the PC writes "¡Hasta pronto, Starly!"
    Then the last thing the player hears is "¡Hasta pronto, Starly!"

  # ST-70: AC 6
  @pending
  Scenario: A released Pokémon that comes back is heard
    Given the PC's menu of the first Pokémon appears with "Liberar" selected
    When the PC writes "¡Starly ha regresado!"
    Then the last thing the player hears is "¡Starly ha regresado!"
    When the PC writes "¿No quería irse?"
    Then the last thing the player hears is "¿No quería irse?"

  # ST-70: AC 6
  @pending
  Scenario: What the PC writes to stop an action is heard
    Given the PC's menu of the first Pokémon appears with "Depositar" selected
    When the PC writes "No puedes quedarte sin Pokémon"
    Then the last thing the player hears is "No puedes quedarte sin Pokémon"
    When the player presses T
    Then the player has heard "No puedes quedarte sin Pokémon" 2 times

  # ST-70: AC 7
  @pending
  Scenario: Closing the menu of the PC says the Pokémon again
    Given the PC's menu of the first Pokémon appears with "Depositar" selected
    When the PC's menu closes and the team window selects the first Pokémon
    Then the last thing the player hears is "Starly, nivel 20, hembra, sin objeto, 1 de 2"
    And the player has heard "Starly, nivel 20, hembra, sin objeto, 1 de 2" 2 times

  # ST-70: AC 7
  @pending
  Scenario: Storing a Pokémon says the one now selected
    Given the PC's menu of the first Pokémon appears with "Depositar" selected
    And the PC's box selector appears under "¿Dejar en qué caja?"
    When the Pokémon is left in a box and the team window selects the first Pokémon
    Then the last thing the player hears is "Turtwig, nivel 5, macho, sin objeto, 1 de 1"

  # ST-70: AC 7
  @pending
  Scenario: Storing the last Pokémon of the team window says the empty place
    Given the PC's menu of the second Pokémon appears with "Depositar" selected
    And the PC's box selector appears under "¿Dejar en qué caja?"
    When the Pokémon is left in a box and the team window's cursor stays on the empty place
    Then the last thing the player hears is "Vacío"

  # ST-70: AC 8
  @pending
  Scenario: Closing the menu of the PC stops it being spoken
    Given the PC's menu of the first Pokémon appears with "Depositar" selected
    When the PC's menu closes and the team window selects the first Pokémon
    Then "Depositar, 1 de 5" stops being spoken
    When the player presses T
    Then the player has heard "Depositar, 1 de 5" 1 time
