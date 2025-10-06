var converter = new ImperialConverter();

// Test initial conversions
Console.WriteLine($"{24} inches to feet: {converter.Convert(24, "inches", "feet"):F2}");      // 2.00
Console.WriteLine($"{3} feet to yards: {converter.Convert(3, "feet", "yards"):F2}");          // 1.00
Console.WriteLine($"{22} yards to chains: {converter.Convert(22, "yards", "chains"):F2}");    // 1.00

// Add a new unit: furlong = 10 chains
converter.AddUnit("furlong", "chains", 10.0);

// Test new unit
Console.WriteLine($"{7920} inches to furlongs: {converter.Convert(7920, "inches", "furlong"):F2}"); // 10.00
Console.WriteLine($"{1} furlong to yards: {converter.Convert(1, "furlong", "yards"):F2}");          // 220.00

// List all units
Console.WriteLine("Available units:");
foreach (var unit in converter.GetUnits().Values)
    Console.WriteLine($"{unit.Name} (1 {unit.Name} = {1 / unit.FactorToBase:F2} inches)");

// Record for a unit with its conversion factor to the base unit (inches)
public record Unit(string Name, double FactorToBase);

public class ImperialConverter
{
    private readonly Dictionary<string, Unit> units = new();
    private const string BaseUnit = "inches";

    public ImperialConverter()
    {
        // Initialize with given units (all relative to inches)
        units.Add("inches", new Unit("inches", 1.0));          // Base unit
        units.Add("feet", new Unit("feet", 1.0 / 12.0));       // 1 foot = 12 inches
        units.Add("yards", new Unit("yards", 1.0 / 36.0));     // 1 yard = 3 feet = 36 inches
        units.Add("chains", new Unit("chains", 1.0 / 792.0));  // 1 chain = 22 yards = 792 inches
    }

    public void AddUnit(string unitName, string relativeTo, double factor)
    {
        if (units.ContainsKey(unitName))
            throw new ArgumentException($"Unit {unitName} already exists.");
        if (!units.ContainsKey(relativeTo))
            throw new ArgumentException($"Reference unit {relativeTo} does not exist.");

        // Convert factor to base unit (inches) via the relative unit
        double factorToBase = units[relativeTo].FactorToBase * factor;
        units.Add(unitName, new Unit(unitName, factorToBase));
    }

    public double Convert(double quantity, string fromUnit, string toUnit)
    {
        if (!units.ContainsKey(fromUnit) || !units.ContainsKey(toUnit))
            throw new ArgumentException("Invalid unit specified.");

        // Convert to base unit (inches)
        double inBase = quantity / units[fromUnit].FactorToBase;
        // Convert from base unit to target unit
        return inBase * units[toUnit].FactorToBase;
    }

    public IReadOnlyDictionary<string, Unit> GetUnits() => units;
}