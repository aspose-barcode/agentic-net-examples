// Title: Generate Macro PDF417 barcode from XML with updated segment count
// Description: Demonstrates importing a BarcodeGenerator configuration from XML, modifying the MacroPdf417SegmentsCount, and saving the barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to persist generator settings using ExportToXml/ImportFromXml, adjust PDF417 macro parameters, and produce image output. Developers working with macro PDF417 barcodes often need to store and reuse configurations, change segment counts for multi-part barcodes, and generate PNG files for web or print use.
// Prompt: Import generator XML, set MacroPdf417SegmentsCount, and generate PNG barcode with updated settings.
// Tags: macro pdf417, barcode generation, xml import, segment count, png output, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a Macro PDF417 barcode, exports its configuration to XML,
/// re-imports the configuration, updates the segment count, and saves the barcode as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the barcode generation workflow.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary working directory to store intermediate files
        string workDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the XML configuration and the resulting PNG image
        string xmlPath = Path.Combine(workDir, "generator.xml");
        string pngPath = Path.Combine(workDir, "barcode.png");

        // Step 1: Create a BarcodeGenerator, configure Macro PDF417 parameters, and export its state to XML
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.MacroPdf417, "SampleText"))
        {
            // Set visual density of the barcode
            gen.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure Macro PDF417 specific properties
            gen.Parameters.Barcode.Pdf417.MacroPdf417FileID = 12345;
            gen.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 1;
            gen.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 5; // initial segment count

            // Persist the generator configuration to an XML file
            gen.ExportToXml(xmlPath);
        }

        // Step 2: Import the generator configuration from XML, modify the segment count, and generate the PNG barcode
        using (BarcodeGenerator gen = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            // Update the Macro PDF417 segment count to reflect the new total number of segments
            gen.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 10;

            // Save the generated barcode image as a PNG file
            gen.Save(pngPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine("Barcode generated at: " + pngPath);
    }
}