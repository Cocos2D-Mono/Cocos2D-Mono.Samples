using System;
using System.Diagnostics;
using System.Linq;
using AppGame.Shared;
using AppGame.Shared.Scenes;
using Foundation;
using UIKit;

namespace AppGame.iOS
{
    // Apps built with the Xcode 27 SDK have to use UIKit's scene life cycle, so this class is both
    // the app delegate and the scene delegate. The main storyboard, which Info.plist's
    // UIMainStoryboardFile used to name, now comes from the scene configuration.
    //
    // The app's scene has two windows: the storyboard's, with the native menu, and MonoGame's,
    // with the game. The game view controllers switch between them.
    internal class Program : UIResponder, IUIApplicationDelegate, IUIWindowSceneDelegate
    {
        public static SampleGame Game;

        // The storyboard's window, with the native menu.
        public static UIWindow MainWindow;

        // MonoGame's window, with the game.
        public static UIWindow GameWindow => Game.Services.GetService<UIWindow>();

        // UIKit puts the storyboard's window here before it calls WillConnect.
        [Export("window")]
        public UIWindow Window
        {
            get;
            set;
        }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main(string[] args)
        {
            UIApplication.Main(args, null, typeof(Program));
        }

        [Export("application:configurationForConnectingSceneSession:options:")]
        public UISceneConfiguration GetConfiguration(UIApplication application, UISceneSession connectingSceneSession, UISceneConnectionOptions options)
        {
            var configuration = new UISceneConfiguration("Default Configuration", connectingSceneSession.Role);

            // The game has one window, so only the app's own scene gets this class as its delegate,
            // and the storyboard. Another role, such as a non-interactive external display, gets
            // neither, so it never takes the window.
            if (connectingSceneSession.Role == UIWindowSceneSessionRole.Application)
            {
                configuration.DelegateType = typeof(Program);
                configuration.Storyboard = UIStoryboard.FromName("MainStoryboard", null);
            }

            return configuration;
        }

        [Export("scene:willConnectToSession:options:")]
        public void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
        {
            if (scene is not UIWindowScene windowScene || session.Role != UIWindowSceneSessionRole.Application)
            {
                return;
            }

            MainWindow = Window;

            // UIKit can disconnect a scene and connect a new one while the app keeps running. The
            // game is made only once, and its window moves to the new scene.
            var firstRun = Game == null;
            Game ??= new SampleGame();
            GameWindow.WindowScene = windowScene;

            if (firstRun)
            {
                // Run shows the game's window, so the window has to be in the scene first.
                Game.Run();
            }
            else if (Game.IsGameOpen)
            {
                // A game screen was open when UIKit disconnected the old scene. Close it as its
                // close button does: the game's next Update calls ExitGame, which removes the
                // screen's native label and blanks its Cocos scene.
                SampleGame.IsExiting = true;
            }

            // The menu comes first. The game view controllers show the game's window.
            GameWindow.Hidden = true;
            MainWindow.MakeKeyAndVisible();
        }
    }
}
