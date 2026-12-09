@pending
Feature: Map items
  J, K and L go through the Poké Balls lying on the ground of the map, in their
  own category, "Objetos", and among everything else in "Todos".

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player has chosen the category "Objetos"

  # ST-36: AC 2, 3
  Scenario Outline: A Poké Ball is heard with the steps to it
    Given the map has a Poké Ball <where> and no other one
    When the player presses L
    Then the last thing the player hears is "<heard>"

    Examples:
      | where                       | heard                                |
      | 3 steps left and 2 steps up | Poké Ball, 3 a la izquierda, 2 arriba |
      | 1 step up                   | Poké Ball, 1 arriba                  |
      | 4 steps right               | Poké Ball, 4 a la derecha            |

  # ST-36: AC 1, 2
  Scenario Outline: Objects come right after the people, and everything counts them
    Given the player is in Twinleaf Town, 4 steps left and 5 steps up from the door of the northeast house
    And the map has a Poké Ball 2 steps up and another 6 steps up, and no person
    And the player has chosen the category "<from>"
    When the player presses <key>
    Then the last thing the player hears is "<heard>"

    Examples:
      | from     | key     | heard       |
      | Personas | Shift+L | Objetos, 2  |
      | Objetos  | Shift+J | Personas, 0 |
      | Todos    | Shift+K | Todos, 7    |

  # ST-36: AC 1
  Scenario: Everything has the Poké Balls among the rest
    Given the player has chosen the category "Todos"
    And the map has a Pokémon Center 2 steps up, a Poké Ball 4 steps up, and a girl 6 steps up looking down
    When the player presses the keys L, L, L one after another
    Then the player has heard, in this order, "Centro Pokémon, 2 arriba", "Poké Ball, 4 arriba" and "Chica, 6 arriba, mirando abajo"

  # ST-36: AC 2
  Scenario Outline: A map with no Poké Balls
    Given the map has a Pokémon Center 2 steps up and no Poké Ball
    When the player presses <key>
    Then the last thing the player hears is "<heard>"

    Examples:
      | key     | heard           |
      | Shift+K | Objetos, 0      |
      | L       | No hay objetos  |
      | K       | No hay objetos  |
      | J       | No hay objetos  |

  # ST-36: AC 2
  Scenario: Poké Balls out of the screen are heard
    Given the map has a Poké Ball 30 steps up and no other one
    When the player presses L
    Then the last thing the player hears is "Poké Ball, 30 arriba"

  # ST-36: AC 2
  Scenario: A hidden item isn't heard
    Given the map has a Poké Ball 2 steps up and a hidden item 1 step up
    When the player presses Shift+K
    And the player presses L
    Then the player has heard "Objetos, 1" 1 time
    And the last thing the player hears is "Poké Ball, 2 arriba"

  # ST-36: AC 4
  Scenario: Poké Balls are numbered and keep their number
    Given the map has a Poké Ball 2 steps up and another 5 steps up, and no other one
    When the player presses the keys L, L one after another
    And the player walks 6 steps right
    And the player presses the keys J, L one after another
    Then the player has heard, in this order, "Poké Ball 2, 2 arriba", "Poké Ball 1, 5 arriba", "Poké Ball 2, 6 a la izquierda, 2 arriba" and "Poké Ball 1, 6 a la izquierda, 5 arriba"

  # ST-36: AC 4, 5
  Scenario: A Poké Ball picked up is no longer heard
    Given the map has a Poké Ball 1 step up and another 5 steps up, and no other one
    When the player picks up the Poké Ball 1 step up
    And the player presses the keys Shift+K, L, L one after another
    Then the player has heard, in this order, "Objetos, 1", "Poké Ball 1, 5 arriba" and "Poké Ball 1, 5 arriba"

  # ST-36: AC 5
  Scenario: A selected Poké Ball picked up leaves none selected
    Given the map has a Poké Ball 1 step up and another 5 steps up, and no other one
    And the player has pressed L
    When the player picks up the Poké Ball 1 step up
    And the player presses K
    Then the last thing the player hears is "Poké Ball 1, 5 arriba"

  # ST-36: AC 6
  Scenario: A Poké Ball isn't a person
    Given the map has a girl 2 steps up, looking down, and a Poké Ball 1 step up
    And the player has chosen the category "Personas"
    When the player presses Shift+K
    And the player presses L
    Then the player has heard "Personas, 1" 1 time
    And the last thing the player hears is "Chica, 2 arriba, mirando abajo"

  # ST-36: AC 7
  Scenario: Outside the overworld the Poké Balls aren't heard
    Given the map has a Poké Ball 2 steps up
    And the player has pressed L
    And a battle has started
    When the player presses K
    Then the last thing the player hears is "Ahora no"
