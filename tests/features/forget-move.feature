Feature: Forgetting a move
  The player hears the moves of the Pokémon and the one it wants to learn, and what each does,
  to choose which one it forgets. The texts here are invented: the game's own text never enters
  the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the battle asks "¿Cuál se olvida?"
    And the Pokémon knows these moves and wants to learn the last one:
      | slot         | name    | type   | class    | power | accuracy | PP left | PP maximum | description       |
      | top left     | Soplido | Viento | especial | 40    | 100      | 35      | 35         | Sopla muy fuerte. |
      | top right    | Pisotón | Barro  | físico   | 65    | 90       | 12      | 40         | Pisa con ganas.   |
      | bottom left  | Siesta  | Nube   | estado   |       |          | 10      | 10         | Se duerme.        |
      | bottom right | Remojón | Agua   | especial | 80    | 85       | 5       | 15         | Moja al rival.    |
      | new          | Chispa  | Trueno | físico   | 55    | 95       | 25      | 25         | Suelta chispas.   |
    And the button to go back says "Volver"
    And the button that confirms says "Fuera" for a known move and "No, gracias" for the new one

  # ST-62: AC 1
  Scenario: The selected move is heard after the question
    Given the player is still hearing the page "¿Cuál se olvida?"
    When the list of moves to forget appears with "top left" selected
    And time passes and the player presses nothing
    Then "Soplido, Viento, 35 de 35 PP" is heard after "¿Cuál se olvida?"
    And nothing interrupted "¿Cuál se olvida?"
    And the player has heard "Soplido, Viento, 35 de 35 PP" 1 time

  # ST-62: AC 2
  Scenario: The move to learn is heard as new
    When the list of moves to forget appears with "new" selected
    Then the last thing the player hears is "Nuevo: Chispa, Trueno, 25 de 25 PP"

  # ST-62: AC 3
  Scenario Outline: Moving in the list of moves to forget says the new option at once
    Given the list of moves to forget appears with "<from>" selected
    And the player is still hearing "<before>"
    When the player presses <key> and "<to>" is selected in the list of moves to forget
    Then "<after>" interrupts "<before>"

    Examples:
      | from        | before                        | key   | to        | after                              |
      | top left    | Soplido, Viento, 35 de 35 PP  | right | top right | Pisotón, Barro, 12 de 40 PP        |
      | bottom left | Siesta, Nube, 10 de 10 PP     | down  | new       | Nuevo: Chispa, Trueno, 25 de 25 PP |
      | new         | Nuevo: Chispa, Trueno, 25 de 25 PP | right | go back | Volver                        |

  # ST-62: AC 3
  Scenario: A press at the edge of the list says nothing
    Given the list of moves to forget appears with "top left" selected
    And the player is still hearing "Soplido, Viento, 35 de 35 PP"
    When the player presses up and the selection doesn't move in the list of moves to forget
    Then the player has heard "Soplido, Viento, 35 de 35 PP" 1 time
    And nothing interrupted "Soplido, Viento, 35 de 35 PP"

  # ST-62: AC 4
  Scenario: A sheet is heard with everything the move does
    Given the list of moves to forget appears with "top right" selected
    And the player is still hearing "Pisotón, Barro, 12 de 40 PP"
    When the player opens the sheet of "top right"
    Then "Pisotón, Barro, físico, potencia 65, precisión 90, 12 de 40 PP, Pisa con ganas." interrupts "Pisotón, Barro, 12 de 40 PP"

  # ST-62: AC 4
  Scenario: The sheet of the new move is heard as new
    When the player opens the sheet of "new"
    Then the last thing the player hears is "Nuevo: Chispa, Trueno, físico, potencia 55, precisión 95, 25 de 25 PP, Suelta chispas."

  # ST-62: AC 4
  Scenario: A move with no power and no accuracy
    When the player opens the sheet of "bottom left"
    Then the last thing the player hears is "Siesta, Nube, estado, sin potencia, sin precisión, 10 de 10 PP, Se duerme."

  # ST-62: AC 5
  Scenario Outline: Moving on a sheet says the button reached
    Given the player has opened the sheet of "<move>"
    When the player moves to the button to go back and then to the button that confirms
    Then the player hears "Volver" and then "<confirm>"

    Examples:
      | move     | confirm     |
      | top left | Fuera       |
      | new      | No, gracias |

  # ST-62: AC 6
  Scenario: J, K and L go through the sheet data by data
    Given the player has opened the sheet of "top left"
    When the player presses K
    Then the last thing the player hears is "Soplido"
    When the player presses L
    Then the last thing the player hears is "Viento"
    When the player presses J
    Then the last thing the player hears is "Soplido"
    When the player presses J
    Then the last thing the player hears is "Sopla muy fuerte."
    When the player presses L
    Then the last thing the player hears is "Soplido"

  # ST-62: AC 7
  Scenario Outline: T says the question, not the move
    Given <screen>
    And the player is still hearing "<before>"
    When the player presses T
    Then "¿Cuál se olvida?" interrupts "<before>"

    Examples:
      | screen                                                     | before                       |
      | the list of moves to forget appears with "top left" selected | Soplido, Viento, 35 de 35 PP |
      | the player has opened the sheet of "top left"              | Soplido, Viento, especial, potencia 40, precisión 100, 35 de 35 PP, Sopla muy fuerte. |

  # ST-62: AC 8
  Scenario: An HM move says it can't be forgotten
    Given the player has opened the sheet of "bottom right"
    When the player confirms and the game warns "Eso no se olvida."
    Then the last thing the player hears is "Eso no se olvida."

  # ST-62: AC 9
  Scenario: Going back from a sheet says the move again
    Given the player has opened the sheet of "top right"
    When the player goes back to the list of moves to forget
    Then the last thing the player hears is "Pisotón, Barro, 12 de 40 PP"

  # ST-62: AC 9
  Scenario: Closing the screen stops it being spoken
    Given the player has opened the sheet of "top left"
    When the forget-move screen closes
    And the player presses L
    Then what was being spoken has stopped
    And the player hasn't heard "Viento"

  # ST-80: AC 8
  @pending
  Scenario: Back from a sheet, L goes through the Pokémon in battle
    Given a battle between the player's "Hojas" and the opposing "Brasa"
    And the player has opened the sheet of "top left"
    When the player presses K
    Then the last thing the player hears is "Soplido"
    When the forget-move screen closes
    And the player presses L
    Then the last thing the player hears is "Rival: Brasa, nivel 5, macho, 50 por ciento"
