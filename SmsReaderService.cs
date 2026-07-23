using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace SamsungSmsReader
{
    public class SmsReaderService
    {
        private readonly Logger _logger;

        public SmsReaderService(Logger logger)
        {
            _logger = logger;
        }

        public bool IsDeviceConnected()
        {
            _logger.WriteLine("[CHECK] Device connection...");

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "adb",
                Arguments = "devices",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            try
            {
                using (Process p = Process.Start(psi))
                {
                    string output = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(5000);

                    if (output.Contains("device") && !output.Contains("offline"))
                    {
                        _logger.WriteLine("✓ Connected");
                        return true;
                    }
                    else
                    {
                        _logger.WriteLine("✗ Not connected");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.WriteLine($"ERROR: {ex.Message}");
                return false;
            }
        }

        public bool IsScreenOn()
        {
            _logger.WriteLine("Checking if screen is ON...");

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "adb",
                Arguments = "shell dumpsys power",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            try
            {
                using (Process p = Process.Start(psi))
                {
                    string output = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(5000);

                    if (output.Contains("mScreenState=OFF"))
                    {
                        _logger.WriteLine("Screen is OFF");
                        return false;
                    }

                    _logger.WriteLine("Screen is ON");
                    return true;
                }
            }
            catch
            {
                _logger.WriteLine("Could not determine screen state (assuming ON)");
                return true;
            }
        }

        public void WakeUpDevice()
        {
            _logger.WriteLine("Waking up device...");

            RunAdb("shell input keyevent 224");      // KEYCODE_WAKEUP
            System.Threading.Thread.Sleep(300);
            RunAdb("shell input keyevent 26");       // KEYCODE_POWER
            System.Threading.Thread.Sleep(300);
            RunAdb("shell settings put system screen_brightness 255");
            System.Threading.Thread.Sleep(300);
            RunAdb("shell input swipe 500 1500 500 500");

            _logger.WriteLine("✓ Device awake");
        }

        public void TurnOffScreen()
        {
            _logger.WriteLine("Turning off screen...");
            RunAdb("shell input keyevent 223");      // KEYCODE_SLEEP
            System.Threading.Thread.Sleep(300);
        }

        public void GoToHomeScreen()
        {
            _logger.WriteLine("Going to home screen...");
            RunAdb("shell input keyevent 3");        // KEYCODE_HOME
            System.Threading.Thread.Sleep(500);
        }

        public void OpenSamsungMessagesThread(string sender)
        {
            _logger.WriteLine($"Opening Messages for: {sender}");

            string escapedSender = Uri.EscapeDataString(sender);
            string cmd = $"shell am start -a android.intent.action.SENDTO -d smsto:{escapedSender} com.samsung.android.messaging";
            RunAdb(cmd);
        }

        public bool CaptureScreenXml(string localSavePath)
        {
            try
            {
                string remotePath = "/sdcard/window_dump.xml";

                _logger.WriteLine("Dumping UI hierarchy...");
                RunAdb($"shell uiautomator dump {remotePath}");
                System.Threading.Thread.Sleep(1000);

                _logger.WriteLine("Pulling XML file...");
                RunAdb($"pull {remotePath} \"{localSavePath}\"");

                if (!File.Exists(localSavePath))
                {
                    _logger.WriteLine("✗ XML file not found");
                    return false;
                }

                FileInfo info = new FileInfo(localSavePath);
                _logger.WriteLine($"✓ XML captured ({info.Length} bytes)");
                return true;
            }
            catch (Exception ex)
            {
                _logger.WriteLine($"ERROR: {ex.Message}");
                return false;
            }
        }

        public SmsData ParseSamsungXml(string xmlPath)
        {
            try
            {
                XDocument doc = XDocument.Load(xmlPath);

                var messageNodes = doc.Descendants("node")
                    .Where(n => n.Attribute("resource-id")?.Value == "com.samsung.android.messaging:id/content_text_view")
                    .ToList();

                if (!messageNodes.Any())
                {
                    _logger.WriteLine("✗ No messages found in XML");
                    return null;
                }

                var latest = messageNodes.Last();
                string message = latest.Attribute("text")?.Value;

                string sender = doc.Descendants("node")
                    .FirstOrDefault(n => n.Attribute("resource-id")?.Value == "com.samsung.android.messaging:id/composer_title")
                    ?.Attribute("text")?.Value ?? "Unknown";

                var container = latest.Ancestors("node")
                    .FirstOrDefault(n => n.Attribute("resource-id")?.Value == "com.samsung.android.messaging:id/bubble_list_item_container");

                string time = container?.Descendants("node")
                    .FirstOrDefault(n => n.Attribute("resource-id")?.Value == "com.samsung.android.messaging:id/base_list_item_info_date")
                    ?.Attribute("text")?.Value ?? "Unknown";

                string date = doc.Descendants("node")
                    .Where(n => n.Attribute("resource-id")?.Value == "com.samsung.android.messaging:id/bubble_list_date")
                    .Select(n => n.Attribute("text")?.Value)
                    .LastOrDefault() ?? "Unknown";

                _logger.WriteLine("✓ SMS parsed successfully");

                return new SmsData
                {
                    Sender = sender,
                    Date = date,
                    Time = time,
                    Message = message
                };
            }
            catch (Exception ex)
            {
                _logger.WriteLine($"Parse error: {ex.Message}");
                return null;
            }
        }

        public void DebugXml(string xmlPath)
        {
            try
            {
                XDocument doc = XDocument.Load(xmlPath);

                var nodes = doc.Descendants("node")
                    .Where(n => n.Attribute("resource-id") != null)
                    .Select(n => new
                    {
                        Id = n.Attribute("resource-id")?.Value,
                        Text = n.Attribute("text")?.Value ?? ""
                    })
                    .Distinct()
                    .ToList();

                _logger.WriteLine($"\n=== {nodes.Count} Resource IDs Found ===\n");

                foreach (var node in nodes.Take(50))
                {
                    _logger.WriteLine($"ID: {node.Id}");
                    if (!string.IsNullOrEmpty(node.Text) && node.Text.Length < 100)
                        _logger.WriteLine($"   Text: {node.Text}");
                }

                _logger.WriteLine("\n===\n");
            }
            catch (Exception ex)
            {
                _logger.WriteLine($"Debug error: {ex.Message}");
            }
        }

        public void RunAdb(string arguments)
        {
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = "adb",
                Arguments = arguments,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            try
            {
                using (Process p = Process.Start(psi))
                {
                    p.WaitForExit(15000);
                }
            }
            catch { }
        }
    }
}
