Imports System
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

''' <summary>
''' Recreates the "FaceTrack - Attendance OS" biometric loading screen.
''' Everything is drawn with GDI+ so no external image assets are required.
''' </summary>
Public Class SplashForm
    Inherits Form

    ' ---- Palette -----------------------------------------------------
    Private ReadOnly ColorBackTop As Color = Color.FromArgb(255, 8, 13, 18)
    Private ReadOnly ColorBackBottom As Color = Color.FromArgb(255, 10, 18, 20)
    Private ReadOnly ColorGridLine As Color = Color.FromArgb(18, 90, 160, 160)
    Private ReadOnly ColorTeal As Color = Color.FromArgb(255, 45, 212, 191)      ' icon glyph / accent
    Private ReadOnly ColorTealGlow As Color = Color.FromArgb(60, 20, 90, 85)     ' soft outer glow
    Private ReadOnly ColorIconTile As Color = Color.FromArgb(255, 15, 46, 44)    ' rounded square behind glyph
    Private ReadOnly ColorIconTileBorder As Color = Color.FromArgb(255, 40, 90, 85)
    Private ReadOnly ColorTitle As Color = Color.FromArgb(255, 240, 245, 245)
    Private ReadOnly ColorSubtitle As Color = Color.FromArgb(255, 130, 150, 150)
    Private ReadOnly ColorTrack As Color = Color.FromArgb(255, 45, 55, 58)
    Private ReadOnly ColorProgress As Color = Color.FromArgb(255, 150, 165, 165)
    Private ReadOnly ColorStatus As Color = Color.FromArgb(255, 120, 135, 135)
    Private ReadOnly ColorVersion As Color = Color.FromArgb(255, 75, 90, 92)

    ' ---- State ---------------------------------------------------------
    Private progressPercent As Integer = 0
    Private WithEvents progressTimer As New Timer()
    Private ReadOnly statusMessages As String() = {
        "Loading biometric engine...",
        "Calibrating face sensors...",
        "Syncing attendance records...",
        "Preparing dashboard..."
    }
    Private statusIndex As Integer = 0

    Public Sub New()
        Me.Text = "FaceTrack - Attendance OS"
        Me.ClientSize = New Size(1280, 800)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.None
        Me.BackColor = Color.Black
        Me.DoubleBuffered = True
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint Or
                     ControlStyles.UserPaint Or
                     ControlStyles.ResizeRedraw Or
                     ControlStyles.OptimizedDoubleBuffer, True)

        ' Allow Esc to close since the form has no title bar.
        Me.KeyPreview = True
        AddHandler Me.KeyDown, AddressOf SplashForm_KeyDown

        progressTimer.Interval = 60
        AddHandler progressTimer.Tick, AddressOf ProgressTimer_Tick
        progressTimer.Start()
    End Sub

    Private Sub SplashForm_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Escape Then
            Application.Exit()
        End If
    End Sub

    Private Sub ProgressTimer_Tick(sender As Object, e As EventArgs)
        progressPercent = progressPercent + 1
        If progressPercent > 100 Then
            progressPercent = 100
            progressTimer.Stop()
        End If

        ' Advance the status caption a few times while loading.
        Dim total As Integer = 100
        Dim msgCount As Integer = statusMessages.Length
        Dim seg As Integer
        If msgCount > 0 Then
            seg = CInt(total / msgCount)
        Else
            seg = total
        End If

        Dim ratio As Integer
        If seg > 0 Then
            ratio = CInt(progressPercent / seg)
        Else
            ratio = 0
        End If

        Dim newIndex As Integer = Math.Min(msgCount - 1, ratio)
        If newIndex <> statusIndex Then
            statusIndex = newIndex
        End If

        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        Dim w As Integer = Me.ClientSize.Width
        Dim h As Integer = Me.ClientSize.Height

        DrawBackground(g, w, h)
        DrawGrid(g, w, h)
        DrawGlowBlobs(g, w, h)
        DrawIcon(g, w, h)
        DrawTextBlock(g, w, h)
        DrawProgressArea(g, w, h)
        DrawVersion(g, w, h)
    End Sub

    ' ---- Background ------------------------------------------------------
    Private Sub DrawBackground(g As Graphics, w As Integer, h As Integer)
        Using brush As New LinearGradientBrush(New Rectangle(0, 0, w, h), ColorBackTop, ColorBackBottom, LinearGradientMode.Vertical)
            g.FillRectangle(brush, 0, 0, w, h)
        End Using
    End Sub

    Private Sub DrawGrid(g As Graphics, w As Integer, h As Integer)
        Using pen As New Pen(ColorGridLine, 1)
            Const spacing As Integer = 40
            Dim x As Integer = 0
            While x <= w
                g.DrawLine(pen, x, 0, x, h)
                x += spacing
            End While
            Dim y As Integer = 0
            While y <= h
                g.DrawLine(pen, 0, y, w, y)
                y += spacing
            End While
        End Using
    End Sub

    Private Sub DrawGlowBlobs(g As Graphics, w As Integer, h As Integer)
        ' Subtle soft teal blobs in the corners, similar to the reference art.
        DrawSoftBlob(g, New Point(CInt(w * 0.08), CInt(h * 0.15)), 260)
        DrawSoftBlob(g, New Point(CInt(w * 0.92), CInt(h * 0.85)), 300)
        DrawSoftBlob(g, New Point(CInt(w * 0.85), CInt(h * 0.12)), 200)
    End Sub

    Private Sub DrawSoftBlob(g As Graphics, center As Point, radius As Integer)
        Using path As New GraphicsPath()
            path.AddEllipse(center.X - radius, center.Y - radius, radius * 2, radius * 2)
            Using pgb As New PathGradientBrush(path)
                pgb.CenterColor = Color.FromArgb(14, 45, 130, 120)
                pgb.SurroundColors = New Color() {Color.FromArgb(0, 45, 130, 120)}
                g.FillPath(pgb, path)
            End Using
        End Using
    End Sub

    ' ---- Center icon -------------------------------------------------------
    Private Sub DrawIcon(g As Graphics, w As Integer, h As Integer)
        Dim centerX As Integer = w \ 2
        Dim centerY As Integer = CInt(h * 0.385)
        Dim glowRadius As Integer = 115
        Dim tileSize As Integer = 100

        ' Outer soft glow circle
        Using path As New GraphicsPath()
            path.AddEllipse(centerX - glowRadius, centerY - glowRadius, glowRadius * 2, glowRadius * 2)
            Using pgb As New PathGradientBrush(path)
                pgb.CenterColor = Color.FromArgb(90, 20, 95, 90)
                pgb.SurroundColors = New Color() {Color.FromArgb(0, 20, 95, 90)}
                g.FillPath(pgb, path)
            End Using
        End Using

        ' Rounded square tile
        Dim tileRect As New Rectangle(centerX - tileSize \ 2, centerY - tileSize \ 2, tileSize, tileSize)
        Using tilePath As GraphicsPath = RoundedRect(tileRect, 26)
            Using fillBrush As New SolidBrush(ColorIconTile)
                g.FillPath(fillBrush, tilePath)
            End Using
            Using borderPen As New Pen(ColorIconTileBorder, 1.5F)
                g.DrawPath(borderPen, tilePath)
            End Using
        End Using

        ' Face-scan glyph: four corner brackets + simple smiling face
        DrawFaceScanGlyph(g, centerX, centerY, 34)
    End Sub

    Private Sub DrawFaceScanGlyph(g As Graphics, cx As Integer, cy As Integer, half As Integer)
        Using pen As New Pen(ColorTeal, 2.4F)
            pen.StartCap = LineCap.Round
            pen.EndCap = LineCap.Round

            Dim armLen As Integer = 12
            Dim r As Integer = half

            ' Top-left corner
            g.DrawLine(pen, cx - r, cy - r + armLen, cx - r, cy - r)
            g.DrawLine(pen, cx - r, cy - r, cx - r + armLen, cy - r)

            ' Top-right corner
            g.DrawLine(pen, cx + r - armLen, cy - r, cx + r, cy - r)
            g.DrawLine(pen, cx + r, cy - r, cx + r, cy - r + armLen)

            ' Bottom-left corner
            g.DrawLine(pen, cx - r, cy + r - armLen, cx - r, cy + r)
            g.DrawLine(pen, cx - r, cy + r, cx - r + armLen, cy + r)

            ' Bottom-right corner
            g.DrawLine(pen, cx + r - armLen, cy + r, cx + r, cy + r)
            g.DrawLine(pen, cx + r, cy + r, cx + r, cy + r - armLen)

            ' Eyes
            Dim eyeOffsetX As Integer = 10
            Dim eyeOffsetY As Integer = 5
            g.DrawLine(pen, cx - eyeOffsetX - 2, cy - eyeOffsetY, cx - eyeOffsetX + 2, cy - eyeOffsetY)
            g.DrawLine(pen, cx + eyeOffsetX - 2, cy - eyeOffsetY, cx + eyeOffsetX + 2, cy - eyeOffsetY)

            ' Smile arc
            Dim smileRect As New Rectangle(cx - 11, cy - 2, 22, 16)
            g.DrawArc(pen, smileRect, 20, 140)
        End Using
    End Sub

    ' ---- Title / subtitle -----------------------------------------------
    Private Sub DrawTextBlock(g As Graphics, w As Integer, h As Integer)
        Dim titleFont As New Font("Segoe UI", 26, FontStyle.Bold, GraphicsUnit.Pixel)
        Dim subtitleFont As New Font("Segoe UI", 12, FontStyle.Regular, GraphicsUnit.Pixel)

        Dim titleText As String = "FaceTrack"
        Dim titleSize As SizeF = g.MeasureString(titleText, titleFont)
        Dim titleY As Single = h * 0.475F
        Using brush As New SolidBrush(ColorTitle)
            g.DrawString(titleText, titleFont, brush, (w - titleSize.Width) / 2, titleY)
        End Using

        Dim subtitleText As String = "A T T E N D A N C E   O S"
        Dim subtitleSize As SizeF = g.MeasureString(subtitleText, subtitleFont)
        Dim subtitleY As Single = titleY + titleSize.Height + 6
        Using brush As New SolidBrush(ColorSubtitle)
            g.DrawString(subtitleText, subtitleFont, brush, (w - subtitleSize.Width) / 2, subtitleY)
        End Using

        titleFont.Dispose()
        subtitleFont.Dispose()
    End Sub

    ' ---- Progress bar + status row ---------------------------------------
    Private Sub DrawProgressArea(g As Graphics, w As Integer, h As Integer)
        Dim barWidth As Integer = CInt(w * 0.263)
        Dim barX As Integer = (w - barWidth) \ 2
        Dim barY As Integer = CInt(h * 0.578)

        ' Track
        Using trackPen As New Pen(ColorTrack, 1.5F)
            g.DrawLine(trackPen, barX, barY, barX + barWidth, barY)
        End Using

        ' Filled progress
        Dim filledWidth As Integer = CInt(barWidth * (progressPercent / 100.0R))
        If filledWidth > 0 Then
            Using progressPen As New Pen(ColorProgress, 1.5F)
                g.DrawLine(progressPen, barX, barY, barX + filledWidth, barY)
            End Using
        End If

        ' Status text (left) + percentage (right)
        Dim statusFont As New Font("Segoe UI", 11, FontStyle.Regular, GraphicsUnit.Pixel)
        Dim rowY As Single = barY + 14

        Using brush As New SolidBrush(ColorStatus)
            g.DrawString(statusMessages(statusIndex), statusFont, brush, barX, rowY)
        End Using

        Dim percentText As String = progressPercent.ToString() & "%"
        Dim percentSize As SizeF = g.MeasureString(percentText, statusFont)
        Using brush As New SolidBrush(ColorStatus)
            g.DrawString(percentText, statusFont, brush, barX + barWidth - percentSize.Width, rowY)
        End Using

        statusFont.Dispose()
    End Sub

    ' ---- Footer version tag ------------------------------------------------
    Private Sub DrawVersion(g As Graphics, w As Integer, h As Integer)
        Dim versionFont As New Font("Segoe UI", 10, FontStyle.Regular, GraphicsUnit.Pixel)
        Dim versionText As String = "v2.4.0 · Build 2026.08.11"
        Dim size As SizeF = g.MeasureString(versionText, versionFont)
        Dim y As Single = h * 0.578F + 55

        Using brush As New SolidBrush(ColorVersion)
            g.DrawString(versionText, versionFont, brush, (w - size.Width) / 2, y)
        End Using

        versionFont.Dispose()
    End Sub

    ' ---- Helpers ------------------------------------------------------------
    Private Function RoundedRect(bounds As Rectangle, radius As Integer) As GraphicsPath
        Dim diameter As Integer = radius * 2
        Dim path As New GraphicsPath()
        Dim arc As New Rectangle(bounds.Location, New Size(diameter, diameter))

        path.AddArc(arc, 180, 90)

        arc.X = bounds.Right - diameter
        path.AddArc(arc, 270, 90)

        arc.Y = bounds.Bottom - diameter
        path.AddArc(arc, 0, 90)

        arc.X = bounds.Left
        path.AddArc(arc, 90, 90)

        path.CloseFigure()
        Return path
    End Function

End Class
