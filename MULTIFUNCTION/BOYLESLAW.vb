Module BOYLESLAW
    Dim p1, v1, p2, v2, a, result As Double
    Dim operation As Integer

    Public Sub BOYLESLAW()
        Console.WriteLine("THIS SOFTWARE SOLVE BOYLE'S LAW")
        Console.WriteLine("=====================================================")
        Console.WriteLine("")

        Console.WriteLine("Press 1 to Find Initial Pressure (P1)")
        Console.WriteLine("Press 2 to Find Initial Volume (V1)")
        Console.WriteLine("Press 3 to Find Final Pressure (P2)")
        Console.WriteLine("Press 4 to Find Final Volume (V2)")
        Console.WriteLine("=====================================================")
        Console.WriteLine("")

        If Not Integer.TryParse(Console.ReadLine, operation) Or (operation > 4) Or (operation = 0) Then
            Console.WriteLine("")
            Console.WriteLine("INVALID INPUT! Try Again")
            Console.WriteLine("Press 1 to Find Initial Pressure (P1)")
            Console.WriteLine("Press 2 to Find Initial Volume (V1)")
            Console.WriteLine("Press 3 to Find Final Pressure (P2)")
            Console.WriteLine("Press 4 to Find Final Volume (V2)")
            Console.WriteLine("===================================================")
            operation = Console.ReadLine
        End If

        If (operation = 1) Then
            findP1Pro()
        ElseIf (operation = 2) Then
            findV1Pro()
        ElseIf (operation = 3) Then
            findP2Pro()
        Else
            findV2Pro()
        End If
        Console.WriteLine("==================================================")
    End Sub



    Private Sub findP1Pro()
        Console.WriteLine("To Find Initial Pressure (P1)")
        Console.WriteLine("===================================================")
        Console.WriteLine("")

        Console.WriteLine("Enter Initial Volume (V1)")
        If Not Double.TryParse(Console.ReadLine, v1) Or (v1 = 0) Then
            Console.WriteLine("Invalid value! You have one(1) more chance")
            Console.WriteLine("Enter Initial Volume (V1)")
            v1 = Console.ReadLine
        End If

        Console.WriteLine("")
        Console.WriteLine("Enter Final Pressure (P2)")
        If Not Double.TryParse(Console.ReadLine, p2) Or (p2 = 0) Then
            Console.WriteLine("Invalid Value! You have one(1) more chance")
            Console.WriteLine("Enter Final Pressure (P2)")
            p2 = Console.ReadLine
        End If

        Console.WriteLine("")
        Console.WriteLine("Enter Final Volume (V2)")
        If Not Double.TryParse(Console.ReadLine, v2) Or (v2 = 0) Then
            Console.WriteLine("Invalid Value! You have one(1) more chance")
            Console.WriteLine("Enter Final Volume (V2)")
            v2 = Console.ReadLine
        End If

        Console.WriteLine("")

        a = p2 * v2
        p1 = a / v1
        result = Math.Round(p1, 3)

        Console.WriteLine("Initial Pressure (P1) = " + result.ToString + " mmHg")
    End Sub

    Private Sub findV1Pro()
        Console.WriteLine("To Find Initial Volume (V1)")
        Console.WriteLine("=====================================================")
        Console.WriteLine("")

        Console.WriteLine("Enter Initial Pressure (P1)")
        If Not Double.TryParse(Console.ReadLine, p1) Or (p1 = 0) Then
            Console.WriteLine("Invalid Value! You have one(1) more chance")
            Console.WriteLine("Enter Initial Pressure (P1)")
            p1 = Console.ReadLine
        End If

        Console.WriteLine("Enter Final Pressure (P2)")
        If Not Double.TryParse(Console.ReadLine, p2) Or (p2 = 0) Then
            Console.WriteLine("Invalid Value! You have one(1) more chance")
            Console.WriteLine("Enter Final Pressure (P2)")
            p2 = Console.ReadLine
        End If

        Console.WriteLine("")
        Console.WriteLine("Enter Final Volume (V2)")
        If Not Double.TryParse(Console.ReadLine, v2) Or (v2 = 0) Then
            Console.WriteLine("Invalid Value! You have one(1) more chance")
            Console.WriteLine("Enter Final Volume (V2)")
            v2 = Console.ReadLine
        End If

        Console.WriteLine("")

        a = p2 * v2
        v1 = a / p1
        result = Math.Round(v1, 3)

        Console.WriteLine("Initial Volume (V1) = " + v1.ToString + " Litres")
    End Sub

    Private Sub findP2Pro()
        Console.WriteLine("To Find Final Pressure (P2)")
        Console.WriteLine("=====================================================")
        Console.WriteLine("")

        Console.WriteLine("Enter Final Volume (V2)")

        If Not Double.TryParse(Console.ReadLine, v2) Or (v2 = 0) Then
            Console.WriteLine("Invalid Value! You have one(1) more chance")
            Console.WriteLine("Enter Final Volume (V2)")
            v2 = Console.ReadLine
        End If
        Console.WriteLine("")

        Console.WriteLine("Enter Initial Pressure (P1)")
        If Not Double.TryParse(Console.ReadLine, p1) Or (p1 = 0) Then
            Console.WriteLine("Invalid Value! You have one(1) more chance")
            Console.WriteLine("Enter Initial Pressure (P1)")
            p1 = Console.ReadLine
        End If
        Console.WriteLine("")

        Console.WriteLine("Enter Initial Volume (V1)")
        If Not Double.TryParse(Console.ReadLine, v1) Or (v1 = 0) Then
            Console.WriteLine("Invalid Value! You have one(1) more chance")
            Console.WriteLine("Enter Initial Volume (V1)")
            v1 = Console.ReadLine
        End If
        Console.WriteLine("")

        a = p1 * v1

        p2 = a / v2

        result = Math.Round(p2, 3)

        Console.WriteLine("Final Pressure (P2) = " + result.ToString + " mmHg")
    End Sub

    Private Sub findV2Pro()
        Console.WriteLine("To Find Final Volume (V2)")
        Console.WriteLine("=====================================================")
        Console.WriteLine("")

        Console.WriteLine("Enter Final Pressure (P2)")
        If Not Double.TryParse(Console.ReadLine, p2) Or (p2 = 0) Then
            Console.WriteLine("Invalid Value! You have one(1) more chance")
            Console.WriteLine("Enter Final Pressure (P2)")
            p2 = Console.ReadLine
        End If
        Console.WriteLine("")

        Console.WriteLine("Enter Initial Pressure (P1)")
        If Not Double.TryParse(Console.ReadLine, p1) Or (p1 = 0) Then
            Console.WriteLine("Invalid Value! You have one(1) more chance")
            Console.WriteLine("Enter Initial Pressure (P1)")
            p1 = Console.ReadLine
        End If
        Console.WriteLine("")

        Console.WriteLine("Enter Initial Volume (V1)")
        If Not Double.TryParse(Console.ReadLine, v1) Or (v1 = 0) Then
            Console.WriteLine("Invalid Value! You have one(1) more chance")
            Console.WriteLine("Enter Initial Volume (V1)")
            v1 = Console.ReadLine
        End If
        Console.WriteLine("")

        a = p1 * v1

        v2 = a / p2

        result = Math.Round(v2, 3)

        Console.WriteLine("Final Volume (V2) = " + result.ToString + " Litres")
    End Sub
End Module
