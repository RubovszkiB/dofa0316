namespace LolWPF_V2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Program.Beolvas();
            dtgAdatok.ItemsSource = Program.hosok;
        }
    }
}