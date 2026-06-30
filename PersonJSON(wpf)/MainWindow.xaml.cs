using PersonJSONCore;
using System.Diagnostics.Eventing.Reader;
using System.Windows;
using System.Windows.Controls;

namespace PersonJSON_wpf_
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        private Person? OldPerson { get; set; }
        private People People { get; set; } = new People();
        public MainWindow()
        {
            InitializeComponent();
            TypeBox.ItemsSource = Enum.GetValues<PersonType>();
            ResetForm();
        }

        private bool ResetForm()
        {
            var ret = true;
            
            TypeBox.SelectedItem = PersonType.Client;
            LastNameBox.Text = string.Empty;
            EmailBox.Text = string.Empty;

            RefreshGrid();
            OldPerson = null;
            FirstNameBox.Text = string.Empty;
            FirstNameBox.Focus();

            return ret;

        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            
            var Person = InitPerson();
            People.Add(Person);   
            ResetForm();
        }

        public void PeopleGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PeopleGrid.SelectedItem is Person selectedPerson)
            {
                OldPerson = selectedPerson;
                FirstNameBox.Text = selectedPerson.firstName;
                LastNameBox.Text = selectedPerson.lastName;
                EmailBox.Text = selectedPerson.Email;
                TypeBox.SelectedItem = selectedPerson.PersonType;
            }
        }


        private void Update_Click(object sender, RoutedEventArgs e)
        {
            if (OldPerson is { } V1)
            {
                var Person = InitPerson();
                StatusText.Text = $@"{People.Update(V1, Person)}";
                ResetForm();
            }
            else
            {
                StatusText.Text = "No person selected";
            }

        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            if(PeopleGrid.SelectedItem is Person selectedPerson){
                OldPerson = selectedPerson;
                People.Remove(selectedPerson);
                StatusText.Text = $@"{OldPerson.firstName} {OldPerson.lastName} removed.";
                ResetForm();
            }
            else { 
                StatusText.Text = "No person selected";
            }
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            People.Reset();
            ResetForm();
        }

        private void CopyJson_Click(object sender, RoutedEventArgs e)
        {
            
            var JSONVal = People.Serialize();
            Clipboard.SetText(JSONVal);
            StatusText.Text = "Success";   
        }

        private void GetJson_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new GetJSONDialog();
            if (dlg.ShowDialog() == true)
            {
                var JSON = dlg.Json;
                People.LoadFromJson(JSON);
                ResetForm();
            }
        }

        private void GetList_Click(object sender, RoutedEventArgs e)
        {
            if (TypeBox.SelectedItem is PersonType selectedType)
            {
                var emailList = People.GetEmailList(selectedType);
                Clipboard.SetText(emailList);
                StatusText.Text = "Success";
            }
            else
            {
                StatusText.Text = "No type selected";
            }
        }

        private Person InitPerson()
        {
            var ret = new Person
            {
                firstName = FirstNameBox.Text ?? string.Empty,
                lastName = LastNameBox.Text ?? string.Empty,
                PersonType = TypeBox.SelectedItem is PersonType pt ? pt : PersonType.Other,
                Email = EmailBox.Text ?? string.Empty,
            };
            return ret;
        }
        private void RefreshGrid()
        {
            PeopleGrid.ItemsSource = null;
            PeopleGrid.ItemsSource = People.GetAll();
        }
    }
}
