using SRPOCP.Log;
using SRPOCP.Payment;
using SRPOCP.Shape;
using System.Drawing;

namespace SRPOCP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //IShape shape = new Circle(5);
            //Console.WriteLine($"Area of circle with Radius {5} is {shape.Area()}");
            //IShape shape1 = new Square(4);
            //Console.WriteLine($"Area of square with Side {4} is {shape1.Area()}");
            //IShape shape2 = new Triangle(3, 6);
            //Console.WriteLine($"Area of Triangle with Base {3} and Height {6} is {shape2.Area()}");
            //IShape shape3 = new rectangle(4, 5);
            //Console.WriteLine($"Area of Rectangle with Length {4} and Width {5} is {shape3.Area()}");

            //Console.WriteLine("----------------------------------");

            //ILogger fileLogger = new FileLogger();
            //Logger logger = new Logger(fileLogger);
            //logger.Log("This is a file log message.");

            //ILogger dbLogger = new DatabaseLogger();
            //Logger logger1 = new Logger(dbLogger);
            //logger1.Log("This is a database log message.");

            
            IPaymentProcessor paymentProcessor1 = new PayPalPayment();
            PaymentGateway paymentGateway = new PaymentGateway(paymentProcessor1);
            paymentGateway.MakePayment(100.00m);

            IPaymentProcessor paymentProcessor2 = new MomoPalPayment();
            PaymentGateway paymentGateway1 = new PaymentGateway(paymentProcessor2);
            paymentGateway1.MakePayment(200.00m);


        }
    }
}
