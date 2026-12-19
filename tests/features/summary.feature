Feature: Pokémon data
  The player hears the pages of a Pokémon's data, whole or one datum at a time.
  The game's sentences here are invented.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player's team is:
      | name    | level | gender | hp | max hp |
      | Turtwig | 5     | male   | 17 | 23     |
      | Starly  | 3     | female | 14 | 14     |

  # ST-54: AC 1
  Scenario: The information page is heard whole when the data appear
    When the player opens the data of the first Pokémon
    Then the last thing the player hears is "Info. Turtwig, nivel 5, macho, Poké Ball, objeto: Baya Aranja. N.º 387, especie: Turtwig, tipo: planta, entrenador original: Lucas, número ID 01234, puntos de experiencia 135, para el siguiente nivel 44"

  # ST-54: AC 2
  Scenario: The marks of a Pokémon are heard
    Given the first Pokémon is shiny and has had the Pokérus
    When the player opens the data of the first Pokémon
    Then what the player hears includes "variocolor"
    And what the player hears includes "Pokérus curado"

  # ST-54: AC 3
  Scenario: T says the whole page of data again
    Given the player opens the data of the first Pokémon
    When the player presses T
    Then the player has heard the information page 2 times

  # ST-54: AC 4
  Scenario: J, K and L go through the data of the page
    Given the player opens the data of the first Pokémon
    When the player presses L
    Then the player hears "Turtwig"
    And "Turtwig" interrupts what was being spoken
    When the player presses L
    Then the player hears "nivel 5"
    When the player presses K
    Then the player has heard "nivel 5" 2 times
    When the player presses J
    Then the last thing the player hears is "Turtwig"

  # ST-54: AC 4
  Scenario: J from the start of a page says its last datum
    Given the player opens the data of the first Pokémon
    When the player presses J
    Then the player hears "para el siguiente nivel 44"

  # ST-54: AC 5
  Scenario: Changing page says the new page's title
    Given the player opens the data of the first Pokémon
    When the player presses right and the data show the page of the trainer's notes
    Then what the player hears includes "Notas del entrenador"

  # ST-54: AC 6
  Scenario: Changing Pokémon says the same page of the new one
    Given the player opens the data of the first Pokémon
    When the player presses down and the data show the second Pokémon
    Then what the player hears includes "Starly, nivel 3, hembra"

  # ST-54: AC 7
  Scenario: Closing the data goes back to the team screen
    Given the player opens the data of the first Pokémon
    Then the player has heard the information page 1 time
    When the player closes the data
    Then the last thing the player hears is "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2"
    When the player presses L
    Then the last thing the player hears is "Ahora no"

  # ST-55: AC 1
  Scenario: The trainer's notes are heard sentence by sentence
    Given the player opens the data of the first Pokémon
    When the player presses right and the data show the trainer's notes
    Then what the player hears includes "Naturaleza alegre."
    And what the player hears includes "Le gusta correr."
    And what the player hears includes "Le gustan los dulces."

  # ST-55: AC 2
  Scenario: J, K and L go through the sentences of the notes
    Given the data show the trainer's notes of the first Pokémon
    When the player presses J
    Then the player hears "Le gustan los dulces."

  # ST-67: AC 1
  Scenario: The sentence of when and where a Pokémon was caught is heard
    Given the first Pokémon was caught on route 201 at level 5 on May 3rd 2009
    When the player opens the data of the first Pokémon
    And the player presses right and the data show the trainer's notes
    Then what the player hears includes "Conocido el 3 de mayo de 2009 en la Ruta 201, nivel 5."

  # ST-67: AC 2
  Scenario: A Pokémon that hatched is heard with the day of its egg
    Given the first Pokémon hatched in Jubilife City on June 10th 2009 from an egg got on May 3rd 2009 on route 201
    When the player opens the data of the first Pokémon
    And the player presses right and the data show the trainer's notes
    Then what the player hears includes "Huevo recibido el 3 de mayo de 2009 en la Ruta 201."
    And what the player hears includes "Nació el 10 de junio de 2009 en Ciudad Jubileo."

  # ST-67: AC 3
  Scenario: A Pokémon of another trainer is heard with its own sentence
    Given the first Pokémon was traded and met on route 201 at level 5 on May 3rd 2009
    When the player opens the data of the first Pokémon
    And the player presses right and the data show the trainer's notes
    Then what the player hears includes "Intercambiado, conocido el 3 de mayo de 2009 en la Ruta 201, nivel 5."

  # ST-67: AC 4
  Scenario: J, K and L go through the sentence of when and where
    Given the data show the trainer's notes of the first Pokémon
    When the player presses J
    Then the player hears "Le gustan los dulces."
    When the player presses J
    Then the player hears "Le gusta correr."
    When the player presses J
    Then the player hears "Conocido el 3 de mayo de 2009 en la Ruta 201, nivel 5."
    When the player presses J
    Then the player hears "Naturaleza alegre."
    When the player presses L
    Then the player hears "Conocido el 3 de mayo de 2009 en la Ruta 201, nivel 5."
    When the player presses K
    Then the player hears "Conocido el 3 de mayo de 2009 en la Ruta 201, nivel 5."

  # ST-66: AC 1
  @pending
  Scenario: An egg is heard with its notes and no level
    When the player opens the data of an egg
    Then what the player hears includes "Huevo"
    And what the player hears includes "Parece que aún falta mucho."
    And the player has not heard "nivel"

  # ST-56: AC 1
  @pending
  Scenario: The stats page is heard with the ability and its description
    Given the player opens the data of the first Pokémon
    When the player presses right until the data show the stats
    Then what the player hears includes "PS 17 de 23, Ataque 12, Defensa 11, At. Esp. 9, Def. Esp. 10, Velocidad 8"
    And what the player hears includes "Habilidad: Espesura. Potencia la hierba."

  # ST-56: AC 2
  @pending
  Scenario: J, K and L go through the stats one by one
    Given the data show the stats of the first Pokémon
    When the player presses J
    Then the player hears "Habilidad: Espesura. Potencia la hierba."
    When the player presses J
    Then the player hears "Velocidad 8"

  # ST-57: AC 1, 2
  @pending
  Scenario: The moves page is heard with each move's type and PP
    Given the player opens the data of the first Pokémon
    When the player presses right until the data show the moves
    Then what the player hears includes "Placaje, tipo normal, 30 de 35 PP. Refugio, tipo agua, 40 de 40 PP"
    When the player presses J
    Then the player hears "Refugio, tipo agua, 40 de 40 PP"

  # ST-57: AC 3
  @pending
  Scenario: A selected move is heard with what it does
    Given the data show the moves of the first Pokémon
    When the player presses A and the data select the move "Refugio"
    Then the last thing the player hears is "Refugio, tipo agua, estado, sin potencia, sin precisión, 40 de 40 PP. Sube la defensa."

  # ST-57: AC 4
  @pending
  Scenario: Moving through the selected moves says each one
    Given the data show the move "Refugio" selected
    When the player presses up and the data select the move "Placaje"
    Then what the player hears includes "Placaje, tipo normal, físico"
    And the player hears it interrupting what was being spoken
    When the player presses L
    Then the player hears "Placaje"

  # ST-57: AC 5
  @pending
  Scenario: Marking a move says it is being moved
    Given the data show the move "Placaje" selected
    When the player marks it
    Then the last thing the player hears is "Moviendo Placaje"

  # ST-57: AC 5
  @pending
  Scenario: Two moves that change places are heard in their new order
    Given the data show the move "Placaje" selected
    When the player marks it and changes its place with "Refugio"
    Then what the player hears includes "Placaje, tipo normal"
    When the player leaves the selection
    Then what the player hears includes "Refugio, tipo agua, 40 de 40 PP. Placaje, tipo normal, 30 de 35 PP"
