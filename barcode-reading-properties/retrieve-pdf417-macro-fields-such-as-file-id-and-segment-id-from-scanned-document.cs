// Title: Retrieve PDF417 Macro Fields from a Scanned Barcode
// Description: Demonstrates generating a Macro PDF417 barcode, saving it as an image, and reading back macro fields such as file ID, segment ID, and segment count.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category, focusing on Macro PDF417 symbology. It showcases the use of BarcodeGenerator for creating Macro PDF417 barcodes and BarCodeReader for extracting extended PDF417 macro information. Developers working with document scanning, inventory tracking, or secure data encoding often need to embed and later retrieve macro fields to link related barcode segments.
// Prompt: Retrieve PDF417 macro fields such as file ID and segment ID from a scanned document.
// Tags: pdf417, macro, barcode, generation, recognition, extended, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Macro PDF417 barcode, saves it to disk,
/// and then reads the barcode to extract its macro fields (file ID, segment ID, segment count).
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, verifies its creation,
    /// and reads macro information from the saved image.
    /// </summary>
    static void Main()
    {
        // -----------------------------------------------------------------
        // Prepare temporary directory and file path for the barcode image
        // -----------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "Pdf417MacroDemo");
        Directory.CreateDirectory(tempDir);
        string barcodePath = Path.Combine(tempDir, "macroPdf417.png");

        // ---------------------------------------------------------------
        // Generate a Macro PDF417 barcode with sample macro field values
        // ---------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "SampleData"))
        {
            // Set basic barcode appearance
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.Pdf417.Columns = 4;

            // Define macro-specific fields
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileID = 12345678;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 12;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 20;

            // Save the generated barcode as a PNG image
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // ---------------------------------------------------------------
        // Verify that the barcode image was successfully created
        // ---------------------------------------------------------------
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to generate the barcode image.");
            return;
        }

        // ---------------------------------------------------------------
        // Read the barcode image and extract macro fields using BarCodeReader
        // ---------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.MacroPdf417))
        {
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                Console.WriteLine("CodeText: " + result.CodeText);
                Console.WriteLine("MacroPdf417FileID: " + result.Extended.Pdf417.MacroPdf417FileID);
                Console.WriteLine("MacroPdf417SegmentID: " + result.Extended.Pdf417.MacroPdf417SegmentID);
                Console.WriteLine("MacroPdf417SegmentsCount: " + result.Extended.Pdf417.MacroPdf417SegmentsCount);
            }
        }
    }
}