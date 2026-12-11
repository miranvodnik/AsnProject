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
	public class ScannerRegex : Regex, RegexInterface
	{
		public ScannerRegex (LexerBase scanner) : base (@"(?<g1>\/\/.*)|(?<g2>\/\*)|(?<g3>((0(x|X)(([0-9A-Fa-f])+)([uUlL]+)?)|((x|X)0(([0-9A-Fa-f])+)([uUlL]+)?))|(([0-9])+)([uUlL]+)?)|(?<g4>(([0-9])+)\.(([0-9])+)((e|E)(\+|\-)?(([0-9])+))?(F|f|D|d|M|m)?|\.(([0-9])+)((e|E)(\+|\-)?(([0-9])+))?(F|f|D|d|M|m)?|(([0-9])+)((e|E)(\+|\-)?(([0-9])+))(F|f|D|d|M|m)?|(([0-9])+)(F|f|D|d|M|m))|(?<g5>'(([^'\\\u000D\u000A\u0085\u2028\u2029])|(\\\'|\\\""|\\\\|\\0|\\a|\\b|\\f|\\n|\\r|\\t|\\v)|(\\x([0-9A-Fa-f]){1,4})|(\\u([0-9A-Fa-f]){4}|\\u([0-9A-Fa-f]){8}))')|(?<g6>(""((([^""\\\u000D\u000A\u0085\u2028\u2029])|(\\\'|\\\""|\\\\|\\0|\\a|\\b|\\f|\\n|\\r|\\t|\\v)|(\\x([0-9A-Fa-f]){1,4})|(\\u([0-9A-Fa-f]){4}|\\u([0-9A-Fa-f]){8}))+)?"")|(@""((([^""])|(""""))+)?""))|(?<g7>\$\"")|(?<g8>\$\@\""|\@\$\"")|(?<g9>(((\p{Lu}|\p{Ll}|\p{Lt}|\p{Lm}|\p{Lo}|\p{Nl})|(_|\u005F))(((\p{Lu}|\p{Ll}|\p{Lt}|\p{Lm}|\p{Lo}|\p{Nl})|(\p{Nd})|(\p{Pc})|(\p{Mn}|\p{Mc})|(\p{Cf}))+)?)|\@(((\p{Lu}|\p{Ll}|\p{Lt}|\p{Lm}|\p{Lo}|\p{Nl})|(_|\u005F))(((\p{Lu}|\p{Ll}|\p{Lt}|\p{Lm}|\p{Lo}|\p{Nl})|(\p{Nd})|(\p{Pc})|(\p{Mn}|\p{Mc})|(\p{Cf}))+)?))|(?<g10>(\<\<\=|\?\?|\:\:|\+\+|\-\-|\&\&|\|\||\-\>|\=\=|\!\=|\<\=|\>\=|\+\=|\-\=|\*\=|\/\=|\%\=|\&\=|\|\=|\^\=|\<\<|\=\>|\{|\}|\[|\]|\(|\)|\.|\,|\:|\;|\+|\-|\*|\/|\%|\&|\||\^|\!|\~|\=|\<|\>|\?))|(?<g11>((\p{Zs}|\u0009|\u000B|\u000C)+)?#((\p{Zs}|\u0009|\u000B|\u000C)+)?((((\p{Lu}|\p{Ll}|\p{Lt}|\p{Lm}|\p{Lo}|\p{Nl})|(_|\u005F))(((\p{Lu}|\p{Ll}|\p{Lt}|\p{Lm}|\p{Lo}|\p{Nl})|(\p{Nd})|(\p{Pc})|(\p{Mn}|\p{Mc})|(\p{Cf}))+)?)|\@(((\p{Lu}|\p{Ll}|\p{Lt}|\p{Lm}|\p{Lo}|\p{Nl})|(_|\u005F))(((\p{Lu}|\p{Ll}|\p{Lt}|\p{Lm}|\p{Lo}|\p{Nl})|(\p{Nd})|(\p{Pc})|(\p{Mn}|\p{Mc})|(\p{Cf}))+)?)).*)|(?<g12>(\p{Zs}|\u0009|\u000B|\u000C)+)|(?<g13>[\n\f\r\v])|(?<g14>.)", RegexOptions.ExplicitCapture)
		{
			Scanner = scanner;
		}

		public LexerBase Scanner { get; private set; }
		public static string Id { get; private set; } = "csharpScanner";

		public delegate int scannerCallback (ScannerRegex regex, LexerBase scanner);

			public event scannerCallback identifier_Event;
			public event scannerCallback cs_ops_Event;
			public event scannerCallback pp_directive_Event;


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
				result = 0;
				break;
			case 2:
				Scanner.pushScanner (CommentRegex.Id, text);
				result = 0;
				break;
			case 3:
				result = CsharpDeclarations.tokens.token_integer_literal;
				break;
			case 4:
				result = CsharpDeclarations.tokens.token_real_literal;
				break;
			case 5:
				result = CsharpDeclarations.tokens.token_character_literal;
				break;
			case 6:
				result = CsharpDeclarations.tokens.token_string_literal;
				break;
			case 7:
				Scanner.pushScanner (InterpolatedRegularStringRegex.Id, text);
				result = CsharpDeclarations.tokens.token_irss;
				break;
			case 8:
				Scanner.pushScanner (InterpolatedVerbatimStringRegex.Id, text);
				result = CsharpDeclarations.tokens.token_ivss;
				break;
			case 9:
				result = identifier_Event?.Invoke (this, Scanner);
				break;
			case 10:
				result = cs_ops_Event?.Invoke (this, Scanner);
				break;
			case 11:
				result = pp_directive_Event?.Invoke (this, Scanner);
				break;
			case 12:
				result = 0;
				break;
			case 13:
				result = 0;
				break;
			case 14:
				result = 0;
				break;

			}
			return (result != null) ? (result.Value, matchLength) : (0, matchLength);
		}
	}
}

