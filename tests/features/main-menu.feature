Feature: The title screen and the main menu
  The player hears what the title screen asks for, the selected option of the main
  menu with its position, and the warning before starting another game. The warning
  here is invented: the game's own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the saved game has the player "Luz", 11 hours and 7 minutes played, 3 badges and 94 Pokémon seen
    And the main menu has the options "CONTINUAR", "PARTIDA NUEVA", "CONFIG. DE LA CWF DE NINTENDO" and "CONFIGURACIÓN DE MENSAJES DE Wii"
    And the main menu's warning is "¡OJO! Ya tienes una partida. Botón A: seguir. Botón B: volver."

  # ST-13: AC 1
  @pending
  Scenario: The title screen's text is heard once although it blinks
    When the title screen asks for "PULSA START"
    And the text of the title screen blinks 3 times
    Then the player has heard "Pulsa Start" 1 time

  # ST-13: AC 1
  @pending
  Scenario: The title screen is heard again when it appears again
    Given the title screen asks for "PULSA START"
    And the player has heard "Pulsa Start" 1 time
    When the game shows the opening and the title screen asks for "PULSA START" again
    Then the player has heard "Pulsa Start" 2 times

  # ST-13: AC 1
  @pending
  Scenario: T says again what the title screen asks for
    Given the title screen asks for "PULSA START"
    When the player presses T
    Then the player has heard "Pulsa Start" 2 times
    And the repetition of "Pulsa Start" interrupts what was being spoken

  # ST-13: AC 9
  @pending
  Scenario: Leaving the title screen stops its text being spoken
    Given the title screen asks for "PULSA START"
    And the player is still hearing "Pulsa Start"
    When the player presses Start and the title screen closes
    Then "Pulsa Start" stops being spoken

  # ST-13: AC 2, 3
  @pending
  Scenario: The main menu says Continue with the saved game's data
    When the main menu appears with "CONTINUAR" selected
    And time passes and the player presses nothing
    Then the last thing the player hears is "Continuar. Jugador Luz, tiempo de juego 11:07, medallas 3, Pokédex 94. 1 de 4"
    And the player has heard "Continuar. Jugador Luz, tiempo de juego 11:07, medallas 3, Pokédex 94. 1 de 4" 1 time

  # ST-13: AC 3
  @pending
  Scenario: Without the Pokédex, Continue doesn't say it
    Given the player of the saved game doesn't have the Pokédex
    When the main menu appears with "CONTINUAR" selected
    Then the last thing the player hears is "Continuar. Jugador Luz, tiempo de juego 11:07, medallas 3. 1 de 4"

  # ST-13: AC 2
  @pending
  Scenario: The main menu is heard again when it appears again
    Given the main menu appears with "PARTIDA NUEVA" selected
    And the player has heard "Partida nueva, 2 de 4" 1 time
    And the player presses B and the main menu closes
    When the main menu appears with "PARTIDA NUEVA" selected
    Then the player has heard "Partida nueva, 2 de 4" 2 times

  # ST-13: AC 4, 5
  @pending
  Scenario Outline: Moving in the main menu says the new option
    Given the main menu appears with "<from>" selected
    When the player presses <key> and "<to>" is selected in the main menu
    Then the last thing the player hears is "<heard>"

    Examples:
      | from                             | key  | to                               | heard                                                                         |
      | CONTINUAR                        | down | PARTIDA NUEVA                    | Partida nueva, 2 de 4                                                         |
      | PARTIDA NUEVA                    | down | CONFIG. DE LA CWF DE NINTENDO    | Configuración de la Conexión Wi-Fi de Nintendo, 3 de 4                        |
      | CONFIG. DE LA CWF DE NINTENDO    | down | CONFIGURACIÓN DE MENSAJES DE Wii | Configuración de mensajes de Wii, 4 de 4                                      |
      | PARTIDA NUEVA                    | up   | CONTINUAR                        | Continuar. Jugador Luz, tiempo de juego 11:07, medallas 3, Pokédex 94. 1 de 4 |

  # ST-13: AC 2, 4
  @pending
  Scenario: The position counts the options shown
    Given the main menu also has the option "REGALO MISTERIOSO" after "PARTIDA NUEVA"
    When the main menu appears with "REGALO MISTERIOSO" selected
    Then the last thing the player hears is "Regalo misterioso, 3 de 5"

  # ST-13: AC 5
  @pending
  Scenario: Moving in the main menu interrupts the option being spoken
    Given the main menu appears with "PARTIDA NUEVA" selected
    And the player is still hearing "Partida nueva, 2 de 4"
    When the player presses down and "CONFIG. DE LA CWF DE NINTENDO" is selected in the main menu
    Then "Configuración de la Conexión Wi-Fi de Nintendo, 3 de 4" interrupts "Partida nueva, 2 de 4"

  # ST-13: AC 5
  @pending
  Scenario Outline: Pressing past the end of the main menu says the same option again
    Given the main menu appears with "<option>" selected
    When the player presses <key> and the selection of the main menu doesn't move
    Then the player has heard "<heard>" 2 times
    And the repetition of "<heard>" interrupts what was being spoken

    Examples:
      | option                           | key  | heard                                                                         |
      | CONTINUAR                        | up   | Continuar. Jugador Luz, tiempo de juego 11:07, medallas 3, Pokédex 94. 1 de 4 |
      | CONFIGURACIÓN DE MENSAJES DE Wii | down | Configuración de mensajes de Wii, 4 de 4                                      |

  # ST-13: AC 6
  @pending
  Scenario: T says the selected option of the main menu again
    Given the main menu appears with "CONTINUAR" selected
    When the player presses T
    Then the player has heard "Continuar. Jugador Luz, tiempo de juego 11:07, medallas 3, Pokédex 94. 1 de 4" 2 times
    And the repetition of "Continuar. Jugador Luz, tiempo de juego 11:07, medallas 3, Pokédex 94. 1 de 4" interrupts what was being spoken

  # ST-13: AC 7
  @pending
  Scenario: Choosing New Game says the whole warning
    Given the main menu appears with "PARTIDA NUEVA" selected
    And the player is still hearing "Partida nueva, 2 de 4"
    When the player chooses "PARTIDA NUEVA" and the warning appears
    And time passes and the player presses nothing
    Then "¡OJO! Ya tienes una partida. Botón A: seguir. Botón B: volver." interrupts "Partida nueva, 2 de 4"
    And the player has heard "¡OJO! Ya tienes una partida. Botón A: seguir. Botón B: volver." 1 time

  # ST-13: AC 7
  @pending
  Scenario: T says the warning again and not the option
    Given the main menu appears with "PARTIDA NUEVA" selected
    And the player chooses "PARTIDA NUEVA" and the warning appears
    When the player presses T
    Then the player has heard "¡OJO! Ya tienes una partida. Botón A: seguir. Botón B: volver." 2 times
    And the player has heard "Partida nueva, 2 de 4" 1 time

  # ST-13: AC 8
  @pending
  Scenario: Going back from the warning says the option again
    Given the main menu appears with "PARTIDA NUEVA" selected
    And the player chooses "PARTIDA NUEVA" and the warning appears
    And the player is still hearing "¡OJO! Ya tienes una partida. Botón A: seguir. Botón B: volver."
    When the player presses B and the main menu is back
    Then "Partida nueva, 2 de 4" interrupts "¡OJO! Ya tienes una partida. Botón A: seguir. Botón B: volver."
    And the player has heard "Partida nueva, 2 de 4" 2 times

  # ST-13: AC 9
  @pending
  Scenario: Beginning the adventure stops the warning being spoken
    Given the main menu appears with "PARTIDA NUEVA" selected
    And the player chooses "PARTIDA NUEVA" and the warning appears
    And the player is still hearing "¡OJO! Ya tienes una partida. Botón A: seguir. Botón B: volver."
    When the player presses A and the main menu closes
    Then "¡OJO! Ya tienes una partida. Botón A: seguir. Botón B: volver." stops being spoken

  # ST-13: AC 9
  @pending
  Scenario Outline: Leaving the main menu stops the option being spoken
    Given the main menu appears with "CONFIGURACIÓN DE MENSAJES DE Wii" selected
    And the player is still hearing "Configuración de mensajes de Wii, 4 de 4"
    When the player presses <button> and the main menu closes
    Then "Configuración de mensajes de Wii, 4 de 4" stops being spoken

    Examples:
      | button |
      | A      |
      | B      |

  # ST-13: AC 6, 9
  @pending
  Scenario: T doesn't say an option once the main menu has closed
    Given the main menu appears with "PARTIDA NUEVA" selected
    And the player has heard "Partida nueva, 2 de 4" 1 time
    And the player presses B and the main menu closes
    When the player presses T
    Then the player has heard "Partida nueva, 2 de 4" 1 time
