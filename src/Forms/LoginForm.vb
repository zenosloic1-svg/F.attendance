Imports System
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

''' <summary>
''' Recreates the "Sign in to console" admin login screen: a dark marketing
''' panel on the left (logo, face-scan icon, headline, stats) and a sign-in
''' form on the right (work email, password, trust checkbox, sign-in button,
''' security note). Everything is drawn/styled with GDI+ and plain WinForms
''' controls, so no external image assets are required.
''' </summary>
Public Class LoginForm
    Inherits Form

    ' ---- Palette -----------------------------------------------------------
    Private ReadOnly ColorLeftBackTop As Color = Color.FromArgb(255, 8, 14, 18)
    Private ReadOnly ColorLeftBackBottom As Color = Color.FromArgb(255, 10, 20, 21)
    Private ReadOnly ColorRightBack As Color = Color.FromArgb(255, 9, 13, 17)
    Private ReadOnly ColorGridLine As Color = Color.FromArgb(16, 90, 160, 160)
    Private ReadOnly ColorTeal As Color = Color.FromArgb(255, 45, 212, 191)
    Private ReadOnly ColorTealDim As Color = Color.FromArgb(255, 30, 150, 140)
    Private ReadOnly ColorIconTile As Color = Color.FromArgb(255, 14, 44, 42)
    Private ReadOnly ColorIconTileBorder As Color = Color.FromArgb(255, 42, 92, 87)
    Private ReadOnly ColorWhite As Color = Color.FromArgb(255, 240, 245, 245)
    Private ReadOnly ColorGraySubtle As Color = Color.FromArgb(255, 140, 155, 155)
    Private ReadOnly ColorGrayMuted As Color = Color.FromArgb(255, 105, 120, 122)
    Private ReadOnly ColorInputBorder As Color = Color.FromArgb(255, 48, 58, 60)
    Private ReadOnly ColorInputFill As Color = Color.FromArgb(255, 16, 22, 25)
    Private ReadOnly ColorInfoFill As Color = Color.FromArgb(255, 15, 22, 24)
    Private ReadOnly ColorInfoBorder As Color = Color.FromArgb(255, 35, 46, 48)

    ' ---- Controls ------------------------------------------------------------
    Private leftPanel As LeftBrandPanel
    Private rightPanel As Panel
    Private txtEmail As TextBox
    Private txtPassword As TextBox
    Private chkTrust As CheckBox
    Private btnSignIn As RoundedButton
    Private lnkForgot As LinkLabel
    Private lblPasswordToggle As Label
    Private passwordVisible As Boolean = False

    Public Sub New()
        Me.Text = "FaceTrack - Sign in to console"
        Me.ClientSize = New Size(1336, 522)
        Me.MinimumSize = New Size(900, 460)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = ColorRightBack
        Me.Font = New Font("Segoe UI", 9)

        BuildLayout()
    End Sub

    ' =====================================================================
    '  Layout
    ' =====================================================================
    Private Sub BuildLayout()
        ' ---- Left brand / marketing panel (55% width) ----
        leftPanel = New LeftBrandPanel(ColorLeftBackTop, ColorLeftBackBottom, ColorGridLine,
                                        ColorTeal, ColorIconTile, ColorIconTileBorder,
                                        ColorWhite, ColorGraySubtle, ColorGrayMuted) With {
            .Dock = DockStyle.Left,
            .Width = CInt(Me.ClientSize.Width * 0.55)
        }
        Me.Controls.Add(leftPanel)

        ' ---- Right sign-in panel ----
        rightPanel = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = ColorRightBack,
            .Padding = New Padding(60, 40, 60, 40)
        }
        Me.Controls.Add(rightPanel)
        rightPanel.BringToFront()

        BuildSignInForm()
    End Sub

    Private Sub BuildSignInForm()
        Dim formWidth As Integer = 400
        Dim y As Integer = 60

        ' Eyebrow label
        Dim lblEyebrow As New Label With {
            .Text = "A D M I N I S T R A T O R   A C C E S S",
            .ForeColor = ColorTeal,
            .Font = New Font("Segoe UI", 9, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(0, y),
            .BackColor = Color.Transparent
        }
        rightPanel.Controls.Add(lblEyebrow)
        y += 30

        ' Heading
        Dim lblHeading As New Label With {
            .Text = "Sign in to console",
            .ForeColor = ColorWhite,
            .Font = New Font("Segoe UI", 22, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(0, y),
            .BackColor = Color.Transparent
        }
        rightPanel.Controls.Add(lblHeading)
        y += 46

        ' Subtitle
        Dim lblSubtitle As New Label With {
            .Text = "Only authorised administrators and HR managers may manage attendance records.",
            .ForeColor = ColorGraySubtle,
            .Font = New Font("Segoe UI", 9.5F),
            .Size = New Size(formWidth, 40),
            .Location = New Point(0, y),
            .BackColor = Color.Transparent
        }
        rightPanel.Controls.Add(lblSubtitle)
        y += 56

        ' Work email label
        AddFieldLabel("Work email", formWidth, y)
        y += 22
        txtEmail = AddInputField(formWidth, y, "admin@company.io", IconKind.Mail, False)
        y += 56

        ' Password label + Forgot password link (same row)
        AddFieldLabel("Password", formWidth, y)
        lnkForgot = New LinkLabel With {
            .Text = "Forgot password?",
            .LinkColor = ColorTeal,
            .ActiveLinkColor = ColorTeal,
            .VisitedLinkColor = ColorTeal,
            .Font = New Font("Segoe UI", 9),
            .AutoSize = True,
            .BackColor = Color.Transparent,
            .LinkBehavior = LinkBehavior.HoverUnderline
        }
        lnkForgot.Location = New Point(formWidth - TextRenderer.MeasureText(lnkForgot.Text, lnkForgot.Font).Width, y)
        rightPanel.Controls.Add(lnkForgot)
        y += 22
        txtPassword = AddInputField(formWidth, y, "••••••••", IconKind.Lock, True)
        y += 46

        ' Trust checkbox
        chkTrust = New CheckBox With {
            .Text = "  Keep this workstation trusted for 8 hours",
            .ForeColor = ColorTeal,
            .Font = New Font("Segoe UI", 9.5F),
            .AutoSize = True,
            .Location = New Point(0, y),
            .BackColor = Color.Transparent,
            .FlatStyle = FlatStyle.Flat,
            .Checked = True
        }
        chkTrust.FlatAppearance.BorderSize = 0
        rightPanel.Controls.Add(chkTrust)
        y += 40

        ' Sign in button
        btnSignIn = New RoundedButton(ColorTeal, ColorTealDim, Color.FromArgb(255, 6, 20, 20)) With {
            .Text = "Secure sign in",
            .Size = New Size(formWidth, 46),
            .Location = New Point(0, y)
        }
        AddHandler btnSignIn.Click, AddressOf BtnSignIn_Click
        rightPanel.Controls.Add(btnSignIn)
        y += 62

        ' Info box
        Dim infoBox As New RoundedInfoBox(ColorInfoFill, ColorInfoBorder, ColorGraySubtle, ColorTeal) With {
            .Text = "Sessions are logged, rate-limited and end automatically after 30 minutes of inactivity.",
            .Size = New Size(formWidth, 50),
            .Location = New Point(0, y)
        }
        rightPanel.Controls.Add(infoBox)

        ' Keep the form group anchored/centered when the window resizes.
        AddHandler rightPanel.Resize, Sub() CenterFormGroup(formWidth)
        CenterFormGroup(formWidth)
    End Sub

    Private Sub CenterFormGroup(formWidth As Integer)
        Dim offsetX As Integer = Math.Max(40, (rightPanel.ClientSize.Width - formWidth) \ 2)
        For Each ctrl As Control In rightPanel.Controls
            Dim relX As Integer = ctrl.Left
            ' Only shift horizontally the first time by recording original left as tag
            If ctrl.Tag Is Nothing Then ctrl.Tag = ctrl.Left
            ctrl.Left = offsetX + CInt(ctrl.Tag)
        Next
    End Sub

    Private Sub BtnSignIn_Click(sender As Object, e As EventArgs)
        MessageBox.Show(Me, "Signing in as: " & txtEmail.Text, "FaceTrack Console",
                         MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ' ---- Helpers to build a labeled icon input field -------------------------
    Private Enum IconKind
        Mail
        Lock
    End Enum

    Private Sub AddFieldLabel(text As String, w As Integer, y As Integer)
        Dim lbl As New Label With {
            .Text = text,
            .ForeColor = ColorWhite,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(0, y),
            .BackColor = Color.Transparent
        }
        rightPanel.Controls.Add(lbl)
    End Sub

    Private Function AddInputField(w As Integer, y As Integer, placeholder As String, icon As IconKind, isPassword As Boolean) As TextBox
        Dim container As New IconInputPanel(ColorInputFill, ColorInputBorder, ColorTeal, icon) With {
            .Size = New Size(w, 40),
            .Location = New Point(0, y)
        }
        rightPanel.Controls.Add(container)

        Dim tb As New TextBox With {
            .BorderStyle = BorderStyle.None,
            .BackColor = ColorInputFill,
            .ForeColor = ColorWhite,
            .Font = New Font("Segoe UI", 10),
            .Location = New Point(34, 10),
            .Width = w - (If(isPassword, 68, 44)),
            .Text = placeholder,
            .UseSystemPasswordChar = isPassword
        }
        container.Controls.Add(tb)

        If isPassword Then
            lblPasswordToggle = New Label With {
                .Text = "👁",
                .ForeColor = ColorGrayMuted,
                .Font = New Font("Segoe UI", 10),
                .AutoSize = True,
                .Location = New Point(w - 30, 10),
                .Cursor = Cursors.Hand,
                .BackColor = Color.Transparent
            }
            AddHandler lblPasswordToggle.Click, Sub()
                                                     passwordVisible = Not passwordVisible
                                                     tb.UseSystemPasswordChar = Not passwordVisible
                                                 End Sub
            container.Controls.Add(lblPasswordToggle)
        End If

        Return tb
    End Function

    ' =====================================================================
    '  Nested custom-drawn controls
    ' =====================================================================

    ''' <summary>Left dark panel: grid background, glow, face-scan icon, headline, stats.</summary>
    Private Class LeftBrandPanel
        Inherits Panel

        Private ReadOnly cBackTop, cBackBottom, cGrid, cTeal, cTile, cTileBorder, cWhite, cGraySub, cGrayMute As Color

        Public Sub New(backTop As Color, backBottom As Color, grid As Color, teal As Color,
                       tile As Color, tileBorder As Color, white As Color, graySub As Color, grayMute As Color)
            cBackTop = backTop : cBackBottom = backBottom : cGrid = grid : cTeal = teal
            cTile = tile : cTileBorder = tileBorder : cWhite = white : cGraySub = graySub : cGrayMute = grayMute
            Me.DoubleBuffered = True
            Me.SetStyle(ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint Or
                        ControlStyles.ResizeRedraw Or ControlStyles.OptimizedDoubleBuffer, True)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim g As Graphics = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
            Dim w As Integer = Me.ClientSize.Width
            Dim h As Integer = Me.ClientSize.Height

            ' Background gradient
            Using brush As New LinearGradientBrush(New Rectangle(0, 0, w, h), cBackTop, cBackBottom, LinearGradientMode.Vertical)
                g.FillRectangle(brush, 0, 0, w, h)
            End Using

            ' Grid
            Using pen As New Pen(cGrid, 1)
                Dim x As Integer = 0
                While x <= w : g.DrawLine(pen, x, 0, x, h) : x += 36 : End While
                Dim y As Integer = 0
                While y <= h : g.DrawLine(pen, 0, y, w, y) : y += 36 : End While
            End Using

            ' Soft glow blob behind the icon
            Dim iconCx As Integer = CInt(w * 0.27)
            Dim iconCy As Integer = CInt(h * 0.34)
            DrawSoftBlob(g, New Point(iconCx, iconCy), CInt(h * 0.32))

            ' Top-left logo mark + wordmark
            DrawSmallLogo(g, 24, 16)

            ' Center face-scan tile
            DrawIconTile(g, iconCx, iconCy, CInt(h * 0.34))

            ' Headline
            Dim headlineY As Integer = CInt(h * 0.62)
            DrawHeadline(g, w, headlineY)

            ' Paragraph
            Dim paraY As Integer = headlineY + 66
            Dim paraFont As New Font("Segoe UI", 9.5F)
            Dim paraRect As New RectangleF(24, paraY, w * 0.62F, 50)
            Using b As New SolidBrush(cGraySub)
                g.DrawString("Contactless webcam check-in, liveness-protected identity matching and audit-ready reports — all from one desktop console.", paraFont, b, paraRect)
            End Using

            ' Stats row
            DrawStats(g, w, h - 46)
        End Sub

        Private Sub DrawSoftBlob(g As Graphics, center As Point, radius As Integer)
            Using path As New GraphicsPath()
                path.AddEllipse(center.X - radius, center.Y - radius, radius * 2, radius * 2)
                Using pgb As New PathGradientBrush(path)
                    pgb.CenterColor = Color.FromArgb(70, 20, 95, 90)
                    pgb.SurroundColors = New Color() {Color.FromArgb(0, 20, 95, 90)}
                    g.FillPath(pgb, path)
                End Using
            End Using
        End Sub

        Private Sub DrawSmallLogo(g As Graphics, x As Integer, y As Integer)
            Dim d As Integer = 30
            Using b As New SolidBrush(Color.FromArgb(255, 15, 46, 44))
                g.FillEllipse(b, x, y, d, d)
            End Using
            Using p As New Pen(cTeal, 1.6F)
                p.StartCap = LineCap.Round : p.EndCap = LineCap.Round
                Dim cx As Integer = x + d \ 2 : Dim cy As Integer = y + d \ 2
                g.DrawLine(p, cx - 6, cy - 2, cx - 4, cy - 4)
                g.DrawLine(p, cx + 6, cy - 2, cx + 4, cy - 4)
                g.DrawArc(p, cx - 5, cy - 1, 10, 8, 20, 140)
            End Using
            Using f As New Font("Segoe UI", 12, FontStyle.Bold)
            Using b As New SolidBrush(cWhite)
                g.DrawString("FaceTrack", f, b, x + d + 10, y + 5)
            End Using
            End Using
        End Sub

        Private Sub DrawIconTile(g As Graphics, cx As Integer, cy As Integer, size As Integer)
            Dim rect As New Rectangle(cx - size \ 2, cy - size \ 2, size, size)
            Using path As GraphicsPath = RoundedRect(rect, 22)
                Using fill As New SolidBrush(cTile)
                    g.FillPath(fill, path)
                End Using
                Using border As New Pen(cTileBorder, 1.5F)
                    g.DrawPath(border, path)
                End Using
            End Using

            ' dashed inner square
            Dim inset As Integer = CInt(size * 0.26)
            Dim innerRect As New Rectangle(rect.X + inset, rect.Y + inset, size - inset * 2, size - inset * 2)
            Using dashPen As New Pen(Color.FromArgb(160, cTeal), 1.2F)
                dashPen.DashStyle = DashStyle.Dot
                g.DrawRectangle(dashPen, innerRect)
            End Using

            ' four corner brackets
            Using p As New Pen(cTeal, 2.4F)
                p.StartCap = LineCap.Round : p.EndCap = LineCap.Round
                Dim arm As Integer = CInt(size * 0.09)
                Dim m As Integer = CInt(size * 0.12)
                ' TL
                g.DrawLine(p, rect.X + m, rect.Y + m + arm, rect.X + m, rect.Y + m)
                g.DrawLine(p, rect.X + m, rect.Y + m, rect.X + m + arm, rect.Y + m)
                ' TR
                g.DrawLine(p, rect.Right - m - arm, rect.Y + m, rect.Right - m, rect.Y + m)
                g.DrawLine(p, rect.Right - m, rect.Y + m, rect.Right - m, rect.Y + m + arm)
                ' BL
                g.DrawLine(p, rect.X + m, rect.Bottom - m - arm, rect.X + m, rect.Bottom - m)
                g.DrawLine(p, rect.X + m, rect.Bottom - m, rect.X + m + arm, rect.Bottom - m)
                ' BR
                g.DrawLine(p, rect.Right - m - arm, rect.Bottom - m, rect.Right - m, rect.Bottom - m)
                g.DrawLine(p, rect.Right - m, rect.Bottom - m, rect.Right - m, rect.Bottom - m - arm)
            End Using

            ' smiling face glyph in the middle
            Using p As New Pen(cTeal, 2.6F)
                p.StartCap = LineCap.Round : p.EndCap = LineCap.Round
                Dim eyeSpacing As Integer = CInt(size * 0.16)
                g.DrawLine(p, cx - eyeSpacing - 4, cy - 6, cx - eyeSpacing + 4, cy - 8)
                g.DrawLine(p, cx + eyeSpacing - 4, cy - 8, cx + eyeSpacing + 4, cy - 6)
                Dim smileRect As New Rectangle(cx - 20, cy - 4, 40, 30)
                g.DrawArc(p, smileRect, 20, 140)
            End Using
        End Sub

        Private Sub DrawHeadline(g As Graphics, w As Integer, y As Integer)
            Dim font As New Font("Segoe UI", 22, FontStyle.Bold)
            Dim x As Integer = 24
            Using bWhite As New SolidBrush(cWhite)
                g.DrawString("Attendance that", font, bWhite, x, y)
            End Using
            Dim line1Size As SizeF = g.MeasureString("Attendance that", font)
            Using bTeal As New SolidBrush(cTeal)
                g.DrawString("recognises", font, bTeal, x + line1Size.Width + 8, y)
            End Using
            Using bWhite As New SolidBrush(cWhite)
                g.DrawString("your team.", font, bWhite, x, y + 38)
            End Using
        End Sub

        Private Sub DrawStats(g As Graphics, w As Integer, y As Integer)
            Dim statValues As String() = {"98.6%", "< 400ms", "AES-256"}
            Dim statLabels As String() = {"match accuracy", "recognition time", "template storage"}
            Dim valueFont As New Font("Segoe UI", 14, FontStyle.Bold)
            Dim labelFont As New Font("Segoe UI", 8.5F)
            Dim colWidth As Integer = CInt(w * 0.30)
            Dim x As Integer = 24
            For i As Integer = 0 To statValues.Length - 1
                Using bWhite As New SolidBrush(cWhite)
                    g.DrawString(statValues(i), valueFont, bWhite, x, y)
                End Using
                Using bGray As New SolidBrush(cGrayMute)
                    g.DrawString(statLabels(i), labelFont, bGray, x, y + 24)
                End Using
                x += colWidth
            Next
        End Sub

        Private Function RoundedRect(bounds As Rectangle, radius As Integer) As GraphicsPath
            Dim d As Integer = radius * 2
            Dim path As New GraphicsPath()
            Dim arc As New Rectangle(bounds.Location, New Size(d, d))
            path.AddArc(arc, 180, 90)
            arc.X = bounds.Right - d
            path.AddArc(arc, 270, 90)
            arc.Y = bounds.Bottom - d
            path.AddArc(arc, 0, 90)
            arc.X = bounds.Left
            path.AddArc(arc, 90, 90)
            path.CloseFigure()
            Return path
        End Function
    End Class

    ''' <summary>Rounded, bordered container for a text field with a small leading icon.</summary>
    Private Class IconInputPanel
        Inherits Panel

        Private ReadOnly fill, border, teal As Color
        Private ReadOnly icon As IconKind

        Public Sub New(fillColor As Color, borderColor As Color, tealColor As Color, iconKind As IconKind)
            fill = fillColor : border = borderColor : teal = tealColor : icon = iconKind
            Me.DoubleBuffered = True
            Me.BackColor = fillColor
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim g As Graphics = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            Dim rect As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)
            Using path As GraphicsPath = RoundedRect(rect, 8)
                Using b As New SolidBrush(fill)
                    g.FillPath(b, path)
                End Using
                Using p As New Pen(border, 1)
                    g.DrawPath(p, path)
                End Using
            End Using

            Using p As New Pen(teal, 1.6F)
                p.StartCap = LineCap.Round : p.EndCap = LineCap.Round
                Dim cy As Integer = Me.Height \ 2
                If icon = IconKind.Mail Then
                    Dim r As New Rectangle(12, cy - 6, 14, 11)
                    g.DrawRectangle(p, r)
                    g.DrawLine(p, r.Left, r.Top, r.Left + r.Width \ 2, r.Top + r.Height \ 2 + 1)
                    g.DrawLine(p, r.Right, r.Top, r.Left + r.Width \ 2, r.Top + r.Height \ 2 + 1)
                Else
                    Dim bodyRect As New Rectangle(12, cy - 2, 13, 10)
                    g.DrawRectangle(p, bodyRect)
                    g.DrawArc(p, 14, cy - 9, 9, 10, 180, 180)
                End If
            End Using
        End Sub

        Private Function RoundedRect(bounds As Rectangle, radius As Integer) As GraphicsPath
            Dim d As Integer = radius * 2
            Dim path As New GraphicsPath()
            Dim arc As New Rectangle(bounds.Location, New Size(d, d))
            path.AddArc(arc, 180, 90)
            arc.X = bounds.Right - d
            path.AddArc(arc, 270, 90)
            arc.Y = bounds.Bottom - d
            path.AddArc(arc, 0, 90)
            arc.X = bounds.Left
            path.AddArc(arc, 90, 90)
            path.CloseFigure()
            Return path
        End Function
    End Class

    ''' <summary>Flat, rounded, teal call-to-action button ("Secure sign in").</summary>
    Private Class RoundedButton
        Inherits Button

        Private ReadOnly normalColor, hoverColor, textColor As Color
        Private isHover As Boolean = False

        Public Sub New(normal As Color, hover As Color, txtColor As Color)
            normalColor = normal : hoverColor = hover : textColor = txtColor
            Me.FlatStyle = FlatStyle.Flat
            Me.FlatAppearance.BorderSize = 0
            Me.ForeColor = textColor
            Me.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
            Me.Cursor = Cursors.Hand
            Me.DoubleBuffered = True
            AddHandler Me.MouseEnter, Sub()
                                         isHover = True
                                         Me.Invalidate()
                                     End Sub
            AddHandler Me.MouseLeave, Sub()
                                         isHover = False
                                         Me.Invalidate()
                                     End Sub
        End Sub

        Protected Overrides Sub OnPaint(pevent As PaintEventArgs)
            Dim g As Graphics = pevent.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            Dim rect As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)
            Using path As GraphicsPath = RoundedRect(rect, 10)
                Using b As New SolidBrush(If(isHover, hoverColor, normalColor))
                    g.FillPath(b, path)
                End Using
            End Using

            Dim lockText As String = "🔒  " & Me.Text
            Dim textSize As SizeF = g.MeasureString(lockText, Me.Font)
            Using b As New SolidBrush(textColor)
                g.DrawString(lockText, Me.Font, b, (Me.Width - textSize.Width) / 2, (Me.Height - textSize.Height) / 2)
            End Using
        End Sub

        Private Function RoundedRect(bounds As Rectangle, radius As Integer) As GraphicsPath
            Dim d As Integer = radius * 2
            Dim path As New GraphicsPath()
            Dim arc As New Rectangle(bounds.Location, New Size(d, d))
            path.AddArc(arc, 180, 90)
            arc.X = bounds.Right - d
            path.AddArc(arc, 270, 90)
            arc.Y = bounds.Bottom - d
            path.AddArc(arc, 0, 90)
            arc.X = bounds.Left
            path.AddArc(arc, 90, 90)
            path.CloseFigure()
            Return path
        End Function
    End Class

    ''' <summary>Rounded info box with a shield icon and a short reassurance line.</summary>
    Private Class RoundedInfoBox
        Inherits Panel

        Private ReadOnly fill, border, textColor, iconColor As Color
        Public Property Text2 As String

        Public Sub New(fillColor As Color, borderColor As Color, txtColor As Color, iconClr As Color)
            fill = fillColor : border = borderColor : textColor = txtColor : iconColor = iconClr
            Me.DoubleBuffered = True
        End Sub

        Public Shadows Property Text As String
            Get
                Return Text2
            End Get
            Set(value As String)
                Text2 = value
                Me.Invalidate()
            End Set
        End Property

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim g As Graphics = e.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            Dim rect As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)
            Using path As GraphicsPath = RoundedRect(rect, 8)
                Using b As New SolidBrush(fill)
                    g.FillPath(b, path)
                End Using
                Using p As New Pen(border, 1)
                    g.DrawPath(p, path)
                End Using
            End Using

            ' shield icon
            Using p As New Pen(iconColor, 1.6F)
                p.StartCap = LineCap.Round : p.EndCap = LineCap.Round
                p.LineJoin = LineJoin.Round
                Dim sx As Integer = 14 : Dim sy As Integer = 14
                Dim shield As Point() = {
                    New Point(sx, sy), New Point(sx + 8, sy - 3), New Point(sx + 16, sy),
                    New Point(sx + 16, sy + 8), New Point(sx + 8, sy + 16), New Point(sx, sy + 8)
                }
                g.DrawPolygon(p, shield)
            End Using

            Dim font As New Font("Segoe UI", 8.75F)
            Dim textRect As New RectangleF(38, 8, Me.Width - 48, Me.Height - 16)
            Using b As New SolidBrush(textColor)
                g.DrawString(Text2, font, b, textRect)
            End Using
        End Sub

        Private Function RoundedRect(bounds As Rectangle, radius As Integer) As GraphicsPath
            Dim d As Integer = radius * 2
            Dim path As New GraphicsPath()
            Dim arc As New Rectangle(bounds.Location, New Size(d, d))
            path.AddArc(arc, 180, 90)
            arc.X = bounds.Right - d
            path.AddArc(arc, 270, 90)
            arc.Y = bounds.Bottom - d
            path.AddArc(arc, 0, 90)
            arc.X = bounds.Left
            path.AddArc(arc, 90, 90)
            path.CloseFigure()
            Return path
        End Function
    End Class

End Class