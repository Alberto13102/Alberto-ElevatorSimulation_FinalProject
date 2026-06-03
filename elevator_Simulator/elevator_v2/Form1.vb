Imports System.Threading

Public Class Form1

    Private CurrentFloor As Integer = 1
    Private TargetFloor As Integer = 1

    Private Emergency As Boolean = False
    Private FireMode As Boolean = False

    Private Capacity As Integer = 800
    Private CurrentWeight As Integer = 0
    Private Overloaded As Boolean = False

    Private FloorY() As Integer =
    {
        550, 'Floor 1
        393, 'Floor 2
        230, 'Floor 3
        61   'Floor 4
    }

    ' Door UI elements (created at runtime inside pnlElevator)
    Private leftDoor As Panel
    Private rightDoor As Panel
    Private doorTimer As System.Windows.Forms.Timer
    Private autoCloseTimer As System.Windows.Forms.Timer
    Private doorOpening As Boolean = False
    Private doorStepSize As Integer = 6
    Private requestQueue As New List(Of Integer)()
    Private emergencyStopAtNextFloor As Boolean = False

    Private Sub StartElevatorMovement()
        If Not tmrElevator.Enabled Then
            tmrElevator.Start()
        End If
        ' disable manual door buttons while moving
        btnOpen.Enabled = False
        btnClose.Enabled = False
    End Sub

    Private Sub StopElevatorMovement()
        If tmrElevator.Enabled Then
            tmrElevator.Stop()
        End If
        ' enable manual door buttons when stopped
        btnOpen.Enabled = True
        btnClose.Enabled = True
    End Sub

    Private Sub Form1_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        pnlElevator.Top = FloorY(0)

        lblFloor.Text = "Floor 1"
        lblStatus.Text = "STATUS: IDLE"

        ' Initialize elevator doors (left and right) inside pnlElevator
        InitializeDoors()

    End Sub

    ' Weight handlers defined later

    Private Sub CallElevator(floor As Integer)
        ' Enqueue the floor request; movement will be handled by the queue processor
        If Emergency Then Exit Sub
        If FireMode Then Exit Sub
        If Overloaded Then
            lblStatus.Text = "OVERLOAD!"
            Beep()
            Exit Sub
        End If

        EnqueueFloor(floor)
    End Sub

    Private Sub EnqueueFloor(floor As Integer)
        ' don't add duplicates
        If requestQueue.Contains(floor) Then Return
        requestQueue.Add(floor)

        ' If elevator is idle (not moving) and doors closed, start processing queue
        If Not tmrElevator.Enabled AndAlso DoorsAreClosed() AndAlso Not Emergency AndAlso Not FireMode AndAlso Not Overloaded Then
            ' If already at that floor, open doors immediately and remove request
            If floor = CurrentFloor Then
                requestQueue.RemoveAll(Function(f) f = floor)
                OpenDoors()
                Return
            End If

            ' Start moving to the first queued floor
            TargetFloor = requestQueue(0)
            If TargetFloor > CurrentFloor Then
                lblStatus.Text = "MOVING UP"
            Else
                lblStatus.Text = "MOVING DOWN"
            End If
            tmrElevator.Start()
        End If
    End Sub

    Private Sub tmrElevator_Tick(
        sender As Object,
        e As EventArgs
    ) Handles tmrElevator.Tick

        Dim targetY As Integer = FloorY(TargetFloor - 1)

        ' Move towards target by a fixed step but avoid overshooting.
        Dim stepSize As Integer = 4
        Dim delta As Integer = targetY - pnlElevator.Top

        ' If overloaded while moving, stop the elevator immediately
        If Overloaded Then
            StopElevatorMovement()
            lblStatus.Text = "OVERLOAD!"
            Beep()
            Exit Sub
        End If

        If Math.Abs(delta) <= stepSize Then
            ' Close enough: snap to target and stop
            pnlElevator.Top = targetY
            StopElevatorMovement()

            CurrentFloor = TargetFloor

            lblFloor.Text = "Floor " & CurrentFloor
            lblStatus.Text = "ARRIVED"

            ' Remove served floor from queue
            requestQueue.RemoveAll(Function(f) f = CurrentFloor)

            ' If emergency stop requested to stop at next floor, open doors and clear flag
            If emergencyStopAtNextFloor Then
                emergencyStopAtNextFloor = False
                OpenDoors()
                requestQueue.Clear()
            Else
                OpenDoors()
            End If

            ' After doors open and auto-close completes, the autoCloseTimer will close doors.
            ' Start next request after a short delay if exists (handled when doors fully close).
        Else
            ' Move one step toward the target
            pnlElevator.Top += Math.Sign(delta) * stepSize
        End If

    End Sub

    Private Sub OpenDoors()

        ' Start opening animation
        If doorTimer IsNot Nothing Then
            doorOpening = True
            doorTimer.Start()
        End If

        ' Ensure auto-close will be scheduled when fully open
        If autoCloseTimer IsNot Nothing Then
            autoCloseTimer.Stop()
        End If

        lblStatus.Text = "DOORS OPENING"

    End Sub

    Private Sub CloseDoors()
        ' Start closing animation
        If doorTimer IsNot Nothing Then
            doorOpening = False
            doorTimer.Start()
        End If

        ' Cancel any pending auto-close
        If autoCloseTimer IsNot Nothing Then
            autoCloseTimer.Stop()
        End If

        lblStatus.Text = "DOORS CLOSING"

    End Sub

    Private Sub CheckOverload()

        If CurrentWeight > Capacity Then

            Overloaded = True

            lblStatus.Text = "OVERLOAD!"

            Beep()

        Else

            Overloaded = False

        End If

    End Sub

    Private Sub btnFloor1_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnFloor1.Click

        CallElevator(1)

    End Sub

    Private Sub btnFloor2_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnFloor2.Click

        CallElevator(2)

    End Sub

    Private Sub btnFloor3_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnFloor3.Click

        CallElevator(3)

    End Sub

    Private Sub btnFloor4_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnFloor4.Click

        CallElevator(4)

    End Sub

    Private Sub btnOpen_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnOpen.Click

        OpenDoors()

    End Sub

    Private Sub btnClose_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnClose.Click

        CloseDoors()

    End Sub

    Private Sub btnEmergency_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnEmergency.Click

        Emergency = True

        ' Request emergency stop at next floor if moving, else open doors now
        If tmrElevator.Enabled Then
            emergencyStopAtNextFloor = True
            lblStatus.Text = "EMERGENCY STOP - WILL STOP AT NEXT FLOOR"
        Else
            ' stop any movement and clear queue
            StopElevatorMovement()
            requestQueue.Clear()
            lblStatus.Text = "EMERGENCY STOP"
            ' open doors at current location
            OpenDoors()
        End If

        MessageBox.Show(
            "Elevator stopped!",
            "Emergency"
        )

    End Sub

    Private Sub btnReset_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnReset.Click

        Emergency = False
        FireMode = False
        Overloaded = False

        ' Clear any queued requests and stop movement
        requestQueue.Clear()
        tmrElevator.Stop()

        lblStatus.Text =
            "STATUS: IDLE"

    End Sub

    Private Sub btnFireMode_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnFireMode.Click

        FireMode = True

        TargetFloor = 1

        ' clear any normal requests so fire recall takes priority
        requestQueue.Clear()

        If Overloaded Then
            lblStatus.Text = "OVERLOAD! - CANNOT RECALL"
            Beep()
            Exit Sub
        End If

        tmrElevator.Start()

        lblStatus.Text =
            "FIRE RECALL"

    End Sub

    ' Obstruction and person-passing features removed; handlers no longer required

    Private Sub btnAddWeight_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnAddWeight.Click

        CurrentWeight += 75

        lblWeight.Text =
            $"Weight: {CurrentWeight} / {Capacity} kg"

        CheckOverload()

    End Sub

    Private Sub btnRemoveWeight_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnRemoveWeight.Click

        CurrentWeight -= 75

        If CurrentWeight < 0 Then
            CurrentWeight = 0
        End If

        lblWeight.Text =
            $"Weight: {CurrentWeight} / {Capacity} kg"

        CheckOverload()

    End Sub

    Private Sub Panel6_Paint(sender As Object, e As PaintEventArgs) Handles Panel6.Paint

    End Sub

    ' Initialize left and right door panels inside pnlElevator
    Private Sub InitializeDoors()
        Try
            leftDoor = New Panel()
            rightDoor = New Panel()

            leftDoor.BackColor = Color.DimGray
            rightDoor.BackColor = Color.DimGray

            ' Size: half width of elevator, full height
            leftDoor.Size = New Size(pnlElevator.Width \ 2, pnlElevator.Height)
            rightDoor.Size = New Size(pnlElevator.Width \ 2, pnlElevator.Height)

            ' Position: left at left edge, right at middle
            leftDoor.Location = New Point(0, 0)
            rightDoor.Location = New Point(pnlElevator.Width \ 2, 0)

            ' Add to panel
            pnlElevator.Controls.Add(leftDoor)
            pnlElevator.Controls.Add(rightDoor)

            ' Door animation timer
            doorTimer = New System.Windows.Forms.Timer()
            AddHandler doorTimer.Tick, AddressOf doorTimer_Tick
            doorTimer.Interval = 30

            ' Auto-close timer (fires once after doors opened)
            autoCloseTimer = New System.Windows.Forms.Timer()
            autoCloseTimer.Interval = 2000 ' 2 seconds wait at arrival
            AddHandler autoCloseTimer.Tick, AddressOf autoCloseTimer_Tick

        Catch ex As Exception
            ' ignore
        End Try
    End Sub

    Private Sub doorTimer_Tick(sender As Object, e As EventArgs)
        If leftDoor Is Nothing OrElse rightDoor Is Nothing Then
            doorTimer.Stop()
            Return
        End If

        If doorOpening Then
            ' move doors outward until fully open (doors width -> 0)
            If leftDoor.Width > 0 Then
                leftDoor.Width = Math.Max(0, leftDoor.Width - doorStepSize)
            End If
            If rightDoor.Width > 0 Then
                Dim newWidth = Math.Max(0, rightDoor.Width - doorStepSize)
                rightDoor.Width = newWidth
                rightDoor.Left = pnlElevator.Width - newWidth
            End If
            If leftDoor.Width = 0 AndAlso rightDoor.Width = 0 Then
                doorTimer.Stop()
                lblStatus.Text = "DOORS OPEN"
                ' schedule auto close
                If autoCloseTimer IsNot Nothing Then
                    autoCloseTimer.Stop()
                    autoCloseTimer.Start()
                End If
            End If
        Else
            ' closing: expand doors until they meet in middle
            Dim half = pnlElevator.Width \ 2
            If leftDoor.Width < half Then
                leftDoor.Width = Math.Min(half, leftDoor.Width + doorStepSize)
            End If
            If rightDoor.Width < half Then
                Dim newWidth = Math.Min(half, rightDoor.Width + doorStepSize)
                rightDoor.Width = newWidth
                rightDoor.Left = pnlElevator.Width - newWidth
            End If
            If leftDoor.Width = half AndAlso rightDoor.Width = half Then
                doorTimer.Stop()
                lblStatus.Text = "DOORS CLOSED"
                ' If there are queued requests, start moving to the next one
                If requestQueue.Count > 0 Then
                    ' pick next target (simple FIFO)
                    TargetFloor = requestQueue(0)
                    If TargetFloor <> CurrentFloor Then
                        If TargetFloor > CurrentFloor Then
                            lblStatus.Text = "MOVING UP"
                        Else
                            lblStatus.Text = "MOVING DOWN"
                        End If
                        StartElevatorMovement()
                    Else
                        ' already at floor: remove and try next
                        requestQueue.RemoveAll(Function(f) f = CurrentFloor)
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub autoCloseTimer_Tick(sender As Object, e As EventArgs)
        If autoCloseTimer Is Nothing Then Return
        autoCloseTimer.Stop()
        ' start closing doors
        CloseDoors()
    End Sub

    Private Function DoorsAreClosed() As Boolean
        If leftDoor Is Nothing OrElse rightDoor Is Nothing Then Return True
        Return leftDoor.Width >= (pnlElevator.Width \ 2) AndAlso rightDoor.Width >= (pnlElevator.Width \ 2)
    End Function

    Private Sub Panel11_Paint(sender As Object, e As PaintEventArgs) Handles Panel11.Paint

    End Sub
End Class