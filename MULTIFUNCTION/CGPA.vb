Module CGPA_CAL
    Dim first_gpa, second_gpa, cgpa As Double
    Sub CGPA_CAL()
        Dim operation As Integer
        Console.WriteLine("AFOOTECH CGPA CALCULATOR SOFTWARE")
        Console.WriteLine("====================================================")
        Console.WriteLine("")
        Console.WriteLine("Press 1 To Calculate Your GPA For 1st Semester")
        Console.WriteLine("")
        Console.WriteLine("Press 2 To Calculate Your GPA For 2nd Semester")
        Console.WriteLine("")
        Console.WriteLine("Press 3 To Calculate Your CGPA")
        Console.WriteLine("")
        If Not Integer.TryParse(Console.ReadLine, operation) Or (operation < 1) Or (operation > 3) Then
            Console.WriteLine("Invalid Input, Choose Between 1 to 3")
            If Not Integer.TryParse(Console.ReadLine, operation) Or (operation < 1) Or (operation > 3) Then
                Console.WriteLine("Invalid Input")
                Console.ReadLine()
                End
            End If
        End If

        Console.WriteLine("")

        If (operation = 1) Then
            FirstSemesterPro()
        ElseIf (operation = 2) Then
            SecondSemesterPro()
        Else
            CGPAPro()
        End If
        Console.ReadLine()
        End
    End Sub

    Private Sub FirstSemesterPro()
        Dim sdt101score, mad102score, sda103score, wad104score, nes105score, agd106score, sdt101gp, mad102gp, sda103gp, wad104gp, nes105gp, agd106gp, first_total_gp, first_total_cu As Double
        Console.WriteLine("====================================================")
        Console.WriteLine("")
        Console.WriteLine("1ST SEMESTER")
        Console.WriteLine("")
        Console.WriteLine("====================================================")
        Console.WriteLine("")
        Console.WriteLine("Press Your Score For Software Development Training (SDT101) 4 Unit")
        If Not Double.TryParse(Console.ReadLine, sdt101score) Or (sdt101score < 0) Or (sdt101score > 100) Then
            Console.WriteLine("Score Must Be Between 0 to 100! Try Again")
            If Not Double.TryParse(Console.ReadLine, sdt101score) Or (sdt101score < 0) Or (sdt101score > 100) Then
                Console.WriteLine("Invalid Input")
                Console.ReadLine()
                End
            End If
        End If

        If (sdt101score >= 80) And (sdt101score <= 100) Then
            sdt101gp = 4 * 4.0
        ElseIf (sdt101score >= 70) And (sdt101score <= 79.9) Then
            sdt101gp = 4 * 3.5
        ElseIf (sdt101score >= 60) And (sdt101score <= 69.9) Then
            sdt101gp = 4 * 3.0
        ElseIf (sdt101score >= 50) And (sdt101score <= 59.9) Then
            sdt101gp = 4 * 2.5
        ElseIf (sdt101score >= 40) And (sdt101score <= 49.9) Then
            sdt101gp = 4 * 2.0
        ElseIf (sdt101score >= 0) And (sdt101score <= 39.9) Then
            sdt101gp = 4 * 0
        End If
        Console.WriteLine("")

        Console.WriteLine("Press Your Score For Mobile Application Development (MAD102) 4 Unit")
        If Not Double.TryParse(Console.ReadLine, mad102score) Or (mad102score < 0) Or (mad102score > 100) Then
            Console.WriteLine("Score Must Be Between 0 to 100! Try Again")
            If Not Double.TryParse(Console.ReadLine, mad102score) Or (mad102score < 0) Or (mad102score > 100) Then
                Console.WriteLine("Invalid Input")
                Console.ReadLine()
                End
            End If
        End If

        If (mad102score >= 80) And (mad102score <= 100) Then
            mad102gp = 4 * 4.0
        ElseIf (mad102score >= 70) And (mad102score <= 79.9) Then
            mad102gp = 4 * 3.5
        ElseIf (mad102score >= 60) And (mad102score <= 69.9) Then
            mad102gp = 4 * 3.0
        ElseIf (mad102score >= 50) And (mad102score <= 59.9) Then
            mad102gp = 4 * 2.5
        ElseIf (mad102score >= 40) And (mad102score <= 49.9) Then
            mad102gp = 4 * 2.0
        ElseIf (mad102score >= 0) And (mad102score <= 39.9) Then
            mad102gp = 4 * 0
        End If
        Console.WriteLine("")

        Console.WriteLine("Press Your Score For System & Data Analysis (SDA103) 5 Unit")
        If Not Double.TryParse(Console.ReadLine, sda103score) Or (sda103score < 0) Or (sda103score > 100) Then
            Console.WriteLine("Score Must Be Between 0 to 100! Try Again")
            If Not Double.TryParse(Console.ReadLine, sda103score) Or (sda103score < 0) Or (sda103score > 100) Then
                Console.WriteLine("Invalid Input")
                Console.ReadLine()
                End
            End If
        End If

        If (sda103score >= 80) And (sda103score <= 100) Then
            sda103gp = 5 * 4.0
        ElseIf (sda103score >= 70) And (sda103score <= 79.9) Then
            sda103gp = 5 * 3.5
        ElseIf (sda103score >= 60) And (sda103score <= 69.9) Then
            sda103gp = 5 * 3.0
        ElseIf (sda103score >= 50) And (sda103score <= 59.9) Then
            sda103gp = 5 * 2.5
        ElseIf (sda103score >= 40) And (sda103score <= 49.9) Then
            sda103gp = 5 * 2.0
        ElseIf (sda103score >= 0) And (sda103score <= 39.9) Then
            sda103gp = 5 * 0
        End If
        Console.WriteLine("")

        Console.WriteLine("Press Your Score For Website & Application Development (WAD104) 4 Unit")
        If Not Double.TryParse(Console.ReadLine, wad104score) Or (wad104score < 0) Or (wad104score > 100) Then
            Console.WriteLine("Score Must Be Between 0 to 100! Try Again")
            If Not Double.TryParse(Console.ReadLine, wad104score) Or (wad104score < 0) Or (wad104score > 100) Then
                Console.WriteLine("Invalid Input")
                Console.ReadLine()
                End
            End If
        End If

        If (wad104score >= 80) And (wad104score <= 100) Then
            wad104gp = 4 * 4.0
        ElseIf (wad104score >= 70) And (wad104score <= 79.9) Then
            wad104gp = 4 * 3.5
        ElseIf (wad104score >= 60) And (wad104score <= 69.9) Then
            wad104gp = 4 * 3.0
        ElseIf (wad104score >= 50) And (wad104score <= 59.9) Then
            wad104gp = 4 * 2.5
        ElseIf (wad104score >= 40) And (wad104score <= 49.9) Then
            wad104gp = 4 * 2.0
        ElseIf (wad104score >= 0) And (wad104score <= 39.9) Then
            wad104gp = 4 * 0
        End If
        Console.WriteLine("")

        Console.WriteLine("Press Your Score For Networking & Security (NES105) 4 Unit")
        If Not Double.TryParse(Console.ReadLine, nes105score) Or (nes105score < 0) Or (nes105score > 100) Then
            Console.WriteLine("Score Must Be Between 0 to 100! Try Again")
            If Not Double.TryParse(Console.ReadLine, nes105score) Or (nes105score < 0) Or (nes105score > 100) Then
                Console.WriteLine("Invalid Input")
                Console.ReadLine()
                End
            End If
        End If

        If (nes105score >= 80) And (nes105score <= 100) Then
            nes105gp = 4 * 4.0
        ElseIf (nes105score >= 70) And (nes105score <= 79.9) Then
            nes105gp = 4 * 3.5
        ElseIf (nes105score >= 60) And (nes105score <= 69.9) Then
            nes105gp = 4 * 3.0
        ElseIf (nes105score >= 50) And (nes105score <= 59.9) Then
            nes105gp = 4 * 2.5
        ElseIf (nes105score >= 40) And (nes105score <= 49.9) Then
            nes105gp = 4 * 2.0
        ElseIf (nes105score >= 0) And (nes105score <= 39.9) Then
            nes105gp = 4 * 0
        End If
        Console.WriteLine("")

        Console.WriteLine("Press Your Score For Advanced Graphics Design (AGD106) 4 Unit")
        If Not Double.TryParse(Console.ReadLine, agd106score) Or (agd106score < 0) Or (agd106score > 100) Then
            Console.WriteLine("Score Must Be Between 0 to 100! Try Again")
            If Not Double.TryParse(Console.ReadLine, agd106score) Or (agd106score < 0) Or (agd106score > 100) Then
                Console.WriteLine("Score Must Be Between 0 to 100! Try Again")
                Console.ReadLine()
                End
            End If
        End If

        If (agd106score >= 80) And (agd106score <= 100) Then
            agd106gp = 4 * 4.0
        ElseIf (agd106score >= 70) And (agd106score <= 79.9) Then
            agd106gp = 4 * 3.5
        ElseIf (agd106score >= 60) And (agd106score <= 69.9) Then
            agd106gp = 4 * 3.0
        ElseIf (agd106score >= 50) And (agd106score <= 59.9) Then
            agd106gp = 4 * 2.5
        ElseIf (agd106score >= 40) And (agd106score <= 49.9) Then
            agd106gp = 4 * 2.0
        ElseIf (agd106score >= 0) And (agd106score <= 39.9) Then
            agd106gp = 4 * 0
        End If
        Console.WriteLine("")

        first_total_gp = sdt101gp + mad102gp + sda103gp + wad104gp + nes105gp + agd106gp

        first_total_cu = 4 + 4 + 5 + 4 + 4 + 4

        first_gpa = first_total_gp / first_total_cu

        Console.WriteLine("====================================================")
        Console.WriteLine("Your GPA For 1st Semester = " + first_gpa.ToString("f2"))
    End Sub

    Private Sub SecondSemesterPro()
        Dim dbms201score, uiux202score, ai204score, sqt205score, aa206score, devop207score, dbms201gp, uiux202gp, ai204gp, sqt205gp, aa206gp, devop207gp, second_total_gp, second_total_cu As Double
        Console.WriteLine("====================================================")
        Console.WriteLine("")
        Console.WriteLine("2ND SEMESTER")
        Console.WriteLine("")
        Console.WriteLine("====================================================")
        Console.WriteLine("")
        Console.WriteLine("Press Your Score For Database Management System (DBMS201) 5 Unit")
        If Not Double.TryParse(Console.ReadLine, dbms201score) Or (dbms201score < 0) Or (dbms201score > 100) Then
            Console.WriteLine("Score Must Be Between 0 to 100! Try Again")
            If Not Double.TryParse(Console.ReadLine, dbms201score) Or (dbms201score < 0) Or (dbms201score > 100) Then
                Console.WriteLine("Invalid Input")
                Console.ReadLine()
                End
            End If
        End If

        If (dbms201score >= 80) And (dbms201score <= 100) Then
            dbms201gp = 5 * 4.0
        ElseIf (dbms201score >= 70) And (dbms201score <= 79.9) Then
            dbms201gp = 5 * 3.5
        ElseIf (dbms201score >= 60) And (dbms201score <= 69.9) Then
            dbms201gp = 5 * 3.0
        ElseIf (dbms201score >= 50) And (dbms201score <= 59.9) Then
            dbms201gp = 5 * 2.5
        ElseIf (dbms201score >= 40) And (dbms201score <= 49.9) Then
            dbms201gp = 5 * 2.0
        ElseIf (dbms201score >= 0) And (dbms201score <= 39.9) Then
            dbms201gp = 5 * 0
        End If
        Console.WriteLine("")

        Console.WriteLine("Press Your Score For UI/UX Design (UI/UX202) 3 Unit")
        If Not Double.TryParse(Console.ReadLine, uiux202score) Or (uiux202score < 0) Or (uiux202score > 100) Then
            Console.WriteLine("Score Must Be Between 0 to 100! Try Again")
            If Not Double.TryParse(Console.ReadLine, uiux202score) Or (uiux202score < 0) Or (uiux202score > 100) Then
                Console.WriteLine("Invalid Input")
                Console.ReadLine()
                End
            End If
        End If

        If (uiux202score >= 80) And (uiux202score <= 100) Then
            uiux202gp = 3 * 4.0
        ElseIf (uiux202score >= 70) And (uiux202score <= 79.9) Then
            uiux202gp = 3 * 3.5
        ElseIf (uiux202score >= 60) And (uiux202score <= 69.9) Then
            uiux202gp = 3 * 3.0
        ElseIf (uiux202score >= 50) And (uiux202score <= 59.9) Then
            uiux202gp = 3 * 2.5
        ElseIf (uiux202score >= 40) And (uiux202score <= 49.9) Then
            uiux202gp = 3 * 2.0
        ElseIf (uiux202score >= 0) And (uiux202score <= 39.9) Then
            uiux202gp = 3 * 0
        End If
        Console.WriteLine("")

        Console.WriteLine("Press Your Score For Artificial Inteligence (AI204) 5 Unit")
        If Not Double.TryParse(Console.ReadLine, ai204score) Or (ai204score < 0) Or (ai204score > 100) Then
            Console.WriteLine("Score Must Be Between 0 to 100! Try Again")
            If Not Double.TryParse(Console.ReadLine, ai204score) Or (ai204score < 0) Or (ai204score > 100) Then
                Console.WriteLine("Invalid Input")
                Console.ReadLine()
                End
            End If
        End If

        If (ai204score >= 80) And (ai204score <= 100) Then
            ai204gp = 5 * 4.0
        ElseIf (ai204score >= 70) And (ai204score <= 79.9) Then
            ai204gp = 5 * 3.5
        ElseIf (ai204score >= 60) And (ai204score <= 69.9) Then
            ai204gp = 5 * 3.0
        ElseIf (ai204score >= 50) And (ai204score <= 59.9) Then
            ai204gp = 5 * 2.5
        ElseIf (ai204score >= 40) And (ai204score <= 49.9) Then
            ai204gp = 5 * 2.0
        ElseIf (ai204score >= 0) And (ai204score <= 39.9) Then
            ai204gp = 5 * 0
        End If
        Console.WriteLine("")

        Console.WriteLine("Press Your Score For Software Quality Testing (SQT205) 3 Unit")
        If Not Double.TryParse(Console.ReadLine, sqt205score) Or (sqt205score < 0) Or (sqt205score > 100) Then
            Console.WriteLine("Score Must Be Between 0 to 100! Try Again")
            If Not Double.TryParse(Console.ReadLine, sqt205score) Or (sqt205score < 0) Or (sqt205score > 100) Then
                Console.WriteLine("Invalid Input")
                Console.ReadLine()
                End
            End If
        End If

        If (sqt205score >= 80) And (sqt205score <= 100) Then
            sqt205gp = 3 * 4.0
        ElseIf (sqt205score >= 70) And (sqt205score <= 79.9) Then
            sqt205gp = 3 * 3.5
        ElseIf (sqt205score >= 60) And (sqt205score <= 69.9) Then
            sqt205gp = 3 * 3.0
        ElseIf (sqt205score >= 50) And (sqt205score <= 59.9) Then
            sqt205gp = 3 * 2.5
        ElseIf (sqt205score >= 40) And (sqt205score <= 49.9) Then
            sqt205gp = 3 * 2.0
        ElseIf (sqt205score >= 0) And (sqt205score <= 39.9) Then
            sqt205gp = 3 * 0
        End If
        Console.WriteLine("")

        Console.WriteLine("Press Your Score For Augumented Analysis (AA206) 4 Unit")
        If Not Double.TryParse(Console.ReadLine, aa206score) Or (aa206score < 0) Or (aa206score > 100) Then
            Console.WriteLine("Score Must Be Between 0 to 100! Try Again")
            If Not Double.TryParse(Console.ReadLine, aa206score) Or (aa206score < 0) Or (aa206score > 100) Then
                Console.WriteLine("Invalid Input")
                Console.ReadLine()
                End
            End If
        End If

        If (aa206score >= 80) And (aa206score <= 100) Then
            aa206gp = 4 * 4.0
        ElseIf (aa206score >= 70) And (aa206score <= 79.9) Then
            aa206gp = 4 * 3.5
        ElseIf (aa206score >= 60) And (aa206score <= 69.9) Then
            aa206gp = 4 * 3.0
        ElseIf (aa206score >= 50) And (aa206score <= 59.9) Then
            aa206gp = 4 * 2.5
        ElseIf (aa206score >= 40) And (aa206score <= 49.9) Then
            aa206gp = 4 * 2.0
        ElseIf (aa206score >= 0) And (aa206score <= 39.9) Then
            aa206gp = 4 * 0
        End If
        Console.WriteLine("")

        Console.WriteLine("Press Your Score For Software Development And IT Operation (DEVOP207) 4 Unit")
        If Not Double.TryParse(Console.ReadLine, devop207score) Or (devop207score < 0) Or (devop207score > 100) Then
            Console.WriteLine("Score Must Be Between 0 to 100! Try Again")
            If Not Double.TryParse(Console.ReadLine, devop207score) Or (devop207score < 0) Or (devop207score > 100) Then
                Console.WriteLine("Invalid Input")
                Console.ReadLine()
                End
            End If
        End If

        If (devop207score >= 80) And (aa206score <= 100) Then
            devop207gp = 4 * 4.0
        ElseIf (devop207score >= 70) And (devop207score <= 79.9) Then
            devop207gp = 4 * 3.5
        ElseIf (devop207score >= 60) And (devop207score <= 69.9) Then
            devop207gp = 4 * 3.0
        ElseIf (devop207score >= 50) And (devop207score <= 59.9) Then
            devop207gp = 4 * 2.5
        ElseIf (devop207score >= 40) And (devop207score <= 49.9) Then
            devop207gp = 4 * 2.0
        ElseIf (devop207score >= 0) And (devop207score <= 39.9) Then
            devop207gp = 4 * 0
        End If
        Console.WriteLine("")

        second_total_gp = dbms201gp + uiux202gp + ai204gp + sqt205gp + aa206gp + devop207gp

        second_total_cu = 5 + 3 + 5 + 3 + 4 + 4

        second_gpa = second_total_gp / second_total_cu

        Console.WriteLine("====================================================")
        Console.WriteLine("Your GPA For Second Semester = " + second_gpa.ToString("f2"))
    End Sub

    Private Sub CGPAPro()
        Dim total_gpa As Double
        Console.WriteLine("To Calculate Your CGPA Press, Your 1st & 2nd Semester Scores")
        Console.WriteLine("")
        FirstSemesterPro()
        Console.WriteLine("")
        SecondSemesterPro()
        Console.WriteLine("")
        total_gpa = first_gpa + second_gpa
        cgpa = total_gpa / 2
        Console.WriteLine("====================================================")
        Console.WriteLine("Your CGPA = " + cgpa.ToString("f2"))
        Console.WriteLine("")
        If (cgpa >= 3.5) And (cgpa <= 4.0) Then
            Console.WriteLine("Congratulations! You Got Dinstiction")
        ElseIf (cgpa >= 3.0) And (cgpa <= 3.49) Then
            Console.WriteLine("You Got Upper Credit")
        ElseIf (cgpa >= 2.5) And (cgpa <= 2.99) Then
            Console.WriteLine("You Got Lower Credit")
        ElseIf (cgpa >= 2.0) And (cgpa <= 2.49) Then
            Console.WriteLine("You Pass!")
        ElseIf (cgpa >= 0) And (cgpa <= 1.99) Then
            Console.WriteLine("You Fail!")
        End If
        Console.WriteLine("=============================================")
    End Sub
End Module
