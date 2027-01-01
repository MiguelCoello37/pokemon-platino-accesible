Feature: The Bag in a battle
  The player hears the pockets of the battle Bag, the items of each and the sheet of the item
  they choose. The game's sentences here are invented: its own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the battle pocket "Restaurar PS/PP" holds 8 items:
      | item         | quantity |
      | Poción       | 3        |
      | Superpoción  | 2        |
      | Hiperpoción  | 1        |
      | Éter         | 4        |
      | Revivir      | 2        |
      | Limonada     | 5        |
      | Agua Fresca  | 6        |
      | Leche Mu-mu  | 1        |
    And the battle pocket "Poké Balls" holds no items
    And the battle pocket "Curación estados" holds 1 item:
      | item         | quantity |
      | Antídoto     | 1        |
    And the battle pocket "Obj. combate" holds 1 item:
      | item         | quantity |
      | Ataque X     | 2        |
    And the item "Poción" is described as "Cura 20 PS de un Pokémon."

  # ST-72: AC 1
  Scenario: The battle Bag says its selected button
    When the battle Bag appears with the pocket "Restaurar PS/PP" selected
    And time passes and the player presses nothing
    Then the last thing the player hears is "Restaurar PS y PP"
    And the player has heard "Restaurar PS y PP" 1 time

  # ISSUE-11
  Scenario: The battle Bag is heard the first time it is opened in a battle
    Given the game asks "¿Qué hará Turtwig?" and the actions menu appears with "bottom left" selected
    When the battle Bag appears with the pocket "Restaurar PS/PP" selected
    Then the last thing the player hears is "Restaurar PS y PP"
    When the player presses T
    Then the player has heard "Restaurar PS y PP" 2 times

  # ST-72: AC 2, 3
  Scenario Outline: The buttons of the battle Bag are heard by their whole names
    Given no item has been used in this battle
    And the battle Bag appears with <from> selected
    When the player presses <key> and <to> is selected in the battle Bag
    Then the last thing the player hears is "<heard>"

    Examples:
      | from                            | key   | to                              | heard                            |
      | the pocket "Restaurar PS/PP"    | right | the pocket "Poké Balls"         | Poké Balls                       |
      | the pocket "Restaurar PS/PP"    | down  | the pocket "Curación estados"   | Curación estados                 |
      | the pocket "Poké Balls"         | down  | the pocket "Obj. combate"       | Objetos de combate               |
      | the pocket "Curación estados"   | down  | the button of the item used last | Último objeto usado, ninguno    |
      | the button of the item used last | right | the go back button             | Volver                           |

  # ST-72: AC 2
  Scenario: The button of the item used last says which item it is
    Given the item used last in this battle is "Poción"
    When the battle Bag appears with the button of the item used last selected
    Then the last thing the player hears is "Último objeto usado, Poción"

  # ST-72: AC 3
  Scenario: Moving in the battle Bag says only the new button
    Given the battle Bag appears with the pocket "Restaurar PS/PP" selected
    And the player is still hearing "Restaurar PS y PP"
    When the player presses right and the pocket "Poké Balls" is selected in the battle Bag
    Then "Poké Balls" interrupts "Restaurar PS y PP"

  # ST-72: AC 3
  Scenario: A press at the edge of the battle Bag says nothing
    Given the battle Bag appears with the pocket "Restaurar PS/PP" selected
    And the player is still hearing "Restaurar PS y PP"
    When the player presses up and the selection doesn't move in the battle Bag
    Then the player has heard "Restaurar PS y PP" 1 time
    And nothing interrupted "Restaurar PS y PP"

  # ST-72: AC 3
  Scenario: T says the selected button of the battle Bag again
    Given the battle Bag appears with the pocket "Poké Balls" selected
    And the player is still hearing "Poké Balls"
    When the player presses T
    Then "Poké Balls" interrupts "Poké Balls"

  # ST-72: AC 4
  Scenario: Choosing a pocket says the pocket, its items and the selected entry
    Given the battle Bag appears with the pocket "Restaurar PS/PP" selected
    And the player is still hearing "Restaurar PS y PP"
    When the player chooses it and the pocket appears on page 1 with "Poción" selected
    And time passes and the player presses nothing
    Then "Restaurar PS y PP, 8 objetos. Poción, 3 unidades, 1 de 8" interrupts "Restaurar PS y PP"
    And the player has heard "Restaurar PS y PP, 8 objetos. Poción, 3 unidades, 1 de 8" 1 time

  # ST-72: AC 4
  Scenario: One item and one unit are said in singular in a battle pocket
    When the pocket "Curación estados" appears on page 1 with "Antídoto" selected
    Then the last thing the player hears is "Curación estados, 1 objeto. Antídoto, 1 unidad, 1 de 1"

  # ST-72: AC 5
  Scenario: An empty battle pocket says it has no items
    When the pocket "Poké Balls" appears on page 1 with its first place selected
    Then the last thing the player hears is "Poké Balls, 0 objetos. Vacío"

  # ST-72: AC 5, 6
  Scenario Outline: Moving in a battle pocket says only the new entry
    Given the pocket "Restaurar PS/PP" appears on page <page> with <from> selected
    And the player is still hearing "<before>"
    When the player presses <key> and <to> is selected in the pocket
    Then "<after>" interrupts "<before>"

    Examples:
      | page | from                      | before                                                   | key   | to                        | after                       |
      | 1    | "Poción"                  | Restaurar PS y PP, 8 objetos. Poción, 3 unidades, 1 de 8 | right | "Superpoción"             | Superpoción, 2 unidades, 2 de 8 |
      | 2    | "Agua Fresca"             | Restaurar PS y PP, 8 objetos. Agua Fresca, 6 unidades, 7 de 8 | down  | its third place           | Vacío                       |
      | 1    | "Revivir"                 | Restaurar PS y PP, 8 objetos. Revivir, 2 unidades, 5 de 8 | down  | the previous page button  | Página anterior             |
      | 1    | the previous page button  | Página anterior                                          | right | the next page button      | Página siguiente            |
      | 1    | the next page button      | Página siguiente                                         | right | the go back button        | Volver                      |

  # ST-72: AC 6
  Scenario: The page buttons say when they do nothing
    Given the pocket "Obj. combate" appears on page 1 with "Ataque X" selected
    When the player presses down and the previous page button is selected in the pocket
    Then the last thing the player hears is "Página anterior, no disponible"
    When the player presses right and the next page button is selected in the pocket
    Then the last thing the player hears is "Página siguiente, no disponible"

  # ST-72: AC 6
  Scenario: A press at the edge of a battle pocket says nothing
    Given the pocket "Restaurar PS/PP" appears on page 1 with "Poción" selected
    And the player is still hearing "Restaurar PS y PP, 8 objetos. Poción, 3 unidades, 1 de 8"
    When the player presses up and the selection doesn't move in the pocket
    Then the player has heard "Restaurar PS y PP, 8 objetos. Poción, 3 unidades, 1 de 8" 1 time
    And nothing interrupted "Restaurar PS y PP, 8 objetos. Poción, 3 unidades, 1 de 8"

  # ST-72: AC 6
  Scenario: T says the selected entry of a battle pocket again
    Given the pocket "Restaurar PS/PP" appears on page 1 with "Superpoción" selected
    And the player is still hearing "Restaurar PS y PP, 8 objetos. Superpoción, 2 unidades, 2 de 8"
    When the player presses T
    Then "Superpoción, 2 unidades, 2 de 8" interrupts "Restaurar PS y PP, 8 objetos. Superpoción, 2 unidades, 2 de 8"

  # ST-72: AC 7
  Scenario Outline: Changing page says only the page
    Given the pocket "Restaurar PS/PP" appears on page <from> with <button> selected
    And the player is still hearing "<before>"
    When the player chooses it and the page changes to page <to> with <button> selected
    Then "<heard>" interrupts "<before>"
    And the last thing the player hears is "<heard>"

    Examples:
      | from | button                   | before           | to | heard         |
      | 1    | the next page button     | Página siguiente | 2  | Página 2 de 2 |
      | 2    | the next page button     | Página siguiente | 1  | Página 1 de 2 |
      | 1    | the previous page button | Página anterior  | 2  | Página 2 de 2 |

  # ST-72: AC 7
  Scenario: A page button that does nothing says nothing
    Given the pocket "Obj. combate" appears on page 1 with the next page button selected
    And the player is still hearing "Página siguiente, no disponible"
    When the player chooses it and the page doesn't change
    Then the player has heard "Página siguiente, no disponible" 1 time
    And nothing interrupted "Página siguiente, no disponible"

  # ST-72: AC 8
  Scenario: Choosing an item says its sheet
    Given the pocket "Restaurar PS/PP" appears on page 1 with "Poción" selected
    And the player is still hearing "Restaurar PS y PP, 8 objetos. Poción, 3 unidades, 1 de 8"
    When the player chooses it and the sheet of "Poción" appears with "Usar" selected
    Then "Poción, 3 unidades. Cura 20 PS de un Pokémon. Usar" interrupts "Restaurar PS y PP, 8 objetos. Poción, 3 unidades, 1 de 8"
    And the player has heard "Poción, 3 unidades. Cura 20 PS de un Pokémon. Usar" 1 time

  # ST-72: AC 8
  Scenario: The button of the item used last opens its sheet
    Given the item used last in this battle is "Poción"
    And the battle Bag appears with the button of the item used last selected
    And the player is still hearing "Último objeto usado, Poción"
    When the player chooses it and the sheet of "Poción" appears with "Usar" selected
    Then "Poción, 3 unidades. Cura 20 PS de un Pokémon. Usar" interrupts "Último objeto usado, Poción"

  # ST-72: AC 9
  Scenario: Moving on an item's sheet says only the new button
    Given the sheet of "Poción" appears with "Usar" selected
    And the player is still hearing "Poción, 3 unidades. Cura 20 PS de un Pokémon. Usar"
    When the player presses right and the go back button is selected on the sheet
    Then "Volver" interrupts "Poción, 3 unidades. Cura 20 PS de un Pokémon. Usar"
    When the player presses right and the selection doesn't move on the sheet
    Then the player has heard "Volver" 1 time
    And nothing interrupted "Volver"

  # ST-72: AC 9
  Scenario: T says the selected button of an item's sheet, not its description
    Given the sheet of "Poción" appears with "Usar" selected
    And the player is still hearing "Poción, 3 unidades. Cura 20 PS de un Pokémon. Usar"
    When the player presses T
    Then "Usar" interrupts "Poción, 3 unidades. Cura 20 PS de un Pokémon. Usar"
    And the last thing the player hears is "Usar"

  # ST-72: AC 10
  Scenario: An item that can't be used says why
    Given the sheet of "Ataque X" appears with "Usar" selected
    When the player chooses it and the game writes "Eso no serviría de nada ahora."
    Then the last thing the player hears is "Eso no serviría de nada ahora."
    When the sheet is back with "Usar" selected
    Then the last thing the player hears is "Usar"

  # ST-72: AC 11
  Scenario: Going back from an item's sheet says the entry of the pocket
    Given the pocket "Restaurar PS/PP" appears on page 1 with "Superpoción" selected
    And the player chooses it and the sheet of "Superpoción" appears with "Usar" selected
    When the player goes back and the pocket is back on page 1 with "Superpoción" selected
    Then the last thing the player hears is "Superpoción, 2 unidades, 2 de 8"

  # ST-72: AC 11
  Scenario: Going back from a pocket says the button of the battle Bag
    Given the pocket "Curación estados" appears on page 1 with "Antídoto" selected
    When the player goes back and the battle Bag is back with the pocket "Curación estados" selected
    Then the last thing the player hears is "Curación estados"

  # ST-72: AC 11
  Scenario: Going back from the sheet of the item used last says its pocket
    Given the item used last in this battle is "Superpoción"
    And the battle Bag appears with the button of the item used last selected
    And the player chooses it and the sheet of "Superpoción" appears with "Usar" selected
    When the player goes back and the pocket "Restaurar PS/PP" appears on page 1 with "Superpoción" selected
    Then the last thing the player hears is "Restaurar PS y PP, 8 objetos. Superpoción, 2 unidades, 2 de 8"

  # ST-72: AC 12
  Scenario: Using an item stops the battle Bag being spoken
    Given the sheet of "Poción" appears with "Usar" selected
    And the player is still hearing "Poción, 3 unidades. Cura 20 PS de un Pokémon. Usar"
    When the player chooses it and the battle Bag closes
    Then what the player was hearing stops
    When the player presses T
    Then the player hears nothing more

  # ST-72: AC 12
  Scenario: Going back to the actions menu stops the battle Bag being spoken
    Given the battle Bag appears with the pocket "Poké Balls" selected
    And the player is still hearing "Poké Balls"
    When the player goes back and the battle Bag closes
    Then what the player was hearing stops
    When the player presses T
    Then the player hears nothing more
