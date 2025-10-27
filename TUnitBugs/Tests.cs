public class Tests
{
    [Test]
    [MethodDataSource(nameof(Data1))]
    [ArgumentDisplayFormatter<FooFormatter>]
    public void Test1(Foo foo)
    {
    }

    public IEnumerable<Foo> Data1() => [new()];
}

public class Foo
{
    public override string ToString() => throw new Exception("Foo.ToString");
}

public class FooFormatter : ArgumentDisplayFormatter
{
    public override bool CanHandle(object? value) => true;

    public override string FormatValue(object? value) => "FooFormatterValue";
}