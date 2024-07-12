namespace EcoGo2
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        
        private void OnSignInClicked(object sender, EventArgs e)
        {
            // Navigate to the Sign In page
            DisplayAlert("Sign In", "Navigate to Sign In Page", "OK");
        }

        private void OnSignUpClicked(object sender, EventArgs e)
        {
            // Navigate to the Sign Up page
            DisplayAlert("Sign Up", "Navigate to Sign Up Page", "OK");
        }

        private void OnGuestClicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new MapPage());
        }
    }
}