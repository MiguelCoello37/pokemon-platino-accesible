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
  @pending
  Scenario: Opening the Bag says the pocket, its items and the selected entry
    When the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    Then the last thing the player hears is "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"

  # ST-27: AC 1
  @pending
  Scenario: The Bag is heard once while nothing moves
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    When time passes and the player presses nothing
    Then the player has heard "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3" 1 time

  # ST-27: AC 1
  @pending
  Scenario: The Bag is heard again on the way back from another screen
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    When the Bag opens another screen and comes back with "Tila" selected
    Then the player has heard "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3" 2 times

  # ST-27: AC 1
  @pending
  Scenario: One item and one unit are said in singular
    Given the pocket "Objetos" has:
      | item   | quantity | description   |
      | Cuerda | 1        | Mide un metro |
    When the Bag appears from the start menu on the pocket "Objetos", with "Cuerda" selected
    Then the last thing the player hears is "Objetos, 1 objeto. Cuerda, 1 unidad, 1 de 2"

  # ST-27: AC 2
  @pending
  Scenario: An empty pocket says it has no items
    Given the pocket "Cartas" is empty
    When the Bag appears from the start menu on the pocket "Cartas", with the entry that closes it selected
    Then the last thing the player hears is "Cartas, 0 objetos. Cerrar bolsa, 1 de 1"

  # ST-27: AC 3
  @pending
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
  @pending
  Scenario: Passing several pockets quickly says only the last one
    Given the pocket "Objetos" is empty
    And the pocket "Poké Balls" is empty
    And the Bag appears from the start menu on the pocket "Objetos"
    When the player presses right twice quickly and the Bag shows the pocket "Poké Balls"
    Then the last thing the player hears is "Poké Balls, 0 objetos. Cerrar bolsa, 1 de 1"
    And the player has heard "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3" 0 times

  # ST-27: AC 2, 4
  @pending
  Scenario: Moving through a pocket says only the new entry
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    When the player presses down and "Jarabe" is selected
    Then "Jarabe, 12 unidades, 2 de 3" interrupts "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"
    When the player presses down and the entry that closes the Bag is selected
    Then "Cerrar bolsa, 3 de 3" interrupts "Jarabe, 12 unidades, 2 de 3"
    And the last thing the player hears is "Cerrar bolsa, 3 de 3"

  # ST-27: AC 5
  @pending
  Scenario: Pressing past the end of a pocket says the same entry again
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    When the player presses up and the selection doesn't move
    Then "Tila, 3 unidades, 1 de 3" interrupts "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"
    When the player goes down to the entry that closes the Bag
    And the player presses down and the selection doesn't move
    Then the player has heard "Cerrar bolsa, 3 de 3" 2 times
    And the repetition of "Cerrar bolsa, 3 de 3" interrupts what was being spoken

  # ST-27: AC 6
  @pending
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
  @pending
  Scenario: A TM below ten is heard with the game's zero
    Given the pocket "MT y MO" has the TM 1 of the move "Siesta", 2 units
    When the Bag appears from the start menu on the pocket "MT y MO", with the TM 1 selected
    Then the last thing the player hears is "MT y MO, 1 objeto. MT01 Siesta, 2 unidades, 1 de 2"

  # ST-27: AC 7
  @pending
  Scenario: Key items are heard without quantity
    Given the pocket "Objetos clave" has the key items "Patines" and "Linterna", with "Linterna" assigned to the Y button
    When the Bag appears from the start menu on the pocket "Objetos clave", with "Patines" selected
    Then the last thing the player hears is "Objetos clave, 2 objetos. Patines, 1 de 3"
    When the player presses down and "Linterna" is selected
    Then the last thing the player hears is "Linterna, asignado, 2 de 3"

  # ST-27: AC 8
  @pending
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
  @pending
  Scenario: T says only the description of the selected entry
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    When the player presses T
    Then "Calma los nervios" interrupts "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"
    And the last thing the player hears is "Calma los nervios"

  # ST-27: AC 10
  @pending
  Scenario: Choosing an item stops the entry being spoken, and T says nothing in its menu
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    And the player presses T
    And the player is still hearing "Calma los nervios"
    When the player presses A and the menu of "Tila" opens
    Then "Calma los nervios" stops being spoken
    When the player presses T
    Then the player has heard "Calma los nervios" 1 time

  # ST-27: AC 10
  @pending
  Scenario: Back from an item's menu the selected entry is heard
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    And the player presses A and the menu of "Tila" opens
    When the menu closes with 2 units of "Tila" left
    Then the last thing the player hears is "Tila, 2 unidades, 1 de 3"

  # ST-27: AC 10
  @pending
  Scenario: After moving an item with Select the selected entry is heard
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    And the player presses Select to move "Tila"
    When the player presses B and the list comes back with "Tila" selected
    Then the last thing the player hears is "Tila, 3 unidades, 1 de 3"

  # ST-27: AC 11
  @pending
  Scenario: Closing the Bag stops the entry being spoken
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    And the player is still hearing "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"
    When the player presses B and the Bag closes
    Then "Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3" stops being spoken

  # ST-27: AC 11
  @pending
  Scenario: T doesn't say a description once the Bag has closed
    Given the Bag appears from the start menu on the pocket "Botiquín", with "Tila" selected
    And the player presses T
    And the player has heard "Calma los nervios" 1 time
    And the player presses B and the Bag closes
    When the player presses T
    Then the player has heard "Calma los nervios" 1 time
