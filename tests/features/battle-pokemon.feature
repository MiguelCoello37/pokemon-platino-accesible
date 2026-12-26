Feature: Pokémon in battle
  With Shift+H the player hears the Pokémon fighting on their side: the name,
  the level, the gender, the HP and the status condition the game shows for each
  one. With H they hear the opposing Pokémon, with the HP bar as a percentage.
  The names here are invented: the game's own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-23: AC 1, 2, 3
  Scenario Outline: The player's Pokémon is heard with its level, its gender and its HP
    Given a battle where the player's side shows:
      | name   | level   | gender   | HP   | maximum HP | condition |
      | <name> | <level> | <gender> | <HP> | <maximum>  | none      |
    When the player presses Shift+H
    Then the last thing the player hears is "<speech>"

    Examples:
      | name  | level | gender | HP | maximum | speech                              |
      | Hojas | 5     | male   | 17 | 23      | Hojas, nivel 5, macho, 17 de 23 PS  |
      | Hojas | 5     | female | 23 | 23      | Hojas, nivel 5, hembra, 23 de 23 PS |
      | Imán  | 12    | none   | 30 | 30      | Imán, nivel 12, 30 de 30 PS         |

  # ST-23: AC 3
  Scenario Outline: A gender symbol in the name is heard as the gender
    Given a battle where the player's side shows:
      | name   | level | gender | HP | maximum HP | condition |
      | <name> | 6     | none   | 20 | 20         | none      |
    When the player presses Shift+H
    Then the last thing the player hears is "<speech>"

    Examples:
      | name  | speech                              |
      | Púas♂ | Púas, nivel 6, macho, 20 de 20 PS   |
      | Púas♀ | Púas, nivel 6, hembra, 20 de 20 PS  |

  # ST-23: AC 4
  Scenario Outline: A status condition is heard at the end
    Given a battle where the player's side shows:
      | name  | level | gender | HP | maximum HP | condition   |
      | Hojas | 5     | male   | 17 | 23         | <condition> |
    When the player presses Shift+H
    Then the last thing the player hears is "Hojas, nivel 5, macho, 17 de 23 PS, <heard>"

    Examples:
      | condition | heard      |
      | poisoned  | envenenado |
      | asleep    | dormido    |
      | paralyzed | paralizado |
      | burned    | quemado    |
      | frozen    | congelado  |

  # ST-23: AC 5
  Scenario: The HP heard are the ones on screen, not the ones a hit will leave
    Given a battle where the player's side shows:
      | name  | level | gender | HP | maximum HP | condition |
      | Hojas | 5     | male   | 17 | 23         | none      |
    And the game has worked out a hit that will leave "Hojas" with 9 HP, and still shows 17
    When the player presses Shift+H
    Then the last thing the player hears is "Hojas, nivel 5, macho, 17 de 23 PS"

  # ST-23: AC 5
  Scenario: The HP are heard as they are after a hit
    Given a battle where the player's side shows:
      | name  | level | gender | HP | maximum HP | condition |
      | Hojas | 5     | male   | 17 | 23         | none      |
    And the player presses Shift+H
    And the game shows "Hojas" with 9 HP
    When the player presses Shift+H
    Then the last thing the player hears is "Hojas, nivel 5, macho, 9 de 23 PS"

  # ST-23: AC 6
  Scenario Outline: In a double battle both Pokémon of the side are heard
    Given a double battle where the second Pokémon of the side is <whose>
    And the player's side shows:
      | name   | level | gender | HP | maximum HP | condition |
      | Hojas  | 15    | male   | 17 | 43         | none      |
      | Bolita | 14    | female | 40 | 40         | asleep    |
    When the player presses Shift+H
    Then the last thing the player hears is "Hojas, nivel 15, macho, 17 de 43 PS. Bolita, nivel 14, hembra, 40 de 40 PS, dormido"

    Examples:
      | whose         |
      | the player's  |
      | the partner's |

  # ST-23: AC 6
  Scenario: The player's own Pokémon is heard before the partner's, whichever side of the screen it is on
    Given a double battle where the player's own Pokémon is "Hojas" and the partner's is "Bolita"
    And "Bolita" is shown to the left of "Hojas"
    And the player's side shows:
      | name   | level | gender | HP | maximum HP | condition |
      | Bolita | 14    | female | 40 | 40         | none      |
      | Hojas  | 15    | male   | 17 | 43         | none      |
    When the player presses Shift+H
    Then the last thing the player hears is "Hojas, nivel 15, macho, 17 de 43 PS. Bolita, nivel 14, hembra, 40 de 40 PS"

  # ST-23: AC 7
  Scenario: A Pokémon that has fainted and left isn't heard
    Given a double battle where the second Pokémon of the side is the player's
    And the player's side shows:
      | name   | level | gender | HP | maximum HP | condition |
      | Hojas  | 15    | male   | 17 | 43         | none      |
      | Bolita | 14    | female | 0  | 40         | none      |
    And "Bolita" has fainted and left the battle
    When the player presses Shift+H
    Then the last thing the player hears is "Hojas, nivel 15, macho, 17 de 43 PS"

  # ST-23: AC 8
  Scenario Outline: The Pokémon is heard on the screens opened from the battle
    Given a battle where the player's side shows:
      | name  | level | gender | HP | maximum HP | condition |
      | Hojas | 5     | male   | 17 | 23         | none      |
    And the player has opened <screen> from the battle
    When the player presses Shift+H
    Then the last thing the player hears is "Hojas, nivel 5, macho, 17 de 23 PS"

    Examples:
      | screen                       |
      | the Bag                      |
      | the screen to change Pokémon |

  # ST-23: AC 9
  Scenario Outline: Shift+H says "Not now" with no Pokémon of the side in battle
    Given <moment>
    When the player presses Shift+H
    Then the last thing the player hears is "Ahora no"

    Examples:
      | moment                                                             |
      | the player is in the overworld, with no battle                     |
      | a battle has started and the player's Pokémon hasn't come out yet  |
      | the player's only Pokémon in battle has fainted and left           |
      | a battle in the Safari Zone, where the player has no Pokémon out   |

  # ST-23: AC 1
  Scenario: Shift+H interrupts what is being spoken
    Given a battle where the player's side shows:
      | name  | level | gender | HP | maximum HP | condition |
      | Hojas | 5     | male   | 17 | 23         | none      |
    And the player is still hearing the page "Hoy hace sol"
    When the player presses Shift+H
    Then "Hojas, nivel 5, macho, 17 de 23 PS" interrupts "Hoy hace sol"

  # ST-23: AC 1
  Scenario: Holding Shift+H says the Pokémon once
    Given a battle where the player's side shows:
      | name  | level | gender | HP | maximum HP | condition |
      | Hojas | 5     | male   | 17 | 23         | none      |
    When the player holds Shift+H
    Then the player has heard "Hojas, nivel 5, macho, 17 de 23 PS" 1 time

  # ST-23: AC 10
  Scenario: Shift+H says the memory can't be read
    Given a battle where the player's side shows:
      | name  | level | gender | HP | maximum HP | condition |
      | Hojas | 5     | male   | 17 | 23         | none      |
    And the player presses Shift+H
    And the game's memory can't be read
    When the player presses Shift+H
    Then "No puedo leer la memoria del juego" interrupts "Hojas, nivel 5, macho, 17 de 23 PS"

  # ST-23: AC 10
  Scenario: Shift+H says nothing with a ROM version that isn't supported
    Given the player is in the overworld, with no battle
    And the player presses Shift+H
    And the player has heard "Ahora no" 1 time
    And the game's memory holds a ROM header with game code "CPUE" and revision 0
    And the tool has started
    When the player presses Shift+H
    Then the player has heard "Ahora no" 1 time

  # ST-24: AC 1, 2, 3, 4
  Scenario Outline: The opposing Pokémon is heard with its level, its gender and its HP bar
    Given a battle against a trainer where the opposing side shows:
      | name   | level   | gender   | filled pixels of the HP bar | condition |
      | <name> | <level> | <gender> | <pixels>                    | none      |
    When the player presses H
    Then the last thing the player hears is "<speech>"

    Examples:
      | name  | level | gender | pixels | speech                                |
      | Brasa | 5     | male   | 40     | Brasa, nivel 5, macho, 83 por ciento  |
      | Brasa | 5     | female | 48     | Brasa, nivel 5, hembra, 100 por ciento |
      | Imán  | 12    | none   | 1      | Imán, nivel 12, 2 por ciento          |

  # ST-24: AC 3
  Scenario: The percentage is the bar's, not the one of the hidden HP
    Given a battle against a trainer where the opposing side shows:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 60    | male   | 47                          | none      |
    And "Brasa" has 199 of 200 HP, which the game doesn't show
    When the player presses H
    Then the last thing the player hears is "Brasa, nivel 60, macho, 98 por ciento"

  # ST-24: AC 4
  Scenario Outline: A gender symbol in an opposing Pokémon's name is heard as the gender
    Given a battle against a trainer where the opposing side shows:
      | name   | level | gender | filled pixels of the HP bar | condition |
      | <name> | 6     | none   | 48                          | none      |
    When the player presses H
    Then the last thing the player hears is "<speech>"

    Examples:
      | name  | speech                                |
      | Púas♂ | Púas, nivel 6, macho, 100 por ciento  |
      | Púas♀ | Púas, nivel 6, hembra, 100 por ciento |

  # ST-24: AC 5
  Scenario Outline: An opposing Pokémon's status condition is heard after the percentage
    Given a battle against a trainer where the opposing side shows:
      | name  | level | gender | filled pixels of the HP bar | condition   |
      | Brasa | 5     | male   | 24                          | <condition> |
    When the player presses H
    Then the last thing the player hears is "Brasa, nivel 5, macho, 50 por ciento, <heard>"

    Examples:
      | condition | heard      |
      | poisoned  | envenenado |
      | asleep    | dormido    |
      | paralyzed | paralizado |
      | burned    | quemado    |
      | frozen    | congelado  |

  # ST-24: AC 5, 6
  Scenario Outline: A wild Pokémon of a species already caught is heard as caught, at the end
    Given a battle against a wild Pokémon where the opposing side shows:
      | name | level | gender | filled pixels of the HP bar | condition   |
      | Pico | 3     | female | 24                          | <condition> |
    And the player <has or not> caught the species of "Pico"
    When the player presses H
    Then the last thing the player hears is "<speech>"

    Examples:
      | condition | has or not | speech                                                   |
      | none      | has        | Pico, nivel 3, hembra, 50 por ciento, capturado          |
      | asleep    | has        | Pico, nivel 3, hembra, 50 por ciento, dormido, capturado |
      | none      | hasn't     | Pico, nivel 3, hembra, 50 por ciento                     |

  # ST-24: AC 6
  Scenario: A trainer's Pokémon is never heard as caught
    Given a battle against a trainer where the opposing side shows:
      | name | level | gender | filled pixels of the HP bar | condition |
      | Pico | 3     | female | 24                          | none      |
    And the player has caught the species of "Pico"
    When the player presses H
    Then the last thing the player hears is "Pico, nivel 3, hembra, 50 por ciento"

  # ST-24: AC 7
  Scenario: The percentage heard is the one on screen, not the one a hit will leave
    Given a battle against a trainer where the opposing side shows:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 5     | male   | 48                          | none      |
    And the game has worked out a hit that will leave the HP bar of "Brasa" at 24 pixels, and still shows 48
    When the player presses H
    Then the last thing the player hears is "Brasa, nivel 5, macho, 100 por ciento"

  # ST-24: AC 7
  Scenario: The percentage is heard as it is after a hit
    Given a battle against a trainer where the opposing side shows:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 5     | male   | 48                          | none      |
    And the player presses H
    And the game shows the HP bar of "Brasa" at 24 pixels
    When the player presses H
    Then the last thing the player hears is "Brasa, nivel 5, macho, 50 por ciento"

  # ST-24: AC 8
  Scenario: Two opposing Pokémon are heard from left to right
    Given a double battle against a trainer where the opposing side shows, from left to right:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 15    | male   | 24                          | none      |
      | Pico  | 14    | female | 48                          | asleep    |
    When the player presses H
    Then the last thing the player hears is "Brasa, nivel 15, macho, 50 por ciento. Pico, nivel 14, hembra, 100 por ciento, dormido"

  # ST-24: AC 9
  Scenario: An opposing Pokémon that has fainted and left isn't heard
    Given a double battle against a trainer where the opposing side shows, from left to right:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 15    | male   | 24                          | none      |
      | Pico  | 14    | female | 0                           | none      |
    And "Pico" has fainted and left the battle
    When the player presses H
    Then the last thing the player hears is "Brasa, nivel 15, macho, 50 por ciento"

  # ST-24: AC 10
  Scenario Outline: The opposing Pokémon is heard on the screens opened from the battle
    Given a battle against a trainer where the opposing side shows:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 5     | male   | 24                          | none      |
    And the player has opened <screen> from the battle
    When the player presses H
    Then the last thing the player hears is "Brasa, nivel 5, macho, 50 por ciento"

    Examples:
      | screen                       |
      | the Bag                      |
      | the screen to change Pokémon |

  # ST-24: AC 10
  Scenario: The opposing Pokémon is heard in the Safari Zone
    Given a battle in the Safari Zone where the opposing side shows:
      | name | level | gender | filled pixels of the HP bar | condition |
      | Pico | 20    | female | 48                          | none      |
    When the player presses H
    Then the last thing the player hears is "Pico, nivel 20, hembra, 100 por ciento"

  # ST-24: AC 11
  Scenario Outline: H says "Not now" with no opposing Pokémon in battle
    Given <moment>
    When the player presses H
    Then the last thing the player hears is "Ahora no"

    Examples:
      | moment                                                              |
      | the player is in the overworld, with no battle                      |
      | a battle has started and the opposing Pokémon hasn't come out yet   |
      | the only opposing Pokémon in battle has fainted and left            |

  # ST-24: AC 1
  Scenario: H interrupts what is being spoken
    Given a battle against a trainer where the opposing side shows:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 5     | male   | 24                          | none      |
    And the player is still hearing the page "Hoy hace sol"
    When the player presses H
    Then "Brasa, nivel 5, macho, 50 por ciento" interrupts "Hoy hace sol"

  # ST-24: AC 1
  Scenario: Holding H says the opposing Pokémon once
    Given a battle against a trainer where the opposing side shows:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 5     | male   | 24                          | none      |
    When the player holds H
    Then the player has heard "Brasa, nivel 5, macho, 50 por ciento" 1 time

  # ST-24: AC 12
  Scenario: H says the memory can't be read
    Given a battle against a trainer where the opposing side shows:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 5     | male   | 24                          | none      |
    And the player presses H
    And the game's memory can't be read
    When the player presses H
    Then "No puedo leer la memoria del juego" interrupts "Brasa, nivel 5, macho, 50 por ciento"

  # ST-24: AC 12
  Scenario: H says nothing with a ROM version that isn't supported
    Given the player is in the overworld, with no battle
    And the player presses H
    And the player has heard "Ahora no" 1 time
    And the game's memory holds a ROM header with game code "CPUE" and revision 0
    And the tool has started
    When the player presses H
    Then the player has heard "Ahora no" 1 time

  # In the scenarios of ST-80, a battle between "Hojas" and "Brasa" is a single one: both level 5
  # and male, "Hojas" with 17 of 23 HP and "Brasa" with 24 filled pixels of its HP bar.

  # ST-80: AC 1, 2, 4
  @pending
  Scenario: J, K and L go through the Pokémon of a double battle
    Given a double battle against a trainer where the opposing side shows, from left to right:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 15    | male   | 24                          | none      |
      | Pico  | 14    | female | 48                          | asleep    |
    And the second Pokémon of the side is the player's
    And the player's side shows:
      | name   | level | gender | HP | maximum HP | condition |
      | Hojas  | 15    | male   | 17 | 43         | none      |
      | Bolita | 14    | female | 40 | 40         | none      |
    When the player presses L
    Then the last thing the player hears is "Rival: Brasa, nivel 15, macho, 50 por ciento"
    When the player presses L
    Then the last thing the player hears is "Rival: Pico, nivel 14, hembra, 100 por ciento, dormido"
    When the player presses L
    Then the last thing the player hears is "Tuyo: Hojas, nivel 15, macho, 17 de 43 PS"
    When the player presses L
    Then the last thing the player hears is "Tuyo: Bolita, nivel 14, hembra, 40 de 40 PS"
    When the player presses L
    Then the last thing the player hears is "Rival: Brasa, nivel 15, macho, 50 por ciento"
    When the player presses J
    Then the last thing the player hears is "Tuyo: Bolita, nivel 14, hembra, 40 de 40 PS"
    When the player presses J
    Then the last thing the player hears is "Tuyo: Hojas, nivel 15, macho, 17 de 43 PS"
    When the player presses K
    Then the player has heard "Tuyo: Hojas, nivel 15, macho, 17 de 43 PS" 3 times

  # ST-80: AC 1, 3
  @pending
  Scenario Outline: The first press says the first Pokémon or the last
    Given a battle between the player's "Hojas" and the opposing "Brasa"
    When the player presses <key>
    Then the last thing the player hears is "<speech>"

    Examples:
      | key | speech                                      |
      | L   | Rival: Brasa, nivel 5, macho, 50 por ciento |
      | K   | Rival: Brasa, nivel 5, macho, 50 por ciento |
      | J   | Tuyo: Hojas, nivel 5, macho, 17 de 23 PS    |

  # ST-80: AC 2, 4
  @pending
  Scenario: The partner's Pokémon is heard as the partner's
    Given a double battle where the player's own Pokémon is "Hojas" and the partner's is "Bolita"
    And "Bolita" is shown to the left of "Hojas"
    And the player's side shows:
      | name   | level | gender | HP | maximum HP | condition |
      | Bolita | 14    | female | 40 | 40         | none      |
      | Hojas  | 15    | male   | 17 | 43         | none      |
    When the player presses J
    Then the last thing the player hears is "Aliado: Bolita, nivel 14, hembra, 40 de 40 PS"
    When the player presses J
    Then the last thing the player hears is "Tuyo: Hojas, nivel 15, macho, 17 de 43 PS"

  # ST-80: AC 5
  @pending
  Scenario: K says the selected Pokémon as it is after a hit
    Given a battle between the player's "Hojas" and the opposing "Brasa"
    And the player presses L
    And the game shows the HP bar of "Brasa" at 12 pixels
    When the player presses K
    Then the last thing the player hears is "Rival: Brasa, nivel 5, macho, 25 por ciento"

  # ST-80: AC 6
  @pending
  Scenario: J and L skip a Pokémon that has fainted and left
    Given a double battle against a trainer where the opposing side shows, from left to right:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 15    | male   | 24                          | none      |
      | Pico  | 14    | female | 0                           | none      |
    And the second Pokémon of the side is the player's
    And the player's side shows:
      | name   | level | gender | HP | maximum HP | condition |
      | Hojas  | 15    | male   | 17 | 43         | none      |
      | Bolita | 14    | female | 40 | 40         | none      |
    And the player presses the keys L, L one after another
    And "Pico" has fainted and left the battle
    When the player presses K
    Then the last thing the player hears is "Rival: Brasa, nivel 15, macho, 50 por ciento"
    When the player presses L
    Then the last thing the player hears is "Tuyo: Hojas, nivel 15, macho, 17 de 43 PS"
    When the player presses J
    Then the last thing the player hears is "Rival: Brasa, nivel 15, macho, 50 por ciento"

  # ST-80: AC 6
  @pending
  Scenario: The Pokémon that comes out in the place of the selected one is selected
    Given a battle between the player's "Hojas" and the opposing "Brasa"
    And the player presses J
    And "Hojas" has fainted and left the battle
    And "Bolita" comes out in its place with level 14, female and 40 of 40 HP
    When the player presses K
    Then the last thing the player hears is "Tuyo: Bolita, nivel 14, hembra, 40 de 40 PS"

  # ST-80: AC 3
  @pending
  Scenario: A new battle starts with no Pokémon selected
    Given a battle between the player's "Hojas" and the opposing "Brasa"
    And the player presses J
    And the last thing the player hears is "Tuyo: Hojas, nivel 5, macho, 17 de 23 PS"
    When the battle ends and another one starts with the same Pokémon
    And the player presses K
    Then the last thing the player hears is "Rival: Brasa, nivel 5, macho, 50 por ciento"

  # ST-80: AC 7
  @pending
  Scenario Outline: J, K and L go through the Pokémon on the screens opened from the battle
    Given a battle between the player's "Hojas" and the opposing "Brasa"
    And the player has opened <screen> from the battle
    When the player presses L
    Then the last thing the player hears is "Rival: Brasa, nivel 5, macho, 50 por ciento"
    When the player presses L
    Then the last thing the player hears is "Tuyo: Hojas, nivel 5, macho, 17 de 23 PS"

    Examples:
      | screen                       |
      | the Bag                      |
      | the screen to change Pokémon |

  # ST-80: AC 7
  @pending
  Scenario: In the Safari Zone only the opposing Pokémon is gone through
    Given a battle in the Safari Zone where the opposing side shows:
      | name | level | gender | filled pixels of the HP bar | condition |
      | Pico | 20    | female | 48                          | none      |
    When the player presses the keys L, L one after another
    Then the player has heard "Rival: Pico, nivel 20, hembra, 100 por ciento" 2 times

  # ST-80: AC 9
  @pending
  Scenario: J, K and L leave "Not now" behind when the first Pokémon comes out
    Given a battle has started and the opposing Pokémon hasn't come out yet
    And the player presses L
    And the last thing the player hears is "Ahora no"
    When the opposing "Brasa" comes out with level 5, male and 24 filled pixels of the HP bar
    And the player presses L
    Then the last thing the player hears is "Rival: Brasa, nivel 5, macho, 50 por ciento"

  # ST-80: AC 9
  @pending
  Scenario: The place selected on the map is kept after going through the Pokémon
    Given the map has a Pokémon Center 2 steps up, a Poké Mart 5 steps up and a house 9 steps up
    And the player presses the keys L, L one after another
    And a battle between the player's "Hojas" and the opposing "Brasa"
    And the player presses L
    And the last thing the player hears is "Rival: Brasa, nivel 5, macho, 50 por ciento"
    When the game goes back to the same map
    And the player presses K
    Then the last thing the player hears is "Tienda Pokémon, 5 arriba"

  # ST-80: AC 1
  @pending
  Scenario: L interrupts what is being spoken
    Given a battle between the player's "Hojas" and the opposing "Brasa"
    And the player is still hearing the page "Hoy hace sol"
    When the player presses L
    Then "Rival: Brasa, nivel 5, macho, 50 por ciento" interrupts "Hoy hace sol"

  # ST-80: AC 1
  @pending
  Scenario: Holding L goes on by one Pokémon
    Given a battle between the player's "Hojas" and the opposing "Brasa"
    When the player holds L
    Then the last thing the player hears is "Rival: Brasa, nivel 5, macho, 50 por ciento"
    And the player has heard "Rival: Brasa, nivel 5, macho, 50 por ciento" 1 time

  # ST-80: AC 10
  @pending
  Scenario: L says the memory can't be read in a battle
    Given a battle between the player's "Hojas" and the opposing "Brasa"
    And the player presses L
    And the game's memory can't be read
    When the player presses L
    Then "No puedo leer la memoria del juego" interrupts "Rival: Brasa, nivel 5, macho, 50 por ciento"

  # ST-81: AC 1, 2
  @pending
  Scenario Outline: A Pokémon is heard when it comes out
    Given <battle> has started and no Pokémon has come out yet
    When <whose> "<name>" comes out with level 15, male and <HP>
    And time passes and the player presses nothing
    Then the player has heard "<speech>" 1 time

    Examples:
      | battle                     | whose         | name  | HP                              | speech                                        |
      | a battle against a trainer | the opposing  | Brasa | 48 filled pixels of the HP bar  | Rival: Brasa, nivel 15, macho, 100 por ciento |
      | a battle with a wild one   | the opposing  | Brasa | 48 filled pixels of the HP bar  | Rival: Brasa, nivel 15, macho, 100 por ciento |
      | a battle against a trainer | the player's  | Hojas | 17 of 43 HP                     | Tuyo: Hojas, nivel 15, macho, 17 de 43 PS     |
      | a battle with a partner    | the partner's | Hojas | 17 of 43 HP                     | Aliado: Hojas, nivel 15, macho, 17 de 43 PS   |

  # ST-81: AC 2
  @pending
  Scenario: A wild Pokémon is heard when it comes out in the Safari Zone
    Given a battle in the Safari Zone has started and no Pokémon has come out yet
    When the opposing "Pico" comes out with level 20, female and 48 filled pixels of the HP bar
    Then the last thing the player hears is "Rival: Pico, nivel 20, hembra, 100 por ciento"

  # ST-81: AC 2
  @pending
  Scenario: The Pokémon that takes the place of another is heard
    Given a battle between the player's "Hojas" and the opposing "Brasa"
    And "Hojas" has fainted and left the battle
    When "Bolita" comes out in its place with level 14, female and 40 of 40 HP
    Then the last thing the player hears is "Tuyo: Bolita, nivel 14, hembra, 40 de 40 PS"

  # ST-81: AC 2
  @pending
  Scenario: A Pokémon that comes out again is heard again
    Given a battle against a trainer has started and no Pokémon has come out yet
    And the player's "Hojas" comes out with level 15, male and 17 of 43 HP
    And the player changes "Hojas" for "Bolita"
    When the player changes "Bolita" for "Hojas"
    Then the player has heard "Tuyo: Hojas, nivel 15, macho, 17 de 43 PS" 2 times

  # ST-81: AC 3
  @pending
  Scenario: Two Pokémon that come out at once are heard from left to right
    Given a double battle against a trainer has started and no Pokémon has come out yet
    When the opposing side comes out, from left to right:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 15    | male   | 48                          | none      |
      | Pico  | 14    | female | 48                          | none      |
    Then the player hears "Rival: Pico, nivel 14, hembra, 100 por ciento" after "Rival: Brasa, nivel 15, macho, 100 por ciento"
    And nothing interrupted "Rival: Brasa, nivel 15, macho, 100 por ciento"

  # ST-81: AC 4
  @pending
  Scenario: A Pokémon that comes out waits for the text being spoken
    Given a battle against a trainer has started and no Pokémon has come out yet
    And the player is still hearing the page "Ahora sale Brasa"
    When the opposing "Brasa" comes out with level 15, male and 48 filled pixels of the HP bar
    Then the player hears "Rival: Brasa, nivel 15, macho, 100 por ciento" after "Ahora sale Brasa"
    And nothing interrupted "Ahora sale Brasa"

  # ST-81: AC 4, 7
  @pending
  Scenario: The battle's question waits for the Pokémon that came out
    Given a battle against a trainer has started and no Pokémon has come out yet
    And the player's "Hojas" comes out with level 15, male and 17 of 43 HP
    And the player is still hearing "Tuyo: Hojas, nivel 15, macho, 17 de 43 PS"
    When the battle asks "¿Qué hacemos?"
    Then the player hears "¿Qué hacemos?" after "Tuyo: Hojas, nivel 15, macho, 17 de 43 PS"
    And nothing interrupted "Tuyo: Hojas, nivel 15, macho, 17 de 43 PS"
    When the player presses T
    Then the last thing the player hears is "¿Qué hacemos?"

  # ST-81: AC 5
  @pending
  Scenario: Moving in the actions menu cuts the Pokémon that came out
    Given a battle against a trainer has started and no Pokémon has come out yet
    And the player's "Hojas" comes out with level 15, male and 17 of 43 HP
    And the player is still hearing "Tuyo: Hojas, nivel 15, macho, 17 de 43 PS"
    When the player moves to another option of the actions menu
    Then that option interrupts "Tuyo: Hojas, nivel 15, macho, 17 de 43 PS"
    And the player has heard "Tuyo: Hojas, nivel 15, macho, 17 de 43 PS" 1 time

  # ST-81: AC 6
  @pending
  Scenario: A box that comes back with the same Pokémon isn't heard again
    Given a battle against a trainer has started and no Pokémon has come out yet
    And the player's "Hojas" comes out with level 15, male and 17 of 43 HP
    When the box of "Hojas" goes away and comes back
    Then the player has heard "Tuyo: Hojas, nivel 15, macho, 17 de 43 PS" 1 time
    When the player opens the Bag from the battle and closes it
    Then the player has heard "Tuyo: Hojas, nivel 15, macho, 17 de 43 PS" 1 time

  # ST-81: AC 7
  @pending
  Scenario: A Pokémon that comes out doesn't change the selected one
    Given a battle between the player's "Hojas" and the opposing "Brasa"
    And the player presses L
    And "Hojas" has fainted and left the battle
    When "Bolita" comes out in its place with level 14, female and 40 of 40 HP
    Then the last thing the player hears is "Tuyo: Bolita, nivel 14, hembra, 40 de 40 PS"
    When the player presses K
    Then the last thing the player hears is "Rival: Brasa, nivel 5, macho, 50 por ciento"
