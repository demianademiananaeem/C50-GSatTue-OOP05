using AssignmentOop3;

namespace AssignmentOop5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            #region Part01 Q1
            /* a) Both variable refer to the same object in memory.
             * b)No , assigning one object variable to another does not create a new objet.
             * it only copies the refernce.
             * c)Copying a refernce means two variables refer to the same object .
             * copying an object means creationg a new object with the same data.
             * 
             */
            #endregion

            #region Part01 Q2
            /*a) Ashallow copy create a new object and copies the value of all fields.
             * Refernce-type fields are copied as refernces,not as separate objects.
             * B) A deep copy creates a new object and also creates independent copies of all refernced objects. 
             * c) Refernce-type members are copied as refernces,so both object share the same refernced object.
             * d) Refernce-type members are copied into new independent object,
             * so changes in one object do not affect the other.
             * e) Deep copy is safer when copying objects that contain mutable refernce-type members,
             * such as a list of students, because changes to one copy not affect the other.
             */
            #endregion

            #region Part01 Q3
            /*a) A static field belongs to the class itself and is share by all objects .
             * An instance field belongs to each individual object, and every object has its own copy.
             * B) A static method belongs to the class, not to a specific object.
             * No, a static method cannot directly access intance members because it does not belong
             * to a specific object.
             * c) A static constructor initializes static members. It is executed automatically once,
             * before the class is used for the first time.
             * d) A static class is a class that contains only static members. 
             * No, you cannot create an object from a static class.
             * 
             */
            #endregion

            #region Part01 Q4
            /*a) an extension is a method that allows adding new functionality to 
             * an existing class without modifying its original source code.
             * b) the (this) keyword must be used in the first paramerter.
             * c) An extension method must be declared inside a static class.
             * b) No, an extension method access private members of the class it extends.
             */
            #endregion

            #region Part01 Q5
            /* a) A partial class is a class that is divided into multiple parts ascross different files.
             * All parts are combined into one class during compilation.
             * b) to organize the code, improve readability, 
             * and allow multiple developers to work on the same class.
             * c) A partial method is a method declared in one part of a partial class and implemented
             * in anther part of the same class. 
             * d) If a partial method has no implementation, its declaration and calls are removed by the compiler
             * (for traditional optional partial methods).
             */
            #endregion

            #region Part02 Q1 Q2 Q3
            //StandardShipment shipment1= new StandardShipment("s101","laptop",2m,50m,"cairo","main street",10);
            ////////Copy 
            //Shipment shipment2=shipment1.CopyShipment();
            //shipment2.Description = "Mobile";
            //Console.WriteLine(shipment1.Description);
            //Console.WriteLine(shipment2.Description);
            //////Shallow copy   
            //Shipment shipment3 = shipment1.ShallowCopy();
            //shipment3.Description = "Tablat";
            //shipment3.Destination.City = "Alex";
            //Console.WriteLine(shipment1.Destination.City);
            //Console.WriteLine(shipment3.Destination.City);
            ////// Deep copy
            //Shipment shipment4 = shipment1.DeepCopy();
            //shipment4.Destination.City = "Al Minya";
            //Console.WriteLine(shipment1.Destination.City);
            //Console.WriteLine(shipment4.Destination.City);

            #endregion

            #region Part02 Q4 Q5 Q6
            //Console.WriteLine(StandardShipment.GetTotalShipmentsCreated());
            //StandardShipment shipment1= new StandardShipment("s101","laptop",2m,50m,"Cairo","main street",10);
            //StandardShipment shipment2= new StandardShipment("s102","Mobile",3m,20m,"Alex","main street",5);
            //StandardShipment shipment3 = new StandardShipment("s103", "Talbet", 2m, 30m, "Al-minya", "main street", 8);
            //Console.WriteLine( StandardShipment.GetTotalShipmentsCreated());
            #endregion

            #region Part02 Q7
            //DeliveryUtilities.PrintSeparator();
            //DeliveryUtilities.PrintSystemTitle();
            #endregion

            #region Part02 Q8
            //StandardShipment shipment1= new StandardShipment("s101","laptop",2m,50m,"cairo","main street",10);
            //InternationalShipment shipment2= new InternationalShipment("s101","laptop",2m,50m,"cairo","main street",10,"Egypt", 20m);
            //ExpressShipment shipment3= new ExpressShipment("s101","laptop",2m,50m,"cairo","main street",10,4m);
            //Console.WriteLine(shipment1.GetSummary());
            //Console.WriteLine(shipment2.GetSummary());
            //Console.WriteLine(shipment3.GetSummary());
            //Console.WriteLine(shipment1.IsDelivered());
            //Console.WriteLine(shipment2.IsDelivered());
            //Console.WriteLine(shipment3.IsDelivered());
            #endregion

            #region Part02 Q9 Q10
            StandardShipment shipment1= new StandardShipment("s101","laptop",2m,50m,"cairo","main street",10);
            shipment1.UpdateTrackingStatus("out of Delivery");
            Console.WriteLine(shipment1.GetTrackingStatus());
            #endregion

            #region In Main
            // I tested every Question
            #endregion


        }
    }
}
