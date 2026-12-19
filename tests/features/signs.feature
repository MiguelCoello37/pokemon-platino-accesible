@pending
Feature: Signs
  J, K and L go through the signs and mailboxes of the map, in their own
  category, "Carteles", and among everything else in "Todos". What a sign says
  is heard only when the player reads it with A. G says the way to the one
  selected and Shift+G walks there. A map is drawn one tile per character, with
  up at the top: "@" the player, "." floor, "#" wall, "s" a sign read from
  below. Past the drawing there is no map.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player has chosen the category "Carteles"

  # ST-38: AC 2, 3
  Scenario Outline: A sign or a mailbox is heard with the steps to it
    Given the map has a <what> <where> and no other sign
    When the player presses L
    Then the last thing the player hears is "<heard>"

    Examples:
      | what    | where                          | heard                           |
      | sign    | 3 steps right and 1 step down  | Cartel, 3 a la derecha, 1 abajo |
      | mailbox | 1 step left                    | Buzón, 1 a la izquierda         |

  # ST-38: AC 1, 2
  Scenario Outline: Signs come right after the appliances and furniture, and everything counts them
    Given the map has a Pokémon Center 2 steps up, a sign 4 steps up, a mailbox 6 steps up, and nothing else
    And the player has chosen the category "<from>"
    When the player presses <key>
    Then the last thing the player hears is "<heard>"

    Examples:
      | from       | key     | heard         |
      | Aparatos y muebles | Shift+L | Carteles, 2           |
      | Carteles           | Shift+J | Aparatos y muebles, 0 |
      | Todos              | Shift+K | Todos, 3              |

  # ST-38: AC 1
  Scenario: Everything has the signs among the rest
    Given the player has chosen the category "Todos"
    And the map has a Pokémon Center 2 steps up, a sign 4 steps up, and a Poké Ball 6 steps up
    When the player presses the keys L, L, L one after another
    Then the player has heard, in this order, "Centro Pokémon, 2 arriba", "Cartel, 4 arriba" and "Poké Ball, 6 arriba"

  # ST-38: AC 2
  Scenario Outline: A map with no signs
    Given the map has a Pokémon Center 2 steps up and no sign
    When the player presses <key>
    Then the last thing the player hears is "<heard>"

    Examples:
      | key     | heard            |
      | Shift+K | Carteles, 0      |
      | L       | No hay carteles  |
      | K       | No hay carteles  |
      | J       | No hay carteles  |

  # ST-38: AC 2
  Scenario: Signs out of the screen are heard
    Given the map has a sign 30 steps up and no other sign
    When the player presses L
    Then the last thing the player hears is "Cartel, 30 arriba"

  # ST-38: AC 4
  Scenario: Signs are numbered apart from mailboxes
    Given the map has a sign 2 steps up, another 5 steps up, and a mailbox 3 steps up, and no other sign
    When the player presses the keys L, L, L one after another
    And the player walks 6 steps right
    And the player presses K
    Then the player has heard, in this order, "Cartel 2, 2 arriba", "Buzón, 3 arriba", "Cartel 1, 5 arriba" and "Cartel 1, 6 a la izquierda, 5 arriba"

  # ST-38: AC 5
  Scenario: What the player reads on a wall isn't a sign
    Given the map has a sign 2 steps up and a poster 1 step up
    When the player presses Shift+K
    And the player presses L
    Then the player has heard "Carteles, 1" 1 time
    And the last thing the player hears is "Cartel, 2 arriba"

  # ST-38: AC 6
  Scenario: Outside the overworld the signs aren't heard
    Given the map has a sign 2 steps up
    And the player has pressed L
    And a battle has started
    When the player presses K
    Then the last thing the player hears is "Ahora no"

  # ST-38: AC 7
  Scenario: The way to a sign ends in front of it, facing it
    Given the map is:
      """
      .s..
      ....
      ....
      @...
      """
    And the player has selected the sign
    When the player presses G
    Then the last thing the player hears is "1 a la derecha, 3 arriba"

  # ST-38: AC 7
  Scenario: The way goes to the side the sign is read from
    Given the map is:
      """
      @...
      .s..
      ....
      """
    And the player has selected the sign
    When the player presses G
    Then the last thing the player hears is "2 abajo, 1 a la derecha, 1 arriba"

  # ST-38: AC 7
  Scenario: With the front of a sign closed, G says there is no way
    Given the map is:
      """
      .s.
      .#.
      @..
      """
    And the player has selected the sign
    When the player presses G
    Then the last thing the player hears is "No hay camino"

  # ST-38: AC 8
  Scenario: Shift+G walks in front of a sign, without pressing A
    Given the map is:
      """
      .s..
      ....
      ....
      @...
      """
    And the player has selected the sign
    When the player presses Shift+G
    And the walk ends
    Then the player has heard, in this order, "Caminando hasta Cartel" and "Has llegado"
    And the character stands below the sign, facing it
    And the walk has not pressed A
