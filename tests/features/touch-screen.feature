Feature: Touch screen
  Where the game only accepts a touch, the player hears which key touches the
  screen for them. The texts of the game here are invented: the game's own text
  never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-10: AC 1
  @pending
  Scenario: The key is heard after the text when the game waits for the touch
    Given the player is still hearing the page "Abre la bola"
    When the game starts waiting for a touch on the Poké Ball
    Then the player hears "Pulsa C para tocar la Poké Ball" after "Abre la bola"
    And nothing interrupted "Abre la bola"

  # ST-10: AC 1
  @pending
  Scenario: The key is heard once while the game waits
    Given the game waits for a touch on the Poké Ball after the page "Abre la bola"
    When time passes and the player presses nothing
    Then the player has heard "Pulsa C para tocar la Poké Ball" 1 time

  # ST-10: AC 2
  @pending
  Scenario: C touches the Poké Ball and the game goes on
    Given the game waits for a touch on the Poké Ball after the page "Abre la bola"
    And the player is still hearing "Pulsa C para tocar la Poké Ball"
    When the player presses C
    Then the Poké Ball has been touched 1 time
    When the Poké Ball opens and the game starts the page "Hoy hace sol"
    Then "Hoy hace sol" interrupts "Pulsa C para tocar la Poké Ball"

  # ST-10: AC 2
  @pending
  Scenario: Holding C touches the Poké Ball once
    Given the game waits for a touch on the Poké Ball after the page "Abre la bola"
    When the player presses C and keeps holding it while the Poké Ball opens
    Then the Poké Ball has been touched 1 time
    And the player doesn't hear "Nada que tocar"

  # ST-10: AC 3
  @pending
  Scenario: Another button makes the game ask again, and the key is heard again
    Given the game waits for a touch on the Poké Ball after the page "Abre la bola"
    And the player is still hearing "Pulsa C para tocar la Poké Ball"
    When the player presses A and the game starts the page "Toca la bola"
    Then "Toca la bola" interrupts "Pulsa C para tocar la Poké Ball"
    When the game starts waiting for a touch on the Poké Ball
    Then the player hears "Pulsa C para tocar la Poké Ball" after "Toca la bola"
    And the player has heard "Pulsa C para tocar la Poké Ball" 2 times

  # ST-10: AC 3
  # Core plan section 1: the game asks again after any button.
  @pending
  Scenario: A button that isn't A or B also makes the game ask again
    Given the game waits for a touch on the Poké Ball after the page "Abre la bola"
    When the player presses up and the game starts the page "Toca la bola"
    Then "Toca la bola" interrupts "Pulsa C para tocar la Poké Ball"

  # ST-10: AC 4
  @pending
  Scenario: T repeats the text and then the key
    Given the game waits for a touch on the Poké Ball after the page "Abre la bola"
    When the player presses T
    Then the repetition of "Abre la bola" interrupts what was being spoken
    And the player hears "Pulsa C para tocar la Poké Ball" after "Abre la bola"
    And the player has heard "Pulsa C para tocar la Poké Ball" 2 times

  # ST-10: AC 4
  @pending
  Scenario: T doesn't say the key once the Poké Ball has been touched
    Given the game waits for a touch on the Poké Ball after the page "Abre la bola"
    And the player has heard "Pulsa C para tocar la Poké Ball" 1 time
    And the player presses C
    And the Poké Ball opens and the game starts the page "Hoy hace sol"
    When the player presses T
    Then the player has heard "Hoy hace sol" 2 times
    And the player has heard "Pulsa C para tocar la Poké Ball" 1 time

  # ST-10: AC 5
  @pending
  Scenario: C says there is nothing to touch while a page is being spoken
    Given the player is still hearing the page "Hoy hace sol"
    When the player presses C
    Then "Nada que tocar" interrupts "Hoy hace sol"
    And the touch screen hasn't been touched

  # ST-10: AC 5
  @pending
  Scenario: C says there is nothing to touch once the Poké Ball has opened
    Given the game waits for a touch on the Poké Ball after the page "Abre la bola"
    And the player presses C
    And the Poké Ball opens and the game starts the page "Hoy hace sol"
    When the player presses C
    Then "Nada que tocar" interrupts "Hoy hace sol"
    And the Poké Ball has been touched 1 time

  # ST-10: AC 5
  # Core plan, review finding 2: a memory that can't be read is said, not taken for nothing to touch.
  @pending
  Scenario: C says the memory can't be read
    Given the game waits for a touch on the Poké Ball after the page "Abre la bola"
    And the game's memory can't be read
    When the player presses C
    Then "No puedo leer la memoria del juego" interrupts "Pulsa C para tocar la Poké Ball"
    And the touch screen hasn't been touched

  # ST-10: AC 5
  @pending
  Scenario: C says nothing with a ROM version that isn't supported
    Given the player presses C
    And the player has heard "Nada que tocar" 1 time
    And the game's memory holds a ROM header with game code "CPUE" and revision 0
    And the tool has started
    When the player presses C
    Then the player has heard "Nada que tocar" 1 time
    And the touch screen hasn't been touched

  # ST-10: AC 6
  @pending
  Scenario: The tool touches the screen only when the player presses C
    Given the game waits for a touch on the Poké Ball after the page "Abre la bola"
    And the player has heard "Pulsa C para tocar la Poké Ball" 1 time
    When time passes and the player presses nothing
    And the player presses T
    Then the touch screen hasn't been touched
    When the player presses C
    Then the Poké Ball has been touched 1 time
