

using tyuiu.cources.programming.interfaces.Sprint6;


namespace Tyuiu.RomanovMV.Sprint6.Task4.V12.Lib
{
    public class DataService : ISprint6Task4V12
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int length = stopValue - startValue + 1;
            double[] valueArray = new double[length];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 3 * x + 0.5;
                double y;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Sin(x) + 2 / denominator - 2 * Math.Cos(x) * 2 * x;
                }

                valueArray[count] = Math.Round(y, 2);
                count++;
            }

            return valueArray;
        }
    }
}
