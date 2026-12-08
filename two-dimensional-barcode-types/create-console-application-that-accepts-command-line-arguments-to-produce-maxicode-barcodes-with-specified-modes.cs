// Title: Generate MaxiCode Barcodes with Specified Mode via Command-Line
// Description: Demonstrates creating MaxiCode barcodes in modes 2‑6 using Aspose.BarCode, allowing the mode and output file path to be supplied as command‑line arguments.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of MaxiCodeCodetextMode2, MaxiCodeCodetextMode3, and the generic BarcodeGenerator for MaxiCode symbology. Developers working with shipping, logistics, or inventory systems often need to generate MaxiCode barcodes in different modes to encode postal information, service categories, and custom messages. The sample illustrates typical API classes (ComplexBarcodeGenerator, MaxiCodeStructuredSecondMessage, MaxiCodeStandardSecondMessage) and common use cases such as setting postal codes, country codes, and saving the result as a PNG image.
// Prompt: Create a console application that accepts command‑line arguments to produce MaxiCode barcodes with specified modes.
// Tags: maxicode, barcode, generation, command-line, aspose.barcode, complexbarcode, png, encode-types

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Console application that generates MaxiCode barcodes based on command‑line arguments.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses mode and output path arguments, creates the appropriate MaxiCode barcode,
    /// and saves it as a PNG file.
    /// </summary>
    /// <param name="args">Command‑line arguments: optional mode (2‑6) and optional output file path.</param>
    static void Main(string[] args)
    {
        // Default to mode 2 if no valid argument is supplied
        int mode = 2;
        if (args.Length > 0 && int.TryParse(args[0], out int parsedMode) && parsedMode >= 2 && parsedMode <= 6)
        {
            mode = parsedMode;
        }

        // Determine output file path; default uses the selected mode in the file name
        string outputPath = $"MaxiCodeMode{mode}.png";
        if (args.Length > 1 && !string.IsNullOrWhiteSpace(args[1]))
        {
            outputPath = args[1];
        }

        try
        {
            if (mode == 2)
            {
                // Mode 2 – Structured second message (postal address)
                var secondMessage = new MaxiCodeStructuredSecondMessage();
                secondMessage.Add("634 ALPHA DRIVE");
                secondMessage.Add("PITTSBURGH");
                secondMessage.Add("PA");
                secondMessage.Year = 99;

                var codetext = new MaxiCodeCodetextMode2
                {
                    PostalCode = "524032140",          // 9 numeric digits
                    CountryCode = 56,
                    ServiceCategory = 999,
                    SecondMessage = secondMessage
                };

                // Generate and save the barcode using ComplexBarcodeGenerator
                using (var generator = new ComplexBarcodeGenerator(codetext))
                {
                    generator.Save(outputPath, BarCodeImageFormat.Png);
                }
            }
            else if (mode == 3)
            {
                // Mode 3 – Unstructured second message (free‑form text)
                var secondMessage = new MaxiCodeStandardSecondMessage
                {
                    Message = "Second message"
                };

                var codetext = new MaxiCodeCodetextMode3
                {
                    PostalCode = "B1050",              // alphanumeric
                    CountryCode = 56,
                    ServiceCategory = 999,
                    SecondMessage = secondMessage
                };

                // Generate and save the barcode using ComplexBarcodeGenerator
                using (var generator = new ComplexBarcodeGenerator(codetext))
                {
                    generator.Save(outputPath, BarCodeImageFormat.Png);
                }
            }
            else
            {
                // Modes 4, 5, 6 – Simple barcode with arbitrary text
                string codeText = "Sample MaxiCode";
                using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codeText))
                {
                    // Set barcode color to black (default is black, but shown for clarity)
                    generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                    generator.Save(outputPath, BarCodeImageFormat.Png);
                }
            }

            Console.WriteLine($"MaxiCode barcode (mode {mode}) saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating MaxiCode barcode: {ex.Message}");
        }
    }
}