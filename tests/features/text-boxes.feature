Feature: Text boxes
  The player hears what the game writes in a text box, one page at a time, as
  each page appears. The texts here are invented: the game's own text never
  enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-07: AC 1
  Scenario: A page is heard whole as soon as it starts to appear
    When the game has written only "Bue" of the page "Buenos días a todos"
    Then the player hears "Buenos días a todos"

  # ST-07: AC 2
  Scenario: A page is heard once
    Given the player has heard the page "Buenos días a todos" start
    When the game finishes writing the page
    And the game waits for the player to press A
    Then the player has heard "Buenos días a todos" 1 time

  # ST-07: AC 2
  Scenario: Hurrying the writing neither cuts nor repeats the page
    Given the player has heard the page "Buenos días a todos" start
    When the player presses A while the game is still writing the page
    And the game finishes writing the page
    Then the player has heard "Buenos días a todos" 1 time
    And nothing interrupted "Buenos días a todos"

  # ST-07: AC 2
  Scenario: The same text on a later page is heard again
    Given the game waits for A after the page "Vamos allá"
    When the player presses A and the game starts the page "Vamos allá"
    Then the player has heard "Vamos allá" 2 times

  # ST-07: AC 3
  Scenario: A line that stays on screen isn't heard again
    Given the game waits for A after a page with the lines "Hoy hace sol" and "y no hay nubes"
    When the player presses A and the game keeps the line "y no hay nubes" and adds "ni una gota de viento"
    Then the last thing the player hears is "ni una gota de viento"

  # ST-07: AC 4
  Scenario: Going on interrupts the page being spoken
    Given the game waits for A after the page "Buenos días a todos"
    And the player is still hearing "Buenos días a todos"
    When the player presses A and the game starts the page "Hoy hace sol"
    Then "Hoy hace sol" interrupts "Buenos días a todos"

  # ST-07: AC 5
  Scenario: Text that goes on by itself doesn't interrupt
    Given the player is still hearing the page "Buenos días a todos"
    When the game starts the page "Hoy hace sol" without the player pressing A
    Then the player hears "Hoy hace sol" after "Buenos días a todos"
    And nothing interrupted "Buenos días a todos"

  # ST-07: AC 6
  Scenario Outline: A page is heard as continuous text
    When the game starts a page with the lines "<first>" and "<second>"
    Then the player hears "<heard>"

    Examples:
      | first          | second          | heard                         |
      | Hoy hace sol   | y no hay nubes  | Hoy hace sol y no hay nubes   |
      | ¿Qué tal, Íñi? | ¡Qué pingüino!… | ¿Qué tal, Íñi? ¡Qué pingüino!… |

  # ST-07: AC 6
  Scenario: A symbol that speech can't say is left out
    When the game starts the page "Hoy hace sol" with a symbol that speech can't say after "Hoy"
    Then the player hears "Hoy hace sol"

  # ST-07: core plan D2
  Scenario: A press that hurried the writing isn't going on
    Given the player has heard the page "Buenos días a todos" start
    When the player presses A while the game is still writing the page
    And the game finishes writing the page
    And the game starts the page "Hoy hace sol" without the player pressing A
    Then nothing interrupted "Hoy hace sol"

  # ST-07: core plan D2
  Scenario: A new text box after going on interrupts
    Given the game waits for A after the page "Hoy hace sol"
    When the player presses A and the text box closes
    And a new text box opens with the page "Ahora vamos"
    Then "Ahora vamos" interrupts "Hoy hace sol"

  # ST-07: core plan D3
  Scenario: A page with only a symbol says nothing
    When the game starts a page with only a symbol that speech can't say
    And the game starts the page "Hoy hace sol" without the player pressing A
    Then the player hears "Hoy hace sol"
    And the player has heard 1 page

  # ST-07: core plan D4
  Scenario: A timed pause inside a page doesn't split it
    When the game has written only "Hoy" of the page "Hoy hace sol" with a pause after "Hoy"
    And the game finishes writing the page
    Then the player hears "Hoy hace sol"
    And the player has heard "Hoy hace sol" 1 time

  # ST-07: core plan D5
  Scenario: Going on with B interrupts the page being spoken
    Given the game waits for A after the page "Buenos días a todos"
    And the player is still hearing "Buenos días a todos"
    When the player presses B and the game starts the page "Hoy hace sol"
    Then "Hoy hace sol" interrupts "Buenos días a todos"

  # ST-08: AC 1
  @pending
  Scenario: T repeats the page on screen
    Given the game waits for A after the page "Buenos días a todos"
    When the player presses T
    Then the player has heard "Buenos días a todos" 2 times

  # ST-08: AC 1
  @pending
  Scenario: T repeats the whole page while the game is still writing it
    Given the game has written only "Bue" of the page "Buenos días a todos"
    When the player presses T
    Then the player has heard "Buenos días a todos" 2 times

  # ST-08: AC 1
  @pending
  Scenario: T doesn't repeat a line kept from the previous page
    Given the game waits for A after a page with the lines "Hoy hace sol" and "y no hay nubes"
    And the player presses A and the game keeps the line "y no hay nubes" and adds "ni una gota de viento"
    When the player presses T
    Then the player has heard "ni una gota de viento" 2 times

  # ST-08: AC 2
  @pending
  Scenario: T says nothing once the text box has closed
    Given the game waits for A after the page "Buenos días a todos"
    And the player presses T
    And the player has heard "Buenos días a todos" 2 times
    When the player presses A and the text box closes
    And the player presses T
    Then the player has heard "Buenos días a todos" 2 times

  # ST-08: AC 2
  @pending
  Scenario: T doesn't repeat the tool's own messages
    Given the player has heard only the tool's own message
    When the player presses T
    Then the player has heard only the tool's own message, 1 time
    When the game starts the page "Hoy hace sol"
    And the player presses T
    Then the player has heard "Hoy hace sol" 2 times

  # ST-08: AC 3
  @pending
  Scenario: T interrupts what is being spoken
    Given the player is still hearing the page "Buenos días a todos"
    When the player presses T
    Then the repetition of "Buenos días a todos" interrupts what was being spoken

  # ST-08: AC 3
  @pending
  Scenario: T pressed again starts the page over
    Given the game waits for A after the page "Buenos días a todos"
    And the player presses T
    When the player presses T again while the repetition is being spoken
    Then the repetition of "Buenos días a todos" interrupts what was being spoken
    And the player has heard "Buenos días a todos" 3 times

  # ST-08: AC 3
  @pending
  Scenario: Going on interrupts the repetition
    Given the game waits for A after the page "Buenos días a todos"
    And the player presses T
    And the player has heard "Buenos días a todos" 2 times
    When the player presses A and the game starts the page "Hoy hace sol"
    Then "Hoy hace sol" interrupts "Buenos días a todos"

  # ST-08: AC 4
  @pending
  Scenario: T repeats the page on screen when the text went on by itself
    Given the player is still hearing the page "Buenos días a todos"
    And the game starts the page "Hoy hace sol" without the player pressing A
    When the player presses T
    Then the repetition of "Hoy hace sol" interrupts what was being spoken
    And the player has heard "Buenos días a todos" 1 time

  # ST-08: AC 1
  # Core plan D1.
  @pending
  Scenario: T repeats a question while its menu is on screen
    Given the game waits for A after the page "Hoy hace sol"
    And the player presses A and the page stays on screen under a menu
    When the player presses T
    Then the player has heard "Hoy hace sol" 2 times

  # ST-08: AC 2
  # Core plan D2.
  @pending
  Scenario: T says nothing once the game has gone to another screen
    Given the game waits for A after the page "Hoy hace sol"
    And the player presses A and the page stays on screen under a menu
    And the player presses T
    And the player has heard "Hoy hace sol" 2 times
    When the game goes to another screen
    And the player presses T
    Then the player has heard "Hoy hace sol" 2 times

  # ST-08: AC 1
  # Core plan D3.
  @pending
  Scenario: T says nothing on a page with only a symbol
    Given the game waits for A after the page "Hoy hace sol"
    And the player presses T
    And the player has heard "Hoy hace sol" 2 times
    When the game starts a page with only a symbol that speech can't say
    And the player presses T
    Then the player has heard "Hoy hace sol" 2 times

  # ST-08: AC 2
  # Core plan D4.
  @pending
  Scenario: T doesn't bring back a page when an empty text box opens
    Given the game waits for A after the page "Hoy hace sol"
    And the player presses T
    And the player has heard "Hoy hace sol" 2 times
    When the player presses A and the text box closes
    And an empty text box opens
    And the player presses T
    Then the player has heard "Hoy hace sol" 2 times

  # ST-08: AC 3
  # Core plan §2: the repetition doesn't touch going on.
  @pending
  Scenario: T between going on and the next page doesn't stop it interrupting
    Given the game waits for A after the page "Buenos días a todos"
    And the player presses A
    And the player presses T
    When the game starts the page "Hoy hace sol"
    Then "Hoy hace sol" interrupts "Buenos días a todos"

  # ST-08: AC 1
  # Core plan §2: the contract with the tool.
  @pending
  Scenario: A repetition that can't be spoken shows that speech is unavailable
    Given the game waits for A after the page "Hoy hace sol"
    And the speech can't speak
    When the player presses T
    Then the tool's window shows "No puedo hablar: falta la voz"
