// Title: Export PDF417 barcode generator settings to XML
// Description: Demonstrates how to configure a PDF417 barcode generator, export its settings to an XML file, and save a sample barcode image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator and its Parameters to customize PDF417 symbology. It shows how to adjust dimensions, columns, rows, and aspect ratio, then export the configuration via ExportToXml. Developers working with barcode generation often need to persist generator settings for reuse or auditing, and this snippet provides a concise reference for that workflow.
// Prompt: Export the PDF417 generator settings to "pdf417_settings.xml".
// Tags: pdf417, barcode, export, xml, settings, generation, aspose.barcode, image, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates exporting PDF417 barcode generator settings to an XML file and saving a sample image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a PDF417 barcode, configures its parameters, exports settings to XML, and saves an image.
    /// </summary>
    static void Main()
    {
        // Define the output paths for the XML settings file and the barcode image.
        string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "pdf417_settings.xml");
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "pdf417_sample.png");

        // Initialize the barcode generator for PDF417 symbology with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "SampleCode"))
        {
            // Configure barcode appearance and PDF417-specific parameters.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;          // Set module width in pixels.
            generator.Parameters.Barcode.Pdf417.Columns = 3;            // Number of columns.
            generator.Parameters.Barcode.Pdf417.Rows = 6;               // Number of rows.
            generator.Parameters.Barcode.Pdf417.AspectRatio = 3f;       // Aspect ratio of the barcode.

            // Export the current generator settings to an XML file.
            generator.ExportToXml(xmlPath);

            // Save the generated barcode as a PNG image.
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Inform the user where the settings file has been saved.
        Console.WriteLine($"Exported PDF417 settings to: {xmlPath}");
    }
}