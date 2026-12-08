// Title: Generate MaxiCode Mode3 with Format2 separators and save as PNG
// Description: Demonstrates creating a MaxiCode barcode in Mode 3 using GS, RS, and EOT control characters as separators in the payload, then saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on 2‑D symbologies. It shows how to configure the MaxiCode generator, set the encoding mode, customize dimensions, and output the barcode image. Developers working with shipping, logistics, or inventory systems often need to produce MaxiCode symbols for package tracking and require control‑character separators in the data payload.
// Prompt: Generate a MaxiCode in Mode3 using Format2 separators (GS, RS, EOT) in payload, and save image as PNG.
// Tags: maxicode, barcode generation, png, aspose.barcode, encode types, 2d barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a MaxiCode barcode in Mode 3 using Format2 separators
/// (GS, RS, EOT) and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define control characters used as separators in the payload.
        string gs = "\u001d";   // Group Separator (GS)
        string eot = "\u0004";  // End of Transmission (EOT)

        // Assemble individual data fields.
        string postal = "B1050";
        string country = "056";
        string service = "001";
        string secondary = "ADDITIONAL DATA";

        // Build the full codetext using the defined separators.
        string codetext = $"{postal}{gs}{country}{gs}{service}{gs}{secondary}{eot}";

        // Create a barcode generator for MaxiCode with the prepared codetext.
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codetext))
        {
            // Set the MaxiCode mode to Mode3 (required for this data format).
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode3;

            // Adjust the X-dimension (module size) in pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 15;

            // Save the generated barcode as a PNG image.
            generator.Save("MaxiCodeMode3.png", BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been generated.
        Console.WriteLine("MaxiCode Mode3 generated.");
    }
}