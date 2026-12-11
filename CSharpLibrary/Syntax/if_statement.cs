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
	// class associated with syntax rule if-statement
	//

	[DataContract]
	public class	if_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule if-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule if-statement
		{
			g_if_statement_1 = 1,	// if '(' boolean-expression ')' embedded-statement

			g_if_statement_2 = 2,	// if '(' boolean-expression ')' embedded-statement else embedded-statement

		};
		#endregion
		#region production markers associated with the syntax rule if-statement

		// markers associated with production: if-statement -> if '(' boolean-expression ')' embedded-statement

		public enum production_marker_1 : ushort
		{
			m_boolean_expression,
			m_embedded_statement,
			final
		};

		// markers associated with production: if-statement -> if '(' boolean-expression ')' embedded-statement else embedded-statement

		public enum production_marker_2 : ushort
		{
			m_boolean_expression,
			m_embedded_statement,
			m_embedded_statement_1,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule if-statement

		// Constructor declaration(s) associated with production(s) of syntax rule if-statement

		//
		// Constructor associated with the following production(s)
		// if-statement -> if '(' boolean-expression ')' embedded-statement

		//

		public if_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement) : base ((uint) ProductionID._if_statement_ID, (uint) production_kind.g_if_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_if = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_boolean_expression = p_boolean_expression;
			children[3] = m_rrb = p_token_2;
			children[4] = m_embedded_statement = p_embedded_statement;
		}

		//
		// Constructor associated with the following production(s)
		// if-statement -> if '(' boolean-expression ')' embedded-statement else embedded-statement

		//

		public if_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement, SyntaxTreeToken p_token_3, embedded_statement p_embedded_statement_1) : base ((uint) ProductionID._if_statement_ID, (uint) production_kind.g_if_statement_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
			children[0] = m_if = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_boolean_expression = p_boolean_expression;
			children[3] = m_rrb = p_token_2;
			children[4] = m_embedded_statement = p_embedded_statement;
			children[5] = m_else = p_token_3;
			children[6] = m_embedded_statement_1 = p_embedded_statement_1;
		}

		public if_statement () { }

		// Copy constructor

		public if_statement (if_statement p_if_statement) : base (p_if_statement.id, p_if_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_if_statement.appInfo;
			switch ((production_kind) p_if_statement.kind)
			{
				case production_kind.g_if_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_if = (p_if_statement.m_if != null) ? new SyntaxTreeToken (p_if_statement.m_if) : null) != null) m_if.parent = this;
					if ((children [1] = m_lrb = (p_if_statement.m_lrb != null) ? new SyntaxTreeToken (p_if_statement.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_boolean_expression = (p_if_statement.m_boolean_expression != null) ? new boolean_expression (p_if_statement.m_boolean_expression) : null) != null) m_boolean_expression.parent = this;
					if ((children [3] = m_rrb = (p_if_statement.m_rrb != null) ? new SyntaxTreeToken (p_if_statement.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [4] = m_embedded_statement = (p_if_statement.m_embedded_statement != null) ? new embedded_statement (p_if_statement.m_embedded_statement) : null) != null) m_embedded_statement.parent = this;
					break;
				case production_kind.g_if_statement_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
					if ((children [0] = m_if = (p_if_statement.m_if != null) ? new SyntaxTreeToken (p_if_statement.m_if) : null) != null) m_if.parent = this;
					if ((children [1] = m_lrb = (p_if_statement.m_lrb != null) ? new SyntaxTreeToken (p_if_statement.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_boolean_expression = (p_if_statement.m_boolean_expression != null) ? new boolean_expression (p_if_statement.m_boolean_expression) : null) != null) m_boolean_expression.parent = this;
					if ((children [3] = m_rrb = (p_if_statement.m_rrb != null) ? new SyntaxTreeToken (p_if_statement.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [4] = m_embedded_statement = (p_if_statement.m_embedded_statement != null) ? new embedded_statement (p_if_statement.m_embedded_statement) : null) != null) m_embedded_statement.parent = this;
					if ((children [5] = m_else = (p_if_statement.m_else != null) ? new SyntaxTreeToken (p_if_statement.m_else) : null) != null) m_else.parent = this;
					if ((children [6] = m_embedded_statement_1 = (p_if_statement.m_embedded_statement_1 != null) ? new embedded_statement (p_if_statement.m_embedded_statement_1) : null) != null) m_embedded_statement_1.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "if_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new if_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_if?.Dispose ();
			m_lrb?.Dispose ();
			m_boolean_expression?.Dispose ();
			m_rrb?.Dispose ();
			m_embedded_statement?.Dispose ();
			m_embedded_statement_1?.Dispose ();
			m_else?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule if-statement

		// Content changing function(s) associated with production(s) of syntax rule if-statement

		//
		// Content changing function associated with following production(s)
		// if-statement -> if '(' boolean-expression ')' embedded-statement

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement)
		{
			_init ();
			this.kind = (uint) production_kind.g_if_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_if = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_boolean_expression = p_boolean_expression;
			children [3] = m_rrb = p_token_2;
			children [4] = m_embedded_statement = p_embedded_statement;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// if-statement -> if '(' boolean-expression ')' embedded-statement else embedded-statement

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement, SyntaxTreeToken p_token_3, embedded_statement p_embedded_statement_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_if_statement_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
			children [0] = m_if = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_boolean_expression = p_boolean_expression;
			children [3] = m_rrb = p_token_2;
			children [4] = m_embedded_statement = p_embedded_statement;
			children [5] = m_else = p_token_3;
			children [6] = m_embedded_statement_1 = p_embedded_statement_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule if-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_if != null) && m_if.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_boolean_expression != null) && m_boolean_expression.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_embedded_statement != null) && m_embedded_statement.checkInclusion (element) ||
				(m_embedded_statement_1 != null) && m_embedded_statement_1.checkInclusion (element) ||
				(m_else != null) && m_else.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule if-statement

		//
		// emit production tree node associated with any production of syntax rule if-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_if_statement_1:
					// emit syntax tree node associated with production
					// if-statement: if '(' boolean-expression ')' embedded-statement

					s += m_if.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_boolean_expression.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_embedded_statement.Emit (depth - 1);
				break;
				case production_kind.g_if_statement_2:
					// emit syntax tree node associated with production
					// if-statement: if '(' boolean-expression ')' embedded-statement else embedded-statement

					s += m_if.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_boolean_expression.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_embedded_statement.Emit (depth - 1);
					s += " ";
					s += m_else.Emit (depth - 1);
					s += " ";
					s += m_embedded_statement_1.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule if-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "if_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_if_statement_1:
					// emit syntax tree node associated with production
					// if-statement: if '(' boolean-expression ')' embedded-statement

					s += "if";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_boolean_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
					s += ' ';
					s += m_embedded_statement.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_if_statement_2:
					// emit syntax tree node associated with production
					// if-statement: if '(' boolean-expression ')' embedded-statement else embedded-statement

					s += "if";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_boolean_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
					s += ' ';
					s += m_embedded_statement.EmitProductionTree (depth - 1);
					s += ' ';
					s += "else";
					s += ' ';
					s += m_embedded_statement_1.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule if-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule if-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			if_statement.production_kind kind = (if_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case if_statement.production_kind.g_if_statement_1:
					// traverse syntax tree node associated with production
					// if-statement: if '(' boolean-expression ')' embedded-statement

						m_if.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_boolean_expression.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_embedded_statement.Visit (visitor, appData);
				break;
				case if_statement.production_kind.g_if_statement_2:
					// traverse syntax tree node associated with production
					// if-statement: if '(' boolean-expression ')' embedded-statement else embedded-statement

						m_if.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_boolean_expression.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_embedded_statement.Visit (visitor, appData);
						m_else.Visit (visitor, appData);
						m_embedded_statement_1.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_if?.reparent (this);
			m_lrb?.reparent (this);
			m_boolean_expression?.reparent (this);
			m_rrb?.reparent (this);
			m_embedded_statement?.reparent (this);
			m_embedded_statement_1?.reparent (this);

			m_else?.reparent (this);
		}

		//
		// initialize object associated with syntax rule if-statement
		//

		public void _init ()
		{
			m_if = null;
			m_lrb = null;
			m_boolean_expression = null;
			m_rrb = null;
			m_embedded_statement = null;
			m_embedded_statement_1 = null;
			m_else = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule if-statement

		// counter of all nodes associated with syntax rule if-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule if-statement
		[DataMember (Name = "m_if")] public SyntaxTreeToken m_if { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_boolean_expression")] public boolean_expression m_boolean_expression { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_embedded_statement")] public embedded_statement m_embedded_statement { get; private set; }
		[DataMember (Name = "m_embedded_statement_1")] public embedded_statement m_embedded_statement_1 { get; private set; }
		[DataMember (Name = "m_else")] public SyntaxTreeToken m_else { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule if-statement

		// delegate function (callback) prototype associated with syntax rule if-statement
		public delegate bool if_statement_Callback (SyntaxTreeCallbackReason reason, if_statement.production_kind kind, if_statement p_if_statement);

		// event associated with syntax rule if-statement
		public event if_statement_Callback if_statement_Event;

		// event trigger associated with syntax rule if-statement
		public bool Raise_if_statement_Event (SyntaxTreeCallbackReason reason, if_statement.production_kind kind, if_statement p_if_statement)
		{
			bool? status = if_statement_Event?.Invoke (reason, kind, p_if_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule if-statement
		//
		// traverse syntax tree node associated with any production of syntax rule if-statement
		//

		public void Traverse (if_statement p_if_statement)
		{
			if (p_if_statement.isLocked())
				return;
			p_if_statement.dolock();
			if_statement.production_kind kind = (if_statement.production_kind) p_if_statement.kind;
			p_if_statement.turn_reset ();
			if (Raise_if_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_if_statement))
			switch (kind)
			{
				case if_statement.production_kind.g_if_statement_1:
					// traverse syntax tree node associated with production
					// if-statement: if '(' boolean-expression ')' embedded-statement

					if (Raise_if_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_if_statement))
						Traverse (p_if_statement.m_boolean_expression);
					p_if_statement.turn_inc ();
					if (Raise_if_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_if_statement))
						Traverse (p_if_statement.m_embedded_statement);
					p_if_statement.turn_inc ();
					Raise_if_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_if_statement);
				break;
				case if_statement.production_kind.g_if_statement_2:
					// traverse syntax tree node associated with production
					// if-statement: if '(' boolean-expression ')' embedded-statement else embedded-statement

					if (Raise_if_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_if_statement))
						Traverse (p_if_statement.m_boolean_expression);
					p_if_statement.turn_inc ();
					if (Raise_if_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_if_statement))
						Traverse (p_if_statement.m_embedded_statement);
					p_if_statement.turn_inc ();
					if (Raise_if_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_if_statement))
						Traverse (p_if_statement.m_embedded_statement_1);
					p_if_statement.turn_inc ();
					Raise_if_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_if_statement);
				break;
			}
			Raise_if_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_if_statement);
			p_if_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule if-statement
		//

		public void TraverseCommon (if_statement p_if_statement)
		{
			if_statement.production_kind kind = (if_statement.production_kind) p_if_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_if_statement))
			switch (kind)
			{
				case if_statement.production_kind.g_if_statement_1:
					// traverse syntax tree node associated with production
					// if-statement: if '(' boolean-expression ')' embedded-statement

						TraverseCommon (p_if_statement.m_if);
						TraverseCommon (p_if_statement.m_lrb);
						TraverseCommon (p_if_statement.m_boolean_expression);
						TraverseCommon (p_if_statement.m_rrb);
						TraverseCommon (p_if_statement.m_embedded_statement);
				break;
				case if_statement.production_kind.g_if_statement_2:
					// traverse syntax tree node associated with production
					// if-statement: if '(' boolean-expression ')' embedded-statement else embedded-statement

						TraverseCommon (p_if_statement.m_if);
						TraverseCommon (p_if_statement.m_lrb);
						TraverseCommon (p_if_statement.m_boolean_expression);
						TraverseCommon (p_if_statement.m_rrb);
						TraverseCommon (p_if_statement.m_embedded_statement);
						TraverseCommon (p_if_statement.m_else);
						TraverseCommon (p_if_statement.m_embedded_statement_1);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_if_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule if-statement

		//
		// create syntax tree node associated with production
		// if-statement: if '(' boolean-expression ')' embedded-statement

		//

		public if_statement if_statement_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement)
		{
			if_statement p_if_statement_ref = new if_statement(p_token, p_token_1, p_boolean_expression, p_token_2, p_embedded_statement);
			p_token.parent = p_if_statement_ref;
			p_token_1.parent = p_if_statement_ref;
			p_boolean_expression.parent = p_if_statement_ref;
			p_token_2.parent = p_if_statement_ref;
			p_embedded_statement.parent = p_if_statement_ref;
			Raise_if_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, if_statement.production_kind.g_if_statement_1, p_if_statement_ref);
			return p_if_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// if-statement: if '(' boolean-expression ')' embedded-statement else embedded-statement

		//

		public if_statement if_statement_2 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_2, embedded_statement p_embedded_statement, SyntaxTreeToken p_token_3, embedded_statement p_embedded_statement_1)
		{
			if_statement p_if_statement_ref = new if_statement(p_token, p_token_1, p_boolean_expression, p_token_2, p_embedded_statement, p_token_3, p_embedded_statement_1);
			p_token.parent = p_if_statement_ref;
			p_token_1.parent = p_if_statement_ref;
			p_boolean_expression.parent = p_if_statement_ref;
			p_token_2.parent = p_if_statement_ref;
			p_embedded_statement.parent = p_if_statement_ref;
			p_token_3.parent = p_if_statement_ref;
			p_embedded_statement_1.parent = p_if_statement_ref;
			Raise_if_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, if_statement.production_kind.g_if_statement_2, p_if_statement_ref);
			return p_if_statement_ref;
		}
		#endregion
	};
}
