Feature: Battle
  The player hears the selected option of the actions menu and of the moves menu,
  when the menu appears and each time the selection moves. The texts here are invented: the game's own
  text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player's Pokémon has these moves:
      | slot         | name    | type   | PP left | PP maximum |
      | top left     | Soplido | Viento | 35      | 35         |
      | top right    | Pisotón | Barro  | 12      | 40         |
      | bottom left  |         |        |         |            |
      | bottom right |         |        |         |            |
    And the button to go back says "Volver"

  # ST-20: AC 1, 2
  @pending
  Scenario: The selected move is heard with its type and its PP
    When the moves menu appears with "top right" selected
    Then the last thing the player hears is "Pisotón, Barro, 12 de 40 PP"
    And the player hasn't heard "Soplido, Viento, 35 de 35 PP"

  # ST-20: AC 1
  @pending
  Scenario: The moves menu interrupts what is being spoken
    Given the player is still hearing the page "Hoy hace sol"
    When the moves menu appears with "top left" selected
    Then "Soplido, Viento, 35 de 35 PP" interrupts "Hoy hace sol"

  # ST-20: AC 1
  @pending
  Scenario: A move is heard once while nothing moves
    Given the moves menu appears with "top left" selected
    When time passes and the player presses nothing
    Then the player has heard "Soplido, Viento, 35 de 35 PP" 1 time

  # ST-20: AC 1, 2
  @pending
  Scenario: The move is heard again in the next turn, with the PP it has left
    Given the moves menu appears with "top left" selected
    And the player has heard "Soplido, Viento, 35 de 35 PP" 1 time
    And the player chooses the move and the moves menu closes
    When the moves menu appears with "top left" selected and 34 PP left
    Then the last thing the player hears is "Soplido, Viento, 34 de 35 PP"

  # ST-20: AC 2
  @pending
  Scenario: A move with no PP left
    When the moves menu appears with "top left" selected and 0 PP left
    Then the last thing the player hears is "Soplido, Viento, 0 de 35 PP"

  # ST-20: AC 3, 4
  @pending
  Scenario Outline: Moving around the moves menu says the new option at once
    Given the moves menu appears with "<from>" selected
    And the player is still hearing "<before>"
    When the player presses <key> and "<to>" is selected in the moves menu
    Then "<after>" interrupts "<before>"

    Examples:
      | from      | before                       | key   | to           | after                        |
      | top left  | Soplido, Viento, 35 de 35 PP | right | top right    | Pisotón, Barro, 12 de 40 PP  |
      | top right | Pisotón, Barro, 12 de 40 PP  | left  | top left     | Soplido, Viento, 35 de 35 PP |
      | top left  | Soplido, Viento, 35 de 35 PP | down  | bottom left  | Vacío                        |
      | top right | Pisotón, Barro, 12 de 40 PP  | down  | bottom right | Vacío                        |

    Examples: from one empty slot to the other, and to the button to go back
      | from        | before | key   | to           | after  |
      | bottom left | Vacío  | right | bottom right | Vacío  |
      | bottom left | Vacío  | down  | go back      | Volver |

  # ST-20: AC 5
  @pending
  Scenario Outline: A press at the edge of the moves menu says nothing
    Given the moves menu appears with "top left" selected
    And the player is still hearing "Soplido, Viento, 35 de 35 PP"
    When the player presses <key> and the selection doesn't move in the moves menu
    Then the player has heard "Soplido, Viento, 35 de 35 PP" 1 time
    And nothing interrupted "Soplido, Viento, 35 de 35 PP"

    Examples:
      | key  |
      | up   |
      | left |

  # ST-20: AC 6
  @pending
  Scenario Outline: Leaving the moves menu stops the option being spoken
    Given the moves menu appears with "top left" selected
    And the player is still hearing "Soplido, Viento, 35 de 35 PP"
    When the player presses <button> and the moves menu closes
    Then "Soplido, Viento, 35 de 35 PP" stops being spoken
    And the last thing the player hears is "Soplido, Viento, 35 de 35 PP"

    Examples:
      | button |
      | A      |
      | B      |

  # ST-20: AC 7
  @pending
  Scenario: T says the text box, not the move
    Given the player has heard the page "Hoy hace sol" start
    And the moves menu appears with "top left" selected and the page still on screen
    And the player has heard "Soplido, Viento, 35 de 35 PP" 1 time
    When the player presses T
    Then the player has heard "Hoy hace sol" 2 times
    And the player has heard "Soplido, Viento, 35 de 35 PP" 1 time

  # ST-20: AC 8
  @pending
  Scenario: A move is heard once the game shows it selected
    Given the moves menu appears with nothing selected
    And the player hasn't heard "Soplido, Viento, 35 de 35 PP"
    When the player presses a button and the game shows "top left" selected
    Then the player has heard "Soplido, Viento, 35 de 35 PP" 1 time

  Rule: The actions menu

    Background:
      Given the actions menu has these options:
        | place        | word    |
        | top          | Pelea   |
        | bottom left  | Mochila |
        | bottom       | Escape  |
        | bottom right | Equipo  |

    # ST-21: AC 1, 2
    @pending
    Scenario: The selected action waits for what is being spoken
      Given the player is still hearing the page "Hoy hace sol"
      When the actions menu appears with "top" selected
      Then nothing interrupted "Hoy hace sol"
      And the player hears "Pelea" once "Hoy hace sol" ends

    # ST-21: AC 1
    @pending
    Scenario: The selected action is heard at once in silence, and only once
      Given nothing is being spoken
      And the actions menu appears with "bottom left" selected
      When time passes and the player presses nothing
      Then the player has heard "Mochila" 1 time

    # ST-21: AC 1
    @pending
    Scenario: The action is heard again when the actions menu appears again
      Given the actions menu appears with "top" selected
      And the player has heard "Pelea" 1 time
      And the player chooses the option and the actions menu closes
      When the actions menu appears with "top" selected
      Then the player has heard "Pelea" 2 times

    # ST-21: AC 2
    @pending
    Scenario Outline: An action is heard with the word the menu shows
      Given the actions menu shows "<word>" in "<place>"
      When the actions menu appears with "<place>" selected
      Then the last thing the player hears is "<word>"

      Examples: the second Pokémon in a double battle
        | place  | word  |
        | bottom | Atrás |

      Examples: the Safari Zone
        | place        | word   |
        | top          | Bola   |
        | bottom left  | Comida |
        | bottom right | Tierra |

    # ST-21: AC 3
    @pending
    Scenario Outline: Moving around the actions menu says the new option at once
      Given the actions menu appears with "<from>" selected
      And the player is still hearing "<before>"
      When the player presses <key> and "<to>" is selected in the actions menu
      Then "<after>" interrupts "<before>"

      Examples:
        | from         | before  | key   | to           | after   |
        | top          | Pelea   | left  | bottom left  | Mochila |
        | top          | Pelea   | right | bottom right | Equipo  |
        | bottom left  | Mochila | right | bottom       | Escape  |
        | bottom right | Equipo  | up    | top          | Pelea   |

    # ST-21: AC 3
    @pending
    Scenario: Moving before the first action is heard says only the new one
      Given the player is still hearing the page "Hoy hace sol"
      And the actions menu appears with "top" selected
      When the player presses left and "bottom left" is selected in the actions menu
      Then "Mochila" interrupts "Hoy hace sol"
      And the player hasn't heard "Pelea"

    # ST-21: AC 4
    @pending
    Scenario Outline: A press at the edge of the actions menu says nothing
      Given the actions menu appears with "bottom left" selected
      And the player is still hearing "Mochila"
      When the player presses <key> and the selection doesn't move in the actions menu
      Then the player has heard "Mochila" 1 time
      And nothing interrupted "Mochila"

      Examples:
        | key  |
        | down |
        | left |

    # ST-21: AC 5
    @pending
    Scenario: Choosing an action stops it being spoken
      Given the actions menu appears with "top" selected
      And the player is still hearing "Pelea"
      When the player chooses the option and the actions menu closes
      Then "Pelea" stops being spoken
      And the last thing the player hears is "Pelea"

    # ST-21: AC 1, 5
    @pending
    Scenario: An action chosen before it is heard is never heard
      Given the player is still hearing the page "Hoy hace sol"
      And the actions menu appears with "top" selected
      And "Pelea" is waiting to be heard
      When the player chooses the option and the actions menu closes
      And "Hoy hace sol" is no longer being spoken
      Then the player hasn't heard "Pelea"

    # ST-21: AC 6
    @pending
    Scenario: An action is heard once a button makes the game show it selected
      Given the player is still hearing the page "Hoy hace sol"
      And the actions menu appears with nothing selected
      And the player hasn't heard "Pelea"
      When the player presses a button and the game shows "top" selected in the actions menu
      Then "Pelea" interrupts "Hoy hace sol"

    # ST-21: AC 7
    @pending
    Scenario: T says the text box, not the action
      Given the player has heard the page "Hoy hace sol" start
      And "Hoy hace sol" is no longer being spoken
      And the actions menu appears with "top" selected and the page still on screen
      And the player has heard "Pelea" 1 time
      When the player presses T
      Then the player has heard "Hoy hace sol" 2 times
      And the player has heard "Pelea" 1 time

    # ST-21: AC 7
    @pending
    Scenario: T keeps the action waiting until the page ends
      Given the player is still hearing the page "Hoy hace sol"
      And the actions menu appears with "top" selected and the page still on screen
      And "Pelea" is waiting to be heard
      When the player presses T
      Then the player has heard "Hoy hace sol" 2 times
      And the player hears "Pelea" once "Hoy hace sol" ends
