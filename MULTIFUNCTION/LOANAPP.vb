Module LOANAPP
    Sub LOANAPP()
        Dim duration As Integer
        Dim interest, loan, repayment, monthlyrepayment, totalrepayment, totalpayment, months, loandiff, action As Double
        Console.WriteLine("                                 LOAN APPLICATION SOFTWARE                       ")
        Console.WriteLine("======================================================================================================")
        Do
            Console.WriteLine("INPUT LOAN AMOUNT")
            While Not Double.TryParse(Console.ReadLine, loan) Or (loan < 1000)
                Console.WriteLine("INVALID INPUT! TRY AGAIN")
            End While
            Console.WriteLine("")
            Console.WriteLine("INPUT LOAN DURATION [IN MONTHS]")
            While Not Integer.TryParse(Console.ReadLine, duration) Or (duration < 1)
                Console.WriteLine("INVALID INPUT! TRY AGAIN")
            End While
            Console.WriteLine("")
            repayment = loan / duration
            Console.WriteLine("======================================================================================================")
            Console.WriteLine("MONTH    " + "   PRINCIPAL    " + "      REPAYMENT    " + "      INTEREST    " + "   MOTHLY REPAYMENT    ")
            Console.WriteLine("======================================================================================================")
            For months = 1 To duration
                interest = 0.015 * loan
                monthlyrepayment = repayment + interest
                totalrepayment += monthlyrepayment
                loandiff += interest
                Console.WriteLine("")
                Console.WriteLine("  " + months.ToString + "         " + "#" + loan.ToString("N") + "        " + "#" + repayment.ToString("N") + "        " + "#" + interest.ToString("N") + "        " + "#" + monthlyrepayment.ToString("N"))
                loan -= repayment
            Next
            totalpayment = repayment * duration
            Console.WriteLine("======================================================================================================")
            Console.WriteLine("TOTAL REPAYMENT = " + "#" + totalpayment.ToString("N"))
            Console.WriteLine("")
            Console.WriteLine("TOTAL INTEREST = " + "#" + loandiff.ToString("N"))
            Console.WriteLine("")
            Console.WriteLine("TOTAL MONTHLY REPAYMENT = " + "#" + totalrepayment.ToString("N"))
            Console.WriteLine("======================================================================================================")
            Console.WriteLine("")
            Console.WriteLine("PRESS 1 TO RESTART")
            Console.WriteLine("PRESS 2 TO EXIT")
            While Not Integer.TryParse(Console.ReadLine, action) Or (action < 1) Or (action > 2)
                Console.WriteLine("INVALID INPUT! TRY AGAIN")
                Console.WriteLine("PRESS 1 TO RESTART")
                Console.WriteLine("PRESS 2 TO EXIT")
            End While
        Loop Until action = 2
    End Sub

End Module
