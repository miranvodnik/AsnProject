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
	// class associated with syntax rule lock-statement
	//

	[DataContract]
	public class	lock_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule lock-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule lock-statement
		{
			g_lock_statement_1 = 1,	// lock '(' expression ')' embedded-statement

		};
		#endregion
		#region production markers associated with the syntax rule lock-statement

		// markers associated with production: lock-statement -> lock '(' expression ')' embedded-statement

		public enum production_marker_1 : ushort
		{
			m_expression,
			m_embedded_statement,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule lock-statement

		// Constructor declaration(s) associated with production(s) of syntax rule lock-statement

		//
		// Constructor associated with the following production(s)
		// lock-statement -> lock '(' expression ')' embedded-statement

		//

		public lock_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement) : base ((uint) ProductionID._lock_statement_ID, (uint) production_kind.g_lock_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_lock = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_expression = p_expression;
			children[3] = m_rrb = p_token_2;
			children[4] = m_embedded_statement = p_embedded_statement;
		}

		public lock_statement () { }

		// Copy constructor

		public lock_statement (lock_statement p_lock_statement) : base (p_lock_statement.id, p_lock_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_lock_statement.appInfo;
			switch ((production_kind) p_lock_statement.kind)
			{
				case production_kind.g_lock_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_lock = (p_lock_statement.m_lock != null) ? new SyntaxTreeToken (p_lock_statement.m_lock) : null) != null) m_lock.parent = this;
					if ((children [1] = m_lrb = (p_lock_statement.m_lrb != null) ? new SyntaxTreeToken (p_lock_statement.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_expression = (p_lock_statement.m_expression != null) ? new expression (p_lock_statement.m_expression) : null) != null) m_expression.parent = this;
					if ((children [3] = m_rrb = (p_lock_statement.m_rrb != null) ? new SyntaxTreeToken (p_lock_statement.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [4] = m_embedded_statement = (p_lock_statement.m_embedded_statement != null) ? new embedded_statement (p_lock_statement.m_embedded_statement) : null) != null) m_embedded_statement.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "lock_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new lock_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lock?.Dispose ();
			m_lrb?.Dispose ();
			m_expression?.Dispose ();
			m_rrb?.Dispose ();
			m_embedded_statement?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule lock-statement

		// Content changing function(s) associated with production(s) of syntax rule lock-statement

		//
		// Content changing function associated with following production(s)
		// lock-statement -> lock '(' expression ')' embedded-statement

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_lock_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_lock = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_expression = p_expression;
			children [3] = m_rrb = p_token_2;
			children [4] = m_embedded_statement = p_embedded_statement;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule lock-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lock != null) && m_lock.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_embedded_statement != null) && m_embedded_statement.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule lock-statement

		//
		// emit production tree node associated with any production of syntax rule lock-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_lock_statement_1:
					// emit syntax tree node associated with production
					// lock-statement: lock '(' expression ')' embedded-statement

					s += m_lock.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_embedded_statement.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule lock-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "lock_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_lock_statement_1:
					// emit syntax tree node associated with production
					// lock-statement: lock '(' expression ')' embedded-statement

					s += "lock";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
					s += ' ';
					s += m_embedded_statement.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule lock-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule lock-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			lock_statement.production_kind kind = (lock_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case lock_statement.production_kind.g_lock_statement_1:
					// traverse syntax tree node associated with production
					// lock-statement: lock '(' expression ')' embedded-statement

						m_lock.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_embedded_statement.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lock?.reparent (this);
			m_lrb?.reparent (this);
			m_expression?.reparent (this);
			m_rrb?.reparent (this);
			m_embedded_statement?.reparent (this);
		}

		//
		// initialize object associated with syntax rule lock-statement
		//

		public void _init ()
		{
			m_lock = null;
			m_lrb = null;
			m_expression = null;
			m_rrb = null;
			m_embedded_statement = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule lock-statement

		// counter of all nodes associated with syntax rule lock-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule lock-statement
		[DataMember (Name = "m_lock")] public SyntaxTreeToken m_lock { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_embedded_statement")] public embedded_statement m_embedded_statement { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule lock-statement

		// delegate function (callback) prototype associated with syntax rule lock-statement
		public delegate bool lock_statement_Callback (SyntaxTreeCallbackReason reason, lock_statement.production_kind kind, lock_statement p_lock_statement);

		// event associated with syntax rule lock-statement
		public event lock_statement_Callback lock_statement_Event;

		// event trigger associated with syntax rule lock-statement
		public bool Raise_lock_statement_Event (SyntaxTreeCallbackReason reason, lock_statement.production_kind kind, lock_statement p_lock_statement)
		{
			bool? status = lock_statement_Event?.Invoke (reason, kind, p_lock_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule lock-statement
		//
		// traverse syntax tree node associated with any production of syntax rule lock-statement
		//

		public void Traverse (lock_statement p_lock_statement)
		{
			if (p_lock_statement.isLocked())
				return;
			p_lock_statement.dolock();
			lock_statement.production_kind kind = (lock_statement.production_kind) p_lock_statement.kind;
			p_lock_statement.turn_reset ();
			if (Raise_lock_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_lock_statement))
			switch (kind)
			{
				case lock_statement.production_kind.g_lock_statement_1:
					// traverse syntax tree node associated with production
					// lock-statement: lock '(' expression ')' embedded-statement

					if (Raise_lock_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_lock_statement))
						Traverse (p_lock_statement.m_expression);
					p_lock_statement.turn_inc ();
					if (Raise_lock_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_lock_statement))
						Traverse (p_lock_statement.m_embedded_statement);
					p_lock_statement.turn_inc ();
					Raise_lock_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_lock_statement);
				break;
			}
			Raise_lock_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_lock_statement);
			p_lock_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule lock-statement
		//

		public void TraverseCommon (lock_statement p_lock_statement)
		{
			lock_statement.production_kind kind = (lock_statement.production_kind) p_lock_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_lock_statement))
			switch (kind)
			{
				case lock_statement.production_kind.g_lock_statement_1:
					// traverse syntax tree node associated with production
					// lock-statement: lock '(' expression ')' embedded-statement

						TraverseCommon (p_lock_statement.m_lock);
						TraverseCommon (p_lock_statement.m_lrb);
						TraverseCommon (p_lock_statement.m_expression);
						TraverseCommon (p_lock_statement.m_rrb);
						TraverseCommon (p_lock_statement.m_embedded_statement);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_lock_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule lock-statement

		//
		// create syntax tree node associated with production
		// lock-statement: lock '(' expression ')' embedded-statement

		//

		public lock_statement lock_statement_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement)
		{
			lock_statement p_lock_statement_ref = new lock_statement(p_token, p_token_1, p_expression, p_token_2, p_embedded_statement);
			p_token.parent = p_lock_statement_ref;
			p_token_1.parent = p_lock_statement_ref;
			p_expression.parent = p_lock_statement_ref;
			p_token_2.parent = p_lock_statement_ref;
			p_embedded_statement.parent = p_lock_statement_ref;
			Raise_lock_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, lock_statement.production_kind.g_lock_statement_1, p_lock_statement_ref);
			return p_lock_statement_ref;
		}
		#endregion
	};
}
