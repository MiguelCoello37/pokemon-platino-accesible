Feature: Iron Island's cave
  Three rooms of Iron Island's cave have a lift each, the only way between their
  high part and their low one. Stepping on the middle of it takes the player to the
  other part. Shift+G rides it when it leads to what is selected, saying which way it
  goes, and G says that same way.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # The tiles are the real rooms'. In B3F the lift is ridden from 9,11; the exit, at 2,5, is in the high part, and the
  # stairs, at 14,15, in the low one. In B1F's right room it is ridden from 11,23, and the stairs at 6,26 are in the low
  # part. In B2F's left room, from 19,44, and the stairs at 14,48 are in the low part.

  # ST-92: AC 1, 2
  @pending
  Scenario: Shift+G rides the cave's lift up
    Given the player is in the low part of Iron Island's B3F, at 10,11
    And the player has selected the door at 2,5
    When the player presses Shift+G
    And the walk ends
    Then the character has gone through the door at 2,5
    And the player has heard "Ascensor sube" 1 time
    And the last thing the player hears is "Has llegado"

  # ST-92: AC 1, 2
  @pending
  Scenario: Shift+G rides the cave's lift down
    Given the player is in the high part of Iron Island's B3F, at 9,10
    And the player has selected the door at 14,15
    When the player presses Shift+G
    And the walk ends
    Then the character has gone through the door at 14,15
    And the player has heard "Ascensor baja" 1 time
    And the last thing the player hears is "Has llegado"

  # ST-92: AC 3
  @pending
  Scenario Outline: G says the way with the ride of the cave's lift
    Given the player is in the <part> part of Iron Island's <room>, at <player>
    And the player has selected the door at <door>
    When the player presses G
    Then the last thing the player hears is "<heard>"

    Examples:
      | room             | part | player | door  | heard                                                       |
      | B3F              | low  | 10,11  | 2,5   | 1 a la izquierda, ascensor sube, 6 arriba, 7 a la izquierda |
      | B3F              | high | 9,10   | 14,15 | 1 abajo, ascensor baja, 4 abajo, 5 a la derecha             |
      | B1F's right room | high | 11,22  | 6,26  | 1 abajo, ascensor baja, 3 abajo, 5 a la izquierda           |
      | B2F's left room  | high | 19,43  | 14,48 | 1 abajo, ascensor baja, 4 abajo, 5 a la izquierda           |

  # The lift is ridden on being stepped on: the character steps off and on again.

  # ST-92: AC 4
  @pending
  Scenario: Shift+G rides the cave's lift back
    Given the player has ridden the lift of Iron Island's B3F up, and is still on it, at 9,11
    And the player has selected the door at 14,15
    When the player presses Shift+G
    And the walk ends
    Then the character has gone through the door at 14,15
    And the player has heard "Ascensor baja" 1 time

  # ST-92: AC 5
  @pending
  Scenario: A direction during the ride of the cave's lift stops the walk
    Given the player is in the low part of Iron Island's B3F, at 10,11
    And the player has selected the door at 2,5
    And the player has pressed Shift+G
    When the player presses a direction while the cave's lift goes up
    And the cave's lift stops
    Then the character is at 9,11 in the high part
    And the last thing the player hears is "Parado"
