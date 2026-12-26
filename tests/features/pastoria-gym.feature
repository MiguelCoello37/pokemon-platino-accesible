Feature: Pastoria Gym
  The Pastoria Gym is a pool with orange, green and blue buttons on its floor.
  Stepping on one takes the water down, to the middle or up, and each level opens
  some walkways and shuts others. The player finds the buttons among the places,
  hears what the water does, and is told only ways it leaves open.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # The tiles are the real gym's: orange buttons at 3,34 9,14 19,22 and 23,31, green ones at 10,30 17,9 19,13 and
  # 19,24, blue ones at 3,6 and 9,24. The Leader is at 13,4.

  # ST-78: AC 1
  @pending
  Scenario Outline: The buttons are places of the gym
    Given the player is in the Pastoria Gym with the water at the middle, at 3,33
    And the player has chosen the category "<category>"
    And the player has selected the button at <button>
    When the player presses K
    Then the last thing the player hears is "<heard>"

    Examples:
      | category | button | heard                                       |
      | Lugares  | 3,34   | Botón naranja 1, 1 abajo                    |
      | Lugares  | 10,30  | Botón verde 1, 7 a la derecha, 3 arriba     |
      | Lugares  | 3,6    | Botón azul 1, 27 arriba                     |
      | Todos    | 3,34   | Botón naranja 1, 1 abajo                    |

  # ST-78: AC 2
  @pending
  Scenario Outline: The buttons of one colour are numbered
    Given the player is in the Pastoria Gym with the water at the middle, at 19,23
    And the player has selected the button at <button>
    When the player presses K
    Then the last thing the player hears is "<heard>"

    Examples:
      | button | heard                                        |
      | 3,34   | Botón naranja 1, 16 a la izquierda, 11 abajo |
      | 9,14   | Botón naranja 2, 10 a la izquierda, 9 arriba |
      | 19,22  | Botón naranja 3, 1 arriba                    |
      | 23,31  | Botón naranja 4, 4 a la derecha, 8 abajo     |
      | 19,13  | Botón verde 3, 10 arriba                     |
      | 19,24  | Botón verde 4, 1 abajo                       |

  # ST-78: AC 2
  @pending
  Scenario: A button keeps its number when the water moves
    Given the player is in the Pastoria Gym with the water at the middle, at 3,33
    And the player has selected the button at 17,9
    When the player steps down onto the button at 3,34
    And the water stops
    And the player presses K
    Then the last thing the player hears is "Botón verde 2, 14 a la derecha, 25 arriba"

  # ST-78: AC 3
  @pending
  Scenario Outline: A button that moves the water says its colour and the level
    Given the player is in the Pastoria Gym with the water <before>, 1 step from the button at <button>
    When the player steps onto the button
    And the water stops
    Then the last thing the player hears is "<heard>"

    Examples:
      | before        | button | heard                     |
      | at the middle | 3,34   | Botón naranja, agua baja  |
      | up            | 3,34   | Botón naranja, agua baja  |
      | down          | 17,9   | Botón verde, agua media   |
      | up            | 19,13  | Botón verde, agua media   |
      | at the middle | 9,24   | Botón azul, agua alta     |
      | down          | 3,6    | Botón azul, agua alta     |

  # ST-78: AC 3
  @pending
  Scenario: After a walk to a button, the end of the walk is heard first
    Given the player is in the Pastoria Gym with the water at the middle, at 3,33
    And the player has selected the button at 3,34
    When the player presses Shift+G
    And the walk ends
    And the water stops
    Then the player has heard, in this order, "Has llegado" and "Botón naranja, agua baja"

  # ST-78: AC 4
  @pending
  Scenario: A button already pressed says nothing
    Given the player is in the Pastoria Gym with the water at the middle, at 3,33
    When the player steps down onto the button at 3,34
    And the water stops
    And the player steps up off the button and down onto it again
    Then the player has heard "Botón naranja, agua baja" 1 time

  # ST-78: AC 5
  @pending
  Scenario Outline: The way is one the water leaves open
    Given the player is in the Pastoria Gym with the water <water>, at <player>
    And the player has selected the button at <button>
    When the player presses G
    Then the last thing the player hears is "<heard>"

    Examples:
      | water         | player | button | heard                                                                                     |
      | at the middle | 13,40  | 3,34   | 14 arriba, 10 a la izquierda, 8 abajo                                                     |
      | at the middle | 13,40  | 17,9   | No hay camino                                                                             |
      | down          | 3,34   | 17,9   | 6 a la derecha, 6 arriba, 7 a la derecha, 4 arriba, 3 a la izquierda, 15 arriba, 4 a la derecha |
      | down          | 3,34   | 9,24   | No hay camino                                                                             |
      | up            | 9,24   | 19,13  | 3 a la izquierda, 10 abajo, 14 a la derecha, 21 arriba, 1 a la izquierda                  |
      | up            | 9,24   | 3,6    | No hay camino                                                                             |

  # ST-78: AC 5
  @pending
  Scenario: The water can leave no way to the Leader
    Given the player is in the Pastoria Gym with the water at the middle, at 13,40
    And the player has selected the Leader
    When the player presses G
    Then the last thing the player hears is "No hay camino"

  # ST-78: AC 5
  @pending
  Scenario: The way changes with the water
    Given the player is in the Pastoria Gym with the water at the middle, at 3,33
    And the player has selected the button at 17,9
    When the player presses G
    Then the last thing the player hears is "No hay camino"
    When the player steps down onto the button at 3,34
    And the water stops
    And the player presses G
    Then the last thing the player hears is "6 a la derecha, 6 arriba, 7 a la derecha, 4 arriba, 3 a la izquierda, 15 arriba, 4 a la derecha"

  # Going left first is as short, but it steps on the orange button at 19,22.

  # ST-78: AC 6
  @pending
  Scenario: The way doesn't step on another button that would move the water
    Given the player is in the Pastoria Gym with the water at the middle, at 23,22
    And the player has selected the button at 19,24
    When the player presses G
    Then the last thing the player hears is "2 abajo, 4 a la izquierda"

  # ST-78: AC 7
  @pending
  Scenario: Shift+G walks onto a button
    Given the player is in the Pastoria Gym with the water at the middle, at 23,22
    And the player has selected the button at 19,24
    When the player presses Shift+G
    And the walk ends
    Then the player has heard, in this order, "Caminando hasta Botón verde 4" and "Has llegado"
    And the character is at 19,24

  # ST-79: AC 1, 2
  @pending
  Scenario Outline: A hint names the button to step on
    Given the player is in the Pastoria Gym with the water <water>, at <player>
    When the player presses V
    Then the last thing the player hears is "<heard>"

    Examples:
      | water         | player | heard                  |
      | at the middle | 13,40  | Pista: Botón naranja 1 |
      | down          | 3,34   | Pista: Botón verde 2   |
      | at the middle | 17,9   | Pista: Botón azul 2    |
      | up            | 9,24   | Pista: Botón verde 3   |
      | at the middle | 19,13  | Pista: Botón naranja 4 |
      | down          | 19,22  | Pista: Botón verde 4   |
      | down          | 23,31  | Pista: Botón azul 1    |

  # ST-79: AC 2
  @pending
  Scenario: Following every hint from coming in opens the way
    Given the player is in the Pastoria Gym with the water at the middle, at 13,40
    When the player follows each hint until the way to the Leader is open
    Then the player has stepped on 6 buttons
    And the last thing the player hears is "El camino al líder está abierto"

  # ST-79: AC 3
  @pending
  Scenario: The next hint is heard only when asked
    Given the player is in the Pastoria Gym with the water at the middle, at 3,33
    And the player has pressed V
    When the player steps down onto the button at 3,34
    And the water stops
    Then the player has heard "Pista: Botón naranja 1" 1 time
    And the last thing the player hears is "Botón naranja, agua baja"
    When the player presses V
    Then the last thing the player hears is "Pista: Botón verde 2"

  # ST-79: AC 4
  @pending
  Scenario: With the Leader in reach there is no hint
    Given the player is in the Pastoria Gym with the water up, at 3,6
    When the player presses V
    Then the last thing the player hears is "El camino al líder está abierto"

  # ST-79: AC 5
  @pending
  Scenario: No hint while the water is moving
    Given the player is in the Pastoria Gym with the water at the middle, at 3,33
    And the player has pressed V
    When the player steps down onto the button at 3,34
    And the player presses V
    Then the player has heard "Pista: Botón naranja 1" 1 time
    And the last thing the player hears is "Ahora no"

  # ST-79: AC 6
  @pending
  Scenario: A hint leaves the selection as it was
    Given the player is in the Pastoria Gym with the water at the middle, at 3,33
    And the player has selected the button at 10,30
    When the player presses the keys V, K one after another
    Then the player has heard "Pista: Botón naranja 1" 1 time
    And the last thing the player hears is "Botón verde 1, 7 a la derecha, 3 arriba"
