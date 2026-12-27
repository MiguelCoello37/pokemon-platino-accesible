Feature: Bag
  The player hears the pockets and the items of the Bag opened from the start
  menu, and T says the description of the selected entry. The items here are
  invented: the game's own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the pocket "Botiquín" has:
      | item   | quantity | description       |
      | Tila   | 3        | Calma los nervios |
      | Jarabe | 12       | Sabe a fresa      |

  # ST-27: AC 1, 2
  Scenario: Opening the Bag says the pocket, its items and the selected entry
    When the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    Then the last thing the player hears is "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"

  # ST-27: AC 1
  Scenario: The Bag is heard once while nothing moves
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    When time passes and the player presses nothing
    Then the player has heard "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3" 1 time

  # ST-27: AC 1
  Scenario: The Bag is heard again on the way back from another screen
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    When the Bag opens another screen and comes back with "Tila" selected
    Then the player has heard "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3" 2 times

  # ST-27: AC 1
  Scenario: One item and one unit are said in singular
    Given the pocket "Objetos" has:
      | item   | quantity | description   |
      | Cuerda | 1        | Mide un metro |
    When the Bag appears from the start menu on the pocket "Objetos", with "Cuerda" selected
    Then the last thing the player hears is "Objetos, 1 objeto. Cuerda, 1 unidad, 1 de 2"

  # ST-27: AC 2
  Scenario: An empty pocket says it has no items
    Given the pocket "Cartas" is empty
    When the Bag appears from the start menu on the pocket "Cartas", with the entry that closes it selected
    Then the last thing the player hears is "Cartas, 0 objetos. Cerrar bolsa, 1 de 1"

  # ST-27: AC 3
  Scenario Outline: Changing pocket stops what is being spoken and says the new one
    Given the pocket "Objetos" is empty
    And the pocket "Objetos clave" is empty
    And the Bag appears from the start menu on the pocket "<from>"
    And the player is still hearing the pocket "<from>"
    When the player presses <key>
    Then the pocket "<from>" stops being spoken
    When the Bag shows the pocket "<to>"
    Then the last thing the player hears is "<heard>"

    Examples: one step
      | from     | key   | to       | heard                                         |
      | Objetos  | right | Botiquín | Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3 |
      | Botiquín | left  | Objetos  | Objetos, 0 objetos. Cerrar bolsa, 1 de 1      |

    Examples: going round
      | from          | key   | to            | heard                                          |
      | Objetos       | left  | Objetos clave | Objetos clave, 0 objetos. Cerrar bolsa, 1 de 1 |
      | Objetos clave | right | Objetos       | Objetos, 0 objetos. Cerrar bolsa, 1 de 1       |

  # ST-27: AC 3
  Scenario: Passing several pockets quickly says only the last one
    Given the pocket "Objetos" is empty
    And the pocket "Poké Balls" is empty
    And the Bag appears from the start menu on the pocket "Objetos"
    When the player presses right twice quickly and the Bag shows the pocket "Poké Balls"
    Then the last thing the player hears is "Poké Balls, 0 objetos. Cerrar bolsa, 1 de 1"
    And the player has heard "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3" 0 times

  # ST-27: AC 2, 4
  Scenario: Moving through a pocket says only the new entry
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    When the player presses down and "Jarabe" is selected
    Then "Jarabe, 12 unidades, 2 de 3" interrupts "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"
    When the player presses down and the entry that closes the Bag is selected
    Then "Cerrar bolsa, 3 de 3" interrupts "Jarabe, 12 unidades, 2 de 3"
    And the last thing the player hears is "Cerrar bolsa, 3 de 3"

  # ST-27: AC 5
  Scenario: Pressing past the end of a pocket says the same entry again
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    When the player presses up and the selection doesn't move
    Then "Tila, 3 unidades, 1 de 3" interrupts "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"
    When the player goes down to the entry that closes the Bag
    And the player presses down and the selection doesn't move
    Then the player has heard "Cerrar bolsa, 3 de 3" 2 times
    And the repetition of "Cerrar bolsa, 3 de 3" interrupts what was being spoken

  # ST-27: AC 6
  Scenario: TMs, HMs and berries are heard with their number
    Given the pocket "MT y MO" has the TM 26 of the move "Siesta", 1 unit, and the HM 1 of the move "Paseo"
    And the pocket "Bayas" has 3 units of the berry number 1, "Baya Roja"
    When the Bag appears from the start menu on the pocket "MT y MO", with the TM 26 selected
    Then the last thing the player hears is "MT y MO, 2 objetos. MT26 Siesta, 1 unidad, 1 de 3"
    When the player presses down and the HM 1 is selected
    Then the last thing the player hears is "MO1 Paseo, 2 de 3"
    When the player presses right and the Bag goes to the pocket "Bayas"
    Then the last thing the player hears is "Bayas, 1 objeto. 1. Baya Roja, 3 unidades, 1 de 2"

  # ST-27: AC 6
  Scenario: A TM below ten is heard with the game's zero
    Given the pocket "MT y MO" has the TM 1 of the move "Siesta", 2 units
    When the Bag appears from the start menu on the pocket "MT y MO", with the TM 1 selected
    Then the last thing the player hears is "MT y MO, 1 objeto. MT01 Siesta, 2 unidades, 1 de 2"

  # ST-27: AC 7
  Scenario: Key items are heard without quantity
    Given the pocket "Objetos clave" has the key items "Patines" and "Linterna", with "Linterna" assigned to the Y button
    When the Bag appears from the start menu on the pocket "Objetos clave", with "Patines" selected
    Then the last thing the player hears is "Objetos clave, 2 objetos. Patines, 1 de 3"
    When the player presses down and "Linterna" is selected
    Then the last thing the player hears is "Linterna, asignado, 2 de 3"

  # ST-27: AC 8
  Scenario Outline: Each pocket is heard by its whole name
    Given the game's pocket number <number> is empty
    When the Bag appears from the start menu on the game's pocket number <number>
    Then the last thing the player hears is "<name>, 0 objetos. Cerrar bolsa, 1 de 1"

    Examples: numbered as the game does
      | number | name               |
      | 0      | Objetos            |
      | 1      | Botiquín           |
      | 2      | Poké Balls         |
      | 3      | MT y MO            |
      | 4      | Bayas              |
      | 5      | Cartas             |
      | 6      | Objetos de batalla |
      | 7      | Objetos clave      |

  # ST-27: AC 9
  Scenario: T says only the description of the selected entry
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    When the player presses T
    Then "Calma los nervios" interrupts "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"
    And the last thing the player hears is "Calma los nervios"

  # ST-27: AC 10
  Scenario: Choosing an item stops the entry being spoken, and T says nothing in its menu
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    And the player presses T
    And the player is still hearing "Calma los nervios"
    When the player presses A and the menu of "Tila" opens
    Then "Calma los nervios" stops being spoken
    When the player presses T
    Then the player has heard "Calma los nervios" 1 time

  # ST-27: AC 10
  Scenario: Back from an item's menu the selected entry is heard
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    And the player presses A and the menu of "Tila" opens
    When the menu closes with 2 units of "Tila" left
    Then the last thing the player hears is "Tila, 2 unidades, 1 de 3"

  # ST-27: AC 10
  Scenario: After moving an item with Select the selected entry is heard
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    And the player presses Select to move "Tila"
    When the player presses B and the list comes back with "Tila" selected
    Then the last thing the player hears is "Tila, 3 unidades, 1 de 3"

  # ST-27: AC 11
  Scenario: Closing the Bag stops the entry being spoken
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    And the player is still hearing "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"
    When the player presses B and the Bag closes
    Then "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3" stops being spoken

  # ST-27: AC 11
  Scenario: T doesn't say a description once the Bag has closed
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    And the player presses T
    And the player has heard "Calma los nervios" 1 time
    And the player presses B and the Bag closes
    When the player presses T
    Then the player has heard "Calma los nervios" 1 time

  # ST-86: AC 1
  @pending
  Scenario Outline: The Bag opened from another screen says the pocket, its items and the selected entry
    Given the pocket "Bayas" has 3 units of the berry number 1, "Baya Roja"
    When the Bag opens to <purpose> on the pocket "<pocket>", with its first item selected
    Then the last thing the player hears is "<heard>"

    Examples:
      | purpose                               | pocket   | heard                                             |
      | give an item to a Pokémon of the team | Botiquín | Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3     |
      | give an item to a Pokémon of the PC   | Botiquín | Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3     |
      | plant a berry                         | Bayas    | Bayas, 1 objeto. 1. Baya Roja, 3 unidades, 1 de 2 |
      | cook Poffins                          | Bayas    | Bayas, 1 objeto. 1. Baya Roja, 3 unidades, 1 de 2 |

  # ST-86: AC 1
  @pending
  Scenario: Moving in the Bag opened to give an item is heard as from the start menu
    Given the Bag opens to give an item to a Pokémon of the team on the pocket "Botiquín", with "Tila" selected
    When the player presses down and "Jarabe" is selected
    Then "Jarabe, 12 unidades, 2 de 3" interrupts "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"
    When the player goes down to the entry that closes the Bag
    And the player presses down and the selection doesn't move
    Then the player has heard "Cerrar bolsa, 3 de 3" 2 times

  # ST-86: AC 1
  @pending
  Scenario: Changing pocket in the Bag opened to give an item says the new one
    Given the pocket "Objetos" is empty
    And the Bag opens to give an item to a Pokémon of the team on the pocket "Objetos"
    And the player is still hearing the pocket "Objetos"
    When the player presses right
    Then the pocket "Objetos" stops being spoken
    When the Bag shows the pocket "Botiquín"
    Then the last thing the player hears is "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"

  # ST-86: AC 2
  @pending
  Scenario: Left and right say nothing in a Bag with only the berries
    Given the pocket "Bayas" has 3 units of the berry number 1, "Baya Roja"
    And the Bag opens to plant a berry on the pocket "Bayas", with "Baya Roja" selected
    When the player presses right and the pocket doesn't change
    And the player presses left and the pocket doesn't change
    Then the player has heard "Bayas, 1 objeto. 1. Baya Roja, 3 unidades, 1 de 2" 1 time
    And the last thing the player hears is "Bayas, 1 objeto. 1. Baya Roja, 3 unidades, 1 de 2"

  # ST-86: AC 3
  @pending
  Scenario Outline: T says the description in the Bag opened from another screen
    Given the Bag opens to <purpose> on the pocket "Botiquín", with "Tila" selected
    When the player presses T
    Then "Calma los nervios" interrupts "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"

    Examples:
      | purpose                               |
      | give an item to a Pokémon of the team |
      | give an item to a Pokémon of the PC   |

  # ST-86: AC 4
  @pending
  Scenario: N says the Poffins in the Bag opened to cook them
    Given the pocket "Bayas" has 3 units of the berry number 1, "Baya Roja"
    And the player has 12 Poffins
    And the Bag opens to cook Poffins on the pocket "Bayas", with "Baya Roja" selected
    When the player presses N
    Then "Tienes 12 pokochos de 100" interrupts "Bayas, 1 objeto. 1. Baya Roja, 3 unidades, 1 de 2"
    And the last thing the player hears is "Tienes 12 pokochos de 100"

  # ST-86: AC 4
  @pending
  Scenario: N says nothing in a Bag that shows no Poffins
    Given the player has 12 Poffins
    And the Bag opens to give an item to a Pokémon of the team on the pocket "Botiquín", with "Tila" selected
    When the player presses N
    Then the player has heard "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3" 1 time
    And the last thing the player hears is "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"

  # ST-86: AC 5
  @pending
  Scenario Outline: An item that can't be held says the game's answer and then the entry again
    Given the pocket "Objetos clave" has the key items "Patines" and "Linterna", with "Linterna" assigned to the Y button
    And the Bag opens to <purpose> on the pocket "Objetos clave", with "Patines" selected
    When the player presses A and the Bag says "Patines no se puede dar."
    Then the last thing the player hears is "Patines no se puede dar."
    When the player presses T
    Then the player has heard "Patines no se puede dar." 2 times
    When the player closes the message of the Bag
    Then the last thing the player hears is "Patines, 1 de 3"

    Examples:
      | purpose                               |
      | give an item to a Pokémon of the team |
      | give an item to a Pokémon of the PC   |

  # ST-86: AC 1
  @pending
  Scenario Outline: Closing the Bag opened from another screen stops the entry being spoken
    Given the pocket "Bayas" has 3 units of the berry number 1, "Baya Roja"
    And the Bag opens to <purpose> on the pocket "Bayas", with "Baya Roja" selected
    And the player is still hearing "Bayas, 1 objeto. 1. Baya Roja, 3 unidades, 1 de 2"
    When the player presses B and the Bag closes
    Then "Bayas, 1 objeto. 1. Baya Roja, 3 unidades, 1 de 2" stops being spoken

    Examples:
      | purpose                               |
      | give an item to a Pokémon of the team |
      | give an item to a Pokémon of the PC   |
      | plant a berry                         |
      | cook Poffins                          |
