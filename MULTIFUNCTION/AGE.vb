Module AGE_CAL
    Dim currentday, currentmonth, currentyear, birthday, birthmonth, birthyear, daysinmonth, daydiff, monthdiff, yeardiff As Integer
    Sub AGE_CAL()
        Dim todaydate As Date
        todaydate = Date.Now
        currentyear = Date.Now.Year
        currentmonth = Date.Now.Month
        currentday = Date.Now.Day()
        Console.WriteLine("AGE CALCULAT0R")
        Console.WriteLine("==================================================")
        Console.WriteLine("TODAY'S DATE:" + todaydate.ToString)
        Console.WriteLine("==================================================")
        Console.WriteLine("INPUT YOUR BIRTH YEAR")
        If Not Integer.TryParse(Console.ReadLine, birthyear) Or (birthyear > currentyear) Or (birthyear < 1000) Then
            Console.WriteLine("INVALID YEAR INPUT! TRY AGAIN")
            If Not Integer.TryParse(Console.ReadLine, birthyear) Or (birthyear > currentyear) Or (birthyear < 1000) Then
                Console.WriteLine("INVALID INPUT")
                Console.ReadLine()
                End
            End If
        End If
        Console.WriteLine("")

        Console.WriteLine("INPUT YOUR BIRTH MONTH")
        If Not Integer.TryParse(Console.ReadLine, birthmonth) Or (birthmonth > 12) Or (birthmonth < 1) Then
            Console.WriteLine("INVALID MONTH INPUT! TRY AGAIN")
            If Not Integer.TryParse(Console.ReadLine, birthmonth) Or (birthmonth > 12) Or (birthmonth < 1) Then
                Console.WriteLine("INVALID INPUT")
                Console.ReadLine()
                End
            End If
        End If
        Console.WriteLine("")

        daysinmonth = DateTime.DaysInMonth(birthyear, birthmonth)

        Console.WriteLine("INPUT YOUR BIRTH DAY")
        If Not Integer.TryParse(Console.ReadLine, birthday) Or (birthday > daysinmonth) Or (birthday < 1) Then
            Console.WriteLine("INVALID DAY OF MONTH INPUT! TRY AGAIN")
            If Not Integer.TryParse(Console.ReadLine, birthday) Or (birthday > daysinmonth) Or (birthday < 1) Then
                Console.WriteLine("INVALID INPUT")
                Console.ReadLine()
                End
            End If
        End If

        AGECONDITIONPRO()

        Console.WriteLine("==================================================")
        Console.WriteLine("YOU ARE " + yeardiff.ToString + " YEARS, " + monthdiff.ToString + " MONTHS & " + daydiff.ToString + " DAYS OLD")
        Console.WriteLine("==================================================")
    End Sub
    Private Sub AGECONDITIONPRO()
        If birthyear <= currentyear And birthmonth <= currentmonth And birthday <= currentday Then

            yeardiff = currentyear - birthyear
            monthdiff = currentmonth - birthmonth
            daydiff = currentday - birthday

        ElseIf birthyear < currentyear And birthmonth < currentmonth And birthday > currentday Then

            yeardiff = currentyear - birthyear
            monthdiff = (currentmonth - birthmonth) - 1
            daydiff = (currentday - birthday) + daysinmonth

        ElseIf birthyear < currentyear And birthmonth = currentmonth And birthday > currentday Then

            yeardiff = (currentyear - birthyear) - 1
            monthdiff = ((currentmonth - birthmonth) + 12) - 1
            daydiff = (currentday - birthday) + daysinmonth

        ElseIf birthyear < currentyear And birthmonth > currentmonth And birthday < currentday Then

            yeardiff = (currentyear - birthyear) - 1
            monthdiff = ((currentmonth - birthmonth) + 12)
            daydiff = currentday - birthday

        ElseIf birthyear < currentyear And birthmonth > currentmonth And birthday = currentday Then

            yeardiff = (currentyear - birthyear) - 1
            monthdiff = ((currentmonth - birthmonth) + 12)
            daydiff = currentday - birthday

        ElseIf birthyear < currentyear And birthmonth > currentmonth And birthday > currentday Then

            yeardiff = (currentyear - birthyear) - 1
            monthdiff = ((currentmonth - birthmonth) + 12) - 1
            daydiff = (currentday - birthday) + daysinmonth

        ElseIf birthyear = currentyear And birthmonth < currentmonth And birthday > currentday Then

            yeardiff = currentyear - birthyear
            monthdiff = (currentmonth - birthmonth) - 1
            daydiff = (currentday - birthday) + daysinmonth

        ElseIf birthyear = currentyear And birthmonth = currentmonth And birthday > currentday Then

            Console.WriteLine("==================================================")
            Console.WriteLine("YOUR BIRTHDAY CANNOT BE GREATER THAN CURRENT DATE!")
            Console.ReadLine()
            End

        ElseIf birthyear = currentyear And birthmonth > currentmonth And birthday < currentday Then

            Console.WriteLine("==================================================")
            Console.WriteLine("YOUR BIRTHDAY CANNOT BE GREATER THAN CURRENT DATE!")
            Console.ReadLine()
            End

        ElseIf birthyear = currentyear And birthmonth > currentmonth And birthday >= currentday Then

            Console.WriteLine("==================================================")
            Console.WriteLine("YOUR BIRTHDAY CANNOT BE GREATER THAN CURRENT DATE!")
            Console.ReadLine()
            End
        End If
    End Sub
End Module