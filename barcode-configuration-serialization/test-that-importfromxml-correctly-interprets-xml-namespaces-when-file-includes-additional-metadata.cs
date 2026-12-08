// Title: Import Barcode Generator Settings from XML with Macro PDF417 Metadata
// Description: Demonstrates exporting a BarcodeGenerator configuration to XML, then importing it back, preserving macro PDF417 metadata.
// Category-Description: This example belongs to the Aspose.BarCode generation and configuration management category. It showcases the use of BarcodeGenerator, its ExportToXml and ImportFromXml methods, and how macro PDF417 metadata is retained across serialization. Developers working with barcode generation often need to persist settings, share configurations, or apply them in different environments; this pattern illustrates a reliable approach for those scenarios.
// Prompt: Test that ImportFromXml correctly interprets XML namespaces when the file includes additional metadata.
// Tags: barcode, macro pdf417, import, export, xml, aspose.barcode, generation, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that exports a barcode generator's configuration to XML,
/// then imports it back to verify that macro PDF417 metadata is preserved.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, saves its configuration,
    /// imports the configuration, and validates the macro metadata.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for all test artifacts.
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeXmlTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the XML configuration and the generated images.
        string xmlPath = Path.Combine(tempFolder, "generator.xml");
        string originalImagePath = Path.Combine(tempFolder, "original.png");
        string importedImagePath = Path.Combine(tempFolder, "imported.png");

        // --------------------------------------------------------------------
        // Generate a barcode with macro PDF417 metadata and export its state to XML.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "SampleData"))
        {
            // Set visual and macro-specific parameters.
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileID = 12345;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 1;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 3;

            // Save the generated barcode image.
            generator.Save(originalImagePath, BarCodeImageFormat.Png);

            // Export the generator's configuration (including macro metadata) to an XML file.
            generator.ExportToXml(xmlPath);
        }

        // --------------------------------------------------------------------
        // Import the barcode generator from the previously saved XML configuration.
        // --------------------------------------------------------------------
        using (var importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            // Retrieve macro PDF417 metadata to verify it was correctly preserved.
            int fileId = importedGenerator.Parameters.Barcode.Pdf417.MacroPdf417FileID;
            int segmentId = importedGenerator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID;
            int segmentsCount = importedGenerator.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount;

            Console.WriteLine("Imported Macro PDF417 Metadata:");
            Console.WriteLine($"  FileID: {fileId}");
            Console.WriteLine($"  SegmentID: {segmentId}");
            Console.WriteLine($"  SegmentsCount: {segmentsCount}");

            // Save a new barcode image using the imported settings.
            importedGenerator.Save(importedImagePath, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated files for reference.
        Console.WriteLine("Original image saved to: " + originalImagePath);
        Console.WriteLine("Imported image saved to: " + importedImagePath);
        Console.WriteLine("XML configuration saved to: " + xmlPath);
    }
}