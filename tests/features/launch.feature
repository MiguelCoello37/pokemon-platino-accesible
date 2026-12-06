Feature: Launch
  The launcher checks the player's BizHawk, asks for the ROM and starts
  BizHawk with it, saying in the player's language whatever goes wrong.

  # ST-06: AC 1, 6
  Scenario Outline: BizHawk isn't in its folder
    Given BizHawk isn't in its folder
    And the Windows display language is "<language>"
    When the launcher runs
    Then the player hears "<text>"
    And every message interrupted the previous one
    And the player isn't asked for a ROM
    And BizHawk isn't started

    Examples:
      | language | text                                                                                |
      | es       | No encuentro BizHawk. Pon BizHawk 2.11.1 en la carpeta BizHawk, junto al lanzador   |
      | en       | BizHawk not found. Put BizHawk 2.11.1 in the BizHawk folder, next to the launcher   |
      | fr       | BizHawk not found. Put BizHawk 2.11.1 in the BizHawk folder, next to the launcher   |

  # ST-06: AC 2, 6
  Scenario Outline: The BizHawk found is another version
    Given the BizHawk found is version "2.10.0"
    And the Windows display language is "<language>"
    When the launcher runs
    Then the player hears "<text>"
    And every message interrupted the previous one
    And the player isn't asked for a ROM
    And BizHawk isn't started

    Examples:
      | language | text                                                     |
      | es       | Este BizHawk es la versión 2.10.0 y hace falta la 2.11.1 |
      | en       | This is BizHawk 2.10.0, and version 2.11.1 is needed     |

  # ST-06: AC 3, 6
  Scenario Outline: The player cancels choosing the ROM
    Given the player cancels choosing the ROM
    And the Windows display language is "<language>"
    When the launcher runs
    Then the player is asked for a ROM with "<prompt>"
    And the player hears "<text>"
    And every message interrupted the previous one
    And BizHawk isn't started

    Examples:
      | language | prompt                           | text                       |
      | es       | Elige la ROM de Pokémon Platino  | No has elegido ninguna ROM |
      | en       | Choose your Pokémon Platinum ROM | No ROM was chosen          |

  # ST-06: AC 3, 4
  Scenario: The player chooses a ROM
    Given the player chooses the ROM "Platino.nds"
    When the launcher runs
    Then BizHawk is started once, with the ROM "Platino.nds"
    And the launcher says nothing

  # ST-06: core plan D3 (an open BizHawk locks the tool's files)
  Scenario Outline: BizHawk can't be started
    Given BizHawk can't be started
    And the Windows display language is "<language>"
    When the launcher runs
    Then the player hears "<text>"
    And every message interrupted the previous one

    Examples:
      | language | text                                                                   |
      | es       | No puedo abrir BizHawk. Si ya está abierto, ciérralo y prueba otra vez |
      | en       | Can't open BizHawk. If it is already open, close it and try again      |

  # ST-06: core plan D4 (with no speech, the player still needs to know what to fix)
  Scenario: Speech fails
    Given the player cancels choosing the ROM
    And the Windows display language is "es"
    And the speech can't speak
    When the launcher runs
    Then the launcher's window shows "No has elegido ninguna ROM"
