@pending
Feature: Party gauge
  In a battle against a trainer, the player hears the rows of Poké Balls the game
  shows for each side: how many Pokémon there are, how many are standing and how
  many have a status condition. The texts here are invented: the game's own text
  never enters the repository.

  Background:
    Given the game's memory holds a ROM header with game code "CPUS" and revision 0
    And the tool has started
    And a battle against a trainer has started

  # ST-41: AC 1, 3
  Scenario: The trainer's party gauge is heard when it appears
    When the game shows the party gauges:
      | side    | healthy | status condition | fainted | empty |
      | trainer | 1       | 1                | 1       | 3     |
    Then the last thing the player hears is "Rival: 3 Pokémon, 2 en pie, 1 con estado"

  # ST-41: AC 2
  Scenario: The player's party gauge is heard after the trainer's
    When the game shows the party gauges:
      | side    | healthy | status condition | fainted | empty |
      | trainer | 2       | 0                | 0       | 4     |
      | player  | 6       | 0                | 0       | 0     |
    Then the player hears "Tu equipo: 6 Pokémon, 6 en pie" after "Rival: 2 Pokémon, 2 en pie"

  # ST-41: AC 3
  Scenario: Empty slots aren't counted
    When the game shows the party gauges:
      | side    | healthy | status condition | fainted | empty |
      | trainer | 1       | 0                | 0       | 5     |
    Then the last thing the player hears is "Rival: 1 Pokémon, 1 en pie"

  # ST-41: AC 3
  Scenario: Pokémon with a status condition are standing
    When the game shows the party gauges:
      | side   | healthy | status condition | fainted | empty |
      | player | 0       | 2                | 1       | 3     |
    Then the last thing the player hears is "Tu equipo: 3 Pokémon, 2 en pie, 2 con estado"

  # ST-41: AC 1, 4
  Scenario: The trainer's party gauge is heard again in the middle of the battle
    Given the game has shown the party gauges:
      | side    | healthy | status condition | fainted | empty |
      | trainer | 3       | 0                | 0       | 3     |
    When the game shows the party gauges:
      | side    | healthy | status condition | fainted | empty |
      | trainer | 2       | 0                | 1       | 3     |
    Then the last thing the player hears is "Rival: 3 Pokémon, 2 en pie"

  # ST-41: AC 5
  Scenario: The party gauge waits for the text being spoken
    Given the player is still hearing the page "Hoy hace sol"
    When the game shows the party gauges:
      | side    | healthy | status condition | fainted | empty |
      | trainer | 1       | 0                | 0       | 5     |
    Then the player hears "Rival: 1 Pokémon, 1 en pie" after "Hoy hace sol"
    And nothing interrupted "Hoy hace sol"

  # ST-41: AC 5
  Scenario: A text that appears waits for the party gauge
    Given the game has shown the party gauges:
      | side    | healthy | status condition | fainted | empty |
      | trainer | 1       | 0                | 0       | 5     |
    And the player is still hearing "Rival: 1 Pokémon, 1 en pie"
    When the game starts the page "Ahora vamos"
    Then the player hears "Ahora vamos" after "Rival: 1 Pokémon, 1 en pie"
    And nothing interrupted "Rival: 1 Pokémon, 1 en pie"
