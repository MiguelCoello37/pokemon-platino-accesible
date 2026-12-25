Feature: Veilstone Gym
  Punching bags hang from rails in the Veilstone Gym, and stacks of tyres block
  the way. Walking against a bag hits it: it slides along its rail and knocks
  down the tyres it runs into. The player finds both among the obstacles, and
  hears where each bag can go and what a hit did.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-73: AC 1, 2
  @pending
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
  @pending
  Scenario: The bags and the tyres are numbered and counted
    Given the player is in the Veilstone Gym as it is on coming in, at 14,26 by the entrance
    And the player has chosen the category "Obstáculos"
    When the player presses Shift+K
    Then the last thing the player hears is "Obstáculos, 20"

  # ST-73: AC 2
  @pending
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
  @pending
  Scenario: A bag that no hit would move says so
    Given the player is in the Veilstone Gym, 1 step left of a punching bag, the only one
    And the bag's rail lets it go nowhere
    And the player has chosen the category "Obstáculos"
    When the player presses L
    Then the last thing the player hears is "Saco de boxeo, 1 a la derecha. No se mueve"

  # ST-73: AC 4
  @pending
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
  @pending
  Scenario: Hitting a bag towards where it can't go
    Given the player is in the Veilstone Gym, 1 step left of a punching bag, the only one
    And the bag's rail lets it go 3 tiles up
    When the player hits the bag by walking right
    Then the last thing the player hears is "No se mueve"

  # ST-73: AC 6
  @pending
  Scenario: A bag is heard where it stopped
    Given the player is in the Veilstone Gym as it is on coming in, at 14,26 by the entrance
    And the player has chosen the category "Obstáculos"
    And the player has selected the punching bag at 15,26
    When the player hits the bag by walking right
    And the bag stops
    And the player presses K
    Then the last thing the player hears is "Saco de boxeo 5, 5 a la derecha. Se mueve: izquierda 4"

  # ST-73: AC 6
  @pending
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
  @pending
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
  @pending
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
  @pending
  Scenario: Shift+G ends next to a bag without hitting it
    Given the player is in the Veilstone Gym, 3 steps left of a punching bag, the only one, with nothing in between
    And the bag's rail lets it go 4 tiles right
    And the player has selected the bag
    When the player presses Shift+G
    And the walk ends
    Then the player has heard, in this order, "Caminando hasta Saco de boxeo" and "Has llegado"
    And the character has gone 2 right
    And the bag is still where it was
