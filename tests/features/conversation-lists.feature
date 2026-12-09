@pending
Feature: Conversation lists
  When a conversation in the overworld offers an option list other than Yes
  and No, the player hears the selected option: in an option list in columns with its row
  and column, in an option list in one column with its position among all its options.
  The texts here are invented: the game's own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-42: AC 1
  Scenario: An option list in columns is heard after the question with its row and column
    Given the player is still hearing the page "¿Qué quieres comer?"
    When a conversation's option list appears in 2 columns with the options "Pan", "Queso", "Uvas" and "Nada", with "Pan" selected
    Then the player hears "Pan, fila 1, columna 1" after "¿Qué quieres comer?"
    And nothing interrupted "¿Qué quieres comer?"

  # ST-42: AC 1
  Scenario: A conversation's option list is heard once while nothing moves
    Given a conversation's option list appears in 2 columns with the options "Pan", "Queso", "Uvas" and "Nada", with "Pan" selected
    When time passes and the player presses nothing
    Then the player has heard "Pan, fila 1, columna 1" 1 time

  # ST-42: AC 2
  Scenario: A long option list says the position among all its options
    When a conversation's option list appears in 1 column with 12 options, of which the screen shows 5, with "Lima", the 3rd, selected
    Then the last thing the player hears is "Lima, 3 de 12"

  # ST-42: AC 2
  Scenario: The headings of an option list are not options
    When a conversation's option list appears in 1 column with the headings "Para dos" and "Para cuatro" among the options "Para dos", "Individual", "Doble", "Para cuatro" and "Multiple", with "Individual" selected
    Then the last thing the player hears is "Individual, 1 de 3"

  # ST-42: AC 3
  Scenario: The selection skips the headings of an option list
    Given a conversation's option list appears in 1 column with the headings "Para dos" and "Para cuatro" among the options "Para dos", "Individual", "Doble", "Para cuatro" and "Multiple", with "Doble" selected
    When the player presses down and the selection moves to "Multiple"
    Then the player hears "Multiple, 3 de 3"

  # ST-42: AC 3
  Scenario Outline: Moving in an option list in columns says the new option at once
    Given a conversation's option list appears in 2 columns with the options "Pan", "Queso", "Uvas" and "Nada", with "<from>" selected
    And the player is still hearing "<from heard>"
    When the player presses <key> and the selection moves to "<to>"
    Then the player hears "<to heard>"
    And "<to heard>" interrupts what was being spoken

    Examples:
      | from  | from heard               | key   | to    | to heard                 |
      | Pan   | Pan, fila 1, columna 1   | right | Queso | Queso, fila 1, columna 2 |
      | Pan   | Pan, fila 1, columna 1   | down  | Uvas  | Uvas, fila 2, columna 1  |
      | Nada  | Nada, fila 2, columna 2  | left  | Uvas  | Uvas, fila 2, columna 1  |
      | Nada  | Nada, fila 2, columna 2  | up    | Queso | Queso, fila 1, columna 2 |

  # ST-42: AC 3
  Scenario: Scrolling a long option list says the new option at once
    Given a conversation's option list appears in 1 column with 12 options, of which the screen shows 5, with "Higo", the 5th, selected
    When the player presses down and the list scrolls to "Kiwi", the 6th
    Then the player hears "Kiwi, 6 de 12"
    And "Kiwi, 6 de 12" interrupts what was being spoken

  # ST-42: AC 4
  Scenario Outline: Pressing towards an edge of a conversation's option list says the same option again
    Given a conversation's option list appears in 2 columns with the options "Pan", "Queso", "Uvas" and "Nada", with "<option>" selected
    When the player presses <key> and the selection doesn't move
    Then the player has heard "<heard>" 2 times
    And the repetition of "<heard>" interrupts what was being spoken

    Examples:
      | option | key   | heard                    |
      | Pan    | up    | Pan, fila 1, columna 1   |
      | Pan    | left  | Pan, fila 1, columna 1   |
      | Nada   | down  | Nada, fila 2, columna 2  |
      | Nada   | right | Nada, fila 2, columna 2  |

  # ST-42: AC 5
  Scenario: T repeats the question and then the option of a conversation's option list
    Given the game has finished writing the page "¿Qué quieres comer?"
    And a conversation's option list appears in 2 columns with the options "Pan", "Queso", "Uvas" and "Nada", with "Pan" selected
    When the player presses T
    Then the repetition of "¿Qué quieres comer?" interrupts what was being spoken
    And the player hears "Pan, fila 1, columna 1" after "¿Qué quieres comer?"
    And the player has heard "Pan, fila 1, columna 1" 2 times

  # ST-42: AC 5
  Scenario: T doesn't say an option once the conversation's option list has closed
    Given a conversation's option list appears in 2 columns with the options "Pan", "Queso", "Uvas" and "Nada", with "Pan" selected
    And the player has heard "Pan, fila 1, columna 1" 1 time
    And the player presses A, the conversation's option list closes and the game starts the page "Buen provecho"
    When the player presses T
    Then the player has heard "Buen provecho" 2 times
    And the player has heard "Pan, fila 1, columna 1" 1 time

  # ST-42: AC 6
  Scenario Outline: Leaving a conversation's option list stops the option being spoken
    Given a conversation's option list appears in 2 columns with the options "Pan", "Queso", "Uvas" and "Nada", with "Nada" selected
    And the player is still hearing "Nada, fila 2, columna 2"
    When the player presses <button> and the conversation's option list closes with no more text
    Then "Nada, fila 2, columna 2" stops being spoken
    And the last thing the player hears is "Nada, fila 2, columna 2"

    Examples:
      | button |
      | A      |
      | B      |

  # ST-42: AC 6
  Scenario: The page after choosing in a conversation's option list is heard whole
    Given a conversation's option list appears in 2 columns with the options "Pan", "Queso", "Uvas" and "Nada", with "Pan" selected
    And the player is still hearing "Pan, fila 1, columna 1"
    When the player presses A, the conversation's option list closes and the game starts the page "Buen provecho"
    Then "Pan, fila 1, columna 1" stops being spoken before "Buen provecho"
    And the last thing the player hears is "Buen provecho"
    And nothing interrupted "Buen provecho"
