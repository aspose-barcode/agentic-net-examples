// Title: Export MaxiCode generator settings to XML
// Description: Demonstrates how to configure a MaxiCode barcode generator and export its settings to an XML file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and MaxiCode-specific parameters. Developers often need to customize barcode appearance and export configuration for reuse or auditing. The snippet shows typical steps for setting dimensions, mode, encoding, colors, and persisting settings via ExportToXml.
// Prompt: Export the MaxiCode generator settings to "maxicode.xml".
// Tags: maxicode, barcode, export, xml, aspose.barcode, generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates exporting MaxiCode barcode generator settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that configures a MaxiCode generator and saves its settings.
    /// </summary>
    static void Main()
    {
        // Initialize the barcode generator with MaxiCode type and sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, "Sample"))
        {
            // Set the X-dimension (module size) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 5f;

            // Configure MaxiCode-specific options
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode4;
            generator.Parameters.Barcode.MaxiCode.EncodeMode = MaxiCodeEncodeMode.Auto;
            generator.Parameters.Barcode.MaxiCode.AspectRatio = 1f;

            // Define visual appearance: barcode color and background color
            generator.Parameters.Barcode.BarColor = Color.Black;
            generator.Parameters.BackColor = Color.White;

            // Export the configured settings to an XML file
            generator.ExportToXml("maxicode.xml");
        }

        // Notify the user that the export was successful
        Console.WriteLine("MaxiCode settings exported to maxicode.xml");
    }
}