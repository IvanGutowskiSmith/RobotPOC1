using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using InTheHand.Net.Bluetooth;
using InTheHand.Net.Sockets;

namespace RobotPOC1
{
    public partial class Form1 : Form
    {
        private enum SensorPollType
        {
            Ir2,
            Line0,
            Line1
        }

        // Parameterised line detection, polling, steering & recovery settings
        private int _lineBlackThreshold = 7;
        private int _lineHysteresisMargin = 1; // Lower = faster edge reaction; higher = less noise chatter

        // Angle-mode settings (linked to lineFollowCorrectionAngleNumericUpDown)
        private bool _useAngleCorrections = true;
        private int _angleCorrectionDeg = 10;
        private int _angleStepForwardMm = 15;
        private int _angleMoveWaitMs = 220;

        // Fallback SetMotors settings if _useAngleCorrections is set to false
        private int _lineFollowForwardSpeed = 15;
        private int _lineFollowOuterSpeed = 15;
        private int _lineFollowInnerSpeed = 6;

        private int _lineLostBackwardsMm = 10;
        private int _lineReverseSettleDelayMs = 250;
        private int _lineReverseCooldownMs = 600;

        private int _linePollStepDelayMs = 25;
        private int _linePollCycleDelayMs = 25;
        private int _irPollEveryCyclesWhenLineFollowing = 8; // Front IR polled less frequently during line follow

        private BluetoothClient _btClient;
        private Stream _btStream;
        private StreamWriter _writer;
        private CancellationTokenSource _readCancel;
        private readonly SemaphoreSlim _writeLock = new SemaphoreSlim(1, 1);
        private readonly ConcurrentQueue<SensorPollType> _pendingPolls = new ConcurrentQueue<SensorPollType>();
        private bool _isConnected;

        private bool _isLineFollowing;
        private bool _isReversingForLine;
        private bool _isExecutingAngleMove;
        private DateTime _lastReverseUtc = DateTime.MinValue;

        private int _currentLeftSpeed;
        private int _currentRightSpeed;

        private int? _lastLine0;
        private int? _lastLine1;
        private bool? _leftIsBlack;
        private bool? _rightIsBlack;

        public Form1()
        {
            InitializeComponent();

            // Sync UI control with initial _angleCorrectionDeg and keep updated on change
            lineFollowCorrectionAngleNumericUpDown.Minimum = 1;
            lineFollowCorrectionAngleNumericUpDown.Maximum = 360;
            lineFollowCorrectionAngleNumericUpDown.Value = _angleCorrectionDeg;
            lineFollowCorrectionAngleNumericUpDown.ValueChanged += (s, e) =>
            {
                _angleCorrectionDeg = (int)lineFollowCorrectionAngleNumericUpDown.Value;
            };

            SetDisconnectedState("Disconnected");
        }

        private static double ConvertIrToCm(int rawValue)
        {
            double clamped = Math.Max(0.0, Math.Min(2600.0, rawValue));
            return 10.0 - (clamped / 2600.0) * 10.0;
        }

        private bool ClassifyBlackWithHysteresis(int rawValue, bool? previousState)
        {
            int blackLimit = Math.Max(0, _lineBlackThreshold - _lineHysteresisMargin);
            int whiteLimit = _lineBlackThreshold + _lineHysteresisMargin;

            if (rawValue <= blackLimit) return true;
            if (rawValue > whiteLimit) return false;

            return previousState ?? (rawValue <= _lineBlackThreshold);
        }

        private async void bluetoothScanBtn_Click(object sender, EventArgs e)
        {
            bluetoothScanBtn.Enabled = false;
            lblStatus.ForeColor = SystemColors.ControlText;
            lblStatus.Text = "Loading paired devices...";

            try
            {
                var devices = await Task.Run(() =>
                {
                    using var bt = new BluetoothClient();
                    var found = bt.DiscoverDevices(255).ToList();
                    var paired = found.Where(d => d.Authenticated).ToList();
                    return paired.Count > 0 ? paired : found;
                });

                bluetoothDevicesComboBox.DisplayMember = "DeviceName";
                bluetoothDevicesComboBox.DataSource = devices;
                lblStatus.Text = $"Found {devices.Count} device(s)";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Scan failed";
                txtOutput.AppendText($"[Scan error: {ex.Message}]{Environment.NewLine}");
            }
            finally
            {
                bluetoothScanBtn.Enabled = true;
            }
        }

        private async void connectBtn_Click(object sender, EventArgs e)
        {
            if (_isConnected)
            {
                await StopLineFollowingAsync();
                Disconnect();
                SetDisconnectedState("Disconnected");
                return;
            }

            if (bluetoothDevicesComboBox.SelectedItem is not BluetoothDeviceInfo device)
            {
                txtOutput.AppendText($"[Select a device first]{Environment.NewLine}");
                return;
            }

            bluetoothScanBtn.Enabled = false;
            connectBtn.Enabled = false;
            sendBtn.Enabled = false;
            lblStatus.ForeColor = SystemColors.ControlText;
            lblStatus.Text = $"Connecting to {device.DeviceName}...";

            try
            {
                Disconnect();

                _btClient = new BluetoothClient();
                await Task.Run(() => _btClient.Connect(device.DeviceAddress, BluetoothService.SerialPort));

                _btStream = _btClient.GetStream();
                _writer = new StreamWriter(_btStream, Encoding.ASCII) { AutoFlush = true, NewLine = "\r\n" };

                _isConnected = true;
                connectBtn.Text = "Disconnect";
                lblStatus.ForeColor = Color.Green;
                lblStatus.Text = $"Connected to {device.DeviceName}";
                sendBtn.Enabled = true;
                txtOutput.AppendText($"[Connected to {device.DeviceName}]{Environment.NewLine}");

                _readCancel = new CancellationTokenSource();
                _ = Task.Run(() => ReadLoopAsync(new StreamReader(_btStream, Encoding.ASCII), _readCancel.Token));
                _ = Task.Run(() => PollSensorsLoopAsync(_readCancel.Token));
            }
            catch (Exception ex)
            {
                Disconnect();
                SetDisconnectedState("Connection failed");
                txtOutput.AppendText($"[Connect error: {ex.Message}]{Environment.NewLine}");
            }
            finally
            {
                bluetoothScanBtn.Enabled = true;
                connectBtn.Enabled = true;
            }
        }

        private void SetDisconnectedState(string statusText)
        {
            _isConnected = false;
            _isLineFollowing = false;
            _isReversingForLine = false;
            _isExecutingAngleMove = false;
            _lastReverseUtc = DateTime.MinValue;
            _currentLeftSpeed = 0;
            _currentRightSpeed = 0;
            _lastLine0 = null;
            _lastLine1 = null;
            _leftIsBlack = null;
            _rightIsBlack = null;
            while (_pendingPolls.TryDequeue(out _)) { }

            connectBtn.Text = "Connect";
            LineFollowStartStop.Text = "Start Line Follow";
            sendBtn.Enabled = false;
            lblStatus.ForeColor = SystemColors.ControlText;
            lblStatus.Text = statusText;
            lblIr2Value.Text = "IR2: -- cm";

            lineSensorLeftPanel.BackColor = SystemColors.Control;
            lineSensorRightPanel.BackColor = SystemColors.Control;
        }

        private void Disconnect()
        {
            _isLineFollowing = false;
            _isReversingForLine = false;
            _isExecutingAngleMove = false;

            _readCancel?.Cancel();
            _readCancel?.Dispose();
            _readCancel = null;

            _writer?.Dispose();
            _writer = null;

            _btStream?.Dispose();
            _btStream = null;

            _btClient?.Dispose();
            _btClient = null;
        }

        private async void LineFollowStartStop_Click(object sender, EventArgs e)
        {
            if (!_isConnected)
            {
                txtOutput.AppendText($"[Connect to the robot first]{Environment.NewLine}");
                return;
            }

            if (!_isLineFollowing)
            {
                _angleCorrectionDeg = (int)lineFollowCorrectionAngleNumericUpDown.Value;
                _isLineFollowing = true;
                _isReversingForLine = false;
                _isExecutingAngleMove = false;
                LineFollowStartStop.Text = "Stop Line Follow";

                if (!_useAngleCorrections)
                {
                    await ApplyMotorSpeedsAsync(_lineFollowForwardSpeed, _lineFollowForwardSpeed, forceSend: true);
                }
            }
            else
            {
                await StopLineFollowingAsync();
            }
        }

        private async Task StopLineFollowingAsync()
        {
            _isLineFollowing = false;
            _isReversingForLine = false;
            _isExecutingAngleMove = false;
            LineFollowStartStop.Text = "Start Line Follow";
            await ApplyMotorSpeedsAsync(0, 0, forceSend: true);
        }

        private async Task ApplyMotorSpeedsAsync(int leftSpeed, int rightSpeed, bool forceSend = false)
        {
            if (!forceSend && leftSpeed == _currentLeftSpeed && rightSpeed == _currentRightSpeed)
                return;

            _currentLeftSpeed = leftSpeed;
            _currentRightSpeed = rightSpeed;
            await SendLineAsync($"SetMotors {leftSpeed} {rightSpeed}");
        }

        private async Task EvaluateLineFollowerAsync()
        {
            if (!_isLineFollowing || !_isConnected || _isReversingForLine || _isExecutingAngleMove)
                return;

            bool leftWhite = _leftIsBlack.HasValue && !_leftIsBlack.Value;
            bool rightWhite = _rightIsBlack.HasValue && !_rightIsBlack.Value;

            // Both sensors white -> back up a short distance, then resume
            if (leftWhite && rightWhite)
            {
                var now = DateTime.UtcNow;
                if ((now - _lastReverseUtc).TotalMilliseconds < _lineReverseCooldownMs)
                    return;

                _isReversingForLine = true;
                _lastReverseUtc = now;

                try
                {
                    await SendLineAsync($"Backwards {_lineLostBackwardsMm}");
                    await Task.Delay(_lineReverseSettleDelayMs);

                    _currentLeftSpeed = int.MinValue;
                    _currentRightSpeed = int.MinValue;
                }
                finally
                {
                    _isReversingForLine = false;
                }

                return;
            }

            if (_useAngleCorrections)
            {
                _isExecutingAngleMove = true;
                int angle = _angleCorrectionDeg;
                try
                {
                    if (leftWhite && !rightWhite)
                    {
                        // Left sensor on white -> turn right back onto the line
                        await SendLineAsync($"Right {angle}");
                        await Task.Delay(_angleMoveWaitMs);
                    }
                    else if (rightWhite && !leftWhite)
                    {
                        // Right sensor on white -> turn left back onto the line
                        await SendLineAsync($"Left {angle}");
                        await Task.Delay(_angleMoveWaitMs);
                    }
                    else
                    {
                        // Both sensors on black -> step forward a short distance
                        await SendLineAsync($"Forwards {_angleStepForwardMm}");
                        await Task.Delay(_angleMoveWaitMs);
                    }
                }
                finally
                {
                    _isExecutingAngleMove = false;
                }

                return;
            }

            int desiredLeft = rightWhite ? _lineFollowInnerSpeed : _lineFollowForwardSpeed;
            int desiredRight = leftWhite ? _lineFollowInnerSpeed : _lineFollowForwardSpeed;

            if (leftWhite && !rightWhite)
                desiredLeft = _lineFollowOuterSpeed;
            else if (rightWhite && !leftWhite)
                desiredRight = _lineFollowOuterSpeed;

            await ApplyMotorSpeedsAsync(desiredLeft, desiredRight);
        }

        private async void sendBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCommand.Text)) return;

            await SendLineAsync(txtCommand.Text.Trim());
            txtCommand.Clear();
        }

        private async Task SendLineAsync(string text)
        {
            if (_writer == null || !_isConnected) return;

            await _writeLock.WaitAsync();
            try
            {
                if (_writer != null && _isConnected)
                    await _writer.WriteLineAsync(text);
            }
            finally
            {
                _writeLock.Release();
            }
        }

        private async Task PollSensorAsync(SensorPollType pollType, string command)
        {
            _pendingPolls.Enqueue(pollType);
            await SendLineAsync(command);
        }

        private async Task PollSensorsLoopAsync(CancellationToken token)
        {
            int cycleCount = 0;

            try
            {
                while (!token.IsCancellationRequested && _isConnected)
                {
                    cycleCount++;

                    bool shouldPollIr = !_isLineFollowing ||
                        (_irPollEveryCyclesWhenLineFollowing > 0 && cycleCount % _irPollEveryCyclesWhenLineFollowing == 0);

                    if (shouldPollIr)
                    {
                        await PollSensorAsync(SensorPollType.Ir2, "ReadIR 2");
                        await Task.Delay(_linePollStepDelayMs, token);
                    }

                    await PollSensorAsync(SensorPollType.Line0, "ReadLine 0");
                    await Task.Delay(_linePollStepDelayMs, token);

                    await PollSensorAsync(SensorPollType.Line1, "ReadLine 1");
                    await Task.Delay(_linePollCycleDelayMs, token);
                }
            }
            catch (OperationCanceledException) { }
        }

        private void UpdateLinePanels()
        {
            if (_lastLine0.HasValue && _leftIsBlack.HasValue)
            {
                lineSensorLeftPanel.BackColor = _leftIsBlack.Value ? Color.Black : Color.White;
            }

            if (_lastLine1.HasValue && _rightIsBlack.HasValue)
            {
                lineSensorRightPanel.BackColor = _rightIsBlack.Value ? Color.Black : Color.White;
            }
        }

        private async Task ReadLoopAsync(StreamReader reader, CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    string line = await reader.ReadLineAsync(token);
                    if (line == null) break;

                    string trimmed = line.Trim();
                    if (string.IsNullOrEmpty(trimmed) ||
                        string.Equals(trimmed, "ReadIR 2", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(trimmed, "ReadLine 0", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(trimmed, "ReadLine 1", StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (int.TryParse(trimmed, out int val) && val >= 0 && val <= 4095)
                    {
                        if (_pendingPolls.TryDequeue(out SensorPollType pollType))
                        {
                            switch (pollType)
                            {
                                case SensorPollType.Ir2:
                                    double cm = ConvertIrToCm(val);
                                    BeginInvoke((Delegate)(() => lblIr2Value.Text = $"IR2: {cm:0.0} cm"));
                                    break;

                                case SensorPollType.Line0:
                                    _lastLine0 = val;
                                    _leftIsBlack = ClassifyBlackWithHysteresis(val, _leftIsBlack);
                                    BeginInvoke((Delegate)(() => UpdateLinePanels()));
                                    await EvaluateLineFollowerAsync();
                                    break;

                                case SensorPollType.Line1:
                                    _lastLine1 = val;
                                    _rightIsBlack = ClassifyBlackWithHysteresis(val, _rightIsBlack);
                                    BeginInvoke((Delegate)(() => UpdateLinePanels()));
                                    await EvaluateLineFollowerAsync();
                                    break;
                            }
                            continue;
                        }
                    }

                    BeginInvoke((Delegate)(() => txtOutput.AppendText(trimmed + Environment.NewLine)));
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                BeginInvoke((Delegate)(() =>
                {
                    txtOutput.AppendText($"[Reader warning: {ex.Message}]{Environment.NewLine}");
                }));
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Disconnect();
            base.OnFormClosing(e);
        }

        private async void forwardBtn_Click(object sender, EventArgs e)
        {
            int distance = (int)moveDistasnceNumericBox.Value;
            await SendLineAsync($"Forwards {distance}");
        }

        private async void reverseBtn_Click(object sender, EventArgs e)
        {
            int distance = (int)moveDistasnceNumericBox.Value;
            await SendLineAsync($"Backwards {distance}");
        }

        private async void leftBtn_Click(object sender, EventArgs e)
        {
            int angle = (int)rotationAngleNumericBox.Value;
            await SendLineAsync($"Left {angle}");
        }

        private async void rightBtn_Click(object sender, EventArgs e)
        {
            int angle = (int)rotationAngleNumericBox.Value;
            await SendLineAsync($"Right {angle}");
        }
    }
}