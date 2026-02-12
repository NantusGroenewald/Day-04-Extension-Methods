using TheFluentValidator; 

string postTitle = "How to be a Senior Developer! 2026";
string secureData = "MySecretPassword";
decimal price = 1500.50m;

Console.WriteLine(postTitle.Slugify());        // Output: "how-to-be-a-senior-developer-2026"
Console.WriteLine(postTitle.Truncate(10));     // Output: "How to be..."
Console.WriteLine(secureData.IsSensitive());   // Output: True
Console.WriteLine(price.ToCurrency());         // Output: "R 1,500.50"