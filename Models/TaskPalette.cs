namespace todolist.Models
{
    public class PaletteOption
    {
        public string Name { get; }
        public string Hex { get; }

        public PaletteOption(string name, string hex)
        {
            Name = name;
            Hex = hex;
        }

        public override string ToString() => Name;
    }

    public static class TaskPalette
    {
        public static readonly PaletteOption Red = new("Red", "#E53E3E");
        public static readonly PaletteOption Orange = new("Orange", "#DD6B20");
        public static readonly PaletteOption Green = new("Green", "#38A169");
        public static readonly PaletteOption Blue = new("Blue", "#3182CE");
        public static readonly PaletteOption Purple = new("Purple", "#805AD5");
        public static readonly PaletteOption Gray = new("Gray", "#718096");

        public static readonly IReadOnlyList<PaletteOption> All = new[]
        {
            Red, Orange, Green, Blue, Purple, Gray
        };

        public static PaletteOption ByName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Gray;

            var found = All.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
            return found ?? Gray;
        }
    }
}
