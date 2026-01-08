namespace BTJAlpha.Shared.Constants.Common
{
    public class ApplicationConstants
    {
        public const string NotFound = "Not Found";
        public const string DefaultPassword = "Admin@123";

        public static class RoleConstant
        {
            public const string Administrator = "Administrator";
            public const string User = "User";
            public const string Manager = "Manager";
          
            public const string AdminDescription = "Administrator role with full access";
            public const string UserDescription = "User role with Limited access";
            public const string ManagerDescription = "Manager role with Limited access";
        }



        public static class FileUploadUrl
        {
            public const string Asset = "Images/Asset/";
            public const string Site = "Images/Site/";
            public const string Stock = "Images/Stock/";
            public const string Buildings = "Images/Buildings/";
            public const string Quote = "Images/Quote/";
            public const string Profile = "Images/ProfilePictures/";
            public const string Supplier = "Images/Supplier/";
            public const string Technician = "Images/Technician/";
            public const string Procedure = "Images/Procedure/";
            public const string Support = "Document/Support/";
            public const string WorkRequest = "Document/WorkRequest/";
        }
    }
}
