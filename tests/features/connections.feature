Feature: Connections
  The player goes through the connections of the map they are on in the same list
  as its places, and hears where each one leads and the steps to cross it.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-25: AC 1, 2
  @pending
  Scenario Outline: Connections and places share one list, by distance
    Given the player is in Twinleaf Town, 4 steps left and 5 steps up from the door of the northeast house
    When the player presses the keys <keys> one after another
    Then the last thing the player hears is "<heard>"

    Examples:
      | keys    | heard                               |
      | L       | Ruta 201, 7 arriba                  |
      | L, L    | Casa 1, 4 a la derecha, 5 abajo     |
      | L, L, J | Ruta 201, 7 arriba                  |

  # ST-25: AC 1, 2
  @pending
  Scenario: K says the selected connection from where the player is now
    Given the player is in Twinleaf Town, 4 steps left and 5 steps up from the door of the northeast house
    And the player presses L
    When the player walks 6 steps up
    And the player presses K
    Then the last thing the player hears is "Ruta 201, 1 arriba"

  # ST-25: AC 1, 2
  @pending
  Scenario: The steps go to the nearest tile of the access
    Given the player is in Twinleaf Town, 1 step below the door of the player's house
    When the player presses the keys L, J one after another
    Then the last thing the player hears is "Ruta 201, 3 a la izquierda, 23 arriba"

  # ST-25: AC 1, 2
  @pending
  Scenario: After crossing, the way back is the nearest
    Given the player is in Twinleaf Town, at the edge with Route 201
    And the player presses L
    And the player has heard "Ruta 201, 1 arriba" 1 time
    When the player crosses to Route 201
    And the player presses K
    Then the last thing the player hears is "Pueblo Hojaverde, 1 abajo"

  # ST-25: AC 1
  @pending
  Scenario: A map with connections and no doors
    Given the player is on Route 202, at the edge with Jubilife City
    When the player presses L
    Then the last thing the player hears is "Ciudad Jubileo, 1 arriba"
    When the player presses L
    Then the player hears a place whose name is "Pueblo Arena"

  # ST-25: AC 3, 4
  @pending
  Scenario Outline: Separate accesses are numbered
    Given the player is on <map>, at the edge with <other map>, in the <access> access
    When the player presses L
    Then the last thing the player hears is "<heard>"

    Examples: from left to right
      | map           | other map            | access | heard                              |
      | Jubilife City | the south of Route 204 | first  | Ruta 204 sur, acceso 1, 1 arriba |
      | Jubilife City | the south of Route 204 | second | Ruta 204 sur, acceso 2, 1 arriba |

    Examples: from top to bottom, with gaps of one and two tiles
      | map       | other map        | access | heard                                  |
      | Route 201 | Verity Lakefront | first  | Orilla Veraz, acceso 1, 1 a la izquierda |
      | Route 201 | Verity Lakefront | second | Orilla Veraz, acceso 2, 1 a la izquierda |
      | Route 201 | Verity Lakefront | third  | Orilla Veraz, acceso 3, 1 a la izquierda |

  # ST-25: AC 3
  @pending
  Scenario: An access keeps its number wherever the player is
    Given the player is on Jubilife City, at the edge with the south of Route 204, in the second access
    And the player presses L
    And the player has heard "Ruta 204 sur, acceso 2, 1 arriba" 1 time
    When the player walks to the first access
    And the player presses K
    Then the player hears a place whose name is "Ruta 204 sur, acceso 2"

  # ST-25: AC 4
  @pending
  Scenario Outline: A route in two parts is heard with its part
    Given the player is on <map>, at the edge with <other map>
    When the player presses L
    Then the player hears a place whose name is "<name>"

    Examples:
      | map                    | other map              | name           |
      | the north of Route 212 | the south of Route 212 | Ruta 212 sur   |
      | the south of Route 212 | the north of Route 212 | Ruta 212 norte |
      | the south of Route 210 | the north of Route 210 | Ruta 210 norte |
      | Eterna City            | the north of Route 205 | Ruta 205 norte |
      | Eterna City            | the west of Route 211  | Ruta 211 oeste |
      | Celestic Town          | the east of Route 211  | Ruta 211 este  |

  # ST-25: AC 5
  @pending
  Scenario: A connection by water is heard
    Given the player is on Route 219, at the edge with Sandgem Town
    When the player goes through all the places with L
    Then the player has heard a place whose name starts with "Ruta 220"

  # ST-25: AC 6
  @pending
  Scenario: A person in the way doesn't hide a connection
    Given the player is in Twinleaf Town, 4 steps left and 5 steps up from the door of the northeast house
    And a person stands between the player and Route 201
    When the player presses L
    Then the last thing the player hears is "Ruta 201, 7 arriba"

  # ST-25: AC 3, 6
  @pending
  Scenario: An access the player can never reach isn't heard
    Given the player is on Route 216, at the edge with Route 217
    When the player presses L
    Then the last thing the player hears is "Ruta 217, 1 arriba"

  # ST-25: AC 7
  @pending
  Scenario: The way around Eterna Forest isn't taken for its entrance
    Given the player is on the south of Route 205, at the edge with the outside of Eterna Forest
    When the player presses L
    Then the last thing the player hears is "Exterior del Bosque Vetusto, 1 arriba"

  # ST-25: AC 10
  @pending
  Scenario Outline: A hidden path is heard once the game has opened it
    Given the player is on <map>, and the game hasn't opened <path>
    When the player goes through all the places with L
    Then the player hasn't heard a place whose name starts with "<name>"
    When the game opens <path>
    And the player goes through all the places with L
    Then the player has heard a place whose name starts with "<name>"

    Examples:
      | map       | path          | name          |
      | Route 214 | Spring Path   | Vía Manantial |
      | Route 224 | Seabreak Path | Vía Costera   |
