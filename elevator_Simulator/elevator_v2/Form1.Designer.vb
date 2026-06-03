<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        lblFloor = New Label()
        lblStatus = New Label()
        lblWeight = New Label()
        btnFloor1 = New Button()
        btnFloor2 = New Button()
        btnFloor3 = New Button()
        btnFloor4 = New Button()
        btnOpen = New Button()
        btnClose = New Button()
        btnEmergency = New Button()
        btnReset = New Button()
        btnFireMode = New Button()
        btnAddWeight = New Button()
        btnRemoveWeight = New Button()
        tmrElevator = New Timer(components)
        Label5 = New Label()
        Panel11 = New Panel()
        Panel12 = New Panel()
        Panel3 = New Panel()
        Panel1 = New Panel()
        Panel5 = New Panel()
        Panel2 = New Panel()
        Panel4 = New Panel()
        pnlElevator = New Panel()
        Panel6 = New Panel()
        Panel9 = New Panel()
        Panel8 = New Panel()
        Panel7 = New Panel()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Panel10 = New Panel()
        Panel11.SuspendLayout()
        Panel4.SuspendLayout()
        Panel10.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblFloor
        ' 
        lblFloor.AutoSize = True
        lblFloor.BackColor = SystemColors.ButtonHighlight
        lblFloor.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblFloor.ForeColor = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        lblFloor.Location = New Point(92, 96)
        lblFloor.Name = "lblFloor"
        lblFloor.Size = New Size(102, 37)
        lblFloor.TabIndex = 0
        lblFloor.Text = "Label1"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.BackColor = SystemColors.ButtonHighlight
        lblStatus.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblStatus.Location = New Point(46, 145)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(102, 37)
        lblStatus.TabIndex = 1
        lblStatus.Text = "Label1"
        ' 
        ' lblWeight
        ' 
        lblWeight.AutoSize = True
        lblWeight.BackColor = SystemColors.ButtonHighlight
        lblWeight.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblWeight.Location = New Point(46, 191)
        lblWeight.Name = "lblWeight"
        lblWeight.Size = New Size(200, 37)
        lblWeight.TabIndex = 2
        lblWeight.Text = "Weight: 0/800"
        ' 
        ' btnFloor1
        ' 
        btnFloor1.BackColor = Color.Blue
        btnFloor1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnFloor1.ForeColor = SystemColors.ControlLightLight
        btnFloor1.Location = New Point(46, 240)
        btnFloor1.Name = "btnFloor1"
        btnFloor1.Size = New Size(75, 68)
        btnFloor1.TabIndex = 4
        btnFloor1.Text = "Floor 1"
        btnFloor1.UseVisualStyleBackColor = False
        ' 
        ' btnFloor2
        ' 
        btnFloor2.BackColor = Color.Blue
        btnFloor2.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnFloor2.ForeColor = SystemColors.ControlLightLight
        btnFloor2.Location = New Point(166, 243)
        btnFloor2.Name = "btnFloor2"
        btnFloor2.Size = New Size(75, 68)
        btnFloor2.TabIndex = 5
        btnFloor2.Text = "Floor 2"
        btnFloor2.UseVisualStyleBackColor = False
        ' 
        ' btnFloor3
        ' 
        btnFloor3.BackColor = Color.Blue
        btnFloor3.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnFloor3.ForeColor = SystemColors.ControlLightLight
        btnFloor3.Location = New Point(803, 315)
        btnFloor3.Name = "btnFloor3"
        btnFloor3.Size = New Size(75, 68)
        btnFloor3.TabIndex = 6
        btnFloor3.Text = "Floor 3"
        btnFloor3.UseVisualStyleBackColor = False
        ' 
        ' btnFloor4
        ' 
        btnFloor4.BackColor = Color.Blue
        btnFloor4.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnFloor4.ForeColor = SystemColors.ControlLightLight
        btnFloor4.Location = New Point(923, 315)
        btnFloor4.Name = "btnFloor4"
        btnFloor4.Size = New Size(75, 68)
        btnFloor4.TabIndex = 7
        btnFloor4.Text = "Floor 4"
        btnFloor4.UseVisualStyleBackColor = False
        ' 
        ' btnOpen
        ' 
        btnOpen.BackColor = Color.FromArgb(CByte(0), CByte(192), CByte(0))
        btnOpen.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnOpen.Location = New Point(17, 394)
        btnOpen.Name = "btnOpen"
        btnOpen.Size = New Size(104, 30)
        btnOpen.TabIndex = 8
        btnOpen.Text = "Open"
        btnOpen.UseVisualStyleBackColor = False
        ' 
        ' btnClose
        ' 
        btnClose.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btnClose.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnClose.Location = New Point(166, 394)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(104, 30)
        btnClose.TabIndex = 9
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' btnEmergency
        ' 
        btnEmergency.BackColor = Color.Red
        btnEmergency.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnEmergency.Location = New Point(92, 430)
        btnEmergency.Name = "btnEmergency"
        btnEmergency.Size = New Size(104, 30)
        btnEmergency.TabIndex = 10
        btnEmergency.Text = "Emergency"
        btnEmergency.UseVisualStyleBackColor = False
        ' 
        ' btnReset
        ' 
        btnReset.BackColor = Color.Lime
        btnReset.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnReset.Location = New Point(92, 465)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(104, 30)
        btnReset.TabIndex = 11
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = False
        ' 
        ' btnFireMode
        ' 
        btnFireMode.BackColor = Color.Red
        btnFireMode.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnFireMode.Location = New Point(92, 501)
        btnFireMode.Name = "btnFireMode"
        btnFireMode.Size = New Size(104, 30)
        btnFireMode.TabIndex = 12
        btnFireMode.Text = "FireMode"
        btnFireMode.UseVisualStyleBackColor = False
        ' 
        ' btnAddWeight
        ' 
        btnAddWeight.BackColor = Color.White
        btnAddWeight.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnAddWeight.Location = New Point(17, 552)
        btnAddWeight.Name = "btnAddWeight"
        btnAddWeight.Size = New Size(104, 30)
        btnAddWeight.TabIndex = 15
        btnAddWeight.Text = "Add Weight"
        btnAddWeight.UseVisualStyleBackColor = False
        ' 
        ' btnRemoveWeight
        ' 
        btnRemoveWeight.BackColor = Color.White
        btnRemoveWeight.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        btnRemoveWeight.Location = New Point(166, 552)
        btnRemoveWeight.Name = "btnRemoveWeight"
        btnRemoveWeight.Size = New Size(104, 30)
        btnRemoveWeight.TabIndex = 16
        btnRemoveWeight.Text = "RemoveWeight"
        btnRemoveWeight.UseVisualStyleBackColor = False
        ' 
        ' tmrElevator
        ' 
        tmrElevator.Interval = 20
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.White
        Label5.Font = New Font("Segoe UI", 32.0F)
        Label5.Location = New Point(8, 33)
        Label5.Name = "Label5"
        Label5.Size = New Size(279, 59)
        Label5.TabIndex = 29
        Label5.Text = "Control Panel"
        ' 
        ' Panel11
        ' 
        Panel11.BackColor = SystemColors.ControlDark
        Panel11.Controls.Add(Label5)
        Panel11.Controls.Add(btnAddWeight)
        Panel11.Controls.Add(lblWeight)
        Panel11.Controls.Add(btnRemoveWeight)
        Panel11.Controls.Add(lblStatus)
        Panel11.Controls.Add(lblFloor)
        Panel11.Controls.Add(btnFireMode)
        Panel11.Controls.Add(btnFloor1)
        Panel11.Controls.Add(btnReset)
        Panel11.Controls.Add(btnFloor2)
        Panel11.Controls.Add(btnEmergency)
        Panel11.Controls.Add(btnOpen)
        Panel11.Controls.Add(btnClose)
        Panel11.Location = New Point(757, -2)
        Panel11.Name = "Panel11"
        Panel11.Size = New Size(288, 735)
        Panel11.TabIndex = 32
        ' 
        ' Panel12
        ' 
        Panel12.BackColor = SystemColors.ControlDark
        Panel12.Location = New Point(18, 702)
        Panel12.Name = "Panel12"
        Panel12.Size = New Size(496, 65)
        Panel12.TabIndex = 32
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = SystemColors.ControlDark
        Panel3.Location = New Point(18, 561)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(496, 18)
        Panel3.TabIndex = 29
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ControlDark
        Panel1.Location = New Point(18, 403)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(496, 17)
        Panel1.TabIndex = 28
        ' 
        ' Panel5
        ' 
        Panel5.BackColor = SystemColors.ControlDark
        Panel5.Location = New Point(18, 32)
        Panel5.Name = "Panel5"
        Panel5.Size = New Size(496, 17)
        Panel5.TabIndex = 31
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = SystemColors.ControlDark
        Panel2.Location = New Point(18, 226)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(496, 17)
        Panel2.TabIndex = 29
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = SystemColors.ControlDark
        Panel4.Controls.Add(pnlElevator)
        Panel4.Controls.Add(Panel6)
        Panel4.Controls.Add(Panel9)
        Panel4.Controls.Add(Panel8)
        Panel4.Controls.Add(Panel7)
        Panel4.Location = New Point(512, 32)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(245, 729)
        Panel4.TabIndex = 30
        ' 
        ' pnlElevator
        ' 
        pnlElevator.BackColor = Color.Gray
        pnlElevator.Location = New Point(59, 535)
        pnlElevator.Name = "pnlElevator"
        pnlElevator.Size = New Size(120, 120)
        pnlElevator.TabIndex = 3
        ' 
        ' Panel6
        ' 
        Panel6.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Panel6.Location = New Point(59, 553)
        Panel6.Name = "Panel6"
        Panel6.Size = New Size(120, 120)
        Panel6.TabIndex = 28
        ' 
        ' Panel9
        ' 
        Panel9.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Panel9.Location = New Point(59, 61)
        Panel9.Name = "Panel9"
        Panel9.Size = New Size(120, 120)
        Panel9.TabIndex = 27
        ' 
        ' Panel8
        ' 
        Panel8.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Panel8.Location = New Point(59, 232)
        Panel8.Name = "Panel8"
        Panel8.Size = New Size(120, 120)
        Panel8.TabIndex = 26
        ' 
        ' Panel7
        ' 
        Panel7.BackColor = Color.FromArgb(CByte(224), CByte(224), CByte(224))
        Panel7.Location = New Point(59, 394)
        Panel7.Name = "Panel7"
        Panel7.Size = New Size(120, 120)
        Panel7.TabIndex = 25
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 24.0F, FontStyle.Bold)
        Label1.Location = New Point(32, 136)
        Label1.Name = "Label1"
        Label1.Size = New Size(126, 45)
        Label1.TabIndex = 20
        Label1.Text = "Floor 4"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 24.0F, FontStyle.Bold)
        Label2.Location = New Point(32, 298)
        Label2.Name = "Label2"
        Label2.Size = New Size(126, 45)
        Label2.TabIndex = 21
        Label2.Text = "Floor 3"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 24.0F, FontStyle.Bold)
        Label3.Location = New Point(32, 482)
        Label3.Name = "Label3"
        Label3.Size = New Size(126, 45)
        Label3.TabIndex = 22
        Label3.Text = "Floor 2"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 24.0F, FontStyle.Bold)
        Label4.Location = New Point(32, 617)
        Label4.Name = "Label4"
        Label4.Size = New Size(126, 45)
        Label4.TabIndex = 23
        Label4.Text = "Floor 1"
        ' 
        ' Panel10
        ' 
        Panel10.BackColor = SystemColors.Info
        Panel10.Controls.Add(Label4)
        Panel10.Controls.Add(Label3)
        Panel10.Controls.Add(Label2)
        Panel10.Controls.Add(Label1)
        Panel10.Controls.Add(Panel4)
        Panel10.Controls.Add(Panel2)
        Panel10.Controls.Add(Panel5)
        Panel10.Controls.Add(Panel1)
        Panel10.Controls.Add(Panel3)
        Panel10.Controls.Add(Panel12)
        Panel10.Location = New Point(2, 1)
        Panel10.Name = "Panel10"
        Panel10.Size = New Size(757, 726)
        Panel10.TabIndex = 28
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1040, 692)
        Controls.Add(btnFloor4)
        Controls.Add(btnFloor3)
        Controls.Add(Panel11)
        Controls.Add(Panel10)
        Name = "Form1"
        Text = "Form1"
        Panel11.ResumeLayout(False)
        Panel11.PerformLayout()
        Panel4.ResumeLayout(False)
        Panel10.ResumeLayout(False)
        Panel10.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblFloor As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnFloor1 As Button
    Friend WithEvents btnFloor2 As Button
    Friend WithEvents btnFloor3 As Button
    Friend WithEvents btnFloor4 As Button
    Friend WithEvents btnOpen As Button
    Friend WithEvents btnClose As Button
    Friend WithEvents btnEmergency As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents btnFireMode As Button
    Friend WithEvents btnAddWeight As Button
    Friend WithEvents btnRemoveWeight As Button
    Friend WithEvents lblWeight As Label
    Friend WithEvents tmrElevator As Timer
    Friend WithEvents Label5 As Label
    Friend WithEvents Panel11 As Panel
    Friend WithEvents Panel12 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents pnlElevator As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Panel9 As Panel
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel10 As Panel

End Class
