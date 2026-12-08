// Title: Export QR barcode state to XML, modify YDimension, and re‑render
// Description: Demonstrates exporting a QR code's configuration to XML, editing the YDimension element, and re‑generating the barcode to observe the effect.
// Category-Description: This example belongs to the Aspose.BarCode state management category, illustrating how to use BarcodeGenerator to export and import barcode settings via XML. Developers commonly need to persist barcode configurations, adjust parameters programmatically, and re‑render images using classes like BarcodeGenerator, BarCodeImageFormat, and XDocument for XML manipulation.
// Prompt: Export barcode XML state, edit YDimension, re‑render to observe size change.
// Tags: qr, export, xml, ydimension, aspose.barcode, aspose.drawing, png

using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates exporting a QR barcode's state to XML, modifying the YDimension element,
/// and re‑rendering the barcode to show that unsupported properties are ignored.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR barcode, exports its state,
    /// attempts to modify YDimension in the XML, and re‑creates the barcode.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for all generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the original image, exported XML, and modified image
        string originalImagePath = Path.Combine(tempFolder, "original.png");
        string xmlPath = Path.Combine(tempFolder, "state.xml");
        string modifiedImagePath = Path.Combine(tempFolder, "modified.png");

        // ------------------------------------------------------------
        // Generate the initial QR barcode and export its configuration to XML
        // ------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample"))
        {
            // Set a specific XDimension (module width) for the barcode
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Save the barcode image as PNG
            generator.Save(originalImagePath, BarCodeImageFormat.Png);

            // Export the current barcode settings to an XML file
            generator.ExportToXml(xmlPath);
        }

        // ------------------------------------------------------------
        // Load the exported XML and attempt to edit the YDimension element
        // (YDimension is not a supported property, so this is for demonstration)
        // ------------------------------------------------------------
        XDocument doc = XDocument.Load(xmlPath);
        XElement yDimElement = doc.Descendants("YDimension").FirstOrDefault();

        if (yDimElement == null)
        {
            // Add a placeholder YDimension element if it does not exist
            XElement barcodeElem = doc.Descendants("Barcode").FirstOrDefault();
            if (barcodeElem != null)
            {
                barcodeElem.Add(new XElement("YDimension", "5"));
            }
        }
        else
        {
            // Update the existing YDimension value
            yDimElement.Value = "5";
        }

        // Save the modified XML back to disk
        doc.Save(xmlPath);

        // ------------------------------------------------------------
        // Import the modified XML state and re‑render the barcode
        // ------------------------------------------------------------
        using (var generatorModified = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            // YDimension is ignored because it is not a valid property; the barcode renders with default settings
            generatorModified.Save(modifiedImagePath, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated files and a note about YDimension handling
        Console.WriteLine("Original barcode saved to: " + originalImagePath);
        Console.WriteLine("Exported XML saved to: " + xmlPath);
        Console.WriteLine("Modified barcode saved to: " + modifiedImagePath);
        Console.WriteLine("Note: YDimension is not a supported property in Aspose.BarCode; the modification is ignored during rendering.");
    }
}