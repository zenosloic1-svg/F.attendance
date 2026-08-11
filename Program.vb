Imports System
Imports System.Windows.Forms

Module Program

    ''' <summary>
    ''' Application entry point.
    ''' </summary>
    <STAThread>
    Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New SplashForm())
    End Sub

End Module
