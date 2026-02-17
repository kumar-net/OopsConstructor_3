namespace OopsConstructor_3
{
    internal class Program
    {
        static void Main(string[] args)
        {//here first we need to create an object first
            Employee obj = new Employee();
            obj.displayempinfo();//here system will generate its own constructor by default values and for every  object it will generate like this only before userdefined
            Console.ReadLine();
        }
    }
}
