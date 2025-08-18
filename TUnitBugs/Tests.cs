public class Tests
{
    [Test]
    [MethodDataSource(nameof(Data1))]
    [MethodDataSource(nameof(Data2))]
    public void TestWithCompileError(int data1, (int, int) data2)
    {
    }

    [Test]
    [MethodDataSource(nameof(Data1))]
    [MethodDataSource(nameof(Data2))]
    public void TestWithCompileAndRuntimeError((int, (int, int)) data)
    {
    }

    [Test]
    [MethodDataSource(nameof(Data3))]
    [MethodDataSource(nameof(Data4))]
    public void TestWithoutErrors(int data1, int data2)
    {
    }

    [Test]
    [MethodDataSource(nameof(Data3))]
    [MethodDataSource(nameof(Data4))]
    public void TestWithCompileAndRuntimeError((int, int) data)
    {
    }

    public static IEnumerable<(int, (int, int))> Data1() => [(1, (2, 3))];
    public static IEnumerable<Func<(int, (int, int))>> Data2() => [() => (1, (2, 3))];
    public static IEnumerable<(int, int)> Data3() => [(1, 2)];
    public static IEnumerable<Func<(int, int)>> Data4() => [() => (1, 2)];
}