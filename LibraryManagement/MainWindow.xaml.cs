using System.Windows;
using System.Windows.Controls;
// You might not need all these 'using' statements for a simple dashboard,
// but they don't hurt if Visual Studio added them by default.
// using System.Text;
// using System.Windows.Data;
// using System.Windows.Documents;
// using System.Windows.Input;
// using System.Windows.Media;
// using System.Windows.Media.Imaging;
// using System.Windows.Navigation;
// using System.Windows.Shapes;

namespace LibraryManagement; // This is a file-scoped namespace (C# 10 and above)

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        // Set the initial selected item in the sidebar when the dashboard loads
        // This will display the "Dashboard Overview" content by default.
        NavListBox.SelectedIndex = 0;
    }

    /// <summary>
    /// Handles the SelectionChanged event of the navigation ListBox.
    /// Updates the PageTitle and the content displayed in the MainContentPresenter.
    /// </summary>
    /// <param name="sender">The source of the event (NavListBox).</param>
    /// <param name="e">The event data.</param>
    private void NavListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // Check if a ListBoxItem was actually selected
        if (NavListBox.SelectedItem is ListBoxItem selectedItem)
        {
            // Update the main page title based on the selected item's visible content
            PageTitle.Text = selectedItem.Content.ToString();

            // Set the content of the MainContentPresenter to the Tag of the selected item.
            // The DashboardContentTemplateSelector will then use this Tag (e.g., "Dashboard", "Books")
            // to pick the correct DataTemplate to display.
            MainContentPresenter.Content = selectedItem.Tag?.ToString();
        }
    }

    /// <summary>
    /// Handles the Click event of the Logout button.
    /// Prompts the user for confirmation and navigates back to the login screen.
    /// </summary>
    /// <param name="sender">The source of the event (Logout Button).</param>
    /// <param name="e">The event data.</param>
    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        // Display a confirmation message box to the user
        MessageBoxResult result = MessageBox.Show(
            "Are you sure you want to log out?", // Message text
            "Logout Confirmation",              // Message box title
            MessageBoxButton.YesNo,             // Buttons available (Yes/No)
            MessageBoxImage.Question            // Icon (Question mark)
        );

        // If the user confirms logout (clicks 'Yes')
        if (result == MessageBoxResult.Yes)
        {
            // --- IMPORTANT LOGIC FOR LOGOUT FLOW ---
            // This assumes you have a separate Login Window (e.g., named 'LoginWindow.xaml'
            // with a class 'LoginWindow' in the 'LibraryManagement' namespace).
            // If your initial login screen was *also* named 'MainWindow' and you've repurposed this one
            // as the dashboard, you will need to create a new, distinct LoginWindow.

            try
            {
                // Create a new instance of your LoginWindow.
                // Ensure 'LoginWindow' class exists in the 'LibraryManagement' namespace.
                var loginWindow = new LibraryManagement.LoginWindow();

                // Show the Login Window
                loginWindow.Show();

                // Close the current Dashboard Window
                this.Close();
            }
            catch (System.Exception ex)
            {
                // Handle case where LoginWindow might not exist or has errors
                MessageBox.Show($"Error during logout: Could not open login window. Details: {ex.Message}", "Logout Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}