using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Networking.Sockets;
using Windows.Storage;
using Windows.Storage.Streams;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;
using Connectstate;
using lib.core;
using log4net.Appender;
using log4net.Core;
using SpotifyWP.logging;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace SpotifyWP
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        private Session _session;
        public static CustomOAuth OAuth { get; set; }
        
        public MainPage()
        {
            this.InitializeComponent();

            var redirect = new LogRedirect(ConsoleOutput);
            Console.SetOut(redirect);
            Console.SetError(redirect);
            Log4NetRedirector.Attach(ConsoleOutput);
            
            new Thread(() =>
            {
                OAuth = new CustomOAuth();
                
                String localFolderPath = ApplicationData.Current.LocalFolder.Path;
                Session.Configuration configuration = new Session.Configuration.Builder()
                    .SetCacheEnabled(false)
                    .SetStoreCredentials(true)
                    .SetStoredCredentialsFile(Path.Combine(localFolderPath, "credentials.json"))
                    .Build();
                _session = new Session.Builder(configuration)
                    .SetDeviceName("SpotifyWP")
                    .SetDeviceType(DeviceType.Smartphone)
                    .Credentials(OAuth.flow())
                    .Create();
            }).Start();

            Console.WriteLine("librespot-csharp Thread started");
        }

        // Added protocol handling: process URI when navigated to
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is Uri uri)
            {
                HandleProtocolActivation(uri);
            }
        }

        /// <summary>
        /// Called by App.OnActivated to forward protocol activation URIs.
        /// Parses the token and logs it; replace with app-specific handling.
        /// </summary>
        public void HandleProtocolActivation(Uri uri)
        {
            if (uri == null) return;

            Console.WriteLine("Protocol activation URI received: " + uri.ToString());
        }
    }
}