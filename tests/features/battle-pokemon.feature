Feature: Pokémon in battle
  With Shift+H the player hears the Pokémon fighting on their side: the name,
  the level, the gender, the HP and the status condition the game shows for each
  one. With H they hear the opposing Pokémon, with the HP bar as a percentage.
  The names here are invented: the game's own text never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started

  # ST-23: AC 1, 2, 3
  @pending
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
  @pending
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
  @pending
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
  @pending
  Scenario: The HP heard are the ones on screen, not the ones a hit will leave
    Given a battle where the player's side shows:
      | name  | level | gender | HP | maximum HP | condition |
      | Hojas | 5     | male   | 17 | 23         | none      |
    And the game has worked out a hit that will leave "Hojas" with 9 HP, and still shows 17
    When the player presses Shift+H
    Then the last thing the player hears is "Hojas, nivel 5, macho, 17 de 23 PS"

  # ST-23: AC 5
  @pending
  Scenario: The HP are heard as they are after a hit
    Given a battle where the player's side shows:
      | name  | level | gender | HP | maximum HP | condition |
      | Hojas | 5     | male   | 17 | 23         | none      |
    And the player presses Shift+H
    And the game shows "Hojas" with 9 HP
    When the player presses Shift+H
    Then the last thing the player hears is "Hojas, nivel 5, macho, 9 de 23 PS"

  # ST-23: AC 6
  @pending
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
  @pending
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
  @pending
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
  @pending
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
  @pending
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
  @pending
  Scenario: Shift+H interrupts what is being spoken
    Given a battle where the player's side shows:
      | name  | level | gender | HP | maximum HP | condition |
      | Hojas | 5     | male   | 17 | 23         | none      |
    And the player is still hearing the page "Hoy hace sol"
    When the player presses Shift+H
    Then "Hojas, nivel 5, macho, 17 de 23 PS" interrupts "Hoy hace sol"

  # ST-23: AC 1
  @pending
  Scenario: Holding Shift+H says the Pokémon once
    Given a battle where the player's side shows:
      | name  | level | gender | HP | maximum HP | condition |
      | Hojas | 5     | male   | 17 | 23         | none      |
    When the player holds Shift+H
    Then the player has heard "Hojas, nivel 5, macho, 17 de 23 PS" 1 time

  # ST-23: AC 10
  @pending
  Scenario: Shift+H says the memory can't be read
    Given a battle where the player's side shows:
      | name  | level | gender | HP | maximum HP | condition |
      | Hojas | 5     | male   | 17 | 23         | none      |
    And the player presses Shift+H
    And the game's memory can't be read
    When the player presses Shift+H
    Then "No puedo leer la memoria del juego" interrupts "Hojas, nivel 5, macho, 17 de 23 PS"

  # ST-23: AC 10
  @pending
  Scenario: Shift+H says nothing with a ROM version that isn't supported
    Given the player is in the overworld, with no battle
    And the player presses Shift+H
    And the player has heard "Ahora no" 1 time
    And the game's memory holds a ROM header with game code "CPUE" and revision 0
    And the tool has started
    When the player presses Shift+H
    Then the player has heard "Ahora no" 1 time

  # ST-24: AC 1, 2, 3, 4
  @pending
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
  @pending
  Scenario: The percentage is the bar's, not the one of the hidden HP
    Given a battle against a trainer where the opposing side shows:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 60    | male   | 47                          | none      |
    And "Brasa" has 199 of 200 HP, which the game doesn't show
    When the player presses H
    Then the last thing the player hears is "Brasa, nivel 60, macho, 98 por ciento"

  # ST-24: AC 4
  @pending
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
  @pending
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
  @pending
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
  @pending
  Scenario: A trainer's Pokémon is never heard as caught
    Given a battle against a trainer where the opposing side shows:
      | name | level | gender | filled pixels of the HP bar | condition |
      | Pico | 3     | female | 24                          | none      |
    And the player has caught the species of "Pico"
    When the player presses H
    Then the last thing the player hears is "Pico, nivel 3, hembra, 50 por ciento"

  # ST-24: AC 7
  @pending
  Scenario: The percentage heard is the one on screen, not the one a hit will leave
    Given a battle against a trainer where the opposing side shows:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 5     | male   | 48                          | none      |
    And the game has worked out a hit that will leave the HP bar of "Brasa" at 24 pixels, and still shows 48
    When the player presses H
    Then the last thing the player hears is "Brasa, nivel 5, macho, 100 por ciento"

  # ST-24: AC 7
  @pending
  Scenario: The percentage is heard as it is after a hit
    Given a battle against a trainer where the opposing side shows:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 5     | male   | 48                          | none      |
    And the player presses H
    And the game shows the HP bar of "Brasa" at 24 pixels
    When the player presses H
    Then the last thing the player hears is "Brasa, nivel 5, macho, 50 por ciento"

  # ST-24: AC 8
  @pending
  Scenario: Two opposing Pokémon are heard from left to right
    Given a double battle against a trainer where the opposing side shows, from left to right:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 15    | male   | 24                          | none      |
      | Pico  | 14    | female | 48                          | asleep    |
    When the player presses H
    Then the last thing the player hears is "Brasa, nivel 15, macho, 50 por ciento. Pico, nivel 14, hembra, 100 por ciento, dormido"

  # ST-24: AC 9
  @pending
  Scenario: An opposing Pokémon that has fainted and left isn't heard
    Given a double battle against a trainer where the opposing side shows, from left to right:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 15    | male   | 24                          | none      |
      | Pico  | 14    | female | 0                           | none      |
    And "Pico" has fainted and left the battle
    When the player presses H
    Then the last thing the player hears is "Brasa, nivel 15, macho, 50 por ciento"

  # ST-24: AC 10
  @pending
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
  @pending
  Scenario: The opposing Pokémon is heard in the Safari Zone
    Given a battle in the Safari Zone where the opposing side shows:
      | name | level | gender | filled pixels of the HP bar | condition |
      | Pico | 20    | female | 48                          | none      |
    When the player presses H
    Then the last thing the player hears is "Pico, nivel 20, hembra, 100 por ciento"

  # ST-24: AC 11
  @pending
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
  @pending
  Scenario: H interrupts what is being spoken
    Given a battle against a trainer where the opposing side shows:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 5     | male   | 24                          | none      |
    And the player is still hearing the page "Hoy hace sol"
    When the player presses H
    Then "Brasa, nivel 5, macho, 50 por ciento" interrupts "Hoy hace sol"

  # ST-24: AC 1
  @pending
  Scenario: Holding H says the opposing Pokémon once
    Given a battle against a trainer where the opposing side shows:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 5     | male   | 24                          | none      |
    When the player holds H
    Then the player has heard "Brasa, nivel 5, macho, 50 por ciento" 1 time

  # ST-24: AC 12
  @pending
  Scenario: H says the memory can't be read
    Given a battle against a trainer where the opposing side shows:
      | name  | level | gender | filled pixels of the HP bar | condition |
      | Brasa | 5     | male   | 24                          | none      |
    And the player presses H
    And the game's memory can't be read
    When the player presses H
    Then "No puedo leer la memoria del juego" interrupts "Brasa, nivel 5, macho, 50 por ciento"

  # ST-24: AC 12
  @pending
  Scenario: H says nothing with a ROM version that isn't supported
    Given the player is in the overworld, with no battle
    And the player presses H
    And the player has heard "Ahora no" 1 time
    And the game's memory holds a ROM header with game code "CPUE" and revision 0
    And the tool has started
    When the player presses H
    Then the player has heard "Ahora no" 1 time
