Feature: Snowpoint Gym
  The floor of the Snowpoint Gym is ice. A push sends the character sliding until
  a wall, a person, a snowball or a floor that isn't ice stops them; going down a
  slope gives the speed that climbs others and breaks snowballs. G says the way
  with its slides, Shift+G slides it, the snowballs are obstacles, and V says the
  next move towards the Leader.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # The people, the exit and the snowballs are on the real gym's tiles; the floor of the tests is made up. And "as it is on coming in" has its 19 snowballs standing. The exit is at 11,28 and the
  # Leader at 11,3. The trainers are at 17,3, 21,9, 3,6, 18,15, 5,16 and 2,13. The ways are those the real game slides
  # (docs/implementation/snowpoint-gym.md).

  # ST-97: AC 1, 2, 3
  @pending
  Scenario Outline: G says the way with its slides
    Given the player is in the Snowpoint Gym as it is on coming in, at <player>
    And the player has selected the <goal>
    When the player presses G
    Then the last thing the player hears is "<heard>"

    Examples:
      | player | goal             | heard                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
      | 11,25  | trainer at 18,15 | desliza arriba, 1 arriba, desliza a la derecha, desliza arriba, 1 arriba                                                                                                                                                                                                                                                                                                                                                                                                       |
      | 11,25  | trainer at 21,9  | 1 a la derecha, desliza a la derecha 2 veces, desliza arriba, 1 arriba                                                                                                                                                                                                                                                                                                                                                                                                         |
      | 11,25  | trainer at 2,13  | desliza arriba, 1 arriba, desliza a la izquierda, 1 a la izquierda, desliza arriba, 1 arriba                                                                                                                                                                                                                                                                                                                                                                                   |
      | 18,16  | exit             | desliza abajo, desliza a la izquierda, 1 abajo, desliza abajo, 3 abajo                                                                                                                                                                                                                                                                                                                                                                                                         |
      | 11,25  | Leader           | 1 a la derecha, desliza arriba, desliza a la izquierda, desliza arriba, 1 a la derecha, desliza abajo, desliza a la derecha, desliza a la izquierda, desliza abajo, desliza a la derecha 2 veces, desliza abajo, desliza a la izquierda 2 veces, desliza abajo, 1 a la izquierda, desliza a la izquierda, desliza abajo, 3 a la izquierda, desliza arriba, desliza a la derecha, desliza a la izquierda, desliza abajo, desliza a la derecha, desliza arriba 6 veces, 2 arriba |

  # ST-97: AC 4
  @pending
  Scenario: The way counts on the snowballs already broken
    Given the player is in the Snowpoint Gym, at 11,10, with the snowball at 11,8 broken
    And the player has selected the Leader
    When the player presses G
    Then the last thing the player hears is "desliza arriba 2 veces, 2 arriba"

  # ST-97: AC 5
  @pending
  Scenario: Shift+G slides to a trainer
    Given the player is in the Snowpoint Gym as it is on coming in, at 11,25
    And the player has selected the trainer at 3,6
    When the player presses Shift+G
    And the walk ends
    Then the character is at 4,6, facing 3,6
    And the last thing the player hears is "Has llegado"

  # ST-97: AC 4, 5
  @pending
  Scenario: Shift+G breaks the snowballs of its way
    Given the player is in the Snowpoint Gym as it is on coming in, at 11,25
    And the player has selected the trainer at 17,3
    When the player presses Shift+G
    And the walk ends
    Then the character is at 17,4, facing 17,3
    And the snowballs at 17,17, 17,18, 17,19 and 17,20 are broken
    And the last thing the player hears is "Has llegado"

  # ST-97: AC 5
  @pending
  Scenario: Shift+G leaves the gym over the ice
    Given the player is in the Snowpoint Gym as it is on coming in, at 11,4
    And the player has selected the exit
    When the player presses Shift+G
    And the walk ends
    Then the character has left the gym

  # ST-97: AC 6
  @pending
  Scenario: After a trainer stops the walk on the ice, Shift+G goes on
    Given the player is in the Snowpoint Gym as it is on coming in, at 11,25
    And the player has selected the Leader
    And the player has pressed Shift+G
    And the trainer at 3,6 has stopped the character at 4,6, and the battle is over
    When the player presses Shift+G
    And the walk ends
    Then the character is at 11,4, facing 11,3
    And the last thing the player hears is "Has llegado"

  # ST-97: AC 7
  @pending
  Scenario: A direction during a slide stops the walk
    Given the player is in the Snowpoint Gym as it is on coming in, at 11,25
    And the player has selected the trainer at 17,3
    And the player has pressed Shift+G
    When the player presses a direction while the character slides up
    And the slide ends
    Then the character is at 17,6
    And the last thing the player hears is "Parado"

  # ST-97: AC 8
  @pending
  Scenario Outline: No way is said while sliding
    Given the player is in the Snowpoint Gym as it is on coming in, at 17,25
    And the player has selected the trainer at 17,3
    And the player has pushed up, and the character is sliding
    When the player presses <key>
    Then the last thing the player hears is "Ahora no"

    Examples:
      | key     |
      | G       |
      | Shift+G |

  # ST-97: AC 8
  @pending
  Scenario: G during a slide of Shift+G doesn't stop the walk
    Given the player is in the Snowpoint Gym as it is on coming in, at 11,25
    And the player has selected the trainer at 17,3
    And the player has pressed Shift+G
    When the player presses G while the character slides up
    And the walk ends
    Then the player has heard, in this order, "Ahora no" and "Has llegado"
    And the character is at 17,4, facing 17,3

  # ST-98: AC 1
  @pending
  Scenario Outline: The snowballs are obstacles of the gym
    Given the player is in the Snowpoint Gym as it is on coming in, at 11,25
    And the player has chosen the category "<category>"
    And the player has selected the snowball at <snowball>
    When the player presses K
    Then the last thing the player hears is "<heard>"

    Examples:
      | category   | snowball | heard                                       |
      | Obstáculos | 10,21    | Bola de nieve 5, 1 a la izquierda, 4 arriba |
      | Obstáculos | 20,23    | Bola de nieve 19, 9 a la derecha, 2 arriba  |
      | Todos      | 10,21    | Bola de nieve 5, 1 a la izquierda, 4 arriba |

  # ST-98: AC 1
  @pending
  Scenario: The snowballs are counted
    Given the player is in the Snowpoint Gym as it is on coming in, at 11,25
    And the player has chosen the category "Obstáculos"
    When the player presses Shift+K
    Then the last thing the player hears is "Obstáculos, 19"

  # ST-98: AC 2
  @pending
  Scenario Outline: Broken snowballs are heard when the slide ends
    Given the player is in the Snowpoint Gym as it is on coming in, at <player>
    When the player pushes up
    And the slide ends
    Then the last thing the player hears is "<heard>"

    Examples:
      | player | heard                  |
      | 10,25  | Bola de nieve rota     |
      | 12,25  | 3 bolas de nieve rotas |
      | 17,25  | 4 bolas de nieve rotas |

  # ST-98: AC 2
  @pending
  Scenario: Snowballs broken by Shift+G are heard too
    Given the player is in the Snowpoint Gym as it is on coming in, at 11,25
    And the player has selected the trainer at 17,3
    When the player presses Shift+G
    And the walk ends
    Then the player has heard, in this order, "4 bolas de nieve rotas" and "Has llegado"

  # ST-98: AC 3
  @pending
  Scenario: Broken snowballs are no longer heard
    Given the player is in the Snowpoint Gym as it is on coming in, at 12,25
    And the player has chosen the category "Obstáculos"
    And the player has pushed up, and the slide has ended
    When the player presses Shift+K
    Then the last thing the player hears is "Obstáculos, 16"

  # ST-98: AC 4
  @pending
  Scenario: Shift+G ends next to a snowball without breaking it
    Given the player is in the Snowpoint Gym as it is on coming in, at 11,25
    And the player has selected the snowball at 12,18
    When the player presses Shift+G
    And the walk ends
    Then the character is at 11,18, facing 12,18
    And the snowball at 12,18 is standing
    And the last thing the player hears is "Has llegado"

  # ST-98: AC 4
  @pending
  Scenario Outline: A snowball the ice lets nobody stop next to has no way
    Given the player is in the Snowpoint Gym as it is on coming in, at 11,25
    And the player has selected the snowball at <snowball>
    When the player presses G
    Then the last thing the player hears is "No hay camino"

    Examples:
      | snowball |
      | 17,19    |
      | 20,23    |

  # ST-99: AC 1, 2
  @pending
  Scenario Outline: A hint says the next move to the Leader
    Given the player is in the Snowpoint Gym as it is on coming in, at <player>
    When the player presses V
    Then the last thing the player hears is "<heard>"

    Examples:
      | player | heard                 |
      | 11,25  | Pista: 1 a la derecha |
      | 12,25  | Pista: desliza arriba |
      | 11,5   | Pista: 1 arriba       |

  # ST-99: AC 2, 4
  @pending
  Scenario: Following every hint from coming in leads to the Leader
    Given the player is in the Snowpoint Gym as it is on coming in, at 11,25
    When the player follows each hint until the way to the Leader is open
    Then the character is at 11,4
    And the player has made 33 moves
    And the last thing the player hears is "El camino a la líder está abierto"

  # ST-99: AC 3
  @pending
  Scenario: The next move is heard only when asked
    Given the player is in the Snowpoint Gym as it is on coming in, at 11,25
    And the player has pressed V
    When the player steps right onto 12,25
    Then the player has heard "Pista: 1 a la derecha" 1 time
    And the last thing the player hears is "Pista: 1 a la derecha"
    When the player presses V
    Then the last thing the player hears is "Pista: desliza arriba"

  # ST-99: AC 5
  @pending
  Scenario: No hint while sliding
    Given the player is in the Snowpoint Gym as it is on coming in, at 17,25
    And the player has pushed up, and the character is sliding
    When the player presses V
    Then the last thing the player hears is "Ahora no"

  # ST-99: AC 6
  @pending
  Scenario: A hint on the ice leaves the selection as it was
    Given the player is in the Snowpoint Gym as it is on coming in, at 11,25
    And the player has selected the trainer at 18,15
    When the player presses the keys V, K one after another
    Then the player has heard "Pista: 1 a la derecha" 1 time
    And the last thing the player hears names the trainer at 18,15, "7 a la derecha, 10 arriba"
