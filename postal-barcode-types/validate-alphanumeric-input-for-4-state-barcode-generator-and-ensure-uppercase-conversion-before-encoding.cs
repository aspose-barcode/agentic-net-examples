// Title: Generate and validate a 4‑state RM4SCC barcode with uppercase conversion
// Description: Demonstrates how to validate alphanumeric input, convert it to uppercase, and generate a RM4SCC (4‑state) barcode using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes. Typical scenarios include creating 4‑state barcodes for postal services or inventory tracking, where input must be alphanumeric and uppercase. Developers often need quick validation and image output for integration into applications.
// Prompt: Validate alphanumeric input for a 4‑state barcode generator and ensure uppercase conversion before encoding.
// Tags: barcode, rm4scc, generation, png, validation, aspose.barcode

using System;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates validation, uppercase conversion, and generation of a RM4SCC 4‑state barcode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Validates input, converts to uppercase, generates the barcode image, and writes the output path.
    /// </summary>
    static void Main()
    {
        // Sample input (could be replaced with command‑line args)
        string input = "Abc1234";

        // Validate: only alphanumeric characters allowed
        if (!IsAlphanumeric(input))
        {
            Console.WriteLine("Error: Input contains non‑alphanumeric characters.");
            return;
        }

        // Convert to uppercase as required by 4‑state barcodes
        string codeText = input.ToUpperInvariant();

        // Prepare a unique temporary output folder
        string outFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outFolder);
        string outPath = Path.Combine(outFolder, "RM4SCC.png");

        // Generate RM4SCC 4‑state barcode
        using (var generator = new BarcodeGenerator(EncodeTypes.RM4SCC, codeText))
        {
            // Optional: set module size (pixel width of a single barcode element)
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save directly as PNG
            generator.Save(outPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"Barcode generated at: {outPath}");
    }

    /// <summary>
    /// Checks whether the provided text consists only of alphanumeric characters.
    /// </summary>
    /// <param name="text">The string to validate.</param>
    /// <returns>True if the string is non‑empty and contains only letters and digits; otherwise, false.</returns>
    static bool IsAlphanumeric(string text)
    {
        if (string.IsNullOrEmpty(text))
            return false;

        // Regular expression matches only A‑Z, a‑z, and 0‑9 characters
        return Regex.IsMatch(text, @"^[A-Za-z0-9]+$");
    }
}