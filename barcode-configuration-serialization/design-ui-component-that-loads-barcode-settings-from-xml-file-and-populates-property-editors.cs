// Title: Barcode Settings XML Export and Import Demo
// Description: Demonstrates exporting barcode generator settings to an XML file and re‑importing them to verify configuration values.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to persist barcode configuration using ExportToXml and ImportFromXml. It highlights key API classes such as BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, which developers commonly use to save and restore barcode settings for UI components, configuration files, or automated workflows.
// Prompt: Design a UI component that loads barcode settings from an XML file and populates property editors.
// Tags: barcode symbology, export, import, xml, settings, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Provides a console demonstration of exporting barcode generator settings to XML,
/// importing them back, and displaying selected configuration values.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo application.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Setup temporary working directory and file paths
        // --------------------------------------------------------------------
        string tempDir = Path.Combine(Path.GetTempPath(), "BarcodeXmlDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string xmlPath = Path.Combine(tempDir, "generatorConfig.xml");
        string imagePath = Path.Combine(tempDir, "sample.png");

        // --------------------------------------------------------------------
        // Create a sample barcode generator, configure its properties,
        // save an image, and export the configuration to an XML file
        // --------------------------------------------------------------------
        using (var gen = new BarcodeGenerator(EncodeTypes.QR, "Demo123"))
        {
            gen.Parameters.Barcode.XDimension.Point = 2f;
            gen.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            gen.Parameters.BackColor = Aspose.Drawing.Color.White;
            gen.Parameters.CaptionAbove.Text = "Sample QR";
            gen.Parameters.CaptionAbove.Font.FamilyName = "Arial";
            gen.Parameters.CaptionAbove.Font.Size.Point = 12f;
            gen.Parameters.RotationAngle = 0f;

            // Save the generated barcode image as PNG
            gen.Save(imagePath, BarCodeImageFormat.Png);

            // Export the current generator settings to XML
            gen.ExportToXml(xmlPath);
        }

        // --------------------------------------------------------------------
        // Verify that the XML file was created, then import the settings
        // and display selected properties to the console
        // --------------------------------------------------------------------
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine("XML configuration file not found: " + xmlPath);
            return;
        }

        using (var loadedGen = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            Console.WriteLine("Loaded Barcode Settings:");
            Console.WriteLine($"Symbology: {loadedGen.BarcodeType?.GetType().Name ?? "Unknown"}");
            Console.WriteLine($"CodeText: {loadedGen.CodeText}");
            Console.WriteLine($"XDimension (points): {loadedGen.Parameters.Barcode.XDimension.Point}");
            Console.WriteLine($"BarColor: {loadedGen.Parameters.Barcode.BarColor}");
            Console.WriteLine($"BackColor: {loadedGen.Parameters.BackColor}");
            Console.WriteLine($"CaptionAbove Text: {loadedGen.Parameters.CaptionAbove.Text}");
            Console.WriteLine($"CaptionAbove Font: {loadedGen.Parameters.CaptionAbove.Font.FamilyName}, Size {loadedGen.Parameters.CaptionAbove.Font.Size.Point}");
            Console.WriteLine($"RotationAngle: {loadedGen.Parameters.RotationAngle}");
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and directory (optional)
        // --------------------------------------------------------------------
        try
        {
            if (File.Exists(imagePath)) File.Delete(imagePath);
            if (File.Exists(xmlPath)) File.Delete(xmlPath);
            Directory.Delete(tempDir, true);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program outcome
        }
    }
}