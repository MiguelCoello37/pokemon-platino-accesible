Feature: Places
  The player goes through the places of the map they are on, and hears the name
  of each one and the steps to its door. The texts of the game here are
  invented: the game's own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-19: AC 1
  Scenario Outline: A place is heard with the steps to its door
    Given the only place of the map is a Pokémon Center whose door is <door>
    When the player presses L
    Then the last thing the player hears is "<heard>"

    Examples:
      | door                        | heard                                      |
      | 5 steps left and 3 steps up | Centro Pokémon, 5 a la izquierda, 3 arriba |
      | 1 step right and 2 steps down | Centro Pokémon, 1 a la derecha, 2 abajo  |
      | 4 steps up                  | Centro Pokémon, 4 arriba                   |
      | 6 steps right               | Centro Pokémon, 6 a la derecha             |
      | where the player stands     | Centro Pokémon, aquí                       |

  # ST-19: AC 1, 11
  Scenario Outline: A place interrupts what is being spoken
    Given the only place of the map is a Pokémon Center whose door is 4 steps up
    And the player is still hearing the page "Hoy hace sol"
    When the player presses <key>
    Then "Centro Pokémon, 4 arriba" interrupts "Hoy hace sol"

    Examples:
      | key |
      | J   |
      | K   |
      | L   |

  # ST-19: AC 1
  Scenario: Holding L moves one place
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    And the player presses L
    When the player presses L and keeps holding it
    Then the last thing the player hears is "Tienda Pokémon, 5 arriba"

  # ST-19: AC 2
  # ST-25: AC 1
  Scenario Outline: A map with no places
    Given the map has no places
    When the player presses <key>
    Then the last thing the player hears is "No hay lugares"

    Examples:
      | key |
      | J   |
      | K   |
      | L   |

  # ST-19: AC 2, 3
  Scenario Outline: With no place selected, any key says the nearest one
    Given the map has a Poké Mart 40 steps up and a Pokémon Center 30 steps up
    When the player presses <key>
    Then the last thing the player hears is "Centro Pokémon, 30 arriba"

    Examples:
      | key |
      | J   |
      | K   |
      | L   |

  # ST-19: AC 4
  Scenario Outline: L goes further away, J comes back, and both go round
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    When the player presses the keys <keys> one after another
    Then the last thing the player hears is "<heard>"

    Examples: one step
      | keys    | heard                    |
      | L, L    | Tienda Pokémon, 5 arriba |
      | L, L, L | Casa, 9 arriba           |
      | L, L, J | Centro Pokémon, 2 arriba |

    Examples: going round
      | keys       | heard                    |
      | L, L, L, L | Centro Pokémon, 2 arriba |
      | L, J       | Casa, 9 arriba           |

  # ST-19: AC 4
  Scenario: The order follows the player
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    And the player presses the keys L, L, L one after another
    And the player has heard "Casa, 9 arriba" 1 time
    When the player walks 8 steps up
    And the player presses L
    Then the last thing the player hears is "Tienda Pokémon, 3 abajo"

  # ST-19: AC 3
  Scenario Outline: The steps are counted along the way, not across
    Given the map has a Poké Mart 5 steps right and 5 steps up and a Pokémon Center 8 steps up
    When the player presses the keys <keys> one after another
    Then the last thing the player hears is "<heard>"

    Examples:
      | keys | heard                                    |
      | L    | Centro Pokémon, 8 arriba                 |
      | L, L | Tienda Pokémon, 5 a la derecha, 5 arriba |

  # ST-19: AC 4, 5
  Scenario Outline: Walking next to another place keeps the selected one
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    And the player presses the keys L, L, L one after another
    And the player has heard "Casa, 9 arriba" 1 time
    When the player walks 6 steps up, one by one
    And the player presses <key>
    Then the last thing the player hears is "<heard>"

    Examples: the order is now the Poké Mart, the house and the Pokémon Center
      | key | heard                   |
      | K   | Casa, 3 arriba          |
      | J   | Tienda Pokémon, 1 abajo |
      | L   | Centro Pokémon, 4 abajo |

  # ST-19: AC 5
  Scenario: K says the selected place from where the player is now
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    And the player presses the keys L, L one after another
    When the player walks 1 step up
    And the player presses K
    Then the last thing the player hears is "Tienda Pokémon, 4 arriba"

  # ST-19: AC 5
  Scenario: Changing map leaves no place selected
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    And the player presses the keys L, L one after another
    When the player goes to a map with a house 3 steps up and a Poké Mart 7 steps up
    And the player presses K
    Then the last thing the player hears is "Casa, 3 arriba"

  # ST-19: AC 5
  Scenario: Coming back to a map leaves no place selected
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    And the player presses the keys L, L one after another
    And the player has heard "Tienda Pokémon, 5 arriba" 1 time
    When the player goes to a map with a house 3 steps up and a Poké Mart 7 steps up
    And the player goes back to the first map
    And the player presses K
    Then the last thing the player hears is "Centro Pokémon, 2 arriba"

  # ST-19: AC 5
  Scenario: A selected place that stops being one leaves none selected
    Given the map has a Pokémon Center 2 steps up and a Poké Mart 5 steps up
    And the player presses the keys L, L one after another
    And the player has heard "Tienda Pokémon, 5 arriba" 1 time
    When the game moves the door of the Poké Mart onto a door that is out of use
    And the player presses K
    Then the last thing the player hears is "Centro Pokémon, 2 arriba"

  # ST-19: AC 6, 11
  Scenario: T says what is on screen, not the place
    Given the only place of the map is a house whose door is 4 steps up
    And the player has heard the page "Hoy hace sol" start
    And the player presses L
    And the player has heard "Casa, 4 arriba" 1 time
    When the player presses T
    Then the player has heard "Hoy hace sol" 2 times
    And the player has heard "Casa, 4 arriba" 1 time

  # ST-19: AC 6
  Scenario: T says nothing of a place with nothing on screen
    Given the only place of the map is a house whose door is 4 steps up
    And the player presses L
    And the player has heard "Casa, 4 arriba" 1 time
    When the player presses T
    Then the player has heard "Casa, 4 arriba" 1 time

  # ST-19: AC 7, 8
  Scenario Outline: The buildings of Twinleaf Town have their names
    Given the player named their rival "Barry"
    And the player is in Twinleaf Town, 1 step below the door of <building>
    When the player presses L
    Then the last thing the player hears is "<heard>"

    Examples:
      | building            | heard                   |
      | the player's house  | Tu casa, 1 arriba       |
      | the rival's house   | Casa de Barry, 1 arriba |
      | the northeast house | Casa 1, 1 arriba        |
      | the southwest house | Casa 2, 1 arriba        |

  # ST-19: AC 8
  Scenario: A house keeps its number wherever the player is
    Given the player is in Twinleaf Town, 1 step below the door of the southwest house
    And the player presses L
    And the player has heard "Casa 2, 1 arriba" 1 time
    When the player walks to 1 step below the door of the northeast house
    And the player presses K
    Then the last thing the player hears is "Casa 2, 10 a la izquierda, 9 abajo"

  # ST-19: AC 8
  Scenario: A name that isn't repeated has no number
    Given the map has a house 3 steps up and a Poké Mart 7 steps up
    When the player presses L
    Then the last thing the player hears is "Casa, 3 arriba"

  # ST-19: AC 9
  Scenario Outline: Two doors to the same place are one place
    Given the map has a Pokémon Center 2 steps up and a house with <doors>
    When the player presses the keys <keys> one after another
    Then the last thing the player hears is "<heard>"

    Examples:
      | doors                             | keys    | heard                    |
      | doors 6 steps up and 9 steps up   | L, L    | Casa, 6 arriba           |
      | doors 6 steps up and 9 steps up   | L, L, L | Centro Pokémon, 2 arriba |
      | two doors on the spot 6 steps up  | L, L, L | Centro Pokémon, 2 arriba |

  # ST-19: AC 8, 9
  # ST-46: AC 2, 4, 5
  Scenario Outline: Separate ways are numbered, and exits that come out together are one
    Given the player is in <area>, where <way> is 2 steps up and is the nearest
    When the player presses L
    Then the player hears a place named "<name>" 2 steps up

    Examples: exits of a building
      | area                                    | way                        | name                  |
      | the ground floor of the Pokétch Company | the west exit              | Salida                |
      | the ground floor of the Pokétch Company | the east exit              | Salida                |
      | the south gate of Cycling Road          | the exit on the north side | Salida a la ruta 206 and its number |

    Examples: caves and meadows
      | area           | way                                | name                           |
      | Wayward Cave   | the west exit                      | Salida a la ruta 206 and its number |
      | Route 206      | the west entrance of Wayward Cave  | Cueva Extravío and its number |
      | Floaroma Town  | the north entrance of the meadow   | Prado Aromaflor and its number |

  # ST-19: AC 8, 9
  Scenario: Each separate staircase is a place
    Given the player is on the ground floor of Victory Road
    When the player goes through all the places with L
    Then the only stairs up the player has heard are "Escaleras de subida 1", "Escaleras de subida 2" and "Escaleras de subida 3"

  # ST-19: AC 9
  Scenario: A door the player can never reach isn't a place
    Given the player is in Jubilife City
    When the player goes through all the places with L
    Then the player has heard a place whose name starts with "Centro Pokémon"
    And the player hasn't heard a place at the doors of the two unused houses

  # ST-61: AC 1
  @pending
  Scenario Outline: A building with a locked door is a place
    Given the player is 1 step below the locked door of <building>
    When the player presses L
    Then the last thing the player hears is "<heard>"

    Examples:
      | building                               | heard                   |
      | the Valley Windworks                   | Valle Eólico, 1 arriba  |
      | the inn of Canalave City               | Taberna Bahía, 1 arriba |
      | the battleground of the Survival Area  | Café Revancha, 1 arriba |

  # ST-61: AC 3
  @pending
  Scenario: A door that is opened stays the same place
    Given the player is 1 step below the locked door of the Valley Windworks
    And the player has pressed L
    When the door is opened
    And the player presses K
    Then the player has heard "Valle Eólico, 1 arriba" twice

  # ST-19: AC 10
  Scenario Outline: Indoors, the exit, the stairs and the lift are places
    Given the player is on <floor>, where <door> is 2 steps up and is the nearest
    When the player presses L
    Then the last thing the player hears is "<heard>"

    Examples:
      | floor                                | door                     | heard                         |
      | the ground floor of the player's house | the door to the street | Salida, 2 arriba              |
      | the ground floor of the player's house | the stairs             | Escaleras de subida, 2 arriba |
      | the top floor of the player's house  | the stairs               | Escaleras de bajada, 2 arriba |
      | the ground floor of the TV station   | the lift                 | Ascensor, 2 arriba            |
      | the ground floor of a two-floor house in Oreburgh City | the stairs | Escaleras de subida, 2 arriba |

  # ST-19: AC 6, 11
  Scenario: The places are heard with the start menu open
    Given the only place of the map is a house whose door is 4 steps up
    And the start menu appears with the options "Mapa", "Mochila", "Ajustes" and "Volver", with "Mapa" selected
    When the player presses L
    Then "Casa, 4 arriba" interrupts "Mapa"
    When the player presses T
    Then the last thing the player hears is "Mapa"

  # ST-19: AC 11
  Scenario Outline: Outside the overworld the keys say it isn't the moment
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    And the player presses the keys L, L one after another
    When the game goes to <screen>
    And the player presses <key>
    Then the last thing the player hears is "Ahora no"
    When the game goes back to the same map
    And the player presses K
    Then the last thing the player hears is "Tienda Pokémon, 5 arriba"

    Examples:
      | screen   | key |
      | a battle | J   |
      | a battle | K   |
      | the Bag  | L   |

  # ST-19: AC 12
  Scenario: The keys say the memory can't be read
    Given the only place of the map is a house whose door is 4 steps up
    And the player presses L
    And the game's memory can't be read
    When the player presses L
    Then "No puedo leer la memoria del juego" interrupts "Casa, 4 arriba"

  # ST-19: AC 12
  Scenario: The keys say nothing with a ROM version that isn't supported
    Given the map has no places
    And the player presses L
    And the player has heard "No hay lugares" 1 time
    And the game's memory holds a ROM header with game code "CPUE" and revision 0
    And the tool has started
    When the player presses L
    Then the player has heard "No hay lugares" 1 time
    And the player doesn't hear "Ahora no"

  # ST-19: AC 8, 14
  @deprecated
  Scenario Outline: Beyond Jubilife City the names are generic
    Given the player is in Oreburgh City, 1 step below the door of <place>
    When the player presses L
    Then the player hears a place named "<name>" 1 step up

    Examples:
      | place              | name                    |
      | the Pokémon Center | Centro Pokémon          |
      | the Poké Mart      | Tienda Pokémon          |
      | the museum         | Edificio and its number |
      | Oreburgh Mine      | Cueva                   |

  # ST-19: AC 7
  Scenario Outline: The assistant's house has the name on its mailbox
    Given the player is a <player>
    And the player is in Sandgem Town, 1 step below the door of the assistant's house
    When the player presses L
    Then the last thing the player hears is "<heard>"

    Examples:
      | player | heard                   |
      | boy    | Casa de Maya, 1 arriba  |
      | girl   | Casa de León, 1 arriba  |

  # ST-19: AC 14
  Scenario: A forest beyond Jubilife City has its name
    Given the player is on the south of Route 205, 1 step below the entrance of Eterna Forest
    When the player presses L
    Then the last thing the player hears is "Bosque Vetusto, 1 arriba"

  # ST-19: AC 10, 16
  Scenario Outline: A room on the same floor is a place, and so is the way back
    Given the player is in <room>, where <door> is 2 steps up and is the nearest
    When the player presses L
    Then the player hears a place named "<name>" 2 steps up

    Examples: rooms with a name
      | room                                       | door                           | name                     |
      | the second floor of the TV station         | the door to the gallery        | Galería                  |
      | the gallery of the TV station              | the way back                   | Salida a Jubileo TV      |
      | the top floor of Sandgem's Pokémon Center  | the door to the Union Room     | Sala Unión               |
      | the top floor of Oreburgh's Pokémon Center | the door to the Union Room     | Sala Unión               |
      | the Union Room                             | the way back                   | Salida al Centro Pokémon |
      | the lift of the TV station                 | the way out                    | Salida                   |

    Examples: rooms beyond Jubilife City
      | room                              | door                        | name                  |
      | the hall of the Old Chateau       | the door to the dining area | Puerta and its number |
      | the dining area of the Old Chateau | the way back               | Puerta                |

  # ST-19: AC 8, 17
  # ST-46: AC 5
  Scenario Outline: Inside caves and forests, the ways out and on are places
    Given the player is in <area>, where <way> is 2 steps up and is the nearest
    When the player presses L
    Then the player hears a place named "<name>" 2 steps up

    Examples:
      | area                                | way                          | name                        |
      | Lake Verity                         | the way to the lakefront     | Salida                      |
      | Eterna Forest                       | the way to the south         | Salida a la ruta 205 sur |
      | the ground floor of Oreburgh Gate   | the stairs                   | Escaleras de bajada         |
      | the basement of Oreburgh Gate       | the stairs                   | Escaleras de subida         |
      | the tunnel room of Mt. Coronet      | the way to the north room    | Paso                        |
      | the ground floor of Oreburgh Gate   | the way to Route 203         | Salida a la ruta 203        |
      | the ground floor of Oreburgh Gate   | the way to Oreburgh City     | Salida a Ciudad Pirita      |
      | Ravaged Path                        | the way to Route 204's north | Salida a la ruta 204 norte  |
      | Ravaged Path                        | the way to Route 204's south | Salida a la ruta 204 sur    |

  # ST-19: AC 18
  Scenario Outline: The gate to Route 218 says where it leads
    Given the player is in <area>, where <way> is 2 steps up and is the nearest
    When the player presses L
    Then the player hears a place named "<name>" 2 steps up

    Examples:
      | area                  | way                      | name                     |
      | Jubilife City         | the gate to Route 218    | Caseta a la ruta 218     |
      | Route 218             | the gate to Jubilife City | Caseta a Ciudad Jubileo |
      | the gate to Route 218 | the way to the route     | Salida a la ruta 218     |
      | the gate to Route 218 | the way to the city      | Salida a Ciudad Jubileo  |

  # ST-46: AC 1, 2
  Scenario Outline: Beyond Jubilife City a place has the name the game gives it
    Given the player is in Oreburgh City, 1 step below the door of <place>
    When the player presses L
    Then the player hears a place named "<name>" 1 step up

    Examples:
      | place              | name                  |
      | the Pokémon Center | Centro Pokémon        |
      | the Poké Mart      | Tienda Pokémon        |
      | the gym            | Gimnasio Pokémon      |
      | the museum         | Museo Minero          |
      | Oreburgh Mine      | Mina Pirita           |
      | an anonymous house | Casa and its number   |

  # ST-46: AC 4
  Scenario Outline: Gates all over the game say where they lead
    Given the player is in <area>, where <way> is 2 steps up and is the nearest
    When the player presses L
    Then the player hears a place named "<name>" 2 steps up

    Examples:
      | area                  | way                        | name                     |
      | Hearthome City        | the gate to Route 208      | Caseta a la ruta 208     |
      | Route 208             | the gate to Hearthome City | Caseta a Ciudad Corazón  |
      | the gate to Route 208 | the way to the route       | Salida a la ruta 208     |
      | the gate to Route 208 | the way to the city        | Salida a Ciudad Corazón  |

  # ST-46: AC 3, 5
  Scenario Outline: Ways out that come out at different places say where they lead
    Given the player is in <area>, where <way> is 2 steps up and is the nearest
    When the player presses L
    Then the player hears a place named "<name>" 2 steps up

    Examples:
      | area                          | way                     | name                 |
      | the south room of Mt. Coronet | the way to Route 207    | Salida a la ruta 207 |
      | the south room of Mt. Coronet | the way to Route 208    | Salida a la ruta 208 |
