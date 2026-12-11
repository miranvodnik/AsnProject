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
	// class associated with syntax rule empty-statement
	//

	[DataContract]
	public class	empty_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule empty-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule empty-statement
		{
			g_empty_statement_1 = 1,	// ';'

		};
		#endregion
		#region production markers associated with the syntax rule empty-statement

		// markers associated with production: empty-statement -> ';'

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule empty-statement

		// Constructor declaration(s) associated with production(s) of syntax rule empty-statement

		//
		// Constructor associated with the following production(s)
		// empty-statement -> ';'

		//

		public empty_statement (SyntaxTreeToken p_token) : base ((uint) ProductionID._empty_statement_ID, (uint) production_kind.g_empty_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_semicolon = p_token;
		}

		public empty_statement () { }

		// Copy constructor

		public empty_statement (empty_statement p_empty_statement) : base (p_empty_statement.id, p_empty_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_empty_statement.appInfo;
			switch ((production_kind) p_empty_statement.kind)
			{
				case production_kind.g_empty_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_semicolon = (p_empty_statement.m_semicolon != null) ? new SyntaxTreeToken (p_empty_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "empty_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new empty_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule empty-statement

		// Content changing function(s) associated with production(s) of syntax rule empty-statement

		//
		// Content changing function associated with following production(s)
		// empty-statement -> ';'

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_empty_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_semicolon = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule empty-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule empty-statement

		//
		// emit production tree node associated with any production of syntax rule empty-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_empty_statement_1:
					// emit syntax tree node associated with production
					// empty-statement: ';'

					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule empty-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "empty_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_empty_statement_1:
					// emit syntax tree node associated with production
					// empty-statement: ';'

					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule empty-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule empty-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			empty_statement.production_kind kind = (empty_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case empty_statement.production_kind.g_empty_statement_1:
					// traverse syntax tree node associated with production
					// empty-statement: ';'

						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule empty-statement
		//

		public void _init ()
		{
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule empty-statement

		// counter of all nodes associated with syntax rule empty-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule empty-statement
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule empty-statement

		// delegate function (callback) prototype associated with syntax rule empty-statement
		public delegate bool empty_statement_Callback (SyntaxTreeCallbackReason reason, empty_statement.production_kind kind, empty_statement p_empty_statement);

		// event associated with syntax rule empty-statement
		public event empty_statement_Callback empty_statement_Event;

		// event trigger associated with syntax rule empty-statement
		public bool Raise_empty_statement_Event (SyntaxTreeCallbackReason reason, empty_statement.production_kind kind, empty_statement p_empty_statement)
		{
			bool? status = empty_statement_Event?.Invoke (reason, kind, p_empty_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule empty-statement
		//
		// traverse syntax tree node associated with any production of syntax rule empty-statement
		//

		public void Traverse (empty_statement p_empty_statement)
		{
			if (p_empty_statement.isLocked())
				return;
			p_empty_statement.dolock();
			empty_statement.production_kind kind = (empty_statement.production_kind) p_empty_statement.kind;
			p_empty_statement.turn_reset ();
			if (Raise_empty_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_empty_statement))
			switch (kind)
			{
				case empty_statement.production_kind.g_empty_statement_1:
					// traverse syntax tree node associated with production
					// empty-statement: ';'

				break;
			}
			Raise_empty_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_empty_statement);
			p_empty_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule empty-statement
		//

		public void TraverseCommon (empty_statement p_empty_statement)
		{
			empty_statement.production_kind kind = (empty_statement.production_kind) p_empty_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_empty_statement))
			switch (kind)
			{
				case empty_statement.production_kind.g_empty_statement_1:
					// traverse syntax tree node associated with production
					// empty-statement: ';'

						TraverseCommon (p_empty_statement.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_empty_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule empty-statement

		//
		// create syntax tree node associated with production
		// empty-statement: ';'

		//

		public empty_statement empty_statement_1 (SyntaxTreeToken p_token)
		{
			empty_statement p_empty_statement_ref = new empty_statement(p_token);
			p_token.parent = p_empty_statement_ref;
			Raise_empty_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, empty_statement.production_kind.g_empty_statement_1, p_empty_statement_ref);
			return p_empty_statement_ref;
		}
		#endregion
	};
}
