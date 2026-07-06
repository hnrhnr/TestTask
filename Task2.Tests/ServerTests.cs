[assembly: CollectionBehavior(DisableTestParallelization = true)]
namespace Task2.Tests
{
    public class ServerTests
    {
        [Fact]
        public void AddToCount_SingleCall()
        {
            int initialCount = Server.GetCount();

            Server.AddToCount(12);

            Assert.Equal(initialCount + 12, Server.GetCount());
        }

        [Fact]
        public async Task AddToCount_MultipleCalls()
        {
            int numberOfWriters = 12;
            int countAddingByWriter = 1000;
            int initialCount = Server.GetCount();

            using ManualResetEventSlim mres = new ManualResetEventSlim(false);

            List<Task> tasks = new List<Task>();

            for (int i = 0; i < numberOfWriters; i++)
            {
                tasks.Add(Task.Run(() =>
                {
                    mres.Wait();

                    for (int j = 0; j < countAddingByWriter; j++)
                    {
                        Server.AddToCount(1);
                    }
                }));
            }

            mres.Set();

            await Task.WhenAll(tasks);

            int expected =
                initialCount + numberOfWriters * countAddingByWriter;

            int actual = Server.GetCount();

            Assert.Equal(expected, actual);
        }

        [Fact]
        public async Task GetCount_AddToCount_CalledTogether()
        {
            int numberOfWriters = 12;
            int countAddingByWriter = 1000;
            int numberOfReaders = 30;
            int readsByReader = 1000;
            int initialCount = Server.GetCount();

            using ManualResetEventSlim mres = new ManualResetEventSlim(false);

            List<Task> tasks = new List<Task>();

            for (int i = 0; i < numberOfWriters; i++)
            {
                tasks.Add(Task.Run(() =>
                {
                    mres.Wait();

                    for (int j = 0; j < countAddingByWriter; j++)
                    {
                        Server.AddToCount(1);
                    }
                }));
            }

            for (int i = 0; i < numberOfReaders; i++)
            {
                tasks.Add(Task.Run(() =>
                {
                    mres.Wait();

                    for (int j = 0; j < readsByReader; j++)
                    {
                        Server.GetCount();
                    }
                }));
            }

            mres.Set();

            await Task.WhenAll(tasks);

            int expected =
                initialCount + numberOfWriters * countAddingByWriter;

            int actual = Server.GetCount();

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void AddToCount_IncreaseCount_ThenDecreaseCount()
        {
            int initialCount = Server.GetCount();
            int decreasedValue = -125;
            int increasedValue = 50;

            Server.AddToCount(increasedValue);
            Server.AddToCount(decreasedValue);

            int expected =
                initialCount + increasedValue + decreasedValue;

            int actual = Server.GetCount();

            Assert.Equal(expected, actual);
        }
    }
}