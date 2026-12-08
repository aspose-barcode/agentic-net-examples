// Title: Dynamic MaxiCode Mode Selection Example
// Description: Demonstrates how to set the MaxiCode barcode mode at runtime based on a command‑line argument, generating a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on MaxiCode symbology. It showcases the use of EncodeTypes, BarcodeGenerator, and the MaxiCodeParameters.Mode property to create barcodes dynamically. Developers often need to switch barcode modes based on user input or external data, and this snippet illustrates the typical workflow for such scenarios.
// Prompt: Configure MaxiCodeParameters.Mode property dynamically based on an API request input parameter.
// Tags: maxicode, barcode generation, dynamic mode, aspnet, c#, aspose.barcode, png output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a MaxiCode barcode with a mode selected at runtime.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Accepts an optional command‑line argument to specify the MaxiCode mode.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument is interpreted as the desired MaxiCode mode.</param>
    static void Main(string[] args)
    {
        // Determine mode from input argument; default to Mode4 if none provided
        string modeInput = args.Length > 0 ? args[0] : "Mode4";

        // Try to parse the mode string to the MaxiCodeMode enum (case‑insensitive)
        if (!Enum.TryParse<MaxiCodeMode>(modeInput, ignoreCase: true, out MaxiCodeMode mode))
        {
            Console.WriteLine($"Invalid MaxiCode mode '{modeInput}'. Using default Mode4.");
            mode = MaxiCodeMode.Mode4;
        }

        // Prepare output folder and file path in the temporary directory
        string outputFolder = Path.Combine(Path.GetTempPath(), "AsposeBarCode_MaxicodeDemo");
        Directory.CreateDirectory(outputFolder);
        string outputPath = Path.Combine(outputFolder, $"MaxiCode_{mode}.png");

        // Sample code text (simple text works for modes 4,5,6)
        string codeText = "Sample";

        // Generate MaxiCode barcode with the selected mode
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
        {
            // Set the MaxiCode mode dynamically
            generator.Parameters.Barcode.MaxiCode.Mode = mode;

            // Optional: adjust XDimension for better visibility
            generator.Parameters.Barcode.XDimension.Pixels = 10f;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"MaxiCode barcode generated with mode {mode} at:");
        Console.WriteLine(outputPath);
    }
}