namespace AccessiblePlatinum.Core;

/// <summary>
/// The maps whose people have a reviewed name by their looks: from Twinleaf Town to Jubilife City, routes and
/// interiors included (plan core/st-35, D4). Elsewhere a person is only a person. A map is named by its number,
/// as in pret/pokeplatinum's generated/map_headers.txt (commit 79f40c4).
/// </summary>
internal static class ReviewedPeople
{
    // Jubilife City and everything in it (3-32, the Pokétch Company, the TV station, the condominiums, the school and
    // the terminal among them), Lake Verity, its cavern and lakefront, Routes 201 and 202, the Route 218 gate to
    // Jubilife City, Twinleaf Town and Sandgem Town with their buildings, the Union Room, the Pokémon Centers' basements,
    // the second floor of the southwest house of Jubilife and the upper floors of the Global Terminal.
    private static readonly (uint First, uint Last)[] Maps =
    {
        (3, 32), (311, 313), (334, 335), (342, 343), (389, 389), (411, 425), (466, 466), (474, 474), (485, 485), (517, 517), (567, 568),
    };

    public static bool Contains(uint map)
    {
        foreach (var (first, last) in Maps)
        {
            if (map >= first && map <= last)
            {
                return true;
            }
        }

        return false;
    }
}
