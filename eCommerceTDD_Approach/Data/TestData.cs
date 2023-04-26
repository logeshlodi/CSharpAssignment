namespace eCommerceTDD_Approach
{
    public class TestData
    {
        // Properties to store test data
        public string Username { get; }
        public string Password { get; }
        public string SearchItem { get; }

        // Constructor to initialize test data
        public TestData(string username, string password, string searchItem)
        {
            Username = username;
            Password = password;
            SearchItem = searchItem;
        }

        // Method to get the values
        public string GetUsername()
        {
            return Username;
        }

        public string GetPassword()
        {
            return Password;
        }

        public string GetSearchItem()
        {
            return SearchItem;
        }
    }
}
