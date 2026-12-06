Feature: Announcements
  When the tool starts it says, in the player's language, whether it can
  read the game's memory.

  # ST-02: AC 3, 6
  Scenario Outline: The memory can be read
    Given the game's memory holds the ROM header
    And the Windows display language is "<language>"
    When the tool starts
    Then the player hears "<text>"

    Examples:
      | language | text  |
      | es       | Listo |
      | en       | Ready |
      | fr       | Ready |

  # ST-02: AC 3, 6
  Scenario Outline: The memory can't be read
    Given the game's memory can't be read
    And the Windows display language is "<language>"
    When the tool starts
    Then the player hears "<text>"
    And the player doesn't hear "<ready>"

    Examples:
      | language | text                               | ready |
      | es       | No puedo leer la memoria del juego | Listo |
      | en       | Can't read the game's memory       | Ready |

  # ST-02: AC 5
  Scenario: A new message interrupts the one being spoken
    Given the game's memory holds the ROM header
    And the Windows display language is "en"
    When the tool starts
    And the tool starts
    Then the player heard 2 messages
    And every message interrupted the previous one

  # ST-02: core plan D4 (with no speech, the tool's window is the only output)
  Scenario Outline: Speech fails
    Given the game's memory holds the ROM header
    And the Windows display language is "<language>"
    And the speech can't speak
    When the tool starts
    Then the tool's window shows "<text>"

    Examples:
      | language | text                             |
      | es       | No puedo hablar: falta la voz    |
      | en       | Can't speak: no speech available |
