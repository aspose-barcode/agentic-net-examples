// Title: Retrieve Default Barcode Bar and Background Colors
// Description: Demonstrates how to obtain the default bar color and background color of a BarcodeGenerator before any customizations are applied.
// Category-Description: This example belongs to the Aspose.BarCode settings retrieval category, illustrating how to access default visual properties of a barcode. It showcases the use of BarcodeGenerator, EncodeTypes, and the Parameters property to read bar and background colors, a common task when developers need to base custom styling on existing defaults. Suitable for developers working with barcode generation who want to inspect or log default settings before applying changes.
// Prompt: Retrieve and display the default bar and background colors before applying any customizations.
// Tags: code128, default-colors, barcode-generation, aspose.barcode, console-output

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that retrieves and displays the default bar and background colors
/// of a BarcodeGenerator instance before any customizations are applied.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates a BarcodeGenerator, reads its default visual settings, and writes them to the console.
    /// </summary>
    static void Main()
    {
        // Initialize a BarcodeGenerator with Code128 symbology and sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "Sample"))
        {
            // Retrieve the default bar (foreground) color.
            Color barColor = generator.Parameters.Barcode.BarColor;

            // Retrieve the default background color.
            Color backColor = generator.Parameters.BackColor;

            // Output the retrieved default colors to the console.
            Console.WriteLine($"Default Bar Color: {barColor}");
            Console.WriteLine($"Default Background Color: {backColor}");
        }
    }
}