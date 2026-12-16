using System;
using System.Linq;
using AppGame.Shared;
using AppGame.Shared.Scenes;
using CoreGraphics;
using Foundation;
using UIKit;

namespace AppGame.iOS;

[Register ("SimpleGameViewController")]
public class SimpleGameViewController : UIViewController {
    UILabel descriptionLabel;

    public SimpleGameViewController(IntPtr handle) : base(handle)
    {
    }

    public SimpleGameViewController(ObjCRuntime.NativeHandle handle) : base(handle)
    {

    }


    public override void ViewDidLoad ()
    {
        View = new UIView {
            BackgroundColor = UIColor.Red,
        };

        base.ViewDidLoad ();
        Console.WriteLine("View did load...");

        // Show the game's window over the menu's.
        Program.GameWindow.MakeKeyAndVisible();

        Program.Game.LoadGameScene(new SimpleScene(), this);

        var viewController = Program.Game.Services.GetService(typeof(UIViewController)) as UIViewController;

        var viewHeight = viewController.View.Frame.Size.Height;
        var viewWidth = viewController.View.Frame.Size.Width;

        descriptionLabel = new UILabel(new CGRect(0, viewHeight - 100, viewWidth, 44))
        {
            Text = "Simple game with texture and custom font. (This is a native label)",
            TextColor = UIColor.White,
            Lines = 2,
            LineBreakMode = UILineBreakMode.WordWrap,
            TextAlignment = UITextAlignment.Center,
            MinimumFontSize = 28.0f
        };
        viewController.View.AddSubview(descriptionLabel);
    }

    public override void ViewWillAppear(bool animated)
    {
        base.ViewWillAppear(animated);
        Console.WriteLine("View will appear...");
    }

    public override void ViewDidAppear(bool animated)
    {
        base.ViewDidAppear(animated);
        Console.WriteLine("View did appear...");

        if (SampleGame.IsExiting)
        {
            SampleGame.IsExiting = false;

            DismissViewController(true, null);
            RemoveFromParentViewController();

            descriptionLabel.RemoveFromSuperview();

            // Hide the game's window, and show the menu's again.
            Program.GameWindow.Hidden = true;
            Program.MainWindow.MakeKeyAndVisible();
        }
    }
}

