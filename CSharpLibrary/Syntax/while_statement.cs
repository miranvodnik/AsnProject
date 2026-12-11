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
	// class associated with syntax rule while-statement
	//

	[DataContract]
	public class	while_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule while-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule while-statement
		{
			g_while_statement_1 = 1,	// while '(' boolean-expression ')' embedded-statement

		};
		#endregion
		#region production markers associated with the syntax rule while-statement

		// markers associated with production: while-statement -> while '(' boolean-expression ')' embedded-statement

		public enum production_marker_1 : ushort
		{
			m_boolean_expression,
			m_embedded_statement,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule while-statement

		// Constructor declaration(s) associated with production(s) of syntax rule while-statement

		//
		// Constructor associated with the following production(s)
		// while-statement -> while '(' boolean-expression ')' embedded-statement

		//

		public while_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement) : base ((uint) ProductionID._while_statement_ID, (uint) production_kind.g_while_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_while = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_boolean_expression = p_boolean_expression;
			children[3] = m_rrb = p_token_2;
			children[4] = m_embedded_statement = p_embedded_statement;
		}

		public while_statement () { }

		// Copy constructor

		public while_statement (while_statement p_while_statement) : base (p_while_statement.id, p_while_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_while_statement.appInfo;
			switch ((production_kind) p_while_statement.kind)
			{
				case production_kind.g_while_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_while = (p_while_statement.m_while != null) ? new SyntaxTreeToken (p_while_statement.m_while) : null) != null) m_while.parent = this;
					if ((children [1] = m_lrb = (p_while_statement.m_lrb != null) ? new SyntaxTreeToken (p_while_statement.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_boolean_expression = (p_while_statement.m_boolean_expression != null) ? new boolean_expression (p_while_statement.m_boolean_expression) : null) != null) m_boolean_expression.parent = this;
					if ((children [3] = m_rrb = (p_while_statement.m_rrb != null) ? new SyntaxTreeToken (p_while_statement.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [4] = m_embedded_statement = (p_while_statement.m_embedded_statement != null) ? new embedded_statement (p_while_statement.m_embedded_statement) : null) != null) m_embedded_statement.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "while_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new while_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_while?.Dispose ();
			m_lrb?.Dispose ();
			m_boolean_expression?.Dispose ();
			m_rrb?.Dispose ();
			m_embedded_statement?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule while-statement

		// Content changing function(s) associated with production(s) of syntax rule while-statement

		//
		// Content changing function associated with following production(s)
		// while-statement -> while '(' boolean-expression ')' embedded-statement

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_while_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_while = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_boolean_expression = p_boolean_expression;
			children [3] = m_rrb = p_token_2;
			children [4] = m_embedded_statement = p_embedded_statement;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule while-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_while != null) && m_while.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_boolean_expression != null) && m_boolean_expression.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_embedded_statement != null) && m_embedded_statement.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule while-statement

		//
		// emit production tree node associated with any production of syntax rule while-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_while_statement_1:
					// emit syntax tree node associated with production
					// while-statement: while '(' boolean-expression ')' embedded-statement

					s += m_while.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_boolean_expression.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_embedded_statement.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule while-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "while_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_while_statement_1:
					// emit syntax tree node associated with production
					// while-statement: while '(' boolean-expression ')' embedded-statement

					s += "while";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_boolean_expression.EmitProductionTree (depth - 1);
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
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule while-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule while-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			while_statement.production_kind kind = (while_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case while_statement.production_kind.g_while_statement_1:
					// traverse syntax tree node associated with production
					// while-statement: while '(' boolean-expression ')' embedded-statement

						m_while.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_boolean_expression.Visit (visitor, appData);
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

			m_while?.reparent (this);
			m_lrb?.reparent (this);
			m_boolean_expression?.reparent (this);
			m_rrb?.reparent (this);
			m_embedded_statement?.reparent (this);
		}

		//
		// initialize object associated with syntax rule while-statement
		//

		public void _init ()
		{
			m_while = null;
			m_lrb = null;
			m_boolean_expression = null;
			m_rrb = null;
			m_embedded_statement = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule while-statement

		// counter of all nodes associated with syntax rule while-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule while-statement
		[DataMember (Name = "m_while")] public SyntaxTreeToken m_while { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_boolean_expression")] public boolean_expression m_boolean_expression { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_embedded_statement")] public embedded_statement m_embedded_statement { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule while-statement

		// delegate function (callback) prototype associated with syntax rule while-statement
		public delegate bool while_statement_Callback (SyntaxTreeCallbackReason reason, while_statement.production_kind kind, while_statement p_while_statement);

		// event associated with syntax rule while-statement
		public event while_statement_Callback while_statement_Event;

		// event trigger associated with syntax rule while-statement
		public bool Raise_while_statement_Event (SyntaxTreeCallbackReason reason, while_statement.production_kind kind, while_statement p_while_statement)
		{
			bool? status = while_statement_Event?.Invoke (reason, kind, p_while_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule while-statement
		//
		// traverse syntax tree node associated with any production of syntax rule while-statement
		//

		public void Traverse (while_statement p_while_statement)
		{
			if (p_while_statement.isLocked())
				return;
			p_while_statement.dolock();
			while_statement.production_kind kind = (while_statement.production_kind) p_while_statement.kind;
			p_while_statement.turn_reset ();
			if (Raise_while_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_while_statement))
			switch (kind)
			{
				case while_statement.production_kind.g_while_statement_1:
					// traverse syntax tree node associated with production
					// while-statement: while '(' boolean-expression ')' embedded-statement

					if (Raise_while_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_while_statement))
						Traverse (p_while_statement.m_boolean_expression);
					p_while_statement.turn_inc ();
					if (Raise_while_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_while_statement))
						Traverse (p_while_statement.m_embedded_statement);
					p_while_statement.turn_inc ();
					Raise_while_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_while_statement);
				break;
			}
			Raise_while_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_while_statement);
			p_while_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule while-statement
		//

		public void TraverseCommon (while_statement p_while_statement)
		{
			while_statement.production_kind kind = (while_statement.production_kind) p_while_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_while_statement))
			switch (kind)
			{
				case while_statement.production_kind.g_while_statement_1:
					// traverse syntax tree node associated with production
					// while-statement: while '(' boolean-expression ')' embedded-statement

						TraverseCommon (p_while_statement.m_while);
						TraverseCommon (p_while_statement.m_lrb);
						TraverseCommon (p_while_statement.m_boolean_expression);
						TraverseCommon (p_while_statement.m_rrb);
						TraverseCommon (p_while_statement.m_embedded_statement);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_while_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule while-statement

		//
		// create syntax tree node associated with production
		// while-statement: while '(' boolean-expression ')' embedded-statement

		//

		public while_statement while_statement_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement)
		{
			while_statement p_while_statement_ref = new while_statement(p_token, p_token_1, p_boolean_expression, p_token_2, p_embedded_statement);
			p_token.parent = p_while_statement_ref;
			p_token_1.parent = p_while_statement_ref;
			p_boolean_expression.parent = p_while_statement_ref;
			p_token_2.parent = p_while_statement_ref;
			p_embedded_statement.parent = p_while_statement_ref;
			Raise_while_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, while_statement.production_kind.g_while_statement_1, p_while_statement_ref);
			return p_while_statement_ref;
		}
		#endregion
	};
}
