namespace TagerAI.Common.Constants;

public static class ErrorCodes
{
    public static class Auth
    {
        public static class Request
        {
            public const string Invalid = "Auth.Request.Invalid";
        }

        public static class Register
        {
            public static class Request
            {
                public const string Invalid = "Auth.Register.Request.Invalid";
            }

            public static class Email
            {
                public const string AlreadyRegistered = "Auth.Register.Email.AlreadyRegistered";
            }

            public static class Identity
            {
                public const string CreateUser = "Auth.Register.Identity.CreateUser";
                public const string AssignOwnerRole = "Auth.Register.Identity.AssignOwnerRole";
            }
        }

        public static class Login
        {
            public static class Request
            {
                public const string Invalid = "Auth.Login.Request.Invalid";
            }

            public static class Credentials
            {
                public const string Invalid = "Auth.Login.Credentials.Invalid";
            }
        }

        public static class Refresh
        {
            public static class Request
            {
                public const string Invalid = "Auth.Refresh.Request.Invalid";
            }

            public static class Token
            {
                public const string InvalidOrExpired = "Auth.Refresh.Token.InvalidOrExpired";
                public const string InvalidUserContext = "Auth.Refresh.Token.InvalidUserContext";
            }
        }

        public static class Logout
        {
            public static class Request
            {
                public const string Invalid = "Auth.Logout.Request.Invalid";
            }

            public static class RefreshToken
            {
                public const string Required = "Auth.Logout.RefreshToken.Required";
                public const string NotFound = "Auth.Logout.RefreshToken.NotFound";
            }
        }

        public static class ForgotPassword
        {
            public static class Request
            {
                public const string Invalid = "Auth.ForgotPassword.Request.Invalid";
            }

            public static class Email
            {
                public const string Required = "Auth.ForgotPassword.Email.Required";
            }
        }

        public static class ResetPassword
        {
            public static class Request
            {
                public const string Invalid = "Auth.ResetPassword.Request.Invalid";
            }

            public static class Email
            {
                public const string UserNotFound = "Auth.ResetPassword.Email.UserNotFound";
            }

            public static class Token
            {
                public const string Required = "Auth.ResetPassword.Token.Required";
            }

            public static class Identity
            {
                public const string RemovePassword = "Auth.ResetPassword.Identity.RemovePassword";
                public const string SetPassword = "Auth.ResetPassword.Identity.SetPassword";
            }
        }
        public static class ConfirmEmail
        {
            public static class Request
            {
                public const string Invalid = "Auth.ConfirmEmail.Request.Invalid";
            }

            public static class Email
            {
                public const string UserNotFound = "Auth.ConfirmEmail.Email.UserNotFound";
            }

            public static class Token
            {
                public const string Invalid = "Auth.ConfirmEmail.Token.Invalid";
                public const string Expired = "Auth.ConfirmEmail.Token.Expired";
            }
        }
        public static class Profile
        {
            public static class Token
            {
                public const string InvalidSubject = "Auth.Profile.Token.InvalidSubject";
            }
        }
    }

    public static class Resource
    {
        public const string NotFound = "Resource.NotFound";
        public const string Conflict = "Resource.Conflict";
    }

    public static class Feature
    {
        public const string FeatureDisabled = "Feature.FeatureDisabled";
        public const string FeatureDependencyNotMet = "Feature.FeatureDependencyNotMet";
    }

    public static class Domain
    {
        public const string Invalid = "Domain.Invalid";
    }

    public static class Server
    {
        public const string Unexpected = "Server.Unexpected";
    }

    public static class Media
    {
        public static class Upload
        {
            public const string FileMissing          = "Media.Upload.FileMissing";
            public const string FileTooLarge         = "Media.Upload.FileTooLarge";
            public const string UnsupportedMimeType  = "Media.Upload.UnsupportedMimeType";
            public const string AzureRequestFailed   = "Media.Upload.AzureRequestFailed";
            public const string Unexpected           = "Media.Upload.Unexpected";
        }
    }

    public static class Catalog
    {
        public static class ProductMessage
        {
            public const string NotShareable = "Catalog.ProductMessage.NotShareable";
            public const string ImageRequired = "Catalog.ProductMessage.ImageRequired";
            public const string PublicProductNotFound = "Catalog.PublicProduct.NotFound";
        }
    }
}
