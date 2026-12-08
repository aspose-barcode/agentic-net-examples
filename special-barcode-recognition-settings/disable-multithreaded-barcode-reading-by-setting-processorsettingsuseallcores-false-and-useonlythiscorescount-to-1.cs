// Title: Disable multithreaded barcode reading in Aspose.BarCode
// Description: Demonstrates how to generate a Code128 barcode, configure Aspose.BarCode to use a single CPU core for reading, and decode the barcode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It shows usage of BarcodeGenerator, BarCodeReader, and ProcessorSettings to control threading behavior during barcode decoding. Developers often need to limit CPU usage in server or CI environments, making single‑threaded reading essential for predictable performance.
// Prompt: Disable multithreaded barcode reading by setting ProcessorSettings.UseAllCores false and UseOnlyThisCoresCount to 1.
// Tags: barcode generation, barcode recognition, single thread, processor settings, code128, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates disabling multithreaded barcode reading using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, configures single‑threaded reading, decodes the barcode, and cleans up temporary files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define the full path for the generated barcode image
        string barcodePath = Path.Combine(tempFolder, "sample.png");

        // Generate a simple Code128 barcode and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Parameters.Barcode.BarColor = Color.Black;   // Set barcode color
            generator.Parameters.BackColor = Color.White;          // Set background color
            generator.Save(barcodePath, BarCodeImageFormat.Png);   // Save image to file
        }

        // Disable multithreaded reading by configuring ProcessorSettings
        BarCodeReader.ProcessorSettings.UseAllCores = false;          // Do not use all available cores
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = 1;    // Restrict to a single core
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = 0; // No extra threads

        // Read the barcode using the single‑threaded settings
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            reader.ReadBarCodes(); // Perform the decoding operation

            Console.WriteLine($"Found {reader.FoundCount} barcode(s):");
            foreach (BarCodeResult result in reader.FoundBarCodes)
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Clean up temporary files and folder
        try
        {
            if (File.Exists(barcodePath))
                File.Delete(barcodePath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program exit
        }
    }
}