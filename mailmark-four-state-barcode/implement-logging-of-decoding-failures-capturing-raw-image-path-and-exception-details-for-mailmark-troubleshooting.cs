// Title: Mailmark 4-State Barcode Generation and Decoding with Failure Logging
// Description: Demonstrates generating a Mailmark 4‑state barcode, saving it as PNG, and decoding it while logging any generation or decoding failures for troubleshooting.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, focusing on ComplexBarcode operations such as Mailmark. It showcases the use of MailmarkCodetext, ComplexBarcodeGenerator, and BarCodeReader to create and read barcodes. Developers working with postal or logistics solutions often need to generate Mailmark symbols and reliably capture decoding issues for analysis.
// Prompt: Implement logging of decoding failures, capturing raw image path and exception details for Mailmark troubleshooting.
// Tags: mailmark, barcode, generation, decoding, logging, aspose.barcode, complexbarcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a Mailmark 4‑state barcode, saves it to a temporary file,
/// attempts to decode it, and logs any errors encountered during generation or decoding.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare temporary output directory and file paths
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "MailmarkDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);
        string imagePath = Path.Combine(outputDir, "Mailmark4State.png");
        string logPath = Path.Combine(outputDir, "decode_log.txt");

        // --------------------------------------------------------------------
        // Generate Mailmark 4‑state barcode and save as PNG
        // --------------------------------------------------------------------
        try
        {
            var mailmark = new MailmarkCodetext
            {
                Format = 4,
                VersionID = 1,
                Class = "0",
                SupplychainID = 384224,
                ItemID = 16563762,
                DestinationPostCodePlusDPS = "EF61AH8T "
            };

            using (var generator = new ComplexBarcodeGenerator(mailmark))
            {
                // Set module size (X‑dimension) to 4 pixels for better readability
                generator.Parameters.Barcode.XDimension.Pixels = 4;
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }
        catch (Exception ex)
        {
            // Log generation failure and abort execution
            File.AppendAllText(logPath, $"[{DateTime.Now}] Error generating barcode: {ex}{Environment.NewLine}");
            Console.WriteLine("Generation failed. See log for details.");
            return;
        }

        // --------------------------------------------------------------------
        // Attempt to read the generated Mailmark barcode
        // --------------------------------------------------------------------
        try
        {
            BaseDecodeType decodeType = DecodeType.Mailmark;
            using (var reader = new BarCodeReader(imagePath, decodeType))
            {
                var results = reader.ReadBarCodes();

                if (results.Length == 0)
                {
                    // No barcode detected – log the incident for troubleshooting
                    File.AppendAllText(logPath, $"[{DateTime.Now}] No barcode detected in image: {imagePath}{Environment.NewLine}");
                    Console.WriteLine("No barcode detected. Logged failure.");
                }
                else
                {
                    // Output decoded text(s) to console
                    foreach (var result in results)
                    {
                        Console.WriteLine($"Decoded text: {result.CodeText}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log any exception that occurs during decoding, including the image path
            File.AppendAllText(logPath, $"[{DateTime.Now}] Exception while decoding image '{imagePath}': {ex}{Environment.NewLine}");
            Console.WriteLine("Decoding threw an exception. See log for details.");
        }
    }
}