using System;
using System.Collections.Generic;
using System.Text;

class Product
{  public string Name { get; set; }
    public double Price { get; set; }

    public override string ToString() => $"{Name} - {Price}";
}