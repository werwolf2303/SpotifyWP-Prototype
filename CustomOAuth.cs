using System;
using System.Reflection;
using System.Threading;
using lib.core;
using lib.mercury;
using Spotify;

namespace SpotifyWP
{
    public class CustomOAuth : OAuth
    {
        private object authLock = new object();
        private bool authOk = false;
        
        public CustomOAuth() : base(MercuryRequests.KEYMASTER_CLIENT_ID, new Uri("spotifywp://login"))
        {
        }
        
        public new LoginCredentials flow()
        {
            string authUrl = getAuthUrl();
            Windows.System.Launcher.LaunchUriAsync(new Uri(authUrl));
            Console.WriteLine("OAuth uri: " + authUrl);
            lock (authLock)
            {
                Monitor.Wait(authLock);
            }
            if (!authOk)
                return null;
            requestToken();
            return getCredentials();
        }
        
        public new void setCode(string code)
        {
            base.setCode(code);
            authOk = true;
            lock (authLock)
            {
                Monitor.PulseAll(authLock);
            }
        }

        public new void Dispose()
        {
            lock (authLock)
            {
                Monitor.PulseAll(authLock);
            }
        }
    }
}