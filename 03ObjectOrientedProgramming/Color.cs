public class Color
{
    public int red,
        green,
        blue,
        alpha;

    public Color(int red, int green, int blue, int alpha)
    {
        this.red = red;
        this.green = green;
        this.blue = blue;
        this.alpha = alpha;
    }

    public Color(int red, int green, int blue)
        : this(red, green, blue, 255) { }

    public int GetRed() => red;

    public int GetGreen() => green;

    public int GetBlue() => blue;

    public int GetAlpha() => alpha;

    public void SetRed(int red) => this.red = red;

    public void SetGreen(int green) => this.green = green;

    public void SetBlue(int blue) => this.blue = blue;

    public void SetAlpha(int alpha) => this.alpha = alpha;

    public int GetGrayscale()
    {
        return (red + green + blue) / 3;
    }
}
