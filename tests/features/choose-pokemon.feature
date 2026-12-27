Feature: Choosing a Pokémon for something
  The player hears the team screen when a person asks for a Pokémon, or to use,
  give or teach something from the Bag. The game's sentences here are invented:
  its own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player's team is:
      | name    | level | gender | hp | max hp |
      | Turtwig | 5     | male   | 17 | 23     |
      | Starly  | 3     | female | 14 | 14     |

  # ST-87: AC 1
  @pending
  Scenario: A person who asks for a Pokémon is heard with the selected one
    When a person opens the team screen, which asks "Escoge a alguien.", with the first Pokémon selected
    Then the last thing the player hears is "Escoge a alguien. Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2"
    When time passes and the player presses nothing
    Then the player has heard "Escoge a alguien. Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2" 1 time

  # ST-87: AC 1
  @pending
  Scenario: Using an item asks for a Pokémon and says the selected one
    When the team screen opens to use an item, asking "¿Con quién lo usas?", with the first Pokémon selected
    Then the last thing the player hears is "¿Con quién lo usas? Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2"

  # ST-87: AC 1
  @pending
  Scenario: Giving an item asks for a Pokémon and says the selected one
    When the team screen opens to give an item, asking "¿Quién se lo queda?", with the first Pokémon selected
    Then the last thing the player hears is "¿Quién se lo queda? Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2"

  # ST-87: AC 2
  @pending
  Scenario: Moving while choosing a Pokémon says only the new one
    Given a person opens the team screen, which asks "Escoge a alguien.", with the first Pokémon selected
    When the player presses right and the team screen selects the second Pokémon
    Then the last thing the player hears is "Starly, nivel 3, hembra, 14 de 14 PS, 2 de 2"
    And "Starly, nivel 3, hembra, 14 de 14 PS, 2 de 2" interrupts what was being spoken

  # ST-87: AC 2
  @pending
  Scenario: The button that leaves is heard by its word while choosing a Pokémon
    Given a person opens the team screen, which asks "Escoge a alguien.", with the second Pokémon selected
    When the player presses down and the team screen selects the button "Salir"
    Then the last thing the player hears is "Salir"

  # ST-87: AC 2
  @pending
  Scenario: T says the selected Pokémon without what the screen asks
    Given a person opens the team screen, which asks "Escoge a alguien.", with the first Pokémon selected
    When the player presses T
    Then the last thing the player hears is "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2"
    And "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2" interrupts what was being spoken

  # ST-87: AC 1, 3
  @pending
  Scenario: Teaching a move says whether each Pokémon can learn it
    Given the screen to teach a move shows "Vale" for the first Pokémon and "No vale" for the second
    When the team screen opens to teach a move, asking "¿Quién aprende?", with the first Pokémon selected
    Then the last thing the player hears is "¿Quién aprende? Turtwig, Vale, nivel 5, macho, 1 de 2"
    When the player presses right and the team screen selects the second Pokémon
    Then the last thing the player hears is "Starly, No vale, nivel 3, hembra, 2 de 2"

  # ST-87: AC 1, 3
  @pending
  Scenario: An evolution stone says whether it works on each Pokémon
    Given the screen to use an evolution stone shows "No sirve" for the first Pokémon and "Sirve" for the second
    When the team screen opens to use an evolution stone, asking "¿Con quién lo usas?", with the first Pokémon selected
    Then the last thing the player hears is "¿Con quién lo usas? Turtwig, No sirve, nivel 5, macho, 1 de 2"
    When the player presses right and the team screen selects the second Pokémon
    Then the last thing the player hears is "Starly, Sirve, nivel 3, hembra, 2 de 2"

  # ST-87: AC 3
  @pending
  Scenario: A status condition and a held item are heard while teaching a move
    Given the first Pokémon is poisoned and holds an item
    And the screen to teach a move shows "Ya lo sabe" for the first Pokémon and "Vale" for the second
    When the team screen opens to teach a move, asking "¿Quién aprende?", with the first Pokémon selected
    Then the last thing the player hears is "¿Quién aprende? Turtwig, Ya lo sabe, nivel 5, macho, envenenado, lleva objeto, 1 de 2"

  # ST-87: AC 4
  @pending
  Scenario: An egg is heard with its word while teaching a move
    Given the second Pokémon is an egg
    And the screen to teach a move shows "Vale" for the first Pokémon and "No vale" for the second
    When the team screen opens to teach a move, asking "¿Quién aprende?", with the second Pokémon selected
    Then the last thing the player hears is "¿Quién aprende? Huevo, No vale, 2 de 2"

  # ST-87: AC 4
  @pending
  Scenario: An egg is heard as an egg when a person asks for a Pokémon
    Given the second Pokémon is an egg
    When a person opens the team screen, which asks "Escoge a alguien.", with the second Pokémon selected
    Then the last thing the player hears is "Escoge a alguien. Huevo, 2 de 2"

  # ST-87: AC 5
  @pending
  Scenario: The Day Care's menu of a Pokémon is heard with its question
    Given the Day Care opens the team screen, which asks "Escoge a alguien.", with the first Pokémon selected
    When the Day Care's menu appears under "¿Se queda Turtwig?" with "Dejar" selected, of 3 options
    Then the last thing the player hears is "¿Se queda Turtwig? Dejar, 1 de 3"
    When the player presses down and the Day Care's menu selects "Datos"
    Then the last thing the player hears is "Datos, 2 de 3"

  # ST-87: AC 5
  @pending
  Scenario: The moves whose PP an item restores are heard with the question
    Given the team screen opens to use an item, asking "¿Con quién lo usas?", with the first Pokémon selected
    When the list of moves appears under "¿Qué movimiento?" with "Soplido" selected, of 4 moves
    Then the last thing the player hears is "¿Qué movimiento? Soplido, 1 de 4"
    And "¿Qué movimiento? Soplido, 1 de 4" interrupts what was being spoken
    When the player presses down and the list of moves selects "Pisotón"
    Then the last thing the player hears is "Pisotón, 2 de 4"

  # ST-87: AC 5
  @pending
  Scenario: Leaving the list of moves says the Pokémon again
    Given the team screen opens to use an item, asking "¿Con quién lo usas?", with the first Pokémon selected
    And the list of moves appears under "¿Qué movimiento?" with "Soplido" selected, of 4 moves
    When the list of moves closes
    Then the last thing the player hears is "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2"

  # ST-87: AC 1, 6
  @pending
  Scenario: T says again what the screen writes after using an item
    Given the team screen opens to use an item, asking "¿Con quién lo usas?", with the first Pokémon selected
    And the player has heard "¿Con quién lo usas? Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2" 1 time
    When the player presses A and the team screen says "No pasa nada."
    And the player presses T
    Then the player has heard "No pasa nada." 2 times

  # ST-87: AC 7
  @pending
  Scenario: The Yes/No of swapping an item is heard after its question
    Given the team screen opens to give an item, asking "¿Quién se lo queda?", with the first Pokémon selected
    And the player is still hearing the page "¿Los cambias?"
    When the team screen's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    And time passes and the player presses nothing
    Then the player hears "Vale, 1 de 2" after "¿Los cambias?"
    And nothing interrupted "¿Los cambias?"
    And the player has heard "Vale, 1 de 2" 1 time

  # ST-87: AC 7
  @pending
  Scenario: Moving in the Yes/No of the team screen says the new answer at once
    Given the team screen opens to teach a move, asking "¿Quién aprende?", with the first Pokémon selected
    And the player is still hearing the page "¿Olvida algo?"
    And the team screen's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    When the player presses down and "Paso" is selected
    Then "Paso, 2 de 2" interrupts "¿Olvida algo?"
    And the last thing the player hears is "Paso, 2 de 2"

  # ST-87: AC 7
  @pending
  Scenario: T says the team screen's question and then the selected answer
    Given the team screen opens to teach a move, asking "¿Quién aprende?", with the first Pokémon selected
    And the game has finished writing the page "¿Olvida algo?"
    And the team screen's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    When the player presses T
    Then the player has heard "¿Olvida algo?" 2 times
    And the player has heard "Vale, 1 de 2" 2 times

  # ST-87: AC 7
  @pending
  Scenario: Answering the team screen's Yes/No stops the answer being spoken
    Given the team screen opens to teach a move, asking "¿Quién aprende?", with the first Pokémon selected
    And the team screen's Yes/No appears with the options "Vale" and "Paso", with "Paso" selected
    And the player is still hearing "Paso, 2 de 2"
    When the player presses A, the team screen's Yes/No closes and the game starts the page "Otra vez será"
    Then "Paso, 2 de 2" stops being spoken
    And the last thing the player hears is "Otra vez será"

  # ST-87: AC 7, 8
  @pending
  Scenario: Coming back to go on teaching a move says only what the screen writes
    Given the team screen comes back from choosing the move to forget and says "¿Lo dejamos?"
    When the team screen's Yes/No appears with the options "Vale" and "Paso", with "Vale" selected
    Then the last thing the player hears is "Vale, 1 de 2"
    And the player has heard "¿Lo dejamos?" 1 time
    And the player has heard "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2" 0 times

  # ST-87: AC 9
  @pending
  Scenario: Closing the screen to choose a Pokémon stops it being spoken
    Given a person opens the team screen, which asks "Escoge a alguien.", with the first Pokémon selected
    When the team screen closes
    Then "Escoge a alguien. Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2" stops being spoken
    When the player presses T
    Then the player has heard "Turtwig, nivel 5, macho, 17 de 23 PS, 1 de 2" 0 times
