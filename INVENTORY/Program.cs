var pInv = new Inventory<Product>();
pInv.AddItem(new Product { Name = "komp", Price = 1000 });
pInv.AddItem(new Product { Name = "Laptop", Price = 2000 });
pInv.AddItem(new Product { Name = "Tablet", Price = 500 });
pInv.RemoveItem(pInv.FindByIndex(1));
pInv.GetAllItems();
Console.WriteLine(pInv.FindByIndex(0));

var uInv = new Inventory<User>();
uInv.AddItem(new User { Username = "Aytac", Age = 20 });
uInv.AddItem(new User { Username = "aysel", Age = 25 });
uInv.AddItem(new User { Username = "Ayten", Age = 22 });
uInv.GetAllItems();
Console.WriteLine(uInv.FindByIndex(1));

