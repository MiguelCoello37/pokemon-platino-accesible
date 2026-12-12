Feature: Shops
  The player hears the clerk's menu, the items on sale with their prices, how
  many they are buying or selling and for how much. The money is heard on
  opening a list that shows it, and with N. The items and the clerk's words here
  are invented: the game's own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And the player has 3000 pokédollars
    And the shop sells:
      | item   | price | description       |
      | Tila   | 200   | Calma los nervios |
      | Jarabe | 300   | Sabe a fresa      |

  # ST-48: AC 1
  Scenario: The clerk's menu is heard after the greeting with its position
    Given the player is still hearing the page "Buenas, dime"
    When the clerk's menu appears with "Comprar" selected
    Then the player hears "Comprar, 1 de 3" after "Buenas, dime"
    And nothing interrupted "Buenas, dime"
    When time passes and the player presses nothing
    Then the player has heard "Comprar, 1 de 3" 1 time

  # ST-48: AC 2
  Scenario: Moving in the clerk's menu says the new option at once
    Given the clerk's menu appears with "Comprar" selected
    And the player is still hearing "Comprar, 1 de 3"
    When the player presses down and the clerk's menu selects "Vender"
    Then the player hears "Vender, 2 de 3"
    And "Vender, 2 de 3" interrupts what was being spoken

  # ST-48: AC 2
  Scenario: Choosing in the clerk's menu stops the option being spoken
    Given the clerk's menu appears with "Comprar" selected
    And the player is still hearing "Comprar, 1 de 3"
    When the player chooses in the clerk's menu
    Then "Comprar, 1 de 3" stops being spoken

  # ST-48: AC 3
  Scenario: The list of items on sale says the money and the selected entry
    When the list of items on sale appears with "Tila" selected
    Then the last thing the player hears is "Tienes 3000 pokédólares. Tila, 200 pokédólares, 1 de 3"
    When time passes and the player presses nothing
    Then the player has heard "Tienes 3000 pokédólares. Tila, 200 pokédólares, 1 de 3" 1 time

  # ST-48: AC 4
  Scenario: Moving through the items on sale says only the new entry
    Given the list of items on sale appears with "Tila" selected
    And the player is still hearing "Tienes 3000 pokédólares. Tila, 200 pokédólares, 1 de 3"
    When the player presses down and the list selects "Jarabe"
    Then the player hears "Jarabe, 300 pokédólares, 2 de 3"
    And "Jarabe, 300 pokédólares, 2 de 3" interrupts what was being spoken

  # ST-48: AC 4
  Scenario: Pressing past the end of the items on sale says the same entry again
    Given the list of items on sale appears with "Tila" selected
    When the player presses up and the list does not move
    Then the last thing the player hears is "Tila, 200 pokédólares, 1 de 3"

  # ST-48: AC 5
  Scenario: A TM on sale is heard with its number and its move
    Given the shop sells the TM 38 with the move "Llamarada" for 5500
    When the list of items on sale appears with the TM selected
    Then the last thing the player hears is "Tienes 3000 pokédólares. MT38 Llamarada, 5500 pokédólares, 1 de 2"

  # ST-48: AC 6
  Scenario: The entry that leaves the list has a position and no price
    Given the list of items on sale appears with "Jarabe" selected
    When the player presses down and the list selects the entry that leaves it, "Salir"
    Then the last thing the player hears is "Salir, 3 de 3"

  # ST-48: AC 7
  Scenario: T says only the description of the item on sale
    Given the list of items on sale appears with "Tila" selected
    When the player presses T
    Then the last thing the player hears is "Calma los nervios"

  # ST-48: AC 8
  Scenario: N says the money with the items on sale on screen
    Given the list of items on sale appears with "Tila" selected
    When the player presses N
    Then the last thing the player hears is "Tienes 3000 pokédólares"

  # ST-48: AC 9
  Scenario: N says nothing where no money is on screen
    Given the clerk's menu appears with "Comprar" selected
    When the player presses N
    Then the last thing the player hears is "Comprar, 1 de 3"

  # ST-48: AC 10
  Scenario: Closing the list of items on sale stops it being spoken
    Given the list of items on sale appears with "Tila" selected
    And the player is still hearing "Tienes 3000 pokédólares. Tila, 200 pokédólares, 1 de 3"
    When the list of items on sale closes
    Then "Tienes 3000 pokédólares. Tila, 200 pokédólares, 1 de 3" stops being spoken
    When the player presses N
    Then the player has not heard "Tienes 3000 pokédólares"

  # ST-49: AC 1
  @pending
  Scenario: Being asked how many says what is in the Bag, the quantity and the total
    Given the Bag holds 5 of "Tila"
    When the clerk asks "¿Cuántas quieres?" for "Tila"
    Then the player hears "En la mochila: 5. 1, 200 pokédólares" after "¿Cuántas quieres?"
    And nothing interrupted "¿Cuántas quieres?"

  # ST-49: AC 2
  @pending
  Scenario: Changing the quantity says only the quantity and the total
    Given the clerk asks "¿Cuántas quieres?" for "Tila"
    When the quantity changes to 3
    Then the player hears "3, 600 pokédólares"
    And "3, 600 pokédólares" interrupts what was being spoken

  # ST-49: AC 2
  @pending
  Scenario: A quantity that cannot change is said again
    Given the player has 200 pokédollars
    And the clerk asks "¿Cuántas quieres?" for "Tila"
    When the player presses up and the quantity does not change
    Then the last thing the player hears is "1, 200 pokédólares"

  # ST-49: AC 3
  @pending
  Scenario: Confirming a purchase says the question and the answer
    Given the clerk asks "¿Cuántas quieres?" for "Tila"
    When the clerk asks to confirm with "Son 200, ¿vale?"
    Then the player hears "Sí, 1 de 2" after "Son 200, ¿vale?"
    When the player presses down and the answer is "No"
    Then the player hears "No, 2 de 2"

  # ST-49: AC 4
  @pending
  Scenario Outline: What the clerk says on each ending of a purchase is heard whole
    Given the list of items on sale appears with "Tila" selected
    When the clerk ends a purchase saying "<said>"
    Then the player hears the page "<said>"

    Examples:
      | said                   |
      | Aquí tienes, gracias   |
      | Te regalo una de más   |
      | No te llega el dinero  |
      | No te cabe en la bolsa |

  # ST-49: AC 5
  @pending
  Scenario: Back in the list after the quantity the entry is heard without the money
    Given the clerk asks "¿Cuántas quieres?" for "Tila"
    When the player cancels the quantity
    Then the last thing the player hears is "Tila, 200 pokédólares, 1 de 3"

  # ST-49: AC 6
  @pending
  Scenario: N says the money left after buying
    Given the player has bought 2 of "Tila"
    When the player presses N
    Then the last thing the player hears is "Tienes 2600 pokédólares"

  # ST-49: AC 7
  @pending
  Scenario: T repeats the clerk's question and then what the quantity screen shows
    Given the Bag holds 5 of "Tila"
    And the clerk asks "¿Cuántas quieres?" for "Tila"
    When the player presses T
    Then the player hears "En la mochila: 5. 1, 200 pokédólares" after "¿Cuántas quieres?"

  # ST-49: AC 7
  @pending
  Scenario: T repeats what the clerk answered
    Given the list of items on sale appears with "Tila" selected
    And the clerk ends a purchase saying "Aquí tienes, gracias"
    When the player presses T
    Then the last thing the player hears is "Aquí tienes, gracias"

  # ST-50: AC 1
  @pending
  Scenario: The Bag opened to sell says the money before the pocket
    Given the pocket "Botiquín" has:
      | item   | quantity | description       |
      | Tila   | 3        | Calma los nervios |
      | Jarabe | 1        | Sabe a fresa      |
    When the Bag opens to sell on the pocket "Botiquín", with "Tila" selected
    Then the last thing the player hears is "Tienes 3000 pokédólares. Botiquín, 2 objetos. Tila, 3 unidades, 1 de 3"

  # ST-50: AC 2
  @pending
  Scenario: T and N in the Bag opened to sell say the description and the money
    Given the pocket "Botiquín" has:
      | item | quantity | description       |
      | Tila | 3        | Calma los nervios |
    And the Bag opens to sell on the pocket "Botiquín", with "Tila" selected
    When the player presses T
    Then the last thing the player hears is "Calma los nervios"
    When the player presses N
    Then the last thing the player hears is "Tienes 3000 pokédólares"

  # ST-50: AC 3
  @pending
  Scenario: Choosing how many to sell says the quantity and what it pays
    Given the Bag opens to sell "Tila", of which there are 3, for 100 each
    When the game asks "¿Cuántas vendes?"
    Then the player hears "1, 100 pokédólares" after "¿Cuántas vendes?"
    When the quantity changes to 3
    Then the player hears "3, 300 pokédólares"
    And "3, 300 pokédólares" interrupts what was being spoken

  # ST-50: AC 4
  @pending
  Scenario: Confirming a sale says the question and the answer
    Given the Bag opens to sell "Jarabe", of which there is 1, for 150 each
    When the game asks to confirm the sale with "Te doy 150, ¿vale?"
    Then the player hears "Sí, 1 de 2" after "Te doy 150, ¿vale?"

  # ST-50: AC 5
  @pending
  Scenario Outline: What the game says after trying to sell is heard whole
    Given the Bag opens to sell "Tila", of which there are 3, for 100 each
    When the Bag says "<said>"
    Then the player hears the page "<said>"

    Examples:
      | said               |
      | Vendido, toma 100  |
      | Eso no te lo compro |

  # ST-50: AC 6
  @pending
  Scenario: Back in the Bag after selling the entry is heard with what is left
    Given the Bag opens to sell "Tila", of which there are 3, for 100 each
    When the player sells 1 and returns to the Bag
    Then the last thing the player hears is "Tila, 2 unidades, 1 de 2"

  # ST-50: AC 7
  @pending
  Scenario: T repeats the selling question and then the quantity
    Given the Bag opens to sell "Tila", of which there are 3, for 100 each
    And the game asks "¿Cuántas vendes?"
    When the player presses T
    Then the player hears "1, 100 pokédólares" after "¿Cuántas vendes?"

  # ST-50: AC 7
  @pending
  Scenario: T repeats what the game answered to a sale
    Given the Bag opens to sell "Tila", of which there are 3, for 100 each
    And the Bag says "Eso no te lo compro"
    When the player presses T
    Then the last thing the player hears is "Eso no te lo compro"

  # ST-50: AC 8
  @pending
  Scenario: Closing the Bag opened to sell returns to the clerk's menu
    Given the Bag opens to sell "Tila", of which there are 3, for 100 each
    When the Bag closes and the clerk says "¿Algo más?" with "Comprar" selected
    Then the player hears "Comprar, 1 de 3" after "¿Algo más?"
