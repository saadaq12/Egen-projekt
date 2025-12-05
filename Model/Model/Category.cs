using System;

namespace Model
{
    public class Category
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
                public string Name { get; set; } = "";
        public string Color { get; set; } = "grey"; //detta är för spectre.css färger
        public override string ToString() => Name;
       
    }
}