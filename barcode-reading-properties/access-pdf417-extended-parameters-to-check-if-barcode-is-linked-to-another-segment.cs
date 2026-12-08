// Title: Access PDF417 Linked Parameter Demo
// Description: Demonstrates how to generate a PDF417 barcode with the IsLinked flag set and then read the barcode to verify the linked state.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on PDF417 symbology extended parameters. It shows usage of BarcodeGenerator, BarCodeReader, and the Pdf417 extended properties to control and inspect the IsLinked attribute, a common requirement when creating multi‑segment PDF417 codes for document workflows.
// Prompt: Access PDF417 extended parameters to check if the barcode is linked to another segment.
// Tags: pdf417, linked, barcode generation, barcode recognition, extended parameters, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that creates a PDF417 barcode with the IsLinked property enabled,
/// saves it to a temporary file, and then reads the barcode to display its linked state.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo. Generates a PDF417 barcode, saves it, and reads back the IsLinked flag.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary output directory for the generated barcode image.
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "Pdf417LinkedDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the full path for the barcode image file.
        string barcodePath = Path.Combine(outputDir, "linked.png");

        // ---------------------------------------------------------------
        // Generate a PDF417 barcode with the IsLinked extended parameter set.
        // ---------------------------------------------------------------
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample linked barcode"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Enable the IsLinked flag to indicate this barcode is part of a linked segment.
            generator.Parameters.Barcode.Pdf417.IsLinked = true;

            // Save the generated barcode as a PNG image.
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // -------------------------------------------------
        // Verify that the barcode image file was created.
        // -------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------
        // Read the barcode from the saved image and output its extended data.
        // --------------------------------------------------------------
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.Pdf417))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine($"CodeType: {result.CodeTypeName}");
                Console.WriteLine($"CodeText: {result.CodeText}");
                Console.WriteLine($"IsLinked: {result.Extended.Pdf417.IsLinked}");
            }
        }
    }
}