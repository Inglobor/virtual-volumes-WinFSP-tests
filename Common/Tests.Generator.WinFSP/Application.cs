using Microsoft.Extensions.Logging;
using Microsoft.VisualStudio.TestPlatform.TestHost;

namespace WW.VV.Tests.Generator.WinFSP
{
    public static class Application
    {
        public static int Main(string[] args)
        {
            using ILoggerFactory loggerFactory = LoggerFactory.Create(builder => builder.AddConsole());

            ILogger logger = loggerFactory.CreateLogger<Program>();

            return new Generator(logger).Run(args);
        }
    }
}