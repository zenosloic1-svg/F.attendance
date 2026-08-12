Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

''' <summary>
''' Recreates the "Employees" screen: left nav rail, header with a
''' "Register employee" action, a search bar + department filter, and a
''' row-based employee table (avatar, role, department, face-template
''' status pill, active/suspended/not-enrolled status pill, and action
''' icons for camera / edit / delete). Rows are hand-built panels so the
''' pill and icon styling matches the reference exactly; no external image
''' assets or grid libraries are required.
''' </summary>
Public Class EmployeesForm
    Inherits Form

    ' ---- Palette (matches DashboardForm/LiveRecognitionForm/LoginForm theme) ----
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
    Private ReadOnly ColorGrayBadge As Color = Color.FromArgb(255, 90, 98, 118)
    Private ReadOnly ColorInputFill As Color = Color.FromArgb(255, 16, 22, 25)
    Private ReadOnly ColorPillFillDark As Color = Color.FromArgb(255, 24, 30, 46)

    Private sidebarPanel As Panel
    Private headerPanel As Panel
    Private contentPanel As Panel
    Private tableCard As Panel
    Private rowsPanel As Panel
    Private txtSearch As TextBox
    Private cmbDepartment As ComboBox
    Private lblRecordCount As Label

    Private ReadOnly AllEmployees As New List(Of EmployeeRow) From {
        New EmployeeRow("AO", "Amara Okello", "EMP-1842", "Systems Analyst", "IT", "24 samples", True, "Active"),
        New EmployeeRow("DM", "Daniel Mwesigwa", "EMP-1843", "Accountant", "Finance", "18 samples", True, "Active"),
        New EmployeeRow("SN", "Sarah Nabirye", "EMP-1844", "HR Officer", "Human Resources", "21 samples", True, "Active"),
        New EmployeeRow("JK", "Joseph Kato", "EMP-1845", "Security Lead", "Operations", "Not enrolled", False, "Active"),
        New EmployeeRow("GA", "Grace Atim", "EMP-1846", "Marketing Exec", "Marketing", "20 samples", True, "Active"),
        New EmployeeRow("PS", "Peter Ssemwanga", "EMP-1847", "Warehouse Sup.", "Operations", "16 samples", True, "Suspended"),
        New EmployeeRow("LA", "Linda Achieng", "EMP-1848", "UI Designer", "IT", "26 samples", True, "Active"),
        New EmployeeRow("MT", "Moses Tumusiime", "EMP-1849", "Procurement", "Finance", "Not enrolled", False, "Active")
    }

    Public Sub New()
        Me.Text = "FaceTrack - Employees"
        Me.ClientSize = New Size(1360, 545)
        Me.MinimumSize = New Size(1100, 500)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = ColorBg
        Me.Font = New Font("Segoe UI", 9)
        Me.DoubleBuffered = True

        BuildSidebar()
        BuildHeader()
        BuildContent()
        RenderRows(AllEmployees)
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
                .BackColor = If(item = "Employees", Color.FromArgb(255, 24, 30, 46), ColorSidebar),
                .Tag = item,
                .Cursor = Cursors.Hand
            }
            Dim lbl As New Label With {
                .Text = item,
                .ForeColor = If(item = "Employees", ColorTeal, ColorTextMuted),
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

        Dim onlineDot As New Label With {
            .Text = "●  Camera node online · Gate A",
            .ForeColor = ColorTeal,
            .Font = New Font("Segoe UI", 7.5F),
            .AutoSize = True,
            .Location = New Point(16, -6),
            .BackColor = Color.Transparent
        }
        sidebarPanel.Controls.Add(onlineDot)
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
            .Text = "Employees",
            .ForeColor = ColorTextPrimary,
            .Font = New Font("Segoe UI", 13, FontStyle.Bold),
            .AutoSize = True,
            .Location = New Point(24, 12),
            .BackColor = Color.Transparent
        }
        lblRecordCount = New Label With {
            .Text = "8 records · 6 face templates enrolled",
            .ForeColor = ColorTextMuted,
            .Font = New Font("Segoe UI", 8.5F),
            .AutoSize = True,
            .Location = New Point(24, 38),
            .BackColor = Color.Transparent
        }
        headerPanel.Controls.Add(title)
        headerPanel.Controls.Add(lblRecordCount)

        Dim btnRegister As New RoundedButton(ColorTeal, Color.FromArgb(255, 30, 190, 172), Color.FromArgb(255, 8, 12, 20)) With {
            .Text = "＋  Register employee",
            .Size = New Size(170, 34)
        }
        AddHandler btnRegister.Click, AddressOf BtnRegister_Click
        headerPanel.Controls.Add(btnRegister)

        AddHandler headerPanel.Resize, Sub()
                                            btnRegister.Location = New Point(headerPanel.Width - btnRegister.Width - 24, 18)
                                        End Sub
    End Sub

    Private Sub BtnRegister_Click(sender As Object, e As EventArgs)
        MessageBox.Show(Me, "Open the employee registration / face-enrollment wizard.",
                         "FaceTrack", MessageBoxButtons.OK, MessageBoxIcon.Information)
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

        ' ---- Search + filter bar ----
        Dim searchBar As New Panel With {
            .Location = New Point(0, 0),
            .Size = New Size(1160, 40),
            .BackColor = ColorCard
        }
        AddHandler searchBar.Paint, Sub(s, e) DrawCardBorder(s, e)
        contentPanel.Controls.Add(searchBar)

        Dim lblSearchIcon As New Label With {
            .Text = ChrW(&H1F50D),
            .ForeColor = ColorTextMuted,
            .Font = New Font("Segoe UI", 9),
            .AutoSize = True,
            .Location = New Point(12, 10),
            .BackColor = Color.Transparent
        }
        searchBar.Controls.Add(lblSearchIcon)

        txtSearch = New TextBox With {
            .BorderStyle = BorderStyle.None,
            .BackColor = ColorCard,
            .ForeColor = ColorTextPrimary,
            .Font = New Font("Segoe UI", 9.5F),
            .Location = New Point(36, 11),
            .Width = 900
        }
        SetPlaceholder(txtSearch, "Search by name or staff ID...")
        AddHandler txtSearch.TextChanged, AddressOf FilterChanged
        searchBar.Controls.Add(txtSearch)

        cmbDepartment = New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .FlatStyle = FlatStyle.Flat,
            .BackColor = ColorPillFillDark,
            .ForeColor = ColorTextPrimary,
            .Font = New Font("Segoe UI", 9),
            .Size = New Size(160, 26)
        }
        cmbDepartment.Items.AddRange({"All departments", "IT", "Finance", "Human Resources", "Operations", "Marketing"})
        cmbDepartment.SelectedIndex = 0
        AddHandler cmbDepartment.SelectedIndexChanged, AddressOf FilterChanged
        searchBar.Controls.Add(cmbDepartment)

        AddHandler searchBar.Resize, Sub()
                                          cmbDepartment.Location = New Point(searchBar.Width - cmbDepartment.Width - 8, 6)
                                          txtSearch.Width = cmbDepartment.Left - 50
                                      End Sub

        ' ---- Table card ----
        tableCard = New Panel With {
            .Location = New Point(0, 56),
            .Size = New Size(1312, 460),
            .BackColor = ColorCard
        }
        AddHandler tableCard.Paint, Sub(s, e) DrawCardBorder(s, e)
        contentPanel.Controls.Add(tableCard)

        Dim headerRow As Panel = BuildColumnHeader(tableCard.Width)
        headerRow.Location = New Point(0, 0)
        tableCard.Controls.Add(headerRow)

        rowsPanel = New Panel With {
            .Location = New Point(0, 40),
            .Size = New Size(tableCard.Width, tableCard.Height - 40),
            .BackColor = ColorCard,
            .AutoScroll = True
        }
        tableCard.Controls.Add(rowsPanel)

        AddHandler contentPanel.Resize, Sub()
                                             searchBar.Width = Math.Max(600, contentPanel.ClientSize.Width - 48)
                                             tableCard.Width = Math.Max(700, contentPanel.ClientSize.Width - 48)
                                             headerRow.Width = tableCard.Width
                                             rowsPanel.Width = tableCard.Width
                                             For Each ctrl As Control In rowsPanel.Controls
                                                 ctrl.Width = rowsPanel.ClientSize.Width
                                             Next
                                         End Sub
    End Sub

    Private Sub SetPlaceholder(box As TextBox, placeholder As String)
        box.Text = placeholder
        box.ForeColor = ColorTextMuted
        box.Tag = placeholder
        AddHandler box.GotFocus, Sub()
                                      If box.Text = placeholder Then
                                          box.Text = ""
                                          box.ForeColor = ColorTextPrimary
                                      End If
                                  End Sub
        AddHandler box.LostFocus, Sub()
                                       If box.Text = "" Then
                                           box.Text = placeholder
                                           box.ForeColor = ColorTextMuted
                                       End If
                                   End Sub
    End Sub

    Private Function BuildColumnHeader(width As Integer) As Panel
        Dim header As New Panel With {
            .Size = New Size(width, 40),
            .BackColor = ColorCard
        }
        AddHandler header.Paint, Sub(s, e)
                                      Using pen As New Pen(ColorRowBorder)
                                          e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1)
                                      End Using
                                  End Sub

        Dim cols As (Text As String, X As Integer)() = {
            ("EMPLOYEE", 16), ("ROLE", 400), ("DEPARTMENT", 620), ("FACE TEMPLATE", 800), ("STATUS", 970)
        }
        For Each c In cols
            header.Controls.Add(New Label With {
                .Text = c.Text, .ForeColor = ColorTextMuted, .Font = New Font("Segoe UI", 7.5F, FontStyle.Bold),
                .AutoSize = True, .Location = New Point(c.X, 14), .BackColor = Color.Transparent
            })
        Next
        Dim lblActions As New Label With {
            .Text = "ACTIONS", .ForeColor = ColorTextMuted, .Font = New Font("Segoe UI", 7.5F, FontStyle.Bold),
            .AutoSize = True, .BackColor = Color.Transparent
        }
        lblActions.Location = New Point(width - lblActions.PreferredWidth - 20, 14)
        header.Controls.Add(lblActions)
        Return header
    End Function

    Private Sub FilterChanged(sender As Object, e As EventArgs)
        Dim searchText As String = If(txtSearch.Text = CStr(txtSearch.Tag), "", txtSearch.Text.Trim().ToLowerInvariant())
        Dim dept As String = If(cmbDepartment.SelectedItem IsNot Nothing, cmbDepartment.SelectedItem.ToString(), "All departments")

        Dim filtered = AllEmployees.FindAll(Function(emp)
                                                 Dim matchesSearch = String.IsNullOrEmpty(searchText) OrElse
                                                     emp.Name.ToLowerInvariant().Contains(searchText) OrElse
                                                     emp.StaffId.ToLowerInvariant().Contains(searchText)
                                                 Dim matchesDept = dept = "All departments" OrElse emp.Department = dept
                                                 Return matchesSearch AndAlso matchesDept
                                             End Function)
        RenderRows(filtered)
    End Sub

    ' ---- Row rendering ----
    Private Sub RenderRows(employees As List(Of EmployeeRow))
        rowsPanel.Controls.Clear()
        Dim y As Integer = 0
        For Each emp As EmployeeRow In employees
            Dim row As Panel = BuildEmployeeRow(emp, rowsPanel.ClientSize.Width)
            row.Location = New Point(0, y)
            rowsPanel.Controls.Add(row)
            y += row.Height
        Next

        Dim enrolledCount As Integer = AllEmployees.FindAll(Function(x) x.HasFaceTemplate).Count
        lblRecordCount.Text = $"{AllEmployees.Count} records · {enrolledCount} face templates enrolled"
    End Sub

    Private Function BuildEmployeeRow(emp As EmployeeRow, width As Integer) As Panel
        Dim row As New Panel With {
            .Size = New Size(width, 58),
            .BackColor = ColorCard
        }
        AddHandler row.Paint, Sub(s, e)
                                  Using pen As New Pen(ColorRowBorder)
                                      e.Graphics.DrawLine(pen, 0, row.Height - 1, row.Width, row.Height - 1)
                                  End Using
                              End Sub

        ' Avatar
        Dim avatar As New Label With {
            .Text = emp.Initials,
            .ForeColor = Color.White,
            .BackColor = ColorTeal,
            .Size = New Size(30, 30),
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 8.5F, FontStyle.Bold),
            .Location = New Point(16, 14)
        }
        row.Controls.Add(avatar)

        Dim lblName As New Label With {
            .Text = emp.Name, .ForeColor = ColorTextPrimary, .Font = New Font("Segoe UI", 9, FontStyle.Bold),
            .AutoSize = True, .Location = New Point(56, 12), .BackColor = Color.Transparent
        }
        Dim lblId As New Label With {
            .Text = emp.StaffId, .ForeColor = ColorTextMuted, .Font = New Font("Segoe UI", 7.5F),
            .AutoSize = True, .Location = New Point(56, 30), .BackColor = Color.Transparent
        }
        row.Controls.Add(lblName)
        row.Controls.Add(lblId)

        Dim lblRole As New Label With {
            .Text = emp.Role, .ForeColor = ColorTextPrimary, .Font = New Font("Segoe UI", 8.75F),
            .AutoSize = True, .Location = New Point(400, 20), .BackColor = Color.Transparent
        }
        row.Controls.Add(lblRole)

        Dim lblDept As New Label With {
            .Text = emp.Department, .ForeColor = ColorTeal, .Font = New Font("Segoe UI", 8.75F),
            .AutoSize = True, .Location = New Point(620, 20), .BackColor = Color.Transparent
        }
        row.Controls.Add(lblDept)

        ' Face template pill
        Dim templatePill As Panel = If(emp.HasFaceTemplate,
            MakePill(ChrW(&H2713) & " " & emp.FaceTemplateLabel, ColorPillFillDark, ColorGreen),
            MakePill(ChrW(&H26A0) & " " & emp.FaceTemplateLabel, Color.FromArgb(255, 40, 30, 16), ColorAmber))
        templatePill.Location = New Point(800, 14)
        row.Controls.Add(templatePill)

        ' Status pill
        Dim statusColor As Color = ColorGreen
        Select Case emp.Status
            Case "Active" : statusColor = ColorGreen
            Case "Suspended" : statusColor = ColorGrayBadge
            Case Else : statusColor = ColorRed
        End Select
        Dim statusPill As Panel = MakeDotPill(emp.Status, ColorPillFillDark, statusColor)
        statusPill.Location = New Point(970, 14)
        row.Controls.Add(statusPill)

        ' Action icons
        Dim btnCamera = MakeIconButton(ChrW(&H1F4F7), ColorTextMuted)
        Dim btnEdit = MakeIconButton(ChrW(&H270E), ColorTextMuted)
        Dim btnDelete = MakeIconButton(ChrW(&H1F5D1), ColorRed)
        row.Controls.Add(btnCamera)
        row.Controls.Add(btnEdit)
        row.Controls.Add(btnDelete)

        AddHandler btnCamera.Click, Sub() MessageBox.Show(Me, $"Re-capture face samples for {emp.Name}.", "FaceTrack")
        AddHandler btnEdit.Click, Sub() MessageBox.Show(Me, $"Edit employee record for {emp.Name}.", "FaceTrack")
        AddHandler btnDelete.Click, Sub()
                                        If MessageBox.Show(Me, $"Remove {emp.Name} from the roster?", "Confirm delete",
                                                            MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
                                            AllEmployees.Remove(emp)
                                            RenderRows(AllEmployees)
                                        End If
                                    End Sub

        AddHandler row.Resize, Sub()
                                    btnDelete.Location = New Point(row.Width - 40, 16)
                                    btnEdit.Location = New Point(btnDelete.Left - 34, 16)
                                    btnCamera.Location = New Point(btnEdit.Left - 34, 16)
                                End Sub
        btnDelete.Location = New Point(row.Width - 40, 16)
        btnEdit.Location = New Point(btnDelete.Left - 34, 16)
        btnCamera.Location = New Point(btnEdit.Left - 34, 16)

        Return row
    End Function

    Private Function MakePill(text As String, fill As Color, foreColor As Color) As Panel
        Dim font As New Font("Segoe UI", 7.75F, FontStyle.Bold)
        Dim textWidth As Integer = TextRenderer.MeasureText(text, font).Width
        Dim pill As New Panel With {
            .Size = New Size(textWidth + 20, 24),
            .BackColor = fill
        }
        AddHandler pill.Paint, Sub(s, e) DrawPillBorder(s, e, Color.FromArgb(60, foreColor.R, foreColor.G, foreColor.B))
        Dim lbl As New Label With {
            .Text = text, .ForeColor = foreColor, .Font = font,
            .AutoSize = True, .Location = New Point(10, 5), .BackColor = Color.Transparent
        }
        pill.Controls.Add(lbl)
        Return pill
    End Function

    Private Function MakeDotPill(text As String, fill As Color, dotColor As Color) As Panel
        Dim font As New Font("Segoe UI", 7.75F, FontStyle.Bold)
        Dim textWidth As Integer = TextRenderer.MeasureText(text, font).Width
        Dim pill As New Panel With {
            .Size = New Size(textWidth + 30, 24),
            .BackColor = fill
        }
        AddHandler pill.Paint, Sub(s, e)
                                   DrawPillBorder(s, e, Color.FromArgb(60, dotColor.R, dotColor.G, dotColor.B))
                                   Using b As New SolidBrush(dotColor)
                                       e.Graphics.FillEllipse(b, 10, 10, 6, 6)
                                   End Using
                               End Sub
        Dim lbl As New Label With {
            .Text = text, .ForeColor = dotColor, .Font = font,
            .AutoSize = True, .Location = New Point(22, 5), .BackColor = Color.Transparent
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

    Private Function MakeIconButton(icon As String, iconColor As Color) As Label
        Dim btn As New Label With {
            .Text = icon,
            .ForeColor = iconColor,
            .Font = New Font("Segoe UI", 10),
            .Size = New Size(26, 26),
            .TextAlign = ContentAlignment.MiddleCenter,
            .Cursor = Cursors.Hand,
            .BackColor = Color.Transparent
        }
        Return btn
    End Function

    ' ---- Shared drawing helpers ----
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
    '  Data model
    ' =====================================================================
    Private Class EmployeeRow
        Public Property Initials As String
        Public Property Name As String
        Public Property StaffId As String
        Public Property Role As String
        Public Property Department As String
        Public Property FaceTemplateLabel As String
        Public Property HasFaceTemplate As Boolean
        Public Property Status As String

        Public Sub New(initials As String, name As String, staffId As String, role As String,
                       department As String, faceTemplateLabel As String, hasFaceTemplate As Boolean, status As String)
            Me.Initials = initials
            Me.Name = name
            Me.StaffId = staffId
            Me.Role = role
            Me.Department = department
            Me.FaceTemplateLabel = faceTemplateLabel
            Me.HasFaceTemplate = hasFaceTemplate
            Me.Status = status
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

End Class
