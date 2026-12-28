@pending
Feature: Canalave Gym
  The Canalave Gym has four floors joined by lifts. Stepping on one takes the
  player to its other end, up, down or across a gap. Shift+G rides those that lead
  to what is selected, saying which way each one goes, and G says that same way.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # The tiles are the real gym's, and the lifts start where they are on coming in from the city. The exit is at 16,27 on
  # floor 1. The trainers are at 22,16, 9,17 and 27,25 on floor 1, 14,3 and 27,5 on floor 2, and 24,3 and 8,3 on floor 3.
  # The Leader is at 16,3 on floor 4. The nearest lift to 10,13 on floor 1 is at 11,13, and goes up to floor 2.

  # ST-91: AC 1, 2
  Scenario: Shift+G rides a lift to a trainer on another floor
    Given the player is in the Canalave Gym, at 10,13 on floor 1
    And the player has selected the trainer at 14,3 on floor 2
    When the player presses Shift+G
    And the walk ends
    Then the character stands next to 14,3 on floor 2, facing it
    And the player has heard "Ascensor sube" 1 time
    And the last thing the player hears is "Has llegado"

  # ST-91: AC 1, 2
  Scenario: Shift+G rides every lift up to the Leader
    Given the player is in the Canalave Gym, at 16,26 on floor 1
    And the player has selected the Leader
    When the player presses Shift+G
    And the walk ends
    Then the character stands next to 16,3 on floor 4, facing it
    And the player has heard these rides, in this order:
      | ride                         |
      | Ascensor sube                |
      | Ascensor baja                |
      | Ascensor sube                |
      | Plataforma a la izquierda    |
      | Ascensor sube                |
      | Plataforma arriba            |
      | Plataforma a la derecha      |
      | Plataforma a la derecha      |
      | Plataforma abajo             |
      | Plataforma arriba            |
      | Ascensor baja                |
      | Ascensor baja                |
      | Ascensor sube                |
    And the last thing the player hears is "Has llegado"

  # ST-91: AC 1, 5
  Scenario: Shift+G leaves the gym from another floor
    Given the player is in the Canalave Gym, at 10,13 on floor 1
    And the player has walked with Shift+G to the trainer at 14,3 on floor 2
    And the player has selected the exit
    When the player presses Shift+G
    And the walk ends
    Then the character has left the gym
    And the player has heard "Ascensor baja" 1 time

  # ST-91: AC 3, 6
  Scenario Outline: G says the way with its rides
    Given the player is in the Canalave Gym, at <player> on floor 1
    And the player has selected the trainer at <trainer> on floor <floor>
    When the player presses G
    Then the last thing the player hears is "<heard>"

    Examples:
      | player | trainer | floor | heard                                                                                                                                                                                                                                                                                                                                                              |
      | 10,13  | 14,3    | 2     | 1 a la derecha, ascensor sube, 10 arriba, 3 a la derecha                                                                                                                                                                                                                                                                                                           |
      | 10,13  | 27,25   | 1     | 3 abajo, 11 a la derecha, 3 arriba, 3 a la derecha, ascensor sube, 5 a la derecha, 9 abajo, ascensor baja, 3 abajo, 2 a la izquierda                                                                                                                                                                                                                                |
      | 10,13  | 8,3     | 3     | 3 abajo, 11 a la derecha, 3 arriba, 3 a la derecha, ascensor sube, 5 a la derecha, 9 abajo, ascensor baja, 4 abajo, 8 a la izquierda, 4 arriba, ascensor sube, 3 a la izquierda, plataforma a la izquierda, 3 a la izquierda, 1 arriba, 6 a la izquierda, 5 abajo, 3 a la derecha, ascensor sube, 3 a la izquierda, 4 arriba, plataforma arriba, 2 arriba, 3 a la derecha, 14 arriba, 3 a la derecha |

  # ST-91: AC 5
  Scenario: The way rides a lift from where the player left it
    Given the player is in the Canalave Gym, at 10,13 on floor 1
    And the player has walked with Shift+G to the trainer at 14,3 on floor 2
    And the player has selected the exit
    When the player presses G
    Then the last thing the player hears is "2 a la izquierda, 10 abajo, ascensor baja, 3 a la izquierda, 14 abajo, 8 a la derecha"

  # ST-91: AC 4
  Scenario: The way goes round the walls of the floor
    Given the player is in the Canalave Gym, at 16,13 on floor 1
    And the player has selected the trainer at 22,16 on floor 1
    When the player presses G
    Then the last thing the player hears is "3 abajo, 6 a la derecha"

  # The Leader is over 16,3, in the middle of this way.

  # ST-91: AC 4
  Scenario: Someone on another floor isn't in the way
    Given the player has ridden the lift at 11,13 of the Canalave Gym, and is at 18,3 on floor 2
    And the player has selected the trainer at 14,3 on floor 2
    When the player presses G
    Then the last thing the player hears is "4 a la izquierda"

  # ST-91: AC 7
  Scenario: Under the Leader isn't having arrived
    Given the player has ridden the lift at 11,13 of the Canalave Gym, and is at 16,4 on floor 2
    And the player has selected the Leader
    When the player presses Shift+G
    And the walk ends
    Then the character stands next to 16,3 on floor 4, facing it

  # ST-91: AC 8
  Scenario: After a trainer stops the walk, Shift+G goes on
    Given the player is in the Canalave Gym, at 10,13 on floor 1
    And the player has selected the trainer at 14,3 on floor 2
    And the player has pressed Shift+G
    And a trainer has stopped the character once off the lift, and the battle is over
    When the player presses Shift+G
    And the walk ends
    Then the character stands next to 14,3 on floor 2, facing it
    And the player has heard "Ascensor sube" 1 time

  # ST-91: AC 9
  Scenario: A direction during a ride stops the walk
    Given the player is in the Canalave Gym, at 10,13 on floor 1
    And the player has selected the trainer at 14,3 on floor 2
    And the player has pressed Shift+G
    When the player presses a direction while the lift goes up
    And the lift stops
    Then the character is at 11,13 on floor 2
    And the last thing the player hears is "Parado"
