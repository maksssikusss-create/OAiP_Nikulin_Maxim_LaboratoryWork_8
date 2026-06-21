namespace OAiP_Nikulin_Maxim_LaboratoryWork_9.Models
{
    public interface IStrategy
    {
        int[] Algorithm(int[] mas, bool descending = true, bool visualize = false, System.Windows.Controls.TextBox output = null);
        string GetName();
        int Comparisons { get; }
        int Permutations { get; }
        string ExecutionTime { get; }
    }
}
