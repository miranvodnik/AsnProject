using Anglr.Compiler;
using Anglr.Declarations;
using Anglr.Parser;
using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
using AnglrBreakPointDBLibrary;
using AnglrLibrary;
using AnglrLogLibrary;
using Csharp.Declarations;
using Csharp.Lexer;
using Csharp.Scanner;
using Csharp.Parser;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.SymbolStore;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using PdaLibrary;

namespace CSharpParserExample
{
    internal class Program
    {
        static void Main (string [] args) => (new CSharpParserExample ()).MainTask (args);
    }

    internal class CSharpParserExample
    {
        public IAnglrLogger Logger { get; private set; }
        public PdaWorker PdaWorker { get; private set; }
        [AllowNull] public CsharpParser Parser { get; private set; }
        [AllowNull] public CsharpLexer Lexer { get; private set; }
        [AllowNull] public string GrammarFileName { get; private set; }
        private bool reduceBP = false;

        public CSharpParserExample ()
        {
            Logger = new AsnLogger ();
            GrammarFileName = null;
        }

        internal void MainTask (string [] args)
        {
            bool grammarFlag = false;
            // parse every source file named in command line
            foreach (string arg in args)
            {
                if (arg == "-grammar")
                {
                    grammarFlag = true;
                    continue;
                }
                if (grammarFlag)
                {
                    grammarFlag = false;
                    GrammarFileName = arg;
                    PdaWorker = new PdaWorker (GrammarFileName, Logger);
                    PdaWorker.InvokeAnglrCompiler ();
                    continue;
                }

                Parser = new CsharpParser (null, new ConsoleAnglrLogger ())
                {
                    ParseTree = true,
                    Loop = true
                };
                Lexer = new CsharpLexer (new StreamReader (arg));

                // register method reporting syntax errors
                Parser.Error_Event += (int lineno, int column, int token, string tokenString) =>
                {
                    Console.Error.WriteLine ($"Syntax error: file ({arg}), line ({lineno}), column ({column}), token ({token} - {tokenString}");
                    return true;    // continue parsing
                };

                // implement all InterpolatedScannerRegex's events otherwise they will throw exceptions
                // or they will mimic 'skip' scanner operation if you delete them
                {
                    Csharp.RegexLib.InterpolatedScannerRegex scanner = Lexer.InterpolatedScannerRegex;
                    scanner.identifier_Event += (regex, scanner) =>
                    {
                        (int, bool) t = CsharpScannerInternals.findReservedWord (regex.text);
                        if (t.Item2)
                            scanner.secondary = CsharpDeclarations.tokens.token_raw_identifier;
                        return (t.Item1 < 0) ? CsharpDeclarations.tokens.token_raw_identifier : t.Item1;
                    };
                    scanner.cs_ops_Event += (regex, scanner) =>
                    {
                        int t = CsharpScannerInternals.findOperator (regex.text);
                        return (t < 0) ? 0 : t;
                    };
                }
                // implement all ScannerRegex's events otherwise they will throw exceptions
                // or they will mimic 'skip' scanner operation if you delete them
                {
                    Csharp.RegexLib.ScannerRegex scanner = Lexer.ScannerRegex;
                    scanner.identifier_Event += (regex, scanner) =>
                    {
                        (int, bool) t = CsharpScannerInternals.findReservedWord (regex.text);
                        if (t.Item2)
                            scanner.secondary = CsharpDeclarations.tokens.token_raw_identifier;
                        return (t.Item1 < 0) ? CsharpDeclarations.tokens.token_raw_identifier : t.Item1;
                    };
                    scanner.cs_ops_Event += (regex, scanner) =>
                    {
                        int t = CsharpScannerInternals.findOperator (regex.text);
                        return (t < 0) ? 0 : t;
                    };
                    scanner.pp_directive_Event += (regex, scanner) => 0;
                }

                if (PdaWorker != null)
                {
                    int magicNr = Parser.magicNumber ();
                    if (PdaWorker.MagicNr != magicNr)
                        ;
                    Parser.StartParserEvent += Parser_StartParserEvent;
                    Parser.SyntaxErrorEvent += Parser_SyntaxErrorEvent;
                    Parser.ShiftStepEvent += Parser_ShiftStepEvent;
                    Parser.ReduceStepEvent += Parser_ReduceStepEvent;
                    Parser.SplitStepEvent += Parser_SplitStepEvent;
                    Parser.LoopStepEvent += Parser_LoopStepEvent;
                    Parser.JoinEvent += Parser_JoinEvent;
                    Parser.FinalStepEvent += Parser_FinalStepEvent;
                    Parser.StopParserEvent += Parser_StopParserEvent;
                }

                if (false)
                    Parser.if_statement_Event += (SyntaxTreeCallbackReason reason, if_statement.production_kind kind, if_statement p_if_statement) =>
                    {
                        if (reason == SyntaxTreeCallbackReason.BuilderCallbackReason)
                            reduceBP = true;
                        return true;
                    };
                if (true)
                    Parser.class_modifier_Event += (SyntaxTreeCallbackReason reason, class_modifier.production_kind kind, class_modifier p_class_modifier) =>
                    {
                        if (reason == SyntaxTreeCallbackReason.BuilderCallbackReason)
                            reduceBP = true;
                        return true;
                    };

                // invoke parser
                if (Parser.parse (Lexer) != 0)
                    continue;   // errors, skip current file

                // visit every node of every syntax tree generated for current source file
                foreach (var syntaxTree in Parser.parseList)
                {
                    // establish clear parent-child relationships
                    syntaxTree.reparent (null);
                    // create walker object
                    CSharpTestWalker asnSyntaxTreeVisitor = new CSharpTestWalker (Logger);
                    // visit all nodes of syntax tree
                    asnSyntaxTreeVisitor.Traverse (syntaxTree as compilation_unit);
                }
            }
        }

        private void Parser_StartParserEvent (int stackNr, object [] info = null)
        {
        }

        private void Parser_SyntaxErrorEvent (int stackNr, int state)
        {
        }

        private void Parser_ShiftStepEvent (int stackNr, int state, int tokenValue, string tokenName, string tokenText, bool conflict)
        {
        }

        private void Parser_ReduceStepEvent (int stackNr, int prodNr, int ruleNr, string ruleName, int prodLen, int fallingState, int bottomState, int risingState, SyntaxTreeBase currentValue, bool conflict)
        {
            if (reduceBP)
            {
                foreach (var production in PdaWorker.AnalyzeParserPDAStacks (Parser.stackSet))
                    PdaWorker.DisplayPdaProduction (production, 0);
                reduceBP = false;
            }
        }

        private void Parser_SplitStepEvent (int stackNr, int state, bool begin)
        {
        }

        private void Parser_LoopStepEvent (int stackNr, int state)
        {
        }

        private void Parser_JoinEvent (int stackNr, int joinNr)
        {
            foreach (var production in PdaWorker.AnalyzeParserPDAStacks (Parser.stackSet))
                PdaWorker.DisplayPdaProduction (production, 0);
        }

        private void Parser_FinalStepEvent (int stackNr)
        {
        }

        private void Parser_StopParserEvent ()
        {
        }
    }

    public class CSharpTestWalker : Csharp.Parser.SyntaxTreeWalker
    {
        public IAnglrLogger Logger { get; private set; }
        public CSharpTestWalker (IAnglrLogger logger)
        {
            Logger = logger ?? new VoidAnglrLogger ();

            compilation_unit_Event += (reason, kind, p_compilation_unit) =>
            {
                switch (reason)
                {
                case SyntaxTreeCallbackReason.BuilderCallbackReason:
                    break;
                case SyntaxTreeCallbackReason.IterationPrologueCallbackReason:
                    break;
                case SyntaxTreeCallbackReason.TraversalPrologueCallbackReason:
                    break;
                case SyntaxTreeCallbackReason.TraversalMidTermCallbackReason:
                    break;
                case SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason:
                    break;
                case SyntaxTreeCallbackReason.IterationEpilogueCallbackReason:
                    break;
                }
                return true;
            };
            class_declaration_Event += (reason, kind, p_class_declaration) =>
            {
                if (reason != SyntaxTreeCallbackReason.TraversalPrologueCallbackReason)
                    return true;
                Logger.InfoLine ($"class: {p_class_declaration.m_identifier.m_raw_identifier.text}");
                return true;
            };

            class_member_declaration_Event += (reason, kind, p_class_member_declaration) =>
            {
                if (reason != SyntaxTreeCallbackReason.TraversalPrologueCallbackReason)
                    return true;
                switch ((class_member_declaration.production_kind) p_class_member_declaration.kind)
                {
                case class_member_declaration.production_kind.g_class_member_declaration_1:
                    Logger.InfoLine ("constant:");
                    break;
                case class_member_declaration.production_kind.g_class_member_declaration_2:
                    Logger.InfoLine ("field:");
                    break;
                case class_member_declaration.production_kind.g_class_member_declaration_3:
                    Logger.InfoLine ("method:");
                    break;
                case class_member_declaration.production_kind.g_class_member_declaration_4:
                    Logger.InfoLine ("property:");
                    break;
                case class_member_declaration.production_kind.g_class_member_declaration_5:
                    Logger.InfoLine ("event:");
                    break;
                case class_member_declaration.production_kind.g_class_member_declaration_6:
                    Logger.InfoLine ("indexer:");
                    break;
                case class_member_declaration.production_kind.g_class_member_declaration_7:
                    Logger.InfoLine ("operator:");
                    break;
                case class_member_declaration.production_kind.g_class_member_declaration_8:
                    Logger.InfoLine ("constructor:");
                    break;
                case class_member_declaration.production_kind.g_class_member_declaration_9:
                    Logger.InfoLine ("finalizer:");
                    break;
                case class_member_declaration.production_kind.g_class_member_declaration_10:
                    Logger.InfoLine ("static constructor:");
                    break;
                case class_member_declaration.production_kind.g_class_member_declaration_11:
                    Logger.InfoLine ("type:");
                    break;
                default:
                    Logger.InfoLine ($"invalid member kind: {kind}");
                    break;
                }
                return true;
            };
        }
    }
}
