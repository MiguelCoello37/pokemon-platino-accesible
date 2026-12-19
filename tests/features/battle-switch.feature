@pending
Feature: Changing Pokémon in a battle
  The player hears the Pokémon of the switch screen and the menu of the one they choose. The
  game's sentences here are invented: its own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player's team is:
      | name    | level | gender | hp | max hp |
      | Starly  | 20    | female | 13 | 56     |
      | Turtwig | 25    | male   | 68 | 75     |
      | Shinx   | 14    | female | 37 | 37     |
    And the first Pokémon is fighting
    And the switch menu has no question and its buttons say "Cambiar", "Datos", "Movimientos" and "Volver"

  # ST-69: AC 1
  Scenario: The switch screen says the question and then the selected Pokémon
    When the game prints "Elige un Pokémon." at once, with no text printer, and the switch screen appears with the first Pokémon selected
    And time passes and the player presses nothing
    Then "Elige un Pokémon." is heard
    And "Starly, nivel 20, hembra, 13 de 56 PS, en combate, 1 de 3" is heard after "Elige un Pokémon."
    And nothing interrupted "Elige un Pokémon."
    And the player has heard "Elige un Pokémon." 1 time
    And the player has heard "Starly, nivel 20, hembra, 13 de 56 PS, en combate, 1 de 3" 1 time

  # ST-69: AC 2
  Scenario: A status condition and the Pokémon that is fighting are heard after the HP
    Given the first Pokémon is poisoned
    When the switch screen appears with the first Pokémon selected
    Then the last thing the player hears is "Starly, nivel 20, hembra, 13 de 56 PS, envenenado, en combate, 1 de 3"

  # ST-69: AC 2
  Scenario: A fainted Pokémon of the switch screen is heard as fainted
    Given the third Pokémon has fainted
    When the switch screen appears with the third Pokémon selected
    Then the last thing the player hears is "Shinx, nivel 14, hembra, 0 de 37 PS, debilitado, 3 de 3"

  # ST-69: AC 3
  Scenario: An egg of the switch screen is heard as an egg
    Given the third Pokémon is an egg
    When the switch screen appears with the third Pokémon selected
    Then the last thing the player hears is "Huevo, 3 de 3"

  # ST-69: AC 4
  Scenario Outline: Moving in the switch screen says only the new entry
    Given the switch screen appears with <from> selected
    And the player is still hearing "<before>"
    When the player presses <key> and <to> is selected in the switch screen
    Then "<after>" interrupts "<before>"

    Examples:
      | from            | before                                                  | key   | to                | after                                         |
      | the first       | Starly, nivel 20, hembra, 13 de 56 PS, en combate, 1 de 3 | right | the second        | Turtwig, nivel 25, macho, 68 de 75 PS, 2 de 3 |
      | the third       | Shinx, nivel 14, hembra, 37 de 37 PS, 3 de 3            | right | the go back button | Volver                                        |

  # ST-69: AC 4
  Scenario: A press at the edge of the switch screen says nothing
    Given the switch screen appears with the first Pokémon selected
    And the player is still hearing "Starly, nivel 20, hembra, 13 de 56 PS, en combate, 1 de 3"
    When the player presses up and the selection doesn't move in the switch screen
    Then the player has heard "Starly, nivel 20, hembra, 13 de 56 PS, en combate, 1 de 3" 1 time
    And nothing interrupted "Starly, nivel 20, hembra, 13 de 56 PS, en combate, 1 de 3"

  # ST-69: AC 5
  Scenario: T says the selected Pokémon of the switch screen again
    Given the switch screen appears with the second Pokémon selected
    And the player is still hearing "Turtwig, nivel 25, macho, 68 de 75 PS, 2 de 3"
    When the player presses T
    Then "Turtwig, nivel 25, macho, 68 de 75 PS, 2 de 3" interrupts "Turtwig, nivel 25, macho, 68 de 75 PS, 2 de 3"

  # ST-69: AC 6
  Scenario: Choosing a Pokémon says the button of the switch menu
    Given the switch screen appears with the second Pokémon selected
    And the player is still hearing "Turtwig, nivel 25, macho, 68 de 75 PS, 2 de 3"
    When the player chooses it and the switch menu appears with "Cambiar" selected
    Then "Cambiar" interrupts "Turtwig, nivel 25, macho, 68 de 75 PS, 2 de 3"
    And the player has heard "Cambiar" 1 time
    And the player has heard "Turtwig, nivel 25, macho, 68 de 75 PS, 2 de 3" 1 time

  # ST-69: AC 7
  Scenario: The buttons of an egg are heard with words
    Given the third Pokémon is an egg
    And the switch menu of the third Pokémon appears with "Cambiar" selected
    When the player presses right and the game's button for its data is selected in the switch menu
    Then the last thing the player hears is "Datos"
    When the player presses right and the game's button for its moves is selected in the switch menu
    Then the last thing the player hears is "Movimientos"

  # ST-69: AC 7
  Scenario: Moving in the switch menu says only the new button
    Given the switch menu of the second Pokémon appears with "Cambiar" selected
    And the player is still hearing "Cambiar"
    When the player presses right and "Datos" is selected in the switch menu
    Then "Datos" interrupts "Cambiar"

  # ST-69: AC 7
  Scenario: A press at the edge of the switch menu says nothing
    Given the switch menu of the second Pokémon appears with "Cambiar" selected
    And the player is still hearing "Cambiar"
    When the player presses left and the selection doesn't move in the switch menu
    Then the player has heard "Cambiar" 1 time
    And nothing interrupted "Cambiar"

  # ST-69: AC 7
  Scenario: T says the selected button of the switch menu again
    Given the switch menu of the second Pokémon appears with "Movimientos" selected
    And the player is still hearing "Movimientos"
    When the player presses T
    Then "Movimientos" interrupts "Movimientos"

  # ST-69: AC 8
  Scenario: A switch that can't be made says why
    Given the switch menu of the first Pokémon appears with "Cambiar" selected
    When the player chooses it and the game writes "Starly ya está en combate."
    Then the last thing the player hears is "Starly ya está en combate."
    When the switch menu is back with "Cambiar" selected
    Then the last thing the player hears is "Cambiar"

  # ST-69: AC 9
  Scenario: Going back from the switch menu says the Pokémon again
    Given the switch menu of the second Pokémon appears with "Volver" selected
    When the player chooses it and the switch screen is back with the second Pokémon selected
    Then the last thing the player hears is "Turtwig, nivel 25, macho, 68 de 75 PS, 2 de 3"

  # ST-69: AC 10
  Scenario: Closing the switch screen stops it being spoken
    Given the switch screen appears with the second Pokémon selected
    And the player is still hearing "Turtwig, nivel 25, macho, 68 de 75 PS, 2 de 3"
    When the switch screen closes
    Then what the player was hearing stops
    When the player presses T
    Then the player hears nothing more
