namespace DirectoryService.Domain.ValueObjects;

public sealed record DepartmentPath
{
    public string Value { get; }
    public short Depth { get; }

    private DepartmentPath(string value, short depth)
    {
        Value = value;
        Depth = depth;
    }

    public static DepartmentPath CreateRoot(DepartmentIdentifier identifier)
    {
        return new DepartmentPath(identifier.Value, 0);
    }

    public static DepartmentPath Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var segments = value.Split('.');
        if (segments.Length - 1 > short.MaxValue)
            throw new ArgumentException("Достигнута максимальная глубина подразделений.", nameof(value));

        var identifiers = new HashSet<string>(StringComparer.Ordinal);
        foreach (var segment in segments)
        {
            if (DepartmentIdentifier.Create(segment).Value != segment || !identifiers.Add(segment))
                throw new ArgumentException("Путь содержит недопустимый или повторный сегмент.", nameof(value));
        }

        return new DepartmentPath(value, (short)(segments.Length - 1));
    }

    public DepartmentPath Append(DepartmentIdentifier identifier)
    {
        string segment = identifier.Value;
        if (Value.Split('.').Contains(segment))
        {
            throw new ArgumentException("Псевдоним подразделения уже встречается в пути.", nameof(identifier));
        }

        if (Depth == short.MaxValue)
        {
            throw new InvalidOperationException("Достигнута максимальная глубина подразделений.");
        }

        return new DepartmentPath($"{Value}.{segment}", (short)(Depth + 1));
    }

}
