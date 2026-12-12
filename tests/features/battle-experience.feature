@pending
Feature: Experience of my Pokémon in battle
  With Shift+E the player hears how full the experience bar of their Pokémon is
  in a single battle, as a percentage, the same bar the game shows on screen.
  The names here are invented: the game's own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-51: AC 1, 2
  Scenario Outline: The experience bar is heard as a percentage
    Given a single battle where the experience bar of "Hojas" is filled <steps> of 96 steps
    When the player presses Shift+E
    Then the last thing the player hears is "<speech>"

    Examples:
      | steps | speech                         |
      | 64    | Hojas, experiencia 67 por ciento  |
      | 96    | Hojas, experiencia 100 por ciento |
      | 0     | Hojas, experiencia 0 por ciento   |

  # ST-51: AC 2
  Scenario Outline: The percentage is the bar's, rounded to the nearest whole number
    Given a single battle where the experience bar of "Hojas" is filled <steps> of 96 steps
    When the player presses Shift+E
    Then the last thing the player hears is "Hojas, experiencia <percentage> por ciento"

    Examples:
      | steps | percentage |
      | 1     | 1          |
      | 47    | 49         |
      | 95    | 99         |

  # ST-51: AC 2
  Scenario: A nickname is heard instead of the species
    Given a single battle where the experience bar of "Hojas", a nickname, is filled 48 of 96 steps
    When the player presses Shift+E
    Then the last thing the player hears is "Hojas, experiencia 50 por ciento"

  # ST-51: AC 3
  Scenario: The experience heard is the one on screen, not the one a battle will give
    Given a single battle where the experience bar of "Hojas" is filled 48 of 96 steps
    And the game has worked out an experience that will leave the bar of "Hojas" filled 72 steps, and still shows 48
    When the player presses Shift+E
    Then the last thing the player hears is "Hojas, experiencia 50 por ciento"

  # ST-51: AC 3
  Scenario: The experience is heard as it is after the game shows it
    Given a single battle where the experience bar of "Hojas" is filled 48 of 96 steps
    And the player presses Shift+E
    And the game shows the bar of "Hojas" filled 72 of 96 steps
    When the player presses Shift+E
    Then the last thing the player hears is "Hojas, experiencia 75 por ciento"

  # ST-51: AC 3
  Scenario: The full bar is heard while a level up is shown
    Given a single battle where the experience bar of "Hojas" is filled 48 of 96 steps
    And "Hojas" has leveled up and the game still shows its bar full
    When the player presses Shift+E
    Then the last thing the player hears is "Hojas, experiencia 100 por ciento"

  # ST-51: AC 4
  Scenario: A Pokémon at level 100 is heard as maximum level
    Given a single battle where "Hojas" is at level 100 and the game shows its experience bar empty
    When the player presses Shift+E
    Then the last thing the player hears is "Hojas, nivel máximo"

  # ST-51: AC 5
  Scenario: Shift+E says "Not now" in a double battle
    Given a double battle where the player's Pokémon is "Hojas"
    When the player presses Shift+E
    Then the last thing the player hears is "Ahora no"

  # ST-51: AC 6
  Scenario Outline: The experience is heard on the screens opened from the battle
    Given a single battle where the experience bar of "Hojas" is filled 48 of 96 steps
    And the player has opened <screen> from the battle
    When the player presses Shift+E
    Then the last thing the player hears is "Hojas, experiencia 50 por ciento"

    Examples:
      | screen                         |
      | the Bag                        |
      | the screen to change Pokémon   |

  # ST-51: AC 7
  Scenario Outline: Shift+E says "Not now" with no Pokémon of the player's in battle
    Given <moment>
    When the player presses Shift+E
    Then the last thing the player hears is "Ahora no"

    Examples:
      | moment                                          |
      | the player is in the overworld, with no battle  |
      | a battle where no Pokémon of the player's has come out yet |

  # ST-51: AC 1
  Scenario: Shift+E interrupts what is being spoken
    Given a single battle where the experience bar of "Hojas" is filled 48 of 96 steps
    And the player is still hearing the page "Hoy hace sol"
    When the player presses Shift+E
    Then "Hojas, experiencia 50 por ciento" interrupts "Hoy hace sol"

  # ST-51: AC 1
  Scenario: Holding Shift+E says the experience once
    Given a single battle where the experience bar of "Hojas" is filled 48 of 96 steps
    When the player holds Shift+E
    Then the player has heard "Hojas, experiencia 50 por ciento" 1 time

  # ST-51: AC 8
  Scenario: Shift+E says the memory can't be read
    Given a single battle where the experience bar of "Hojas" is filled 48 of 96 steps
    And the player presses Shift+E
    And the game's memory can't be read
    When the player presses Shift+E
    Then "No puedo leer la memoria del juego" interrupts "Hojas, experiencia 50 por ciento"

  # ST-51: AC 8
  Scenario: Shift+E says nothing with a ROM version that isn't supported
    Given the player is in the overworld, with no battle
    And the player presses Shift+E
    And the player has heard "Ahora no" 1 time
    And the game's memory holds a ROM header with game code "CPUE" and revision 0
    And the tool has started
    When the player presses Shift+E
    Then the player has heard "Ahora no" 1 time
