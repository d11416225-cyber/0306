namespace _0306
{
    internal class Program
    {
        static void Main(string[] args)
        {
           try
            {
                int x ;
                int y ;
                int z ;
                int index;

                string input;

                Console.WriteLine("請輸入第一個字");
                input = Console.ReadLine();
                x = Convert.ToInt32(input);

                Console.WriteLine("請輸入第二個字");
                input = Console.ReadLine();
                y = Convert.ToInt32(input);

                z = x / y;

                Console.WriteLine("請輸入第三個字");
                input = Console.ReadLine();
                index = Convert.ToInt32(input);


                string[] names =new string[5];
                string id = names [index];
            }
            catch (DivideByZeroException Ex)
            {
                Console.WriteLine("錯誤訊息");
                Console.WriteLine(Ex.ToString());
            }
            catch (IndexOutOfRangeException Ex)
            {
                Console.WriteLine("錯誤訊息2");
                Console.WriteLine(Ex.ToString());
            }
            finally
            {
                Console.WriteLine("終於下課");
            }

            Console.ReadLine();

            
        }
    }
}
