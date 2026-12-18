// A field is storage you can read or write directly when accessible. A property uses accessors,
// so a read or assignment can run code. Here NameField stores a value directly and Price enforces
// a rule.

Item product = new Item();
product.NameField = "Mug";
product.Price = 15.50;
Console.WriteLine(product.Price);

// The setter converts the negative input to 0, so the second print displays 0.
product.Price = -5.00;
Console.WriteLine(product.Price);

public class Item
{
    public string? NameField;
    // An auto-property uses compiler-generated storage. Price uses an explicit backing field,
    // _price, so its setter can validate incoming values.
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
