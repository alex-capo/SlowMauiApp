using System.Threading;

namespace SlowMauiApp
{
    public class SlowService
    {
        public void DoWork()
        {
            // Simulate blocking operation
            Thread.Sleep(3000);
        }
    }
}