// Title: Compare FontMode.Auto vs Manual Font Rendering Performance for QR Codes
// Description: Demonstrates measuring rendering time of QR code images using Aspose.BarCode with FontMode.Auto and manually specified fonts, useful for performance tuning in bulk barcode generation.
// Category-Description: This example belongs to the Aspose.BarCode performance benchmarking category, illustrating how to generate large batches of QR codes while comparing automatic font handling (FontMode.Auto) against explicit font settings (FontMode.Manual). It showcases the BarcodeGenerator class, EncodeTypes, CodeTextParameters, and timing with Stopwatch, which developers often use to evaluate rendering speed and optimize barcode output in high‑volume scenarios.
// Prompt: Compare rendering performance between FontMode.Auto and manually specified fonts for large batches of QR codes.
// Tags: qr code, fontmode, performance, benchmarking, aspose.barcode, barcode generation, csharp

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates performance comparison between automatic and manual font modes when generating QR codes using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates QR codes in two font modes, measures rendering time, and outputs results.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the generated barcode images
        string outputFolder = Path.Combine(Path.GetTempPath(), "QrPerf_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Prepare sample texts for QR code generation
        string[] codeTexts = new string[5];
        for (int i = 0; i < codeTexts.Length; i++)
        {
            codeTexts[i] = $"Sample QR Code {i + 1}";
        }

        // Measure rendering time using FontMode.Auto
        long autoMs = GenerateBatch(outputFolder, codeTexts, FontMode.Auto, "Auto");

        // Measure rendering time using FontMode.Manual
        long manualMs = GenerateBatch(outputFolder, codeTexts, FontMode.Manual, "Manual");

        // Output the timing results and the location of generated files
        Console.WriteLine($"Rendering time (FontMode.Auto)   : {autoMs} ms");
        Console.WriteLine($"Rendering time (FontMode.Manual) : {manualMs} ms");
        Console.WriteLine($"Output files are located in: {outputFolder}");
    }

    /// <summary>
    /// Generates a batch of QR code images with the specified font mode and returns the elapsed time in milliseconds.
    /// </summary>
    /// <param name="folder">Destination folder for saved images.</param>
    /// <param name="texts">Array of texts to encode in QR codes.</param>
    /// <param name="mode">Font mode to apply (Auto or Manual).</param>
    /// <param name="modeName">Label used in output file names.</param>
    /// <returns>Elapsed time in milliseconds for the batch generation.</returns>
    static long GenerateBatch(string folder, string[] texts, FontMode mode, string modeName)
    {
        Stopwatch sw = new Stopwatch();
        sw.Start();

        // Iterate through each text and generate a QR code image
        for (int i = 0; i < texts.Length; i++)
        {
            string filePath = Path.Combine(folder, $"{modeName}_QR_{i + 1}.png");
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, texts[i]))
            {
                // Set common barcode parameters
                generator.Parameters.Barcode.XDimension.Pixels = 4;

                // Apply the selected font mode
                generator.Parameters.Barcode.CodeTextParameters.FontMode = mode;
                if (mode == FontMode.Manual)
                {
                    // Specify a manual font size; keep default family to avoid missing fonts
                    generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;
                }

                // Save the generated QR code as a PNG file
                generator.Save(filePath, BarCodeImageFormat.Png);
            }
        }

        sw.Stop();
        return sw.ElapsedMilliseconds;
    }
}