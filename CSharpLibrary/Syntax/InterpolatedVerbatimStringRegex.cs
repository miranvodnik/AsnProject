//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

﻿using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Anglr.Lexer.Core;
using Csharp.Declarations;

namespace Csharp.RegexLib
{
	public class InterpolatedVerbatimStringRegex : Regex, RegexInterface
	{
		public InterpolatedVerbatimStringRegex (LexerBase scanner) : base (@"(?<g1>\"")|(?<g2>([^""{}]|""""|\u007b\u007b|\u007d\u007d)+)|(?<g3>\{)", RegexOptions.ExplicitCapture)
		{
			Scanner = scanner;
		}

		public LexerBase Scanner { get; private set; }
		public static string Id { get; private set; } = "interpolatedVerbatimStringScanner";

		public delegate int scannerCallback (InterpolatedVerbatimStringRegex regex, LexerBase scanner);



		public string text { get; private set; }

		public (int, int) match (string currentLine, int currentPosition)
		{
			int matchIndex = 0;
			int matchLength = 0;
			try
			{
				text = "";
				Match match = Match (currentLine, currentPosition);
				if (!match.Success)
					return (-1, 0);
					int index = 0;
				foreach (Group group in match.Groups)
				{
					if (index++ == 0)
						continue;
					if (!group.Success)
						continue;
					try
					{
						matchLength = match.Value.Length;
						matchIndex = index - 1;
						text = currentLine.Substring (currentPosition, matchLength);
					}
					catch (Exception)
					{
						continue;
					}
					break;
				}
			}
			catch (Exception e)
			{
				return (-2, 0);
			}

			int? result = null;

			switch (matchIndex)
			{
						case 1:
				Scanner.popScanner (text);
				result = CsharpDeclarations.tokens.token_ise;
				break;
			case 2:
				result = CsharpDeclarations.tokens.token_interpolated_verbatim_string_elements;
				break;
			case 3:
				Scanner.pushScanner (InterpolatedScannerRegex.Id, text);
				result = CsharpDeclarations.tokens.token_lcb;
				break;

			}
			return (result != null) ? (result.Value, matchLength) : (0, matchLength);
		}
	}
}

