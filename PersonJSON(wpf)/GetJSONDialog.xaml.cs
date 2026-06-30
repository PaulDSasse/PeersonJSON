using System.Windows;

namespace PersonJSON_wpf_
{
    
    public partial class GetJSONDialog : Window
    {
        public string Json { get; private set; } = string.Empty;
        public GetJSONDialog()
        {
            InitializeComponent();
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            Json = JsonTextBox.Text;
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}