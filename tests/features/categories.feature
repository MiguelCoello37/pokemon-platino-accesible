Feature: Categories
  The player chooses what J, K and L go through: everything, only the connections
  or only the places of the map.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-26: AC 1, 2, 3
  # ST-35: AC 1, 9
  Scenario Outline: Shift+L and Shift+J go through the categories and go round
    Given the player is in Twinleaf Town, 4 steps left and 5 steps up from the door of the northeast house
    When the player presses the keys <keys> one after another
    Then the last thing the player hears is "<heard>"

    Examples: forward
      | keys             | heard         |
      | Shift+L          | Conexiones, 1 |
      | Shift+L, Shift+L | Lugares, 4    |

    Examples: back
      | keys                      | heard         |
      | Shift+L, Shift+J          | Todos, 5      |
      | Shift+J, Shift+L          | Todos, 5      |
      | Shift+L, Shift+L, Shift+J | Conexiones, 1 |

  # ST-26: AC 2, 3
  Scenario Outline: Shift+K says the current category without changing it
    Given the player is in Twinleaf Town, 4 steps left and 5 steps up from the door of the northeast house
    When the player presses the keys <keys> one after another
    Then the last thing the player hears is "<heard>"

    Examples:
      | keys                      | heard         |
      | Shift+K                   | Todos, 5      |
      | Shift+K, Shift+K          | Todos, 5      |
      | Shift+L, Shift+K          | Conexiones, 1 |
      | Shift+L, Shift+K, Shift+L | Lugares, 4    |

  # ST-26: AC 3
  Scenario: Each access counts as one connection
    Given the player is on Jubilife City, at the edge with the south of Route 204, in the first access
    When the player presses Shift+L
    Then the last thing the player hears is "Conexiones, 4"

  # ST-26: AC 4
  # ST-35: AC 1, 9
  Scenario Outline: J, K and L stay in the category
    Given the player is in Twinleaf Town, 4 steps left and 5 steps up from the door of the northeast house
    When the player presses the keys <keys> one after another
    Then the last thing the player hears is "<heard>"

    Examples: only the connections
      | keys          | heard              |
      | Shift+L, L    | Ruta 201, 7 arriba |
      | Shift+L, L, L | Ruta 201, 7 arriba |
      | Shift+L, L, J | Ruta 201, 7 arriba |

    Examples: only the places
      | keys                   | heard                           |
      | Shift+L, Shift+L, J             | Casa 1, 4 a la derecha, 5 abajo |
      | Shift+L, Shift+L, K             | Casa 1, 4 a la derecha, 5 abajo |
      | Shift+L, Shift+L, L             | Casa 1, 4 a la derecha, 5 abajo |
      | Shift+L, Shift+L, L, L, L, L, L | Casa 1, 4 a la derecha, 5 abajo |

  # ST-26: AC 4
  # ST-35: AC 1, 9
  Scenario Outline: Indoors, the places have the exit and the stairs
    Given the player is on the ground floor of the player's house, where <door> is 2 steps up and is the nearest
    When the player presses the keys Shift+L, Shift+L, L one after another
    Then the player has heard "Lugares, 2" 1 time
    And the last thing the player hears is "<heard>"

    Examples:
      | door                   | heard                         |
      | the door to the street | Salida, 2 arriba              |
      | the stairs             | Escaleras de subida, 2 arriba |

  # ST-26: AC 5
  Scenario Outline: An empty category is heard, and its keys say there is nothing
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    When the player presses Shift+L
    Then the last thing the player hears is "Conexiones, 0"
    When the player presses <key>
    Then the last thing the player hears is "No hay conexiones"

    Examples:
      | key |
      | J   |
      | K   |
      | L   |

  # ST-26: AC 5
  # ST-35: AC 1, 9
  Scenario: A map with connections and no places
    Given the player is on Route 202, at the edge with Jubilife City
    When the player presses the keys Shift+L, Shift+L one after another
    Then the last thing the player hears is "Lugares, 0"
    When the player presses L
    Then the last thing the player hears is "No hay lugares"

  # ST-26: AC 6
  # ST-35: AC 1, 9
  Scenario: Changing category starts again from the nearest
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    And the player presses the keys L, L, L one after another
    And the player has heard "Casa, 9 arriba" 1 time
    When the player presses the keys Shift+L, Shift+L one after another
    Then the last thing the player hears is "Lugares, 3"
    When the player presses K
    Then the last thing the player hears is "Centro Pokémon, 2 arriba"

  # ST-26: AC 6
  Scenario: Shift+K keeps what is selected
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    And the player presses the keys L, L one after another
    When the player presses Shift+K
    Then the last thing the player hears is "Todos, 3"
    When the player presses K
    Then the last thing the player hears is "Tienda Pokémon, 5 arriba"

  # ST-26: AC 7
  Scenario: Changing map keeps the category
    Given the player is in Twinleaf Town, 4 steps left and 5 steps up from the door of the northeast house
    And the player presses Shift+L
    And the player has heard "Conexiones, 1" 1 time
    When the player goes to a map with a house 3 steps up and a Poké Mart 7 steps up
    And the player presses L
    Then the last thing the player hears is "No hay conexiones"

  # ST-26: AC 7
  Scenario: The tool starts with everything
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    And the player presses Shift+L
    And the player has heard "Conexiones, 0" 1 time
    And the tool has started
    When the player presses Shift+K
    Then the last thing the player hears is "Todos, 3"

  # ST-26: AC 8
  # ST-35: AC 1, 9
  Scenario Outline: A category interrupts what is being spoken
    Given the only place of the map is a Pokémon Center whose door is 4 steps up
    And the player has chosen the category "<from>"
    And the player is still hearing the page "Hoy hace sol"
    When the player presses <key>
    Then "<heard>" interrupts "Hoy hace sol"

    Examples:
      | from    | key     | heard         |
      | Todos   | Shift+K | Todos, 1      |
      | Todos   | Shift+L | Conexiones, 0 |
      | Lugares | Shift+J | Conexiones, 0 |

  # ST-26: AC 8
  Scenario: Holding Shift+L moves one category
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    When the player presses Shift+L and keeps holding it
    Then the last thing the player hears is "Conexiones, 0"

  # ST-26: AC 8, 9
  # ST-35: AC 1, 9
  Scenario: The categories are heard with the start menu open, and T doesn't say them
    Given the only place of the map is a house whose door is 4 steps up
    And the player has chosen the category "Lugares"
    And the start menu appears with the options "Mapa", "Mochila", "Ajustes" and "Volver", with "Mapa" selected
    When the player presses Shift+K
    Then "Lugares, 1" interrupts "Mapa"
    When the player presses T
    Then the last thing the player hears is "Mapa"

  # ST-26: AC 9
  Scenario Outline: Outside the overworld the category doesn't change
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    And the player presses the keys L, L one after another
    When the game goes to <screen>
    And the player presses <key>
    Then the last thing the player hears is "Ahora no"
    When the game goes back to the same map
    And the player presses K
    Then the last thing the player hears is "Tienda Pokémon, 5 arriba"
    When the player presses Shift+K
    Then the last thing the player hears is "Todos, 3"

    Examples:
      | screen   | key     |
      | a battle | Shift+J |
      | a battle | Shift+K |
      | the Bag  | Shift+L |

  # ST-26: AC 10
  # ST-35: AC 1, 9
  Scenario: The category keys say the memory can't be read
    Given the only place of the map is a house whose door is 4 steps up
    And the player has chosen the category "Lugares"
    And the game's memory can't be read
    When the player presses Shift+J
    Then "No puedo leer la memoria del juego" interrupts "Lugares, 1"

  # ST-26: AC 10
  Scenario: The category keys say nothing with a ROM version that isn't supported
    Given the map has no places
    And the player presses Shift+K
    And the player has heard "Todos, 0" 1 time
    And the game's memory holds a ROM header with game code "CPUE" and revision 0
    And the tool has started
    When the player presses Shift+K
    Then the player has heard "Todos, 0" 1 time
    And the player doesn't hear "Ahora no"
