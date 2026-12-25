Feature: The region map
  The player hears the square under the cursor of the region map, finds a place in it with
  J, K and L, and has the cursor taken there. The game's sentences here are invented: its own
  text never enters the repository.

  The squares are given by their column, from left to right, and their row, from top to bottom.
  A square not listed has no name.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the region map has these squares:
      | column | row | name            | kind  | can be flown to |
      | 21     | 18  | Ciudad Rocavelo | city  | yes             |
      | 22     | 18  | Ciudad Rocavelo | city  | yes             |
      | 18     | 18  | Ruta 215        | route | no              |
      | 19     | 18  | Ruta 215        | route | no              |
      | 20     | 18  | Ruta 215        | route | no              |
      | 14     | 21  | Ciudad Corazón  | city  | yes             |
      | 26     | 24  | Ciudad Marina   | city  | no              |
      | 22     | 23  | Lago Valor      | other | no              |
    And the game's question in Fly's map is "¿A qué ciudad vas?"
    And the player is in the square 21, 18

  @pending
  Rule: The cursor

    # ST-75: AC 1, 2
    Scenario Outline: The region map says where the player is when it appears
      When <map> appears
      And time passes and the player presses nothing
      Then the last thing the player hears is "<heard>"
      And the player has heard "<heard>" 1 time

      Examples:
        | map                 | heard                                           |
        | Fly's map           | ¿A qué ciudad vas? Ciudad Rocavelo, estás aquí  |
        | the Map of the Bag  | Ciudad Rocavelo, estás aquí                     |
        | the map on the wall | Ciudad Rocavelo, estás aquí                     |

    # ST-75: AC 2
    Scenario: Where the player is has no name
      Given the player is in the square 12, 10
      When the Map of the Bag appears
      Then the last thing the player hears is "Estás aquí"

    # ST-75: AC 3
    Scenario Outline: A city not visited yet is heard so in the three maps
      Given <map> appears
      When the cursor moves to the square 26, 24
      Then the last thing the player hears is "Ciudad Marina, sin visitar"

      Examples:
        | map                 |
        | Fly's map           |
        | the Map of the Bag  |
        | the map on the wall |

    # ST-75: AC 3, 4
    Scenario: The square of Route 221 that can be flown to says so
      Given the region map also has these squares:
        | column | row | name     | kind  | can be flown to |
        | 8      | 28  | Ruta 221 | route | no              |
        | 9      | 28  | Ruta 221 | route | yes             |
      And Fly's map appears
      When the cursor moves to the square 8, 28
      Then the last thing the player hears is "Ruta 221"
      When the cursor moves to the square 9, 28
      Then the last thing the player hears is "Ruta 221, puedes volar"

    # ST-75: AC 4
    Scenario: Moving the cursor says the new square
      Given the Map of the Bag appears
      And the player is still hearing "Ciudad Rocavelo, estás aquí"
      When the player presses left and the cursor moves to the square 20, 18
      Then "Ruta 215" interrupts "Ciudad Rocavelo, estás aquí"

    # ST-75: AC 4, 7
    Scenario: The squares of one place are heard once
      Given the Map of the Bag appears
      When the player holds left and the cursor goes through the squares 20, 18 and 19, 18 to 18, 18
      Then the player has heard "Ruta 215" 1 time
      And the last thing the player hears is "Ruta 215"

    # ST-75: AC 2, 4
    Scenario: Coming back to where the player is says so
      Given the Map of the Bag appears
      When the cursor moves to the square 22, 18
      Then the last thing the player hears is "Ciudad Rocavelo"
      When the cursor moves to the square 21, 18
      Then the last thing the player hears is "Ciudad Rocavelo, estás aquí"

    # ST-75: AC 5
    Scenario: A square with no name stops what was being spoken
      Given the Map of the Bag appears
      And the player is still hearing "Ciudad Rocavelo, estás aquí"
      When the player presses up and the cursor moves to the square 21, 17
      Then what the player was hearing stops
      And the last thing the player hears is "Ciudad Rocavelo, estás aquí"

    # ST-75: AC 5
    Scenario: After a gap the same place is heard again
      Given the Map of the Bag appears
      And the cursor moves to the square 20, 18
      When the cursor moves to the square 20, 17
      And the cursor moves to the square 19, 18
      Then the player has heard "Ruta 215" 2 times

    # ST-75: AC 5
    Scenario: A place not on the map yet has no name
      Given the region map also has the square 23, 21 of "Senda Oculta", which the game hasn't put on the map yet
      And the Map of the Bag appears
      And the player is still hearing "Ciudad Rocavelo, estás aquí"
      When the cursor moves to the square 23, 21
      Then what the player was hearing stops
      And the player has not heard "Senda Oculta"

    # ST-75: AC 6
    Scenario: A press at the edge of the region map says nothing
      Given the region map also has these squares:
        | column | row | name        | kind | can be flown to |
        | 28     | 18  | Ciudad Cabo | city | yes             |
      And the Map of the Bag appears
      And the cursor moves to the square 28, 18
      And the player is still hearing "Ciudad Cabo"
      When the player presses right and the cursor doesn't move
      Then the player has heard "Ciudad Cabo" 1 time
      And nothing interrupted "Ciudad Cabo"

    # ST-75: AC 8
    Scenario: T says the square of the cursor again
      Given Fly's map appears
      And the player is still hearing "¿A qué ciudad vas? Ciudad Rocavelo, estás aquí"
      When the player presses T
      Then "Ciudad Rocavelo, estás aquí" interrupts "¿A qué ciudad vas? Ciudad Rocavelo, estás aquí"
      When the cursor moves to the square 21, 17
      And the player presses T
      Then the player has heard "Ciudad Rocavelo, estás aquí" 1 time

    # ST-75: AC 9
    Scenario: A on a square that can't be flown to says nothing
      Given Fly's map appears
      And the cursor moves to the square 26, 24
      And the player is still hearing "Ciudad Marina, sin visitar"
      When the player presses A and Fly's map stays open
      Then the player has heard "Ciudad Marina, sin visitar" 1 time
      And nothing interrupted "Ciudad Marina, sin visitar"

    # ST-75: AC 10
    Scenario Outline: Closing the region map stops it being spoken
      Given Fly's map appears
      And the cursor moves to the square 14, 21
      And the player is still hearing "Ciudad Corazón"
      When <the map closes>
      Then what the player was hearing stops
      When the player presses T
      Then the player hears nothing more

      Examples:
        | the map closes                                 |
        | the player presses A and the region map closes |
        | the player presses B and the region map closes |

  @pending
  Rule: The places and the cursor's way

    # ST-76: AC 1, 2
    Scenario Outline: J, K and L say the places from the cursor
      Given Fly's map appears
      When the player presses the keys <keys> one after another
      Then the last thing the player hears is "<heard>"

      Examples:
        | keys    | heard                                    |
        | K       | Ciudad Rocavelo, aquí                    |
        | L, L    | Ciudad Corazón, 7 a la izquierda, 3 abajo |
        | L, J    | Ciudad Corazón, 7 a la izquierda, 3 abajo |
        | L, L, L | Ciudad Rocavelo, aquí                    |

    # ST-76: AC 1
    Scenario: A place not visited yet says so in the list
      Given the Map of the Bag appears
      When the player presses the keys L, L, L one after another
      Then the last thing the player hears is "Ciudad Marina, sin visitar, 5 a la derecha, 6 abajo"

    # ST-76: AC 2
    Scenario: Moving the cursor keeps what is selected
      Given Fly's map appears
      And the player presses the keys L, L one after another
      When the cursor moves to the square 18, 18
      And the player presses K
      Then the last thing the player hears is "Ciudad Corazón, 4 a la izquierda, 3 abajo"

    # ST-76: AC 3
    Scenario: A place of several squares is one entry
      Given the Map of the Bag appears
      And the player has chosen the map category "Rutas"
      When the player presses K
      Then the last thing the player hears is "Ruta 215, 1 a la izquierda"
      When the player presses Shift+K
      Then the last thing the player hears is "Rutas, 1"

    # ST-76: AC 3
    Scenario: A place not on the map yet is not in the list
      Given the region map also has the square 23, 21 of "Senda Oculta", which the game hasn't put on the map yet
      And the Map of the Bag appears
      And the player has chosen the map category "Otros lugares"
      When the player presses Shift+K
      Then the last thing the player hears is "Otros lugares, 1"
      When the player presses K
      Then the last thing the player hears is "Lago Valor, 1 a la derecha, 5 abajo"

    # ST-76: AC 4, 5
    Scenario Outline: The categories of the region map go round
      Given <map> appears
      And the player has chosen the map category "<from>"
      When the player presses <key>
      Then the last thing the player hears is "<heard>"

      Examples:
        | map                | from                | key     | heard                  |
        | Fly's map          | Destinos de vuelo   | Shift+L | Ciudades y pueblos, 3  |
        | Fly's map          | Ciudades y pueblos  | Shift+L | Rutas, 1               |
        | Fly's map          | Rutas               | Shift+L | Otros lugares, 1       |
        | Fly's map          | Otros lugares       | Shift+L | Todos, 5               |
        | Fly's map          | Todos               | Shift+L | Destinos de vuelo, 2   |
        | Fly's map          | Destinos de vuelo   | Shift+J | Todos, 5               |

    # ST-76: AC 4
    Scenario: Fly destinations are only in Fly's map
      Given the Map of the Bag appears
      And the player has chosen the map category "Todos"
      When the player presses Shift+L
      Then the last thing the player hears is "Ciudades y pueblos, 3"

    # ST-76: AC 6
    Scenario: Fly destinations have only where the player can fly now
      Given the region map also has these squares:
        | column | row | name     | kind  | can be flown to |
        | 8      | 28  | Ruta 221 | route | no              |
        | 9      | 28  | Ruta 221 | route | yes             |
      And Fly's map appears
      When the player presses Shift+K
      Then the last thing the player hears is "Destinos de vuelo, 3"
      When the player presses the keys J, J one after another
      Then the last thing the player hears is "Ruta 221, 12 a la izquierda, 10 abajo"

    # ST-76: AC 6
    Scenario: The two squares of the Pokémon League are two fly destinations
      Given the region map also has these squares:
        | column | row | name         | kind | can be flown to |
        | 26     | 17  | Liga Pokémon | city | yes             |
        | 26     | 18  | Liga Pokémon | city | yes             |
      And Fly's map appears
      When the player presses Shift+K
      Then the last thing the player hears is "Destinos de vuelo, 4"
      When the player presses the keys L, L one after another
      Then the last thing the player hears is "Liga Pokémon 2, 5 a la derecha"
      When the player presses L
      Then the last thing the player hears is "Liga Pokémon 1, 5 a la derecha, 1 arriba"

    # ST-76: AC 4
    Scenario Outline: Each category has its own places
      Given the Map of the Bag appears
      And the player has chosen the map category "<category>"
      When the player presses K
      Then the last thing the player hears is "<nearest>"

      Examples:
        | category           | nearest                             |
        | Ciudades y pueblos | Ciudad Rocavelo, aquí               |
        | Rutas              | Ruta 215, 1 a la izquierda          |
        | Otros lugares      | Lago Valor, 1 a la derecha, 5 abajo |

    # ST-76: AC 7
    Scenario Outline: The region map always opens in its most useful category
      Given <map> appears
      And the player has chosen the map category "Rutas"
      And the region map closes
      When <map> appears
      And the player presses Shift+K
      Then the last thing the player hears is "<heard>"

      Examples:
        | map                 | heard                 |
        | Fly's map           | Destinos de vuelo, 2  |
        | the Map of the Bag  | Ciudades y pueblos, 3 |
        | the map on the wall | Ciudades y pueblos, 3 |

    # ST-76: AC 7
    Scenario: The region map leaves the overworld's category as it was
      Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
      And the player has chosen the category "Lugares"
      And the player presses the keys L, L one after another
      When the map on the wall appears
      And the player presses Shift+L
      Then the last thing the player hears is "Rutas, 1"
      When the region map closes
      And the player presses K
      Then the last thing the player hears is "Tienda Pokémon, 5 arriba"
      When the player presses Shift+K
      Then the last thing the player hears is "Lugares, 3"

    # ST-76: AC 8, 11
    Scenario Outline: G says the squares to what is selected
      Given Fly's map appears
      When the player presses the keys <keys> one after another
      Then the last thing the player hears is "<heard>"

      Examples:
        | keys    | heard                     |
        | L, L, G | 7 a la izquierda, 3 abajo |
        | G       | Aquí                      |

    # ST-76: AC 9, 12
    Scenario: Shift+G takes the cursor to what is selected
      Given Fly's map appears
      And the player presses the keys L, L one after another
      And the player is still hearing "Ciudad Corazón, 7 a la izquierda, 3 abajo"
      When the player presses Shift+G
      Then "Caminando hasta Ciudad Corazón" interrupts "Ciudad Corazón, 7 a la izquierda, 3 abajo"
      When the cursor's way ends
      Then the cursor is on the square 14, 21
      And the last thing the player hears is "Has llegado"
      And the player has not heard "Ruta 215"
      And Fly's map is still open

    # ST-76: AC 9, 11
    Scenario: With nothing selected, Shift+G goes to the nearest
      Given Fly's map appears
      And the cursor moves to the square 18, 18
      When the player presses Shift+G
      And the cursor's way ends
      Then the player has heard, in this order, "Caminando hasta Ciudad Rocavelo" and "Has llegado"
      And the cursor is on the square 21, 18
      When the player presses Shift+G
      Then the last thing the player hears is "Aquí"

    # ST-76: AC 10
    Scenario Outline: An arrow or Shift+G again stops the cursor
      Given Fly's map appears
      And the player presses the keys L, L one after another
      And the player has pressed Shift+G
      When the player presses <key> after the cursor has moved 2 squares
      Then the cursor stays where it was
      And the last thing the player hears is "Parado"

      Examples:
        | key         |
        | a direction |
        | Shift+G     |

    # ST-76: AC 10
    Scenario: Closing the region map ends the cursor's way
      Given Fly's map appears
      And the player presses the keys L, L one after another
      And the player has pressed Shift+G
      And the player has heard "Caminando hasta Ciudad Corazón" 1 time
      When the region map closes
      Then the player has not heard "Parado"
      And the player has not heard "Has llegado"

    # ST-76: AC 12
    Scenario: T says the square, not what is selected
      Given Fly's map appears
      And the player presses the keys L, L one after another
      And the player is still hearing "Ciudad Corazón, 7 a la izquierda, 3 abajo"
      When the player presses T
      Then "Ciudad Rocavelo, estás aquí" interrupts "Ciudad Corazón, 7 a la izquierda, 3 abajo"

  @pending
  Rule: The descriptions

    Background:
      Given the region map describes these squares:
        | column | row | the place               | the square        |
        | 21     | 18  | Se alza entre montañas. | Hay almacenes.    |
        | 22     | 18  | Se alza entre montañas. |                   |
        | 14     | 21  | Aquí se celebran bailes. | Hay un gran parque. |
        | 20     | 18  | Llueve a menudo.        |                   |
        | 19     | 18  | Llueve a menudo.        | Hay una cabaña.   |
        | 18     | 18  | Llueve a menudo.        |                   |

    # ST-77: AC 1, 2
    Scenario Outline: The description is heard after the name
      Given <map> appears
      When the cursor moves to the square 14, 21 and stops
      Then the player has heard, in this order, "Ciudad Corazón" and "Aquí se celebran bailes. Hay un gran parque."
      And nothing interrupted "Ciudad Corazón"

      Examples:
        | map                |
        | Fly's map          |
        | the Map of the Bag |

    # ST-77: AC 2
    Scenario: The description is heard when the map opens
      When the Map of the Bag appears
      And time passes and the player presses nothing
      Then the player has heard, in this order, "Ciudad Rocavelo, estás aquí" and "Se alza entre montañas. Hay almacenes."
      And the player has heard "Se alza entre montañas. Hay almacenes." 1 time

    # ST-77: AC 2, 9
    Scenario: The description is heard when Shift+G gets there
      Given Fly's map appears
      And the player presses the keys L, L one after another
      And the player has not heard "Aquí se celebran bailes. Hay un gran parque."
      When the player presses Shift+G
      And the cursor's way ends
      Then the player has heard, in this order, "Has llegado" and "Aquí se celebran bailes. Hay un gran parque."

    # ST-77: AC 3
    Scenario: Going through a square says no description
      Given the Map of the Bag appears
      When the player holds left and the cursor goes through the squares 20, 18 and 19, 18 to 18, 18
      And the player lets go of left
      Then the player has heard, in this order, "Ruta 215" and "Llueve a menudo."
      And the player has not heard "Llueve a menudo. Hay una cabaña."

    # ST-77: AC 4
    Scenario: Another square of the same place says only what is new
      Given the Map of the Bag appears
      And the cursor moves to the square 20, 18 and stops
      And the player has heard "Llueve a menudo." 1 time
      When the cursor moves to the square 19, 18 and stops
      Then the last thing the player hears is "Hay una cabaña."
      And the player has heard "Ruta 215" 1 time

    # ST-77: AC 4
    Scenario: Another square with nothing new says nothing
      Given the Map of the Bag appears
      And the cursor moves to the square 19, 18 and stops
      And the player is still hearing "Llueve a menudo. Hay una cabaña."
      When the cursor moves to the square 18, 18 and stops
      Then the last thing the player hears is "Llueve a menudo. Hay una cabaña."
      And nothing interrupted "Llueve a menudo. Hay una cabaña."

    # ST-77: AC 5
    Scenario: After a gap the whole description is heard again
      Given the Map of the Bag appears
      And the cursor moves to the square 14, 21 and stops
      When the cursor moves to the square 14, 20 and stops
      And the cursor moves to the square 14, 21 and stops
      Then the player has heard "Aquí se celebran bailes. Hay un gran parque." 2 times

    # ST-77: AC 6
    Scenario: Moving to a square with no name stops the description
      Given the Map of the Bag appears
      And the player is still hearing "Se alza entre montañas. Hay almacenes."
      When the cursor moves to the square 21, 17 and stops
      Then what the player was hearing stops

    # ST-77: AC 7
    Scenario: A city not visited yet has no description
      Given the Map of the Bag appears
      And the player has heard "Se alza entre montañas. Hay almacenes." 1 time
      When the cursor moves to the square 26, 24 and stops
      Then the last thing the player hears is "Ciudad Marina, sin visitar"

    # ST-77: AC 8
    Scenario: The map on the wall has no descriptions
      Given the Map of the Bag appears
      And the player has heard "Se alza entre montañas. Hay almacenes." 1 time
      And the region map closes
      When the map on the wall appears
      And time passes and the player presses nothing
      Then the last thing the player hears is "Ciudad Rocavelo, estás aquí"
      And the player has heard "Se alza entre montañas. Hay almacenes." 1 time

    # ST-77: AC 9
    Scenario: T says the square with its whole description
      Given the Map of the Bag appears
      And the cursor moves to the square 20, 18 and stops
      And the cursor moves to the square 19, 18 and stops
      When the player presses T
      Then the last thing the player hears is "Ruta 215. Llueve a menudo. Hay una cabaña."
