@pending
Feature: Furnishings
  J, K and L go through the PCs, TVs, radios, bookshelves, trash cans, fridges,
  sinks, posters and maps on the walls of the map, in their own category, "Aparatos y muebles", and among everything else
  in "Todos"; G says the way to the one selected and Shift+G walks there. A map
  is drawn one tile per character, with up at the top: "@" the player, "."
  floor, "#" wall, "P" a PC examined from below, "b" a bookshelf examined from
  below, "t" a trash can examined from any side. Past the drawing there is no
  map.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player has chosen the category "Aparatos y muebles"

  # ST-40: AC 2, 3
  Scenario Outline: A furnishing is heard by what it is and the steps to it
    Given the map has a <what> <where> and no other furnishing
    When the player presses L
    Then the last thing the player hears is "<heard>"

    Examples:
      | what            | where                         | heard                       |
      | PC              | 2 steps right and 1 step up   | PC, 2 a la derecha, 1 arriba |
      | TV              | 1 step up                     | Televisión, 1 arriba        |
      | radio           | 3 steps left                  | Radio, 3 a la izquierda     |
      | bookshelf       | 2 steps up                    | Estantería, 2 arriba        |
      | display cabinet | 2 steps up                    | Estantería, 2 arriba        |
      | trash can       | 1 step down                   | Papelera, 1 abajo           |
      | fridge          | 1 step up                     | Nevera, 1 arriba            |
      | sink            | 1 step up                     | Fregadero, 1 arriba         |
      | poster          | 1 step up                     | Póster, 1 arriba            |
      | map on a wall   | 1 step up                     | Mapa, 1 arriba              |

  # ST-40: AC 1, 2
  Scenario Outline: Appliances and furniture come right after the berries, and everything counts them
    Given the map has an exit 2 steps down, a PC 4 steps up, a TV 6 steps up, and nothing else
    And the player has chosen the category "<from>"
    When the player presses <key>
    Then the last thing the player hears is "<heard>"

    Examples:
      | from               | key     | heard                 |
      | Bayas              | Shift+L | Aparatos y muebles, 2 |
      | Aparatos y muebles | Shift+J | Bayas, 0              |
      | Todos              | Shift+K | Todos, 3              |

  # ST-40: AC 1
  Scenario: Everything has the furnishings among the rest
    Given the player has chosen the category "Todos"
    And the map has an exit 2 steps down, a PC 4 steps up, and a girl 6 steps up looking down
    When the player presses the keys L, L, L one after another
    Then the player has heard, in this order, "Salida, 2 abajo", "PC, 4 arriba" and "Chica, 6 arriba, mirando abajo"

  # ST-40: AC 2
  Scenario Outline: A map with no furnishings
    Given the map has an exit 2 steps down and no furnishing
    When the player presses <key>
    Then the last thing the player hears is "<heard>"

    Examples:
      | key     | heard                      |
      | Shift+K | Aparatos y muebles, 0      |
      | L       | No hay aparatos ni muebles |
      | K       | No hay aparatos ni muebles |
      | J       | No hay aparatos ni muebles |

  # ST-40: AC 2
  Scenario: Furnishings out of the screen are heard
    Given the map has a PC 30 steps up and no other furnishing
    When the player presses L
    Then the last thing the player hears is "PC, 30 arriba"

  # ST-40: AC 5
  Scenario: Furnishings with the same name are numbered
    Given the map has a bookshelf 2 steps up, another 2 steps up and 3 steps right, and a TV 6 steps up, and no other furnishing
    When the player presses the keys L, L, L one after another
    Then the player has heard, in this order, "Estantería 1, 2 arriba", "Estantería 2, 3 a la derecha, 2 arriba" and "Televisión, 6 arriba"

  # ST-40: AC 5
  Scenario: A wide bookshelf is one furnishing
    Given the map has a bookshelf 2 tiles wide whose nearest tile is 2 steps up, and no other furnishing
    When the player presses Shift+K
    And the player presses L
    Then the player has heard "Aparatos y muebles, 1" 1 time
    And the last thing the player hears is "Estantería, 2 arriba"

  # ST-40: AC 4
  Scenario Outline: A trash can doesn't say what it hides
    Given the map has a trash can 2 steps up with a hidden item in it, and no other furnishing nor Poké Ball
    And the player has chosen the category "<category>"
    When the player presses L
    Then the last thing the player hears is "<heard>"

    Examples:
      | category           | heard              |
      | Aparatos y muebles | Papelera, 2 arriba |
      | Objetos            | No hay objetos     |

  # ST-40: AC 6
  Scenario Outline: A poster is a furnishing, not a sign
    Given the map has a poster 1 step up and a sign 2 steps up, and nothing else
    And the player has chosen the category "<category>"
    When the player presses Shift+K
    And the player presses L
    Then the player has heard "<count>" 1 time
    And the last thing the player hears is "<heard>"

    Examples:
      | category           | count                 | heard            |
      | Aparatos y muebles | Aparatos y muebles, 1 | Póster, 1 arriba |
      | Carteles           | Carteles, 1           | Cartel, 2 arriba |

  # ST-40: AC 7
  Scenario: Outside the overworld the furnishings aren't heard
    Given the map has a PC 2 steps up
    And the player has pressed L
    And a battle has started
    When the player presses K
    Then the last thing the player hears is "Ahora no"

  # ST-40: AC 8
  Scenario: The way to a furnishing ends in front of it, facing it
    Given the map is:
      """
      #P##
      ....
      ....
      @...
      """
    And the player has selected the PC
    When the player presses G
    Then the last thing the player hears is "1 a la derecha, 3 arriba"

  # ST-40: AC 8
  Scenario: The way goes to the side the furnishing is examined from
    Given the map is:
      """
      @...
      .P..
      ....
      """
    And the player has selected the PC
    When the player presses G
    Then the last thing the player hears is "2 abajo, 1 a la derecha, 1 arriba"

  # ST-40: AC 8
  Scenario: A furnishing examined from any side is reached by the nearest
    Given the map is:
      """
      ...@
      .t..
      ....
      """
    And the player has selected the trash can
    When the player presses G
    Then the last thing the player hears is "2 a la izquierda, 1 abajo"

  # ST-40: AC 8
  Scenario: The way to a wide bookshelf ends in front of its nearest tile
    Given the map is:
      """
      #bb#
      ....
      ...@
      """
    And the player has selected the bookshelf
    When the player presses G
    Then the last thing the player hears is "1 a la izquierda, 2 arriba"

  # ST-40: AC 8
  Scenario: With the front of a furnishing closed, G says there is no way
    Given the map is:
      """
      .P.
      .#.
      @..
      """
    And the player has selected the PC
    When the player presses G
    Then the last thing the player hears is "No hay camino"

  # ST-40: AC 9
  Scenario: Shift+G walks in front of a furnishing, without pressing A
    Given the map is:
      """
      #P##
      ....
      ....
      @...
      """
    And the player has selected the PC
    When the player presses Shift+G
    And the walk ends
    Then the player has heard, in this order, "Caminando hasta PC" and "Has llegado"
    And the character stands below the PC, facing it
    And the walk has not pressed A
