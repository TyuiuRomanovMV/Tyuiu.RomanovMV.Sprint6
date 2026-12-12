using tyuiu.cources.programming.interfaces.Sprint6;



using tyuiu.cources.programming.interfaces.Sprint6;


namespace Tyuiu.RomanovMV.Sprint6.Task2.V18.Lib
{
    public class DataService : ISprint6Task2V18
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = stopValue - startValue + 1;
            double[] valueArray = new double[length];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 4 * x - 0.5;
                double y;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = (3 * Math.Cos(x)) / denominator + Math.Sin(x) - 5 * x - 2;
                }

                valueArray[count] = Math.Round(y, 2);
                count++;
            }

            return valueArray;
        }
    }
}
