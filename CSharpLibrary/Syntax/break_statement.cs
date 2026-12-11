//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule break-statement
	//

	[DataContract]
	public class	break_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule break-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule break-statement
		{
			g_break_statement_1 = 1,	// break ';'

		};
		#endregion
		#region production markers associated with the syntax rule break-statement

		// markers associated with production: break-statement -> break ';'

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule break-statement

		// Constructor declaration(s) associated with production(s) of syntax rule break-statement

		//
		// Constructor associated with the following production(s)
		// break-statement -> break ';'

		//

		public break_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._break_statement_ID, (uint) production_kind.g_break_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_break = p_token;
			children[1] = m_semicolon = p_token_1;
		}

		public break_statement () { }

		// Copy constructor

		public break_statement (break_statement p_break_statement) : base (p_break_statement.id, p_break_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_break_statement.appInfo;
			switch ((production_kind) p_break_statement.kind)
			{
				case production_kind.g_break_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_break = (p_break_statement.m_break != null) ? new SyntaxTreeToken (p_break_statement.m_break) : null) != null) m_break.parent = this;
					if ((children [1] = m_semicolon = (p_break_statement.m_semicolon != null) ? new SyntaxTreeToken (p_break_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "break_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new break_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_break?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule break-statement

		// Content changing function(s) associated with production(s) of syntax rule break-statement

		//
		// Content changing function associated with following production(s)
		// break-statement -> break ';'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_break_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_break = p_token;
			children [1] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule break-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_break != null) && m_break.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule break-statement

		//
		// emit production tree node associated with any production of syntax rule break-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_break_statement_1:
					// emit syntax tree node associated with production
					// break-statement: break ';'

					s += m_break.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule break-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "break_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_break_statement_1:
					// emit syntax tree node associated with production
					// break-statement: break ';'

					s += "break";
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule break-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule break-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			break_statement.production_kind kind = (break_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case break_statement.production_kind.g_break_statement_1:
					// traverse syntax tree node associated with production
					// break-statement: break ';'

						m_break.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_break?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule break-statement
		//

		public void _init ()
		{
			m_break = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule break-statement

		// counter of all nodes associated with syntax rule break-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule break-statement
		[DataMember (Name = "m_break")] public SyntaxTreeToken m_break { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule break-statement

		// delegate function (callback) prototype associated with syntax rule break-statement
		public delegate bool break_statement_Callback (SyntaxTreeCallbackReason reason, break_statement.production_kind kind, break_statement p_break_statement);

		// event associated with syntax rule break-statement
		public event break_statement_Callback break_statement_Event;

		// event trigger associated with syntax rule break-statement
		public bool Raise_break_statement_Event (SyntaxTreeCallbackReason reason, break_statement.production_kind kind, break_statement p_break_statement)
		{
			bool? status = break_statement_Event?.Invoke (reason, kind, p_break_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule break-statement
		//
		// traverse syntax tree node associated with any production of syntax rule break-statement
		//

		public void Traverse (break_statement p_break_statement)
		{
			if (p_break_statement.isLocked())
				return;
			p_break_statement.dolock();
			break_statement.production_kind kind = (break_statement.production_kind) p_break_statement.kind;
			p_break_statement.turn_reset ();
			if (Raise_break_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_break_statement))
			switch (kind)
			{
				case break_statement.production_kind.g_break_statement_1:
					// traverse syntax tree node associated with production
					// break-statement: break ';'

				break;
			}
			Raise_break_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_break_statement);
			p_break_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule break-statement
		//

		public void TraverseCommon (break_statement p_break_statement)
		{
			break_statement.production_kind kind = (break_statement.production_kind) p_break_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_break_statement))
			switch (kind)
			{
				case break_statement.production_kind.g_break_statement_1:
					// traverse syntax tree node associated with production
					// break-statement: break ';'

						TraverseCommon (p_break_statement.m_break);
						TraverseCommon (p_break_statement.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_break_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule break-statement

		//
		// create syntax tree node associated with production
		// break-statement: break ';'

		//

		public break_statement break_statement_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			break_statement p_break_statement_ref = new break_statement(p_token, p_token_1);
			p_token.parent = p_break_statement_ref;
			p_token_1.parent = p_break_statement_ref;
			Raise_break_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, break_statement.production_kind.g_break_statement_1, p_break_statement_ref);
			return p_break_statement_ref;
		}
		#endregion
	};
}
