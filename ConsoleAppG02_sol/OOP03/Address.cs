namespace OOP03
{
    public class Address
    {
        public Address(string city, string country)
        {
            City = city;
            Country = country;
        }

        public string City { get; set; } = default;
        public string Country { get; set; } = default;

        public override string ToString()
        {
            return $"Country : {Country} , City : {City}";
        }
    }
}