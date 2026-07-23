Module CIRCUMFERENCE

    Sub CIRCUMFERENCE()
        Dim radius, circumference As Double

        Console.WriteLine("THIS SOFTWARE CALCULATES CIRCUMFERENCE OF A CIRCLE")
        Console.WriteLine("==================================================")

        Console.WriteLine("Enter The Radius")
        radius = Console.ReadLine

        circumference = 2 * 3.14 * radius

        Console.WriteLine("")

        Console.WriteLine("Circumference =" + " " + circumference.ToString + "cm")
        Console.WriteLine("==================================================")
    End Sub
End Module
