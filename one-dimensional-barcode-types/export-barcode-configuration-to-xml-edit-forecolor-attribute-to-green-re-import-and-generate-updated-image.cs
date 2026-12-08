// Title: Export and Modify Barcode Configuration via XML
// Description: Demonstrates exporting a barcode generator's settings to an XML file, editing the bar color to green, re‑importing the configuration, and creating an updated barcode image.
// Category-Description: This example belongs to the Aspose.BarCode configuration management category. It shows how to use BarcodeGenerator.ExportToXml, edit the resulting XML, and reload the settings with BarcodeGenerator.ImportFromXml. Typical use cases include persisting barcode settings, batch editing, or integrating with external configuration tools. Developers often need to adjust visual properties such as colors, dimensions, or symbology without rebuilding the generator in code.
// Prompt: Export barcode configuration to XML, edit ForeColor attribute to green, re‑import, and generate updated image.
// Tags: barcode, export, xml, colormodification, code128, png, aspose.barcode, configuration

using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that exports a barcode configuration to XML, modifies the bar color,
/// re‑imports the configuration, and generates a new barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the export‑modify‑import workflow and saves the results.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary folder for the XML configuration and output image.
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeXmlDemo");
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the XML configuration and the generated PNG image.
        string xmlPath = Path.Combine(tempFolder, "config.xml");
        string imagePath = Path.Combine(tempFolder, "barcode.png");

        // --------------------------------------------------------------------
        // 1. Create an initial barcode generator and export its settings to XML.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set a specific X-dimension for the barcode bars.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Export the current configuration to an XML file.
            generator.ExportToXml(xmlPath);
        }

        // ---------------------------------------------------------------
        // 2. Load the exported XML and modify the BarColor element to Green.
        // ---------------------------------------------------------------
        XDocument doc = XDocument.Load(xmlPath);
        var barColorElement = doc.Descendants("BarColor").FirstOrDefault();
        if (barColorElement != null)
        {
            barColorElement.Value = "Green";
        }
        doc.Save(xmlPath);

        // ---------------------------------------------------------------
        // 3. Import the modified configuration and generate the updated image.
        // ---------------------------------------------------------------
        using (var generator = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated files for verification.
        Console.WriteLine($"XML configuration saved at: {xmlPath}");
        Console.WriteLine($"Generated barcode image saved at: {imagePath}");
    }
}