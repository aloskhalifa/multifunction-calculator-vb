Module AREA_CAL
    Sub AREA_CAL()
        Dim radius, radius_squared, area As Double

        Console.WriteLine("THIS SOFTWARE CALCULATES AREA OF A CIRCLE")
        Console.WriteLine("=========================================")

        Console.WriteLine("Enter The Radius")
        radius = Console.ReadLine
        radius_squared = radius * radius
        area = 3.14 * radius_squared

        Console.WriteLine("")

        Console.WriteLine("Area =" + " " + area.ToString + "cm")
        Console.WriteLine("=========================================")
    End Sub
End Module
