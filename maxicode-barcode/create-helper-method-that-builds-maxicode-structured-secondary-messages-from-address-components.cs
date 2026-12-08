// Title: Generate MaxiCode barcode with structured secondary message
// Description: Demonstrates creating a MaxiCode (Mode 3) barcode and populating its structured secondary message using address components and a year value.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, focusing on MaxiCode symbology. It showcases key API classes such as MaxiCodeCodetextMode3, MaxiCodeStructuredSecondMessage, and ComplexBarcodeGenerator, which are commonly used for shipping and logistics applications where structured address data must be encoded. Developers often need to build secondary messages for MaxiCode to include detailed routing information.
// Prompt: Create a helper method that builds MaxiCode structured secondary messages from address components.
// Tags: maxicode, structured secondary message, barcode generation, aspose.barcode, complexbarcode, c#

using System;
using System.Collections.Generic;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a MaxiCode barcode with a structured secondary message.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds a structured secondary message from address lines and generates a MaxiCode barcode saved as PNG.
    /// </summary>
    static void Main()
    {
        // Sample address components to be encoded in the secondary message
        var addressLines = new List<string>
        {
            "634 ALPHA DRIVE",
            "PITTSBURGH",
            "PA"
        };
        int year = 99; // Two‑digit year value

        // Build the structured secondary message using the helper method
        MaxiCodeStructuredSecondMessage secondMessage = BuildStructuredSecondMessage(addressLines, year);

        // Create MaxiCode codetext (Mode 3) and assign required fields
        var maxiCodeCodetext = new MaxiCodeCodetextMode3
        {
            PostalCode = "B1050",
            CountryCode = 56,
            ServiceCategory = 999,
            SecondMessage = secondMessage
        };

        // Determine output file path (temporary folder)
        string outputPath = Path.Combine(Path.GetTempPath(), "MaxiCodeStructuredSecondMessage.png");

        // Generate the barcode and save it as a PNG image
        using (ComplexBarcodeGenerator complexGenerator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            complexGenerator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }

    /// <summary>
    /// Constructs a <see cref="MaxiCodeStructuredSecondMessage"/> from address lines and a year value.
    /// </summary>
    /// <param name="lines">Enumerable of address line strings.</param>
    /// <param name="year">Two‑digit year to include in the message.</param>
    /// <returns>Populated <see cref="MaxiCodeStructuredSecondMessage"/> instance.</returns>
    static MaxiCodeStructuredSecondMessage BuildStructuredSecondMessage(IEnumerable<string> lines, int year)
    {
        var message = new MaxiCodeStructuredSecondMessage();

        // Add each non‑empty address line to the structured message
        foreach (var line in lines)
        {
            if (!string.IsNullOrEmpty(line))
            {
                message.Add(line);
            }
        }

        // Set the year component of the structured message
        message.Year = year;
        return message;
    }
}