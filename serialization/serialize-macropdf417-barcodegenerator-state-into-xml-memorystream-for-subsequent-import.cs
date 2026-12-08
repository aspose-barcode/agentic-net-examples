// Title: Serialize and Import MacroPdf417 BarcodeGenerator State via XML
// Description: Demonstrates exporting a MacroPdf417 barcode generator configuration to an XML MemoryStream and re‑importing it to recreate the same barcode image.
// Category-Description: This example belongs to the Aspose.BarCode generation and serialization category. It showcases the use of BarcodeGenerator, its Parameters, and the ExportToXml / ImportFromXml APIs to persist barcode settings. Typical scenarios include saving barcode configurations for later reuse, transferring settings between services, or version‑controlled storage. Developers working with barcode generation often need to serialize generator state to XML or JSON for backup, cloning, or distributed processing.
// Prompt: Serialize a MacroPdf417 BarcodeGenerator state into an XML MemoryStream for subsequent import.
// Tags: macropdf417, barcode generation, xml serialization, import, export, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates serialization of a MacroPdf417 <see cref="BarcodeGenerator"/> to XML and subsequent import.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a MacroPdf417 barcode, saves its image, serializes its state to XML,
    /// imports the state back, and saves the imported barcode image.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary output directory for the generated images
        string outputDir = Path.Combine(Path.GetTempPath(), "MacroPdf417Demo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Create a MacroPdf417 barcode generator and configure its parameters
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "Aspose.Barcode"))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.Pdf417.Columns = 4;
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileID = 12345678;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 12;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 20;

            // Export the generator's state to an in‑memory XML stream
            using (MemoryStream xmlStream = new MemoryStream())
            {
                generator.ExportToXml(xmlStream);
                xmlStream.Position = 0; // Reset stream position for reading

                // Save the original barcode image to the output directory
                string originalPath = Path.Combine(outputDir, "Original.png");
                generator.Save(originalPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Original barcode saved to: {originalPath}");

                // Import a new generator instance from the previously exported XML stream
                using (BarcodeGenerator importedGenerator = BarcodeGenerator.ImportFromXml(xmlStream))
                {
                    // Save the barcode image generated from the imported state
                    string importedPath = Path.Combine(outputDir, "Imported.png");
                    importedGenerator.Save(importedPath, BarCodeImageFormat.Png);
                    Console.WriteLine($"Imported barcode saved to: {importedPath}");
                }
            }
        }

        Console.WriteLine("Serialization and import completed successfully.");
    }
}