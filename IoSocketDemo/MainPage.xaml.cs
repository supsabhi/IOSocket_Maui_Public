using IoSocketDemo.ViewModel;

namespace IoSocketDemo
{
    public partial class MainPage : ContentPage
    {
        private readonly ParkingViewModel viewModel;

        public MainPage()
        {
            InitializeComponent();
            viewModel = new ParkingViewModel();
            BindingContext = viewModel;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            viewModel.Start();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            viewModel.Stop();
        }
    }

}
