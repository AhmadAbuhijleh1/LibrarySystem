namespace LibrarySystem
{
    public class SimpleFineCalculator : IFineCalculator
    {
        public double CalculateFine(int daysLate)
        {
            return daysLate * 2;
        }
    }
}