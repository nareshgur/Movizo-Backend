namespace StreamingAppBackend.Models
{
    public class CardPaymentMethod
    {
        public int Id { get; set; }
        public double CardNumber { get; set; }
        public int Cvv { get; set; }
        public DateOnly  ExpiryDate  { get; set; }
        public string CardHolderName { get; set; }
    }
}
