using System;
using System.IO;

namespace SamsungSmsReader
{
    public class App
    {
        private readonly SmsReaderService _smsReaderService;
        private readonly Logger _logger;

        // Constructor Injection - dependencies are provided
        public App(SmsReaderService smsReaderService, Logger logger)
        {
            _smsReaderService = smsReaderService;
            _logger = logger;
        }

        public void Run()
        {
            _logger.WriteLine("╔════════════════════════════════════════╗");
            _logger.WriteLine("║   Samsung Messages SMS Reader (ADB)    ║");
            _logger.WriteLine("║      Professional Flow - DI Ready      ║");
            _logger.WriteLine("╚════════════════════════════════════════╝\n");

            try
            {
                // Step 1: Check device connection
                if (!_smsReaderService.IsDeviceConnected())
                {
                    _logger.WriteLine("[ERROR] Device not connected!");
                    return;
                }

                // Step 2: Check if screen is OFF and turn it ON
                _logger.WriteLine("[STEP 1/6] Checking screen status...");
                bool screenWasOff = !_smsReaderService.IsScreenOn();

                if (screenWasOff)
                {
                    _logger.WriteLine("Screen is OFF, turning it ON...");
                    _smsReaderService.WakeUpDevice();
                    System.Threading.Thread.Sleep(1500);
                }
                else
                {
                    _logger.WriteLine("Screen is already ON");
                }

                // Step 3: Go to home screen (clean state)
                _logger.WriteLine("\n[STEP 2/6] Going to home screen...");
                _smsReaderService.GoToHomeScreen();
                System.Threading.Thread.Sleep(1500);

                // Step 4: Open Samsung Messages
                string targetSender = "Sprinklr";
                _logger.WriteLine($"\n[STEP 3/6] Opening Samsung Messages for '{targetSender}'...");
                _smsReaderService.OpenSamsungMessagesThread(targetSender);
                System.Threading.Thread.Sleep(3000);

                // Step 5: Capture UI and read SMS
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string xmlFilePath = Path.Combine(baseDir, "window_dump.xml");
                string outputFilePath = Path.Combine(baseDir, "latest_sms.txt");

                _logger.WriteLine("[STEP 4/6] Capturing screen...");
                bool dumped = _smsReaderService.CaptureScreenXml(xmlFilePath);

                if (!dumped || !File.Exists(xmlFilePath))
                {
                    _logger.WriteLine("[ERROR] Failed to capture screen");
                    return;
                }

                _logger.WriteLine("[STEP 5/6] Reading SMS...");
                SmsData latestSms = _smsReaderService.ParseSamsungXml(xmlFilePath);

                if (latestSms != null)
                {
                    string fileContent = $"Sender: {latestSms.Sender}\n" +
                                         $"Date: {latestSms.Date}\n" +
                                         $"Time: {latestSms.Time}\n" +
                                         $"Message: {latestSms.Message}";

                    File.WriteAllText(outputFilePath, fileContent);

                    _logger.WriteLine($"\n✓ SMS EXTRACTED:");
                    _logger.WriteLine($"  From: {latestSms.Sender}");
                    _logger.WriteLine($"  Date: {latestSms.Date} {latestSms.Time}");
                    _logger.WriteLine($"  Message: {latestSms.Message}");
                    _logger.WriteLine($"\n✓ Saved to: {outputFilePath}");
                }
                else
                {
                    _logger.WriteLine("[ERROR] Could not parse SMS");
                    _smsReaderService.DebugXml(xmlFilePath);
                }

                // Step 6: Return to home screen
                _logger.WriteLine("\n[STEP 6/6] Returning to home screen...");
                _smsReaderService.GoToHomeScreen();
                System.Threading.Thread.Sleep(1000);

                // Step 7: Turn off screen (only if it was off initially)
                if (screenWasOff)
                {
                    _logger.WriteLine("\nTurning OFF screen (was off initially)...");
                    _smsReaderService.TurnOffScreen();
                    System.Threading.Thread.Sleep(1000);
                    _logger.WriteLine("✓ Screen OFF");
                }
                else
                {
                    _logger.WriteLine("\nLeaving screen ON (was already on)");
                }

                _logger.WriteLine("\n✓✓✓ AUTOMATION COMPLETE ✓✓✓");
            }
            catch (Exception ex)
            {
                _logger.WriteLine($"\n[FATAL ERROR] {ex.Message}");
            }
        }
    }
}
