using System;
using log4net;
using log4net.Appender;
using log4net.Core;
using log4net.Layout;
using log4net.Repository.Hierarchy;
using Windows.UI.Xaml.Controls;
using log4net.Config;

namespace SpotifyWP.logging
{
    /// <summary>
    /// Appender that writes log4net events to a TextBlock via LogRedirect.
    /// </summary>
    public class TextBlockAppender : AppenderSkeleton
    {
        private readonly LogRedirect _redirect;

        public TextBlockAppender(TextBlock output)
        {
            if (output == null) throw new ArgumentNullException(nameof(output));
            _redirect = new LogRedirect(output);

            // Provide a sensible default layout if none is set by the user
            Layout = new PatternLayout("%date %-5level %logger - %message%newline");
            ((PatternLayout)Layout).ActivateOptions();
        }

        protected override void Append(LoggingEvent loggingEvent)
        {
            if (loggingEvent == null) return;
            try
            {
                var rendered = RenderLoggingEvent(loggingEvent);
                _redirect.WriteLine(rendered);
            }
            catch
            {
                // Swallow exceptions to avoid crashing logging pipeline
            }
        }

        protected override bool RequiresLayout => true;
    }

    /// <summary>
    /// Helper to attach/detach the TextBlockAppender to the log4net repository root logger.
    /// </summary>
    public static class Log4NetRedirector
    {
        private const string AppenderName = "TextBlockAppender";

        public static void Attach(TextBlock output)
        {
            if (output == null) throw new ArgumentNullException(nameof(output));

            var repo = LogManager.GetRepository();
            if (repo is Hierarchy hierarchy)
            {
                // Avoid attaching multiple times
                var existing = hierarchy.Root.GetAppender(AppenderName);
                if (existing != null) return;

                var appender = new TextBlockAppender(output) { Name = AppenderName };
                appender.ActivateOptions();

                hierarchy.Root.AddAppender(appender);
                hierarchy.Configured = true;
            }
            else
            {
                // Fallback: basic configure
                var appender = new TextBlockAppender(output) { Name = AppenderName };
                appender.ActivateOptions();
                BasicConfigurator.Configure(appender);
            }
        }

        public static void Detach()
        {
            var repo = LogManager.GetRepository();
            if (repo is Hierarchy hierarchy)
            {
                var appender = hierarchy.Root.GetAppender(AppenderName);
                if (appender != null)
                {
                    hierarchy.Root.RemoveAppender(AppenderName);
                    appender.Close();
                }
            }
        }
    }
}

