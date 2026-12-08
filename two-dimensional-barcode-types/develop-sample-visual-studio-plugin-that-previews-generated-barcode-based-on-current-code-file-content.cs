// Title: Generate and Save a Code128 Barcode from a C# Source File
// Description: This example reads a C# source file, extracts its text, and creates a Code128 barcode image saved as PNG. It demonstrates using Aspose.BarCode to encode arbitrary text.
// Category-Description: Aspose.BarCode generation examples showcase how to create barcodes with various symbologies using the BarcodeGenerator class. Typical scenarios include embedding data in documents, previewing barcodes in IDE extensions, and exporting images for reports. Developers often need to configure appearance, size, and output format via the Parameters property and save the result with BarCodeImageFormat.
// Prompt: Develop a sample Visual Studio plugin that previews generated barcode based on current code file content.
// Tags: barcode symbology, generation, png, aspose.barcode, code128, csharp, visual studio plugin

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a Code128 barcode from the contents of a C# source file and saving it as an image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads a source file, optionally truncates it, generates a barcode, and writes the image to a temporary location.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument may specify the path to the source file.</param>
    static void Main(string[] args)
    {
        // Determine the source code file to read.
        string sourcePath;
        if (args.Length > 0 && File.Exists(args[0]))
        {
            sourcePath = args[0];
        }
        else
        {
            // Fallback to a default file named Program.cs in the current directory.
            string defaultPath = Path.Combine(Directory.GetCurrentDirectory(), "Program.cs");
            sourcePath = File.Exists(defaultPath) ? defaultPath : null;
        }

        // Abort if no valid source file was found.
        if (string.IsNullOrEmpty(sourcePath))
        {
            Console.WriteLine("Source file not found. Provide a valid .cs file path as an argument.");
            return;
        }

        // Read the entire file content.
        string codeText = File.ReadAllText(sourcePath);

        // Limit length for demonstration purposes (Code128 can handle long strings, but keep it reasonable).
        const int maxLength = 200;
        if (codeText.Length > maxLength)
        {
            codeText = codeText.Substring(0, maxLength);
        }

        // Prepare output image path in the system temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode_preview.png");

        // Generate the barcode using Aspose.BarCode.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            // Basic appearance settings.
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;
            generator.Parameters.Barcode.XDimension.Point = 2f; // module size
            generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;

            // Save the barcode image as PNG.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the generated image.
        Console.WriteLine($"Barcode generated from '{Path.GetFileName(sourcePath)}' and saved to:");
        Console.WriteLine(outputPath);
        // Note: In a real Visual Studio plugin, the image would be displayed in a preview window.
        // This console sample demonstrates the core barcode generation logic.
    }
}