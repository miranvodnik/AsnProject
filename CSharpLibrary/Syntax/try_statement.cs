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
	// class associated with syntax rule try-statement
	//

	[DataContract]
	public class	try_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule try-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule try-statement
		{
			g_try_statement_1 = 1,	// try block catch-clauses

			g_try_statement_2 = 2,	// try block catch-clauses-optional finally-clause

		};
		#endregion
		#region production markers associated with the syntax rule try-statement

		// markers associated with production: try-statement -> try block catch-clauses

		public enum production_marker_1 : ushort
		{
			m_block,
			m_catch_clauses,
			final
		};

		// markers associated with production: try-statement -> try block catch-clauses-optional finally-clause

		public enum production_marker_2 : ushort
		{
			m_block,
			m_catch_clauses_optional,
			m_finally_clause,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule try-statement

		// Constructor declaration(s) associated with production(s) of syntax rule try-statement

		//
		// Constructor associated with the following production(s)
		// try-statement -> try block catch-clauses

		//

		public try_statement (SyntaxTreeToken p_token, block p_block, catch_clauses p_catch_clauses) : base ((uint) ProductionID._try_statement_ID, (uint) production_kind.g_try_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_try = p_token;
			children[1] = m_block = p_block;
			children[2] = m_catch_clauses = p_catch_clauses;
		}

		//
		// Constructor associated with the following production(s)
		// try-statement -> try block catch-clauses-optional finally-clause

		//

		public try_statement (SyntaxTreeToken p_token, block p_block, catch_clauses_optional p_catch_clauses_optional, finally_clause p_finally_clause) : base ((uint) ProductionID._try_statement_ID, (uint) production_kind.g_try_statement_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_try = p_token;
			children[1] = m_block = p_block;
			children[2] = m_catch_clauses_optional = p_catch_clauses_optional;
			children[3] = m_finally_clause = p_finally_clause;
		}

		public try_statement () { }

		// Copy constructor

		public try_statement (try_statement p_try_statement) : base (p_try_statement.id, p_try_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_try_statement.appInfo;
			switch ((production_kind) p_try_statement.kind)
			{
				case production_kind.g_try_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_try = (p_try_statement.m_try != null) ? new SyntaxTreeToken (p_try_statement.m_try) : null) != null) m_try.parent = this;
					if ((children [1] = m_block = (p_try_statement.m_block != null) ? new block (p_try_statement.m_block) : null) != null) m_block.parent = this;
					if ((children [2] = m_catch_clauses = (p_try_statement.m_catch_clauses != null) ? new catch_clauses (p_try_statement.m_catch_clauses) : null) != null) m_catch_clauses.parent = this;
					break;
				case production_kind.g_try_statement_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_try = (p_try_statement.m_try != null) ? new SyntaxTreeToken (p_try_statement.m_try) : null) != null) m_try.parent = this;
					if ((children [1] = m_block = (p_try_statement.m_block != null) ? new block (p_try_statement.m_block) : null) != null) m_block.parent = this;
					if ((children [2] = m_catch_clauses_optional = (p_try_statement.m_catch_clauses_optional != null) ? new catch_clauses_optional (p_try_statement.m_catch_clauses_optional) : null) != null) m_catch_clauses_optional.parent = this;
					if ((children [3] = m_finally_clause = (p_try_statement.m_finally_clause != null) ? new finally_clause (p_try_statement.m_finally_clause) : null) != null) m_finally_clause.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "try_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new try_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_try?.Dispose ();
			m_block?.Dispose ();
			m_catch_clauses?.Dispose ();
			m_catch_clauses_optional?.Dispose ();
			m_finally_clause?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule try-statement

		// Content changing function(s) associated with production(s) of syntax rule try-statement

		//
		// Content changing function associated with following production(s)
		// try-statement -> try block catch-clauses

		//

		public void change(SyntaxTreeToken p_token, block p_block, catch_clauses p_catch_clauses)
		{
			_init ();
			this.kind = (uint) production_kind.g_try_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_try = p_token;
			children [1] = m_block = p_block;
			children [2] = m_catch_clauses = p_catch_clauses;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// try-statement -> try block catch-clauses-optional finally-clause

		//

		public void change(SyntaxTreeToken p_token, block p_block, catch_clauses_optional p_catch_clauses_optional, finally_clause p_finally_clause)
		{
			_init ();
			this.kind = (uint) production_kind.g_try_statement_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_try = p_token;
			children [1] = m_block = p_block;
			children [2] = m_catch_clauses_optional = p_catch_clauses_optional;
			children [3] = m_finally_clause = p_finally_clause;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule try-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_try != null) && m_try.checkInclusion (element) ||
				(m_block != null) && m_block.checkInclusion (element) ||
				(m_catch_clauses != null) && m_catch_clauses.checkInclusion (element) ||
				(m_catch_clauses_optional != null) && m_catch_clauses_optional.checkInclusion (element) ||
				(m_finally_clause != null) && m_finally_clause.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule try-statement

		//
		// emit production tree node associated with any production of syntax rule try-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_try_statement_1:
					// emit syntax tree node associated with production
					// try-statement: try block catch-clauses

					s += m_try.Emit (depth - 1);
					s += " ";
					s += m_block.Emit (depth - 1);
					s += " ";
					s += m_catch_clauses.Emit (depth - 1);
				break;
				case production_kind.g_try_statement_2:
					// emit syntax tree node associated with production
					// try-statement: try block catch-clauses-optional finally-clause

					s += m_try.Emit (depth - 1);
					s += " ";
					s += m_block.Emit (depth - 1);
					s += " ";
					s += m_catch_clauses_optional.Emit (depth - 1);
					s += " ";
					s += m_finally_clause.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule try-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "try_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_try_statement_1:
					// emit syntax tree node associated with production
					// try-statement: try block catch-clauses

					s += "try";
					s += ' ';
					s += m_block.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_catch_clauses.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_try_statement_2:
					// emit syntax tree node associated with production
					// try-statement: try block catch-clauses-optional finally-clause

					s += "try";
					s += ' ';
					s += m_block.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_catch_clauses_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_finally_clause.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule try-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule try-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			try_statement.production_kind kind = (try_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case try_statement.production_kind.g_try_statement_1:
					// traverse syntax tree node associated with production
					// try-statement: try block catch-clauses

						m_try.Visit (visitor, appData);
						m_block.Visit (visitor, appData);
						m_catch_clauses.Visit (visitor, appData);
				break;
				case try_statement.production_kind.g_try_statement_2:
					// traverse syntax tree node associated with production
					// try-statement: try block catch-clauses-optional finally-clause

						m_try.Visit (visitor, appData);
						m_block.Visit (visitor, appData);
						m_catch_clauses_optional.Visit (visitor, appData);
						m_finally_clause.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_try?.reparent (this);
			m_block?.reparent (this);
			m_catch_clauses?.reparent (this);
			m_catch_clauses_optional?.reparent (this);
			m_finally_clause?.reparent (this);
		}

		//
		// initialize object associated with syntax rule try-statement
		//

		public void _init ()
		{
			m_try = null;
			m_block = null;
			m_catch_clauses = null;
			m_catch_clauses_optional = null;
			m_finally_clause = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule try-statement

		// counter of all nodes associated with syntax rule try-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule try-statement
		[DataMember (Name = "m_try")] public SyntaxTreeToken m_try { get; private set; }
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		[DataMember (Name = "m_catch_clauses")] public catch_clauses m_catch_clauses { get; private set; }
		[DataMember (Name = "m_catch_clauses_optional")] public catch_clauses_optional m_catch_clauses_optional { get; private set; }
		[DataMember (Name = "m_finally_clause")] public finally_clause m_finally_clause { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule try-statement

		// delegate function (callback) prototype associated with syntax rule try-statement
		public delegate bool try_statement_Callback (SyntaxTreeCallbackReason reason, try_statement.production_kind kind, try_statement p_try_statement);

		// event associated with syntax rule try-statement
		public event try_statement_Callback try_statement_Event;

		// event trigger associated with syntax rule try-statement
		public bool Raise_try_statement_Event (SyntaxTreeCallbackReason reason, try_statement.production_kind kind, try_statement p_try_statement)
		{
			bool? status = try_statement_Event?.Invoke (reason, kind, p_try_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule try-statement
		//
		// traverse syntax tree node associated with any production of syntax rule try-statement
		//

		public void Traverse (try_statement p_try_statement)
		{
			if (p_try_statement.isLocked())
				return;
			p_try_statement.dolock();
			try_statement.production_kind kind = (try_statement.production_kind) p_try_statement.kind;
			p_try_statement.turn_reset ();
			if (Raise_try_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_try_statement))
			switch (kind)
			{
				case try_statement.production_kind.g_try_statement_1:
					// traverse syntax tree node associated with production
					// try-statement: try block catch-clauses

					if (Raise_try_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_try_statement))
						Traverse (p_try_statement.m_block);
					p_try_statement.turn_inc ();
					if (Raise_try_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_try_statement))
						Traverse (p_try_statement.m_catch_clauses);
					p_try_statement.turn_inc ();
					Raise_try_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_try_statement);
				break;
				case try_statement.production_kind.g_try_statement_2:
					// traverse syntax tree node associated with production
					// try-statement: try block catch-clauses-optional finally-clause

					if (Raise_try_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_try_statement))
						Traverse (p_try_statement.m_block);
					p_try_statement.turn_inc ();
					if (Raise_try_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_try_statement))
						Traverse (p_try_statement.m_catch_clauses_optional);
					p_try_statement.turn_inc ();
					if (Raise_try_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_try_statement))
						Traverse (p_try_statement.m_finally_clause);
					p_try_statement.turn_inc ();
					Raise_try_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_try_statement);
				break;
			}
			Raise_try_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_try_statement);
			p_try_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule try-statement
		//

		public void TraverseCommon (try_statement p_try_statement)
		{
			try_statement.production_kind kind = (try_statement.production_kind) p_try_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_try_statement))
			switch (kind)
			{
				case try_statement.production_kind.g_try_statement_1:
					// traverse syntax tree node associated with production
					// try-statement: try block catch-clauses

						TraverseCommon (p_try_statement.m_try);
						TraverseCommon (p_try_statement.m_block);
						TraverseCommon (p_try_statement.m_catch_clauses);
				break;
				case try_statement.production_kind.g_try_statement_2:
					// traverse syntax tree node associated with production
					// try-statement: try block catch-clauses-optional finally-clause

						TraverseCommon (p_try_statement.m_try);
						TraverseCommon (p_try_statement.m_block);
						TraverseCommon (p_try_statement.m_catch_clauses_optional);
						TraverseCommon (p_try_statement.m_finally_clause);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_try_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule try-statement

		//
		// create syntax tree node associated with production
		// try-statement: try block catch-clauses

		//

		public try_statement try_statement_1 (SyntaxTreeToken p_token, block p_block, catch_clauses p_catch_clauses)
		{
			try_statement p_try_statement_ref = new try_statement(p_token, p_block, p_catch_clauses);
			p_token.parent = p_try_statement_ref;
			p_block.parent = p_try_statement_ref;
			p_catch_clauses.parent = p_try_statement_ref;
			Raise_try_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, try_statement.production_kind.g_try_statement_1, p_try_statement_ref);
			return p_try_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// try-statement: try block catch-clauses-optional finally-clause

		//

		public try_statement try_statement_2 (SyntaxTreeToken p_token, block p_block, catch_clauses_optional p_catch_clauses_optional, finally_clause p_finally_clause)
		{
			try_statement p_try_statement_ref = new try_statement(p_token, p_block, p_catch_clauses_optional, p_finally_clause);
			p_token.parent = p_try_statement_ref;
			p_block.parent = p_try_statement_ref;
			p_catch_clauses_optional.parent = p_try_statement_ref;
			p_finally_clause.parent = p_try_statement_ref;
			Raise_try_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, try_statement.production_kind.g_try_statement_2, p_try_statement_ref);
			return p_try_statement_ref;
		}
		#endregion
	};
}
