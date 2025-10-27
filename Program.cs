using System;
using System.Text;
using System.Globalization;

class Program
{
    // Converteste un caracter (0–9, A–F) in valoare
    static int CharToValue(char c)
    {
        if (c >= '0' && c <= '9') return c - '0';
        if (c >= 'A' && c <= 'F') return c - 'A' + 10;
        if (c >= 'a' && c <= 'f') return c - 'a' + 10;
        throw new ArgumentException($"Caracter invalid: {c}");
    }

    // Converteste o valoare numerica in caracter (0–9, A–F)
    static char ValueToChar(int val)
    {
        return (char)(val < 10 ? '0' + val : 'A' + val - 10);
    }

    // Conversie parte intreaga din baza b1 in baza 10
    static int ConvertIntPartToDecimal(string intPart, int b1)
    {
        int rezultat = 0;
        foreach (char c in intPart)
        {
            rezultat = rezultat * b1 + CharToValue(c);
        }
        return rezultat;
    }

    // Conversie parte fractionara din baza b1 in baza 10
    static double ConvertFracPartToDecimal(string fracPart, int b1)
    {
        double rezultat = 0;
        double putere = 1.0 / b1;
        foreach (char c in fracPart)
        {
            rezultat += CharToValue(c) * putere;
            putere /= b1;
        }
        return rezultat;
    }

    // Conversie parte intreaga din baza 10 in baza b2
    static string ConvertIntPartFromDecimal(int intPart, int b2)
    {
        if (intPart == 0) return "0";

        StringBuilder sb = new StringBuilder();
        while (intPart > 0)
        {
            int rest = intPart % b2;
            sb.Insert(0, ValueToChar(rest));
            intPart /= b2;
        }
        return sb.ToString();
    }

    // Conversie parte fractionara din baza 10 in baza b2
    static string ConvertFracPartFromDecimal(double fracPart, int b2, int precizie = 6)
    {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < precizie && fracPart > 1e-12; i++)
        {
            fracPart *= b2;
            int cifra = (int)fracPart;
            sb.Append(ValueToChar(cifra));
            fracPart -= cifra;
        }
        return sb.ToString();
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Conversie numere în virgulă fixă din baza b1 în baza b2 ===");
        Console.Write("Introduceți numărul: ");
        string numar = Console.ReadLine().Trim();

        Console.Write("Baza sursă (b1, între 2 și 16): ");
        int b1 = int.Parse(Console.ReadLine());

        Console.Write("Baza destinație (b2, între 2 și 16): ");
        int b2 = int.Parse(Console.ReadLine());

        // Desparte numărul în parte întreagă și fracționară
        string[] parti = numar.Split('.');
        string parteInt = parti[0];
        string parteFrac = parti.Length > 1 ? parti[1] : "";

        // Conversie în baza 10
        int intPartDecimal = ConvertIntPartToDecimal(parteInt, b1);
        double fracPartDecimal = parteFrac != "" ? ConvertFracPartToDecimal(parteFrac, b1) : 0;

        double totalDecimal = intPartDecimal + fracPartDecimal;

        // Conversie din baza 10 în baza destinație
        string intPartRez = ConvertIntPartFromDecimal((int)intPartDecimal, b2);
        string fracPartRez = ConvertFracPartFromDecimal(fracPartDecimal, b2, 8);

        // Afișare rezultat
        string rezultat = fracPartRez.Length > 0 ? $"{intPartRez}.{fracPartRez}" : intPartRez;

        Console.WriteLine($"\nRezultatul conversiei: {rezultat}");
    }
}