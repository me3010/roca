//  violate LSP


class Rectangle
{
    public virtual int Width { get; set; }
    public virtual int Height { get; set; }

    public int GetArea() => Width * Height;
}

class Square : Rectangle
{
    public override int Width
    {
        set { base.Width = base.Height = value; }
    }

    public override int Height
    {
        set { base.Width = base.Height = value; }
    }
}


// //////////////////////////////////////////////////////////////////////////////////////
// corrected code LSP
class Rectangle
{
    public int Width { get; set; }
    public int Height { get; set; }

    public int GetArea() => Width * Height;
}

class Square
{
    public int Side { get; set; }

    public int GetArea() => Side * Side;
}
