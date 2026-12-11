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
	// class associated with syntax rule continue-statement
	//

	[DataContract]
	public class	continue_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule continue-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule continue-statement
		{
			g_continue_statement_1 = 1,	// continue ';'

		};
		#endregion
		#region production markers associated with the syntax rule continue-statement

		// markers associated with production: continue-statement -> continue ';'

		public enum production_marker_1 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule continue-statement

		// Constructor declaration(s) associated with production(s) of syntax rule continue-statement

		//
		// Constructor associated with the following production(s)
		// continue-statement -> continue ';'

		//

		public continue_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._continue_statement_ID, (uint) production_kind.g_continue_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_continue = p_token;
			children[1] = m_semicolon = p_token_1;
		}

		public continue_statement () { }

		// Copy constructor

		public continue_statement (continue_statement p_continue_statement) : base (p_continue_statement.id, p_continue_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_continue_statement.appInfo;
			switch ((production_kind) p_continue_statement.kind)
			{
				case production_kind.g_continue_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_continue = (p_continue_statement.m_continue != null) ? new SyntaxTreeToken (p_continue_statement.m_continue) : null) != null) m_continue.parent = this;
					if ((children [1] = m_semicolon = (p_continue_statement.m_semicolon != null) ? new SyntaxTreeToken (p_continue_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "continue_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new continue_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_continue?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule continue-statement

		// Content changing function(s) associated with production(s) of syntax rule continue-statement

		//
		// Content changing function associated with following production(s)
		// continue-statement -> continue ';'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_continue_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_continue = p_token;
			children [1] = m_semicolon = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule continue-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_continue != null) && m_continue.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule continue-statement

		//
		// emit production tree node associated with any production of syntax rule continue-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_continue_statement_1:
					// emit syntax tree node associated with production
					// continue-statement: continue ';'

					s += m_continue.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule continue-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "continue_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_continue_statement_1:
					// emit syntax tree node associated with production
					// continue-statement: continue ';'

					s += "continue";
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule continue-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule continue-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			continue_statement.production_kind kind = (continue_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case continue_statement.production_kind.g_continue_statement_1:
					// traverse syntax tree node associated with production
					// continue-statement: continue ';'

						m_continue.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_continue?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule continue-statement
		//

		public void _init ()
		{
			m_continue = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule continue-statement

		// counter of all nodes associated with syntax rule continue-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule continue-statement
		[DataMember (Name = "m_continue")] public SyntaxTreeToken m_continue { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule continue-statement

		// delegate function (callback) prototype associated with syntax rule continue-statement
		public delegate bool continue_statement_Callback (SyntaxTreeCallbackReason reason, continue_statement.production_kind kind, continue_statement p_continue_statement);

		// event associated with syntax rule continue-statement
		public event continue_statement_Callback continue_statement_Event;

		// event trigger associated with syntax rule continue-statement
		public bool Raise_continue_statement_Event (SyntaxTreeCallbackReason reason, continue_statement.production_kind kind, continue_statement p_continue_statement)
		{
			bool? status = continue_statement_Event?.Invoke (reason, kind, p_continue_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule continue-statement
		//
		// traverse syntax tree node associated with any production of syntax rule continue-statement
		//

		public void Traverse (continue_statement p_continue_statement)
		{
			if (p_continue_statement.isLocked())
				return;
			p_continue_statement.dolock();
			continue_statement.production_kind kind = (continue_statement.production_kind) p_continue_statement.kind;
			p_continue_statement.turn_reset ();
			if (Raise_continue_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_continue_statement))
			switch (kind)
			{
				case continue_statement.production_kind.g_continue_statement_1:
					// traverse syntax tree node associated with production
					// continue-statement: continue ';'

				break;
			}
			Raise_continue_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_continue_statement);
			p_continue_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule continue-statement
		//

		public void TraverseCommon (continue_statement p_continue_statement)
		{
			continue_statement.production_kind kind = (continue_statement.production_kind) p_continue_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_continue_statement))
			switch (kind)
			{
				case continue_statement.production_kind.g_continue_statement_1:
					// traverse syntax tree node associated with production
					// continue-statement: continue ';'

						TraverseCommon (p_continue_statement.m_continue);
						TraverseCommon (p_continue_statement.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_continue_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule continue-statement

		//
		// create syntax tree node associated with production
		// continue-statement: continue ';'

		//

		public continue_statement continue_statement_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			continue_statement p_continue_statement_ref = new continue_statement(p_token, p_token_1);
			p_token.parent = p_continue_statement_ref;
			p_token_1.parent = p_continue_statement_ref;
			Raise_continue_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, continue_statement.production_kind.g_continue_statement_1, p_continue_statement_ref);
			return p_continue_statement_ref;
		}
		#endregion
	};
}
