// MainPage.xaml.cs

using System.Collections.ObjectModel;

namespace MauiCollapserTest;

public partial class MainPage : ContentPage
{
	public ObservableCollection<ItemCategory> Categories { get; } =
	[
		new ItemCategory { Id = "1", Name = "Fruits" },
	];

	public MainPage()
	{
		BindingContext = this;
		InitializeComponent();
	}
}

