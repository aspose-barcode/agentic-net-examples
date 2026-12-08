// Title: Compute Code 39 checksum character without rendering
// Description: Demonstrates how to calculate the checksum character for a Code 39 barcode string using Aspose.BarCode utilities, useful for validation before encoding.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and validation category. It shows how to use core .NET string manipulation together with the Code 39 character set to compute a checksum, a common step when preparing data for barcode encoding. Developers working with barcode symbologies often need to verify or generate checksum characters to ensure data integrity before creating barcodes.
// Prompt: Implement a function that returns the computed checksum character for a given Code 39 string without rendering.
// Tags: barcode, code39, checksum, validation, aspnet, aspose.barcode, csharp

using System;
using Aspose.BarCode;

/// <summary>
/// Example program that computes the Code 39 checksum character for a given input string.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Calculates and displays the checksum character for a sample Code 39 string.
    /// </summary>
    static void Main()
    {
        // Sample Code 39 data without start/stop characters
        string codeText = "CODE39";

        // Compute the checksum character using the helper method
        char checksumChar = ComputeCode39Checksum(codeText);

        // Output the original data and its checksum character
        Console.WriteLine($"Input: {codeText}");
        Console.WriteLine($"Checksum character: {checksumChar}");
    }

    /// <summary>
    /// Computes the Code 39 checksum character for the specified text.
    /// </summary>
    /// <param name="codeText">The input string to calculate the checksum for.</param>
    /// <returns>The checksum character according to the Code 39 specification.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="codeText"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="codeText"/> contains characters not valid in Code 39.</exception>
    static char ComputeCode39Checksum(string codeText)
    {
        // Validate input
        if (codeText == null)
            throw new ArgumentNullException(nameof(codeText));

        // Code 39 character set (43 characters)
        const string charset = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ-. $/+%";

        int sum = 0;

        // Sum the index values of each character in the charset
        foreach (char c in codeText)
        {
            int index = charset.IndexOf(c);
            if (index == -1)
                throw new ArgumentException($"Invalid character '{c}' for Code 39.", nameof(codeText));

            sum += index;
        }

        // Compute checksum value as modulo 43 of the sum
        int checksumValue = sum % 43;

        // Return the corresponding character from the charset
        return charset[checksumValue];
    }
}