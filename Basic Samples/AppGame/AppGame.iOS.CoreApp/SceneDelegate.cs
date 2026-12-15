using AppGame.Shared;

namespace AppGame.iOS.CoreApp;

[Register ("SceneDelegate")]
public class SceneDelegate : UIResponder, IUIWindowSceneDelegate {

    [Export ("window")]
    public UIWindow? Window { get; set; }

    [Export ("scene:willConnectToSession:options:")]
    public void WillConnect (UIScene scene, UISceneSession session, UISceneConnectionOptions connectionOptions)
    {
        if (scene is not UIWindowScene windowScene || session.Role != UIWindowSceneSessionRole.Application)
        {
            return;
        }

        // UIKit can disconnect a scene and connect a new one while the app keeps running. The game
        // is made only once, and its window moves to the new scene.
        var firstRun = AppDelegate.Game == null;
        AppDelegate.Game ??= new SampleGame ();
        AppDelegate.GameWindow.WindowScene = windowScene;

        if (firstRun)
        {
            // Run shows the game's window, so the window has to be in the scene first.
            AppDelegate.Game.Run ();
        }
        else if (AppDelegate.Game.IsGameOpen)
        {
            // A game screen was open when UIKit disconnected the old scene. Close it as its close
            // button does: the game's next Update calls ExitGame, which removes the screen's
            // native overlay and blanks its Cocos scene.
            SampleGame.IsExiting = true;
        }

        // The menu comes first, in the app's window. The game screens show the game's window.
        AppDelegate.GameWindow.Hidden = true;

        var window = new UIWindow (windowScene);
        window.RootViewController = new MainViewController ();
        window.MakeKeyAndVisible ();
        Window = window;
        AppDelegate.MainWindow = window;
    }

    [Export ("sceneDidDisconnect:")]
    public void DidDisconnect (UIScene scene)
    {
        // Called as the scene is being released by the system.
        // This occurs shortly after the scene enters the background, or when its session is discarded.
        // Release any resources associated with this scene that can be re-created the next time the scene connects.
        // The scene may re-connect later, as its session was not neccessarily discarded (see UIApplicationDelegate `DidDiscardSceneSessions` instead).
    }

    [Export ("sceneDidBecomeActive:")]
    public void DidBecomeActive (UIScene scene)
    {
        // Called when the scene has moved from an inactive state to an active state.
        // Use this method to restart any tasks that were paused (or not yet started) when the scene was inactive.
    }

    [Export ("sceneWillResignActive:")]
    public void WillResignActive (UIScene scene)
    {
        // Called when the scene will move from an active state to an inactive state.
        // This may occur due to temporary interruptions (ex. an incoming phone call).
    }

    [Export ("sceneWillEnterForeground:")]
    public void WillEnterForeground (UIScene scene)
    {
        // Called as the scene transitions from the background to the foreground.
        // Use this method to undo the changes made on entering the background.
    }

    [Export ("sceneDidEnterBackground:")]
    public void DidEnterBackground (UIScene scene)
    {
        // Called as the scene transitions from the foreground to the background.
        // Use this method to save data, release shared resources, and store enough scene-specific state information
        // to restore the scene back to its current state.
    }
}

