using LogReg;
using System.Collections.Generic;
using System.Linq;

public class CartManager
{
    private static CartManager _instance;
    public List<CartItem> CurrentCartItems { get; private set; }

    private CartManager()
    {
        CurrentCartItems = new List<CartItem>();
    }

    public static CartManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new CartManager();
            }
            return _instance;
        }
    }

    public void AddToCart(CartItem item)
    {
        var existingItem = CurrentCartItems.FirstOrDefault(i => i.Id == item.Id);
        if (existingItem == null)
        {
            CurrentCartItems.Add(item);
        }
        else
        {
            existingItem.Quantity++;
        }
    }

    public void RemoveFromCart(int itemId)
    {
        var item = CurrentCartItems.FirstOrDefault(i => i.Id == itemId);
        if (item != null)
        {
            CurrentCartItems.Remove(item);
        }
    }
}
