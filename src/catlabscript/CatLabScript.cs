namespace CatLab.catlab.catlabscript;

public class CatLabScript
{
    public static void run(string directory)
    {
        try
        {
            string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "workspace/" + directory);
            String text = File.ReadAllText(file);
            Preprocessor.run(text);
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e.Message);
        }
        
    }
}