//skapar objekt av klass Animals och Bird
using program;

Bird bird1 = new Bird();
bird1.name = "Riana";
bird1.type = "Eagle";
bird1.WingColor = "Black and blue";
bird1.Speak();
Console.WriteLine($"The wing color of {bird1.name} is {bird1.WingColor}");

//skapar animal klass objekt
Animals animal1 = new Animals();
animal1.name = "Leo";
animal1.type = "Lion";
animal1.Speak();
Console.WriteLine($"The animal is {animal1.name} and is a {animal1.type}");
animal1.Speak();
Console.WriteLine($"The animal is {animal1.name} and is a {animal1.type}");

//inkapsling
Person p = new Person();
p.Name = "sara";
p.age = 25;
p.introduce();


//abstraktion
Lion lion1 = new Lion();
lion1.name = "Simba";
lion1.Jump();