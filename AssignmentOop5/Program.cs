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
        }
    }
}
