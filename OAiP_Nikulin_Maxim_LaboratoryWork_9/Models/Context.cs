using System.Windows.Controls;

namespace OAiP_Nikulin_Maxim_LaboratoryWork_9.Models
{
    public class Context
    {
        public IStrategy CurrentStrategy { get; set; }
        public static int[] Array { get; set; }

        public Context(IStrategy strategy)
        {
            CurrentStrategy = strategy;
        }

        public Context() { }

        public int[] ExecuteAlgorithm(bool descending = true, bool visualize = false, TextBox output = null)
        {
            if (CurrentStrategy == null || Array == null)
                return null;

            return CurrentStrategy.Algorithm(Array, descending, visualize, output);
        }
    }
}
