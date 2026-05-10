namespace Ecommerce.Application.Common.StaticMessages
{
    public static class StaticMessage
    {
        public static string GetInvalidId(string culture)
        {
            switch (culture)
            {
                case "az":
                    return "Id 0-dan böyük olmalıdır";
                case "en":
                    return "Id must be greater than 0";
                default:
                    return "Id must be greater than 0";
            }
        }
    }
}
