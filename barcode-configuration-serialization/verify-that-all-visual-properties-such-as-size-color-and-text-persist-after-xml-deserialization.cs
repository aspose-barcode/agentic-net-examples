// Title: Persist Barcode Visual Properties via XML Serialization
// Description: Demonstrates how to serialize a barcode generator's visual settings to XML and verify that size, color, and text attributes are retained after deserialization.
// Category-Description: This example belongs to the Aspose.BarCode serialization category, illustrating the use of BarcodeGenerator.ExportToXml and BarcodeGenerator.ImportFromXml. Developers working with barcode generation often need to persist configuration for later reuse, such as saving visual styles, dimensions, and text formatting. The snippet shows typical API classes like BarcodeGenerator, EncodeTypes, and visual parameter objects, helping developers understand how to maintain consistent barcode appearance across sessions.
// Prompt: Verify that all visual properties such as size, color, and text persist after XML deserialization.
// Tags: barcode, serialization, xml, visual-properties, code128, aspose.barcode, exporttoxml, importfromxml

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that exports barcode visual settings to XML,
/// then imports them back and validates that all properties persist.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs export, import, and verification of barcode visual properties.
    /// </summary>
    static void Main()
    {
        // Prepare a temporary file path for the XML representation of the barcode generator state.
        string xmlPath = Path.Combine(Path.GetTempPath(), "barcode_state_" + Guid.NewGuid().ToString("N") + ".xml");

        // Create a barcode generator with specific visual properties.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample123"))
        {
            // Set bar and background colors.
            generator.Parameters.Barcode.BarColor = Color.Blue;
            generator.Parameters.BackColor = Color.LightGray;

            // Set dimensions: X-dimension (module width) and bar height.
            generator.Parameters.Barcode.XDimension.Point = 2.5f;
            generator.Parameters.Barcode.BarHeight.Point = 50f;

            // Configure code text appearance: location, font, and color.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;
            generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = "Helvetica";
            generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 14f;
            generator.Parameters.Barcode.CodeTextParameters.Color = Color.DarkRed;

            // Export the current generator state to an XML file.
            generator.ExportToXml(xmlPath);
        }

        // Verify that the XML file was successfully created.
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine("Failed to create XML file.");
            return;
        }

        // Import a new barcode generator instance from the previously saved XML.
        using (var imported = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            bool allMatch = true;

            // Validate bar color.
            if (imported.Parameters.Barcode.BarColor.ToArgb() != Color.Blue.ToArgb())
            {
                Console.WriteLine("BarColor mismatch.");
                allMatch = false;
            }

            // Validate background color.
            if (imported.Parameters.BackColor.ToArgb() != Color.LightGray.ToArgb())
            {
                Console.WriteLine("BackColor mismatch.");
                allMatch = false;
            }

            // Validate X-dimension (module width).
            if (Math.Abs(imported.Parameters.Barcode.XDimension.Point - 2.5f) > 0.001f)
            {
                Console.WriteLine("XDimension mismatch.");
                allMatch = false;
            }

            // Validate bar height.
            if (Math.Abs(imported.Parameters.Barcode.BarHeight.Point - 50f) > 0.001f)
            {
                Console.WriteLine("BarHeight mismatch.");
                allMatch = false;
            }

            // Validate code text location.
            if (imported.Parameters.Barcode.CodeTextParameters.Location != CodeLocation.Below)
            {
                Console.WriteLine("CodeText location mismatch.");
                allMatch = false;
            }

            // Validate font family.
            if (imported.Parameters.Barcode.CodeTextParameters.Font.FamilyName != "Helvetica")
            {
                Console.WriteLine("Font family mismatch.");
                allMatch = false;
            }

            // Validate font size.
            if (Math.Abs(imported.Parameters.Barcode.CodeTextParameters.Font.Size.Point - 14f) > 0.001f)
            {
                Console.WriteLine("Font size mismatch.");
                allMatch = false;
            }

            // Validate code text color.
            if (imported.Parameters.Barcode.CodeTextParameters.Color.ToArgb() != Color.DarkRed.ToArgb())
            {
                Console.WriteLine("CodeText color mismatch.");
                allMatch = false;
            }

            // Output overall verification result.
            Console.WriteLine(allMatch
                ? "All visual properties persisted after XML deserialization."
                : "Some visual properties did not persist.");
        }

        // Clean up the temporary XML file.
        try
        {
            File.Delete(xmlPath);
        }
        catch
        {
            // Ignoring any errors during cleanup.
        }
    }
}