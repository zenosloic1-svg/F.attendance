Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

''' <summary>
''' Recreates the "Good morning, Console" attendance dashboard: left nav rail,
''' top header with export/open-gate actions, four stat cards, a weekly
''' attendance stacked-bar chart, a monthly punctuality trend chart, and a
''' today's recognition log table. Charts are hand-drawn with GDI+; no image
''' assets or third-party chart libraries are required.
''' </summary>
Public Class DashboardForm
    Inherits Form

    ' ---- Palette (matches LoginForm/SplashForm dark theme) ----
    Private ReadOnly ColorBg As Color = Color.FromArgb(255, 11, 15, 25)
    Private ReadOnly ColorSidebar As Color = Color.FromArgb(255, 14, 18, 30)
    Private ReadOnly ColorCard As Color = Color.FromArgb(255, 19, 24, 38)
    Private ReadOnly ColorCardBorder As Color = Color.FromArgb(255, 32, 38, 54)
    Private ReadOnly ColorTextPrimary As Color = Color.FromArgb(255, 235, 237, 245)
    Private ReadOnly ColorTextMuted As Color = Color.FromArgb(255, 140, 148, 168)
    Private ReadOnly ColorTeal As Color = Color.FromArgb(255, 33, 214, 194)
    Private ReadOnly ColorAmber As Color = Color.FromArgb(255, 240, 173, 78)
    Private ReadOnly ColorRed As Color = Color.FromArgb(255, 224, 90, 90)
    Private ReadOnly ColorPurple As Color = Color.FromArgb(255, 150, 120, 230)
    Private ReadOnly ColorGreen As Color = Color.FromArgb(255, 70, 200, 130)

    Private sidebarPanel As Panel
    Private headerPanel As Panel
    Private contentPanel As Panel
    Private weeklyChart As WeeklyAttendanceChart
    Private punctualityChart As PunctualityLineChart
    Private recognitionGrid As DataGridView

    Public Sub New()
        Me.Text = "FaceTrack - Attendance Console"
        Me.ClientSize = New Size(1360, 820)
        Me.MinimumSize = New Size(1100, 640)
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
                .BackColor = If(item = "Dashboard", Color.FromArgb(255, 24, 30, 46), ColorSidebar),
                .Tag = item,
                .Cursor = Cursors.Hand
            }
            Dim lbl As New Label With {
                .Text = item,
                .ForeColor = If(item = "Dashboard", ColorTeal, ColorTextMuted),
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
            .Text = "Good morning, Console",
            .ForeColor = ColorTextPrimary,
            .Font = New Font("Segoe UI", 13, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(24, 12),
            .BackColor = Color.Transparent
        }
        Dim subtitle As New Label With {
            .Text = $"{DateTime.Today:dddd, d MMMM yyyy} · Gate A camera streaming",
            .ForeColor = ColorTextMuted,
            .Font = New Font("Segoe UI", 8.5F),
            .AutoSize = True,
            .Location = New Point(24, 38),
            .BackColor = Color.Transparent
        }
        headerPanel.Controls.Add(title)
        headerPanel.Controls.Add(subtitle)

        Dim btnExport As Button = MakeGhostButton("Export day", 110)
        Dim btnOpenGate As Button = MakePrimaryButton("Open Gate", 100)
        headerPanel.Controls.Add(btnExport)
        headerPanel.Controls.Add(btnOpenGate)

        AddHandler headerPanel.Resize, Sub()
                                            btnOpenGate.Location = New Point(headerPanel.Width - btnOpenGate.Width - 24, 18)
                                            btnExport.Location = New Point(btnOpenGate.Left - btnExport.Width - 10, 18)
                                        End Sub
    End Sub

    Private Function MakeGhostButton(text As String, width As Integer) As Button
        Dim btn As New Button With {
            .Text = text,
            .Size = New Size(width, 32),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = ColorCard,
            .ForeColor = ColorTextPrimary,
            .Font = New Font("Segoe UI", 9),
            .Cursor = Cursors.Hand
        }
        btn.FlatAppearance.BorderColor = ColorCardBorder
        btn.FlatAppearance.BorderSize = 1
        Return btn
    End Function

    Private Function MakePrimaryButton(text As String, width As Integer) As Button
        Dim btn As New Button With {
            .Text = text,
            .Size = New Size(width, 32),
            .FlatStyle = FlatStyle.Flat,
            .BackColor = ColorTeal,
            .ForeColor = Color.FromArgb(255, 8, 12, 20),
            .Font = New Font("Segoe UI", 9, FontStyle.Bold),
            .Cursor = Cursors.Hand
        }
        btn.FlatAppearance.BorderSize = 0
        Return btn
    End Function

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

        ' ---- Stat cards ----
        Dim cardData As (Title As String, Value As String, Foot As String, FootColor As Color)() = {
            ("Total employees", "47", "+3 this month", ColorTextMuted),
            ("Present today", "38", "80.9% of staff", ColorGreen),
            ("Late arrivals", "6", "avg 22 min", ColorAmber),
            ("Absent", "3", "1 on approved leave", ColorRed)
        }
        Dim cardWidth As Integer = 305
        Dim gap As Integer = 16
        For i As Integer = 0 To cardData.Length - 1
            Dim c = cardData(i)
            Dim card = MakeStatCard(c.Title, c.Value, c.Foot, c.FootColor)
            card.Location = New Point(i * (cardWidth + gap), 10)
            card.Size = New Size(cardWidth, 90)
            contentPanel.Controls.Add(card)
        Next

        ' ---- Weekly attendance chart ----
        Dim weeklyCard = MakeCardShell("Weekly attendance breakdown", "Present vs late vs absent, this week")
        weeklyCard.Location = New Point(0, 116)
        weeklyCard.Size = New Size(830, 260)
        contentPanel.Controls.Add(weeklyCard)

        weeklyChart = New WeeklyAttendanceChart(ColorTeal, ColorAmber, ColorPurple, ColorTextMuted) With {
            .Location = New Point(16, 56),
            .Size = New Size(weeklyCard.Width - 32, weeklyCard.Height - 72),
            .BackColor = ColorCard
        }
        weeklyCard.Controls.Add(weeklyChart)

        ' ---- Punctuality chart ----
        Dim punctualityCard = MakeCardShell("Monthly punctuality rate", "Share of on-time check-ins")
        punctualityCard.Location = New Point(846, 116)
        punctualityCard.Size = New Size(cardWidth * 4 + gap * 3 - 830, 260)
        contentPanel.Controls.Add(punctualityCard)

        punctualityChart = New PunctualityLineChart(ColorTeal, ColorTextMuted) With {
            .Location = New Point(16, 56),
            .Size = New Size(punctualityCard.Width - 32, 120),
            .BackColor = ColorCard
        }
        punctualityCard.Controls.Add(punctualityChart)

        Dim logEntries As String() = {
            "09:32:12  Face match — Grace Adin (99.3%)",
            "09:41:34  Exported weekly report (5:00)",
            "09:47:01  Face match — Daniel Musangwa (99.6%)"
        }
        Dim ly As Integer = 190
        For Each entry As String In logEntries
            Dim lbl As New Label With {
                .Text = entry,
                .ForeColor = ColorTextMuted,
                .Font = New Font("Segoe UI", 8),
                .AutoSize = True,
                .Location = New Point(16, ly),
                .BackColor = Color.Transparent
            }
            punctualityCard.Controls.Add(lbl)
            ly += 16
        Next
        Dim viewAll As New LinkLabel With {
            .Text = "View audit log →",
            .LinkColor = ColorTeal,
            .ActiveLinkColor = ColorTeal,
            .AutoSize = True,
            .Location = New Point(16, ly + 4),
            .Font = New Font("Segoe UI", 8),
            .BackColor = Color.Transparent
        }
        punctualityCard.Controls.Add(viewAll)

        ' ---- Recognition log table ----
        Dim tableCard = MakeCardShell("Today's recognition log", "Auto-recorded from the entrance feed")
        tableCard.Location = New Point(0, 392)
        tableCard.Size = New Size(cardWidth * 4 + gap * 3, 330)
        contentPanel.Controls.Add(tableCard)

        Dim fullReport As New LinkLabel With {
            .Text = "Full report",
            .LinkColor = ColorTeal,
            .ActiveLinkColor = ColorTeal,
            .AutoSize = True,
            .Location = New Point(tableCard.Width - 90, 14),
            .Font = New Font("Segoe UI", 8.5F),
            .BackColor = Color.Transparent
        }
        tableCard.Controls.Add(fullReport)

        recognitionGrid = BuildRecognitionGrid()
        recognitionGrid.Location = New Point(16, 52)
        recognitionGrid.Size = New Size(tableCard.Width - 32, tableCard.Height - 68)
        recognitionGrid.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
        tableCard.Controls.Add(recognitionGrid)

        LoadRecognitionData()
    End Sub

    ' ---- Stat card factory ----
    Private Function MakeStatCard(title As String, value As String, footNote As String, footColor As Color) As Panel
        Dim card As New Panel With {.BackColor = ColorCard}
        AddHandler card.Paint, Sub(sender, e) DrawCardBorder(sender, e)

        Dim lblTitle As New Label With {
            .Text = title, .ForeColor = ColorTextMuted, .Font = New Font("Segoe UI", 8.5F),
            .AutoSize = True, .Location = New Point(16, 14), .BackColor = Color.Transparent
        }
        Dim lblValue As New Label With {
            .Text = value, .ForeColor = ColorTextPrimary, .Font = New Font("Segoe UI", 20, FontStyle.Bold),
            .AutoSize = True, .Location = New Point(16, 34), .BackColor = Color.Transparent
        }
        Dim lblFoot As New Label With {
            .Text = footNote, .ForeColor = footColor, .Font = New Font("Segoe UI", 8),
            .AutoSize = True, .Location = New Point(16, 68), .BackColor = Color.Transparent
        }
        card.Controls.Add(lblTitle)
        card.Controls.Add(lblValue)
        card.Controls.Add(lblFoot)
        Return card
    End Function

    Private Function MakeCardShell(title As String, subtitle As String) As Panel
        Dim card As New Panel With {.BackColor = ColorCard}
        AddHandler card.Paint, Sub(sender, e) DrawCardBorder(sender, e)

        Dim lblTitle As New Label With {
            .Text = title, .ForeColor = ColorTextPrimary, .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .AutoSize = True, .Location = New Point(16, 12), .BackColor = Color.Transparent
        }
        Dim lblSub As New Label With {
            .Text = subtitle, .ForeColor = ColorTextMuted, .Font = New Font("Segoe UI", 8),
            .AutoSize = True, .Location = New Point(16, 32), .BackColor = Color.Transparent
        }
        card.Controls.Add(lblTitle)
        card.Controls.Add(lblSub)
        Return card
    End Function

    Private Sub DrawCardBorder(sender As Object, e As PaintEventArgs)
        Dim panel = CType(sender, Panel)
        Using pen As New Pen(ColorCardBorder)
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1)
        End Using
    End Sub

    ' ---- Recognition log grid ----
    Private Function BuildRecognitionGrid() As DataGridView
        Dim grid As New DataGridView With {
            .BackgroundColor = ColorCard,
            .BorderStyle = BorderStyle.None,
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            .ColumnHeadersHeight = 32,
            .RowHeadersVisible = False,
            .AllowUserToAddRows = False,
            .AllowUserToResizeRows = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .ReadOnly = True,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .RowTemplate = New DataGridViewRow With {.Height = 40},
            .CellBorderStyle = DataGridViewCellBorderStyle.None,
            .GridColor = ColorCardBorder,
            .EnableHeadersVisualStyles = False
        }

        grid.ColumnHeadersDefaultCellStyle.BackColor = ColorCard
        grid.ColumnHeadersDefaultCellStyle.ForeColor = ColorTextMuted
        grid.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 8, FontStyle.Bold)
        grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft

        grid.DefaultCellStyle.BackColor = ColorCard
        grid.DefaultCellStyle.ForeColor = ColorTextPrimary
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 26, 32, 48)
        grid.DefaultCellStyle.SelectionForeColor = ColorTextPrimary
        grid.DefaultCellStyle.Font = New Font("Segoe UI", 8.5F)

        grid.Columns.Add("Employee", "EMPLOYEE")
        grid.Columns.Add("Department", "DEPARTMENT")
        grid.Columns.Add("CheckIn", "CHECK IN")
        grid.Columns.Add("CheckOut", "CHECK OUT")
        grid.Columns.Add("Match", "MATCH")
        grid.Columns.Add("Status", "STATUS")

        Return grid
    End Function

    Private Sub LoadRecognitionData()
        Dim rows As (Name As String, EmpNo As String, Dept As String, CheckIn As String,
                      CheckOut As String, Match As String, Status As String)() = {
            ("Amara Okafor", "EMP - 2023", "IT", "07:52", "17:04", "98.4%", "Present"),
            ("Linda Achieng", "EMP - 1926", "IT", "08:01", "17:12", "97.1%", "Present"),
            ("Daniel Musangwa", "EMP - 1044", "Finance", "08:47", "—", "95.8%", "Late"),
            ("Sarah Nabirye", "EMP - 1944", "Human Resources", "07:44", "14:58", "99%", "Present"),
            ("Grace Adin", "EMP - 1944", "Marketing", "09:25", "—", "93.2%", "Late"),
            ("Joseph Kato", "EMP - 1945", "Operations", "—", "—", "—", "Absent")
        }

        For Each r In rows
            Dim idx = recognitionGrid.Rows.Add(
                $"{r.Name}{vbCrLf}{r.EmpNo}", r.Dept, r.CheckIn, r.CheckOut, r.Match, r.Status)
            Dim statusCell = recognitionGrid.Rows(idx).Cells("Status")
            Select Case r.Status
                Case "Present" : statusCell.Style.ForeColor = ColorGreen
                Case "Late" : statusCell.Style.ForeColor = ColorAmber
                Case "Absent" : statusCell.Style.ForeColor = ColorRed
            End Select
        Next
    End Sub

    ' =====================================================================
    '  Owner-drawn charts (nested so this page is a single self-contained file)
    ' =====================================================================

    ''' <summary>Stacked bar chart: Present (teal) + Late (amber) + Absent (purple), per day.</summary>
    Private Class WeeklyAttendanceChart
        Inherits Panel

        Private ReadOnly _present, _late, _absent, _muted As Color

        Public Sub New(presentColor As Color, lateColor As Color, absentColor As Color, mutedColor As Color)
            _present = presentColor : _late = lateColor : _absent = absentColor : _muted = mutedColor
            Me.DoubleBuffered = True
        End Sub

        Public Property Days As New List(Of (Label As String, Present As Integer, Late As Integer, Absent As Integer)) From {
            ("Mon", 39, 5, 3), ("Tue", 41, 4, 2), ("Wed", 38, 6, 3),
            ("Thu", 40, 4, 3), ("Fri", 37, 6, 4), ("Sat", 22, 3, 2)
        }

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            If Days.Count = 0 Then Return

            Dim maxTotal As Integer = 1
            For Each d In Days
                maxTotal = Math.Max(maxTotal, d.Present + d.Late + d.Absent)
            Next

            Dim chartBottom As Integer = Me.Height - 22
            Dim chartTop As Integer = 10
            Dim usableHeight As Integer = chartBottom - chartTop
            Dim barAreaWidth As Single = Me.Width / CSng(Days.Count)
            Dim barWidth As Single = barAreaWidth * 0.45F

            Using labelFont As New Font("Segoe UI", 8)
                Using mutedBrush As New SolidBrush(_muted)
                    Dim x As Single = 0
                    For Each d In Days
                        Dim barX As Single = x + (barAreaWidth - barWidth) / 2
                        Dim presentH As Single = usableHeight * (d.Present / CSng(maxTotal))
                        Dim lateH As Single = usableHeight * (d.Late / CSng(maxTotal))
                        Dim absentH As Single = usableHeight * (d.Absent / CSng(maxTotal))
                        Dim curY As Single = chartBottom

                        DrawSegment(e.Graphics, barX, curY, barWidth, presentH, _present) : curY -= presentH
                        DrawSegment(e.Graphics, barX, curY, barWidth, lateH, _late) : curY -= lateH
                        DrawSegment(e.Graphics, barX, curY, barWidth, absentH, _absent)

                        Dim labelSize = e.Graphics.MeasureString(d.Label, labelFont)
                        e.Graphics.DrawString(d.Label, labelFont, mutedBrush,
                            x + (barAreaWidth - labelSize.Width) / 2, chartBottom + 4)
                        x += barAreaWidth
                    Next
                End Using
            End Using
        End Sub

        Private Sub DrawSegment(g As Graphics, x As Single, bottomY As Single, w As Single, h As Single, color As Color)
            If h <= 0 Then Return
            Using brush As New SolidBrush(color)
                g.FillRectangle(brush, x, bottomY - h, w, h)
            End Using
        End Sub
    End Class

    ''' <summary>Smoothed area/line chart replicating the punctuality trend.</summary>
    Private Class PunctualityLineChart
        Inherits Panel

        Private ReadOnly _lineColor, _mutedColor As Color

        Public Sub New(lineColor As Color, mutedColor As Color)
            _lineColor = lineColor : _mutedColor = mutedColor
            Me.DoubleBuffered = True
        End Sub

        Public Property Values As New List(Of Double) From {88, 90, 87, 91, 93, 89, 92, 95, 94, 96, 93, 97}
        Public Property XAxisLabels As New List(Of String) From {"W1", "W2", "W3"}

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            If Values.Count < 2 Then Return

            Dim top As Integer = 6
            Dim bottom As Integer = Me.Height - 18
            Dim usableHeight As Integer = bottom - top
            Dim usableWidth As Integer = Me.Width - 4
            Dim minVal As Double = 0
            Dim maxVal As Double = 100

            Dim points As New List(Of PointF)
            For i As Integer = 0 To Values.Count - 1
                Dim px As Single = 2 + (usableWidth * (i / CSng(Values.Count - 1)))
                Dim ratio As Single = CSng((Values(i) - minVal) / (maxVal - minVal))
                Dim py As Single = bottom - (usableHeight * ratio)
                points.Add(New PointF(px, py))
            Next

            Using areaPath As New GraphicsPath()
                areaPath.AddCurve(points.ToArray(), 0.4F)
                areaPath.AddLine(points(points.Count - 1), New PointF(points(points.Count - 1).X, bottom))
                areaPath.AddLine(New PointF(points(points.Count - 1).X, bottom), New PointF(points(0).X, bottom))
                areaPath.CloseFigure()

                Using gradientBrush As New LinearGradientBrush(
                    New Point(0, top), New Point(0, bottom),
                    Color.FromArgb(110, _lineColor.R, _lineColor.G, _lineColor.B),
                    Color.FromArgb(0, _lineColor.R, _lineColor.G, _lineColor.B))
                    e.Graphics.FillPath(gradientBrush, areaPath)
                End Using
            End Using

            Using pen As New Pen(_lineColor, 2.2F)
                pen.LineJoin = LineJoin.Round
                e.Graphics.DrawCurve(pen, points.ToArray(), 0.4F)
            End Using

            Using font As New Font("Segoe UI", 7.5F)
                Using brush As New SolidBrush(_mutedColor)
                    For i As Integer = 0 To XAxisLabels.Count - 1
                        Dim lx As Single = usableWidth * (i / CSng(Math.Max(1, XAxisLabels.Count - 1)))
                        e.Graphics.DrawString(XAxisLabels(i), font, brush, lx, bottom + 2)
                    Next
                End Using
            End Using
        End Sub
    End Class

End Class
