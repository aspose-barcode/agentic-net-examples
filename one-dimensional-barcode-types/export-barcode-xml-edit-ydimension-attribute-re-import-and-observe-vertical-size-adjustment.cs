// Title: Export Barcode to XML, Modify YDimension, and Re‑Import to Adjust Height
// Description: Demonstrates exporting a barcode's configuration to XML, editing the YDimension attribute to change vertical size, re‑importing the XML, and generating a new barcode image with the updated height.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and configuration category. It shows how to use BarcodeGenerator to export settings to XML, manipulate XML elements such as YDimension, and import the modified XML back into a BarcodeGenerator. Developers often need to programmatically adjust barcode dimensions, persist configurations, or integrate with external XML workflows, making these APIs essential for dynamic barcode rendering.
// Prompt: Export barcode XML, edit YDimension attribute, re‑import, and observe vertical size adjustment.
// Tags: barcode, xml, ydimension, height, export, import, aspose.barcode, code128, png

using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that exports a barcode configuration to XML, modifies the YDimension,
/// re‑imports the XML, and compares the resulting image heights.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode, exports its state to XML, edits YDimension,
    /// re‑imports the XML, and outputs the original and modified image heights.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary working folder for all generated files.
        string workFolder = Path.Combine(Path.GetTempPath(), "BarcodeXmlDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Define file paths for the original image, modified image, and XML state.
        string originalImagePath = Path.Combine(workFolder, "original.png");
        string modifiedImagePath = Path.Combine(workFolder, "modified.png");
        string xmlPath = Path.Combine(workFolder, "state.xml");

        // 1. Generate the initial barcode and export its configuration to XML.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set module width (XDimension) to 2 points; keep AutoSizeMode at default (None).
            generator.Parameters.Barcode.XDimension.Point = 2f;
            generator.Save(originalImagePath, BarCodeImageFormat.Png);
            generator.ExportToXml(xmlPath);
        }

        // 2. Load the exported XML and edit the YDimension (vertical size) element.
        XDocument doc = XDocument.Load(xmlPath);
        XElement yDimElement = doc.Descendants("YDimension").FirstOrDefault();
        if (yDimElement != null)
        {
            // Update existing YDimension value.
            yDimElement.Value = "20";
        }
        else
        {
            // If YDimension is missing, add it under the <Barcode> element.
            XElement barcodeElement = doc.Descendants("Barcode").FirstOrDefault();
            if (barcodeElement != null)
            {
                barcodeElement.Add(new XElement("YDimension", "20"));
            }
        }
        doc.Save(xmlPath);

        // 3. Import the modified XML back into a BarcodeGenerator and create a new image.
        BarcodeGenerator modifiedGenerator = BarcodeGenerator.ImportFromXml(xmlPath);
        modifiedGenerator.Save(modifiedImagePath, BarCodeImageFormat.Png);

        // 4. Load both images to compare their heights (vertical size).
        int originalHeight;
        int modifiedHeight;
        using (Image img = Image.FromFile(originalImagePath))
        {
            originalHeight = img.Height;
        }
        using (Image img = Image.FromFile(modifiedImagePath))
        {
            modifiedHeight = img.Height;
        }

        // Output the height comparison to the console.
        Console.WriteLine($"Original image height: {originalHeight}");
        Console.WriteLine($"Modified image height: {modifiedHeight}");

        // 5. Cleanup temporary files and folder (optional).
        try
        {
            File.Delete(originalImagePath);
            File.Delete(modifiedImagePath);
            File.Delete(xmlPath);
            Directory.Delete(workFolder);
        }
        catch
        {
            // Ignore any errors during cleanup.
        }
    }
}