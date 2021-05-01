using System;
using Android;
using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Runtime;
using Android.Views;

namespace JH.Applications
{
	[Activity(Label = "@string/app_name", Theme = "@style/AppTheme.NoActionBar", MainLauncher = true,ScreenOrientation =Android.Content.PM.ScreenOrientation.Landscape)]
	public class MainActivity : Activity
	{
		MyClass myClass;

		protected override void OnCreate(Bundle savedInstanceState)
		{
			base.OnCreate(savedInstanceState);

			SetContentView(Resource.Layout.activity_main);

			myClass = MyClass.Instance();

			myClass.InitViews(this);
		}

	}
}
