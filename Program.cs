//skapar objekt av klass Animals och Bird
Bird bird1 = new Bird();
bird1.Name = "Riana";
bird1.Type = "Eagle";
bird1.WingColor = "Black";
bird1.Speak();
Console.WriteLine($"The wing color of {bird1.Name} is {bird1.WingColor}");

Animals animal1 = new Animals();
animal1.Name = "Leo";
animal1.Type = "Lion";
animal1.Speak();
Console.WriteLine($"The animal is {animal1.Name} and is a {animal1.Type}");