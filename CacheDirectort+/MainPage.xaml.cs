namespace CacheDirectort_
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
        public async Task<string> LoadUserData()

        {
            try
            {
                string filePath = Path.Combine(FileSystem.CacheDirectory, "user.txt");



                if (!File.Exists(filePath))
                {
                    return null;
                }
                string content = await File.ReadAllTextAsync(filePath);
                return content;
            }
            catch (IOException ex)
            {
                System.Diagnostics.Debug.WriteLine($"IO Exception: {ex.Message}");
                return null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"General Exception: {ex.Message}");
                return null;
            }

                

        }


    }
}
