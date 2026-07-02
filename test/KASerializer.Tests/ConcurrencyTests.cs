namespace KASerializer.Tests;

public class ConcurrencyTests
{
    [Fact]
    public async Task TenThreads_HundredRoundTrips_Each()
    {
        var ser = new Serializer();
        var tasks = new Task[10];
        var errors = new ConcurrentBag<string>();

        for (int t = 0; t < tasks.Length; t++)
        {
            int threadId = t;
            tasks[t] = Task.Run(() =>
            {
                try
                {
                    for (int i = 0; i < 100; i++)
                    {
                        var input = new Person
                        {
                            Name = $"Thread{threadId}-{i}",
                            Age = threadId * 100 + i,
                            Id = Guid.NewGuid()
                        };

                        using var ms = new MemoryStream();
                        ser.Serialize(ms, input);
                        ms.Position = 0;
                        var back = ser.Deserialize<Person>(ms);

                        if (back.Name != input.Name || back.Age != input.Age || back.Id != input.Id)
                            errors.Add($"T{threadId}R{i}: mismatch");
                    }
                }
                catch (Exception ex)
                {
                    errors.Add($"T{threadId}: {ex.GetType().Name}: {ex.Message}");
                }
            });
        }

        await Task.WhenAll(tasks);
        Assert.Empty(errors);
    }

    [Fact]
    public async Task MixedTypes_InParallel()
    {
        var ser = new Serializer();
        var tasks = new List<Task>();
        var errors = new ConcurrentBag<string>();

        for (int t = 0; t < 8; t++)
        {
            int id = t;
            tasks.Add(Task.Run(() =>
            {
                for (int i = 0; i < 50; i++)
                {
                    RoundTripAndCheck(ser, id * 50 + i, errors);
                    RoundTripAndCheck(ser, $"str{id}-{i}", errors);
                    RoundTripAndCheck(ser, new int[] { id, i, id * i }, errors);
                    RoundTripAndCheck(ser, Guid.NewGuid(), errors);
                }
            }));
        }

        await Task.WhenAll(tasks);
        Assert.Empty(errors);
    }

    static void RoundTripAndCheck<T>(Serializer ser, T input, ConcurrentBag<string> errors)
    {
        try
        {
            using var ms = new MemoryStream();
            ser.Serialize(ms, input);
            ms.Position = 0;
            ser.Deserialize<T>(ms);
        }
        catch (Exception ex)
        {
            errors.Add($"{typeof(T).Name}: {ex.GetType().Name}: {ex.Message}");
        }
    }
}
