using System.Numerics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

BigInteger Gcd(BigInteger a, BigInteger b)
{
    while (b != 0)
    {
        BigInteger temp = b;
        b = a % b;
        a = temp;
    }
    return a;
}

BigInteger Lcm(BigInteger a, BigInteger b)
{
    return (a / Gcd(a, b)) * b;
}

app.MapGet("/abdukarimov14052005_gmail_com", (string? x, string? y) =>
{
    if (string.IsNullOrWhiteSpace(x) || string.IsNullOrWhiteSpace(y))
    {
        return Results.Text("NaN");
    }
    if (!BigInteger.TryParse(x, out BigInteger numX) || !BigInteger.TryParse(y, out BigInteger numY))
    {
        return Results.Text("NaN");
    }
    if (numX <= 0 || numY <= 0)
    {
        return Results.Text("NaN");
    }
    BigInteger result = Lcm(numX, numY);
    return Results.Text(result.ToString());
});
app.Run();
