using System.Windows;

namespace RecipeClient
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = new RecipeClient.ViewModels.ClientViewModel();
        }

        private void FindRecipe_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is RecipeClient.ViewModels.ClientViewModel viewModel)
            {
                viewModel.SendRequest();
            }
        }
    }
}