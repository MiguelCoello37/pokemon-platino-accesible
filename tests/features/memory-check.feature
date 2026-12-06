Feature: Memory check
  When the tool starts, the core reads the game's memory once and says
  whether it can.

  # ST-01: AC 3
  @pending
  Scenario: The memory can be read
    Given the game's memory holds the ROM header
    When the memory check runs
    Then the player hears "Ready"

  # ST-01: AC 3
  @pending
  Scenario: The memory can't be read
    Given the game's memory can't be read
    When the memory check runs
    Then the player hears "MemoryUnreadable"
