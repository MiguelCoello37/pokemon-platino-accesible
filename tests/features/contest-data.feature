Feature: Contest data of a Pokémon
  The player hears the pages that appear once they have been to the contest hall.
  The game's sentences here are invented.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player's team is:
      | name    | level | gender | hp | max hp |
      | Turtwig | 5     | male   | 17 | 23     |
      | Starly  | 3     | female | 14 | 14     |

  # ST-58: AC 1, 2
  @pending
  Scenario: The condition is heard as how far the graph reaches and the sparkles
    Given the player has been to the contest hall
    And the player opens the data of the first Pokémon
    When the player presses right until the data show the condition
    Then what the player hears includes "Carisma, 0 por ciento, Belleza, 60 por ciento"
    And what the player hears includes "Brillo: 3 destellos"

  # ST-58: AC 3
  @pending
  Scenario: J, K and L go through the condition one by one
    Given the data show the condition of the first Pokémon
    When the player presses J
    Then the player hears "Brillo: 3 destellos"

  # ST-59: AC 1
  @pending
  Scenario: The contest moves page is heard with each move's contest type
    Given the player has been to the contest hall
    And the player opens the data of the first Pokémon
    When the player presses right until the data show the contest moves
    Then what the player hears includes "Placaje, dureza, 30 de 35 PP"

  # ST-59: AC 2
  @pending
  Scenario: A selected contest move is heard with its hearts and description
    Given the data show the contest moves of the first Pokémon
    When the player presses A and the data select the move "Placaje"
    Then the last thing the player hears is "Placaje, dureza, 30 de 35 PP, atractivo 2 corazones. Gusta al jurado."

  # ST-60: AC 1
  @pending
  Scenario: The ribbons page is heard with how many there are
    Given the first Pokémon has 2 ribbons
    And the player opens the data of the first Pokémon
    When the player presses right until the data show the ribbons
    Then what the player hears includes "Número de cintas: 2"

  # ST-60: AC 2
  @pending
  Scenario: A selected ribbon is heard with its description and position
    Given the data show the ribbons of a Pokémon with 2 ribbons
    When the player presses A and the data select the first ribbon
    Then the last thing the player hears is "Cinta Uno. Premio de prueba. 1 de 2"

  # ST-60: AC 3
  @pending
  Scenario: A Pokémon with no ribbons says there are none
    Given the first Pokémon has 0 ribbons
    And the player opens the data of the first Pokémon
    When the player presses right until the data show the ribbons
    Then what the player hears includes "Número de cintas: 0"
