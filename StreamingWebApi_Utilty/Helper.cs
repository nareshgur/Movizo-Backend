namespace StreamingWebApi_Utilty
{
    public class Helper
    {
        public enum Roles
        {
            Admin,
            ContentCreator,
            User
        }

        public enum RolesDTO
        {
            User,
            ContentCreator,
            Admin
        }

        public enum PlanType
        {
            Basic,
            Standard,
            Premium
        }

        public enum Status
        {

            Cancelled,
            Active,
            Expired

        }

        public enum PaymentTypes
        {
            Card,
            UPI
        }

        public enum PaymentStatus
        {
            Success,
            Fail
        }

        public enum NotificationType
        {
            NewContent,
            Recommendation,
            Subscription,
            SystemAlert,
            AccountActivity
        }
    }
}
