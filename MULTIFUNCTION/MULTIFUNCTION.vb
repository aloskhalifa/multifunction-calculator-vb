Module MULTIFUNCTION
    Sub Main()
        Dim op, action As Integer
        Console.WriteLine("MULTIFUNCTION SOFTWARE")
        Console.WriteLine("============================================")
        Do
            Console.WriteLine("PRESS 1 FOR SIMPLE CALCULATOR")
            Console.WriteLine("PRESS 2 FOR CGPA CALCULATOR")
            Console.WriteLine("PRESS 3 FOR AGE CALCULATOR")
            Console.WriteLine("PRESS 4 FOR AREA OF CIRCLE CALCULATOR")
            Console.WriteLine("PRESS 5 FOR AREA OF CIRCUMFERENCE CALCULATOR")
            Console.WriteLine("PRESS 6 FOR BOYLE'S CALCULATOR")
            Console.WriteLine("PRESS 7 FOR LOAN APPLICATION")
            While Not Double.TryParse(Console.ReadLine, op) Or (op < 1) Or (op > 7)
                Console.WriteLine("INVALID INPUT! TRY AGAIN")
                Console.WriteLine("============================================")
                Console.WriteLine("PRESS 1 FOR SIMPLE CALCULATOR")
                Console.WriteLine("PRESS 2 FOR CGPA CALCULATOR")
                Console.WriteLine("PRESS 3 FOR AGE CALCULATOR")
                Console.WriteLine("PRESS 4 FOR AREA OF CIRCLE CALCULATOR")
                Console.WriteLine("PRESS 5 FOR AREA OF CIRCUMFERENCE CALCULATOR")
                Console.WriteLine("PRESS 6 FOR BOYLE'S CALCULATOR")
                Console.WriteLine("PRESS 7 FOR LOAN APPLICATION")
            End While
            Console.WriteLine("")
            If op = 1 Then
                SIMPLE_CAL.SIMPLE_CAL()
            ElseIf op = 2 Then
                CGPA_CAL.CGPA_CAL()
            ElseIf op = 3 Then
                AGE_CAL.AGE_CAL()
            ElseIf op = 4 Then
                AREA_CAL.AREA_CAL()
            ElseIf op = 5 Then
                CIRCUMFERENCE.CIRCUMFERENCE()
            ElseIf op = 6 Then
                BOYLESLAW.BOYLESLAW()
            ElseIf op = 7 Then
                LOANAPP.LOANAPP()
            End If
            Console.WriteLine("")
            Console.WriteLine("PRESS 1 TO RESTART")
            Console.WriteLine("PRESS 2 TO EXIT")
            While Not Integer.TryParse(Console.ReadLine, action) Or (action < 1) Or (action > 2)
                Console.WriteLine("PRESS 1 TO RESTART")
                Console.WriteLine("PRESS 2 TO EXIT")
            End While
        Loop Until action = 2
    End Sub
End Module
