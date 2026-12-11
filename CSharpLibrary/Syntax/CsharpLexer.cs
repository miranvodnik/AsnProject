//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Anglr.Lexer.Core;
using Csharp.RegexLib;

namespace Csharp.Lexer
{

	public class CsharpLexer : LexerBase
	{
		public CommentRegex CommentRegex { get { return (CommentRegex) regarray [commentScanner]; } }
		public InterpolatedRegularStringRegex InterpolatedRegularStringRegex { get { return (InterpolatedRegularStringRegex) regarray [interpolatedRegularStringScanner]; } }
		public InterpolatedVerbatimStringRegex InterpolatedVerbatimStringRegex { get { return (InterpolatedVerbatimStringRegex) regarray [interpolatedVerbatimStringScanner]; } }
		public InterpolatedScannerRegex InterpolatedScannerRegex { get { return (InterpolatedScannerRegex) regarray [interpolatedScanner]; } }
		public ScannerRegex ScannerRegex { get { return (ScannerRegex) regarray [csharpScanner]; } }
		public object [] Info { get; private set; }
		public CsharpLexer (TextReader textReader, object [] info = null)
		{
			Info = info;
			Init ();
			pushInput (textReader);
			pushScanner (csharpScanner, "");
		}

		public CsharpLexer (string [] lines, object [] info = null)
		{
			Info = info;
			Init ();
			pushInput (lines);
			pushScanner (csharpScanner, "");
		}

		public CsharpLexer (string line, object [] info = null)
		{
			Info = info;
			Init ();
			pushInput (line);
			pushScanner (csharpScanner, "");
		}

		public void Init ()
		{
			regarray = new RegexInterface []
			{
				new CommentRegex (this),
				new InterpolatedRegularStringRegex (this),
				new InterpolatedVerbatimStringRegex (this),
				new InterpolatedScannerRegex (this),
				new ScannerRegex (this),
			};
		}

		public override int ScannerNameToId (string name) => scannerIds [name];
		public override RegexInterface GetRegexInterface (int index) => regarray [index];
		// array of regular expression scanners
		private RegexInterface [] regarray = null;
		private Dictionary<string, int> scannerIds = new Dictionary<string, int>
		{
			{
				CommentRegex.Id,
				commentScanner
			},
			{
				InterpolatedRegularStringRegex.Id,
				interpolatedRegularStringScanner
			},
			{
				InterpolatedVerbatimStringRegex.Id,
				interpolatedVerbatimStringScanner
			},
			{
				InterpolatedScannerRegex.Id,
				interpolatedScanner
			},
			{
				ScannerRegex.Id,
				csharpScanner
			},
		};

		// scanner codes
		public const int commentScanner = 0;
		public const int interpolatedRegularStringScanner = 1;
		public const int interpolatedVerbatimStringScanner = 2;
		public const int interpolatedScanner = 3;
		public const int csharpScanner = 4;
	}
}

