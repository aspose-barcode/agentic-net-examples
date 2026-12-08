// Title: Code 128 Weighted‑Position Checksum Calculation Example
// Description: Demonstrates how to compute the weighted‑position checksum for a Code 128 string using the standard algorithm.
// Category-Description: This example belongs to the Aspose.BarCode code‑generation category, illustrating checksum calculations for linear symbologies. It highlights the use of basic .NET string handling alongside Aspose.BarCode classes (e.g., Aspose.BarCode.Generation) that developers commonly employ when creating custom barcode validation logic or when extending barcode generation workflows.
// Prompt: Implement a method that calculates and returns the weighted‑position checksum for a given Code 128 input string.
// Tags: barcode, code128, checksum, weighted-position, aspose.barcode, generation, csharp

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides functionality to calculate a Code 128 weighted‑position checksum
/// and demonstrates its usage with a sample input string.
/// </summary>
class Program
{
    /// <summary>
    /// Calculates the weighted‑position checksum for a Code 128 string using Code Set B.
    /// </summary>
    /// <param name="text">The input string to be encoded with Code 128.</param>
    /// <returns>The checksum value (0‑102) as defined by the Code 128 specification.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="text"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when a character is outside the valid Code Set B range.</exception>
    static int CalculateCode128WeightedChecksum(string text)
    {
        if (text == null) throw new ArgumentNullException(nameof(text));

        // Start Code B value is 104 according to the Code 128 specification.
        int sum = 104;

        // Iterate over each character, applying the weighted position factor (index + 1).
        for (int i = 0; i < text.Length; i++)
        {
            // Map the character to its Code Set B value (ASCII 32‑127 maps to 0‑95).
            int charValue = text[i] - 32;

            // Validate that the character falls within the allowed range for Code Set B.
            if (charValue < 0 || charValue > 95)
                throw new ArgumentException($"Character '{text[i]}' at position {i} is not valid for Code128 Code Set B.");

            // Accumulate the weighted value.
            sum += charValue * (i + 1);
        }

        // The checksum is the remainder of the sum divided by 103.
        int checksum = sum % 103;
        return checksum;
    }

    /// <summary>
    /// Entry point of the example. Calculates and displays the checksum for a sample string.
    /// </summary>
    static void Main()
    {
        // Sample input string to demonstrate checksum calculation.
        string sample = "ABC123";

        // Compute the checksum using the helper method.
        int checksum = CalculateCode128WeightedChecksum(sample);

        // Output the result to the console.
        Console.WriteLine($"Weighted-position checksum for Code128 input \"{sample}\" is: {checksum}");
    }
}