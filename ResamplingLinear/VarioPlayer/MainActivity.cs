using System;
using Android;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Support.V7.App;
using Android.Views;
using Java.Interop;

namespace JH.Applications
{
    [Activity(Label = "@string/app_name", Theme = "@style/AppTheme.NoActionBar", MainLauncher = true, ScreenOrientation = Android.Content.PM.ScreenOrientation.Portrait)]
    public class MainActivity : Activity
    {
        static private MyClass myClass = null;

        protected override void OnCreate(Bundle savedInstanceState)
        {
            base.OnCreate(savedInstanceState);
            SetContentView(Resource.Layout.activity_main);

            myClass = MyClass.Instance();

            myClass.InitViews(this);
                if (CheckSelfPermission(Manifest.Permission.ReadExternalStorage) != Permission.Granted)
                {
                    RequestPermissions(new string[] { Manifest.Permission.ReadExternalStorage }, 1000);
                }
                else
                    myClass.Startup();
        }

        public override void OnRequestPermissionsResult(int requestCode, string[] permissions, Permission[] grantResult)
        {
            if (grantResult[0] == 0)
            {
                myClass.Startup();
            }
            else
                Finish();

        }

        [Export("randomize")]
        public void randomize(View view)
        {
            myClass.Randomize();
        }

        [Export("skipMusic")]
        public void skipMusic(View view)
        {
            myClass.SkipMusic();
        }

        [Export("pauseContPlayer")]
        public void pauseContPlayer(View view)
        {
            myClass.PauseContPlayer();
        }

        [Export("listView")]
        public void listView(View view)
        {
            myClass.ListView();
        }

    }
}

