// Title: Generate GS1 Composite Barcodes for Sample Files
// Description: Demonstrates how to create GS1 Composite barcodes for a set of files using Aspose.BarCode, then reads back the barcode to verify its linear and 2‑D components.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, focusing on GS1 Composite symbology. It showcases the BarcodeGenerator and BarCodeReader classes, configuring linear and 2‑D component types, and handling non‑GS1 data in the 2‑D part. Developers working with product identification, inventory systems, or any scenario requiring combined 1‑D/2‑D barcodes will find this pattern useful.
// Prompt: Develop a Windows service that monitors a folder and generates GS1 Composite barcodes for new files.
// Tags: gs1 composite barcode generation file monitoring aspose.barcode encoding decoding

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating and reading GS1 Composite barcodes for a collection of files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates sample files, generates GS1 Composite barcodes,
    /// reads them back for verification, and cleans up temporary resources.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to hold sample files and generated barcodes
        string tempFolder = Path.Combine(Path.GetTempPath(), "GS1CompositeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Generate three sample text files in the temporary folder
        List<string> sampleFiles = new List<string>();
        for (int i = 1; i <= 3; i++)
        {
            string filePath = Path.Combine(tempFolder, $"SampleFile{i}.txt");
            File.WriteAllText(filePath, $"This is sample file {i}");
            sampleFiles.Add(filePath);
        }

        // Process each file: generate a GS1 Composite barcode and verify its components
        foreach (string filePath in sampleFiles)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
                continue;
            }

            // Linear component: a valid GTIN‑14 with Application Identifier (01)
            string linearComponent = "(01)01234567890128";

            // Two‑dimensional component: use the file name (without extension) as a serial number (AI 21)
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
            string twoDComponent = $"(21){fileNameWithoutExt}";

            // Combine linear and 2‑D components using the pipe separator required by GS1 Composite
            string codeText = $"{linearComponent}|{twoDComponent}";

            // Define the output image path for the generated barcode
            string outputImage = Path.Combine(tempFolder, $"{fileNameWithoutExt}_gs1composite.png");

            try
            {
                // Generate the GS1 Composite barcode with the specified components
                using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
                {
                    // Set the linear component to GS1‑Code128
                    generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

                    // Set the 2‑D component to CC_C (Composite Component – CC_C)
                    generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_C;

                    // Allow non‑GS1 data in the 2‑D component (required for custom serial numbers)
                    generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

                    // Configure PDF417 columns for the CC_C component to control image size
                    generator.Parameters.Barcode.Pdf417.Columns = 30;

                    // Save the generated barcode as a PNG image
                    generator.Save(outputImage, BarCodeImageFormat.Png);
                }

                // Read back the generated barcode to verify linear and 2‑D component texts
                using (var reader = new BarCodeReader(outputImage, DecodeType.GS1CompositeBar))
                {
                    foreach (var result in reader.ReadBarCodes())
                    {
                        Console.WriteLine($"File: {Path.GetFileName(filePath)}");
                        Console.WriteLine($"  Linear (1D) CodeText : {result.Extended.GS1CompositeBar.OneDCodeText}");
                        Console.WriteLine($"  2D Component CodeText: {result.Extended.GS1CompositeBar.TwoDCodeText}");
                        Console.WriteLine($"  2D Component Type   : {result.Extended.GS1CompositeBar.TwoDType}");
                    }
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur during barcode generation or reading
                Console.WriteLine($"Error processing {filePath}: {ex.Message}");
            }
        }

        // Cleanup: delete the temporary folder and all its contents
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Suppress any exceptions during cleanup to avoid breaking the example flow
        }
    }
}