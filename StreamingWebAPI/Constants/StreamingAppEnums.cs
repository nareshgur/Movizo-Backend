namespace StreamingWebAPI.Constants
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
        NetBanking,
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
