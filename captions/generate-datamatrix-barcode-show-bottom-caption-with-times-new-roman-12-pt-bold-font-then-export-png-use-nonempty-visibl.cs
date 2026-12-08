// Title: Generate DataMatrix Barcode with Bottom Caption and Export to PNG
// Description: This example creates a DataMatrix barcode, adds a visible bottom caption using Times New Roman 12‑pt bold font, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation with caption customization. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce a DataMatrix symbol, configure caption properties, and export to PNG. Developers working on barcode creation, label design, or document automation often need to add readable text to barcodes, making this pattern essential for UI and reporting scenarios.
// Prompt: Generate a DataMatrix barcode, show bottom caption with Times New Roman 12 pt bold font, then export PNG. Use a nonempty visible caption.
// Tags: datamatrix, caption, png, aspose.barcode, barcode generation, image export, font styling

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a DataMatrix barcode with a bottom caption and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, configures caption, and saves the image.
    /// </summary>
    static void Main(string[] args)
    {
        // Define the output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DataMatrixWithCaption.png");

        // Initialize the barcode generator for DataMatrix with sample data
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
        {
            // Enable and configure the bottom caption
            generator.Parameters.CaptionBelow.Visible = true;                     // Make caption visible
            generator.Parameters.CaptionBelow.Text = "Bottom Caption";           // Set caption text
            generator.Parameters.CaptionBelow.Font.FamilyName = "Times New Roman"; // Choose font family
            generator.Parameters.CaptionBelow.Font.Size.Point = 12f;              // Set font size to 12 pt
            generator.Parameters.CaptionBelow.Font.Style = FontStyle.Bold;        // Apply bold style

            // Save the generated barcode with caption as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}