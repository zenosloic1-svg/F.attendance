Imports System
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

''' <summary>
''' Recreates the "Live recognition kiosk" screen: left nav rail, header with
''' a "Start camera" action, a large camera preview panel (idle state with a
''' glowing rounded frame, scan icon, and "Enable webcam" button), status
''' chips (model / threshold / anti-spoof), a "Simulate a match" button, and
''' a right-hand column with the recognition-result box, a warning note, and
''' a recent check-ins list. Everything is drawn with GDI+ and plain WinForms
''' controls, so no external image assets are required.
''' </summary>
Public Class LiveRecognitionForm
    Inherits Form

    ' ---- Palette (matches DashboardForm/LoginForm/SplashForm dark theme) ----
    Private ReadOnly ColorBg As Color = Color.FromArgb(255, 11, 15, 25)
    Private ReadOnly ColorSidebar As Color = Color.FromArgb(255, 14, 18, 30)
    Private ReadOnly ColorCard As Color = Color.FromArgb(255, 19, 24, 38)
    Private ReadOnly ColorCardBorder As Color = Color.FromArgb(255, 32, 38, 54)
    Private ReadOnly ColorTextPrimary As Color = Color.FromArgb(255, 235, 237, 245)
    Private ReadOnly ColorTextMuted As Color = Color.FromArgb(255, 140, 148, 168)
    Private ReadOnly ColorTeal As Color = Color.FromArgb(255, 33, 214, 194)
    Private ReadOnly ColorAmber As Color = Color.FromArgb(255, 240, 173, 78)
    Private ReadOnly ColorFramePanel As Color = Color.FromArgb(255, 15, 19, 30)
    Private ReadOnly ColorChipFill As Color = Color.FromArgb(255, 24, 30, 46)
    Private ReadOnly ColorWarnFill As Color = Color.FromArgb(255, 30, 27, 20)
    Private ReadOnly ColorWarnBorder As Color = Color.FromArgb(255, 70, 58, 30)

    Private sidebarPanel As Panel
    Private headerPanel As Panel
    Private contentPanel As Panel
    Private cameraFrame As CameraFramePanel
    Private lblFeedStatus As Label
    Private btnEnableWebcam As RoundedButton
    Private btnStartCamera As RoundedButton
    Private isCameraOn As Boolean = False

    Public Sub New()
        Me.Text = "FaceTrack - Live recognition kiosk"
        Me.ClientSize = New Size(1360, 545)
        Me.MinimumSize = New Size(1100, 500)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = ColorBg
        Me.Font = New Font("Segoe UI", 9)
        Me.DoubleBuffered = True

        BuildSidebar()
        BuildHeader()
        BuildContent()
    End Sub

    ' =====================================================================
    '  Sidebar
    ' =====================================================================
    Private Sub BuildSidebar()
        sidebarPanel = New Panel With {
            .Dock = DockStyle.Left,
            .Width = 190,
            .BackColor = ColorSidebar
        }
        Me.Controls.Add(sidebarPanel)

        Dim logo As New Label With {
            .Text = "FaceTrack",
            .ForeColor = ColorTextPrimary,
            .Font = New Font("Segoe UI", 12, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(20, 20),
            .BackColor = Color.Transparent
        }
        Dim subLogo As New Label With {
            .Text = "ATTENDANCE OS",
            .ForeColor = ColorTextMuted,
            .Font = New Font("Segoe UI", 7.5F),
            .AutoSize = True,
            .Location = New Point(20, 42),
            .BackColor = Color.Transparent
        }
        sidebarPanel.Controls.Add(logo)
        sidebarPanel.Controls.Add(subLogo)

        Dim items As String() = {"Dashboard", "Live Recognition", "Employees", "Reports", "Security & Audit"}
        Dim y As Integer = 90
        For Each item As String In items
            Dim itemPanel As New Panel With {
                .Size = New Size(190, 34),
                .Location = New Point(0, y),
                .BackColor = If(item = "Live Recognition", Color.FromArgb(255, 24, 30, 46), ColorSidebar),
                .Tag = item,
                .Cursor = Cursors.Hand
            }
            Dim lbl As New Label With {
                .Text = item,
                .ForeColor = If(item = "Live Recognition", ColorTeal, ColorTextMuted),
                .AutoSize = True,
                .Location = New Point(20, 8),
                .BackColor = Color.Transparent
            }
            itemPanel.Controls.Add(lbl)
            AddHandler itemPanel.Click, Sub() HighlightNavItem(itemPanel)
            AddHandler lbl.Click, Sub() HighlightNavItem(itemPanel)
            sidebarPanel.Controls.Add(itemPanel)
            y += 36
        Next

        Dim accountPanel As New Panel With {
            .Size = New Size(190, 50),
            .Dock = DockStyle.Bottom,
            .BackColor = ColorSidebar
        }
        Dim initials As New Label With {
            .Text = "A",
            .ForeColor = Color.White,
            .BackColor = ColorTeal,
            .Size = New Size(28, 28),
            .TextAlign = ContentAlignment.MiddleCenter,
            .Location = New Point(16, 10)
        }
        Dim adminLbl As New Label With {
            .Text = "Admin" & vbCrLf & "Administrator",
            .ForeColor = ColorTextMuted,
            .AutoSize = True,
            .Location = New Point(54, 8),
            .Font = New Font("Segoe UI", 8),
            .BackColor = Color.Transparent
        }
        Dim statusDot As New Label With {
            .Text = "●",
            .ForeColor = ColorTeal,
            .Font = New Font("Segoe UI", 7),
            .AutoSize = True,
            .Location = New Point(16, -6),
            .BackColor = Color.Transparent,
            .Visible = False
        }
        accountPanel.Controls.Add(initials)
        accountPanel.Controls.Add(adminLbl)
        sidebarPanel.Controls.Add(accountPanel)
    End Sub

    Private Sub HighlightNavItem(selected As Panel)
        For Each ctrl As Control In sidebarPanel.Controls
            If TypeOf ctrl Is Panel AndAlso ctrl.Tag IsNot Nothing Then
                ctrl.BackColor = ColorSidebar
                CType(ctrl.Controls(0), Label).ForeColor = ColorTextMuted
            End If
        Next
        selected.BackColor = Color.FromArgb(255, 24, 30, 46)
        CType(selected.Controls(0), Label).ForeColor = ColorTeal
    End Sub

    ' =====================================================================
    '  Header
    ' =====================================================================
    Private Sub BuildHeader()
        headerPanel = New Panel With {
            .Dock = DockStyle.Top,
            .Height = 70,
            .BackColor = ColorBg
        }
        Me.Controls.Add(headerPanel)

        Dim title As New Label With {
            .Text = "Live recognition kiosk",
            .ForeColor = ColorTextPrimary,
            .Font = New Font("Segoe UI", 13, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(24, 12),
            .BackColor = Color.Transparent
        }
        Dim subtitle As New Label With {
            .Text = "Gate A · faces are matched against encrypted templates, never raw photos",
            .ForeColor = ColorTextMuted,
            .Font = New Font("Segoe UI", 8.5F),
            .AutoSize = True,
            .Location = New Point(24, 38),
            .BackColor = Color.Transparent
        }
        headerPanel.Controls.Add(title)
        headerPanel.Controls.Add(subtitle)

        btnStartCamera = New RoundedButton(ColorTeal, Color.FromArgb(255, 30, 190, 172), Color.FromArgb(255, 8, 12, 20)) With {
            .Text = "Start camera",
            .Size = New Size(130, 34)
        }
        AddHandler btnStartCamera.Click, AddressOf BtnStartCamera_Click
        headerPanel.Controls.Add(btnStartCamera)

        AddHandler headerPanel.Resize, Sub()
                                            btnStartCamera.Location = New Point(headerPanel.Width - btnStartCamera.Width - 24, 18)
                                        End Sub
    End Sub

    Private Sub BtnStartCamera_Click(sender As Object, e As EventArgs)
        isCameraOn = Not isCameraOn
        ApplyCameraState()
    End Sub

    ' =====================================================================
    '  Content
    ' =====================================================================
    Private Sub BuildContent()
        contentPanel = New Panel With {
            .Dock = DockStyle.Fill,
            .BackColor = ColorBg,
            .AutoScroll = True,
            .Padding = New Padding(24, 10, 24, 24)
        }
        Me.Controls.Add(contentPanel)
        contentPanel.BringToFront()

        Dim leftWidth As Integer = 700
        Dim gap As Integer = 16
        Dim rightWidth As Integer = 490

        ' ---- Left: camera card ----
        Dim cameraCard As New Panel With {
            .Location = New Point(0, 0),
            .Size = New Size(leftWidth, 460),
            .BackColor = ColorCard
        }
        AddHandler cameraCard.Paint, Sub(s, e) DrawCardBorder(s, e)
        contentPanel.Controls.Add(cameraCard)

        cameraFrame = New CameraFramePanel(ColorFramePanel, ColorTeal, ColorTextMuted) With {
            .Location = New Point(16, 16),
            .Size = New Size(leftWidth - 32, 350)
        }
        cameraCard.Controls.Add(cameraFrame)

        btnEnableWebcam = New RoundedButton(ColorTeal, Color.FromArgb(255, 30, 190, 172), Color.FromArgb(255, 8, 12, 20)) With {
            .Text = "Enable webcam",
            .Size = New Size(150, 32)
        }
        AddHandler btnEnableWebcam.Click, AddressOf BtnStartCamera_Click
        cameraFrame.Controls.Add(btnEnableWebcam)

        lblFeedStatus = New Label With {
            .Text = "●  Feed offline",
            .ForeColor = ColorTextMuted,
            .Font = New Font("Segoe UI", 8),
            .AutoSize = True,
            .Location = New Point(16, 376),
            .BackColor = Color.Transparent
        }
        cameraCard.Controls.Add(lblFeedStatus)

        ' status chips + simulate match button
        Dim chip1 = MakeChip("Model: ArcFace-R100")
        Dim chip2 = MakeChip("Threshold: 92%")
        Dim chip3 = MakeChip("Anti-spoof: active")
        chip1.Location = New Point(16, 410)
        cameraCard.Controls.Add(chip1)
        chip2.Location = New Point(chip1.Right + 8, 410)
        cameraCard.Controls.Add(chip2)
        chip3.Location = New Point(chip2.Right + 8, 410)
        cameraCard.Controls.Add(chip3)

        Dim btnSimulate As New Button With {
            .Text = "⚡  Simulate a match",
            .Size = New Size(150, 30),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = ColorChipFill,
            .ForeColor = ColorTextPrimary,
            .Font = New Font("Segoe UI", 8.5F),
            .Cursor = Cursors.Hand
        }
        btnSimulate.FlatAppearance.BorderColor = ColorCardBorder
        btnSimulate.FlatAppearance.BorderSize = 1
        AddHandler btnSimulate.Click, AddressOf BtnSimulateMatch_Click
        cameraCard.Controls.Add(btnSimulate)

        AddHandler cameraCard.Resize, Sub()
                                           btnSimulate.Location = New Point(cameraCard.Width - btnSimulate.Width - 16, 408)
                                           cameraFrame.Width = cameraCard.Width - 32
                                       End Sub
        btnSimulate.Location = New Point(cameraCard.Width - btnSimulate.Width - 16, 408)

        ' ---- Right column ----
        Dim resultCard = MakeCardShell("Recognition result", Nothing)
        resultCard.Location = New Point(leftWidth + gap, 0)
        resultCard.Size = New Size(rightWidth, 110)
        contentPanel.Controls.Add(resultCard)

        Dim resultBox As New RoundedInfoBox(ColorFramePanel, ColorCardBorder, ColorTextMuted, ColorTeal, InfoIconKind.None) With {
            .Text = "Position a face inside the frame. Matches above the confidence threshold are logged instantly — no manual entry, no duplicates.",
            .Location = New Point(16, 40),
            .Size = New Size(rightWidth - 32, 60)
        }
        resultCard.Controls.Add(resultBox)

        Dim warnCard As New Panel With {
            .Location = New Point(leftWidth + gap, 126),
            .Size = New Size(rightWidth, 44),
            .BackColor = ColorWarnFill
        }
        AddHandler warnCard.Paint, Sub(s, e) DrawRoundedPanelBorder(s, e, ColorWarnBorder)
        contentPanel.Controls.Add(warnCard)

        Dim warnBox As New RoundedInfoBox(ColorWarnFill, Color.Transparent, ColorTextMuted, ColorAmber, InfoIconKind.Warning) With {
            .Text = "Unrecognised faces are rejected and written to the audit trail with a blurred thumbnail only.",
            .Location = New Point(0, 0),
            .Size = New Size(rightWidth, 44)
        }
        warnCard.Controls.Add(warnBox)

        Dim checkinsCard = MakeCardShell("Recent check-ins", Nothing)
        checkinsCard.Location = New Point(leftWidth + gap, 186)
        checkinsCard.Size = New Size(rightWidth, 274)
        contentPanel.Controls.Add(checkinsCard)

        LoadRecentCheckIns(checkinsCard, rightWidth)

        ApplyCameraState()
    End Sub

    Private Sub BtnSimulateMatch_Click(sender As Object, e As EventArgs)
        MessageBox.Show(Me, "Simulated match logged to the recognition audit trail.",
                         "FaceTrack Kiosk", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub ApplyCameraState()
        If isCameraOn Then
            cameraFrame.SubjectLabel = "Scanning..."
            cameraFrame.StatusText = "Camera live — align your face in the frame"
            btnEnableWebcam.Text = "Disable webcam"
            btnStartCamera.Text = "Stop camera"
            lblFeedStatus.Text = "●  Feed live"
            lblFeedStatus.ForeColor = ColorTeal
        Else
            cameraFrame.SubjectLabel = "No subject"
            cameraFrame.StatusText = "Camera idle — start the feed to begin check-in"
            btnEnableWebcam.Text = "Enable webcam"
            btnStartCamera.Text = "Start camera"
            lblFeedStatus.Text = "●  Feed offline"
            lblFeedStatus.ForeColor = ColorTextMuted
        End If
        cameraFrame.Invalidate()
    End Sub

    ' ---- Small helpers ----
    Private Function MakeChip(text As String) As Panel
        Dim chip As New Panel With {
            .Size = New Size(TextRenderer.MeasureText(text, New Font("Segoe UI", 8)).Width + 24, 26),
            .BackColor = ColorChipFill
        }
        AddHandler chip.Paint, Sub(s, e) DrawRoundedPanelBorder(s, e, ColorCardBorder)
        Dim lbl As New Label With {
            .Text = text,
            .ForeColor = ColorTextMuted,
            .Font = New Font("Segoe UI", 8),
            .AutoSize = True,
            .Location = New Point(12, 6),
            .BackColor = Color.Transparent
        }
        chip.Controls.Add(lbl)
        Return chip
    End Function

    Private Function MakeCardShell(title As String, subtitle As String) As Panel
        Dim card As New Panel With {.BackColor = ColorCard}
        AddHandler card.Paint, Sub(s, e) DrawCardBorder(s, e)

        Dim lblTitle As New Label With {
            .Text = title, .ForeColor = ColorTextPrimary, .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .AutoSize = True, .Location = New Point(16, 12), .BackColor = Color.Transparent
        }
        card.Controls.Add(lblTitle)

        If Not String.IsNullOrEmpty(subtitle) Then
            Dim lblSub As New Label With {
                .Text = subtitle, .ForeColor = ColorTextMuted, .Font = New Font("Segoe UI", 8),
                .AutoSize = True, .Location = New Point(16, 32), .BackColor = Color.Transparent
            }
            card.Controls.Add(lblSub)
        End If
        Return card
    End Function

    Private Sub DrawCardBorder(sender As Object, e As PaintEventArgs)
        Dim panel = CType(sender, Panel)
        Using pen As New Pen(ColorCardBorder)
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1)
        End Using
    End Sub

    Private Sub DrawRoundedPanelBorder(sender As Object, e As PaintEventArgs, borderColor As Color)
        Dim panel = CType(sender, Panel)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, panel.Width - 1, panel.Height - 1)
        Using path As GraphicsPath = RoundedRect(rect, 8)
            Using pen As New Pen(borderColor)
                e.Graphics.DrawPath(pen, path)
            End Using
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

    ' ---- Recent check-ins list ----
    Private Sub LoadRecentCheckIns(container As Panel, cardWidth As Integer)
        Dim rows As (Initials As String, Name As String, Dept As String, Time As String)() = {
            ("AO", "Amara Okafor", "IT", "07:52"),
            ("LA", "Linda Achieng", "IT", "08:01"),
            ("DM", "Daniel Mwesigwa", "Finance", "08:47"),
            ("SN", "Sarah Nabirye", "Human Resources", "07:44"),
            ("GA", "Grace Atim", "Marketing", "09:15")
        }

        Dim y As Integer = 46
        For Each r In rows
            Dim avatar As New Label With {
                .Text = r.Initials,
                .ForeColor = Color.White,
                .BackColor = ColorTeal,
                .Size = New Size(28, 28),
                .TextAlign = ContentAlignment.MiddleCenter,
                .Font = New Font("Segoe UI", 8, FontStyle.Bold),
                .Location = New Point(16, y)
            }
            Dim lblName As New Label With {
                .Text = r.Name,
                .ForeColor = ColorTextPrimary,
                .Font = New Font("Segoe UI", 9, FontStyle.Bold),
                .AutoSize = True,
                .Location = New Point(56, y),
                .BackColor = Color.Transparent
            }
            Dim lblDept As New Label With {
                .Text = r.Dept,
                .ForeColor = ColorTextMuted,
                .Font = New Font("Segoe UI", 8),
                .AutoSize = True,
                .Location = New Point(56, y + 16),
                .BackColor = Color.Transparent
            }
            Dim lblTime As New Label With {
                .Text = r.Time,
                .ForeColor = ColorTextMuted,
                .Font = New Font("Segoe UI", 8.5F),
                .AutoSize = True,
                .Location = New Point(cardWidth - 60, y + 6),
                .BackColor = Color.Transparent
            }
            container.Controls.Add(avatar)
            container.Controls.Add(lblName)
            container.Controls.Add(lblDept)
            container.Controls.Add(lblTime)
            y += 44
        Next
    End Sub

    ' =====================================================================
    '  Owner-drawn camera preview panel (nested so this page is self-contained)
    ' =====================================================================
    Private Class CameraFramePanel
        Inherits Panel

        Private ReadOnly _panelFill, _teal, _muted As Color
        Private lblSubjectBadge As Label
        Private lblCenterIcon As Label
        Private lblStatusText As Label

        Public Sub New(panelFill As Color, tealColor As Color, mutedColor As Color)
            _panelFill = panelFill : _teal = tealColor : _muted = mutedColor
            Me.DoubleBuffered = True
            Me.BackColor = panelFill

            lblSubjectBadge = New Label With {
                .Text = "No subject",
                .ForeColor = Color.FromArgb(255, 6, 30, 28),
                .BackColor = tealColor,
                .Font = New Font("Segoe UI", 7.5F, FontStyle.Bold),
                .AutoSize = True,
                .Padding = New Padding(8, 3, 8, 3)
            }
            Me.Controls.Add(lblSubjectBadge)

            lblCenterIcon = New Label With {
                .Text = ChrW(&H2318),
                .ForeColor = mutedColor,
                .Font = New Font("Segoe UI", 26),
                .AutoSize = True,
                .BackColor = Color.Transparent
            }
            Me.Controls.Add(lblCenterIcon)

            lblStatusText = New Label With {
                .Text = "Camera idle — start the feed to begin check-in",
                .ForeColor = mutedColor,
                .Font = New Font("Segoe UI", 9),
                .AutoSize = True,
                .BackColor = Color.Transparent
            }
            Me.Controls.Add(lblStatusText)

            AddHandler Me.Resize, Sub() LayoutInner()
        End Sub

        Public WriteOnly Property SubjectLabel As String
            Set(value As String)
                lblSubjectBadge.Text = value
                LayoutInner()
            End Set
        End Property

        Public WriteOnly Property StatusText As String
            Set(value As String)
                lblStatusText.Text = value
                LayoutInner()
            End Set
        End Property

        Private Sub LayoutInner()
            Dim innerW As Integer = CInt(Me.Width * 0.42)
            Dim innerH As Integer = Me.Height - 20
            Dim innerX As Integer = (Me.Width - innerW) \ 2
            Dim innerY As Integer = 10

            lblSubjectBadge.Location = New Point(innerX + 16, innerY + 12)
            lblCenterIcon.Location = New Point(innerX + (innerW - lblCenterIcon.Width) \ 2, innerY + innerH \ 2 - 60)
            lblStatusText.Location = New Point(innerX + (innerW - lblStatusText.Width) \ 2, innerY + innerH \ 2 - 6)

            ' Position "Enable webcam" button (added externally) below the status text if present
            For Each ctrl As Control In Me.Controls
                If TypeOf ctrl Is RoundedButton Then
                    ctrl.Location = New Point(innerX + (innerW - ctrl.Width) \ 2, innerY + innerH \ 2 + 22)
                End If
            Next

            Me.Tag = New Rectangle(innerX, innerY, innerW, innerH)
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

            If Me.Tag Is Nothing Then LayoutInner()
            Dim inner As Rectangle = CType(Me.Tag, Rectangle)

            Using path As GraphicsPath = RoundedRect(inner, 16)
                Using glowPen As New Pen(Color.FromArgb(60, _teal.R, _teal.G, _teal.B), 8)
                    e.Graphics.DrawPath(glowPen, path)
                End Using
                Using pen As New Pen(_teal, 1.6F)
                    e.Graphics.DrawPath(pen, path)
                End Using
            End Using

            ' scan-corner icon (simple bracket motif) drawn above the center label
            Dim cx As Integer = inner.X + inner.Width \ 2
            Dim cy As Integer = inner.Y + inner.Height \ 2 - 88
            Dim s As Integer = 18
            Using pen As New Pen(_muted, 1.8F)
                pen.StartCap = LineCap.Round : pen.EndCap = LineCap.Round
                e.Graphics.DrawArc(pen, cx - s, cy - s, 14, 14, 180, 90)
                e.Graphics.DrawArc(pen, cx + s - 14, cy - s, 14, 14, 270, 90)
                e.Graphics.DrawArc(pen, cx - s, cy + s - 14, 14, 14, 90, 90)
                e.Graphics.DrawArc(pen, cx + s - 14, cy + s - 14, 14, 14, 0, 90)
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

    ''' <summary>Flat, rounded, teal call-to-action button.</summary>
    Private Class RoundedButton
        Inherits Button

        Private ReadOnly normalColor, hoverColor, textColor As Color
        Private isHover As Boolean = False

        Public Sub New(normal As Color, hover As Color, txtColor As Color)
            normalColor = normal : hoverColor = hover : textColor = txtColor
            Me.FlatStyle = FlatStyle.Flat
            Me.FlatAppearance.BorderSize = 0
            Me.ForeColor = textColor
            Me.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
            Me.Cursor = Cursors.Hand
            Me.DoubleBuffered = True
            AddHandler Me.MouseEnter, Sub() isHover = True : Me.Invalidate()
            AddHandler Me.MouseLeave, Sub() isHover = False : Me.Invalidate()
        End Sub

        Protected Overrides Sub OnPaint(pevent As PaintEventArgs)
            Dim g As Graphics = pevent.Graphics
            g.SmoothingMode = SmoothingMode.AntiAlias
            Dim rect As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)
            Using path As GraphicsPath = RoundedRect(rect, 8)
                Using b As New SolidBrush(If(isHover, hoverColor, normalColor))
                    g.FillPath(b, path)
                End Using
            End Using

            Dim textSize As SizeF = g.MeasureString(Me.Text, Me.Font)
            Using b As New SolidBrush(textColor)
                g.DrawString(Me.Text, Me.Font, b, (Me.Width - textSize.Width) / 2, (Me.Height - textSize.Height) / 2)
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

    Private Enum InfoIconKind
        None
        Warning
    End Enum

    ''' <summary>Rounded info/warning box with optional icon and wrapped text.</summary>
    Private Class RoundedInfoBox
        Inherits Panel

        Private ReadOnly fill, border, textColor, iconColor As Color
        Private ReadOnly iconKind As InfoIconKind
        Public Property Text2 As String

        Public Sub New(fillColor As Color, borderColor As Color, txtColor As Color, iconClr As Color, kind As InfoIconKind)
            fill = fillColor : border = borderColor : textColor = txtColor : iconColor = iconClr : iconKind = kind
            Me.DoubleBuffered = True
            Me.BackColor = Color.Transparent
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

            If fill <> Color.Transparent Then
                Dim rect As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)
                Using path As GraphicsPath = RoundedRect(rect, 8)
                    Using b As New SolidBrush(fill)
                        g.FillPath(b, path)
                    End Using
                    If border <> Color.Transparent Then
                        Using p As New Pen(border, 1)
                            g.DrawPath(p, path)
                        End Using
                    End If
                End Using
            End If

            Dim textX As Integer = 14
            If iconKind = InfoIconKind.Warning Then
                Using p As New Pen(iconColor, 1.6F)
                    p.StartCap = LineCap.Round : p.EndCap = LineCap.Round
                    p.LineJoin = LineJoin.Round
                    Dim cx As Integer = 24 : Dim cy As Integer = Me.Height \ 2
                    Dim tri As Point() = {New Point(cx, cy - 8), New Point(cx - 8, cy + 7), New Point(cx + 8, cy + 7)}
                    g.DrawPolygon(p, tri)
                    g.DrawLine(p, cx, cy - 3, cx, cy + 1)
                    g.FillEllipse(New SolidBrush(iconColor), cx - 1, cy + 3, 2, 2)
                End Using
                textX = 42
            End If

            Dim font As New Font("Segoe UI", 8.75F)
            Dim textRect As New RectangleF(textX, 8, Me.Width - textX - 10, Me.Height - 16)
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
