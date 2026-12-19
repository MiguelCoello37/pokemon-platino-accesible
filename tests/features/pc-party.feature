@pending
Feature: Team in the PC
  The player hears each Pokémon of the team window of the PC's box screen. The
  game's sentences here are invented: its own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player's team is:
      | name    | level | gender | hp | max hp |
      | Starly  | 20    | female | 52 | 52     |
      | Turtwig | 5     | male   | 17 | 23     |

  # ST-68: AC 1
  Scenario: The team window says the selected Pokémon with its data and position
    When the PC's team window appears with the first Pokémon selected
    Then the last thing the player hears is "Starly, nivel 20, hembra, sin objeto, 1 de 2"
    When time passes and the player presses nothing
    Then the player has heard "Starly, nivel 20, hembra, sin objeto, 1 de 2" 1 time

  # ST-68: AC 2
  Scenario: A Pokémon of the team window that holds an item says which
    Given the first Pokémon holds the item "Baya Aranja"
    When the PC's team window appears with the first Pokémon selected
    Then the last thing the player hears is "Starly, nivel 20, hembra, lleva Baya Aranja, 1 de 2"

  # ST-68: AC 3
  Scenario: An egg of the team window is heard as an egg
    Given the second Pokémon is an egg
    When the PC's team window appears with the second Pokémon selected
    Then the last thing the player hears is "Huevo, 2 de 2"

  # ST-68: AC 4
  Scenario: Moving in the team window says only the new Pokémon
    Given the PC's team window appears with the first Pokémon selected
    When the player presses right and the PC's team window selects the second Pokémon
    Then the player hears "Turtwig, nivel 5, macho, sin objeto, 2 de 2"
    And "Turtwig, nivel 5, macho, sin objeto, 2 de 2" interrupts what was being spoken

  # ST-68: AC 5
  Scenario: The button that leaves the team window is heard by its word
    Given the PC's team window appears with the second Pokémon selected
    When the player presses down and the PC's team window selects the button "Volver"
    Then the last thing the player hears is "Volver"

  # ST-68: AC 6
  Scenario: T says the selected Pokémon of the team window again
    Given the PC's team window appears with the first Pokémon selected
    When the player presses T
    Then the player has heard "Starly, nivel 20, hembra, sin objeto, 1 de 2" 2 times
    And the repetition of "Starly, nivel 20, hembra, sin objeto, 1 de 2" interrupts what was being spoken

  # ST-68: AC 7
  Scenario: Closing the team window stops it being spoken
    Given the PC's team window appears with the first Pokémon selected
    When the PC's team window closes
    Then "Starly, nivel 20, hembra, sin objeto, 1 de 2" stops being spoken
    When the player presses T
    Then the player has heard "Starly, nivel 20, hembra, sin objeto, 1 de 2" 1 time
