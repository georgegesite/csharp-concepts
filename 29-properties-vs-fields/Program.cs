Item product = new Item();
product.NameField = "Mug";
product.Price = 15.50;
Console.WriteLine(product.Price);

product.Price = -5.00;
Console.WriteLine(product.Price);

public class Item
{
    public string? NameField;
    public int ItemId { get; set; }

    private double _price;
    public double Price
    {
        get
        {
            return _price;
        }
        set
        {
            if (value >= 0)
            {
                _price = value;
            }
            else
            {
                _price = 0;
            }
        }
    }
}
