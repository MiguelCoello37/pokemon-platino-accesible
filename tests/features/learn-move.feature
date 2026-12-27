Feature: Learning a move outside a battle
  The player hears the moves of the Pokémon and the one it wants to learn, with what each does, and the
  answers of the evolution's Yes/No, to choose which move it forgets. The texts here are invented: the
  game's own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And outside a battle the Pokémon knows these moves and wants to learn the last one:
      | place | name    | type   | class    | power | accuracy | PP left | PP maximum | description       |
      | 1     | Soplido | Viento | especial | 40    | 100      | 35      | 35         | Sopla muy fuerte. |
      | 2     | Pisotón | Barro  | físico   | 65    | 90       | 12      | 40         | Pisa con ganas.   |
      | 3     | Siesta  | Nube   | estado   |       |          | 10      | 10         | Se duerme.        |
      | 4     | Remojón | Agua   | especial | 80    | 85       | 5       | 15         | Moja al rival.    |
      | new   | Chispa  | Trueno | físico   | 55    | 95       | 25      | 25         | Suelta chispas.   |
    And the pages of battle moves and contest moves are titled "Mov. Pelea" and "Mov. Fiesta"

  # ST-85: AC 1, 8
  @pending
  Scenario Outline: The selected move is heard with everything it does when the page appears
    When the page to choose a move to forget appears <where> with "Soplido" selected
    And time passes and the player presses nothing
    Then the player has heard "Soplido, tipo viento, especial, potencia 40, precisión 100, 35 de 35 PP. Sopla muy fuerte." 1 time

    Examples:
      | where              |
      | after an evolution |
      | in the overworld   |

  # ST-85: AC 2
  @pending
  Scenario: The move to learn is heard as new outside a battle
    When the page to choose a move to forget appears after an evolution with "Chispa" selected
    Then the last thing the player hears is "Nuevo: Chispa, tipo trueno, físico, potencia 55, precisión 95, 25 de 25 PP. Suelta chispas."

  # ST-85: AC 3
  @pending
  Scenario: Moving through the moves says each one at once
    Given the page to choose a move to forget appears after an evolution with "Pisotón" selected
    When the player presses down and "Siesta" is selected to be forgotten
    Then the last thing the player hears is "Siesta, tipo nube, estado, sin potencia, sin precisión, 10 de 10 PP. Se duerme."
    And the player hears it interrupting what was being spoken

  # ST-85: AC 4
  @pending
  Scenario: J, K, L and T go through the move to forget
    Given the page to choose a move to forget appears after an evolution with "Soplido" selected
    When the player presses K
    Then the last thing the player hears is "Soplido"
    When the player presses L
    Then the last thing the player hears is "tipo viento"
    When the player presses J
    Then the last thing the player hears is "Soplido"
    When the player presses J
    Then the last thing the player hears is "Sopla muy fuerte."
    When the player presses T
    Then the last thing the player hears is "Soplido, tipo viento, especial, potencia 40, precisión 100, 35 de 35 PP. Sopla muy fuerte."

  # ST-85: AC 5
  @pending
  Scenario: An HM move says the game's warning and then the move again
    Given the page to choose a move to forget appears after an evolution with "Remojón" selected
    When the player presses A and the page warns "Eso no se olvida."
    Then the last thing the player hears is "Eso no se olvida."
    When the player presses T
    Then the player has heard "Eso no se olvida." 2 times
    When the player presses A and the warning goes away
    Then the last thing the player hears is "Remojón, tipo agua, especial, potencia 80, precisión 85, 5 de 15 PP. Moja al rival."

  # ST-85: AC 6
  @pending
  Scenario: The contest moves page says its title and the move with its PP
    Given the page to choose a move to forget appears after an evolution with "Pisotón" selected
    When the player presses right and the contest moves page appears
    Then the last thing the player hears is "Mov. Fiesta. Pisotón, 12 de 40 PP"
    When the player presses down and "Siesta" is selected to be forgotten
    Then the last thing the player hears is "Siesta, 10 de 10 PP"
    When the player presses T
    Then the player has heard "Siesta, 10 de 10 PP" 2 times

  # ST-85: AC 6
  @pending
  Scenario: Going back to the battle moves page says everything the move does
    Given the page to choose a move to forget appears after an evolution with "Pisotón" selected
    And the player presses right and the contest moves page appears
    When the player presses left and the battle moves page appears
    Then the last thing the player hears is "Mov. Pelea. Pisotón, tipo barro, físico, potencia 65, precisión 90, 12 de 40 PP. Pisa con ganas."

  # ST-85: AC 7
  @pending
  Scenario: Closing the page to choose a move stops it being spoken
    Given the page to choose a move to forget appears after an evolution with "Soplido" selected
    And the player has heard "Soplido, tipo viento, especial, potencia 40, precisión 100, 35 de 35 PP. Sopla muy fuerte." 1 time
    When the page to choose a move to forget closes
    And the player presses L
    Then what was being spoken has stopped
    And the player hasn't heard "tipo viento"

  # ST-85: AC 11
  @pending
  Scenario: With no move to learn the last entry says the game's word to leave
    Given the page to choose a move to forget appears in the overworld with no move to learn and "Remojón" selected
    Then the last thing the player hears is "Remojón, tipo agua, especial, potencia 80, precisión 85, 5 de 15 PP. Moja al rival."
    When the player presses down and the entry to leave is selected
    Then the last thing the player hears is "Cancelar"
    When the player presses L
    Then the player has heard "Cancelar" 2 times
    When the player presses T
    Then the player has heard "Cancelar" 3 times
    When the player presses right and the contest moves page appears
    Then the last thing the player hears is "Mov. Fiesta. Cancelar"

  # ST-85: AC 9
  @pending
  Scenario: The evolution's Yes/No is heard after its question
    Given the player is still hearing the page "¿Olvida algo?"
    When the evolution's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    And time passes and the player presses nothing
    Then the player hears "Vale, 1 de 2" after "¿Olvida algo?"
    And nothing interrupted "¿Olvida algo?"
    And the player has heard "Vale, 1 de 2" 1 time

  # ST-85: AC 9
  @pending
  Scenario: Moving in the evolution's Yes/No says the new answer at once
    Given the player is still hearing the page "¿Olvida algo?"
    And the evolution's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    When the player presses down and "Paso" is selected
    Then "Paso, 2 de 2" interrupts "¿Olvida algo?"
    And the last thing the player hears is "Paso, 2 de 2"

  # ST-85: AC 9
  @pending
  Scenario: T says the evolution's question and then the selected answer
    Given the game has finished writing the page "¿Olvida algo?"
    And the evolution's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    When the player presses T
    Then the player has heard "¿Olvida algo?" 2 times
    And the player has heard "Vale, 1 de 2" 2 times

  # ST-85: AC 9
  @pending
  Scenario: Answering the evolution's Yes/No stops it and the next page is heard whole
    Given the evolution's Yes/No appears with the options "Vale" and "Paso", with "Paso" selected
    And the player is still hearing "Paso, 2 de 2"
    When the player presses A, the evolution's Yes/No closes and the game starts the page "Otra vez será"
    Then "Paso, 2 de 2" stops being spoken
    And the last thing the player hears is "Otra vez será"
