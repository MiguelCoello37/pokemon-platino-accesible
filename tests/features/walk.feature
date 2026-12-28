Feature: Walk
  Shift+G walks the character to what J and L have selected, by the way G says.
  A map is drawn one tile per character, with up at the top: "@" the player, "."
  floor, "#" wall, "v" a ledge jumped down, "D" the door of the Pokémon Center,
  "G" a girl looking down, "B" a Poké Ball, "T" a tree to cut, "R" a rock to
  break, "~" water, "Q" a girl who follows the player. The tile under a surfing player
  is water. Past the drawing there is no map.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-63: AC 1, 3
  Scenario: Shift+G says where it walks and takes the way of G
    Given the map is:
      """
      ..@..
      ####.
      ##D#.
      .....
      """
    And the player has selected the Pokémon Center
    When the player presses Shift+G
    And the walk ends
    Then the player has heard, in this order, "Caminando hasta Centro Pokémon" and "Has llegado"
    And the character has gone 2 right, 3 down, 2 left, 1 up

  # ISSUE-09
  Scenario: The walk goes through whoever follows the player
    Given the map is:
      """
      #D#
      #.#
      #Q#
      #@#
      """
    And the player has selected the Pokémon Center
    When the player presses Shift+G
    And the walk ends
    Then the character has gone 3 up

  # ST-63: AC 2
  Scenario: The character runs with the running shoes
    Given the map is:
      """
      D
      .
      .
      @
      """
    And the player has the running shoes
    And the player has selected the Pokémon Center
    When the player presses Shift+G
    And the walk ends
    Then the character has run all the way

  # ST-63: AC 2
  Scenario: Without the running shoes the character walks
    Given the map is:
      """
      D
      .
      .
      @
      """
    And the player has selected the Pokémon Center
    When the player presses Shift+G
    And the walk ends
    Then the character has walked all the way

  # ST-63: AC 3
  Scenario: A walk to a door goes through it
    Given the map is:
      """
      D
      .
      @
      """
    And the player has selected the Pokémon Center
    When the player presses Shift+G
    And the walk ends
    Then the character is inside the Pokémon Center
    And the player has heard "Has llegado"

  # ST-63: AC 4
  Scenario: A walk to a person ends facing them, without pressing A
    Given the map is:
      """
      .G.
      ...
      ...
      @..
      """
    And the player has selected the girl
    When the player presses Shift+G
    And the walk ends
    Then the character stands next to the girl, facing her
    And the walk has not pressed A
    And the last thing the player hears is "Has llegado"

  # ST-63: AC 5
  Scenario: A direction stops the walk
    Given the map is:
      """
      D
      .
      .
      .
      @
      """
    And the player has selected the Pokémon Center
    And the player has pressed Shift+G
    When the player presses a direction after 2 steps
    Then the character stays 2 steps from where it started
    And the last thing the player hears is "Parado"

  # ST-63: AC 5
  Scenario: Shift+G again stops the walk
    Given the map is:
      """
      D
      .
      .
      .
      @
      """
    And the player has selected the Pokémon Center
    And the player has pressed Shift+G
    When the player presses Shift+G after 2 steps
    Then the character stays 2 steps from where it started
    And the last thing the player hears is "Parado"

  # ST-63: AC 6
  Scenario Outline: The game taking the character ends the walk
    Given the map is:
      """
      D
      .
      .
      .
      @
      """
    And the player has selected the Pokémon Center
    And the player has pressed Shift+G
    When after 2 steps the game goes to <screen>
    And the game comes back to the overworld
    Then the character stays 2 steps from where it started
    And the player has not heard "Parado"
    And the player has not heard "Has llegado"

    Examples:
      | screen         |
      | a battle       |
      | a conversation |
      | the start menu |

  # ST-63: AC 7
  Scenario: Someone in the way is walked round
    Given the map is:
      """
      .D.
      ...
      ...
      .@.
      """
    And the player has selected the Pokémon Center
    And the player has pressed Shift+G
    When a girl steps into the way
    And the walk ends
    Then the character is inside the Pokémon Center
    And the player has not heard "No hay camino"

  # ST-63: AC 7
  Scenario: A way closed during the walk stops it
    Given the map is:
      """
      #D#
      #.#
      #.#
      #@#
      """
    And the player has selected the Pokémon Center
    And the player has pressed Shift+G
    When a girl steps into the way
    And the walk ends
    Then the last thing the player hears is "No hay camino"

  # ST-63: AC 8
  Scenario: With nothing selected, the walk goes to the nearest
    Given the map is:
      """
      D
      .
      @
      """
    When the player presses Shift+G
    And the walk ends
    Then the player has heard, in this order, "Caminando hasta Centro Pokémon" and "Has llegado"

  # ST-63: AC 8
  Scenario Outline: Shift+G with nowhere to walk
    Given the map is <map>
    When the player presses Shift+G
    Then the last thing the player hears is "<heard>"
    And the character has not moved

    Examples:
      | map                              | heard         |
      | one where the player is at its end | Aquí          |
      | one with a door behind walls     | No hay camino |
      | one with nothing on it           | No hay lugares |

  # ST-63: AC 9
  # ST-65: AC 1
  Scenario Outline: Shift+G says not now
    Given the map is:
      """
      D
      .
      @
      """
    And the player has selected the Pokémon Center
    When the game goes to <screen>
    And the player presses Shift+G
    Then the last thing the player hears is "Ahora no"
    And the character has not moved

    Examples:
      | screen         |
      | a battle       |
      | a conversation |
      | the start menu |

  # ST-63: AC 10
  Scenario: Other shortcuts don't change the walk
    Given the map is:
      """
      D..
      ...
      @.B
      """
    And the player has selected the Pokémon Center
    And the player has pressed Shift+G
    When the player presses L
    And the walk ends
    Then the character is inside the Pokémon Center

  # ST-44: AC 4
  Scenario: The walk jumps down a ledge
    Given the map is:
      """
      @
      .
      v
      .
      D
      """
    And the player has selected the Pokémon Center
    When the player presses Shift+G
    And the walk ends
    Then the character is inside the Pokémon Center

  # ST-64: AC 1
  @pending
  Scenario: The walk cuts a tree and goes on
    Given the map is:
      """
      #D#
      #T#
      #.#
      #@#
      """
    And the player can use Cut
    And the player has selected the Pokémon Center
    When the player presses Shift+G
    And the walk ends
    Then the tree has been cut
    And the character is inside the Pokémon Center

  # ST-64: AC 1
  @pending
  Scenario: The walk breaks a rock and goes on
    Given the map is:
      """
      #D#
      #R#
      #.#
      #@#
      """
    And the player can use Rock Smash
    And the player has selected the Pokémon Center
    When the player presses Shift+G
    And the walk ends
    Then the rock has been broken
    And the character is inside the Pokémon Center

  # ST-64: AC 2
  @pending
  Scenario: Without the move the walk ends at the obstacle
    Given the map is:
      """
      #D#
      #T#
      #.#
      #@#
      """
    And the player can't use Cut
    And the player has selected the Pokémon Center
    When the player presses Shift+G
    And the walk ends
    Then the character stands next to the tree, facing it
    And the game's text about the tree has not been answered

  # ST-64: AC 3
  @pending
  Scenario: A direction stops the walk before the move is used
    Given the map is:
      """
      #D#
      #T#
      #.#
      #.#
      #@#
      """
    And the player can use Cut
    And the player has selected the Pokémon Center
    And the player has pressed Shift+G
    When the player presses a direction after 1 step
    Then the tree has not been cut
    And the last thing the player hears is "Parado"

  # ST-65: AC 1
  Scenario: On the bike, the walk rides there
    Given the map is:
      """
      D
      .
      .
      @
      """
    And the player is on the bike
    And the player has selected the Pokémon Center
    When the player presses Shift+G
    And the walk ends
    Then the character is inside the Pokémon Center
    And the character has not got off the bike

  # ST-65: AC 2
  Scenario: The ride turns and ends where the way says
    Given the map is:
      """
      ...G
      .###
      .###
      @###
      """
    And the player is on the bike
    And the player has selected the girl
    When the player presses Shift+G
    And the walk ends
    Then the character stands next to the girl, facing her

  # ST-83: AC 6
  Scenario: Surfing, the walk goes over the water, ashore and on
    Given the map is:
      """
      D
      .
      ~
      ~
      @
      """
    And the player is surfing
    And the player has selected the Pokémon Center
    When the player presses Shift+G
    And the walk ends
    Then the character is inside the Pokémon Center
    And the player has heard, in this order, "Caminando hasta Centro Pokémon" and "Has llegado"

  # ST-83: AC 6
  Scenario: A direction stops the walk on the water
    Given the map is:
      """
      D
      ~
      ~
      ~
      @
      """
    And the player is surfing
    And the player has selected the Pokémon Center
    And the player has pressed Shift+G
    When the player presses a direction after 2 steps
    Then the character stays 2 steps from where it started
    And the last thing the player hears is "Parado"

  # ST-84: AC 5
  Scenario: The walk starts surfing and goes on
    Given the map is:
      """
      D
      .
      ~
      ~
      .
      @
      """
    And the player can use Surf
    And the player has selected the Pokémon Center
    When the player presses Shift+G
    And the walk ends
    Then the character has started surfing once
    And the character is inside the Pokémon Center
    And the last thing the player hears is "Has llegado"

  # ST-84: AC 6
  Scenario: A direction stops the walk before it starts surfing
    Given the map is:
      """
      D
      ~
      .
      .
      @
      """
    And the player can use Surf
    And the player has selected the Pokémon Center
    And the player has pressed Shift+G
    When the player presses a direction after 1 step
    Then the character has not started surfing
    And the last thing the player hears is "Parado"
