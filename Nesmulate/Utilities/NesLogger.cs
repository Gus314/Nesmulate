using System.Diagnostics;

namespace Nesmulate.Utilities
{
    public static class NesLogger
    {
        public static void Log(string message)
        {
            Debug.WriteLine(message);
        }
    }
}
