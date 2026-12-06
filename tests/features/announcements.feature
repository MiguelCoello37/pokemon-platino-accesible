Feature: Announcements
  When the tool starts it says, in the player's language, whether it can
  read the game's memory.

  # ST-02: AC 3, 6
  @pending
  Scenario Outline: The memory can be read
    Given the game's memory holds the ROM header
    And the Windows display language is "<language>"
    When the tool starts
    Then the player was told "<text>"

    Examples:
      | language | text  |
      | es       | Listo |
      | en       | Ready |
      | fr       | Ready |

  # ST-02: AC 3, 6
  @pending
  Scenario: The memory can't be read
    Given the game's memory can't be read
    And the Windows display language is "es"
    When the tool starts
    Then the player was told "No puedo leer la memoria del juego"
    And the player was not told "Listo"

  # ST-02: AC 5
  @pending
  Scenario: A new message interrupts the one being spoken
    Given the game's memory holds the ROM header
    And the Windows display language is "en"
    When the tool starts
    And the tool starts
    Then 2 messages were said
    And every message interrupted the previous one

  # ST-02: AC 6
  @pending
  Scenario Outline: Every message has a text in Spanish and in English
    Then the message "<message>" has a text in "es" and in "en"

    Examples:
      | message           |
      | Ready             |
      | MemoryUnreadable  |
      | SpeechUnavailable |

  # ST-02: AC 3
  @pending
  Scenario: Speech fails
    Given the game's memory holds the ROM header
    And the Windows display language is "en"
    And the speech can't speak
    When the tool starts
    Then the window shows "Can't speak: no speech available"
