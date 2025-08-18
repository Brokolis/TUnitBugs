public class Tests
{
    [Test]
    [MethodDataSource(nameof(Data1))]
    [MethodDataSource(nameof(Data2))]
    public void TestWithCompileTimeError(int data1, (int, int) data2)
    {
    }

    [Test]
    [MethodDataSource(nameof(Data1))]
    [MethodDataSource(nameof(Data2))]
    public void TestWithRuntimeError((int, (int, int)) data)
    {
    }

    public static IEnumerable<(int, (int, int))> Data1() => [(1, (2, 3))];
    public static IEnumerable<Func<(int, (int, int))>> Data2() => [() => (1, (2, 3))];
}