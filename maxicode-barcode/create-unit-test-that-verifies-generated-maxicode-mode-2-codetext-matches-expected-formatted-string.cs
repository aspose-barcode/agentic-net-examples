// Title: Verify MaxiCode Mode 2 Codetext Formatting
// Description: Demonstrates how to construct a MaxiCode Mode 2 codetext using Aspose.BarCode, then validates that the generated string matches the expected format.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, focusing on MaxiCode symbology. It shows how to use MaxiCodeCodetextMode2, MaxiCodeStructuredSecondMessage, and ComplexBarcodeGenerator to build and verify codetext. Developers working with shipping and logistics often need to create MaxiCode barcodes that encode address and routing information, and this snippet illustrates typical steps for constructing and testing such data.
// Prompt: Create a unit test that verifies the generated MaxiCode Mode 2 codetext matches the expected formatted string.
// Tags: maxicode, mode2, codetext, verification, aspose.barcode, complexbarcode, unit-test

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates construction and validation of MaxiCode Mode 2 codetext.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that builds the codetext, checks its format, and optionally generates a PNG image.
    /// </summary>
    static void Main()
    {
        // Sample data for MaxiCode Mode 2
        string postalCode = "524032140";
        int countryCode = 56;
        int serviceCategory = 999;

        // Create structured second message (address lines, state, year)
        var secondMessage = new MaxiCodeStructuredSecondMessage();
        secondMessage.Add("634 ALPHA DRIVE");
        secondMessage.Add("PITTSBURGH");
        secondMessage.Add("PA");
        secondMessage.Year = 99;

        // Build MaxiCode codetext for Mode 2 using the provided data
        var maxiCodeCodetext = new MaxiCodeCodetextMode2
        {
            PostalCode = postalCode,
            CountryCode = countryCode,
            ServiceCategory = serviceCategory,
            SecondMessage = secondMessage
        };

        // Retrieve the constructed codetext string
        string actualCodetext = maxiCodeCodetext.GetConstructedCodetext();

        // Control characters defined by the MaxiCode specification
        char rs = '\u001e'; // Record Separator
        char gs = '\u001d'; // Group Separator
        char eot = '\u0004'; // End of Transmission

        // Expected prefix according to the specification
        string expectedPrefix = "[)>" + rs + "01" + gs +
                                postalCode + gs +
                                countryCode.ToString("D3") + gs +
                                serviceCategory.ToString("D3") + gs;

        // Verify that the generated codetext matches the expected format
        bool isValid = actualCodetext.StartsWith(expectedPrefix) &&
                       actualCodetext.Contains("634 ALPHA DRIVE") &&
                       actualCodetext.Contains("PITTSBURGH") &&
                       actualCodetext.Contains("PA") &&
                       actualCodetext.Contains("99") &&
                       actualCodetext.EndsWith(eot.ToString());

        // Output the verification result
        if (isValid)
        {
            Console.WriteLine("PASS: MaxiCode Mode 2 codetext matches expected format.");
        }
        else
        {
            Console.WriteLine("FAIL: MaxiCode Mode 2 codetext does not match expected format.");
        }

        // Optional: generate the barcode image to ensure generation succeeds
        using (var complexGenerator = new ComplexBarcodeGenerator(maxiCodeCodetext))
        {
            using (var ms = new MemoryStream())
            {
                complexGenerator.Save(ms, BarCodeImageFormat.Png);
            }
        }
    }
}