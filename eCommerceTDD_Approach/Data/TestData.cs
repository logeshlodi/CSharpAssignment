namespace eCommerceTDD_Approach
{
    public class TestData
    {
        // Properties to store test data
        public static string UserName { get; } = "your_username";
        public static string Password { get; } = "your_password";
        public static string SearchItem { get; } = "your_search_item";
        // Add more properties for other test data as needed

        // Methods to retrieve test data
        public static string GetUserData(string userType)
        {
            // Logic to retrieve user data based on user type
            string userData = string.Empty;
            if (userType == "admin")
            {
                userData = "admin_user_data";
            }
            else if (userType == "customer")
            {
                userData = "customer_user_data";
            }
            // Add more logic to retrieve data for other user types

            return userData;
        }

        // Methods to retrieve data from external sources, such as Excel or CSV files
        public static string GetTestDataFromExcel(string sheetName, string columnName)
        {
            // Logic to read test data from Excel file
            string testData = string.Empty;
            // Add logic to read data from Excel based on sheet name and column name

            return testData;
        }

        // Other methods to retrieve test data as needed
    }
}
