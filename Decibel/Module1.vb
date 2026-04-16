Module Module1
    Dim Decibel As Integer
    Sub Main()
        Console.WriteLine("enter a decibel")
        Decibel = Console.ReadLine
        If Decibel < 40 Then
            Console.WriteLine("this decibel is quieter then a quiet room")
        ElseIf decibel = 40 Then
            Console.WriteLine("this decibel is a quiet room")
        ElseIf Decibel < 70 And Decibel > 40 Then
            Console.WriteLine("this decibel is quieter then a jackhammer")
        ElseIf Decibel = 70 Then
            Console.WriteLine("this decibel is a jackhammer")
        ElseIf Decibel < 106 And Decibel > 70 Then
            Console.WriteLine("this decibel is quieter then a gas lawnmower")
        ElseIf Decibel = 106 Then
            Console.WriteLine("this decibel is a gas lawnmower")
        ElseIf decibel < 130 And Decibel > 106 Then
            Console.WriteLine("this decibel is quieter then a jackhammer")
        ElseIf Decibel = 130 Then
            Console.WriteLine("this deicbel is a jackhammer")
        ElseIf Decibel > 130 And decibel < 150 Then
            Console.WriteLine("this decibel is louder then a jackhammer")
        ElseIf Decibel >= 150 Then
            Console.WriteLine("congras you are now deaf")
        Else
        End If
    End Sub

End Module
