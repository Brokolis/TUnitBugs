public class Tests
{
    [Test]
    [MethodDataSource(nameof(Data))]
    public void TestWithCompileTimeError(int data1, (int, int) data2)
    {
    }

    [Test]
    [MethodDataSource(nameof(Data))]
    public void TestWithRuntimeError((int, (int, int)) data)
    {
    }

    public static IEnumerable<(int, (int, int))> Data() => [(1, (2, 3))];
}