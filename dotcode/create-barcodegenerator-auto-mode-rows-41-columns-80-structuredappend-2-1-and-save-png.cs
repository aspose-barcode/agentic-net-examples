// Title: Generate QR Code with Auto Encode Mode and Structured Append, Save as PNG
// Description: Demonstrates creating a QR barcode using Aspose.BarCode, configuring auto‑encode mode, setting Structured Append parameters, adjusting PDF417 dimensions, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of BarcodeGenerator, EncodeTypes, QREncodeMode, StructuredAppend, and BarCodeImageFormat classes to produce QR codes with advanced settings. Typical scenarios include generating machine‑readable data for mobile apps, inventory systems, or marketing materials where structured append and auto‑encoding are required.
// Prompt: Create a BarcodeGenerator, Auto mode, rows 41, columns 80, StructuredAppend 2/1, and save PNG.
// Tags: qr,structuredappend,auto,encode,barcode,generation,png,aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a QR barcode with auto‑encode mode,
/// configures Structured Append, sets PDF417 dimensions, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Output file path for the generated barcode image
        string outputPath = "barcode.png";

        // Initialize the barcode generator for QR symbology with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample"))
        {
            // ------------------------------------------------------------
            // Configure QR specific settings
            // ------------------------------------------------------------

            // Set QR to Auto encode mode (automatically selects the most efficient encoding)
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Auto;

            // Configure Structured Append:
            //   TotalCount = 2 (total number of symbols in the sequence)
            //   SequenceIndicator = 1 (position of this symbol in the sequence)
            //   ParityByte = 0 (optional parity byte, set to zero for this example)
            var sa = generator.Parameters.Barcode.QR.StructuredAppend;
            sa.TotalCount = 2;
            sa.SequenceIndicator = 1;
            sa.ParityByte = 0;

            // ------------------------------------------------------------
            // Set PDF417 dimensions (required by the task, though they do not affect QR output)
            // ------------------------------------------------------------
            generator.Parameters.Barcode.Pdf417.Rows = 41;
            generator.Parameters.Barcode.Pdf417.Columns = 80;

            // ------------------------------------------------------------
            // Save the generated barcode as a PNG image
            // ------------------------------------------------------------
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}