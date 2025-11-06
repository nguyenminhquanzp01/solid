static void PrintArea(RectangleViolation r)
{
    r.Width = 5;
    r.Height = 10;
    Console.WriteLine(r.GetArea()); //  50 expected
}

PrintArea(new RectangleViolation()); //in ra 50
PrintArea(new SquareViolation());    //in ra 100 hành vi sai