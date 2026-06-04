namespace ClothShop_ManagementSys
{
    
    public static class Session
    {
        public static string UserName { get; set; }
        public static string UserRole { get; set; }

        public static bool IsAdmin    => UserRole == "Admin";
        public static bool IsManager  => UserRole == "Admin" || UserRole == "Manager";

        public static void Clear()
        {
            UserName = null;
            UserRole = null;
        }
    }
}
