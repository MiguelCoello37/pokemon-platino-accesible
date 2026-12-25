Feature: Veilstone Gym
  Punching bags hang from rails in the Veilstone Gym, and stacks of tyres block
  the way. Walking against a bag hits it: it slides along its rail and knocks
  down the tyres it runs into. The player finds both among the obstacles, and
  hears where each bag can go and what a hit did.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-73: AC 1, 2
  Scenario Outline: The bags and the tyres are obstacles of the gym
    Given the player is in the Veilstone Gym as it is on coming in, at 14,26 by the entrance
    And the player has chosen the category "<category>"
    And the player has selected the <obstacle>
    When the player presses K
    Then the last thing the player hears is "<heard>"

    Examples:
      | category   | obstacle              | heard                                                                          |
      | Obstáculos | punching bag at 15,26 | Saco de boxeo 5, 1 a la derecha. Se mueve: derecha 4 hasta neumáticos          |
      | Obstáculos | tyres at 20,26        | Neumáticos 9, 6 a la derecha                                                   |
      | Todos      | punching bag at 15,26 | Saco de boxeo 5, 1 a la derecha. Se mueve: derecha 4 hasta neumáticos          |
      | Todos      | tyres at 20,26        | Neumáticos 9, 6 a la derecha                                                   |

  # ST-73: AC 1
  Scenario: The bags and the tyres are numbered and counted
    Given the player is in the Veilstone Gym as it is on coming in, at 14,26 by the entrance
    And the player has chosen the category "Obstáculos"
    When the player presses Shift+K
    Then the last thing the player hears is "Obstáculos, 20"

  # ST-73: AC 2
  Scenario Outline: A bag says where a hit would send it
    Given the player is in the Veilstone Gym, 1 step left of a punching bag, the only one
    And the bag's rail lets it go <rail>
    And the player has chosen the category "Obstáculos"
    When the player presses L
    Then the last thing the player hears is "Saco de boxeo, 1 a la derecha. <heard>"

    Examples:
      | rail                                              | heard                                          |
      | 4 tiles right, up to a stack of tyres             | Se mueve: derecha 4 hasta neumáticos           |
      | 4 tiles left                                      | Se mueve: izquierda 4                          |
      | 3 tiles down and 5 tiles left                     | Se mueve: izquierda 5, abajo 3                 |
      | 2 tiles up, up to a stack of tyres, and 1 right   | Se mueve: derecha 1, arriba 2 hasta neumáticos |

  # ST-73: AC 3
  Scenario: A bag that no hit would move says so
    Given the player is in the Veilstone Gym, 1 step left of a punching bag, the only one
    And the bag's rail lets it go nowhere
    And the player has chosen the category "Obstáculos"
    When the player presses L
    Then the last thing the player hears is "Saco de boxeo, 1 a la derecha. No se mueve"

  # ST-73: AC 4
  Scenario Outline: A bag that stops says what it travelled
    Given the player is in the Veilstone Gym, 1 step left of a punching bag, the only one
    And the bag's rail lets it go <rail>
    When the player hits the bag by walking right
    And the bag stops
    Then the last thing the player hears is "<heard>"

    Examples:
      | rail                                  | heard                                                 |
      | 4 tiles right                         | Saco de boxeo, 4 a la derecha                         |
      | 4 tiles right, up to a stack of tyres | Saco de boxeo, 4 a la derecha, neumáticos derribados  |

  # ST-73: AC 5
  Scenario: Hitting a bag towards where it can't go
    Given the player is in the Veilstone Gym, 1 step left of a punching bag, the only one
    And the bag's rail lets it go 3 tiles up
    When the player hits the bag by walking right
    Then the last thing the player hears is "No se mueve"

  # ST-73: AC 6
  Scenario: A bag is heard where it stopped
    Given the player is in the Veilstone Gym as it is on coming in, at 14,26 by the entrance
    And the player has chosen the category "Obstáculos"
    And the player has selected the punching bag at 15,26
    When the player hits the bag by walking right
    And the bag stops
    And the player presses K
    Then the last thing the player hears is "Saco de boxeo 5, 5 a la derecha. Se mueve: izquierda 4"

  # ST-73: AC 6
  Scenario: Tyres knocked down are no longer heard
    Given the player is in the Veilstone Gym as it is on coming in, at 14,26 by the entrance
    And the player has chosen the category "Obstáculos"
    And the player has selected the tyres at 20,26
    When the player hits the bag by walking right
    And the bag stops
    And the player presses the keys Shift+K, K one after another
    Then the player has heard "Obstáculos, 19" 1 time
    And the last thing the player hears is "Saco de boxeo 5, 5 a la derecha. Se mueve: izquierda 4"

  # ST-73: AC 7
  Scenario Outline: The way goes round bags and tyres
    Given the player is in the Veilstone Gym, on this floor, where S is a <obstacle>:
      """
      .D.
      .S.
      .@.
      """
    And the player has selected the door
    When the player presses G
    Then the last thing the player hears is "1 a la izquierda, 2 arriba, 1 a la derecha"

    Examples:
      | obstacle       |
      | punching bag   |
      | stack of tyres |

  # ST-73: AC 7
  Scenario Outline: Bags and tyres can close the way
    Given the player is in the Veilstone Gym, on this floor, where S is a <obstacle>:
      """
      #D#
      #S#
      #@#
      """
    And the player has selected the door
    When the player presses G
    Then the last thing the player hears is "No hay camino"

    Examples:
      | obstacle       |
      | punching bag   |
      | stack of tyres |

  # ST-73: AC 8
  Scenario: Shift+G ends next to a bag without hitting it
    Given the player is in the Veilstone Gym, 3 steps left of a punching bag, the only one, with nothing in between
    And the bag's rail lets it go 4 tiles right
    And the player has selected the bag
    When the player presses Shift+G
    And the walk ends
    Then the player has heard, in this order, "Caminando hasta Saco de boxeo" and "Has llegado"
    And the character has gone 2 right
    And the bag is still where it was

  # The gym half cleared: the bags from 3,10, 16,10 and 21,24 stand at 3,14, 9,10 and 21,16, and the tyres at 8,10,
  # 8,14, 12,10, 19,10, 20,11 and 20,26 are gone.

  # ST-74: AC 1
  @pending
  Scenario: A hint names the bag to hit and the way
    Given the player is in the Veilstone Gym as it is on coming in, at 14,26 by the entrance
    When the player presses V
    Then the last thing the player hears is "Pista: Saco de boxeo 5, golpéalo hacia la derecha"

  # ST-74: AC 1, 2
  @pending
  Scenario Outline: A hint is worked out from the gym as it is
    Given the player is in the Veilstone Gym half cleared, at <player>
    And since then <changes>
    When the player presses V
    Then the last thing the player hears is "Pista: <heard>"

    Examples:
      | player | changes                                                                                             | heard                                        |
      | 16,26  | nothing has changed                                                                                 | Saco de boxeo 4, golpéalo hacia arriba       |
      | 8,21   | the bag from 8,20 is at 8,17                                                                        | Saco de boxeo 4, golpéalo hacia la izquierda |
      | 9,17   | the bag from 8,20 is at 3,17                                                                        | Saco de boxeo 4, golpéalo hacia abajo        |
      | 3,16   | the bag from 8,20 is at 3,20 and the tyres at 3,21 are gone                                         | Saco de boxeo 2, golpéalo hacia arriba       |
      | 4,23   | the bag from 8,20 is at 3,20, the bag from 4,22 is at 4,12 and the tyres at 3,21 are gone           | Saco de boxeo 2, golpéalo hacia la derecha   |
      | 3,12   | the bag from 8,20 is at 3,20, the bag from 4,22 is at 7,12 and the tyres at 3,21 and 8,12 are gone  | Saco de boxeo 3, golpéalo hacia la derecha   |

  # ST-74: AC 2
  @pending
  Scenario: Following every hint from coming in opens the way
    Given the player is in the Veilstone Gym as it is on coming in, at 14,26 by the entrance
    When the player follows each hint until the way to the Leader is open
    Then the player has hit a bag 12 times
    And the last thing the player hears is "El camino a la líder está abierto"

  # ST-74: AC 3
  @pending
  Scenario: The next hint is heard only when asked
    Given the player is in the Veilstone Gym half cleared, at 8,21
    And the player has pressed V
    When the player hits the bag by walking up
    And the bag stops
    Then the last thing the player hears is "Saco de boxeo 4, 3 arriba"
    When the player presses V
    Then the last thing the player hears is "Pista: Saco de boxeo 4, golpéalo hacia la izquierda"

  # ST-74: AC 4
  @pending
  Scenario: With the Leader in reach there is no hint
    Given the player is in the Veilstone Gym half cleared, at 7,7
    And since then the bag from 8,20 is at 3,20, the bag from 4,22 is at 7,12, the bag from 8,7 is at 11,7 and the tyres at 3,21, 8,12 and 12,7 are gone
    When the player presses V
    Then the last thing the player hears is "El camino a la líder está abierto"

  # ST-74: AC 5
  @pending
  Scenario: No hint outside the gym
    Given the player is on a map that isn't the Veilstone Gym
    When the player presses V
    Then the last thing the player hears is "Ahora no"

  # ST-74: AC 5
  @pending
  Scenario: No hint while a bag is moving
    Given the player is in the Veilstone Gym half cleared, at 8,21
    When the player hits the bag by walking up
    And the player presses V
    Then the last thing the player hears is "Ahora no"

  # ST-74: AC 6
  @pending
  Scenario: A hint leaves the selection as it was
    Given the player is in the Veilstone Gym as it is on coming in, at 14,26 by the entrance
    And the player has chosen the category "Obstáculos"
    And the player has selected the tyres at 20,26
    When the player presses the keys V, K one after another
    Then the last thing the player hears is "Neumáticos 9, 6 a la derecha"
