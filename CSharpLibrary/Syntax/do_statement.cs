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
	// class associated with syntax rule do-statement
	//

	[DataContract]
	public class	do_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule do-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule do-statement
		{
			g_do_statement_1 = 1,	// do embedded-statement while '(' boolean-expression ')' ';'

		};
		#endregion
		#region production markers associated with the syntax rule do-statement

		// markers associated with production: do-statement -> do embedded-statement while '(' boolean-expression ')' ';'

		public enum production_marker_1 : ushort
		{
			m_embedded_statement,
			m_boolean_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule do-statement

		// Constructor declaration(s) associated with production(s) of syntax rule do-statement

		//
		// Constructor associated with the following production(s)
		// do-statement -> do embedded-statement while '(' boolean-expression ')' ';'

		//

		public do_statement (SyntaxTreeToken p_token, embedded_statement p_embedded_statement, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_3, SyntaxTreeToken p_token_4) : base ((uint) ProductionID._do_statement_ID, (uint) production_kind.g_do_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
			children[0] = m_do = p_token;
			children[1] = m_embedded_statement = p_embedded_statement;
			children[2] = m_while = p_token_1;
			children[3] = m_lrb = p_token_2;
			children[4] = m_boolean_expression = p_boolean_expression;
			children[5] = m_rrb = p_token_3;
			children[6] = m_semicolon = p_token_4;
		}

		public do_statement () { }

		// Copy constructor

		public do_statement (do_statement p_do_statement) : base (p_do_statement.id, p_do_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_do_statement.appInfo;
			switch ((production_kind) p_do_statement.kind)
			{
				case production_kind.g_do_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
					if ((children [0] = m_do = (p_do_statement.m_do != null) ? new SyntaxTreeToken (p_do_statement.m_do) : null) != null) m_do.parent = this;
					if ((children [1] = m_embedded_statement = (p_do_statement.m_embedded_statement != null) ? new embedded_statement (p_do_statement.m_embedded_statement) : null) != null) m_embedded_statement.parent = this;
					if ((children [2] = m_while = (p_do_statement.m_while != null) ? new SyntaxTreeToken (p_do_statement.m_while) : null) != null) m_while.parent = this;
					if ((children [3] = m_lrb = (p_do_statement.m_lrb != null) ? new SyntaxTreeToken (p_do_statement.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [4] = m_boolean_expression = (p_do_statement.m_boolean_expression != null) ? new boolean_expression (p_do_statement.m_boolean_expression) : null) != null) m_boolean_expression.parent = this;
					if ((children [5] = m_rrb = (p_do_statement.m_rrb != null) ? new SyntaxTreeToken (p_do_statement.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [6] = m_semicolon = (p_do_statement.m_semicolon != null) ? new SyntaxTreeToken (p_do_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "do_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new do_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_do?.Dispose ();
			m_embedded_statement?.Dispose ();
			m_while?.Dispose ();
			m_lrb?.Dispose ();
			m_boolean_expression?.Dispose ();
			m_rrb?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule do-statement

		// Content changing function(s) associated with production(s) of syntax rule do-statement

		//
		// Content changing function associated with following production(s)
		// do-statement -> do embedded-statement while '(' boolean-expression ')' ';'

		//

		public void change(SyntaxTreeToken p_token, embedded_statement p_embedded_statement, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_3, SyntaxTreeToken p_token_4)
		{
			_init ();
			this.kind = (uint) production_kind.g_do_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
			children [0] = m_do = p_token;
			children [1] = m_embedded_statement = p_embedded_statement;
			children [2] = m_while = p_token_1;
			children [3] = m_lrb = p_token_2;
			children [4] = m_boolean_expression = p_boolean_expression;
			children [5] = m_rrb = p_token_3;
			children [6] = m_semicolon = p_token_4;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule do-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_do != null) && m_do.checkInclusion (element) ||
				(m_embedded_statement != null) && m_embedded_statement.checkInclusion (element) ||
				(m_while != null) && m_while.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_boolean_expression != null) && m_boolean_expression.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule do-statement

		//
		// emit production tree node associated with any production of syntax rule do-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_do_statement_1:
					// emit syntax tree node associated with production
					// do-statement: do embedded-statement while '(' boolean-expression ')' ';'

					s += m_do.Emit (depth - 1);
					s += " ";
					s += m_embedded_statement.Emit (depth - 1);
					s += " ";
					s += m_while.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_boolean_expression.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule do-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "do_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_do_statement_1:
					// emit syntax tree node associated with production
					// do-statement: do embedded-statement while '(' boolean-expression ')' ';'

					s += "do";
					s += ' ';
					s += m_embedded_statement.EmitProductionTree (depth - 1);
					s += ' ';
					s += "while";
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_boolean_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule do-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule do-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			do_statement.production_kind kind = (do_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case do_statement.production_kind.g_do_statement_1:
					// traverse syntax tree node associated with production
					// do-statement: do embedded-statement while '(' boolean-expression ')' ';'

						m_do.Visit (visitor, appData);
						m_embedded_statement.Visit (visitor, appData);
						m_while.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_boolean_expression.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_do?.reparent (this);
			m_embedded_statement?.reparent (this);
			m_while?.reparent (this);
			m_lrb?.reparent (this);
			m_boolean_expression?.reparent (this);
			m_rrb?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule do-statement
		//

		public void _init ()
		{
			m_do = null;
			m_embedded_statement = null;
			m_while = null;
			m_lrb = null;
			m_boolean_expression = null;
			m_rrb = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule do-statement

		// counter of all nodes associated with syntax rule do-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule do-statement
		[DataMember (Name = "m_do")] public SyntaxTreeToken m_do { get; private set; }
		[DataMember (Name = "m_embedded_statement")] public embedded_statement m_embedded_statement { get; private set; }
		[DataMember (Name = "m_while")] public SyntaxTreeToken m_while { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_boolean_expression")] public boolean_expression m_boolean_expression { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule do-statement

		// delegate function (callback) prototype associated with syntax rule do-statement
		public delegate bool do_statement_Callback (SyntaxTreeCallbackReason reason, do_statement.production_kind kind, do_statement p_do_statement);

		// event associated with syntax rule do-statement
		public event do_statement_Callback do_statement_Event;

		// event trigger associated with syntax rule do-statement
		public bool Raise_do_statement_Event (SyntaxTreeCallbackReason reason, do_statement.production_kind kind, do_statement p_do_statement)
		{
			bool? status = do_statement_Event?.Invoke (reason, kind, p_do_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule do-statement
		//
		// traverse syntax tree node associated with any production of syntax rule do-statement
		//

		public void Traverse (do_statement p_do_statement)
		{
			if (p_do_statement.isLocked())
				return;
			p_do_statement.dolock();
			do_statement.production_kind kind = (do_statement.production_kind) p_do_statement.kind;
			p_do_statement.turn_reset ();
			if (Raise_do_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_do_statement))
			switch (kind)
			{
				case do_statement.production_kind.g_do_statement_1:
					// traverse syntax tree node associated with production
					// do-statement: do embedded-statement while '(' boolean-expression ')' ';'

					if (Raise_do_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_do_statement))
						Traverse (p_do_statement.m_embedded_statement);
					p_do_statement.turn_inc ();
					if (Raise_do_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_do_statement))
						Traverse (p_do_statement.m_boolean_expression);
					p_do_statement.turn_inc ();
					Raise_do_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_do_statement);
				break;
			}
			Raise_do_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_do_statement);
			p_do_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule do-statement
		//

		public void TraverseCommon (do_statement p_do_statement)
		{
			do_statement.production_kind kind = (do_statement.production_kind) p_do_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_do_statement))
			switch (kind)
			{
				case do_statement.production_kind.g_do_statement_1:
					// traverse syntax tree node associated with production
					// do-statement: do embedded-statement while '(' boolean-expression ')' ';'

						TraverseCommon (p_do_statement.m_do);
						TraverseCommon (p_do_statement.m_embedded_statement);
						TraverseCommon (p_do_statement.m_while);
						TraverseCommon (p_do_statement.m_lrb);
						TraverseCommon (p_do_statement.m_boolean_expression);
						TraverseCommon (p_do_statement.m_rrb);
						TraverseCommon (p_do_statement.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_do_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule do-statement

		//
		// create syntax tree node associated with production
		// do-statement: do embedded-statement while '(' boolean-expression ')' ';'

		//

		public do_statement do_statement_1 (SyntaxTreeToken p_token, embedded_statement p_embedded_statement, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2, boolean_expression p_boolean_expression, SyntaxTreeToken p_token_3, SyntaxTreeToken p_token_4)
		{
			do_statement p_do_statement_ref = new do_statement(p_token, p_embedded_statement, p_token_1, p_token_2, p_boolean_expression, p_token_3, p_token_4);
			p_token.parent = p_do_statement_ref;
			p_embedded_statement.parent = p_do_statement_ref;
			p_token_1.parent = p_do_statement_ref;
			p_token_2.parent = p_do_statement_ref;
			p_boolean_expression.parent = p_do_statement_ref;
			p_token_3.parent = p_do_statement_ref;
			p_token_4.parent = p_do_statement_ref;
			Raise_do_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, do_statement.production_kind.g_do_statement_1, p_do_statement_ref);
			return p_do_statement_ref;
		}
		#endregion
	};
}
