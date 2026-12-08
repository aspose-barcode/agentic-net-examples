// Title: Generate MaxiCode barcode with concatenated unstructured secondary message
// Description: Demonstrates how to combine multiple secondary messages into a single unstructured field for a MaxiCode barcode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, focusing on MaxiCode symbology. It showcases the use of MaxiCodeCodetextMode3, MaxiCodeStandardSecondMessage, and ComplexBarcodeGenerator to create barcodes with custom postal, country, and service data. Developers often need to embed multiple text fragments into the unstructured second message of MaxiCode for logistics and shipping applications.
// Prompt: Use the MaxiCodeCodetext helper to concatenate multiple secondary messages into a single unstructured field.
// Tags: maxicode, barcode generation, png, complexbarcodegenerator, maxicodecodetextmode3, maxicodestandardsecondmessage

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates generating a MaxiCode barcode with a concatenated unstructured secondary message.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a MaxiCode barcode, combines secondary messages, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define the output file path for the generated PNG image
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "MaxiCodeUnstructured.png");

        // Sample secondary messages that will be concatenated into a single unstructured field
        string[] secondaryMessages = new string[]
        {
            "First part of the message",
            "Second part of the message",
            "Third part of the message"
        };

        // Join the secondary messages with a space separator
        string combinedMessage = string.Join(" ", secondaryMessages);

        // Initialize MaxiCode codetext for Mode 3 (which supports an unstructured second message)
        MaxiCodeCodetextMode3 maxiCodeCodetext = new MaxiCodeCodetextMode3
        {
            PostalCode = "B1050",   // Example postal code
            CountryCode = 56,       // Example country code (e.g., 56 for Brazil)
            ServiceCategory = 999   // Example service category
        };

        // Create the unstructured second message object and assign the concatenated text
        MaxiCodeStandardSecondMessage secondMessage = new MaxiCodeStandardSecondMessage
        {
            Message = combinedMessage
        };
        maxiCodeCodetext.SecondMessage = secondMessage;

        // Generate the MaxiCode barcode using ComplexBarcodeGenerator and save it as PNG
        using (ComplexBarcodeGenerator complexGenerator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            complexGenerator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"MaxiCode barcode saved to: {outputPath}");
    }
}