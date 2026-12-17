namespace demo_assignment_1_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            // a) Identify at least three problems with this design from an encapsulation perspective.

            // 1. data is public and can be accessed directly from outside the struct.
            // 2. there are no methods to access or modify the data
            // 3. there is no validation for the data

            // b) How can private fields and public properties improve this design?
            // 1. separate data defenition 
            // 2. therre is a validation for the data
            // 3. any changes happens inside the class and not outside the class
            #endregion

            #region question 2
            //1. Create a DeliveryAddress struct with:
             DeliveryAddress address = new DeliveryAddress("cairo", "5th ahly", 123);
             DeliveryAddress copy = address;
            copy.city = "alex";
            copy.street = "6th october";
            Console.WriteLine(address.GetFullAddress());
            Console.WriteLine(copy.GetFullAddress());
            #endregion
        }
    }
}
