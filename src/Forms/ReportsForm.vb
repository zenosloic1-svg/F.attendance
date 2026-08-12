Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

''' <summary>
''' Recreates the "Attendance reports" screen: left nav rail, header with
''' Export Excel / Export PDF actions, a Daily/Weekly/Monthly tab bar plus
''' department and date-range filters, three summary stat cards, a weekly
''' attendance bar chart (present vs late), a "Headcount by department"
''' donut chart with legend, and a record-detail table. Charts are drawn
''' with GDI+; no external chart libraries or image assets are required.
''' </summary>
Public Class ReportsForm
    Inherits Form

    ' ---- Palette (matches the rest of the FaceTrack forms) ----
    Private ReadOnly ColorBg As Color = Color.FromArgb(255, 11, 15, 25)
    Private ReadOnly ColorSidebar As Color = Color.FromArgb(255, 14, 18, 30)
    Private ReadOnly ColorCard As Color = Color.FromArgb(255, 19, 24, 38)
    Private ReadOnly ColorCardBorder As Color = Color.FromArgb(255, 32, 38, 54)
    Private ReadOnly ColorRowBorder As Color = Color.FromArgb(255, 26, 31, 46)
    Private ReadOnly ColorTextPrimary As Color = Color.FromArgb(255, 235, 237, 245)
    Private ReadOnly ColorTextMuted As Color = Color.FromArgb(255, 140, 148, 168)
    Private ReadOnly ColorTeal As Color = Color.FromArgb(255, 33, 214, 194)
    Private ReadOnly ColorAmber As Color = Color.FromArgb(255, 240, 173, 78)
    Private ReadOnly ColorRed As Color = Color.FromArgb(255, 224, 90, 90)
    Private ReadOnly ColorGreen As Color = Color.FromArgb(255, 70, 200, 130)
    Private ReadOnly ColorPurple As Color = Color.FromArgb(255, 150, 120, 230)
    Private ReadOnly ColorBlue As Color = Color.FromArgb(255, 90, 160, 235)
    Private ReadOnly ColorPillFillDark As Color = Color.FromArgb(255, 24, 30, 46)

    Private sidebarPanel As Panel
    Private headerPanel As Panel
    Private contentPanel As Panel
    Private tabDaily, tabWeekly, tabMonthly As Panel
    Private weeklyChart As WeeklyBarChart
    Private donutChart As DonutChart

    Public Sub New()
        Me.Text = "FaceTrack - Attendance reports"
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
                .BackColor = If(item = "Reports", Color.FromArgb(255, 24, 30, 46), ColorSidebar),
                .Tag = item,
                .Cursor = Cursors.Hand
            }
            Dim lbl As New Label With {
                .Text = item,
                .ForeColor = If(item = "Reports", ColorTeal, ColorTextMuted),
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
            .Text = "Attendance reports",
            .ForeColor = ColorTextPrimary,
            .Font = New Font("Segoe UI", 13, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(24, 12),
            .BackColor = Color.Transparent
        }
        Dim subtitle As New Label With {
            .Text = "Generate, review and export audit-ready attendance data",
            .ForeColor = ColorTextMuted,
            .Font = New Font("Segoe UI", 8.5F),
            .AutoSize = True,
            .Location = New Point(24, 38),
            .BackColor = Color.Transparent
        }
        headerPanel.Controls.Add(title)
        headerPanel.Controls.Add(subtitle)

        Dim btnExportExcel As Button = MakeGhostButton("Export Excel", 120)
        Dim btnExportPdf As RoundedButton = New RoundedButton(ColorTeal, Color.FromArgb(255, 30, 190, 172), Color.FromArgb(255, 8, 12, 20)) With {
            .Text = "Export PDF",
            .Size = New Size(110, 32)
        }
        headerPanel.Controls.Add(btnExportExcel)
        headerPanel.Controls.Add(btnExportPdf)

        AddHandler headerPanel.Resize, Sub()
                                            btnExportPdf.Location = New Point(headerPanel.Width - btnExportPdf.Width - 24, 18)
                                            btnExportExcel.Location = New Point(btnExportPdf.Left - btnExportExcel.Width - 10, 18)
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

        ' ---- Filter bar: period tabs + department + date range ----
        Dim filterBar As New Panel With {
            .Location = New Point(0, 0),
            .Size = New Size(1312, 36),
            .BackColor = ColorCard
        }
        AddHandler filterBar.Paint, Sub(s, e) DrawCardBorder(s, e)
        contentPanel.Controls.Add(filterBar)

        tabDaily = MakeTab("Daily", False)
        tabWeekly = MakeTab("Weekly", True)
        tabMonthly = MakeTab("Monthly", False)
        tabDaily.Location = New Point(8, 5)
        tabWeekly.Location = New Point(tabDaily.Right + 4, 5)
        tabMonthly.Location = New Point(tabWeekly.Right + 4, 5)
        filterBar.Controls.Add(tabDaily)
        filterBar.Controls.Add(tabWeekly)
        filterBar.Controls.Add(tabMonthly)
        AddHandler tabDaily.Click, Sub() SelectTab(tabDaily)
        AddHandler tabWeekly.Click, Sub() SelectTab(tabWeekly)
        AddHandler tabMonthly.Click, Sub() SelectTab(tabMonthly)

        Dim cmbDept As New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = ColorPillFillDark,
            .ForeColor = ColorTextPrimary,
            .Font = New Font("Segoe UI", 8.5F),
            .Size = New Size(140, 24)
        }
        cmbDept.Items.AddRange({"All departments", "IT", "Finance", "Human Resources", "Operations", "Marketing"})
        cmbDept.SelectedIndex = 0
        filterBar.Controls.Add(cmbDept)

        Dim lblDateRange As New Label With {
            .Text = "📅  26 Jul – 2 Aug 2026",
            .ForeColor = ColorTextMuted,
            .Font = New Font("Segoe UI", 8.5F),
            .AutoSize = True,
            .BackColor = ColorPillFillDark,
            .Padding = New Padding(10, 5, 10, 5)
        }
        filterBar.Controls.Add(lblDateRange)

        AddHandler filterBar.Resize, Sub()
                                          lblDateRange.Location = New Point(filterBar.Width - lblDateRange.PreferredWidth - 12, 5)
                                          cmbDept.Location = New Point(lblDateRange.Left - cmbDept.Width - 8, 5)
                                      End Sub

        ' ---- Stat cards ----
        Dim statY As Integer = 48
        Dim statCard1 = MakeStatCard("Attendance rate", "91.4%", "+7 pts vs last period", ColorGreen)
        statCard1.Location = New Point(0, statY)
        statCard1.Size = New Size(424, 66)
        contentPanel.Controls.Add(statCard1)

        Dim statCard2 = MakeStatCard("Avg check-in time", "08:06", "12 min earlier than target", ColorTextMuted)
        statCard2.Location = New Point(440, statY)
        statCard2.Size = New Size(424, 66)
        contentPanel.Controls.Add(statCard2)

        Dim statCard3 = MakeStatCard("Total work hours", "1,842", "across 47 employees", ColorTextMuted)
        statCard3.Location = New Point(880, statY)
        statCard3.Size = New Size(432, 66)
        contentPanel.Controls.Add(statCard3)

        ' ---- Weekly attendance chart ----
        Dim chartY As Integer = 126
        Dim weeklyCard = MakeCardShell("Weekly Attendance", Nothing)
        weeklyCard.Location = New Point(0, chartY)
        weeklyCard.Size = New Size(820, 220)
        contentPanel.Controls.Add(weeklyCard)

        weeklyChart = New WeeklyBarChart(ColorTeal, ColorAmber, ColorTextMuted) With {
            .Location = New Point(16, 40),
            .Size = New Size(weeklyCard.Width - 32, weeklyCard.Height - 56),
            .BackColor = ColorCard
        }
        weeklyCard.Controls.Add(weeklyChart)

        ' ---- Donut chart ----
        Dim donutCard = MakeCardShell("Headcount by department", Nothing)
        donutCard.Location = New Point(836, chartY)
        donutCard.Size = New Size(1312 - 836, 220)
        contentPanel.Controls.Add(donutCard)

        Dim donutSegments As New List(Of (Label As String, Value As Double, Color As Color)) From {
            ("IT", 14, ColorBlue), ("Operations", 17, ColorTeal),
            ("Finance", 9, ColorPurple), ("Marketing", 7, ColorGreen)
        }
        donutChart = New DonutChart(donutSegments) With {
            .Location = New Point(donutCard.Width - 170, 30),
            .Size = New Size(140, 140),
            .BackColor = ColorCard
        }
        donutCard.Controls.Add(donutChart)

        Dim legendY As Integer = 46
        For Each seg In donutSegments
            Dim dot As New Panel With {
                .Size = New Size(8, 8),
                .Location = New Point(16, legendY + 4),
                .BackColor = seg.Color
            }
            Dim lbl As New Label With {
                .Text = $"{seg.Label}   {CInt(seg.Value)}",
                .ForeColor = ColorTextMuted,
                .Font = New Font("Segoe UI", 8),
                .AutoSize = True,
                .Location = New Point(30, legendY),
                .BackColor = Color.Transparent
            }
            donutCard.Controls.Add(dot)
            donutCard.Controls.Add(lbl)
            legendY += 22
        Next

        ' ---- Record detail table ----
        Dim tableY As Integer = 356
        Dim tableCard = MakeCardShell("Record detail", "Every row is signed and traceable to a recognition event")
        tableCard.Location = New Point(0, tableY)
        tableCard.Size = New Size(1312, 300)
        contentPanel.Controls.Add(tableCard)

        Dim headerRow = BuildColumnHeader(tableCard.Width)
        headerRow.Location = New Point(0, 44)
        tableCard.Controls.Add(headerRow)

        Dim rowsPanel As New Panel With {
            .Location = New Point(0, 76),
            .Size = New Size(tableCard.Width, tableCard.Height - 76),
            .BackColor = ColorCard,
            .AutoScroll = True
        }
        tableCard.Controls.Add(rowsPanel)

        LoadRecordDetail(rowsPanel, tableCard.Width)

        AddHandler contentPanel.Resize, Sub()
                                             Dim w As Integer = Math.Max(700, contentPanel.ClientSize.Width - 48)
                                             filterBar.Width = w
                                             statCard3.Width = w - statCard3.Left
                                             donutCard.Width = w - donutCard.Left
                                             tableCard.Width = w
                                             headerRow.Width = w
                                             rowsPanel.Width = w
                                         End Sub
    End Sub

    Private Function MakeTab(text As String, isActive As Boolean) As Panel
        Dim tab As New Panel With {
            .Size = New Size(TextRenderer.MeasureText(text, New Font("Segoe UI", 8.5F)).Width + 20, 26),
            .BackColor = If(isActive, ColorPillFillDark, Color.Transparent),
            .Cursor = Cursors.Hand,
            .Tag = isActive
        }
        Dim lbl As New Label With {
            .Text = text,
            .ForeColor = If(isActive, ColorTextPrimary, ColorTextMuted),
            .Font = New Font("Segoe UI", 8.5F, If(isActive, FontStyle.Bold, FontStyle.Regular)),
            .AutoSize = True,
            .Location = New Point(10, 5),
            .BackColor = Color.Transparent
        }
        tab.Controls.Add(lbl)
        AddHandler lbl.Click, Sub() SelectTab(tab)
        Return tab
    End Function

    Private Sub SelectTab(selected As Panel)
        For Each t As Panel In New Panel() {tabDaily, tabWeekly, tabMonthly}
            t.BackColor = Color.Transparent
            Dim lbl = CType(t.Controls(0), Label)
            lbl.ForeColor = ColorTextMuted
            lbl.Font = New Font("Segoe UI", 8.5F)
        Next
        selected.BackColor = ColorPillFillDark
        Dim selLbl = CType(selected.Controls(0), Label)
        selLbl.ForeColor = ColorTextPrimary
        selLbl.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
    End Sub

    Private Function MakeStatCard(title As String, value As String, footNote As String, footColor As Color) As Panel
        Dim card As New Panel With {.BackColor = ColorCard}
        AddHandler card.Paint, Sub(s, e) DrawCardBorder(s, e)

        Dim lblTitle As New Label With {
            .Text = title, .ForeColor = ColorTextMuted, .Font = New Font("Segoe UI", 8),
            .AutoSize = True, .Location = New Point(16, 10), .BackColor = Color.Transparent
        }
        Dim lblValue As New Label With {
            .Text = value, .ForeColor = ColorTextPrimary, .Font = New Font("Segoe UI", 16, FontStyle.Bold),
            .AutoSize = True, .Location = New Point(16, 26), .BackColor = Color.Transparent
        }
        Dim lblFoot As New Label With {
            .Text = footNote, .ForeColor = footColor, .Font = New Font("Segoe UI", 7.5F),
            .AutoSize = True, .Location = New Point(16, 50), .BackColor = Color.Transparent
        }
        card.Controls.Add(lblTitle)
        card.Controls.Add(lblValue)
        card.Controls.Add(lblFoot)
        Return card
    End Function

    Private Function MakeCardShell(title As String, subtitle As String) As Panel
        Dim card As New Panel With {.BackColor = ColorCard}
        AddHandler card.Paint, Sub(s, e) DrawCardBorder(s, e)

        Dim lblTitle As New Label With {
            .Text = title, .ForeColor = ColorTextPrimary, .Font = New Font("Segoe UI", 9, FontStyle.Bold),
            .AutoSize = True, .Location = New Point(16, 12), .BackColor = Color.Transparent
        }
        card.Controls.Add(lblTitle)

        If Not String.IsNullOrEmpty(subtitle) Then
            Dim lblSub As New Label With {
                .Text = subtitle, .ForeColor = ColorTextMuted, .Font = New Font("Segoe UI", 7.75F),
                .AutoSize = True, .Location = New Point(16, 28), .BackColor = Color.Transparent
            }
            card.Controls.Add(lblSub)
        End If
        Return card
    End Function

    Private Function BuildColumnHeader(width As Integer) As Panel
        Dim header As New Panel With {
            .Size = New Size(width, 28),
            .BackColor = ColorCard
        }
        AddHandler header.Paint, Sub(s, e)
                                      Using pen As New Pen(ColorRowBorder)
                                          e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1)
                                      End Using
                                  End Sub

        Dim cols As (Text As String, X As Integer)() = {
            ("RECORD", 16), ("EMPLOYEE", 170), ("DATE", 470), ("IN", 750), ("OUT", 900), ("STATUS", 1040)
        }
        For Each c In cols
            header.Controls.Add(New Label With {
                .Text = c.Text, .ForeColor = ColorTextMuted, .Font = New Font("Segoe UI", 7.5F, FontStyle.Bold),
                .AutoSize = True, .Location = New Point(c.X, 8), .BackColor = Color.Transparent
            })
        Next
        Return header
    End Function

    Private Sub LoadRecordDetail(container As Panel, width As Integer)
        Dim rows As (RecordId As String, Employee As String, DateStr As String,
                      TimeIn As String, TimeOut As String, Status As String)() = {
            ("R-1951", "Amara Okello", "2026-08-03", "07:52", "17:04", "Present"),
            ("R-1952", "Linda Achieng", "2026-08-03", "08:01", "17:12", "Present"),
            ("R-1953", "Daniel Mwesigwa", "2026-08-03", "08:47", "—", "Late"),
            ("R-1954", "Sarah Nabirye", "2026-08-03", "07:44", "14:58", "Present"),
            ("R-1955", "Grace Adin", "2026-08-03", "09:15", "—", "Late"),
            ("R-1956", "Joseph Kato", "2026-08-03", "—", "—", "Absent")
        }

        Dim y As Integer = 0
        For Each r In rows
            Dim row As New Panel With {
                .Size = New Size(width, 34),
                .Location = New Point(0, y),
                .BackColor = ColorCard
            }
            AddHandler row.Paint, Sub(s, e)
                                      Using pen As New Pen(ColorRowBorder)
                                          e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1)
                                      End Using
                                  End Sub

            row.Controls.Add(New Label With {
                .Text = r.RecordId, .ForeColor = ColorTeal, .Font = New Font("Segoe UI", 8),
                .AutoSize = True, .Location = New Point(16, 9), .BackColor = Color.Transparent
            })
            row.Controls.Add(New Label With {
                .Text = r.Employee, .ForeColor = ColorTextPrimary, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
                .AutoSize = True, .Location = New Point(170, 9), .BackColor = Color.Transparent
            })
            row.Controls.Add(New Label With {
                .Text = r.DateStr, .ForeColor = ColorTextMuted, .Font = New Font("Segoe UI", 8),
                .AutoSize = True, .Location = New Point(470, 9), .BackColor = Color.Transparent
            })
            row.Controls.Add(New Label With {
                .Text = r.TimeIn, .ForeColor = ColorTextPrimary, .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
                .AutoSize = True, .Location = New Point(750, 9), .BackColor = Color.Transparent
            })
            row.Controls.Add(New Label With {
                .Text = r.TimeOut, .ForeColor = ColorTextMuted, .Font = New Font("Segoe UI", 8.5F),
                .AutoSize = True, .Location = New Point(900, 9), .BackColor = Color.Transparent
            })

            Dim statusColor As Color = ColorGreen
            Select Case r.Status
                Case "Present" : statusColor = ColorGreen
                Case "Late" : statusColor = ColorAmber
                Case "Absent" : statusColor = ColorRed
            End Select
            Dim statusPill = MakeDotPill(r.Status, ColorPillFillDark, statusColor)
            statusPill.Location = New Point(1040, 5)
            row.Controls.Add(statusPill)

            AddHandler row.Resize, Sub() row.Width = container.ClientSize.Width
            container.Controls.Add(row)
            y += row.Height
        Next
    End Sub

    Private Function MakeDotPill(text As String, fill As Color, dotColor As Color) As Panel
        Dim font As New Font("Segoe UI", 7.5F, FontStyle.Bold)
        Dim textWidth As Integer = TextRenderer.MeasureText(text, font).Width
        Dim pill As New Panel With {
            .Size = New Size(textWidth + 28, 22),
            .BackColor = fill
        }
        AddHandler pill.Paint, Sub(s, e)
                                   DrawPillBorder(s, e, Color.FromArgb(60, dotColor.R, dotColor.G, dotColor.B))
                                   Using b As New SolidBrush(dotColor)
                                       e.Graphics.FillEllipse(b, 9, 8, 6, 6)
                                   End Using
                               End Sub
        Dim lbl As New Label With {
            .Text = text, .ForeColor = dotColor, .Font = font,
            .AutoSize = True, .Location = New Point(20, 4), .BackColor = Color.Transparent
        }
        pill.Controls.Add(lbl)
        Return pill
    End Function

    Private Sub DrawPillBorder(sender As Object, e As PaintEventArgs, borderColor As Color)
        Dim panel = CType(sender, Panel)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, panel.Width - 1, panel.Height - 1)
        Using path As GraphicsPath = RoundedRect(rect, panel.Height \ 2)
            Using pen As New Pen(borderColor)
                e.Graphics.DrawPath(pen, path)
            End Using
        End Using
    End Sub

    Private Sub DrawCardBorder(sender As Object, e As PaintEventArgs)
        Dim panel = CType(sender, Panel)
        Using pen As New Pen(ColorCardBorder)
            e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1)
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

    ' =====================================================================
    '  Owner-drawn charts (nested so this page is a single self-contained file)
    ' =====================================================================

    ''' <summary>Grouped chart: a tall present bar plus a thin late bar under each day.</summary>
    Private Class WeeklyBarChart
        Inherits Panel

        Private ReadOnly _present, _late, _muted As Color

        Public Sub New(presentColor As Color, lateColor As Color, mutedColor As Color)
            _present = presentColor : _late = lateColor : _muted = mutedColor
            Me.DoubleBuffered = True
        End Sub

        Public Property Days As New List(Of (Label As String, Present As Integer, Late As Integer)) From {
            ("Mon", 39, 3), ("Tue", 41, 2), ("Wed", 38, 4),
            ("Thu", 40, 2), ("Fri", 37, 5), ("Sat", 22, 2)
        }

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            If Days.Count = 0 Then Return

            Dim maxVal As Integer = 1
            For Each d In Days
                maxVal = Math.Max(maxVal, d.Present)
            Next

            Dim chartBottom As Integer = Me.Height - 20
            Dim chartTop As Integer = 10
            Dim usableHeight As Integer = chartBottom - chartTop
            Dim barAreaWidth As Single = Me.Width / CSng(Days.Count)
            Dim barWidth As Single = barAreaWidth * 0.4F

            ' gridlines
            Using gridPen As New Pen(Color.FromArgb(255, 28, 34, 50))
                For i As Integer = 0 To 4
                    Dim gy As Single = chartTop + (usableHeight * i / 4.0F)
                    e.Graphics.DrawLine(gridPen, 0, gy, Me.Width, gy)
                Next
            End Using

            Using labelFont As New Font("Segoe UI", 7.5F)
                Using mutedBrush As New SolidBrush(_muted)
                    Dim x As Single = 0
                    For Each d In Days
                        Dim barX As Single = x + (barAreaWidth - barWidth) / 2
                        Dim presentH As Single = usableHeight * (d.Present / CSng(maxVal))
                        Dim lateH As Single = Math.Max(2, usableHeight * (d.Late / CSng(maxVal)) * 0.35F)

                        Using brush As New SolidBrush(_present)
                            e.Graphics.FillRectangle(brush, barX, chartBottom - presentH, barWidth, presentH)
                        End Using
                        Using brush As New SolidBrush(_late)
                            e.Graphics.FillRectangle(brush, barX, chartBottom - lateH, barWidth, lateH)
                        End Using

                        Dim labelSize = e.Graphics.MeasureString(d.Label, labelFont)
                        e.Graphics.DrawString(d.Label, labelFont, mutedBrush,
                            x + (barAreaWidth - labelSize.Width) / 2, chartBottom + 4)
                        x += barAreaWidth
                    Next
                End Using
            End Using
        End Sub
    End Class

    ''' <summary>Simple donut/ring chart built from GraphicsPath pie slices with a hollow center.</summary>
    Private Class DonutChart
        Inherits Panel

        Private ReadOnly segments As List(Of (Label As String, Value As Double, Color As Color))

        Public Sub New(data As List(Of (Label As String, Value As Double, Color As Color)))
            segments = data
            Me.DoubleBuffered = True
        End Sub

        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            If segments.Count = 0 Then Return

            Dim total As Double = 0
            For Each s In segments
                total += s.Value
            Next
            If total <= 0 Then Return

            Dim outerRect As New Rectangle(2, 2, Me.Width - 4, Me.Height - 4)
            Dim startAngle As Single = -90

            For Each s In segments
                Dim sweep As Single = CSng(360.0 * (s.Value / total))
                Using brush As New SolidBrush(s.Color)
                    e.Graphics.FillPie(brush, outerRect, startAngle, sweep)
                End Using
                startAngle += sweep
            Next

            ' hollow center to create the donut effect
            Dim holeMargin As Integer = CInt(Me.Width * 0.32)
            Dim holeRect As New Rectangle(holeMargin, holeMargin, Me.Width - holeMargin * 2, Me.Height - holeMargin * 2)
            Using bgBrush As New SolidBrush(Me.BackColor)
                e.Graphics.FillEllipse(bgBrush, holeRect)
            End Using
        End Sub
    End Class

    ''' <summary>Flat, rounded, teal call-to-action button (shared visual style).</summary>
    Private Class RoundedButton
        Inherits Button

        Private ReadOnly normalColor, hoverColor, textColor As Color
        Private isHover As Boolean = False

        Public Sub New(normal As Color, hover As Color, txtColor As Color)
            normalColor = normal : hoverColor = hover : textColor = txtColor
            Me.FlatStyle = FlatStyle.Flat
            Me.FlatAppearance.BorderSize = 0
            Me.ForeColor = textColor
            Me.Font = New Font("Segoe UI", 9, FontStyle.Bold)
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

End Class
