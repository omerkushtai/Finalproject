namespace Models;

public static class AppSession
{
    public static User? CurrentUser { get; set; }

    public static bool IsLoggedIn => CurrentUser != null;

    public static bool IsAdmin =>
        CurrentUser?.Role == "Admin";

    public static bool IsRegularUser =>
        CurrentUser?.Role == "User";

    public static bool IsGuest => CurrentUser == null;

    public static void Logout()
    {
        CurrentUser = null;
    }
}
