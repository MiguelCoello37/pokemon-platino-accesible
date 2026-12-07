Feature: Menus
  The player hears the selected option of a list and its position, when the
  list appears and each time the selection moves. The texts here are invented:
  the game's own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-09: AC 1
  @pending
  Scenario: The selected option is heard after the question
    Given the player is still hearing the page "¿Quieres pan?"
    When a list appears with the options "Vale" and "Paso", with "Vale" selected
    Then the player hears "Vale, 1 de 2" after "¿Quieres pan?"
    And nothing interrupted "¿Quieres pan?"

  # ST-09: AC 1
  @pending
  Scenario: An option is heard once while nothing moves
    Given a list appears with the options "Vale" and "Paso", with "Vale" selected
    When time passes and the player presses nothing
    Then the player has heard "Vale, 1 de 2" 1 time

  # ST-09: AC 1
  @pending
  Scenario: The same list is heard again when it appears again
    Given a list appears with the options "Vale" and "Paso", with "Vale" selected
    And the player chooses "Vale" and the list closes
    When a list appears with the options "Vale" and "Paso", with "Vale" selected
    Then the player has heard "Vale, 1 de 2" 2 times

  # ST-09: AC 2
  @pending
  Scenario: Moving the selection says the new option at once
    Given a list appears with the options "Vale" and "Paso", with "Vale" selected
    And the player is still hearing "Vale, 1 de 2"
    When the player presses down and "Paso" is selected
    Then "Paso, 2 de 2" interrupts "Vale, 1 de 2"

  # ST-09: AC 2
  @pending
  Scenario: Moving the selection interrupts the question
    Given the player is still hearing the page "¿Quieres pan?"
    And a list appears with the options "Vale" and "Paso", with "Vale" selected
    When the player presses down and "Paso" is selected
    Then "Paso, 2 de 2" interrupts "¿Quieres pan?"
    And the last thing the player hears is "Paso, 2 de 2"

  # ST-09: AC 3
  @pending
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
  @pending
  Scenario: Holding the key at the end of the list doesn't repeat the option
    Given a list appears with the options "Vale" and "Paso", with "Vale" selected
    When the player presses down, "Paso" is selected and the player keeps holding down
    Then the player has heard "Paso, 2 de 2" 1 time

  # ST-09: AC 4
  @pending
  Scenario: T repeats the question and then the selected option
    Given the game has finished writing the page "¿Quieres pan?"
    And a list appears with the options "Vale" and "Paso", with "Vale" selected
    And the player presses down and "Paso" is selected
    When the player presses T
    Then the repetition of "¿Quieres pan?" interrupts what was being spoken
    And the player hears "Paso, 2 de 2" after "¿Quieres pan?"
    And the player has heard "Paso, 2 de 2" 2 times

  # ST-09: AC 4
  @pending
  Scenario: T doesn't say an option once its list has closed
    Given a list appears with the options "Vale" and "Paso", with "Vale" selected
    And the player has heard "Vale, 1 de 2" 1 time
    And the player chooses "Vale" and the game starts the page "Hoy hace sol"
    When the player presses T
    Then the player has heard "Hoy hace sol" 2 times
    And the player has heard "Vale, 1 de 2" 1 time

  # ST-09: AC 5
  @pending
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
  @pending
  Scenario: Another screen isn't heard as a list
    Given a list appears with the options "Vale" and "Paso", with "Vale" selected
    When the player chooses "Vale" and the game goes to a screen with no list
    Then the player has heard "Vale, 1 de 2" 1 time

  # ST-09: AC 2
  # Core plan D3.
  @pending
  Scenario: Holding the key says the option the game moves to
    Given the player is holding down
    And a list appears with the options "Vale" and "Paso", with "Vale" selected
    When the game moves the selection to "Paso" because down is still held
    Then "Paso, 2 de 2" interrupts "Vale, 1 de 2"

  # ST-09: AC 1
  # Core plan §2: the contract with the tool.
  @pending
  Scenario: An option that can't be spoken shows that speech is unavailable
    Given the speech can't speak
    When a list appears with the options "Vale" and "Paso", with "Vale" selected
    Then the tool's window shows "No puedo hablar: falta la voz"
