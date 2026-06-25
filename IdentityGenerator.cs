using System;
using System.Security.Cryptography;
using System.Text;

public class IdentityGenerator
{
	//string MyString = IdentityGenerator.GenerateSecureId(8);

	//Console.WriteLine($"New Identity: {MyString}");

	//MyString = IdentityGenerator.GenerateSecureId("AXXXXXXX");

	//Console.WriteLine($"New Identity: {MyString}");

	//MyString = IdentityGenerator.GenerateSecureId("NNNNNNNNNNNN");

	//Console.WriteLine($"New Identity: {MyString}");

	//MyString = IdentityGenerator.GenerateSecureId("AXXXXXXX-XXXXX-NNNN-AAAAA");

	//Console.WriteLine($"New Identity: {MyString}");
	
	private const string CharacterPool = "CDEFHJKLMNPQRTUVWXY123456789012345678901234567890CDEFHJKLMNPQRTUVWXY";

	public static string GenerateSecureId(int length = 12)
	{
		StringBuilder result = new StringBuilder(length);
		
		for (int i = 0; i < length; i++)
		{
			// Generates a secure, unbiased random index within the pool range
			int randomIndex = RandomNumberGenerator.GetInt32(CharacterPool.Length);
			result.Append(CharacterPool[randomIndex]);
		}

		return result.ToString();
	}
	
	public static string GenerateSecureId(string format)
	{
		int length;
		
		if (format.Length == 0)
			format = "XXXXXXXXXXXX";
		
		length = format.Length;
			
		StringBuilder result = new StringBuilder(length);
		string pivot;
		string pivotRandom;
		int n;
		
		for (int i = 0; i < length;)
		{
			// Generates a secure, unbiased random index within the pool range
			int randomIndex = RandomNumberGenerator.GetInt32(CharacterPool.Length);
			
			pivot = format[i].ToString();
			pivotRandom = CharacterPool[randomIndex].ToString();
			
			bool isNumeric = int.TryParse(pivotRandom, out n);
			
			if ((pivot == "A" && !isNumeric) || (pivot == "N" && isNumeric) || pivot == "X")
			{
				result.Append(pivotRandom);
				i++;
			}
			if (pivot == "-")
			{
				result.Append(pivot);
				i++;
			}
		}

		return result.ToString();
	}
}
