// Collapser.xaml.cs

using CommunityToolkit.Maui;

namespace MauiCollapserTest;

public partial class Collapser : ContentView
{
	[BindableProperty] public partial string Label { get; set; } = string.Empty;

	public Collapser()
	{
		InitializeComponent();
	}
}
