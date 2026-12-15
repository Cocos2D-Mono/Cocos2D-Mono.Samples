using AppGame.Shared;

namespace AppGame.iOS.CoreApp;

// Apps built with the Xcode 27 SDK have to use UIKit's scene life cycle. The app's own scene gets
// SceneDelegate, which makes the game and the app's window.
[Register ("AppDelegate")]
public class AppDelegate : UIApplicationDelegate {
    public static SampleGame Game;

    // The app's window, with the native menu. SceneDelegate sets it.
    public static UIWindow? MainWindow;

    // MonoGame's window, with the game.
    public static UIWindow GameWindow => Game.Services.GetService<UIWindow> ();

    public override UISceneConfiguration GetConfiguration (UIApplication application, UISceneSession connectingSceneSession, UISceneConnectionOptions options)
    {
        var configuration = new UISceneConfiguration ("Default Configuration", connectingSceneSession.Role);

        // The game has one window, so only the app's own scene gets SceneDelegate. Another role,
        // such as a non-interactive external display, gets none, so it never takes the window.
        if (connectingSceneSession.Role == UIWindowSceneSessionRole.Application)
        {
            configuration.DelegateType = typeof (SceneDelegate);
        }

        return configuration;
    }
}
