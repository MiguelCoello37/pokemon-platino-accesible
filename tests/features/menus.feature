Feature: Menus
  The player hears the selected option of a menu, when the menu appears and each
  time the selection moves: in a list with its position, in the start menu
  without it. The texts here are invented: the game's own text never enters the
  repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-09: AC 1
  Scenario: The selected option is heard after the question
    Given the player is still hearing the page "¿Quieres pan?"
    When a list appears with the options "Vale" and "Paso", with "Vale" selected
    Then the player hears "Vale, 1 de 2" after "¿Quieres pan?"
    And nothing interrupted "¿Quieres pan?"

  # ST-09: AC 1
  Scenario: An option is heard once while nothing moves
    Given a list appears with the options "Vale" and "Paso", with "Vale" selected
    When time passes and the player presses nothing
    Then the player has heard "Vale, 1 de 2" 1 time

  # ST-09: AC 1
  Scenario: The same list is heard again when it appears again
    Given a list appears with the options "Vale" and "Paso", with "Vale" selected
    And the player chooses "Vale" and the list closes
    When a list appears with the options "Vale" and "Paso", with "Vale" selected
    Then the player has heard "Vale, 1 de 2" 2 times

  # ST-09: AC 2
  Scenario: Moving the selection says the new option at once
    Given a list appears with the options "Vale" and "Paso", with "Vale" selected
    And the player is still hearing "Vale, 1 de 2"
    When the player presses down and "Paso" is selected
    Then "Paso, 2 de 2" interrupts "Vale, 1 de 2"

  # ST-09: AC 2
  Scenario: Moving the selection interrupts the question
    Given the player is still hearing the page "¿Quieres pan?"
    And a list appears with the options "Vale" and "Paso", with "Vale" selected
    When the player presses down and "Paso" is selected
    Then "Paso, 2 de 2" interrupts "¿Quieres pan?"
    And the last thing the player hears is "Paso, 2 de 2"

  # ST-09: AC 3
  Scenario Outline: Pressing past the end of the list says the same option again
    Given a list appears with the options "Vale" and "Paso", with "<option>" selected
    When the player presses <key> and the selection doesn't move
    Then the player has heard "<heard>" 2 times
    And the repetition of "<heard>" interrupts what was being spoken

    Examples:
      | option | key  | heard        |
      | Vale   | up   | Vale, 1 de 2 |
      | Paso   | down | Paso, 2 de 2 |

  # ST-09: AC 3
  Scenario: Holding the key at the end of the list doesn't repeat the option
    Given a list appears with the options "Vale" and "Paso", with "Vale" selected
    When the player presses down, "Paso" is selected and the player keeps holding down
    Then the player has heard "Paso, 2 de 2" 1 time

  # ST-09: AC 4
  Scenario: T repeats the question and then the selected option
    Given the game has finished writing the page "¿Quieres pan?"
    And a list appears with the options "Vale" and "Paso", with "Vale" selected
    And the player presses down and "Paso" is selected
    When the player presses T
    Then the repetition of "¿Quieres pan?" interrupts what was being spoken
    And the player hears "Paso, 2 de 2" after "¿Quieres pan?"
    And the player has heard "Paso, 2 de 2" 2 times

  # ST-09: AC 4
  Scenario: T doesn't say an option once its list has closed
    Given a list appears with the options "Vale" and "Paso", with "Vale" selected
    And the player has heard "Vale, 1 de 2" 1 time
    And the player chooses "Vale" and the game starts the page "Hoy hace sol"
    When the player presses T
    Then the player has heard "Hoy hace sol" 2 times
    And the player has heard "Vale, 1 de 2" 1 time

  # ST-09: AC 5
  Scenario Outline: Choosing interrupts the option being spoken
    Given a list appears with the options "Vale" and "Paso", with "Vale" selected
    And the player is still hearing "Vale, 1 de 2"
    When the player presses <button>, the list closes and the game starts the page "Hoy hace sol"
    Then "Hoy hace sol" interrupts "Vale, 1 de 2"

    Examples:
      | button |
      | A      |
      | B      |

  # ST-09: AC 1
  # Core plan D2.
  Scenario: Another screen isn't heard as a list
    Given a list appears with the options "Vale" and "Paso", with "Vale" selected
    When the player chooses "Vale" and the game goes to a screen with no list
    Then the player has heard "Vale, 1 de 2" 1 time

  # ST-09: AC 2
  # Core plan D3.
  Scenario: Holding the key says the option the game moves to
    Given the player is holding down
    And a list appears with the options "Vale" and "Paso", with "Vale" selected
    When the game moves the selection to "Paso" because down is still held
    Then "Paso, 2 de 2" interrupts "Vale, 1 de 2"

  # ST-09: AC 1
  # Core plan §2: the contract with the tool.
  Scenario: An option that can't be spoken shows that speech is unavailable
    Given the speech can't speak
    When a list appears with the options "Vale" and "Paso", with "Vale" selected
    Then the tool's window shows "No puedo hablar: falta la voz"

  # ST-17: AC 1, 3
  Scenario: The start menu says its selected option without its position
    When the start menu appears with the options "Mapa", "Mochila", "Ajustes" and "Volver", with "Mochila" selected
    Then the last thing the player hears is "Mochila"

  # ST-17: AC 1
  Scenario: Opening the start menu interrupts what is being spoken
    Given the player is still hearing the page "Hoy hace sol"
    When the start menu appears with the options "Mapa", "Mochila", "Ajustes" and "Volver", with "Mapa" selected
    Then "Mapa" interrupts "Hoy hace sol"

  # ST-17: AC 1
  Scenario: A start menu option is heard once while nothing moves
    Given the start menu appears with the options "Mapa", "Mochila", "Ajustes" and "Volver", with "Mapa" selected
    When time passes and the player presses nothing
    Then the player has heard "Mapa" 1 time

  # ST-17: AC 1
  Scenario: The start menu is heard again on the way back from another screen
    Given the start menu appears with the options "Mapa", "Mochila", "Ajustes" and "Volver", with "Mochila" selected
    And the player chooses "Mochila" and the game goes to another screen
    When the player leaves that screen and the start menu appears again with "Mochila" selected
    Then the player has heard "Mochila" 2 times

  # ST-17: AC 2, 3
  Scenario Outline: Moving around the start menu says the new option at once
    Given the start menu appears with the options "Mapa", "Mochila", "Ajustes" and "Volver", with "<from>" selected
    And the player is still hearing "<from>"
    When the player presses <key> and "<to>" is selected
    Then "<to>" interrupts "<from>"

    Examples: one step
      | from    | key  | to      |
      | Mapa    | down | Mochila |
      | Mochila | up   | Mapa    |

    Examples: going round
      | from   | key  | to     |
      | Mapa   | up   | Volver |
      | Volver | down | Mapa   |

  # ST-17: AC 3, 4
  Scenario: The trainer card is heard with the player's name
    Given the player's name is "Lucas"
    When the start menu appears with the trainer card selected
    Then the last thing the player hears is "Lucas, ficha de entrenador"

  # ST-17: AC 5
  Scenario: T repeats the selected option of the start menu
    Given the start menu appears with the options "Mapa", "Mochila", "Ajustes" and "Volver", with "Mapa" selected
    When the player presses T
    Then the player has heard "Mapa" 2 times
    And the repetition of "Mapa" interrupts what was being spoken

  # ST-17: AC 5
  # Core plan D3.
  Scenario: T says only the start menu's option
    Given the player has heard the page "Hoy hace sol" start
    And the start menu appears with "Mapa" selected and the page still on screen
    When the player presses T
    Then the player has heard "Mapa" 2 times
    And the player has heard "Hoy hace sol" 1 time
    And the repetition of "Mapa" interrupts what was being spoken

  # ST-17: AC 5
  Scenario: T doesn't say a start menu option once the menu has closed
    Given the start menu appears with the options "Mapa", "Mochila", "Ajustes" and "Volver", with "Mapa" selected
    And the player has heard "Mapa" 1 time
    And the player presses B and the start menu closes
    When the player presses T
    Then the player has heard "Mapa" 1 time

  # ST-17: AC 6
  Scenario Outline: Closing the start menu stops the option being spoken
    Given the start menu appears with the options "Mapa", "Mochila", "Ajustes" and "Volver", with "Volver" selected
    And the player is still hearing "Volver"
    When the player presses <button> and the start menu closes
    Then "Volver" stops being spoken
    And the last thing the player hears is "Volver"

    Examples:
      | button |
      | X      |
      | B      |
      | A      |

  # ST-17: AC 6
  Scenario: Choosing in the start menu stops the option being spoken
    Given the start menu appears with the options "Mapa", "Mochila", "Ajustes" and "Volver", with "Mochila" selected
    And the player is still hearing "Mochila"
    When the player chooses "Mochila" and the game goes to another screen
    Then "Mochila" stops being spoken

  # ST-18: AC 1
  @pending
  Scenario: The overworld's Yes/No is heard after the question
    Given the player is still hearing the page "¿Quieres pan?"
    When the overworld's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    Then the player hears "Vale, 1 de 2" after "¿Quieres pan?"
    And nothing interrupted "¿Quieres pan?"

  # ST-18: AC 1
  @pending
  Scenario: The overworld's Yes/No is heard once while nothing moves
    Given the overworld's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    When time passes and the player presses nothing
    Then the player has heard "Vale, 1 de 2" 1 time

  # ST-18: AC 2
  @pending
  Scenario: A second question in a row says its answer too
    Given the overworld's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    And the player presses A, the overworld's Yes/No closes and the game starts the page "¿Seguro?"
    When the overworld's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    Then the player has heard "Vale, 1 de 2" 2 times
    And the player hears "Vale, 1 de 2" after "¿Seguro?"

  # ST-18: AC 3
  @pending
  Scenario: Moving in the overworld's Yes/No says the new answer at once
    Given the player is still hearing the page "¿Quieres pan?"
    And the overworld's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    When the player presses down and "Paso" is selected
    Then "Paso, 2 de 2" interrupts "¿Quieres pan?"
    And the last thing the player hears is "Paso, 2 de 2"

  # ST-18: AC 4
  @pending
  Scenario Outline: Pressing past the end of the overworld's Yes/No says the same answer again
    Given the overworld's Yes/No appears with the options "Vale" and "Paso", with "<option>" selected
    When the player presses <key> and the selection doesn't move
    Then the player has heard "<heard>" 2 times
    And the repetition of "<heard>" interrupts what was being spoken

    Examples:
      | option | key  | heard        |
      | Vale   | up   | Vale, 1 de 2 |
      | Paso   | down | Paso, 2 de 2 |

  # ST-18: AC 5
  @pending
  Scenario: T repeats the overworld's question and then the selected answer
    Given the game has finished writing the page "¿Quieres pan?"
    And the overworld's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    When the player presses T
    Then the repetition of "¿Quieres pan?" interrupts what was being spoken
    And the player hears "Vale, 1 de 2" after "¿Quieres pan?"
    And the player has heard "Vale, 1 de 2" 2 times

  # ST-18: AC 5
  @pending
  Scenario: T doesn't say an answer once the overworld's Yes/No has closed
    Given the overworld's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    And the player has heard "Vale, 1 de 2" 1 time
    And the player presses A, the overworld's Yes/No closes and the game starts the page "Hoy hace sol"
    When the player presses T
    Then the player has heard "Hoy hace sol" 2 times
    And the player has heard "Vale, 1 de 2" 1 time

  # ST-18: AC 6
  @pending
  Scenario Outline: Answering the overworld's Yes/No stops the answer being spoken
    Given the overworld's Yes/No appears with the options "Vale" and "Paso", with "Paso" selected
    And the player is still hearing "Paso, 2 de 2"
    When the player presses <button> and the overworld's Yes/No closes with no more text
    Then "Paso, 2 de 2" stops being spoken
    And the last thing the player hears is "Paso, 2 de 2"

    Examples:
      | button |
      | A      |
      | B      |

  # ST-18: AC 6
  @pending
  Scenario: The page after an answer is heard whole
    Given the overworld's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    And the player is still hearing "Vale, 1 de 2"
    When the player presses A, the overworld's Yes/No closes and the game starts the page "Hoy hace sol"
    Then "Vale, 1 de 2" stops being spoken before "Hoy hace sol"
    And the last thing the player hears is "Hoy hace sol"
    And nothing interrupted "Hoy hace sol"
