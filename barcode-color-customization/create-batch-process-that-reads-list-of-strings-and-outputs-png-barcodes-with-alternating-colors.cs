// Title: Batch generation of PNG Code128 barcodes with alternating colors
// Description: Demonstrates how to generate a series of Code128 barcodes from a list of strings, saving each as a PNG file with alternating foreground and background colors.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and image format settings. Typical use cases include creating bulk barcode assets for inventory, labeling, or testing, where developers need to customize visual appearance such as bar and background colors.
// Prompt: Create a batch process that reads a list of strings and outputs PNG barcodes with alternating colors.
// Tags: code128, batch, png, aspose.barcode, aspose.drawing

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates batch creation of Code128 barcodes with alternating colors and saves them as PNG files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcodes for a predefined list of strings.
    /// </summary>
    static void Main()
    {
        // Define the list of strings that will be encoded into barcodes.
        List<string> codes = new List<string>
        {
            "ABC123",
            "DEF456",
            "GHI789",
            "JKL012",
            "MNO345"
        };

        // Create a unique temporary folder to store the generated PNG files.
        string outputFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);
        Console.WriteLine("Output folder: " + outputFolder);

        // Define two sets of colors that will be applied alternately to each barcode.
        Aspose.Drawing.Color[] barColors = { Aspose.Drawing.Color.Red, Aspose.Drawing.Color.Blue };
        Aspose.Drawing.Color[] backColors = { Aspose.Drawing.Color.White, Aspose.Drawing.Color.LightGray };

        // Iterate over each string, generate a barcode, apply colors, and save as PNG.
        for (int i = 0; i < codes.Count; i++)
        {
            string text = codes[i];

            // Select colors based on the current index to achieve alternating appearance.
            Aspose.Drawing.Color barColor = barColors[i % barColors.Length];
            Aspose.Drawing.Color backColor = backColors[i % backColors.Length];

            // Initialize the barcode generator for Code128 with the current text.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, text))
            {
                // Apply the selected bar and background colors.
                generator.Parameters.Barcode.BarColor = barColor;
                generator.Parameters.BackColor = backColor;

                // Construct the file path and save the barcode image as PNG.
                string filePath = Path.Combine(outputFolder, $"barcode_{i + 1}.png");
                generator.Save(filePath, BarCodeImageFormat.Png);
                Console.WriteLine($"Generated: {filePath}");
            }
        }

        Console.WriteLine("Batch barcode generation completed.");
    }
}