using Foundation;
using System;
using UIKit;

namespace AngryNinjas.iOS
{
    // Apps built with the Xcode 27 SDK have to use UIKit's scene life cycle, or UIKit stops them as
    // they launch. As in MonoGame's templates, this class is both the app delegate and the scene
    // delegate: it makes the game when the scene connects, and puts MonoGame's window in the scene.
    internal class Program : UIResponder, IUIApplicationDelegate, IUIWindowSceneDelegate
    {
        private static Game1 game;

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
            return new UISceneConfiguration("Default Configuration", connectingSceneSession.Role)
            {
                DelegateType = typeof(Program),
            };
        }

        [Export("scene:willConnectToSession:options:")]
        public void WillConnect(UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
        {
            if (scene is not UIWindowScene windowScene)
            {
                return;
            }

            // UIKit can connect a scene again after it disconnects one, but there's one game, and
            // it runs once. MonoGame makes its window when the game is made, so the window can join
            // the scene only after that, and has to before Run shows it.
            bool firstRun = game == null;
            game ??= new Game1();
            game.Services.GetService<UIWindow>().WindowScene = windowScene;

            if (firstRun)
            {
                game.Run();
            }
        }
    }
}
