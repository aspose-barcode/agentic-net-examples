// Title: Generate 100 barcodes with unique random background colors
// Description: Demonstrates creating a set of 100 Code128 barcodes, each saved as a PNG with a distinct random background color.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator, EncodeTypes, and BarCodeImageFormat to produce images. Typical use cases include batch creation of barcodes for inventory, labeling, or testing visual variations. Developers often need to customize appearance such as background colors, sizes, and formats, and this snippet illustrates random color assignment while ensuring uniqueness.
// Prompt: Use a loop to generate one hundred barcodes each with a unique random background color.
// Tags: barcode, code128, generation, random background color, batch, png, aspose.barcode, aspnet

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates 100 Code128 barcodes with unique random background colors and saves them as PNG files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates an output folder, generates barcodes, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Create a temporary output directory for the generated barcode images
        string outputFolder = Path.Combine(Path.GetTempPath(), "Barcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Initialize random number generator and a set to track used colors for uniqueness
        Random rnd = new Random();
        HashSet<int> usedColors = new HashSet<int>();

        // Loop to generate 100 barcodes
        for (int i = 1; i <= 100; i++)
        {
            // Generate a unique random ARGB background color
            int argb;
            do
            {
                int r = rnd.Next(0, 256);
                int g = rnd.Next(0, 256);
                int b = rnd.Next(0, 256);
                argb = (255 << 24) | (r << 16) | (g << 8) | b;
            } while (!usedColors.Add(argb)); // Repeat if color already used

            Color bgColor = Color.FromArgb(argb);
            string codeText = $"Code{i}";

            // Create a barcode generator for Code128 with the specified text
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Apply the unique background color
                generator.Parameters.BackColor = bgColor;

                // Define the file path and save the barcode as a PNG image
                string filePath = Path.Combine(outputFolder, $"barcode_{i}.png");
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        // Inform the user where the barcodes have been saved
        Console.WriteLine($"Generated 100 barcodes in: {outputFolder}");
    }
}