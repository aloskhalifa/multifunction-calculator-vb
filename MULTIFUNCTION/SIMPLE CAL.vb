Module SIMPLE_CAL
    Sub SIMPLE_CAL()
        Dim firstno, secondno, reslt As Double
        Dim action As Integer
        Dim op As String
        Do
            Console.WriteLine("SIMPLE CALCULATOR SOFTWARE")
            Console.WriteLine("=============================================")
            Console.WriteLine("INPUT THE FIRST NUMBER")
            If Not Double.TryParse(Console.ReadLine, firstno) Then
                Console.WriteLine("INVALID INPUT! TRY AGAIN")
                If Not Double.TryParse(Console.ReadLine, firstno) Then
                    Console.WriteLine("INVALID INPUT!")
                    Console.ReadLine()
                    End
                End If
            End If
            Console.WriteLine("")
            Console.WriteLine("INPUT OPERATOR (+,-,*,/,%)")
            op = Console.ReadLine()
            If (op = "+") Or (op = "-") Or (op = "*") Or (op = "/") Or (op = "%") Then
                Console.WriteLine("")
                Console.WriteLine("INPUT THE SECOND NUMBER")
                If Not Double.TryParse(Console.ReadLine, secondno) Then
                    Console.WriteLine("INVALID INPUT! TRY AGAIN")
                    If Not Double.TryParse(Console.ReadLine, secondno) Then
                        Console.WriteLine("INVALID INPUT!")
                        Console.ReadLine()
                        End
                    End If
                End If

                Console.WriteLine("")

                Select Case op

                    Case "+"
                        reslt = firstno + secondno
                    Case "-"
                        reslt = firstno - secondno
                    Case "*"
                        reslt = firstno * secondno
                    Case "/"
                        If secondno >= 1 Then
                            reslt = firstno / secondno
                        Else
                            Console.WriteLine("=============================================")
                            Console.WriteLine("ERROR: DIVISION BY ZERO NOT ALLOWED")
                            Console.ReadLine()
                            End
                        End If
                    Case "%"
                        reslt = firstno Mod secondno
                End Select
                Console.WriteLine("=============================================")
                Console.WriteLine("Result = " + reslt.ToString)
            Else
                Console.WriteLine("INVALID OPERATOR!")
                Console.ReadLine()
                End
            End If
            Console.WriteLine("=============================================")
            Console.WriteLine("PRESS 1 TO RESTART")
            Console.WriteLine("PRESS 2 TO EXIT")
            While Not Integer.TryParse(Console.ReadLine, action) Or (action < 1) Or (action > 2)
                Console.WriteLine("PRESS 1 TO RESTART")
                Console.WriteLine("PRESS 2 TO EXIT")
            End While
            Console.Clear()
        Loop Until action = 2
    End Sub
End Module
