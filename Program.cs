//using Lec_3_Oop_Assigment.Shipments;

//namespace Lec_3_Oop_Assigment
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            #region Therotical questions

//            #region Q1

//            // Overloading : overriding : binding

//            #region A)

//            #region Method overloading

//            // Method overloading : is using the method name for diffrent meaning by diffrentiating it between (No Of Parameters , ordering , dataType)
//            // return type - variables name in the parameters doesnt involves in method overloading  
//            // Static poly


//            // public void Add(int x , int y) 
//            // public void Add (int y , int x) // False 
//            // public void Add (int x , int y , int z) // Method overloading with no of parameters  
//            // public void Add (double x , int y)  // method overloading with diffrent datatypes (double , int)
//            // public void Add (int x , double y)  // method overloading with diffrent ordering 

//            #endregion

//            #region Method overriding
//            // overriding : is used when you want to inherit a method from parent but change in it's behavior {1 method diffrent behavior }
//            //overriding happens only if there's a {Virtual keyword} in the base method  
//            // Dynamic poly

//            // EX
//            /*   
//             public class X
//                {
//                 public virtual void Over() => cw("Hello from Base class");
//                 }

//            public class Y
//           {
//            public override void Over() => cw("Hello from child class"); // overrided the base method with a diffrent behavior
//            }
//            */

//            //
//            //
//            //
//            //
//            //
//            #endregion

//            #endregion


//            #region B)

//            #region Static binding
//            // static binding | dynamic bindig

//            // Static binding : is a process happens in compile time decides that the ref var runs it's method of the data type 
//            // {Method overloading , operator overloading , Method Hiding [new] }
//            // Ref variable decides

//            // Square s = new Circle() ;
//            // s.show(); // assume show was overLoaded Method {so it's static binding and it'll runs the Square show}
//            // Faster 
//            #endregion

//            //-----------------------------------------

//            #region dynamic binding

//            // dynamic binding :  is a process happens in run time decides that the ref var runs the refrenced method of {actual object in memory }
//            // Slower

//            // Square s = new Circle() ;
//            // s.show 
//            // assume show() was overriden Method {base was virtual} {so it's dynamic binding and it'll runs the circle show in the runtime}

//            #endregion

//            #endregion

//            #endregion




//            #region Q2
//            /*
//                Sealed Classes and Methods

//                a) What is the purpose of the sealed keyword when applied to a class?
//                b) What is the difference between a sealed class and a sealed method?
//                c) Can a sealed method be overridden? Why?

//            */

//            //a)
//            // Sealed keyword : means that no one can inherit from my class and cannot override my methods if the methods is sealed 
//            // provides protection for the logic in this class if you do not want anyone to manipulate with it


//            //b)
//            // sealed class : means no one can {inherits from it} but this class can inherit from any {non sealed class} 3ady
//            // sealed method : means that any derived class can not override my method but it can hide it with {new} or access the method normal 
//            // sealed only block overriding not access or hiding


//            // C)
//            // no , sealed methods can not be overriden because sealed keyword on method blocks overriding chain but doesnt blocks access of the method or hiding it with {new}  
//            #endregion




//            #endregion





//            #region Practical Question


//            #region Thinking


//            //DeliveryAddress deliveryAddress = new DeliveryAddress("cairo","alios",32);
//            //DeliveryAddress deliveryAddress01 = new DeliveryAddress("cairo","alios",4);
//            //Shipment shipment = new Shipment("sh1", "laptop", 30m, 50m, deliveryAddress); // 30
//            //Shipment shipment01 = new Shipment("sh1", "laptop", 30m, 50m, deliveryAddress01); // 30
//            //Shipment shipment02 = new Shipment("sh1", "laptop", 30m, 50m, deliveryAddress01); // 30

//            //shipment.PrintShipment();
//            //Console.WriteLine();
//            //shipment01.PrintShipment();
//            //Console.WriteLine();
//            //shipment02.PrintShipment();


//            //shipment.WeightUpdate(shipment, 169); // Validation works



//            //shipment.WeightUpdate(54, shipment); // 224
//            //Console.WriteLine( (shipment.Weight) ) ; // 224 
//            //shipment.PrintShipment();



//            //DeliveryCenter deliveryCenter = new DeliveryCenter("cairo");
//            //deliveryCenter.AddShipment(shipment);
//            //shipment = deliveryCenter[0];
//            //shipment.PrintShipment();

//            #endregion


//            Driver driver = new Driver(222, "Ali Ahmed Mohamed", 0102390);
//            DeliveryCenter deliveryCenter = new DeliveryCenter("cairo",driver);

//            StandardShipment standardShipment = ReadStandardShipments();
//            //ExpressShipment expressShipment = ReadExpressShipments();
//            //InterNationalShipment interNationalShipment = ReadInterNationalShipment();

//            //Created 3 shipments
//            CreateShipment(standardShipment);
//            //CreateShipment(expressShipment);
//            //CreateShipment(interNationalShipment);

//            standardShipment.PrintShipment();
//            Console.WriteLine("------------");

//            //expressShipment.PrintShipment();
//            //Console.WriteLine("------------");

//            //interNationalShipment.PrintShipment();
//            //Console.WriteLine("------------");












//            #endregion

//        }
//        public static bool CreateShipment(Shipment shipment )
//        {
//            if (shipment is null)
//                return false;

//            DeliveryCenter deliveryCenter = new DeliveryCenter();
//            bool isAdded = deliveryCenter.AddShipment(shipment);

//            return true;

//        }

//        public static Shipment ReadInput(out string? trackingCode, out string? description
//                                           , out decimal weight, out decimal deliveryFee,
//                                          out DeliveryAddress destination)
//        {
//             trackingCode = ReadString ($"Enter Shipment  Tracking code: ");

//             description = ReadString  ($"Enter Shipment  Description: ");

//             weight = ReadDecimal ($"Enter Shipment Weight: ");

//             deliveryFee = ReadDecimal($"Enter Shipment  DeliveryFee: ");

//            string? city = ReadString($"Enter Shipment city: ");

//            string? street = ReadString($"Enter Shipment Street: ");

//            int bulidingNumber = ReadInt($"Enter Shipment Building number: ");

//             destination = new DeliveryAddress(city, street, bulidingNumber);

//            return new Shipment(trackingCode, description, weight, deliveryFee, destination);

//        }

//        public static StandardShipment ReadStandardShipments()
//        {
//            Console.WriteLine("STANDARD SHIPMENT");
//            Console.WriteLine("--------------------------------");

//            ReadInput(out string? trackingCode, out string? description
//                        , out decimal weight, out decimal deliveryFee,
//                       out DeliveryAddress destination);


//            Console.WriteLine("--------------------------------");


//            return new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
//        }
//        public static ExpressShipment ReadExpressShipments()
//        {
//            Console.WriteLine("Express SHIPMENT");
//            Console.WriteLine("--------------------------------");

//            ReadInput(out string? trackingCode, out string? description
//                        , out decimal weight, out decimal deliveryFee,
//                       out DeliveryAddress destination);

//            decimal extraFee = ReadDecimal("Enter Extra Fee: ");


//            Console.WriteLine("--------------------------------");

//            return new ExpressShipment(trackingCode, description, weight, deliveryFee, destination,extraFee);
//        }


//        public static InterNationalShipment ReadInterNationalShipment()
//        {
//            Console.WriteLine("STANDARD SHIPMENT");
//            Console.WriteLine("--------------------------------");

//            ReadInput(out string? trackingCode, out string? description
//                        , out decimal weight, out decimal deliveryFee,
//                       out DeliveryAddress destination);


//            string? destinationCountry = ReadString("Enter Destination Country: ");
//            decimal customFee = ReadDecimal("Enter Custom Fee: ");
//            Console.WriteLine("--------------------------------");


//            return new InterNationalShipment(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customFee);
//        }


//        public static string ReadString(string message)
//        {
//            string value;
//            do 
//            {
//                Console.WriteLine(message);
//                value = Console.ReadLine();
//                Console.WriteLine("------------");

//            }  while (string.IsNullOrWhiteSpace(value));

//            return value;
//        }

//        public static int  ReadInt(string message)
//        {
//            int value;
//            bool isParsed;
//            do 
//            {
//                Console.WriteLine(message);
//                isParsed = int.TryParse(Console.ReadLine(), out value);
//                Console.WriteLine("------------");

//            } while (!isParsed || value < 0);

//            return value;
//        }
//        public static decimal ReadDecimal(string message)
//        {
//            decimal value;
//            bool isParsed;
//            do
//            {
//                Console.WriteLine(message);
//                isParsed = decimal.TryParse(Console.ReadLine(), out value);
//                Console.WriteLine("------------");


//            } while (!isParsed || value < 0);

//            return value;
//        }
//    }
//}


using Lec_3_Oop_Assigment.Shipments;

namespace Lec_3_Oop_Assigment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Therotical questions

            #region Q1

            // Overloading : overriding : binding

            #region A)

            #region Method overloading

            // Method overloading : is using the method name for diffrent meaning by diffrentiating it between (No Of Parameters , ordering , dataType)
            // return type - variables name in the parameters doesnt involves in method overloading  
            // Static poly


            // public void Add(int x , int y) 
            // public void Add (int y , int x) // False 
            // public void Add (int x , int y , int z) // Method overloading with no of parameters  
            // public void Add (double x , int y)  // method overloading with diffrent datatypes (double , int)
            // public void Add (int x , double y)  // method overloading with diffrent ordering 

            #endregion

            #region Method overriding
            // overriding : is used when you want to inherit a method from parent but change in it's behavior {1 method diffrent behavior }
            //overriding happens only if there's a {Virtual keyword} in the base method  
            // Dynamic poly

            // EX
            /*   
             public class X
                {
                 public virtual void Over() => cw("Hello from Base class");
                 }

            public class Y
           {
            public override void Over() => cw("Hello from child class"); // overrided the base method with a diffrent behavior
            }
            */

            //
            //
            //
            //
            //
            #endregion

            #endregion


            #region B)

            #region Static binding
            // static binding | dynamic bindig

            // Static binding : is a process happens in compile time decides that the ref var runs it's method of the data type 
            // {Method overloading , operator overloading , Method Hiding [new] }
            // Ref variable decides

            // Square s = new Circle() ;
            // s.show(); // assume show was overLoaded Method {so it's static binding and it'll runs the Square show}
            // Faster 
            #endregion

            //-----------------------------------------

            #region dynamic binding

            // dynamic binding :  is a process happens in run time decides that the ref var runs the refrenced method of {actual object in memory }
            // Slower

            // Square s = new Circle() ;
            // s.show 
            // assume show() was overriden Method {base was virtual} {so it's dynamic binding and it'll runs the circle show in the runtime}

            #endregion

            #endregion

            #endregion




            #region Q2
            /*
                Sealed Classes and Methods

                a) What is the purpose of the sealed keyword when applied to a class?
                b) What is the difference between a sealed class and a sealed method?
                c) Can a sealed method be overridden? Why?
             
            */

            //a)
            // Sealed keyword : means that no one can inherit from my class and cannot override my methods if the methods is sealed 
            // provides protection for the logic in this class if you do not want anyone to manipulate with it


            //b)
            // sealed class : means no one can {inherits from it} but this class can inherit from any {non sealed class} 3ady
            // sealed method : means that any derived class can not override my method but it can hide it with {new} or access the method normal 
            // sealed only block overriding not access or hiding


            // C)
            // no , sealed methods can not be overriden because sealed keyword on method blocks overriding chain but doesnt blocks access of the method or hiding it with {new}  
            #endregion




            #endregion





            #region Practical Question


            #region Thinking


            //DeliveryAddress deliveryAddress = new DeliveryAddress("cairo","alios",32);
            //DeliveryAddress deliveryAddress01 = new DeliveryAddress("cairo","alios",4);
            //Shipment shipment = new Shipment("sh1", "laptop", 30m, 50m, deliveryAddress); // 30
            //Shipment shipment01 = new Shipment("sh1", "laptop", 30m, 50m, deliveryAddress01); // 30
            //Shipment shipment02 = new Shipment("sh1", "laptop", 30m, 50m, deliveryAddress01); // 30

            //shipment.PrintShipment();
            //Console.WriteLine();
            //shipment01.PrintShipment();
            //Console.WriteLine();
            //shipment02.PrintShipment();


            //shipment.WeightUpdate(shipment, 169); // Validation works



            //shipment.WeightUpdate(54, shipment); // 224
            //Console.WriteLine( (shipment.Weight) ) ; // 224 
            //shipment.PrintShipment();



            //DeliveryCenter deliveryCenter = new DeliveryCenter("cairo");
            //deliveryCenter.AddShipment(shipment);
            //shipment = deliveryCenter[0];
            //shipment.PrintShipment();

            #endregion


            // Values to type when running (same as the expected output):
            // Standard      : SH001 , Laptop       , 3 , 80  , cairo , alios , 32
            // Express       : SH002 , Mobile Phone , 2 , 60  , cairo , alios , 32 , extra fee 30
            // International : SH003 , Television   , 8 , 120 , cairo , alios , 32 , Germany , customs fee 100

            string line = "==========================================";

            // a) Create a Driver
            Driver driver = new Driver(222, "Ahmed Mohamed", 0102390);

            // b) Create a DeliveryCenter  &  c) Assign the Driver to it {through the ctor}
            DeliveryCenter deliveryCenter = new DeliveryCenter("cairo", driver);

            // d) StandardShipment  e) ExpressShipment  f) InternationalShipment
            StandardShipment standardShipment = ReadStandardShipments();
            ExpressShipment expressShipment = ReadExpressShipments();
            InterNationalShipment interNationalShipment = ReadInterNationalShipment();

            // g) Add all shipments to the DeliveryCenter
            CreateShipment(deliveryCenter, standardShipment);
            CreateShipment(deliveryCenter, expressShipment);
            CreateShipment(deliveryCenter, interNationalShipment);


            // h) Print all shipments using PrintAllShipments()
            Console.WriteLine(line);
            Console.WriteLine("Delivery Center");
            Console.WriteLine(line);
            Console.WriteLine($"Driver : {deliveryCenter.Driver.FullName}");

            deliveryCenter.PrintAllShipments(); // every shipment runs it's own overriden PrintShipment {dynamic binding}
            Console.WriteLine(line);


            // i) DeliveryHelper.PrintShipmentDetails() for each shipment
            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standardShipment);
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            DeliveryHelper.PrintShipmentDetails(interNationalShipment);
            Console.WriteLine(line);


            // j) Both versions of WeightUpdate() {method overloading by ordering}
            Console.WriteLine("Updating Weight...");
            Console.WriteLine($"Original Weight : {standardShipment.Weight} KG");

            standardShipment.WeightUpdate(standardShipment, 5m);   // version 1 (Shipment , decimal) : replaces the weight
            Console.WriteLine($"Updated Weight : {standardShipment.Weight} KG");

            standardShipment.WeightUpdate(0.5m, standardShipment); // version 2 (decimal , Shipment) : adds the packing weight
            Console.WriteLine($"Updated Weight After Packing : {standardShipment.Weight} KG");
            Console.WriteLine(line);


            // k) Shipment[] holding mixed types and print all of them in a loop
            Console.WriteLine("Printing Using Shipment[]...");

            Shipment[] shipments = { standardShipment, expressShipment, interNationalShipment }; // base ref holds child objects

            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment(); // actual object decides {dynamic binding}
                Console.WriteLine("------------");
            }
            Console.WriteLine(line);


            // l) Sealed class & sealed method

            // Sealed method : PriorityInterNationalShipment.GenerateCustomsReport {public sealed override void GenerateCustomsReport()}
            // class SuperPriority : PriorityInterNationalShipment
            // {
            //     public override void GenerateCustomsReport() { }   // compile error : cannot override sealed member
            //     public new void GenerateCustomsReport() { }        // allowed : hiding is not blocked by sealed
            // }

            // it can still be called normally : sealed only blocks overriding
            PriorityInterNationalShipment priorityShipment = new PriorityInterNationalShipment();
            priorityShipment.GenerateCustomsReport();

            // Sealed class : if StandardShipment is declared {internal sealed class StandardShipment : Shipment}
            // class PremiumShipment : StandardShipment { }   // compile error : cannot inherit from sealed class

            #endregion

        }
        public static bool CreateShipment(DeliveryCenter deliveryCenter, Shipment shipment)
        {
            if (shipment is null)
                return false;

            bool isAdded = deliveryCenter.AddShipment(shipment);

            return isAdded;

        }

        // void now : the old version did "new Shipment(...)" which reserved the address,
        // so the real StandardShipment/ExpressShipment/InterNationalShipment got "Address Is Reserved" and lost its address
        public static void ReadInput(out string? trackingCode, out string? description
                                           , out decimal weight, out decimal deliveryFee,
                                          out DeliveryAddress destination)
        {
            trackingCode = ReadString($"Enter Shipment  Tracking code: ");

            description = ReadString($"Enter Shipment  Description: ");

            weight = ReadDecimal($"Enter Shipment Weight: ");

            deliveryFee = ReadDecimal($"Enter Shipment  DeliveryFee: ");

            string? city = ReadString($"Enter Shipment city: ");

            string? street = ReadString($"Enter Shipment Street: ");

            int bulidingNumber = ReadInt($"Enter Shipment Building number: ");

            destination = new DeliveryAddress(city, street, bulidingNumber);

        }

        public static StandardShipment ReadStandardShipments()
        {
            Console.WriteLine("STANDARD SHIPMENT");
            Console.WriteLine("--------------------------------");

            ReadInput(out string? trackingCode, out string? description
                        , out decimal weight, out decimal deliveryFee,
                       out DeliveryAddress destination);


            Console.WriteLine("--------------------------------");


            return new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
        }
        public static ExpressShipment ReadExpressShipments()
        {
            Console.WriteLine("Express SHIPMENT");
            Console.WriteLine("--------------------------------");

            ReadInput(out string? trackingCode, out string? description
                        , out decimal weight, out decimal deliveryFee,
                       out DeliveryAddress destination);

            decimal extraFee = ReadDecimal("Enter Extra Fee: ");


            Console.WriteLine("--------------------------------");

            return new ExpressShipment(trackingCode, description, weight, deliveryFee, destination, extraFee);
        }


        public static InterNationalShipment ReadInterNationalShipment()
        {
            Console.WriteLine("INTERNATIONAL SHIPMENT");
            Console.WriteLine("--------------------------------");

            ReadInput(out string? trackingCode, out string? description
                        , out decimal weight, out decimal deliveryFee,
                       out DeliveryAddress destination);


            string? destinationCountry = ReadString("Enter Destination Country: ");
            decimal customFee = ReadDecimal("Enter Custom Fee: ");
            Console.WriteLine("--------------------------------");


            return new InterNationalShipment(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customFee);
        }


        public static string ReadString(string message)
        {
            string value;
            do
            {
                Console.WriteLine(message);
                value = Console.ReadLine();
                Console.WriteLine("------------");

            } while (string.IsNullOrWhiteSpace(value));

            return value;
        }

        public static int ReadInt(string message)
        {
            int value;
            bool isParsed;
            do
            {
                Console.WriteLine(message);
                isParsed = int.TryParse(Console.ReadLine(), out value);
                Console.WriteLine("------------");

            } while (!isParsed || value < 0);

            return value;
        }
        public static decimal ReadDecimal(string message)
        {
            decimal value;
            bool isParsed;
            do
            {
                Console.WriteLine(message);
                isParsed = decimal.TryParse(Console.ReadLine(), out value);
                Console.WriteLine("------------");


            } while (!isParsed || value < 0);

            return value;
        }
    }
}
