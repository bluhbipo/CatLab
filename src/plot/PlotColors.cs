namespace CatLab.catlab.plot;

public class PlotColors
{
    public static PlotColors CONTENT = new PlotColors();
    public static PlotColors BACKGROUND = new PlotColors();
    public static PlotColors DARK = new PlotColors();
    public static PlotColors DARKER = new PlotColors();

    public static implicit operator Color(PlotColors color)
    {
        Color bg = Color.FromArgb(45, 40, 50);
        Color dark = Color.FromArgb(35, 30, 40);
        Color darker = Color.FromArgb(25, 20, 30);
        Color content = Color.FromArgb(55, 50, 60);
        
        if(color.Equals(BACKGROUND)) return bg;
        if(color.Equals(DARK)) return dark;
        if(color.Equals(DARKER)) return darker;
        if(color.Equals(CONTENT)) return content;
        
        return Color.FromArgb(255, 0, 255);
    }

}