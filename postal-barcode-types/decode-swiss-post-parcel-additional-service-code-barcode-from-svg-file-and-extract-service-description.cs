// Title: Decode Swiss Post Parcel Additional Service Barcode from SVG
// Description: Demonstrates generating a Swiss Post Parcel additional service barcode, saving it as an SVG file, reading the barcode back, and translating the service code into a human‑readable description.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes, BarCodeReader for decoding them, and the handling of Swiss Post Parcel additional service codes. Developers working with postal services, logistics, or any scenario that requires encoding/decoding Swiss Post service information will find this pattern useful for integrating barcode workflows into .NET applications.
// Prompt: Decode a Swiss Post Parcel additional service code barcode from a SVG file and extract service description.
// Tags: swisspost, parcel, barcode, decode, svg, aspose.barcode, generation, recognition, additional-service

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that generates a Swiss Post Parcel additional service barcode,
/// saves it as an SVG file, reads the barcode back, and maps the service code to a description.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary path for the SVG file that will hold the generated barcode.
        string svgPath = Path.Combine(Path.GetTempPath(), "SwissPostAdditionalService.svg");

        // Mapping of Swiss Post additional service codes to their human‑readable descriptions.
        var serviceDescriptions = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "0203", "Business reply label" },
            { "0322", "Personal delivery" },
            { "0327", "Return receipt" },
            { "0328", "Electronic return receipt" },
            { "0340", "Cash on delivery (obsolete)" },
            { "0341", "Electronic cash on delivery" },
            { "0470", "ID Check" },
            { "0610", "Items for the blind" },
            { "1007", "Military mail" },
            { "2512", "Second attempted delivery on the following Saturday" }
        };

        // --------------------------------------------------------------------
        // Generate a sample barcode (code "0327") and save it as an SVG file.
        // --------------------------------------------------------------------
        try
        {
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "0327"))
            {
                // Configure visual appearance of the barcode.
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Parameters.Barcode.BarHeight.Pixels = 40f;
                generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

                // Save the generated barcode to the temporary SVG file.
                generator.Save(svgPath, BarCodeImageFormat.Svg);
            }
        }
        catch (Exception ex)
        {
            // SVG export may be restricted by the evaluation license; report and exit if needed.
            Console.WriteLine($"Failed to save SVG: {ex.Message}");
            if (!File.Exists(svgPath))
            {
                Console.WriteLine("SVG file not available. Exiting.");
                return;
            }
        }

        // Ensure the SVG file was created before attempting to read it.
        if (!File.Exists(svgPath))
        {
            Console.WriteLine($"SVG file not found at path: {svgPath}");
            return;
        }

        // --------------------------------------------------------------
        // Read the barcode from the SVG file and decode its service code.
        // --------------------------------------------------------------
        try
        {
            using (BarCodeReader reader = new BarCodeReader(svgPath, DecodeType.SwissPostParcel))
            {
                BarCodeResult[] results = reader.ReadBarCodes();

                if (results.Length == 0)
                {
                    Console.WriteLine("No barcode detected in the SVG file.");
                    return;
                }

                foreach (BarCodeResult result in results)
                {
                    string code = result.CodeText?.Trim();

                    if (string.IsNullOrEmpty(code))
                    {
                        Console.WriteLine("Detected barcode has empty code text.");
                        continue;
                    }

                    // Look up the service description; fall back to "Unknown" if not found.
                    if (serviceDescriptions.TryGetValue(code, out string description))
                    {
                        Console.WriteLine($"Service code: {code}, Description: {description}");
                    }
                    else
                    {
                        Console.WriteLine($"Service code: {code}, Description: Unknown");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during barcode reading: {ex.Message}");
        }
    }
}