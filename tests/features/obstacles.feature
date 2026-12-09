@pending
Feature: Obstacles
  J, K and L go through the trees to cut and the rocks to break or push of the
  map, in their own category, "Obstáculos", and among everything else in "Todos".

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player has chosen the category "Obstáculos"

  # ST-37: AC 2, 3
  Scenario Outline: An obstacle is heard by what it is and the steps to it
    Given the map has a <obstacle> <where> and no other obstacle
    When the player presses L
    Then the last thing the player hears is "<heard>"

    Examples:
      | obstacle      | where                       | heard                                         |
      | tree to cut   | 3 steps left and 2 steps up | Árbol para cortar, 3 a la izquierda, 2 arriba |
      | rock to break | 1 step up                   | Roca para romper, 1 arriba                    |
      | rock to push  | 4 steps right               | Roca para empujar, 4 a la derecha             |

  # ST-37: AC 1, 2
  Scenario Outline: Obstacles come right after the objects, and everything counts them
    Given the map has a Pokémon Center 2 steps up, a tree to cut 4 steps up, a rock to break 6 steps up, and nothing else
    And the player has chosen the category "<from>"
    When the player presses <key>
    Then the last thing the player hears is "<heard>"

    Examples:
      | from       | key     | heard         |
      | Objetos    | Shift+L | Obstáculos, 2 |
      | Obstáculos | Shift+J | Objetos, 0    |
      | Todos      | Shift+K | Todos, 3      |

  # ST-37: AC 1
  Scenario: Everything has the obstacles among the rest
    Given the player has chosen the category "Todos"
    And the map has a Pokémon Center 2 steps up, a tree to cut 4 steps up, and a Poké Ball 6 steps up
    When the player presses the keys L, L, L one after another
    Then the player has heard, in this order, "Centro Pokémon, 2 arriba", "Árbol para cortar, 4 arriba" and "Poké Ball, 6 arriba"

  # ST-37: AC 2
  Scenario Outline: A map with no obstacles
    Given the map has a Pokémon Center 2 steps up and no obstacle
    When the player presses <key>
    Then the last thing the player hears is "<heard>"

    Examples:
      | key     | heard             |
      | Shift+K | Obstáculos, 0     |
      | L       | No hay obstáculos |
      | K       | No hay obstáculos |
      | J       | No hay obstáculos |

  # ST-37: AC 2
  Scenario: Obstacles out of the screen are heard
    Given the map has a rock to break 30 steps up and no other obstacle
    When the player presses L
    Then the last thing the player hears is "Roca para romper, 30 arriba"

  # ST-37: AC 4
  Scenario: Obstacles with the same name are numbered and keep their number
    Given the map has a tree to cut 2 steps up, another 5 steps up, and a rock to break 3 steps up, and no other obstacle
    When the player presses the keys L, L, L one after another
    And the player walks 6 steps right
    And the player presses K
    Then the player has heard, in this order, "Árbol para cortar 2, 2 arriba", "Roca para romper, 3 arriba", "Árbol para cortar 1, 5 arriba" and "Árbol para cortar 1, 6 a la izquierda, 5 arriba"

  # ST-37: AC 5
  Scenario: A tree cut is no longer heard
    Given the map has a tree to cut 1 step up and another 5 steps up, and no other obstacle
    When the player cuts the tree 1 step up
    And the player presses the keys Shift+K, L, L one after another
    Then the player has heard, in this order, "Obstáculos, 1", "Árbol para cortar 1, 5 arriba" and "Árbol para cortar 1, 5 arriba"

  # ST-37: AC 5
  Scenario: A selected rock broken leaves none selected
    Given the map has a rock to break 1 step up and a tree to cut 5 steps up, and no other obstacle
    And the player has pressed L
    When the player breaks the rock 1 step up
    And the player presses K
    Then the last thing the player hears is "Árbol para cortar, 5 arriba"

  # ST-37: AC 6
  Scenario: A rock pushed is heard where it is now
    Given the map has a rock to push 1 step up and another 4 steps right, and no other obstacle
    And the player has pressed L
    When the player pushes the rock 1 step up 2 steps further up, walking behind it
    And the player walks 2 steps right
    And the player presses K
    Then the last thing the player hears is "Roca para empujar 1, 2 a la izquierda, 1 arriba"

  # ST-37: AC 7
  Scenario Outline: An obstacle isn't a person nor an object
    Given the map has a girl 2 steps up, looking down, a Poké Ball 3 steps up, and a tree to cut 1 step up
    And the player has chosen the category "<category>"
    When the player presses Shift+K
    And the player presses L
    Then the player has heard "<count>" 1 time
    And the last thing the player hears is "<heard>"

    Examples:
      | category | count       | heard                          |
      | Personas | Personas, 1 | Chica, 2 arriba, mirando abajo |
      | Objetos  | Objetos, 1  | Poké Ball, 3 arriba            |

  # ST-37: AC 8
  Scenario: Outside the overworld the obstacles aren't heard
    Given the map has a tree to cut 2 steps up
    And the player has pressed L
    And a battle has started
    When the player presses K
    Then the last thing the player hears is "Ahora no"
