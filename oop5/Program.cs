namespace oop5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            IRectangle rectangle = new Rectangle(4, 6);
            ICircle circle = new Circle(5);
            circle.DisplayShapeInfo();
            rectangle.DisplayShapeInfo();
            #endregion

            #region 2
            IAuthenticationService authService = new BasicAuthenticationService();

            Console.WriteLine("Enter username: ");
            string username = Console.ReadLine();

            Console.WriteLine("Enter password: ");
            string password = Console.ReadLine();

            if (authService.AuthenticateUser(username, password))
            {
                Console.WriteLine(" successful.");

                Console.Write(" check authorization: ");
                string role = Console.ReadLine();

                if (authService.AuthorizeUser(username, role))
                {
                    Console.WriteLine(" authorized.");
                }
                else
                {
                    Console.WriteLine("User is NOT  for this role.");
                }
            }
            else
            {
                Console.WriteLine(" failed.");
            }
        
        #endregion

        #region 3
        INotificationService1 emailService = new EmailNotificationService();
        INotificationService1 smsService = new Sms();
        INotificationService1 pushService = new Notification();

        string recipient = "user@example.com";
        string message = "Welcome to our system!";

        emailService.SendNotification(recipient, message);
        smsService.SendNotification("01012345678", message);
        pushService.SendNotification("User123", message);
        #endregion
    }

    }
}


