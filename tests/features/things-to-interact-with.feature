@pending
Feature: Things to interact with
  J, K and L go through everything the player examines with A that the game
  shows on the map, such as statues, paintings, machines, books and portals, in
  one category with the furnishings, "Para interactuar", and among everything
  else in "Todos". Each is heard by what it is, not by what it says. G says the
  way to the one selected and Shift+G walks there. A map is drawn one tile per
  character, with up at the top: "@" the player, "." floor, "#" wall, "c" a cave
  painting examined from below. Past the drawing there is no map.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player has chosen the category "Para interactuar"

  # ST-82: AC 2, 3
  Scenario Outline: A thing to interact with is heard by what it is and the steps to it
    Given the map has a <what> 2 steps up and nothing else to interact with
    When the player presses L
    Then the last thing the player hears is "<heard>, 2 arriba"

    Examples:
      | what              | heard               |
      | cave painting     | Pintura rupestre    |
      | painting remains  | Restos de pintura   |
      | etching           | Grabado             |
      | scroll            | Pergamino           |
      | inscription       | Inscripción         |
      | pillar            | Pilar               |
      | stone tablet      | Losa                |
      | statue            | Estatua             |
      | carving           | Talla               |
      | stone tower       | Torre de piedra     |
      | meteorite         | Meteorito           |
      | machine           | Máquina             |
      | button            | Botón               |
      | slot machine      | Tragaperras         |
      | vending machine   | Máquina expendedora |
      | binoculars        | Prismáticos         |
      | games console     | Consola             |
      | appliance spot    | Hueco para aparato  |
      | book              | Libro               |
      | papers            | Papeles             |
      | frame             | Marco               |
      | panel             | Panel               |
      | blackboard        | Pizarra             |
      | scale model       | Maqueta             |
      | bed               | Cama                |
      | kitchen counter   | Encimera            |
      | portal            | Portal              |
      | rift              | Grieta              |
      | locked inner door | Puerta              |
      | tram stop         | Parada de tranvía   |
      | mossy rock        | Roca con musgo      |
      | icy rock          | Roca con hielo      |
      | air vent          | Respiradero         |
      | briefcase         | Maletín             |

  # ST-82: AC 1, 2
  Scenario Outline: The furnishings and the other things are counted in one category
    Given the map has an exit 2 steps down, a PC 4 steps up, a statue 6 steps up, and nothing else
    And the player has chosen the category "<from>"
    When the player presses <key>
    Then the last thing the player hears is "<heard>"

    Examples:
      | from             | key     | heard               |
      | Obstáculos       | Shift+L | Para interactuar, 2 |
      | Para interactuar | Shift+J | Obstáculos, 0       |
      | Todos            | Shift+K | Todos, 3            |

  # ST-82: AC 1
  Scenario: Everything has the things to interact with among the rest
    Given the player has chosen the category "Todos"
    And the map has an exit 2 steps down, a statue 4 steps up, and a PC 6 steps up
    When the player presses the keys L, L, L one after another
    Then the player has heard, in this order, "Salida, 2 abajo", "Estatua, 4 arriba" and "PC, 6 arriba"

  # ST-82: AC 2
  Scenario Outline: Nothing to interact with
    Given the map has an exit 2 steps down and nothing to interact with
    When the player presses <key>
    Then the last thing the player hears is "<heard>"

    Examples:
      | key     | heard                        |
      | Shift+K | Para interactuar, 0          |
      | L       | No hay nada para interactuar |
      | K       | No hay nada para interactuar |
      | J       | No hay nada para interactuar |

  # ST-82: AC 2
  Scenario: Things out of the screen are heard
    Given the map has a statue 30 steps up and nothing else to interact with
    When the player presses L
    Then the last thing the player hears is "Estatua, 30 arriba"

  # ST-82: AC 4
  Scenario: Things with the same name are numbered
    Given the map has a statue 2 steps up, another 2 steps up and 3 steps right, and a book 6 steps up, and nothing else to interact with
    When the player presses the keys L, L, L one after another
    Then the player has heard, in this order, "Estatua 1, 2 arriba", "Estatua 2, 3 a la derecha, 2 arriba" and "Libro, 6 arriba"

  # ST-82: AC 5
  Scenario: A wide thing is one, heard at its nearest tile
    Given the map has a cave painting 2 tiles wide whose nearest tile is 2 steps up, and nothing else to interact with
    When the player presses Shift+K
    And the player presses L
    Then the player has heard "Para interactuar, 1" 1 time
    And the last thing the player hears is "Pintura rupestre, 2 arriba"

  # ST-82: AC 4, 5
  Scenario: Two things side by side are two
    Given the map has a slot machine 2 steps up and another right beside it on its right, and nothing else to interact with
    When the player presses the keys L, L one after another
    Then the player has heard, in this order, "Tragaperras 1, 2 arriba" and "Tragaperras 2, 1 a la derecha, 2 arriba"

  # ST-82: AC 6
  Scenario: A hidden item isn't given away
    Given the map has a hidden item 1 step up and a statue 4 steps up, and nothing else to interact with
    When the player presses Shift+K
    And the player presses L
    Then the player has heard "Para interactuar, 1" 1 time
    And the last thing the player hears is "Estatua, 4 arriba"

  # ST-82: AC 6
  Scenario: A door that is opened is no longer heard
    Given the map has a locked inner door 1 step up and a statue 4 steps up, and nothing else to interact with
    And the player has pressed L
    And the player has heard "Puerta, 1 arriba"
    When the player opens the locked inner door
    And the player presses L
    Then the last thing the player hears is "Estatua, 4 arriba"

  # ST-82: AC 7
  Scenario: A building with a locked door is only a place
    Given the player is 1 step below the locked door of the Valley Windworks
    And the map has an air vent 4 steps up
    When the player presses Shift+K
    And the player presses L
    Then the player has heard "Para interactuar, 1" 1 time
    And the last thing the player hears is "Respiradero, 4 arriba"

  # ST-82: AC 8
  Scenario: Outside the overworld the things aren't heard
    Given the map has a statue 2 steps up
    And the player has pressed L
    And the player has heard "Estatua, 2 arriba"
    And a battle has started
    When the player presses K
    Then the last thing the player hears is "Ahora no"

  # ST-82: AC 9
  Scenario: The way to a wide thing ends in front of its nearest tile, facing it
    Given the map is:
      """
      #cc#
      ....
      ...@
      """
    And the player has selected the cave painting
    When the player presses G
    Then the last thing the player hears is "1 a la izquierda, 2 arriba"

  # ST-82: AC 9
  Scenario: The way goes to the side the thing is examined from
    Given the map is:
      """
      @...
      .c..
      ....
      """
    And the player has selected the cave painting
    When the player presses G
    Then the last thing the player hears is "2 abajo, 1 a la derecha, 1 arriba"

  # ST-82: AC 9
  Scenario: With the front of a thing closed, G says there is no way
    Given the map is:
      """
      .c.
      .#.
      @..
      """
    And the player has selected the cave painting
    When the player presses G
    Then the last thing the player hears is "No hay camino"

  # ST-82: AC 10
  Scenario: Shift+G walks in front of a thing, without pressing A
    Given the map is:
      """
      #c##
      ....
      ....
      @...
      """
    And the player has selected the cave painting
    When the player presses Shift+G
    And the walk ends
    Then the player has heard, in this order, "Caminando hasta Pintura rupestre" and "Has llegado"
    And the character stands below the cave painting, facing it
    And the walk has not pressed A
