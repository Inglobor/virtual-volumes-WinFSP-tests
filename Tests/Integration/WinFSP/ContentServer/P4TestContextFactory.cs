using Microsoft.Extensions.Logging;

using System.Diagnostics;

using WW.VV.Common.Cache2;
using WW.VV.Tests.Common;
using WW.VV.Tests.Integration.Default.ContentServer;

namespace WW.VV.Tests.Integration.WinFSP.ContentServer
{
    public class P4TestContextFactory : ITestContextFactory
    {
        private readonly ILogger m_Logger;
        private readonly bool m_AsyncContentSource;

        public bool AllowNodeQueries { get; set; } = true;
        public bool AllowDeserialize { get; set; } = false;
        public bool WaitForInit { get; set; }
        public bool RequireCachedContent { get; set; }
        public bool UseShortMountPath { get; init; }

        public UnbufferedDiskContentCache2 m_P4ImageCache;

        public P4TestContextFactory(ILogger logger, bool asyncContentSource = true, string? p4ImageCacheStoreRoot = null, bool useShortMountPath = false, bool allowImageCache = true)
        {
            m_Logger = logger;
            m_AsyncContentSource = asyncContentSource;

            UseShortMountPath = useShortMountPath;

            if (allowImageCache)
            {
                string effectiveStoreRoot = p4ImageCacheStoreRoot ?? $"{WW.VV.Layers.PerforceMirror.Tests.Constants.TestContentRoot}\\P4ContentImageCache";

                m_P4ImageCache = UnbufferedDiskContentCache2.Deserialize(effectiveStoreRoot) ?? UnbufferedDiskContentCache2.CreateNew(effectiveStoreRoot);
            }
        }

        public ITestContext BuildTestContext()
        {
            var context = new P4TestContext(m_Logger, m_AsyncContentSource, AllowNodeQueries, AllowDeserialize, m_P4ImageCache, RequireCachedContent, UseShortMountPath);

            if (WaitForInit)
            {
                context.WaitForInit();
            }

            return context;
        }
    }
}
