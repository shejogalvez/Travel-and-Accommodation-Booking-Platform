namespace Backend.Db.Models.Auth;

[Flags]
public enum Roles
{
    User = 0b0001,
    Admin = 0b0010,
    RootAdmin = 0b0100,
}

public static class RolesExtensionMethods {
    
    public static List<string> ToList(this Roles roles)
    {
        List<string> result = [];
        if ((roles & Roles.User) > 0)
        {
            result.Add("User");
        }
        if ((roles & (Roles.Admin | Roles.RootAdmin)) > 0)
        {
            result.Add("Admin");
        }
        return result;
    }
}