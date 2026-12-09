@pending
Feature: Berry patches
  J, K and L go through the patches of soft soil of the map, in their own
  category, "Bayas", and among everything else in "Todos", each heard by
  whether it is empty, growing or has berries to pick.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player has chosen the category "Bayas"

  # ST-39: AC 2, 3
  Scenario Outline: A berry patch is heard by how it is and the steps to it
    Given the map has a berry patch <state> <where> and no other berry patch
    When the player presses L
    Then the last thing the player hears is "<heard>"

    Examples:
      | state             | where                       | heard                                          |
      | with nothing      | 3 steps left and 2 steps up | Tierra blanda, 3 a la izquierda, 2 arriba      |
      | with a sprout     | 1 step up                   | Bayas creciendo, 1 arriba                      |
      | in flower         | 1 step up                   | Bayas creciendo, 1 arriba                      |
      | with berries      | 4 steps right               | Bayas para recoger, 4 a la derecha             |

  # ST-39: AC 1, 2
  Scenario Outline: Berries come right after the signs, and everything counts them
    Given the map has a Pokémon Center 2 steps up, a berry patch with nothing 4 steps up, a berry patch with berries 5 steps up, and nothing else
    And the player has chosen the category "<from>"
    When the player presses <key>
    Then the last thing the player hears is "<heard>"

    Examples:
      | from     | key     | heard       |
      | Carteles | Shift+L | Bayas, 2    |
      | Bayas    | Shift+J | Carteles, 0 |
      | Todos    | Shift+K | Todos, 3    |

  # ST-39: AC 1
  Scenario: Everything has the berry patches among the rest
    Given the player has chosen the category "Todos"
    And the map has a Pokémon Center 2 steps up, a berry patch with berries 4 steps up, and a Poké Ball 6 steps up
    When the player presses the keys L, L, L one after another
    Then the player has heard, in this order, "Centro Pokémon, 2 arriba", "Bayas para recoger, 4 arriba" and "Poké Ball, 6 arriba"

  # ST-39: AC 2
  Scenario Outline: A map with no berry patches
    Given the map has a Pokémon Center 2 steps up and no berry patch
    When the player presses <key>
    Then the last thing the player hears is "<heard>"

    Examples:
      | key     | heard        |
      | Shift+K | Bayas, 0     |
      | L       | No hay bayas |
      | K       | No hay bayas |
      | J       | No hay bayas |

  # ST-39: AC 2
  Scenario: Berry patches out of the screen are heard
    Given the map has a berry patch with berries 30 steps up and no other berry patch
    When the player presses L
    Then the last thing the player hears is "Bayas para recoger, 30 arriba"

  # ST-39: AC 3, 4
  Scenario: A plant in dry soil is heard as dry
    Given the map has a berry patch with a sprout in dry soil 1 step up and a berry patch with nothing 3 steps up, and no other berry patch
    When the player presses the keys L, L one after another
    Then the player has heard, in this order, "Bayas creciendo 2, seca, 1 arriba" and "Tierra blanda 1, 3 arriba"

  # ST-39: AC 4
  Scenario: Berry patches are numbered whatever their state
    Given the map has a berry patch with nothing 2 steps up and a berry patch with berries 5 steps up, and no other berry patch
    When the player presses the keys L, L one after another
    Then the player has heard, in this order, "Tierra blanda 2, 2 arriba" and "Bayas para recoger 1, 5 arriba"

  # ST-39: AC 5
  Scenario: Picking the berries of the selected patch keeps it selected
    Given the map has a berry patch with berries 1 step up and a berry patch with nothing 5 steps up, and no other berry patch
    And the player has pressed L
    When the player picks the berries 1 step up
    And the player presses K
    Then the last thing the player hears is "Tierra blanda 2, 1 arriba"

  # ST-39: AC 6
  Scenario: Outside the overworld the berry patches aren't heard
    Given the map has a berry patch with berries 2 steps up
    And the player has pressed L
    And a battle has started
    When the player presses K
    Then the last thing the player hears is "Ahora no"
