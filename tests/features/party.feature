Feature: Team screen
  The player hears each Pokémon of the team screen and the menu of the one they
  choose. The game's sentences here are invented: its own text never enters the
  repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player's team is:
      | name    | level | gender | hp | max hp |
      | Turtwig | 5     | male   | 17 | 23     |
      | Starly  | 3     | female | 14 | 14     |

  # ST-52: AC 1
  Scenario: The team screen says the selected Pokémon with its data and position
    When the team screen appears with the first Pokémon selected
    Then the last thing the player hears is "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2"
    When time passes and the player presses nothing
    Then the player has heard "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2" 1 time

  # ST-52: AC 2
  Scenario: A status condition and a held item are heard after the HP
    Given the first Pokémon is poisoned and holds an item
    When the team screen appears with the first Pokémon selected
    Then the last thing the player hears is "Turtwig, nivel 5, macho, 17 de 23 PS, envenenado, lleva objeto, 1 de 2"

  # ST-52: AC 2
  Scenario: A fainted Pokémon of the team is heard as fainted
    Given the first Pokémon has fainted
    When the team screen appears with the first Pokémon selected
    Then the last thing the player hears is "Turtwig, nivel 5, macho, 0 de 23 PS, debilitado, 1 de 2"

  # ST-52: AC 3
  Scenario: An egg of the team is heard as an egg
    Given the second Pokémon is an egg
    When the team screen appears with the second Pokémon selected
    Then the last thing the player hears is "Huevo, 2 de 2"

  # ST-52: AC 4
  Scenario: Moving in the team screen says only the new Pokémon
    Given the team screen appears with the first Pokémon selected
    When the player presses right and the team screen selects the second Pokémon
    Then the player hears "Starly, nivel 3, hembra, 14 de 14 PS, 2 de 2"
    And "Starly, nivel 3, hembra, 14 de 14 PS, 2 de 2" interrupts what was being spoken

  # ST-52: AC 5
  Scenario: The button that leaves the team screen is heard by its word
    Given the team screen appears with the second Pokémon selected
    When the player presses down and the team screen selects the button "Salir"
    Then the last thing the player hears is "Salir"

  # ST-52: AC 6
  Scenario: T says the selected Pokémon of the team again
    Given the team screen appears with the first Pokémon selected
    When the player presses T
    Then the player has heard "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2" 2 times
    And the repetition of "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2" interrupts what was being spoken

  # ST-52: AC 7
  Scenario: Closing the team screen stops it being spoken
    Given the team screen appears with the first Pokémon selected
    When the team screen closes
    Then "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2" stops being spoken
    When the player presses T
    Then the player has heard "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2" 1 time

  # ST-53: AC 1
  Scenario: The menu of a Pokémon is heard with the game's question
    Given the team screen appears with the first Pokémon selected
    When the menu of the Pokémon appears under "¿Qué hacer con Turtwig?" with "Datos" selected
    Then the last thing the player hears is "¿Qué hacer con Turtwig? Datos, 1 de 4"
    And "¿Qué hacer con Turtwig? Datos, 1 de 4" interrupts what was being spoken

  # ST-53: AC 2
  Scenario: Moving in the menu of a Pokémon says the new option
    Given the menu of the first Pokémon appears with "Datos" selected
    When the player presses down and the menu of the Pokémon selects "Mover"
    Then the player hears "Mover, 2 de 4"
    And "Mover, 2 de 4" interrupts what was being spoken
    When the player presses T
    Then the player has heard "Mover, 2 de 4" 2 times

  # ST-53: AC 2
  Scenario: A field move is an option of the menu of a Pokémon
    Given the first Pokémon knows the field move "Corte"
    And the menu of the first Pokémon appears with "Datos" selected
    When the player presses down and the menu of the Pokémon selects "Corte"
    Then the last thing the player hears is "Corte, 2 de 5"

  # ST-53: AC 3
  Scenario: The menu of the item of a Pokémon is heard with its question
    Given the menu of the first Pokémon appears with "Objeto" selected
    When the menu of the item appears under "¿Qué hacer con el objeto?" with "Dar" selected
    Then the last thing the player hears is "¿Qué hacer con el objeto? Dar, 1 de 3"

  # ST-53: AC 2
  Scenario: Pressing past the end of the menu of the item says the same option again
    Given the menu of the item of the first Pokémon appears with "Dar" selected
    When the player presses up and the menu of the item stays on "Dar"
    Then the last thing the player hears is "Dar, 1 de 3"
    And "Dar, 1 de 3" interrupts what was being spoken

  # ST-53: AC 4
  Scenario: Leaving the menu of a Pokémon says the Pokémon again
    Given the menu of the first Pokémon appears with "Datos" selected
    When the menu of the Pokémon closes
    Then the last thing the player hears is "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2"
    And the player has heard "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2" 2 times

  # ST-53: AC 5
  Scenario: Changing the order says what is asked and each Pokémon
    Given the menu of the first Pokémon appears with "Mover" selected
    When the player chooses to change the order and the game asks "¿Adónde?"
    Then the last thing the player hears is "¿Adónde?"
    When the player presses right and the team screen selects the second Pokémon
    Then the last thing the player hears is "Starly, nivel 3, hembra, 14 de 14 PS, 2 de 2"
    When the player confirms and the two Pokémon change places
    Then the last thing the player hears is "Turtwig, nivel 5, macho, 17 de 23 PS, 2 de 2"

  # ST-53: AC 4, 6
  Scenario: T says again what the game writes after taking an item
    Given the menu of the item of the first Pokémon appears with "Quitar" selected
    When the player takes the item and the team screen says "Has guardado la Baya."
    And the player presses T
    Then the player has heard "Has guardado la Baya." 2 times
    When the player closes the message of the team screen
    Then the last thing the player hears is "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2"

  # ST-86: AC 6
  @pending
  Scenario: Giving an item says what the game writes and then the Pokémon
    Given the pocket "Botiquín" has:
      | item | quantity | description       |
      | Tila | 3        | Calma los nervios |
    And the Bag opens to give an item to the second Pokémon on the pocket "Botiquín", with "Tila" selected
    And the player is still hearing "Botiquín, 1 objeto. Tila, 3 unidades, 1 de 2"
    When the player chooses "Tila" and the team screen says "Starly ya tiene la Tila."
    Then "Botiquín, 1 objeto. Tila, 3 unidades, 1 de 2" stops being spoken
    And the last thing the player hears is "Starly ya tiene la Tila."
    And the player has heard "Starly, nivel 3, hembra, 14 de 14 PS, 2 de 2" 0 times
    When the player presses T
    Then the player has heard "Starly ya tiene la Tila." 2 times
    When the player closes the message of the team screen
    Then the last thing the player hears is "Starly, nivel 3, hembra, 14 de 14 PS, lleva objeto, 2 de 2"

  # ST-86: AC 7
  @pending
  Scenario: Giving an item to a Pokémon that holds one asks whether to swap it
    Given the pocket "Botiquín" has:
      | item | quantity | description       |
      | Tila | 3        | Calma los nervios |
    And the second Pokémon already holds an item
    And the Bag opens to give an item to the second Pokémon on the pocket "Botiquín", with "Tila" selected
    And the player is still hearing "Botiquín, 1 objeto. Tila, 3 unidades, 1 de 2"
    When the player chooses "Tila" and the team screen asks "¿Cambiar el objeto?" with "Vale" selected
    Then "Botiquín, 1 objeto. Tila, 3 unidades, 1 de 2" stops being spoken
    And the player hears "Vale, 1 de 2" after "¿Cambiar el objeto?"
    And nothing interrupted "¿Cambiar el objeto?"
    When the player presses down and the team screen's answer "Paso" is selected
    Then "Paso, 2 de 2" interrupts "Vale, 1 de 2"

  # ST-86: AC 7
  @pending
  Scenario: T repeats the question of swapping the item and then the answer
    Given the pocket "Botiquín" has:
      | item | quantity | description       |
      | Tila | 3        | Calma los nervios |
    And the second Pokémon already holds an item
    And the Bag opens to give an item to the second Pokémon on the pocket "Botiquín", with "Tila" selected
    And the player is still hearing "Botiquín, 1 objeto. Tila, 3 unidades, 1 de 2"
    And the player chooses "Tila" and the team screen asks "¿Cambiar el objeto?" with "Vale" selected
    When the player presses T
    Then the repetition of "¿Cambiar el objeto?" interrupts what was being spoken
    And the player hears "Vale, 1 de 2" after "¿Cambiar el objeto?"
    And the player has heard "Vale, 1 de 2" 2 times

  # ST-86: AC 6, 8
  @pending
  Scenario: Swapping the item says what the game writes and then the Pokémon
    Given the pocket "Botiquín" has:
      | item | quantity | description       |
      | Tila | 3        | Calma los nervios |
    And the second Pokémon already holds an item
    And the Bag opens to give an item to the second Pokémon on the pocket "Botiquín", with "Tila" selected
    And the player is still hearing "Botiquín, 1 objeto. Tila, 3 unidades, 1 de 2"
    And the player chooses "Tila" and the team screen asks "¿Cambiar el objeto?" with "Vale" selected
    And the player is still hearing "Vale, 1 de 2"
    When the player answers "Vale" and the team screen says "Cambiado por la Tila."
    Then "Vale, 1 de 2" stops being spoken
    And the last thing the player hears is "Cambiado por la Tila."
    When the player closes the message of the team screen
    Then the last thing the player hears is "Starly, nivel 3, hembra, 14 de 14 PS, lleva objeto, 2 de 2"

  # ST-86: AC 8
  @pending
  Scenario: Not swapping the item says the Pokémon again
    Given the pocket "Botiquín" has:
      | item | quantity | description       |
      | Tila | 3        | Calma los nervios |
    And the second Pokémon already holds an item
    And the Bag opens to give an item to the second Pokémon on the pocket "Botiquín", with "Tila" selected
    And the player is still hearing "Botiquín, 1 objeto. Tila, 3 unidades, 1 de 2"
    And the player chooses "Tila" and the team screen asks "¿Cambiar el objeto?" with "Vale" selected
    And the player presses down and the team screen's answer "Paso" is selected
    And the player is still hearing "Paso, 2 de 2"
    When the player answers "Paso" and the team screen goes back to choosing
    Then "Paso, 2 de 2" stops being spoken
    And the last thing the player hears is "Starly, nivel 3, hembra, 14 de 14 PS, lleva objeto, 2 de 2"
