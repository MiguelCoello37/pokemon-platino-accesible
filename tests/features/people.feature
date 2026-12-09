@pending
Feature: People
  J, K and L go through the people of the map, and the Pokémon walking on it, in
  their own category, "Personas", and among everything else in "Todos".

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-35: AC 2, 3
  Scenario Outline: A person is heard with the steps to them and the way they look
    Given the map has a girl <where>, looking <way>, and no other person
    When the player presses the keys Shift+J, L one after another
    Then the last thing the player hears is "<heard>"

    Examples:
      | where                          | way   | heard                                               |
      | 3 steps left and 2 steps up    | right | Chica, 3 a la izquierda, 2 arriba, mirando a la derecha |
      | 1 step up                      | down  | Chica, 1 arriba, mirando abajo                      |
      | 4 steps right                  | up    | Chica, 4 a la derecha, mirando arriba               |
      | 2 steps down                   | left  | Chica, 2 abajo, mirando a la izquierda              |

  # ST-35: AC 1, 2
  Scenario Outline: People is the fourth category and the categories go round
    Given the player is in Twinleaf Town, 4 steps left and 5 steps up from the door of the northeast house
    And the map has a girl 2 steps up and a scientist 6 steps up
    When the player presses the keys <keys> one after another
    Then the last thing the player hears is "<heard>"

    Examples:
      | keys                               | heard         |
      | Shift+L, Shift+L, Shift+L          | Personas, 2   |
      | Shift+L, Shift+L, Shift+L, Shift+L | Todos, 7      |
      | Shift+J                            | Personas, 2   |
      | Shift+J, Shift+J                   | Lugares, 4    |

  # ST-35: AC 1
  Scenario: Everything has the people among the places and the connections
    Given the map has a Pokémon Center 2 steps up, a girl 4 steps up looking down, and a Poké Mart 6 steps up
    When the player presses the keys L, L, L one after another
    Then the player has heard, in this order, "Centro Pokémon, 2 arriba", "Chica, 4 arriba, mirando abajo" and "Tienda Pokémon, 6 arriba"

  # ST-35: AC 2
  Scenario Outline: A map with no people
    Given the map has a Pokémon Center 2 steps up and no person
    When the player presses the keys <keys> one after another
    Then the last thing the player hears is "<heard>"

    Examples:
      | keys       | heard            |
      | Shift+J    | Personas, 0      |
      | Shift+J, L | No hay personas  |
      | Shift+J, K | No hay personas  |
      | Shift+J, J | No hay personas  |

  # ST-35: AC 4
  Scenario Outline: L goes further away, J comes back, and both go round
    Given the map has a girl 2 steps up, a scientist 5 steps up and a hiker 9 steps up, all looking down
    When the player presses the keys <keys> one after another
    Then the last thing the player hears is "<heard>"

    Examples:
      | keys                | heard                                |
      | Shift+J, K          | Chica, 2 arriba, mirando abajo       |
      | Shift+J, L, L       | Científico, 5 arriba, mirando abajo  |
      | Shift+J, L, L, L, L | Chica, 2 arriba, mirando abajo       |
      | Shift+J, L, J       | Montañero, 9 arriba, mirando abajo   |

  # ST-35: AC 4
  Scenario: A person who walks stays selected
    Given the map has a girl 2 steps up, looking down, and a scientist 5 steps right
    And the player has pressed the keys Shift+J, L
    When the girl walks 4 steps up and turns to look left
    And the player presses K
    Then the last thing the player hears is "Chica, 6 arriba, mirando a la izquierda"

  # ST-35: AC 4
  Scenario: A selected person who leaves the map leaves none selected
    Given the map has a girl 2 steps up and a scientist 5 steps up, both looking down
    And the player has pressed the keys Shift+J, L
    When the girl leaves the map
    And the player presses K
    Then the last thing the player hears is "Científico, 5 arriba, mirando abajo"

  # ST-35: AC 2
  Scenario: A person the game doesn't show isn't heard
    Given the map has a girl 2 steps up, looking down, and a scientist 5 steps up the game doesn't show
    When the player presses Shift+J
    And the player presses L
    Then the player has heard "Personas, 1" 1 time
    And the last thing the player hears is "Chica, 2 arriba, mirando abajo"

  # ST-35: AC 2
  Scenario: People out of the screen are heard
    Given the map has a girl 30 steps up, looking down, and no other person
    When the player presses the keys Shift+J, L one after another
    Then the last thing the player hears is "Chica, 30 arriba, mirando abajo"

  # ST-35: AC 8
  Scenario: People with the same looks are numbered and keep their number
    Given the map has a girl 2 steps up and another girl 5 steps up, both looking down, and no other person
    When the player presses the keys Shift+J, L, L one after another
    And the player walks 6 steps right
    And the player presses the keys J, L one after another
    Then the player has heard, in this order, "Chica 2, 2 arriba, mirando abajo", "Chica 1, 5 arriba, mirando abajo", "Chica 2, 6 a la izquierda, 2 arriba, mirando abajo" and "Chica 1, 6 a la izquierda, 5 arriba, mirando abajo"

  # ST-35: AC 6
  Scenario Outline: The known characters are heard by their name
    Given the player is a <player>, and named their rival "Pepe"
    And the map has <character> 3 steps up, looking down, and no other person
    When the player presses the keys Shift+J, L one after another
    Then the last thing the player hears is "<heard>"

    Examples:
      | player | character           | heard                                    |
      | boy    | the rival           | Pepe, 3 arriba, mirando abajo            |
      | boy    | the player's mother | Mamá, 3 arriba, mirando abajo            |
      | boy    | Professor Rowan     | Profesor Serbal, 3 arriba, mirando abajo |
      | boy    | the assistant       | Maya, 3 arriba, mirando abajo            |
      | girl   | the assistant       | León, 3 arriba, mirando abajo            |

  # ST-35: AC 5, 6
  Scenario Outline: Beyond Jubilife City a person is heard as a person
    Given the player is on Route 205, with <character> 3 steps up, looking down, and no other person
    When the player presses the keys Shift+J, L one after another
    Then the last thing the player hears is "<heard>"

    Examples:
      | character       | heard                                    |
      | a girl          | Persona, 3 arriba, mirando abajo         |
      | Professor Rowan | Profesor Serbal, 3 arriba, mirando abajo |

  # ST-35: AC 7
  Scenario: A Pokémon is heard by its species
    Given the map has a Psyduck 4 steps up, looking down, and no other person
    When the player presses the keys Shift+J, L one after another
    Then the last thing the player hears is "Psyduck, 4 arriba, mirando abajo"

  # ST-35: AC 9
  Scenario: Outside the overworld the people aren't heard
    Given the map has a girl 2 steps up, looking down
    And the player has pressed the keys Shift+J, L
    And a battle has started
    When the player presses K
    Then the last thing the player hears is "Ahora no"
