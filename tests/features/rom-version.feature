Feature: ROM version
  When the tool starts it recognises which ROM version the player has, from
  the game code and the revision in the ROM's header. With a supported one
  it says it is ready, naming the game and its language, in the ROM's
  language. With any other it says so and nothing else.

  # ST-03: AC 1, 2, 3, 4, 6
  @pending
  Scenario Outline: A supported ROM version is ready
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the Windows display language is "<language>"
    When the tool starts
    Then the player hears "Listo. Platino, español"
    And the player heard 1 message

    Examples:
      | language |
      | es       |
      | en       |
      | fr       |

  # ST-03: AC 1, 5, 6
  @pending
  Scenario Outline: A ROM version that isn't supported is said, and nothing else
    Given the game's memory holds a ROM header with game code "<code>" and revision <revision>
    And the Windows display language is "<language>"
    When the tool starts
    Then the player hears "<text>"
    And the player heard 1 message

    Examples:
      | code | revision | language | text                                          |
      | CPUE | 0        | es       | Versión no compatible: C P U E, revisión 0    |
      | CPUE | 0        | en       | Unsupported version: C P U E, revision 0      |
      | CPUE | 0        | fr       | Unsupported version: C P U E, revision 0      |
      | CPUS | 1        | es       | Versión no compatible: C P U S, revisión 1    |

  # ST-03: core plan D4 (a memory with no ROM header isn't an unsupported version)
  @pending
  Scenario: A memory that holds no ROM header is not a ROM version
    Given the game's memory holds no ROM header
    And the Windows display language is "es"
    When the tool starts
    Then the player hears "No puedo leer la memoria del juego"
    And the player heard 1 message
