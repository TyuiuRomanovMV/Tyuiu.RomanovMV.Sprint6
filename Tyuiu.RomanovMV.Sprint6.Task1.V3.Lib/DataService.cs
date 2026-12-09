

using tyuiu.cources.programming.interfaces.Sprint6;


namespace Tyuiu.RomanovMV.Sprint6.Task1.V3.Lib
{
    public class DataService : ISprint6Task1V3
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = stopValue - startValue + 1;
            double[] ValueArray = new double[length];
            double y; int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                y = Math.Round((   5 - 3*x + (1+Math.Sin(x)) / ( 2*x - 0.5 )    ), 2);
                ValueArray[count] = y;
                count++;
            }
            return ValueArray;
        }
    }
}
