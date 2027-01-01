namespace AccessiblePlatinum.Core;

/// <summary>What a shop holds: the player's money, its state, and the menu or list on screen, if any.</summary>
internal sealed class ShopView
{
    // Buying: choosing the quantity, the Yes or No and the clerk's answer.
    private const byte FirstBuyingState = 5;
    private const byte LastBuyingState = 11;

    private readonly byte _state;

    public ShopView(uint money, byte state, ListView? clerkMenu, ShopList? onSale)
    {
        Money = money;
        _state = state;
        ClerkMenu = clerkMenu;
        OnSale = onSale;
    }

    public uint Money { get; }

    public bool IsBuying => _state >= FirstBuyingState && _state <= LastBuyingState;

    public ListView? ClerkMenu { get; }

    public ShopList? OnSale { get; }
}
