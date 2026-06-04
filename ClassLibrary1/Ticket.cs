namespace ClassLibrary1
{
    public class Ticket
    {

        private static int _ticketCounter = 0;
        public string MovieName
        {
            get;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    field = value;
                }
            }
        }

        public decimal Price
        {
            get;
            set
            {
                if (value > 0)
                {
                    field = value;
                }
            }
        }

        public int TicketId { get;}

        public Ticket (string movieName, decimal price)
        {
            TicketId = ++_ticketCounter;

            MovieName = movieName;
            Price = price;

        }

        public decimal PriceAfterTax
        {
            get => Price * 1.14m;
        }

        public override string ToString()
        {
            return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} EGP";
        }

        public static int GetTotalTickets()
        {
            return _ticketCounter;
        }








    }
}
