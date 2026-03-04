internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        FoodOrderControler foodOrderControler = new FoodOrderControler();
        foodOrderControler.GetFoodstatus(MyFoodStatus);
        foodOrderControler.GetFoodstatus(MyFoodStatusNew);
    }

    public static string MyFoodStatus(int StatusId) {

        switch (StatusId)
        {
            case 0: 
                Console.WriteLine("Order received");
                break;
            case 1:
                Console.WriteLine("Order Accepted");
                break;              
            case 2:
                Console.WriteLine("Ready For Cooking");
                break;
            case 3:
                Console.WriteLine("Cooked");
                break;
            case 4:
                Console.WriteLine("Packing");
                break;
            case 5:
                Console.WriteLine("Waiting For Pickup");
                break;
            case 6: 
                Console.WriteLine("Dispatched");
                break;

            default:
                break;
        }
        return "Sucsses -MyFoodStatus";

    }

    public static string MyFoodStatusNew(int StatusId)
    {

        switch (StatusId)
        {
            case 0:
                Console.WriteLine("Order received");
                break;
            case 1:
                Console.WriteLine("Order Accepted");
                break;
            case 2:
                Console.WriteLine("Ready For Cooking");
                break;
            case 3:
                Console.WriteLine("Cooked");
                break;
            case 4:
                Console.WriteLine("Packing");
                break;
            case 5:
                Console.WriteLine("Waiting For Pickup");
                break;
            case 6:
                Console.WriteLine("Dispatched");
                break;

            default:
                break;
        }

        return "Sucsses -MyFoodStatusNew";
    }
}

public class FoodOrderControler
{
    public delegate string FoodOrderdelegate(int a);

    public  void  GetFoodstatus(FoodOrderdelegate foodOrderdelegate)
    {
        string text = "";
        for (int i = 0; i < 7; i++)
        {
            Thread.Sleep(2000);
            int status = i;
            text= foodOrderdelegate(status);

           Console.WriteLine(text);
        }

    }

}