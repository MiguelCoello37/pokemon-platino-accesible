Feature: Ways
  G says the walking way from the player to what J and L have selected, turn by
  turn. A map is drawn one tile per character, with up at the top: "@" the
  player, "." floor, "," tall grass, "#" wall, "v" a ledge jumped down, "D" the
  door of the Pokémon Center, "M" the door of the Poké Mart, "d" the door of a
  house, "C" the tile of the connection to Route 201, "G" a girl looking down,
  "B" a Poké Ball, "T" a tree to cut, "R" a rock to break, "S" a rock to push, "~" water,
  "N" the Pokémon Center's nurse, "=" a counter, "H" a bridge, "E" the end of a
  bridge, "K" a bike bridge, "W" a bridge over water, "A" the player up on a bridge,
  "P" a landing stage at the height of the water, "F" a waterfall, "Q" a girl who
  follows the player. The tile under a surfing player is water.
  Past the drawing there is no map.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-43: AC 1, 2, 4
  Scenario: The way goes round a wall, turn by turn
    Given the map is:
      """
      ..@..
      ####.
      ##D#.
      .....
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "2 a la derecha, 3 abajo, 2 a la izquierda, 1 arriba"

  # ST-43: AC 1
  Scenario: The way is said only as directions and steps
    Given the map is:
      """
      D
      .
      .
      .
      @
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "4 arriba"

  # ST-43: AC 2
  Scenario: The way goes round people and Poké Balls
    Given the map is:
      """
      ..D.#
      ..G.#
      .#B##
      ..@.#
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "2 a la izquierda, 3 arriba, 2 a la derecha"

  # ST-43: AC 2
  Scenario: The way goes round water
    Given the map is:
      """
      ..D..
      .~~~.
      ..@..
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "2 a la izquierda, 2 arriba, 2 a la derecha"

  # ST-43: AC 2
  Scenario: The way never steps on another door
    Given the map is:
      """
      .....
      @d.D.
      #####
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "1 arriba, 3 a la derecha, 1 abajo"

  # ST-43: AC 2
  Scenario: Tall grass is walked like any floor
    Given the map is:
      """
      ..D..
      .,,,.
      .,,,.
      ..@..
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "3 arriba"

  # ST-43: AC 3
  Scenario: Of the shortest ways, the one with fewest turns
    Given the map is:
      """
      ....D
      .....
      @....
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "4 a la derecha, 2 arriba"

  # ST-43: AC 3
  Scenario: Of those, the one that goes sideways first
    Given the map is:
      """
      ....D
      .....
      @#...
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "2 arriba, 4 a la derecha"

  # ST-43: AC 4
  Scenario: The way to a person ends facing them
    Given the map is:
      """
      .G.
      ...
      ...
      @..
      """
    And the player has selected the girl
    When the player presses G
    Then the last thing the player hears is "1 a la derecha, 3 arriba"

  # ST-43: AC 4
  Scenario: The way to a person behind a counter ends in front of it
    Given the map is:
      """
      .N.
      #=#
      ...
      @..
      """
    And the player has selected the nurse
    When the player presses G
    Then the last thing the player hears is "1 a la derecha, 2 arriba"

  # ST-43: AC 4
  Scenario: The way to a connection ends on its tile
    Given the map is:
      """
      ..C..
      ####.
      ..@..
      """
    And the player has selected the connection to Route 201
    When the player presses G
    Then the last thing the player hears is "2 a la derecha, 2 arriba, 2 a la izquierda"

  # ST-43: AC 5
  Scenario: Where the way ends, G says here
    Given the map is:
      """
      ..C..
      .....
      """
    And the player stands on the tile of the connection to Route 201
    And the player has selected the connection to Route 201
    When the player presses G
    Then the last thing the player hears is "Aquí"

  # ST-43: AC 6
  Scenario: With no way, G says so
    Given the map is:
      """
      .....
      .###.
      .#D#.
      .###.
      ..@..
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "No hay camino"

  # ST-43: AC 7
  Scenario: With nothing selected, G goes to the nearest
    Given the map is:
      """
      M....
      .....
      ..D..
      .....
      ..@..
      """
    And the player has chosen the category "Lugares"
    When the player presses G
    Then the last thing the player hears is "2 arriba"
    When the player presses K
    Then the last thing the player hears is "Centro Pokémon, 2 arriba"

  # ST-43: AC 7
  Scenario: With nothing in the category, G says what K says
    Given the map has no places
    And the player has chosen the category "Lugares"
    When the player presses G
    Then the last thing the player hears is "No hay lugares"

  # ST-43: AC 8
  Scenario: Each press works the way out again from where the player is
    Given the map is:
      """
      ..D..
      .....
      .....
      .....
      ..@..
      """
    And the player has selected the Pokémon Center
    And the player has pressed G
    When the player walks 1 step left
    And the player presses G
    Then the last thing the player hears is "1 a la derecha, 4 arriba"
    When the player presses K
    Then the last thing the player hears is "Centro Pokémon, 1 a la derecha, 4 arriba"

  # ST-43: AC 9
  Scenario: G interrupts what is being spoken
    Given the map is:
      """
      D
      .
      @
      """
    And the player has selected the Pokémon Center
    And the player is still hearing the page "Hoy hace sol"
    When the player presses G
    Then "2 arriba" interrupts "Hoy hace sol"

  # ST-43: AC 9
  Scenario Outline: Outside the overworld G says not now
    Given the map is:
      """
      D
      .
      @
      """
    And the player has selected the Pokémon Center
    When the game goes to <screen>
    And the player presses G
    Then the last thing the player hears is "Ahora no"
    When the game goes back to the same map
    And the player presses G
    Then the last thing the player hears is "2 arriba"

    Examples:
      | screen   |
      | a battle |
      | the Bag  |

  # ST-61: AC 2
  Scenario: G says the way to a locked door
    Given the player is 3 steps below the locked door of the Valley Windworks
    And the player has pressed L
    When the player presses G
    Then the last thing the player hears is "3 arriba"

  # ST-44: AC 1
  Scenario: The way jumps down a ledge and says where
    Given the map is:
      """
      ..@..
      .....
      vvvvv
      .....
      ..D..
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "1 abajo, salta abajo, 1 abajo"

  # ST-44: AC 2
  Scenario: A ledge is never climbed
    Given the map is:
      """
      ..D..
      .....
      vvvvv
      .....
      ..@..
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "No hay camino"

  # ST-44: AC 3
  Scenario: A jump counts as one step
    Given the map is:
      """
      @.
      v.
      .D
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "salta abajo, 1 a la derecha"

  # ST-45: AC 1
  @pending
  Scenario: The way cuts a tree and says where
    Given the map is:
      """
      #D#
      #.#
      #.#
      #T#
      #.#
      #.#
      #@#
      """
    And the player can use Cut
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "2 arriba, corta el árbol, 4 arriba"

  # ST-45: AC 1
  @pending
  Scenario: Where the player has to turn to the tree, the way says where it is
    Given the map is:
      """
      D.T.
      ###.
      ###@
      """
    And the player can use Cut
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "2 arriba, corta el árbol a la izquierda, 3 a la izquierda"

  # ST-45: AC 1, 2
  @pending
  Scenario: The way breaks a rock when that is shortest
    Given the map is:
      """
      ..D..
      .....
      ..R..
      .....
      ..@..
      """
    And the player can use Rock Smash
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "1 arriba, rompe la roca, 3 arriba"

  # ST-45: AC 2
  @pending
  Scenario: A way round shorter than cutting goes round
    Given the map is:
      """
      D..
      T..
      ...
      .@.
      """
    And the player can use Cut
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "3 arriba, 1 a la izquierda"

  # ST-45: AC 6
  @pending
  Scenario: A rock to push is a wall
    Given the map is:
      """
      #D#
      #S#
      #@#
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "No hay camino"

  # ST-45: AC 3, 4
  @pending
  Scenario Outline: Without what the move needs, the way goes round
    Given the map is:
      """
      .D#
      .<obstacle>#
      .@#
      """
    And the player is facing up
    And the player can use <move> but for <missing>
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "1 a la izquierda, 2 arriba, 1 a la derecha"
    When <solved>
    And the player presses G
    Then the last thing the player hears is "<through>, 2 arriba"

    Examples:
      | obstacle | move       | missing                 | solved                                  | through        |
      | T        | Cut        | the badge               | the player gets the badge               | corta el árbol |
      | T        | Cut        | a Pokémon that knows it | a Pokémon of the team learns Cut        | corta el árbol |
      | R        | Rock Smash | the badge               | the player gets the badge               | rompe la roca  |
      | R        | Rock Smash | a Pokémon that knows it | a Pokémon of the team learns Rock Smash | rompe la roca  |

  # ST-45: AC 5
  @pending
  Scenario Outline: With no way round, G says what is missing
    Given the map is:
      """
      #D#
      #<obstacle>#
      #@#
      """
    And the player can use <move> but for <missing>
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "<heard>"

    Examples:
      | obstacle | move       | missing                               | heard                                                              |
      | T        | Cut        | a Pokémon that knows it               | No hay camino, hace falta la MO Corte                              |
      | T        | Cut        | the badge                             | No hay camino, hace falta la medalla Bosque                        |
      | R        | Rock Smash | a Pokémon that knows it               | No hay camino, hace falta la MO Golpe Roca                         |
      | R        | Rock Smash | the badge                             | No hay camino, hace falta la medalla Lignito                       |
      | R        | Rock Smash | the badge and a Pokémon that knows it | No hay camino, hacen falta la MO Golpe Roca y la medalla Lignito   |

  # ST-45: AC 5
  @pending
  Scenario: G says all that the way through would need
    Given the map is:
      """
      #D#
      #T#
      #R#
      #R#
      #@#
      """
    And the player can use Cut but for a Pokémon that knows it
    And the player can use Rock Smash but for a Pokémon that knows it
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "No hay camino, hacen falta la MO Golpe Roca y la MO Corte"

  # ST-45: AC 5
  @pending
  Scenario: With no way even breaking rocks, G says only that
    Given the map is:
      """
      #D#
      ###
      #R#
      #@#
      """
    And the player can use Rock Smash but for a Pokémon that knows it
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "No hay camino"

  # ISSUE-05
  Scenario: On a bridge, the way goes round to what is underneath
    Given the map is:
      """
      ....
      #E#.
      BA..
      #E#.
      """
    When the player presses G
    Then the last thing the player hears is "2 arriba, 2 a la derecha, 2 abajo, 3 a la izquierda"

  # ISSUE-05
  Scenario: From under a bridge, the way never climbs onto it
    Given the map is:
      """
      #D#
      #E#
      .H.
      #@#
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "No hay camino"

  # ISSUE-05
  Scenario: A way crosses a bridge from its end
    Given the map is:
      """
      D
      E
      H
      E
      @
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "4 arriba"

  # ISSUE-05
  Scenario: A bike bridge is passed under on foot
    Given the map is:
      """
      D
      .
      K
      .
      @
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "4 arriba"

  # ISSUE-09
  Scenario: Whoever follows the player doesn't shut the way
    Given the map is:
      """
      #@#
      #Q#
      #.#
      #D#
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "3 abajo"

  # ISSUE-05
  Scenario: Under a bridge over water there is water
    Given the map is:
      """
      #D#
      #.#
      .W.
      #@#
      """
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "No hay camino"

  # ST-83: AC 1, 2
  Scenario: Surfing, the way goes over the water and says where it goes ashore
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
    When the player presses G
    Then the last thing the player hears is "2 arriba, a tierra arriba, 1 arriba"

  # ST-83: AC 1, 2
  Scenario: Surfing, the way to a person on the shore ends facing them
    Given the map is:
      """
      G
      ~
      @
      """
    And the player is surfing
    And the player has selected the girl
    When the player presses G
    Then the last thing the player hears is "2 arriba"

  # ST-83: AC 1
  Scenario: Surfing, the way goes round what stands out of the water
    Given the map is:
      """
      C~~
      ##~
      @~~
      """
    And the player is surfing
    And the tile of the connection to Route 201 is water
    And the player has selected the connection to Route 201
    When the player presses G
    Then the last thing the player hears is "2 a la derecha, 2 arriba, 2 a la izquierda"

  # ST-83: AC 2, 3
  Scenario: Surfing, the way goes ashore from the side of a landing stage
    Given the map is:
      """
      #P~~~
      DP~~@
      #P~~~
      """
    And the player is surfing
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "2 a la izquierda, a tierra a la izquierda, 1 a la izquierda"

  # ST-83: AC 3
  Scenario: Surfing, the way passes under a bridge over water
    Given the map is:
      """
      #D#
      #~#
      .W.
      #@#
      """
    And the player is surfing
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "2 arriba, a tierra arriba"

  # ST-83: AC 4
  # ST-84: AC 2
  Scenario: Once ashore, the way goes on by land
    Given the map is:
      """
      D...
      ~##.
      ....
      @###
      """
    And the player is surfing
    And the player can use Surf
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "a tierra arriba, surfea arriba, a tierra arriba"

  # ST-83: AC 5
  Scenario: Surfing, the way goes round a waterfall
    Given the map is:
      """
      D..
      F#~
      ~~~
      @##
      """
    And the player is surfing
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "1 arriba, 2 a la derecha, 1 arriba, a tierra arriba, 2 a la izquierda"

  # ST-84: AC 1
  Scenario: The way goes into the water and says where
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
    When the player presses G
    Then the last thing the player hears is "1 arriba, surfea arriba, 1 arriba, a tierra arriba, 1 arriba"

  # ST-84: AC 2
  Scenario: The way over the water is taken when it is shortest
    Given the map is:
      """
      ..D..
      .~~~.
      ..@..
      """
    And the player can use Surf
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "surfea arriba, a tierra arriba"

  # ST-84: AC 3
  Scenario Outline: The way goes into the water only once the player can use Surf
    Given the map is:
      """
      #D#
      #~#
      #@#
      """
    And the player can use Surf but for <missing>
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "No hay camino"
    When <solved>
    And the player presses G
    Then the last thing the player hears is "surfea arriba, a tierra arriba"

    Examples:
      | missing                          | solved                            |
      | the badge                        | the player gets the badge         |
      | a Pokémon that knows it          | a Pokémon of the team learns Surf |
      | someone travelling with them     | nobody travels with the player    |

  # ST-84: AC 4
  Scenario: From up on a bridge, the way goes into the water further on
    Given the map is:
      """
      AWE.
      ~~~~
      D###
      """
    And the player can use Surf
    And the player has selected the Pokémon Center
    When the player presses G
    Then the last thing the player hears is "3 a la derecha, surfea abajo, 3 a la izquierda, a tierra abajo"
