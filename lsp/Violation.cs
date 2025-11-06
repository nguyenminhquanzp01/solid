public class RectangleViolation
{
  public virtual int Width { get; set; }
  public virtual int Height { get; set; }
  public int GetArea() => Width * Height;
}
public class SquareViolation : RectangleViolation
{
  public override int Width
  {
    set
    {
      base.Width = value;
      base.Height = value; // ép hai cạnh bằng nhau
    }
  }
  public override int Height
  {
    set
    {
      base.Width = value;
      base.Height = value;
    }
  }
}