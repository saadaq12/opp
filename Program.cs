//skapar objekt av klass Animals och Bird
Bird bird1 = new Bird();
bird1.name = "Riana";
bird1.type = "Eagle";
bird1.WingColor = "Black";
bird1.Speak();
Console.WriteLine($"The wing color of {bird1.name} is {bird1.WingColor}");

//skapar animal klass objekt
Animals animal1 = new Animals();
animal1.name = "Leo";
animal1.type = "Lion";
animal1.Speak();
Console.WriteLine($"The animal is {animal1.name} and is a {animal1.type}");
animal1.Speak();

