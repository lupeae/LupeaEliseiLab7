namespace LupeaEliseiLab7;


public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}
	async void OnSaveButtonClicked(object sender, EventArgs e)
	{
		var slist = (Models.ShopList)BindingContext;
		slist.Date = DateTime.UtcNow;
		await App.Database.SaveShopListAsync(slist);
		await Navigation.PopAsync();
    }
	async void OnDeleteButtonClicked(object sender, EventArgs e)
		{
		var slist = (Models.ShopList)BindingContext;
		await App.Database.DeleteShopListAsync(slist);
		await Navigation.PopAsync();
    }
    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((Models.ShopList)
       this.BindingContext)
        {
            BindingContext = new Models.Product()
        });

    }
    async void OnDeleteItemClicked(object sender, EventArgs e)
    {
        Button button = (Button)sender;
        Models.Product product = (Models.Product)button.BindingContext;

        await App.Database.DeleteProductAsync(product);

        var shopList = (Models.ShopList)BindingContext;

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopList.ID);
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var shopl = (Models.ShopList)BindingContext;

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }
}