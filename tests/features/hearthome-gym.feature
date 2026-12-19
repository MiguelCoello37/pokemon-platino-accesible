Feature: Hearthome Gym
  The trainer rooms of the Hearthome Gym are dark. Each has one blue tile with a
  mark on it, and red doors with marks of their own; only the door with the
  tile's mark leads on. The player finds the tile and the doors among the places
  of the room.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-71: AC 1
  @pending
  Scenario Outline: The blue tile is a place of the room
    Given the player is in the <room> of the Hearthome Gym, with the blue tile 2 steps left and 3 steps up as the nearest place
    When the player presses L
    Then the last thing the player hears is "Baldosa azul, 2 a la izquierda, 3 arriba"

    Examples:
      | room                |
      | first trainer room  |
      | second trainer room |

  # ST-71: AC 1
  @pending
  Scenario: The blue tile is where the game has put it this time
    Given the player is in the first trainer room of the Hearthome Gym, with the blue tile 2 steps left and 3 steps up as the nearest place
    And the player has pressed L
    When the player leaves the room and comes back, and the game puts the blue tile 4 steps right of the player
    And the player presses L
    Then the last thing the player hears is "Baldosa azul, 4 a la derecha"

  # ST-71: AC 2
  @pending
  Scenario Outline: Stepping on the blue tile says its mark
    Given the player is in the <room> of the Hearthome Gym, 1 step below the blue tile, whose mark is the <mark>
    When the player steps up onto the blue tile
    Then the last thing the player hears is "<heard>"

    Examples:
      | room                | mark     | heard                     |
      | first trainer room  | circle   | Baldosa azul: círculo     |
      | first trainer room  | square   | Baldosa azul: cuadrado    |
      | first trainer room  | triangle | Baldosa azul: triángulo   |
      | second trainer room | sun      | Baldosa azul: sol         |
      | second trainer room | ring     | Baldosa azul: aro         |
      | second trainer room | moon     | Baldosa azul: luna        |
      | second trainer room | star     | Baldosa azul: estrella    |
      | second trainer room | heart    | Baldosa azul: corazón     |

  # ST-71: AC 3
  @pending
  Scenario Outline: On the blue tile, the keys say its mark
    Given the player is in the first trainer room of the Hearthome Gym, standing on the blue tile, whose mark is the triangle
    When the player presses <key>
    Then the last thing the player hears is "Baldosa azul, triángulo, aquí"

    Examples:
      | key |
      | J   |
      | K   |
      | L   |

  # ST-71: AC 4
  @pending
  Scenario Outline: Each red door is named by its mark
    Given the player is in the <room> of the Hearthome Gym, with the red door of the <mark> 3 steps up as the nearest place
    When the player presses L
    Then the last thing the player hears is "<heard>"

    Examples:
      | room                | mark     | heard                      |
      | first trainer room  | circle   | Puerta círculo, 3 arriba   |
      | first trainer room  | square   | Puerta cuadrado, 3 arriba  |
      | first trainer room  | triangle | Puerta triángulo, 3 arriba |
      | second trainer room | sun      | Puerta sol, 3 arriba       |
      | second trainer room | ring     | Puerta aro, 3 arriba       |
      | second trainer room | moon     | Puerta luna, 3 arriba      |
      | second trainer room | star     | Puerta estrella, 3 arriba  |
      | second trainer room | heart    | Puerta corazón, 3 arriba   |

  # ST-71: AC 4
  @pending
  Scenario Outline: The door that leads on sounds like the others
    Given the player is in the first trainer room of the Hearthome Gym, where the door that leads on is the one of the <correct>
    When the player goes through all the places with L
    Then the player has heard a place whose name starts with "Puerta círculo"
    And the player has heard a place whose name starts with "Puerta cuadrado"
    And the player has heard a place whose name starts with "Puerta triángulo"

    Examples:
      | correct  |
      | circle   |
      | square   |
      | triangle |

  # ST-71: AC 5
  @pending
  Scenario: G says the way to the blue tile
    Given the player is in the first trainer room of the Hearthome Gym, with the blue tile 2 steps left and 3 steps up and nothing in between
    And the player has selected the blue tile
    When the player presses G
    Then the last thing the player hears is "2 a la izquierda, 3 arriba"

  # ST-71: AC 5
  @pending
  Scenario: Shift+G walks to a red door
    Given the player is in the first trainer room of the Hearthome Gym, with the red door of the square 3 steps up and nothing in between
    And the player has selected the red door of the square
    When the player presses Shift+G
    And the walk ends
    Then the player has heard, in this order, "Caminando hasta Puerta cuadrado" and "Has llegado"
    And the character has gone 3 up
